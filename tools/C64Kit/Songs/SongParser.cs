using System.Globalization;

namespace C64Kit.Songs;

/// <summary>Reads a file of songs. It knows nothing of the machine that plays them.</summary>
public sealed class SongParser
{
    private const int DefaultTempo = 6;
    private static readonly string[] VoiceNames = ["v1", "v2", "v3"];
    private static readonly string[] Reserved = [.. VoiceNames, "song", "tempo"];

    /// <summary>A song while its lines are read.</summary>
    private sealed class Draft(string name)
    {
        public readonly string Name = name;
        public int? Tempo;
        public readonly Dictionary<string, List<Token>> Patterns = [];
        public readonly List<Token>[] Voices = [[], [], []];
        public readonly Place?[] Starts = new Place?[3];        // the first line of each voice
    }

    private readonly IReadOnlyDictionary<string, int>? arpeggios;
    private readonly Errors errors;
    private readonly List<Draft> drafts = [];

    private SongParser(IReadOnlyDictionary<string, int>? arpeggios, Errors errors)
    {
        this.arpeggios = arpeggios;
        this.errors = errors;
    }

    /// <param name="arpeggios">the instruments, each with the semitones that its arpeggio goes above a note; null when
    /// there is no file of instruments, which is an error for each file of songs</param>
    public static List<Song> Parse(IReadOnlyList<SourceLine> lines, IReadOnlyDictionary<string, int>? arpeggios, Errors errors)
    {
        var parser = new SongParser(arpeggios, errors);
        foreach (SourceLine line in lines) parser.ReadLine(line);
        return parser.drafts.ConvertAll(parser.Finish);
    }

    private void ReadLine(SourceLine line)
    {
        List<Word> words = line.Words();
        Word first = words[0];
        int start = first.Place.Column - 1;
        int end = Names.End(line.Text, start);
        int after = end;
        while (after < line.Text.Length && SourceLine.IsSpace(line.Text[after])) after++;
        bool isPattern = end > start && after < line.Text.Length && line.Text[after] == '=';

        if (first.Text == "song" && !isPattern)
        {
            StartSong(words);
            return;
        }
        if (drafts.Count == 0)
        {
            errors.Add(first.Place, "No song has begun here. Write 'song' and its name first: song title");
            drafts.Add(new Draft(""));                          // one message is enough
        }
        Draft song = drafts[^1];
        var tokenizer = new Tokenizer(song.Patterns, name => arpeggios == null || arpeggios.ContainsKey(name), errors);
        int voice = Array.IndexOf(VoiceNames, first.Text);
        if (isPattern)
        {
            string name = line.Text[start..end];
            if (Reserved.Contains(name)) errors.Add(first.Place, $"A pattern cannot have the name '{name}', which has a meaning of its own. Use another name");
            else if (song.Patterns.ContainsKey(name)) errors.Add(first.Place, $"The pattern '{name}' is already in this song. Use another name");
            List<Token> tokens = tokenizer.Read(line, after + 1);
            song.Patterns.TryAdd(name, tokens);
        }
        else if (first.Text == "tempo") ReadTempo(song, words);
        else if (voice >= 0)
        {
            song.Starts[voice] ??= first.Place;
            song.Voices[voice].AddRange(tokenizer.Read(line, end));
        }
        else errors.Add(first.Place, $"Cannot read '{first.Text}'. Begin the line with song, tempo, v1, v2, v3 or a pattern (name = ...)");
    }

    private void StartSong(List<Word> words)
    {
        if (arpeggios == null && drafts.Count == 0)
            errors.Add(words[0].Place, "There are songs but no instruments.txt. Add that file, with a line for each instrument: lead pulse ad 08 sr 98");
        string name = "";
        if (words.Count == 1) errors.Add(words[0].Place, "The song has no name. Write one: song title");
        else if (words.Count > 2) errors.Add(words[2].Place, $"'{words[2].Text}' comes after the song's name. Use one word as the name");
        else if (Names.CheckGrousy(words[1], "a song", errors))
        {
            name = words[1].Text;
            if (drafts.Exists(d => d.Name == name)) errors.Add(words[1].Place, $"The song '{name}' is already in this file. Use another name");
        }
        drafts.Add(new Draft(name));
    }

    private void ReadTempo(Draft song, List<Word> words)
    {
        if (song.Tempo != null) errors.Add(words[0].Place, "This song already has a tempo. Keep only one");
        song.Tempo ??= DefaultTempo;
        if (words.Count == 1) errors.Add(words[0].Place, "'tempo' has no number after it. Write the frames in a sixteenth, 1 to 255: tempo 6");
        else if (!Numbers.Read(words[1], "tempo", 1, 255, errors, out int tempo)) return;
        else if (words.Count > 2) errors.Add(words[2].Place, $"'{words[2].Text}' comes after the tempo. Remove it");
        else song.Tempo = tempo;
    }

    private Song Finish(Draft draft)
    {
        var known = arpeggios ?? new Dictionary<string, int>();
        VoiceParser[] voices = [.. VoiceNames.Select((name, i) => new VoiceParser(name, draft.Voices[i], known, errors))];
        if (voices.All(v => v.Complete)) CheckLoops(draft, voices);
        return new Song(draft.Name, draft.Tempo ?? DefaultTempo, [.. voices.Select(v => v.Events)]);
    }

    /// <summary>The voices of a song that loops must come to their ':' together, and to their ends.</summary>
    private void CheckLoops(Draft draft, VoiceParser[] voices)
    {
        int[] looping = [.. Enumerable.Range(0, 3).Where(i => voices[i].LoopPlace != null)];
        if (looping.Length == 0) return;
        int first = looping[0];
        for (int i = 0; i < 3; i++)
        {
            if (voices[i].LoopPlace == null && voices[i].HasNotes)
                errors.Add(draft.Starts[i]!.Value, $"{VoiceNames[i]} has no ':', but {VoiceNames[first]} has one. Write ':' in {VoiceNames[i]} where the song goes on after its end");
        }
        if (looping.Any(i => voices[i].LoopLength == 0)) return;        // reported
        Compare("parts before ':'", v => v.IntroLength);
        Compare("loops", v => v.LoopLength);

        void Compare(string what, Func<VoiceParser, long> length)
        {
            foreach (int i in looping)
            {
                if (length(voices[i]) == length(voices[first])) continue;
                string all = string.Join(", ", looping.Select(v => $"{VoiceNames[v]} {Bars(length(voices[v]))}"));
                errors.Add(voices[i].LoopPlace!.Value, $"The voices' {what} have different lengths: {all}. Make them the same");
                return;
            }
        }
    }

    private static string Bars(long sixteenths) =>
        (sixteenths / 16m).ToString("0.####", CultureInfo.InvariantCulture) + (sixteenths == 16 ? " bar" : " bars");
}
