namespace C64Kit.Tests;

/// <summary>What the tests of modules/sound.grousy share.</summary>
public static class Sound
{
    public const double Pal = 985248, Ntsc = 1022727;
    public const string Song = "sound.song(addr(song_test.s))";
    public const string TwoEffects = """
        LOW 2
          tri 04 00 40 1 4
        ALSO 2
          tri 05 00 45 0 4
        HIGH 5
          saw 06 00 50 -2 3
          noise 07 00 60 0 2
        """;

    public static Kit Music(string instruments, string song, string effects = "") =>
        new Kit().With("instruments.txt", instruments).With("test.txt", "song s\n" + song).With("effects.txt", effects);

    /// <summary>The pitch of a note, 0 = C in octave 0, 57 = A in octave 4, as the SID has it.</summary>
    public static int Frequency(int note, double clock = Pal) =>
        Math.Min(65535, (int)Math.Round(440 * Math.Pow(2, (note - 57) / 12.0) * 16777216 / clock, MidpointRounding.AwayFromZero));

    public static int Pitch(byte[] frame, int voice = 1) => frame[voice * 7 - 7] | frame[voice * 7 - 6] << 8;
    public static int Control(byte[] frame, int voice = 1) => frame[voice * 7 - 3];
    public static bool Gate(byte[] frame, int voice = 1) => (Control(frame, voice) & 1) != 0;
}
