namespace C64Kit.Songs;

public enum TokenKind
{
    Note, Rest, Tie, Length, Octave, Up, Down, Instrument, Open, Close, Loop,
    /// <summary>Text that could not be read, and was reported. What follows in the voice is not known.</summary>
    Bad,
}

/// <summary>
/// One sign of the notation. Value is a note's semitone in its octave, an octave, or a number of times; Name is an
/// instrument, or a note as written. Length is in sixteenths, 0 when none is given; Dotted is a dot without a number.
/// </summary>
public readonly record struct Token(TokenKind Kind, Place Place, int Value = 0, string Name = "", int Length = 0, bool Dotted = false);

/// <summary>Splits a line of notes into tokens. A pattern's name becomes the pattern's own tokens, with their places.</summary>
public sealed class Tokenizer(IReadOnlyDictionary<string, List<Token>> patterns, Func<string, bool> isInstrument, Errors errors)
{
    private SourceLine line = null!;
    private string text = "";
    private int at;

    /// <summary>The tokens of a line from an index on. It stops at the first mistake, with a Bad token.</summary>
    public List<Token> Read(SourceLine source, int from)
    {
        line = source;
        text = source.Text;
        at = from;
        var tokens = new List<Token>();
        while (at < text.Length)
        {
            if (SourceLine.IsSpace(text[at]) || text[at] == '|') { at++; continue; }
            if (text[at] == '$')
            {
                int start = at++;
                string name = Name();
                if (patterns.TryGetValue(name, out var pattern)) { tokens.AddRange(pattern); continue; }
                errors.Add(line.At(start), $"There is no pattern '{name}' above this line. Define it first: {(name == "" ? "name" : name)} = c4 d4");
                tokens.Add(new Token(TokenKind.Bad, line.At(start)));
                return tokens;
            }
            Token token = Next();
            tokens.Add(token);
            if (token.Kind == TokenKind.Bad) return tokens;
        }
        return tokens;
    }

    private Token Next()
    {
        int start = at;
        Place place = line.At(start);
        char c = text[at++];
        switch (c)
        {
            case '<': return new Token(TokenKind.Down, place);
            case '>': return new Token(TokenKind.Up, place);
            case '[': return new Token(TokenKind.Open, place);
            case ':': return new Token(TokenKind.Loop, place);
            case '@':
            {
                string name = Name();
                if (name == "") return Bad(place, "'@' has no instrument after it. Write its name: @lead");
                if (!isInstrument(name)) errors.Add(place, $"There is no instrument '{name}' in instruments.txt. Add it there, or correct the name");
                return new Token(TokenKind.Instrument, place, Name: name);
            }
            case 'o':
                return Number() is >= 0 and <= 7 and int octave
                    ? new Token(TokenKind.Octave, place, octave)
                    : Bad(place, $"'{text[start..at]}' is not an octave. Use o0 to o7");
            case ']':
                return Number() is >= 1 and <= 255 and int times
                    ? new Token(TokenKind.Close, place, times)
                    : Bad(place, $"'{text[start..at]}' does not say how often to play the part. Write a number from 1 to 255: ]2");
            case 'l': return WithLength(new Token(TokenKind.Length, place), start, needed: true);
            case '^': return WithLength(new Token(TokenKind.Tie, place), start);
            case 'r': return WithLength(new Token(TokenKind.Rest, place), start);
            case >= 'a' and <= 'g':
                int semitone = c switch { 'c' => 0, 'd' => 2, 'e' => 4, 'f' => 5, 'g' => 7, 'a' => 9, _ => 11 };
                if (at < text.Length && text[at] is '+' or '-') semitone += text[at++] == '+' ? 1 : -1;
                return WithLength(new Token(TokenKind.Note, place, semitone, text[start..at]), start);
            default:
                at = start;
                while (at < text.Length && !SourceLine.IsSpace(text[at])) at++;
                return Bad(place, $"Cannot read '{text[start..at]}'. Use notes (c d e f g a b), rests (r), lengths, o, < >, @instrument, $pattern, [ ], ^ or :");
        }
    }

    /// <summary>Reads the number and the dot after a note, a rest, '^' or 'l'.</summary>
    private Token WithLength(Token token, int start, bool needed = false)
    {
        int? number = Number();
        bool dot = at < text.Length && text[at] == '.';
        if (dot) at++;
        if (number == null)
        {
            return needed
                ? Bad(token.Place, "'l' has no length after it. Use 1, 2, 4, 8 or 16: l8")
                : token with { Dotted = dot };
        }
        if (number is not (1 or 2 or 4 or 8 or 16))
            return Bad(token.Place, $"'{text[start..at]}' has a length that does not exist. Use 1, 2, 4, 8 or 16");
        int length = 16 / number.Value;
        if (dot && length == 1)
            return Bad(token.Place, $"'{text[start..at]}': a sixteenth cannot have a dot. Use a length of 1, 2, 4 or 8 with it");
        return token with { Length = dot ? length * 3 / 2 : length };
    }

    private Token Bad(Place place, string message)
    {
        errors.Add(place, message);
        return new Token(TokenKind.Bad, place);
    }

    private string Name()
    {
        int start = at;
        at = Names.End(text, at);
        return text[start..at];
    }

    /// <summary>The number here, null if there is none, -1 if it is too large for any use.</summary>
    private int? Number()
    {
        int start = at;
        while (at < text.Length && char.IsAsciiDigit(text[at])) at++;
        if (at == start) return null;
        return int.TryParse(text[start..at], out int number) ? number : -1;
    }
}
