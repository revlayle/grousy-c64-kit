using System.Text;

namespace C64Kit;

/// <summary>A place in a text file. Line and column count from 1.</summary>
public readonly record struct Place(string File, int Line, int Column);

/// <summary>A word of a line, and where it is.</summary>
public readonly record struct Word(string Text, Place Place);

/// <summary>One line of a text file without its comment, and never empty.</summary>
public sealed record SourceLine(string File, int Number, string Text)
{
    public Place At(int index) => new(File, Number, index + 1);

    /// <summary>The words from an index on. Spaces and tabs separate them.</summary>
    public List<Word> Words(int from = 0)
    {
        var words = new List<Word>();
        int i = from;
        while (true)
        {
            while (i < Text.Length && IsSpace(Text[i])) i++;
            if (i == Text.Length) return words;
            int start = i;
            while (i < Text.Length && !IsSpace(Text[i])) i++;
            words.Add(new Word(Text[start..i], At(start)));
        }
    }

    public static bool IsSpace(char c) => c is ' ' or '\t';
}

/// <summary>Reads the text files that a person edits: UTF-8, where ';' starts a comment.</summary>
public static class SourceFile
{
    public static List<SourceLine> Read(string path, Errors errors)
    {
        byte[] bytes = File.ReadAllBytes(path);
        var utf8 = new UTF8Encoding(false, throwOnInvalidBytes: true);
        var lines = new List<SourceLine>();
        int start = bytes.AsSpan().StartsWith(Encoding.UTF8.Preamble) ? 3 : 0;
        for (int number = 1; start < bytes.Length; number++)
        {
            int end = Array.IndexOf(bytes, (byte)'\n', start);
            if (end < 0) end = bytes.Length;
            try
            {
                string text = utf8.GetString(bytes, start, end - start).Split(';')[0].TrimEnd(' ', '\t', '\r');
                if (text != "") lines.Add(new SourceLine(path, number, text));
            }
            catch (DecoderFallbackException e)
            {
                int column = Encoding.UTF8.GetString(bytes, start, e.Index).Length + 1;
                errors.Add(new Place(path, number, column), "This is not UTF-8 text. Save the file as UTF-8");
            }
            start = end + 1;
        }
        return lines;
    }
}
