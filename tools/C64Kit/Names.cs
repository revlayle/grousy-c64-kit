namespace C64Kit;

/// <summary>Names in the text files: a letter, then letters, digits and '_'.</summary>
public static class Names
{
    // Grousy 0.5.0's keywords (its Lexer.cs). ConverterTests asks the compiler about each.
    public static readonly IReadOnlySet<string> Keywords = new HashSet<string>
    {
        "as", "asm", "assert", "break", "const", "continue", "data", "else", "export", "false", "fn", "for", "if",
        "implements", "import", "in", "inline", "interrupt", "keeps", "linear", "match", "module", "noinit", "private",
        "return", "struct", "true", "using", "var", "volatile", "while", "zp",
    };

    public static bool IsStart(char c) => char.IsAsciiLetter(c);

    public static bool IsPart(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';

    /// <summary>The index after the name that starts at 'start', or 'start' if none does.</summary>
    public static int End(string text, int start)
    {
        if (start >= text.Length || !IsStart(text[start])) return start;
        int i = start + 1;
        while (i < text.Length && IsPart(text[i])) i++;
        return i;
    }

    /// <summary>Reports a word that is not a name. 'what' is the kind of name: "song".</summary>
    public static bool Check(Word word, string what, Errors errors)
    {
        if (word.Text != "" && End(word.Text, 0) == word.Text.Length) return true;
        errors.Add(word.Place, $"'{word.Text}' is not a name for {what}. Use a letter, then letters, digits or '_'");
        return false;
    }

    /// <summary>As Check, for a name that becomes a name in Grousy.</summary>
    public static bool CheckGrousy(Word word, string what, Errors errors)
    {
        if (!Check(word, what, errors)) return false;
        if (!Keywords.Contains(word.Text)) return true;
        errors.Add(word.Place, $"'{word.Text}' is a keyword of Grousy. Use another name for {what}");
        return false;
    }
}
