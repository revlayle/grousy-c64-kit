namespace C64Kit.Tests;

/// <summary>Each mistake in the text files, with its place: sections 3.4 to 3.7 of docs/design.md.</summary>
public class ErrorTests
{
    private const string Instruments = "a tri\narp4 pulse arp 0 4 7\n";

    /// <summary>Converts, and compares each error with "file:line:column" and a part of its message.</summary>
    private static void Expect(Kit kit, params string[] expected)
    {
        using (kit)
        {
            string[] errors = kit.Convert();
            Assert.True(errors.Length == expected.Length, string.Join("\n", errors));
            foreach (var (error, start) in errors.Zip(expected))
            {
                string[] parts = start.Split(' ', 2);
                Assert.StartsWith($"{parts[0]}: error: ", error);
                Assert.Contains(parts[1], error);
                Assert.Matches(@"\. \S", error);                                    // what is wrong. How to fix it
            }
            Assert.Empty(Directory.GetFiles(kit.Folder, "*.grousy"));                  // nothing is written
        }
    }

    [Theory]
    [InlineData("1x tri", "1:1 '1x' is not a name for an instrument")]
    [InlineData("a", "1:1 'a' has no wave")]
    [InlineData("a square", "1:3 no wave 'square'")]
    [InlineData("a tri\n\n; comment\na saw", "4:1 'a' is already in this file")]
    [InlineData("a tri loud 3", "1:7 no option 'loud'")]
    [InlineData("a tri vib 1 vib 2", "1:13 'vib' is here twice")]
    [InlineData("a tri click click", "1:13 'click' is here twice")]
    [InlineData("a tri vib", "1:7 'vib' has no value")]
    [InlineData("a tri arp 0 4", "1:7 'arp' needs three numbers")]
    [InlineData("a tri ad 8", "1:10 ad: '8' is not two hex digits")]
    [InlineData("a tri sr 0G", "1:10 sr: '0G' is not two hex digits")]
    [InlineData("a tri width 16", "1:13 width: '16' is out of range. Use a number from 0 to 15")]
    [InlineData("a tri width -1", "1:13 width: '-1' is out of range")]
    [InlineData("a tri width x", "1:13 width: 'x' is not a number")]
    [InlineData("a tri sweep 128", "1:13 from -128 to 127")]
    [InlineData("a tri sweep -129", "1:13 from -128 to 127")]
    [InlineData("a tri vib 4", "1:11 from 0 to 3")]
    [InlineData("a tri slide 128", "1:13 from -128 to 127")]
    [InlineData("a tri short 256", "1:13 from 0 to 255")]
    [InlineData("a tri short 99999999999", "1:13 is out of range")]
    [InlineData("a tri arp 1 4 7", "1:11 the first number is '1'")]
    [InlineData("a tri arp 0 96 7", "1:13 from 0 to 95")]
    [InlineData("a tri arp 0 4 -1", "1:15 from 0 to 95")]
    [InlineData("a tri\tvib\t9 ; tabs", "1:11 from 0 to 3")]
    public void In_instruments(string text, string expected) =>
        Expect(new Kit().With("instruments.txt", text), $"instruments.txt:{expected}");

    [Fact]
    public void Too_many_instruments() =>
        Expect(new Kit().With("instruments.txt", string.Concat(Enumerable.Range(1, 34).Select(i => $"i{i} tri\n"))), "instruments.txt:33:1 32 is the most");

    [Theory]
    [InlineData("  tri 00 00 1 0 1\n  tri 00 00 1 0 1\nA 1\n  tri 00 00 1 0 1", "1:3 belongs to no effect")]
    [InlineData("A 1\nB 1\n  tri 00 00 1 0 1", "1:1 has no parts")]
    [InlineData("B 1\n  tri 00 00 1 0 1\nA 1", "3:1 has no parts")]
    [InlineData("A\n  tri 00 00 1 0 1", "1:1 'A' has no importance")]
    [InlineData("A 0\n  tri 00 00 1 0 1", "1:3 from 1 to 255")]
    [InlineData("A 256\n  tri 00 00 1 0 1", "1:3 from 1 to 255")]
    [InlineData("A 1 2\n  tri 00 00 1 0 1", "1:5 '2' comes after the importance")]
    [InlineData("A-B 1\n  tri 00 00 1 0 1", "1:1 'A-B' is not a name")]
    [InlineData("while 1\n  tri 00 00 1 0 1", "1:1 'while' is a keyword of Grousy")]
    [InlineData("COUNT 1\n  tri 00 00 1 0 1", "1:1 uses the name 'COUNT' itself")]
    [InlineData("MORE 1\n  tri 00 00 1 0 1", "1:1 uses the name 'MORE' itself")]
    [InlineData("A 1\n  tri 00 00 1 0 1\nA 2\n  tri 00 00 1 0 1", "3:1 'A' is already in this file")]
    [InlineData("A 1\n  sine 00 00 1 0 1", "2:3 no wave 'sine'")]
    [InlineData("A 1\n  tri 0 00 1 0 1", "2:7 ad: '0' is not two hex digits")]
    [InlineData("A 1\n  tri 00 100 1 0 1", "2:10 sr: '100' is not two hex digits")]
    [InlineData("A 1\n  tri 00 00 256 0 1", "2:13 pitch: '256' is out of range. Use a number from 0 to 255")]
    [InlineData("A 1\n  tri 00 00 1 -129 1", "2:15 slide: '-129' is out of range. Use a number from -128 to 127")]
    [InlineData("A 1\n  tri 00 00 1 0 0", "2:17 frames: '0' is out of range. Use a number from 1 to 255")]
    [InlineData("A 1\n\ttri 00 00 1 0", "2:14 has 6 values, and this one has 5")]
    [InlineData("A 1\n  tri 00 00 1 0 1 7", "2:19 has 6 values, and this one has 7")]
    public void In_effects(string text, string expected) =>
        Expect(new Kit().With("effects.txt", text), $"effects.txt:{expected}");

    [Fact]
    public void Too_many_effects() =>
        Expect(new Kit().With("effects.txt", string.Concat(Enumerable.Range(1, 256).Select(i => $"E{i} 1\n tri 00 00 1 0 1\n"))),
            "effects.txt:511:1 255 is the most");

    [Fact]
    public void Too_many_parts_of_effects() =>
        Expect(new Kit().With("effects.txt", "A 1\n" + string.Concat(Enumerable.Repeat(" tri 00 00 1 0 1\n", 257))), "effects.txt:258:2 256 is the most");

    [Theory]
    [InlineData("v1 @a c", "1:1 No song has begun")]
    [InlineData("tempo 3\nv1 @a c\nsong s", "1:1 No song has begun")]
    [InlineData("song", "1:1 has no name")]
    [InlineData("song a b", "1:8 'b' comes after the song's name")]
    [InlineData("song 2nd", "1:6 '2nd' is not a name for a song")]
    [InlineData("song data", "1:6 'data' is a keyword of Grousy")]
    [InlineData("song s\nsong t\nsong s", "3:6 's' is already in this file")]
    public void In_the_start_of_a_song(string text, string expected) => ExpectInSong(text, expected);

    [Theory]
    [InlineData("tempo", "2:1 'tempo' has no number")]
    [InlineData("tempo 0", "2:7 from 1 to 255")]
    [InlineData("tempo 256", "2:7 from 1 to 255")]
    [InlineData("tempo 6 7", "2:9 '7' comes after the tempo")]
    [InlineData("tempo 6\ntempo 7", "3:1 already has a tempo")]
    [InlineData("v4 @a c", "2:1 Cannot read 'v4'")]
    [InlineData("v1c4", "2:1 Cannot read 'v1c4'")]
    [InlineData("p = c\np = d", "3:1 'p' is already in this song")]
    [InlineData("v1 = c", "2:1 A pattern cannot have the name 'v1'")]
    [InlineData("tempo = c", "2:1 A pattern cannot have the name 'tempo'")]
    [InlineData("song = c", "2:1 A pattern cannot have the name 'song'")]
    [InlineData("v1 $p\np = @a c", "2:4 no pattern 'p' above this line")]
    [InlineData("p = $p", "2:5 no pattern 'p' above this line")]
    [InlineData("v1 @a c $", "2:9 no pattern ''")]
    [InlineData("v1 @b c", "2:4 no instrument 'b'")]
    [InlineData("p = @b c", "2:5 no instrument 'b'")]
    [InlineData("v1 @ c", "2:4 '@' has no instrument")]
    [InlineData("v1 r c d", "2:6 This note of v1 has no instrument")]
    [InlineData("v1 @a c h d", "2:9 Cannot read 'h'")]
    [InlineData("v1 @a c 8", "2:9 Cannot read '8'")]
    [InlineData("v1 @a c3", "2:7 'c3' has a length that does not exist. Use 1, 2, 4, 8 or 16")]
    [InlineData("v1 @a c+32", "2:7 'c+32' has a length")]
    [InlineData("v1 @a c^3", "2:8 '^3' has a length")]
    [InlineData("v1 @a c16.", "2:7 a sixteenth cannot have a dot")]
    [InlineData("v1 @a l16 c.", "2:11 cannot have another dot")]
    [InlineData("v1 @a l c", "2:7 'l' has no length")]
    [InlineData("v1 @a l5 c", "2:7 'l5' has a length")]
    [InlineData("v1 @a o8 c", "2:7 'o8' is not an octave. Use o0 to o7")]
    [InlineData("v1 @a o c", "2:7 'o' is not an octave")]
    [InlineData("v1 @a o7 > c", "2:12 'c' in octave 8 is outside octaves 0 to 7")]
    [InlineData("v1 @a o0 < c", "2:12 'c' in octave -1")]
    [InlineData("v1 @a o0 c-", "2:10 'c-' in octave 0")]
    [InlineData("v1 @a o7 b+", "2:10 'b+' in octave 7")]
    [InlineData("v1 @arp4 o7 e f", "2:15 'f' in octave 7 is too high for the arpeggio of 'arp4'")]
    [InlineData("v1 @a [c", "2:7 '[' has no ']'")]
    [InlineData("v1 @a [c\nv1 d", "2:7 '[' has no ']'")]
    [InlineData("v1 @a c]2", "2:8 ']' has no '['")]
    [InlineData("v1 @a [c]", "2:9 ']' does not say how often")]
    [InlineData("v1 @a [c]0", "2:9 ']0' does not say how often")]
    [InlineData("v1 @a [c]256", "2:9 ']256' does not say how often")]
    [InlineData("v1 @a [c [d]2\nv1 e]2", "2:10 '[' is inside another")]
    [InlineData("v1 @a [c : d]2", "2:10 ':' is inside '[ ]'")]
    [InlineData("v1 @a c : d : e", "2:13 the second ':' in v1")]
    [InlineData("v1 @a c [c : d]2\nv2 @a c : c", "2:12 ':' is inside '[ ]'")]
    [InlineData("v1 @a c : [c [d]2 e]2\nv2 @a c : c", "2:14 '[' is inside another")]
    [InlineData("v1 @a c : d : e\nv2 @a c : d", "2:13 the second ':' in v1")]
    [InlineData("v1 @a c : d]2\nv2 @a c : d d", "2:12 ']' has no '['")]
    [InlineData("v1 @a c : l16 c.\nv2 @a c : c", "2:15 cannot have another dot")]
    [InlineData("v1 ^4 @a c", "2:4 '^' has no note or rest directly before it")]
    [InlineData("v1 @a c > ^4", "2:11 '^' has no note")]
    [InlineData("v1 @a [c]2 ^4", "2:12 '^' has no note")]
    [InlineData("v1 @a c : ^4", "2:11 '^' has no note")]
    [InlineData("v1 @a c []2", "2:9 Nothing with a length is in this '[ ]'")]
    [InlineData("v1 @a c [o4 l8 @a]2", "2:9 Nothing with a length is in this '[ ]'")]
    [InlineData("v1 @a c : c d\nv2 @a c : []2 c", "3:11 Nothing with a length is in this '[ ]'")]
    [InlineData("v1 @a c :", "2:9 Nothing with a length comes after ':'")]
    [InlineData("v1 @a c : o4 @a", "2:9 Nothing with a length comes after ':'")]
    [InlineData("v1 @a c : c\nv2 @a c c", "3:1 v2 has no ':', but v1 has one")]
    [InlineData("v1 @a c c\nv3 @a c : c", "2:1 v1 has no ':', but v3 has one")]
    [InlineData("v1 @a c1 : c\nv2 @a c2. : c", "3:11 parts before ':' have different lengths: v1 1 bar, v2 0.75 bars")]
    [InlineData("v1 @a : c1 c1\nv2 @a : c1 c1\nv3 @a\nv3 : [c4]3", "5:4 loops have different lengths: v1 2 bars, v2 2 bars, v3 0.75 bars")]
    public void In_a_song(string text, string expected) => ExpectInSong("song s\n" + text, expected);

    [Theory]
    [InlineData("p = c o8\nv1 @a $p $p", "2:7 'o8' is not an octave")]
    [InlineData("p = > c\nv1 @a o6 $p $p\nv2 @a c", "2:7 'c' in octave 8")]        // each use after the first is too high
    [InlineData("p = [c\nv1 @a $p d", "2:5 '[' has no ']'")]
    public void In_a_pattern_at_its_own_line(string text, string expected) => ExpectInSong("song s\n" + text, expected);

    private static void ExpectInSong(string text, string expected) =>
        Expect(new Kit().With("instruments.txt", Instruments).With("test.txt", text), $"test.txt:{expected}");

    [Theory]
    [InlineData("v1 @a : c c\nv2 @a : c")]
    [InlineData("v1 @a c c : c\nv2 @a : c")]
    public void Voices_that_loop_must_have_the_same_lengths(string text) =>
        Expect(new Kit().With("instruments.txt", Instruments).With("test.txt", "song s\n" + text), "test.txt:3:7 have different lengths");

    [Fact]
    public void Songs_without_instruments_txt() =>
        Expect(new Kit().With("test.txt", "song s\nv1 @a c\nsong t\nv1 @b c"), "test.txt:1:1 no instruments.txt");

    [Theory]
    [InlineData("my-song", "is not a name for a file of songs")]
    [InlineData("2nd", "is not a name for a file of songs")]
    [InlineData("data", "is a keyword of Grousy")]
    public void The_name_of_a_file_of_songs(string name, string message) =>
        Expect(new Kit().With("instruments.txt", Instruments).With($"{name}.txt", "song s"), $"{name}.txt:1:1 '{name}' {message}");

    [Fact]
    public void Instruments_txt_and_effects_txt_with_capitals() =>
        Expect(new Kit().With("Instruments.txt", Instruments).With("EFFECTS.txt", "A 1\n  tri 00 00 1 0 1").With("test.txt", "song s\nv1 @a c"),
            "EFFECTS.txt:1:1 The name of this file has capitals", "Instruments.txt:1:1 The name of this file has capitals");

    [Fact]
    public void Text_that_is_not_UTF_8()
    {
        var kit = new Kit().With("instruments.txt", Instruments);
        File.WriteAllBytes(Path.Combine(kit.Music, "test.txt"), [.. "song s\n; "u8, 0xC3, 0xBC, 0xFC, .. "\n"u8]);
        Expect(kit, "test.txt:2:4 not UTF-8");
    }

    [Fact]
    public void One_run_reports_the_mistakes_of_all_files_and_one_for_each_line() =>
        Expect(new Kit().With("instruments.txt", "a sine\nb tri vib 9 width 99").With("effects.txt", "A 0\n  tri 0 0 1 0 1")
                .With("one.txt", "song s\nv1 @a c3 o9 c\nv2 @c c\nv2 c5").With("two.txt", "song s\nv1 @b o8"),
            "effects.txt:1:3 importance", "effects.txt:2:7 ad", "instruments.txt:1:3 no wave", "instruments.txt:2:11 vib",
            "one.txt:2:7 'c3'", "one.txt:3:4 no instrument 'c'", "one.txt:4:4 'c5'", "two.txt:2:7 'o8'");
}
