using System.Globalization;

namespace C64Kit;

/// <summary>Numbers in the text files, with their ranges.</summary>
public static class Numbers
{
    /// <summary>Reads a decimal number, or reports why it is none. 'what' is what the number is for: "width".</summary>
    public static bool Read(Word word, string what, int min, int max, Errors errors, out int value)
    {
        bool isNumber = int.TryParse(word.Text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value) && word.Text[0] != '+';
        if (isNumber && value >= min && value <= max) return true;
        bool digits = word.Text.TrimStart('-').All(char.IsAsciiDigit) && word.Text.Trim('-') != "";
        errors.Add(word.Place, $"{what}: '{word.Text}' {(digits ? "is out of range" : "is not a number")}. Use a number from {min} to {max}");
        return false;
    }

    /// <summary>Reads a byte of two hex digits, as the SID's envelopes are written.</summary>
    public static bool ReadHex(Word word, string what, Errors errors, out int value)
    {
        value = 0;
        if (word.Text.Length == 2 && word.Text.All(char.IsAsciiHexDigit))
        {
            value = Convert.ToInt32(word.Text, 16);
            return true;
        }
        errors.Add(word.Place, $"{what}: '{word.Text}' is not two hex digits. Use 00 to FF");
        return false;
    }
}
