namespace C64Kit.Sid;

public sealed record EffectPart(int Wave, int Ad, int Sr, int Pitch, int Slide, int Frames);

public sealed record Effect(string Name, int Importance, List<EffectPart> Parts);

/// <summary>Reads effects.txt and writes effects.grousy.</summary>
public static class Effects
{
    public const int Max = 255;                     // number 0 is no effect
    public const int MaxParts = 256;

    // What effects.grousy uses for itself.
    private static readonly string[] Tables = ["COUNT", "IMPORTANCE", "FIRST", "WAVE", "AD", "SR", "PITCH", "SLIDE", "FRAMES", "MORE"];

    public static List<Effect> Parse(IEnumerable<SourceLine> lines, Errors errors)
    {
        var list = new List<Effect>();
        Place start = default;                      // of the effect that is being read
        int partLines = 0, allParts = 0;
        foreach (SourceLine line in lines)
        {
            List<Word> words = line.Words();
            if (words[0].Place.Column == 1)
            {
                CheckParts();
                start = words[0].Place;
                partLines = 0;
                list.Add(ReadEffect(words, list, errors));
                if (list.Count == Max + 1) errors.Add(start, $"This is effect {Max + 1}, and {Max} is the most. Remove one");
                continue;
            }
            partLines++;
            if (++allParts == MaxParts + 1) errors.Add(words[0].Place, $"This is part {MaxParts + 1} of the file, and {MaxParts} is the most. Remove one");
            if (list.Count == 0)
            {
                if (allParts == 1) errors.Add(words[0].Place, "This part belongs to no effect. Write the effect's name and importance above it, in the first column: BOOM 3");
            }
            else if (ReadPart(words, errors) is { } part) list[^1].Parts.Add(part);
        }
        CheckParts();
        return list;

        void CheckParts()
        {
            if (list.Count > 0 && partLines == 0)
                errors.Add(start, "This effect has no parts. Write at least one line under it that starts with a space: noise 09 00 60 -4 13");
        }
    }

    private static Effect ReadEffect(List<Word> words, List<Effect> before, Errors errors)
    {
        string name = words[0].Text;
        int importance = 0;
        if (Names.CheckGrousy(words[0], "an effect", errors))
        {
            if (Tables.Contains(name)) errors.Add(words[0].Place, $"The module of the effects uses the name '{name}' itself. Use another name for the effect");
            else if (before.Exists(e => e.Name == name)) errors.Add(words[0].Place, $"The effect '{name}' is already in this file. Use another name");
        }
        if (words.Count == 1) errors.Add(words[0].Place, $"The effect '{name}' has no importance. Write a number from 1 to 255 after its name");
        else if (Numbers.Read(words[1], "importance", 1, 255, errors, out importance) && words.Count > 2)
            errors.Add(words[2].Place, $"'{words[2].Text}' comes after the importance. Remove it, or start a new line for the effect's part");
        return new Effect(name, importance, []);
    }

    private static EffectPart? ReadPart(List<Word> words, Errors errors)
    {
        if (words.Count != 6)
        {
            errors.Add(words[Math.Min(words.Count, 7) - 1].Place, $"A part has 6 values, and this one has {words.Count}. Write wave, ad, sr, pitch, slide and frames: noise 09 00 60 -4 13");
            return null;
        }
        bool read = Waves.Read(words[0], errors, out int wave)
            & Numbers.ReadHex(words[1], "ad", errors, out int ad)
            & Numbers.ReadHex(words[2], "sr", errors, out int sr)
            & Numbers.Read(words[3], "pitch", 0, 255, errors, out int pitch)
            & Numbers.Read(words[4], "slide", -128, 127, errors, out int slide)
            & Numbers.Read(words[5], "frames", 1, 255, errors, out int frames);
        return read ? new EffectPart(wave, ad, sr, pitch, slide, frames) : null;
    }

    public static string Write(List<Effect> list, string source)
    {
        var parts = new List<(EffectPart Part, bool More)>();
        var first = new List<int> { 0 };            // number 0 is no effect
        foreach (Effect effect in list)
        {
            first.Add(parts.Count);
            for (int i = 0; i < effect.Parts.Count; i++) parts.Add((effect.Parts[i], i < effect.Parts.Count - 1));
        }
        // At least one entry, a silent one, so that 'sound' compiles.
        if (parts.Count == 0) parts.Add((new EffectPart(0, 0, 0, 0, 0, 1), false));

        var module = new ModuleWriter(source);
        module.Constant("COUNT", list.Count);
        for (int i = 0; i < list.Count; i++) module.Constant(list[i].Name, i + 1);
        module.Table("IMPORTANCE", [0, .. list.Select(e => e.Importance)]);
        module.Table("FIRST", first);
        module.Table("WAVE", parts.Select(p => p.Part.Wave));
        module.Table("AD", parts.Select(p => p.Part.Ad));
        module.Table("SR", parts.Select(p => p.Part.Sr));
        module.Table("PITCH", parts.Select(p => p.Part.Pitch));
        module.Table("SLIDE", parts.Select(p => p.Part.Slide));
        module.Table("FRAMES", parts.Select(p => p.Part.Frames));
        module.Table("MORE", parts.Select(p => p.More ? 1 : 0));
        return module.ToString();
    }
}
