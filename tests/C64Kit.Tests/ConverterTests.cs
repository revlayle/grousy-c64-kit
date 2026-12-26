using System.Diagnostics;

namespace C64Kit.Tests;

/// <summary>What c64kit writes: sections 2 and 3.3 to 3.7 of docs/design.md.</summary>
public class ConverterTests
{
    private const string Header = "Do not edit it: change the text file and run c64kit again.\n";

    [Fact]
    public void Writes_the_instruments()
    {
        using Kit kit = new Kit().With("test.txt", "song s").With("instruments.txt", """
            ; name     wave   options
            lead  pulse ad 08 sr 9F width 6 sweep -3 vib 2 short 255
              kick	tri slide -128 click arp 0 3 95	; tabs, and spaces before the name
            """);
        Assert.Empty(kit.Convert());
        Assert.Equal("// Made by c64kit from instruments.txt. " + Header + """
            const COUNT = 2
            data WAVE: [u8; _] = [65, 17]
            data AD: [u8; _] = [8, 0]
            data SR: [u8; _] = [159, 0]
            data WIDTH: [u8; _] = [6, 0]
            data SWEEP: [u8; _] = [253, 0]
            data VIB: [u8; _] = [2, 0]
            data ARP1: [u8; _] = [0, 3]
            data ARP2: [u8; _] = [0, 95]
            data SLIDE: [u8; _] = [0, 128]
            data FIRST: [u8; _] = [65, 129]
            data SHORT: [u8; _] = [255, 0]

            """.ReplaceLineEndings("\n"), kit.Read("instruments.grousy"));
    }

    [Fact]
    public void Writes_the_effects()
    {
        using Kit kit = new Kit().With("effects.txt", """
            SHOT 1
              pulse 04 00  70 -9 4
            Boom_2 255 ; the end
              noise 0C 00  30 -1 255
            	saw 0A F0 255 127 1
            """);
        Assert.Empty(kit.Convert());
        Assert.Equal("// Made by c64kit from effects.txt. " + Header + """
            const COUNT = 2
            const SHOT = 1
            const Boom_2 = 2
            data IMPORTANCE: [u8; _] = [0, 1, 255]
            data FIRST: [u8; _] = [0, 0, 1]
            data WAVE: [u8; _] = [65, 129, 33]
            data AD: [u8; _] = [4, 12, 10]
            data SR: [u8; _] = [0, 0, 240]
            data PITCH: [u8; _] = [70, 30, 255]
            data SLIDE: [u8; _] = [247, 255, 127]
            data FRAMES: [u8; _] = [4, 255, 1]
            data MORE: [u8; _] = [0, 1, 0]

            """.ReplaceLineEndings("\n"), kit.Read("effects.grousy"));
    }

    [Fact]
    public void Writes_a_module_for_each_file_of_songs()
    {
        using Kit kit = new Kit().With("instruments.txt", "a tri").With("one.txt", "song s\ntempo 9\nv1 @a c4 r8\nsong t\nv2 : @a c").With("two.txt", "song s");
        Assert.Empty(kit.Convert());
        Assert.Equal("// Made by c64kit from one.txt. " + Header + """
            private data _s_v1: [u8; _] = [192, 131, 48, 129, 96, 255]
            private data _s_v2: [u8; _] = [255]
            private data _s_v3: [u8; _] = [255]
            data s: [u8; 7] = [9, addr(_s_v1).lo, addr(_s_v1).hi, addr(_s_v2).lo, addr(_s_v2).hi, addr(_s_v3).lo, addr(_s_v3).hi]
            private data _t_v1: [u8; _] = [255]
            private data _t_v2: [u8; _] = [192, 131, 48, 254, 0, 0]
            private data _t_v3: [u8; _] = [255]
            data t: [u8; 7] = [6, addr(_t_v1).lo, addr(_t_v1).hi, addr(_t_v2).lo, addr(_t_v2).hi, addr(_t_v3).lo, addr(_t_v3).hi]

            """.ReplaceLineEndings("\n"), kit.Read("song_one.grousy"));
        Assert.True(File.Exists(Path.Combine(kit.Folder, "song_two.grousy")));
    }

    [Theory]
    [InlineData("c c8 c16 c2 c1 c4.", "131 48 129 48 128 48 135 48 143 48 133 48")]
    [InlineData("l8 c c. l8. c c8", "129 48 130 48 48 129 48")]
    [InlineData("c+ d- e+ f- b+ c-", "131 49 49 53 52 60 47")]
    [InlineData("o0 c o7 b < b > b", "131 0 95 83 95")]
    [InlineData("c^8 r^", "131 48 129 97 131 96 97")]
    [InlineData("c | l8 ^ | ^4", "131 48 129 97 131 97")]
    [InlineData("cde|fg a", "131 48 50 52 53 55 57")]
    [InlineData("c [c d8]3 c8", "131 48 224 3 131 48 129 50 225 129 48")]
    [InlineData("$p $q", "131 48 60 48 60 72")]                     // $q uses $p. Octaves go on, as in the text
    public void Writes_the_notes(string notes, string bytes)
    {
        using Kit kit = new Kit().With("instruments.txt", "a tri").With("test.txt", $"song s\np = c > c <\nq=$p > > c\nv1 @a {notes}");
        Assert.Empty(kit.Convert());
        Assert.Equal($"192 {bytes} 255", Stream(kit));
    }

    [Theory]
    [InlineData("@a [c @b c]2", "192 224 2 192 131 48 193 48 225 255")]
    [InlineData("@a : c @b c", "192 192 131 48 193 48 254 1 0")]
    [InlineData("@a : [c @b c]2", "192 192 224 2 192 131 48 193 48 225 254 1 0")]
    [InlineData("@a [r @b c]2", "192 224 2 192 131 96 193 48 225 255")]
    [InlineData("@a [c @b c @a]2", "192 224 2 131 48 193 48 192 225 255")]         // it ends as it began
    [InlineData("@a [@b c @a c @b]2", "192 224 2 193 131 48 192 48 193 225 255")]  // it chooses its own before the first note
    [InlineData(": r @a c", "131 96 192 48 254 0 0")]                               // it began with none
    public void Writes_the_instrument_again_where_a_repeated_part_begins(string notes, string bytes)
    {
        using Kit kit = new Kit().With("instruments.txt", "a tri\nb saw").With("test.txt", $"song s\nv1 {notes}");
        Assert.Empty(kit.Convert());
        Assert.Equal(bytes, Stream(kit));
    }

    /// <summary>The first voice of song s in test.txt.</summary>
    private static string Stream(Kit kit) =>
        kit.Read("song_test.grousy").Split('\n')[1].Split(" = [")[1].TrimEnd(']').Replace(",", "");

    [Fact]
    public void An_empty_folder_gives_a_silent_instrument_and_effect()
    {
        using Kit kit = new();
        Assert.Empty(kit.Convert());
        Assert.StartsWith("// Made by c64kit from instruments.txt, which is not there. " + Header + "const COUNT = 0\ndata WAVE: [u8; _] = [0]\n", kit.Read("instruments.grousy"));
        Assert.StartsWith("// Made by c64kit from effects.txt, which is not there. " + Header + "const COUNT = 0\ndata IMPORTANCE: [u8; _] = [0]\n", kit.Read("effects.grousy"));
        Assert.Equal(2, Directory.GetFiles(kit.Folder).Length);
    }

    [Fact]
    public void Instruments_without_songs_are_checked_and_left_out()
    {
        using Kit kit = new Kit().With("instruments.txt", "a tri\nb saw").With("empty.txt", "; no song yet");
        Assert.Empty(kit.Convert());
        Assert.Contains("const COUNT = 0\ndata WAVE: [u8; _] = [0]\n", kit.Read("instruments.grousy"));
    }

    [Fact]
    public void A_song_of_rests_needs_no_instrument()
    {
        using Kit kit = new Kit().With("instruments.txt", "").With("test.txt", "song s\nv1 : r1");
        Assert.All(kit.Play(200, (0, "sound.song(addr(song_test.s))")), f => Assert.Equal(0, f[4]));
    }

    [Fact]
    public void Other_files_and_folders_are_left_alone()
    {
        using Kit kit = new Kit().With("instruments.txt", "a tri").With("notes.md", "not a song");
        Directory.CreateDirectory(Path.Combine(kit.Music, "old"));
        File.WriteAllText(Path.Combine(kit.Music, "old", "song.txt"), "not a song");
        File.WriteAllText(Path.Combine(kit.Folder, "song_gone.grousy"), "kept");
        Assert.Empty(kit.Convert());
        Assert.Equal("kept", kit.Read("song_gone.grousy"));
        Assert.Equal(3, Directory.GetFiles(kit.Folder).Length);
    }

    [Fact]
    public void A_file_with_a_byte_order_mark_and_Windows_line_ends_is_read()
    {
        using Kit kit = new Kit().With("instruments.txt", "a tri\r\nb saw\r\n");
        File.WriteAllBytes(Path.Combine(kit.Music, "test.txt"), [0xEF, 0xBB, 0xBF, .. "song s\r\nv1 @b c\r\n"u8]);
        Assert.Empty(kit.Convert());
        Assert.Equal("193 131 48 255", Stream(kit));
    }

    [Fact]
    public void The_keywords_are_those_of_Grousy()
    {
        // As names in one module: Grousy reports each keyword, and nothing else.
        using Kit kit = new();
        string[] others = ["addr", "len", "sizeof", "u8", "bool", "ptr", "lo", "hi", "main", "emit", "label", "screen", "step", "saves", "never", "align"];
        foreach (string word in Names.Keywords.Concat(others))
        {
            File.WriteAllText(Path.Combine(kit.Folder, "words.grousy"), $"private data _{word}_v1: [u8; _] = [255]\ndata {word}: [u8; 1] = [addr(_{word}_v1).lo]\n");
            File.WriteAllText(Path.Combine(kit.Folder, "main.grousy"), $"import words\nvar p: ptr u8\nfn main() {{ p = addr(words.{word}) }}\n");
            string output = kit.Grousy("--target", "c64", "main.grousy");
            Assert.True(output.Contains("error") == Names.Keywords.Contains(word), $"{word}: {output}");
        }
    }

    [Theory]
    [InlineData]
    [InlineData("music")]
    [InlineData("music", "a")]
    [InlineData("music", "a", "b", "c")]
    [InlineData("tiles", "a", "b")]
    public void Wrong_arguments_print_the_usage(params string[] arguments)
    {
        var (code, error) = RunProgram(arguments);
        Assert.Equal(1, code);
        Assert.Contains("c64kit music <music folder> <output folder>", error);
    }

    [Fact]
    public void The_program_converts_and_reports()
    {
        using Kit kit = new Kit().With("instruments.txt", "a tri");
        Assert.Equal((0, ""), RunProgram("music", kit.Music, kit.Folder));
        Assert.True(File.Exists(Path.Combine(kit.Folder, "instruments.grousy")));

        kit.With("instruments.txt", "a sine");
        var (code, error) = RunProgram("music", kit.Music, kit.Folder);
        Assert.Equal(1, code);
        Assert.Equal($"{Path.Combine(kit.Music, "instruments.txt")}:1:3: error: There is no wave 'sine'. Use tri, saw, pulse or noise", error.Trim());

        Assert.Contains("There is no music folder 'nowhere'", RunProgram("music", "nowhere", kit.Folder).Error);
        Assert.Contains("There is no output folder 'nowhere'", RunProgram("music", kit.Music, "nowhere").Error);
    }

    private static (int Code, string Error) RunProgram(params string[] arguments)
    {
        var start = new ProcessStartInfo("dotnet", [Path.Combine(AppContext.BaseDirectory, "c64kit.dll"), .. arguments]) { RedirectStandardError = true };
        using Process process = Process.Start(start)!;
        string error = process.StandardError.ReadToEnd();
        process.WaitForExit();
        return (process.ExitCode, error);
    }
}
