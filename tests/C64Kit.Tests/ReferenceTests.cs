namespace C64Kit.Tests;

/// <summary>
/// The engine plays as the one that it comes from. The recordings are the old engine's, made with
/// tests/old-engine/compare.py, which also compares all songs of the two games.
/// </summary>
public class ReferenceTests
{
    [Theory]
    [InlineData("clear", "song_jingles.clear")]
    [InlineData("over", "song_jingles.over")]
    [InlineData("notation", "song_notation.all")]
    public void A_song_plays_as_in_the_old_engine(string recording, string song) =>
        Compare(recording, (0, $"sound.song(addr({song}))"));

    /// <summary>The recording has no SHOT at frame 80: BOOM refuses it, which the old engine did with a frame's wait.</summary>
    [Fact]
    public void Effects_over_a_song_play_as_in_the_old_engine() =>
        Compare("effects", (0, "sound.song(addr(song_notation.all))"), (20, "sound.play(effects.SHOT)"), (60, "sound.play(effects.BONUS)"),
            (75, "sound.play(effects.BOOM)"), (80, "sound.play(effects.SHOT)"), (130, "sound.play(effects.DIE)"), (300, "sound.play(effects.SHOT)"));

    private static void Compare(string recording, params (int, string)[] events)
    {
        string folder = Path.Combine(Kit.Root, "tests", "C64Kit.Tests", "Reference");
        using var kit = new Kit();
        foreach (string file in Directory.GetFiles(Path.Combine(folder, "music"))) File.Copy(file, Path.Combine(kit.Music, Path.GetFileName(file)));

        string[] changes = [.. File.ReadLines(Path.Combine(folder, $"{recording}.txt")).Skip(1)];
        byte[][] frames = kit.Play(changes.Length, events);
        byte[] expected = new byte[Kit.Registers];
        for (int t = 0; t < frames.Length; t++)
        {
            foreach (string change in changes[t].Split(' ', StringSplitOptions.RemoveEmptyEntries))
                expected[Convert.ToInt32(change[..2], 16)] = Convert.ToByte(change[3..], 16);
            Assert.True(expected.SequenceEqual(frames[t]), $"Frame {t}: expected {Convert.ToHexString(expected)}, found {Convert.ToHexString(frames[t])}");
        }
    }
}
