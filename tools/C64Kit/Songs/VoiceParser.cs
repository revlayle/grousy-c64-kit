namespace C64Kit.Songs;

/// <summary>Turns the tokens of one voice into events, and reports the mistakes that need more than one token to see.</summary>
public sealed class VoiceParser
{
    /// <summary>A part that plays more than once: '[ ]', or the song's loop.</summary>
    private sealed class Pass(Place place, int at, string? instrument)
    {
        public readonly Place Place = place;
        public readonly int At = at;                        // the index of its first event
        public readonly string? Instrument = instrument;    // the one that the first pass began with
        public bool? NeedsInstrument;                       // true: a note or a rest comes before the first '@' in it
        public long Length;
    }

    private const int HighestNote = 95;

    private readonly string name;
    private readonly IReadOnlyDictionary<string, int> arpeggios;
    private readonly Errors errors;
    private readonly List<VoiceEvent> events = [];
    private int octave = 4;
    private int defaultLength = 4;
    private string? instrument;
    private bool saidNoInstrument;
    private bool canTie;
    private Pass? part;
    private int depth;
    private Pass? loop;

    /// <summary>False when some of its text could not be read or has no clear meaning, so that its lengths are not known.</summary>
    public bool Complete { get; private set; } = true;
    public bool HasNotes { get; private set; }
    public Place? LoopPlace => loop?.Place;
    /// <summary>The length before ':', in sixteenths.</summary>
    public long IntroLength { get; private set; }
    public long LoopLength => loop?.Length ?? 0;
    public IReadOnlyList<VoiceEvent> Events => events;

    /// <param name="name">v1, v2 or v3, for messages</param>
    /// <param name="arpeggios">for each instrument, how many semitones above a note it goes</param>
    public VoiceParser(string name, IEnumerable<Token> tokens, IReadOnlyDictionary<string, int> arpeggios, Errors errors)
    {
        this.name = name;
        this.arpeggios = arpeggios;
        this.errors = errors;
        foreach (Token token in tokens)
        {
            if (token.Kind == TokenKind.Bad) { Complete = false; return; }
            Read(token);
        }
        if (part != null)
        {
            errors.Add(part.Place, "'[' has no ']'. End the part with ']' and how often to play it: ]2");
            Complete = false;
            return;
        }
        if (loop == null) return;
        if (loop.Length == 0) errors.Add(loop.Place, $"Nothing with a length comes after ':' in {name}, so the song cannot go on there. Write notes or rests after it, or remove it");
        EndPass(loop);
    }

    private void Read(Token token)
    {
        bool tieAllowed = canTie;
        canTie = token.Kind is TokenKind.Note or TokenKind.Rest or TokenKind.Tie || token.Kind == TokenKind.Length && canTie;
        switch (token.Kind)
        {
            case TokenKind.Octave: octave = token.Value; break;
            case TokenKind.Up: octave++; break;
            case TokenKind.Down: octave--; break;
            case TokenKind.Length: defaultLength = token.Length; break;
            case TokenKind.Instrument:
                if (part != null) part.NeedsInstrument ??= false;
                if (loop != null) loop.NeedsInstrument ??= false;
                instrument = token.Name;
                events.Add(new UseInstrument(token.Name));
                break;
            case TokenKind.Note:
                HasNotes = true;
                CheckNote(token);
                Add(token, length => new Note(octave * 12 + token.Value, length));
                break;
            case TokenKind.Rest: Add(token, length => new Rest(length)); break;
            case TokenKind.Tie:
                if (!tieAllowed) errors.Add(token.Place, "'^' has no note or rest directly before it. Write it after the note that it makes longer: c4^8");
                Add(token, length => new Hold(length));
                break;
            case TokenKind.Open:
                if (++depth > 1) { Unclear(token.Place, "'[' is inside another '[ ]'. End the first part before it, or write one of them out"); break; }
                events.Add(new RepeatStart(0));                 // ']' gives the number
                part = new Pass(token.Place, events.Count, instrument);
                break;
            case TokenKind.Close: Close(token); break;
            case TokenKind.Loop:
                if (part != null) { Unclear(token.Place, "':' is inside '[ ]'. Put it before the '[' or after the ']'"); break; }
                if (loop != null) { Unclear(token.Place, $"This is the second ':' in {name}. Keep only one"); break; }
                events.Add(new LoopStart());
                loop = new Pass(token.Place, events.Count, instrument);
                break;
        }
    }

    /// <summary>Reports a mistake after which the voice's lengths are not known, so that they are not compared.</summary>
    private void Unclear(Place place, string message)
    {
        errors.Add(place, message);
        Complete = false;
    }

    private void CheckNote(Token token)
    {
        int pitch = octave * 12 + token.Value;
        if (pitch is < 0 or > HighestNote)
            errors.Add(token.Place, $"'{token.Name}' in octave {octave} is outside octaves 0 to 7. Use another octave");
        else if (instrument != null && arpeggios.TryGetValue(instrument, out int above) && pitch + above > HighestNote)
            errors.Add(token.Place, $"'{token.Name}' in octave {octave} is too high for the arpeggio of '{instrument}', which would go above octave 7. Use a lower octave");
        if (instrument == null && !saidNoInstrument)
        {
            saidNoInstrument = true;
            errors.Add(token.Place, $"This note of {name} has no instrument. Write one before it: @lead");
        }
    }

    private void Add(Token token, Func<int, VoiceEvent> make)
    {
        int length = token.Length != 0 ? token.Length : defaultLength;
        if (token.Dotted)
        {
            if (length % 2 != 0) Unclear(token.Place, "The length that 'l' gave cannot have another dot. Write the length with the note: c8.");
            length = length * 3 / 2;
        }
        events.Add(make(length));
        if (part != null)
        {
            part.Length += length;
            part.NeedsInstrument ??= true;
        }
        else Count(length);
        if (loop != null) loop.NeedsInstrument ??= true;
    }

    private void Count(long length)
    {
        if (loop != null) loop.Length += length; else IntroLength += length;
    }

    private void Close(Token token)
    {
        if (depth == 0) { Unclear(token.Place, "']' has no '[' before it. Write '[' where the part begins, or remove the ']'"); return; }
        if (--depth > 0) return;                                // of a '[' that was reported
        if (part!.Length == 0) Unclear(part.Place, "Nothing with a length is in this '[ ]'. Write notes or rests in it, or remove it");
        events[part.At - 1] = new RepeatStart(token.Value);
        EndPass(part);
        events.Add(new RepeatEnd());
        Count(part.Length * token.Value);
        part = null;
    }

    /// <summary>
    /// Every pass is the same: when another instrument plays at the end than at the start, the part begins by choosing
    /// the first one again. A part that chooses one before its first note or rest does not need it.
    /// </summary>
    private void EndPass(Pass pass)
    {
        if (pass.NeedsInstrument == true && pass.Instrument != null && pass.Instrument != instrument)
            events.Insert(pass.At, new UseInstrument(pass.Instrument));
    }
}
