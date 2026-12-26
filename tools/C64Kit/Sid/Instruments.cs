namespace C64Kit.Sid;

/// <summary>An instrument, as modules/sound.grousy has it in its tables.</summary>
public sealed class Instrument(string name)
{
    public readonly string Name = name;
    public int Wave, Ad, Sr, Width, Sweep, Vib, Arp1, Arp2, Slide, Short;
    /// <summary>The first frame is noise.</summary>
    public bool Click;
}

/// <summary>Reads instruments.txt and writes instruments.grousy.</summary>
public static class Instruments
{
    public const int Max = 32;                      // five bits in a voice's stream

    /// <summary>The instruments, also those with a mistake, so that songs do not report them as missing.</summary>
    public static List<Instrument> Parse(IEnumerable<SourceLine> lines, Errors errors)
    {
        var list = new List<Instrument>();
        foreach (SourceLine line in lines)
        {
            List<Word> words = line.Words();
            if (!Names.Check(words[0], "an instrument", errors)) continue;
            var instrument = new Instrument(words[0].Text);
            if (list.Exists(i => i.Name == instrument.Name))
            {
                errors.Add(words[0].Place, $"The instrument '{instrument.Name}' is already in this file. Use another name");
                continue;
            }
            list.Add(instrument);
            if (list.Count == Max + 1) errors.Add(words[0].Place, $"This is instrument {Max + 1}, and {Max} is the most. Remove one");
            if (words.Count == 1) errors.Add(words[0].Place, $"The instrument '{instrument.Name}' has no wave. Write tri, saw, pulse or noise after its name");
            else if (Waves.Read(words[1], errors, out instrument.Wave)) ReadOptions(instrument, words, errors);
        }
        return list;
    }

    /// <summary>Reads what follows the wave, up to the first mistake.</summary>
    private static void ReadOptions(Instrument instrument, List<Word> words, Errors errors)
    {
        var seen = new HashSet<string>();
        for (int at = 2; at < words.Count;)
        {
            Word option = words[at++];
            int values = option.Text switch
            {
                "click" => 0,
                "ad" or "sr" or "width" or "sweep" or "vib" or "slide" or "short" => 1,
                "arp" => 3,
                _ => -1,
            };
            if (values < 0)
            {
                errors.Add(option.Place, $"There is no option '{option.Text}'. Use ad, sr, width, sweep, vib, arp, slide, click or short");
                return;
            }
            if (!seen.Add(option.Text))
            {
                errors.Add(option.Place, $"The option '{option.Text}' is here twice. Remove one");
                return;
            }
            if (at + values > words.Count)
            {
                errors.Add(option.Place, values == 1
                    ? $"The option '{option.Text}' has no value after it. Write one"
                    : "The option 'arp' needs three numbers after it. Write 0 and two more: arp 0 4 7");
                return;
            }
            string name = option.Text;
            bool Number(int index, int min, int max, out int value) => Numbers.Read(words[index], name, min, max, errors, out value);
            bool read = name switch
            {
                "ad" => Numbers.ReadHex(words[at], name, errors, out instrument.Ad),
                "sr" => Numbers.ReadHex(words[at], name, errors, out instrument.Sr),
                "width" => Number(at, 0, 15, out instrument.Width),
                "sweep" => Number(at, -128, 127, out instrument.Sweep),
                "vib" => Number(at, 0, 3, out instrument.Vib),
                "slide" => Number(at, -128, 127, out instrument.Slide),
                "short" => Number(at, 0, 255, out instrument.Short),
                "arp" => StartsWithZero(words[at], errors) && Number(at + 1, 0, 95, out instrument.Arp1) && Number(at + 2, 0, 95, out instrument.Arp2),
                _ => instrument.Click = true,
            };
            if (!read) return;
            at += values;
        }
    }

    private static bool StartsWithZero(Word word, Errors errors)
    {
        if (word.Text == "0") return true;
        errors.Add(word.Place, $"arp: the first number is '{word.Text}', but an arpeggio starts with the note itself. Write 0 there");
        return false;
    }

    /// <summary>How many semitones above a note each instrument goes.</summary>
    public static Dictionary<string, int> Arpeggios(List<Instrument> list) => list.ToDictionary(i => i.Name, i => Math.Max(i.Arp1, i.Arp2));

    /// <param name="used">false when there are no songs: 'sound' then leaves out its music</param>
    public static string Write(List<Instrument> list, bool used, string source)
    {
        // At least one entry, a silent one, so that 'sound' compiles.
        List<Instrument> table = used && list.Count > 0 ? list : [new Instrument("")];
        var module = new ModuleWriter(source);
        module.Constant("COUNT", used ? table.Count : 0);
        module.Table("WAVE", table.Select(i => i.Wave));
        module.Table("AD", table.Select(i => i.Ad));
        module.Table("SR", table.Select(i => i.Sr));
        module.Table("WIDTH", table.Select(i => i.Width));
        module.Table("SWEEP", table.Select(i => i.Sweep));
        module.Table("VIB", table.Select(i => i.Vib));
        module.Table("ARP1", table.Select(i => i.Arp1));
        module.Table("ARP2", table.Select(i => i.Arp2));
        module.Table("SLIDE", table.Select(i => i.Slide));
        module.Table("FIRST", table.Select(i => i.Click ? Waves.Noise | Waves.Gate : i.Wave));
        module.Table("SHORT", table.Select(i => i.Short));
        return module.ToString();
    }
}
