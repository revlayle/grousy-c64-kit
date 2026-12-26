using System.Text;

namespace C64Kit.Sid;

/// <summary>Writes the text of a Grousy module that holds constants and tables of bytes.</summary>
public sealed class ModuleWriter
{
    private readonly StringBuilder text = new();

    /// <param name="source">what it is made from: "front.txt"</param>
    public ModuleWriter(string source) =>
        Line($"// Made by c64kit from {source}. Do not edit it: change the text file and run c64kit again.");

    public void Constant(string name, int value) => Line($"const {name} = {value}");

    /// <summary>A table of bytes. A negative number is written as the byte that has its bits.</summary>
    public void Table(string name, IEnumerable<int> values, bool isPrivate = false) =>
        Line($"{(isPrivate ? "private " : "")}data {name}: [u8; _] = [{string.Join(", ", values.Select(v => v & 255))}]");

    public void Line(string line) => text.Append(line).Append('\n');

    public override string ToString() => text.ToString();
}
