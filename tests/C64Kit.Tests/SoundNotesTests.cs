using static C64Kit.Tests.Sound;

namespace C64Kit.Tests;

/// <summary>How the notes of a song sound: section 3.2 of docs/design.md.</summary>
public class SoundNotesTests
{
    [Fact]
    public void A4_is_440_Hz()
    {
        using Kit kit = Music("a tri", "v1 @a a1");
        byte[] frame = kit.Play(1, (0, Song))[0];
        Assert.Equal(440, Pitch(frame) * Pal / 16777216, 0.05);
        Assert.Equal(0x11, Control(frame));
        Assert.Equal(15, frame[24]);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(3, 4)]
    public void Vibrato_has_the_depth_that_the_file_says(int vib, int times)
    {
        using Kit kit = Music($"a tri vib {vib}", "v1 @a c1");
        byte[][] frames = kit.Play(60, (0, Song));
        int middle = Frequency(48), amount = (middle >> 8) * times;
        int[] wave = [0, 1, 1, 1, 0, -1, -1, -1];
        for (int t = 0; t < frames.Length; t++)
            Assert.Equal(t < 10 ? middle : middle + wave[t / 2 % 8] * amount, Pitch(frames[t]));
    }

    [Theory]
    [InlineData("0 3 7", 0, 3, 7)]
    [InlineData("0 12 0", 0, 12, 0)]
    [InlineData("0 0 5", 0, 0, 5)]
    public void An_arpeggio_plays_its_three_notes_in_turn(string arp, params int[] steps)
    {
        using Kit kit = Music($"a tri arp {arp}", "v1 @a c1");
        byte[][] frames = kit.Play(12, (0, Song));
        for (int t = 0; t < frames.Length; t++) Assert.Equal(Frequency(48 + steps[t % 3]), Pitch(frames[t]));
    }

    [Theory]
    [InlineData("c4^4 r4", 48)]                 // the same length: only a hold in the stream
    [InlineData("c4^8 r4", 36)]                 // another length before the hold
    [InlineData("c4^4^16 | r4", 54)]
    [InlineData("c4 l8 ^ r4", 36)]
    public void A_tied_note_keeps_its_gate_until_short_frames_before_its_end(string notes, int length)
    {
        using Kit kit = Music("a tri short 2", $"tempo 6\nv1 @a {notes}");
        byte[][] frames = kit.Play(length + 10, (0, Song));
        for (int t = 0; t < frames.Length; t++) Assert.Equal(t < length - 2, Gate(frames[t]));
    }

    [Fact]
    public void A_note_after_a_short_note_is_struck_again()
    {
        using Kit kit = Music("a tri short 2", "tempo 6\nv1 @a c4 c4");
        byte[][] frames = kit.Play(48, (0, Song));
        for (int t = 0; t < frames.Length; t++) Assert.Equal(t % 24 < 22, Gate(frames[t]));
    }

    [Fact]
    public void A_long_note_does_not_begin_again_after_256_frames()
    {
        using Kit kit = Music("a tri vib 1 click", "tempo 40\nv1 @a c1");
        byte[][] frames = kit.Play(640, (0, Song));
        int middle = Frequency(48), amount = middle >> 8;
        int[] wave = [0, 1, 1, 1, 0, -1, -1, -1];
        for (int t = 0; t < frames.Length; t++)
        {
            Assert.Equal(t == 0 ? 0x81 : 0x11, Control(frames[t]));
            Assert.Equal(t < 10 ? middle : middle + wave[t / 2 % 8] * amount, Pitch(frames[t]));
        }
    }

    [Fact]
    public void Every_pass_of_a_part_and_of_the_song_begins_with_the_same_instrument()
    {
        using Kit kit = Music("a tri\nb saw", "tempo 1\nv1 @a : [c4 @b c4]2 c4");
        byte[][] frames = kit.Play(40, (0, Song));
        // The part begins with a, its second pass too. The last note has b, and so the song's second pass must choose a.
        int[] waves = [.. frames.Where((_, t) => t % 4 == 1).Select(f => Control(f))];
        Assert.Equal([0x11, 0x21, 0x11, 0x21, 0x21, 0x11, 0x21, 0x11, 0x21, 0x21], waves);
    }
}
