using System.Text.RegularExpressions;
using static C64Kit.Tests.Sound;

namespace C64Kit.Tests;

/// <summary>What is in the program.</summary>
public class SoundProgramTests
{
    [Fact]
    public void Music_or_effects_that_are_not_there_are_not_in_the_program()
    {
        const string instruments = "a tri vib 1";
        using Kit both = Music(instruments, "v1 @a c1", TwoEffects);
        using Kit noEffects = Music(instruments, "v1 @a c1");
        using Kit noSongs = new Kit().With("instruments.txt", instruments).With("effects.txt", TwoEffects);
        using Kit nothing = new();
        string[] music = ["sound.playing", "sound.note", "sound.NOTE", "sound.sing", "sound.event", "sound.new_song", "instruments.WAVE"];
        string[] effects = ["sound.fx_rank", "sound.fx_left", "sound.start_part", "sound.ask", "effects.WAVE", "effects.IMPORTANCE"];
        Assert.Equal([.. music, .. effects], Used(both));
        Assert.Equal(music, Used(noEffects));
        Assert.Equal(effects, Used(noSongs));
        Assert.Empty(Used(nothing));

        // Which of the names have code, a variable or a table in the program.
        string[] Used(Kit kit)
        {
            Assert.Empty(kit.Convert());
            kit.CopySound();
            bool songs = File.Exists(Path.Combine(kit.Folder, "song_test.grousy"));
            string start = songs ? Song : "sound.song($C000)";
            File.WriteAllText(Path.Combine(kit.Folder, "main.grousy"), $$"""
                import sound
                {{(songs ? "import song_test" : "")}}
                fn main() { {{start}}; sound.play(1); sound.stop(); sound.tick() }
                """);
            string output = kit.Grousy("--target", "c64", "--warnings-as-errors", "main.grousy");
            Assert.True(File.Exists(Path.Combine(kit.Folder, "main.vs")), output);
            string labels = kit.Read("main.vs");
            return [.. music.Concat(effects).Where(name => Regex.IsMatch(labels, $@"\.{Regex.Escape(name)}\s*$", RegexOptions.Multiline))];
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void The_effects_voice_must_exist(int voice)
    {
        using Kit kit = Music("a tri", "v1 @a c1");
        Assert.Empty(kit.Convert());
        kit.CopySound();
        File.WriteAllText(Path.Combine(kit.Folder, "main.grousy"), $"import sound(EFFECT_VOICE = {voice})\nfn main() {{ sound.tick() }}\n");
        Assert.Contains("EFFECT_VOICE must be 1, 2 or 3", kit.Grousy("--target", "c64", "main.grousy"));
    }
}
