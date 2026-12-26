using System.Diagnostics;
using System.Text;
using System.Text.Json;
using C64Kit.Sid;

namespace C64Kit.Tests;

/// <summary>A folder for one test, with a music folder in it. It is deleted at the end.</summary>
public sealed class Kit : IDisposable
{
    private const int Buffer = 0x3000;
    public const int Registers = 25;

    public string Folder { get; } = Directory.CreateTempSubdirectory("c64kit-").FullName;
    public string Music => Path.Combine(Folder, "music");

    public Kit() => Directory.CreateDirectory(Music);

    public void Dispose() => Directory.Delete(Folder, recursive: true);

    /// <summary>The folder of the repository.</summary>
    public static string Root { get; } = FindRoot();

    private static string FindRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(folder.FullName, "GrousyC64Kit.slnx"))) folder = folder.Parent!;
        return folder.FullName;
    }

    /// <summary>Writes a file into the music folder.</summary>
    public Kit With(string file, string text)
    {
        File.WriteAllText(Path.Combine(Music, file), text);
        return this;
    }

    /// <summary>Runs 'c64kit music' and gives its errors, without the folder.</summary>
    public string[] Convert()
    {
        var error = new StringWriter();
        int code = MusicCommand.Run(Music, Folder, error);
        string[] lines = error.ToString().Replace(Music + Path.DirectorySeparatorChar, "").Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(lines.Length > 0 ? 1 : 0, code);
        return lines;
    }

    public string Read(string file) => File.ReadAllText(Path.Combine(Folder, file));

    /// <summary>
    /// Converts the music, plays it in the emulator and gives the SID's registers after each frame, 25 bytes each.
    /// 'events' are statements to run before the tick of a frame. The registers start at 0.
    /// </summary>
    public byte[][] Play(int frames, params (int Frame, string Statement)[] events) => PlayWith("", frames, events);

    /// <param name="parameters">the parameters of sound: "(NTSC = true)"</param>
    public byte[][] PlayWith(string parameters, int frames, params (int Frame, string Statement)[] events)
    {
        Assert.Empty(Convert());
        var program = new StringBuilder($"import sound{parameters}\nimport effects\n");
        foreach (string song in Directory.GetFiles(Folder, "song_*.grousy")) program.Append($"import {Path.GetFileNameWithoutExtension(song)}\n");
        program.Append($$"""
            const SID: ptr u8 = $D400
            fn main() {
                for i in 0..25 { SID[i] = 0 }
                var p: ptr u8 = {{Buffer}}
                for t in 0..({{frames}} as u16) {

            """);
        foreach (var (frame, statement) in events) program.Append($"        if t == {frame} {{ {statement} }}\n");
        program.Append("""
                    sound.tick()
                    for i in 0..25 { p[i] = SID[i] }
                    p += 25
                }
            }
            """);
        byte[] bytes = Run(program.ToString(), "--dump", $"${Buffer:X}:{frames * Registers}").Dumps[0];
        return [.. bytes.Chunk(Registers)];
    }

    /// <summary>Copies sound.grousy, writes the program and runs it. An index outside its array fails the test.</summary>
    public (byte[][] Dumps, JsonElement Result) Run(string program, params string[] options)
    {
        CopySound();
        File.WriteAllText(Path.Combine(Folder, "main.grousy"), program);
        string output = Grousy(["run", "--target", "c64", "--json", "--no-warnings", "--cycles", "200000000", .. options, "main.grousy"]);
        JsonElement result = JsonDocument.Parse(output).RootElement;
        Assert.True(result.TryGetProperty("returned", out JsonElement returned) && returned.GetBoolean(), output);
        Assert.Equal(0, result.GetProperty("indexErrors").GetArrayLength());
        return ([.. result.GetProperty("memory").EnumerateArray().Select(m => m.GetProperty("bytes").EnumerateArray().Select(b => b.GetByte()).ToArray())], result);
    }

    public void CopySound() => File.Copy(Path.Combine(Root, "modules", "sound.grousy"), Path.Combine(Folder, "sound.grousy"), overwrite: true);

    /// <summary>Runs the grousy program in this folder and gives what it printed.</summary>
    public string Grousy(params string[] arguments)
    {
        var start = new ProcessStartInfo(GrousyProgram, arguments) { WorkingDirectory = Folder, RedirectStandardOutput = true, RedirectStandardError = true };
        using Process process = Process.Start(start)!;
        Task<string> error = process.StandardError.ReadToEndAsync();
        string output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        return output + error.Result;
    }

    private static string GrousyProgram { get; } = FindGrousy();

    private static string FindGrousy()
    {
        string file = OperatingSystem.IsWindows() ? "grousy.exe" : "grousy";
        string? path = Environment.GetEnvironmentVariable("GROUSY");
        path ??= (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator).Select(f => Path.Combine(f, file)).FirstOrDefault(File.Exists);
        return path != null && File.Exists(path)
            ? path
            : throw new InvalidOperationException("These tests run the 'grousy' program, and it was not found. Set the environment variable GROUSY to its path, or put its folder in PATH.");
    }
}
