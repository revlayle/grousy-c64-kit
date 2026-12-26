using static C64Kit.Tests.Sound;

namespace C64Kit.Tests;

/// <summary>stop(), and the build for NTSC.</summary>
public class SoundControlTests
{
    [Fact]
    public void Stop_is_silence_at_once_and_after()
    {
        using Kit kit = Music("a tri", "v1 @a c1\nv2 @a c1\nv3 @a c1", TwoEffects);
        byte[][] frames = kit.Play(20, (0, Song), (4, "sound.play(effects.HIGH)"), (6, "sound.play(effects.LOW); sound.song(addr(song_test.s)); sound.stop()"));
        Assert.NotEqual(0, Control(frames[5]));
        Assert.All(frames.Skip(6), f => Assert.All(f, r => Assert.Equal(0, r)));
    }

    [Fact]
    public void A_song_and_an_effect_start_after_stop_in_the_same_frame()
    {
        using Kit kit = Music("a tri", "v1 @a c1\nv3 @a c1", TwoEffects);
        byte[][] frames = kit.Play(8, (0, Song), (2, "sound.play(effects.HIGH)"), (4, "sound.stop(); sound.song(addr(song_test.s)); sound.play(effects.LOW)"));
        Assert.Equal(0x11, Control(frames[4]));
        Assert.Equal(40, Pitch(frames[4], 3) >> 8);             // LOW: HIGH, which is more important, was forgotten
        Assert.Equal(15, frames[4][24]);
    }

    [Fact]
    public void Stop_works_when_tick_interrupts_it_at_any_point()
    {
        // tick() runs in an interrupt at a different place of the main loop each time. After each stop() all stays silent.
        using Kit kit = Music("a tri", "tempo 1\nv1 @a : c16\nv2 @a : c16\nv3 @a : c16", TwoEffects);
        Assert.Empty(kit.Convert());
        var (dumps, result) = kit.Run("""
            import c64
            import sound
            import effects
            import song_test
            const SID: ptr u8 = $D400
            var ticks: u8
            var bad: u8
            interrupt fn irq() { sound.tick(); ticks += 1 }
            fn wait(n: u8) {
                for _ in 0..n {
                    var now: u8 = ticks
                    while ticks == now { }
                }
            }
            fn main() {
                c64.kernal_off()
                c64.set_irq(addr(irq))
                c64.interrupts_on()
                for i in 0..200 {
                    sound.song(addr(song_test.s))
                    sound.play(effects.HIGH)
                    wait(1)
                    for _ in 0..i { }
                    sound.play(effects.LOW)
                    sound.stop()
                    wait(1)
                    for r in 0..25 { if SID[r] != 0 { bad += 1 } }
                }
            }
            """, "--irq", "2503", "--dump", "bad", "--dump", "ticks");
        Assert.Equal(0, dumps[0][0]);
        Assert.True(result.GetProperty("interrupts").GetInt32() > 400);
    }

    [Fact]
    public void On_NTSC_the_notes_keep_their_pitch()
    {
        using Kit kit = Music("a tri", "tempo 1\nv1 @a " + string.Concat(Enumerable.Range(0, 8).Select(o => $"o{o} l16 c c+ d d+ e f f+ g g+ a a+ b ")));
        byte[][] pal = kit.Play(96, (0, Song));
        byte[][] ntsc = [.. kit.PlayWith("(NTSC = true)", 120, (0, Song)).Where((_, t) => t % 6 != 5)];
        Assert.Equal(Enumerable.Range(0, 96).Select(n => Frequency(n)), pal.Select(f => Pitch(f)));
        Assert.Equal(Enumerable.Range(0, 96).Select(n => Frequency(n, Ntsc)), ntsc.Take(96).Select(f => Pitch(f)));
    }

    [Fact]
    public void On_NTSC_every_sixth_tick_does_nothing()
    {
        using Kit kit = Music("a pulse sweep 1", "v1 @a c1", TwoEffects);
        (int, string)[] events = [(0, Song), (1, "sound.play(effects.HIGH)")];
        byte[][] pal = kit.Play(50, events), ntsc = kit.PlayWith("(NTSC = true)", 60, events);
        for (int t = 0; t < 60; t++)
        {
            if (t % 6 == 5) Assert.Equal(ntsc[t - 1], ntsc[t]);
            else Assert.Equal(pal[t - t / 6][2..], ntsc[t][2..]);       // all but the pitch of the note
        }
    }
}
