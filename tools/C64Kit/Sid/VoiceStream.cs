using C64Kit.Songs;

namespace C64Kit.Sid;

/// <summary>
/// Writes a voice as the bytes that modules/sound.grousy plays:
/// 0-95 a note; 96 a rest; 97 the note goes on; $80 + n: the notes after it last n + 1 sixteenths; $C0 + i: instrument i;
/// $E0 n: what follows, up to $E1, plays n times; $FE low high: go on at that offset; $FF: the end, silence.
/// </summary>
public static class VoiceStream
{
    public static List<int> Encode(IReadOnlyList<VoiceEvent> events, IReadOnlyList<Instrument> instruments)
    {
        var bytes = new List<int>();
        int? length = null;                         // what the stream has set, null where it can come from two places
        int? loop = null;
        foreach (VoiceEvent e in events)
        {
            switch (e)
            {
                case Note note: Add(note.Length, note.Pitch); break;
                case Rest rest: Add(rest.Length, 96); break;
                case Hold hold: Add(hold.Length, 97); break;
                case UseInstrument use: bytes.Add(0xC0 | instruments.TakeWhile(i => i.Name != use.Name).Count()); break;
                case RepeatStart repeat: bytes.AddRange([0xE0, repeat.Times]); length = null; break;
                case RepeatEnd: bytes.Add(0xE1); length = null; break;
                case LoopStart: loop = bytes.Count; length = null; break;
            }
        }
        if (loop is { } to) bytes.AddRange([0xFE, to & 255, to >> 8]);
        else bytes.Add(0xFF);
        return bytes;

        void Add(int sixteenths, int value)
        {
            if (sixteenths != length) bytes.Add(0x80 | sixteenths - 1);
            length = sixteenths;
            bytes.Add(value);
        }
    }

    /// <summary>The module of a file of songs. A song is its tempo and the addresses of its three streams.</summary>
    public static string WriteModule(IEnumerable<Song> songs, IReadOnlyList<Instrument> instruments, string source)
    {
        var module = new ModuleWriter(source);
        foreach (Song song in songs)
        {
            // A name in the text file never starts with '_', so these cannot be the name of another song.
            string[] voices = [.. Enumerable.Range(1, 3).Select(v => $"_{song.Name}_v{v}")];
            for (int v = 0; v < 3; v++) module.Table(voices[v], Encode(song.Voices[v], instruments), isPrivate: true);
            module.Line($"data {song.Name}: [u8; 7] = [{song.Tempo}, {string.Join(", ", voices.Select(v => $"addr({v}).lo, addr({v}).hi"))}]");
        }
        return module.ToString();
    }
}
