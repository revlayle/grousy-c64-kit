using C64Kit.Songs;

namespace C64Kit.Sid;

/// <summary>c64kit music: a folder of text files to the Grousy modules that modules/sound.grousy plays.</summary>
public static class MusicCommand
{
    private const string InstrumentsFile = "instruments.txt";
    private const string EffectsFile = "effects.txt";

    /// <summary>Returns the exit code. Nothing is written when there is a mistake in any file.</summary>
    public static int Run(string musicFolder, string outputFolder, TextWriter error)
    {
        if (!Directory.Exists(musicFolder)) return Fail($"There is no music folder '{musicFolder}'. Give the folder that has the .txt files");
        if (!Directory.Exists(outputFolder)) return Fail($"There is no output folder '{outputFolder}'. Give the folder that has the game's sound.grousy");

        var errors = new Errors();
        List<SourceLine>? instrumentLines = null, effectLines = null;
        var songFiles = new List<(string Name, List<SourceLine> Lines)>();
        foreach (string path in Directory.GetFiles(musicFolder, "*.txt").Order(StringComparer.Ordinal))
        {
            string file = Path.GetFileName(path);
            List<SourceLine> lines = SourceFile.Read(path, errors);
            if (Is(InstrumentsFile)) instrumentLines = lines;
            else if (Is(EffectsFile)) effectLines = lines;
            else
            {
                string name = Path.GetFileNameWithoutExtension(path);
                Names.CheckGrousy(new Word(name, new Place(path, 1, 1)), "a file of songs", errors);
                songFiles.Add((name, lines));
            }

            // With capitals it is not a file of songs either: that would give errors that are hard to understand.
            bool Is(string expected)
            {
                if (!file.Equals(expected, StringComparison.OrdinalIgnoreCase)) return false;
                if (file != expected) errors.Add(new Place(path, 1, 1), $"The name of this file has capitals. Rename it to {expected}");
                return true;
            }
        }

        List<Instrument> instruments = Instruments.Parse(instrumentLines ?? [], errors);
        List<Effect> effects = Effects.Parse(effectLines ?? [], errors);
        var arpeggios = instrumentLines == null ? null : Instruments.Arpeggios(instruments);
        List<(string Name, List<Song> Songs)> songs = songFiles.ConvertAll(f => (f.Name, SongParser.Parse(f.Lines, arpeggios, errors)));

        if (errors.Any)
        {
            foreach (string line in errors.Lines()) error.WriteLine(line);
            return 1;
        }

        bool anySong = songs.Exists(f => f.Songs.Count > 0);
        Write("instruments", Instruments.Write(instruments, anySong, Source(InstrumentsFile, instrumentLines)));
        Write("effects", Effects.Write(effects, Source(EffectsFile, effectLines)));
        foreach (var (name, list) in songs) Write($"song_{name}", VoiceStream.WriteModule(list, instruments, $"{name}.txt"));
        return 0;

        void Write(string module, string text) => File.WriteAllText(Path.Combine(outputFolder, $"{module}.grousy"), text);

        int Fail(string message)
        {
            error.WriteLine($"c64kit: error: {message}");
            return 1;
        }
    }

    private static string Source(string file, List<SourceLine>? lines) => lines == null ? $"{file}, which is not there" : file;
}
