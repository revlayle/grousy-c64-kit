namespace C64Kit.Songs;

/// <summary>A song as the notation says it, for any machine. Lengths are in sixteenths.</summary>
public sealed record Song(string Name, int Tempo, IReadOnlyList<IReadOnlyList<VoiceEvent>> Voices);

public abstract record VoiceEvent;

/// <summary>A note from 0 (C in octave 0) to 95 (B in octave 7).</summary>
public sealed record Note(int Pitch, int Length) : VoiceEvent;

public sealed record Rest(int Length) : VoiceEvent;

/// <summary>Makes the note or rest before it longer.</summary>
public sealed record Hold(int Length) : VoiceEvent;

public sealed record UseInstrument(string Name) : VoiceEvent;

public sealed record RepeatStart(int Times) : VoiceEvent;

public sealed record RepeatEnd : VoiceEvent;

/// <summary>Where the voice goes on after its end. Without one it stops there.</summary>
public sealed record LoopStart : VoiceEvent;
