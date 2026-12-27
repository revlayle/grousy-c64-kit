using System.Diagnostics;
using C64Kit.Sid;

namespace C64Kit.Tests;

/// <summary>The examples and the starter: they build, and their modules are the kit's.</summary>
public sealed class ProjectTests : IDisposable
{
    // A space in the name, as in many a person's folders.
    private readonly string folder = Directory.CreateTempSubdirectory("c64kit project ").FullName;

    public void Dispose() => Directory.Delete(folder, recursive: true);

    private static string[] Names =>
        [.. Directory.GetDirectories(Path.Combine(Kit.Root, "examples")).Select(f => $"examples/{Path.GetFileName(f)}"), "starter"];

    public static TheoryData<string> Projects => [.. Names];

    [Fact]
    public void Each_copy_of_a_module_is_the_file_in_modules()
    {
        var modules = Directory.GetFiles(Path.Combine(Kit.Root, "modules"), "*.grousy").ToDictionary(f => Path.GetFileName(f), File.ReadAllBytes);
        string[] copies = [.. Names.SelectMany(p => Files(Path.Combine(Kit.Root, p))).Where(f => modules.ContainsKey(Path.GetFileName(f)))];
        Assert.NotEmpty(copies);
        foreach (string copy in copies)
            Assert.True(modules[Path.GetFileName(copy)].SequenceEqual(File.ReadAllBytes(copy)), $"{copy} is not the same as modules/{Path.GetFileName(copy)}. Edit the one in modules/ and copy it.");
    }

    [Theory]
    [MemberData(nameof(Projects))]
    public void A_project_builds_for_PAL_and_NTSC(string project)
    {
        CopyProject(project);
        string main = Path.Combine(folder, "src", "main.grousy"), text = File.ReadAllText(main);
        if (Directory.Exists(Path.Combine(folder, "music")))
        {
            var errors = new StringWriter();
            Assert.True(MusicCommand.Run(Path.Combine(folder, "music"), Path.Combine(folder, "src"), errors) == 0, errors.ToString());
            Assert.Contains("NTSC = false", text);
        }
        foreach (string ntsc in new[] { "NTSC = false", "NTSC = true" })
        {
            File.WriteAllText(main, text.Replace("NTSC = false", ntsc));
            var (code, output) = Run(Kit.GrousyProgram, "--warnings-as-errors", Path.Combine(folder, "grousy.json"));
            Assert.True(code == 0, output);
            Assert.Single(Programs());
            Directory.Delete(Path.Combine(folder, "build"), recursive: true);
        }
    }

    [Fact]
    public void A_copy_of_the_starter_builds_with_its_script()
    {
        CopyProject("starter");
        var (code, output) = RunScript();
        Assert.True(code == 0, output);
        Assert.Equal([Path.Combine(folder, "build", "game", "game.prg")], Programs());
    }

    [Theory]
    [InlineData("music/game.txt", "game.txt:")]                 // c64kit's error: grousy does not run
    [InlineData("src/main.grousy", "main.grousy:")]
    public void The_starters_script_stops_at_an_error(string file, string message)
    {
        CopyProject("starter");
        Assert.Equal(0, RunScript().Code);
        Directory.Delete(Path.Combine(folder, "build"), recursive: true);
        File.AppendAllText(Path.Combine(folder, file), "\nmistake\n");
        var (code, output) = RunScript();
        Assert.NotEqual(0, code);
        Assert.Contains(message, output);
        Assert.Empty(Programs());
    }

    /// <summary>Without what a build in the repository's folder left there.</summary>
    private void CopyProject(string project)
    {
        string from = Path.Combine(Kit.Root, project);
        foreach (string file in Files(from))
        {
            string name = Path.GetFileName(file);
            if (name is "instruments.grousy" or "effects.grousy" || name.StartsWith("song_") && name.EndsWith(".grousy")) continue;
            string to = Path.Combine(folder, Path.GetRelativePath(from, file));
            Directory.CreateDirectory(Path.GetDirectoryName(to)!);
            File.Copy(file, to);
        }
    }

    private static IEnumerable<string> Files(string project) =>
        Directory.GetFiles(project, "*", SearchOption.AllDirectories).Where(f => !Path.GetRelativePath(project, f).StartsWith("build" + Path.DirectorySeparatorChar));

    private string[] Programs() =>
        Directory.Exists(Path.Combine(folder, "build")) ? Directory.GetFiles(Path.Combine(folder, "build"), "*.prg", SearchOption.AllDirectories) : [];

    /// <summary>The script for this system, started from another folder.</summary>
    private (int Code, string Output) RunScript() =>
        OperatingSystem.IsWindows() ? Run(Path.Combine(folder, "build.bat")) : Run("sh", Path.Combine(folder, "build.sh"));

    private static (int Code, string Output) Run(string program, params string[] arguments)
    {
        var start = new ProcessStartInfo(program, arguments) { WorkingDirectory = Path.GetTempPath(), RedirectStandardOutput = true, RedirectStandardError = true };
        start.Environment["GROUSY"] = Kit.GrousyProgram;
        start.Environment["C64KIT"] = Path.Combine(AppContext.BaseDirectory, OperatingSystem.IsWindows() ? "c64kit.exe" : "c64kit");
        using Process process = Process.Start(start)!;
        Task<string> error = process.StandardError.ReadToEndAsync();
        string output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        return (process.ExitCode, output + error.Result);
    }
}
