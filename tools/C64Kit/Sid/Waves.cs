namespace C64Kit.Sid;

/// <summary>The SID's waveforms, as the bits of a voice's control register.</summary>
public static class Waves
{
    /// <summary>The bit that starts a note's attack. Without it the note is released.</summary>
    public const int Gate = 1;
    public const int Noise = 0x80;

    /// <summary>Reads a waveform and gives it with the gate bit.</summary>
    public static bool Read(Word word, Errors errors, out int wave)
    {
        wave = Gate | word.Text switch { "tri" => 0x10, "saw" => 0x20, "pulse" => 0x40, "noise" => Noise, _ => 0 };
        if (wave != Gate) return true;
        errors.Add(word.Place, $"There is no wave '{word.Text}'. Use tri, saw, pulse or noise");
        return false;
    }
}
