using static C64Kit.Tests.Sound;

namespace C64Kit.Tests;

/// <summary>Sound effects, and the voice that they take from the music.</summary>
public class SoundEffectsTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void An_effect_takes_its_voice_and_the_music_comes_back_with_its_next_note(int voice)
    {
        const string notes = "tempo 5\nv1 @a c4 d4 e4\nv2 @a e4 f4 g4\nv3 @a g4 a4 b4";
        using Kit plain = Music("a pulse width 8 ad 11 sr 22", notes, TwoEffects), kit = Music("a pulse width 8 ad 11 sr 22", notes, TwoEffects);
        string parameters = $"(EFFECT_VOICE = {voice})";
        byte[][] music = plain.PlayWith(parameters, 60, (0, Song));
        byte[][] frames = kit.PlayWith(parameters, 60, (0, Song), (10, "sound.play(effects.HIGH)"));
        int first = voice * 7 - 7;
        for (int t = 0; t < 60; t++)
        {
            // HIGH is 3 frames of saw and 2 of noise, from frame 10; then silence up to the second note, at frame 20.
            byte[] own = frames[t][first..(first + 7)];
            if (t is < 10 or >= 20) Assert.Equal(music[t], frames[t]);
            else if (t < 13) Assert.Equal([0, (byte)(50 - 2 * (t - 10)), 0x21, 6, 0], [own[0], own[1], own[4], own[5], own[6]]);
            else if (t < 15) Assert.Equal([0, 60, 0x81, 7, 0], [own[0], own[1], own[4], own[5], own[6]]);
            else Assert.Equal(0, own[4]);
            for (int r = 0; r < Kit.Registers; r++)
                if (r < first || r >= first + 7) Assert.Equal(music[t][r], frames[t][r]);
        }
    }

    [Fact]
    public void An_effect_replaces_one_that_is_less_or_equally_important()
    {
        using Kit kit = Music("a tri", "v1 @a c4", TwoEffects);
        int[] pitch = [.. kit.Play(20, (1, "sound.play(effects.LOW)"), (3, "sound.play(effects.ALSO)"), (5, "sound.play(effects.HIGH)"),
            (15, "sound.play(effects.HIGH); sound.play(effects.LOW)")).Select(f => Pitch(f, 3) >> 8)];
        Assert.Equal([0, 40, 41, 45, 45, 50, 48, 46, 60, 60, 60, 60, 60, 60, 60, 50, 48, 46, 60, 60], pitch);
    }

    [Theory]
    [InlineData("sound.play(effects.LOW)", 5)]          // in the frame after HIGH's first
    [InlineData("sound.play(effects.LOW)", 7)]          // where HIGH's second part begins
    [InlineData("sound.play(effects.LOW)", 9)]          // where HIGH ends
    [InlineData("sound.play(effects.LOW)", 5, 6, 7, 8, 9)]
    public void A_refused_effect_changes_nothing(string play, params int[] at)
    {
        using Kit plain = Music("a tri", "tempo 5\nv1 @a c4\nv3 @a c4 d4", TwoEffects), kit = Music("a tri", "tempo 5\nv1 @a c4\nv3 @a c4 d4", TwoEffects);
        (int, string)[] events = [(0, Song), (4, "sound.play(effects.HIGH)")];
        Assert.Equal(plain.Play(30, events), kit.Play(30, [.. events, .. at.Select(t => (t, play))]));
    }

    [Fact]
    public void An_effect_is_heard_in_a_program_that_never_played_a_song()
    {
        using Kit kit = Music("a tri", "v1 @a c4", TwoEffects);
        byte[][] frames = kit.Play(3, (1, "sound.play(effects.LOW)"));
        Assert.Equal([0, 15, 15], frames.Select(f => (int)f[24]));
    }

    [Fact]
    public void An_effect_goes_on_when_a_song_starts()
    {
        using Kit kit = Music("a tri", "tempo 4\nv1 @a c4 c4\nv3 @a d8 e8 f4", TwoEffects);
        byte[][] frames = kit.Play(20, (0, "sound.play(effects.HIGH)"), (2, Song));
        Assert.Equal([0x21, 0x21, 0x21, 0x81, 0x81, 0, 0, 0, 0, 0, 0x11, 0x11], frames.Take(12).Select(f => Control(f, 3)));
        Assert.Equal(0, Control(frames[1]));
        Assert.Equal(0x11, Control(frames[2]));
        Assert.Equal(Frequency(52), Pitch(frames[10], 3));
    }
}
