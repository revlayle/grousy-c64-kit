namespace C64Kit;

/// <summary>The mistakes found in a run. A message says what is wrong, then how to fix it.</summary>
public sealed class Errors
{
    private readonly List<(Place Place, string Message)> all = [];

    public bool Any => all.Count > 0;

    public void Add(Place place, string message) => all.Add((place, message));

    /// <summary>In the order of the files, and only the first mistake of each line.</summary>
    public IEnumerable<string> Lines() => all
        .GroupBy(e => (e.Place.File, e.Place.Line))
        .Select(line => line.MinBy(e => e.Place.Column))
        .OrderBy(e => e.Place.File, StringComparer.Ordinal).ThenBy(e => e.Place.Line)
        .Select(e => $"{e.Place.File}:{e.Place.Line}:{e.Place.Column}: error: {e.Message}");
}
