# Design

How each module and file format works. The spec session owns this file. Reasons are in `docs/decisions.md`.

## 1. Repository

```
tools/C64Kit/          the converter program, c64kit (C#, .NET 10)
tests/C64Kit.Tests/    xunit tests of the converter, the modules, the examples and the starter
modules/               the Grousy modules, the only copy that is edited
examples/<name>/       step examples
starter/               a project to copy
GrousyC64Kit.slnx
```

- **Packages:** `Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`, `coverlet.collector`, in Grousy's versions. `c64kit` itself uses none.
- **Copies of modules.** Grousy finds a module in its library or beside the file that imports it. So each example, and the starter, has its own copy of the modules it uses, committed. A test checks that each copy is byte for byte the file in `modules/`.
- **What `c64kit` writes is not committed** (`.gitignore`), except as expected output in tests. The starter, and each example that uses `c64kit`, has a `.gitignore` of its own for this and for `build/`, since a person's copy needs it too.
- **`.gitattributes`** gives `*.grousy` and `*.sh` LF line ends in every checkout, and `*.bat` CRLF: the copies of a module must be the same bytes, and a shell cannot read a script with CRLF.

### Grousy's version

The engine and the converter need Grousy 0.5.0. The examples and the starter need `joystick`, which is newer: until the next release, a build of Grousy's `main`. `README.md` says what the kit is for, that Grousy is separate (a release, or built from source), and which version is needed.

### Tests that run a program

Tests run the `grousy` program, not its source code. They take it from the environment variable `GROUSY` (a path), or else from `PATH`; if there is none, they fail with a message that says so. They are never skipped silently.

A sound test is a small Grousy program that calls `tick` N times and after each call copies `$D400`-`$D418` to a buffer. The test runs it with `grousy run --json --dump` and reads the buffer. The emulator has no SID, so these addresses are plain RAM there. This shows the registers as each frame leaves them, not the order of the writes within a frame.

## 2. `c64kit`

One program with a command for each kind of file. Kit 1 has one command:

```
c64kit music <music folder> <output folder>
```

- **Reads** every `.txt` file in the music folder (not its subfolders): `instruments.txt`, `effects.txt`, and every other one as a file of songs.
- **Writes** ordinary Grousy modules to the output folder, which must be the folder that holds the game's `sound.grousy`: `instruments.grousy`, `effects.grousy`, and `song_<file>.grousy` for each file of songs. The first line of each says that `c64kit` made it, from which file, and not to edit it.
- **Always writes `instruments.grousy` and `effects.grousy`,** also when their text files are missing or empty, since `sound` imports them (3.3).
- **Deletes nothing.** The module of a song file that was removed stays until the person deletes it.
- **Errors** go to standard error as `<file>:<line>:<column>: error: <what is wrong>. <how to fix it>`, as the compiler's do. One run reports the mistakes of all files, at most one for each line. If there is an error, nothing is written and the exit code is 1. Otherwise it is 0.
- **A music folder that does not exist** is an error without a line.
- **`instruments.txt` or `effects.txt` with capitals in its name** is an error on every system, which says to rename it: Linux can have both spellings in one folder.
- **Without arguments, or with wrong ones,** it prints its usage; the exit code is 1.

The parser of the song notation is in files of its own that know nothing of the SID, so that another platform's kit can take them. Instruments, effects and the stream are the SID's.

## 3. Sound

`modules/sound.grousy`: music on three voices, and sound effects that take one voice while they last. The starting point is `src/sound.grousy` and `tools/music.py` of `../c64-shmup` (the same files as in `../c64-run-and-gun`). What this section does not change stays as it is there, the stream's bytes included.

### 3.1 The module

```
module sound(EFFECT_VOICE: u8 = 3, NTSC: bool = false)
```

| Name | What it does |
|---|---|
| `song(s: ptr u8)` | Starts a song at the next `tick`: `sound.song(addr(song_front.title))` |
| `play(n: u8)` | Starts an effect at the next `tick`, unless a more important one plays: `sound.play(effects.BOOM)` |
| `stop()` | Silence at once, music and effects. May be called with interrupts on |
| `tick()` | Plays one frame. The game calls it once a frame, from its raster interrupt or from its main loop, but always from the same one |

- `song`, `play` and `stop` are called from the main program and may be interrupted by `tick` at any point.
- The engine's other names are `private`, except the four variables through which `song`, `play` and `stop` tell `tick` what to do (`ask`, `wanted`, `new_song`, `hush`): Grousy refuses a private variable that main and an interrupt share (E0560). Their comments say that they are for the engine only.
- **`EFFECT_VOICE`** is 1, 2 or 3 (an `assert`). While an effect plays, the music's notes for that voice are counted but not heard; the voice comes back with its next note.
- **The volume** (`$D418`) is set to 15 when a song starts and when an effect starts, so that effects are heard in a program that never played a song.
- **`NTSC`** builds for a 60 Hz machine: the note table uses 1,022,727 Hz in place of 985,248, and every sixth `tick` returns at once, so that songs and effects keep their PAL speed. An effect's pitch and all slides are values for the SID and stay about 4% sharp. With `NTSC = false` none of this is in the program.
- **The module's comment gives its cost,** measured: bytes, and cycles of `tick` on average and at worst, with music, with an effect, and with both.

### 3.2 Changes in what is heard

- **Vibrato has a depth.** `vib 1` is half of today's, 2 is today's, 3 is twice today's: the frequency's high byte, times 1, 2 or 4, added and subtracted.
- **`arp 0 12 0` plays.** The arpeggio is on if either of its last two numbers is not 0.
- **A tied note sounds as one note:** its gate stays on over the tie, also with `short`, which then counts from the end of the whole note.
- **A note's age goes from 255 frames back to 240,** where the vibrato is at the same place, so that a long note does not begin its click and vibrato delay again, and its vibrato goes on without a break.
- **A refused effect changes nothing.** When `play` asks for an effect less important than the one that plays, that one goes on in the same frame. In the old engine it stood still for the frame, so that shots made an explosion longer.

### 3.3 Leaving out music or effects

There is no parameter for it. `instruments.grousy` and `effects.grousy` each have a `const COUNT`. It is 0 when the music folder has no songs, or no effects. The tables then have one silent entry, so that `sound` compiles, and `sound` guards the code with `if effects.COUNT != 0` (and the same for `instruments`), which Grousy leaves out with its variables and tables.

### 3.4 Text files, in general

UTF-8. `;` starts a comment that runs to the end of the line. Empty lines mean nothing. Words are separated by spaces or tabs. A name is a letter followed by letters, digits and `_`; upper and lower case differ. Names that become Grousy names (songs, song files, effects) may not be a Grousy keyword. A name given twice in a file is an error.

### 3.5 `instruments.txt`

One instrument on each line, at most 32:

```
; name     wave   options
lead     pulse ad 08 sr 98 width 6 sweep 3 vib 2 short 2
kick     tri   ad 06 sr 00 slide -3 click
minor    pulse ad 05 sr 35 width 3 arp 0 3 7 short 1
```

| Option | Range | Meaning |
|---|---|---|
| wave | `tri` `saw` `pulse` `noise` | the waveform |
| `ad`, `sr` | two hex digits | attack and decay, sustain and release, as the SID has them |
| `width` | 0 to 15 | pulse width at the start of a note, 8 = square |
| `sweep` | -128 to 127 | how much the width moves in a frame |
| `vib` | 0 to 3 | vibrato depth, from the note's 11th frame |
| `arp` | `0`, then two numbers from 0 to 95 | semitones above the note, a new one each frame |
| `slide` | -128 to 127 | how much the pitch's high byte moves in a frame |
| `click` | none | the first frame is noise |
| `short` | 0 to 255 | the note stops this many frames before its end, but not before its last sixteenth begins: a value above the song's tempo acts as the tempo |

An option that is left out is 0. An unknown option, one given twice, or a value outside its range is an error.

### 3.6 `effects.txt`

```
BLAST 3
  noise 09 00  60 -4 13
```

A line that starts in the first column names an effect and gives its importance, 1 to 255. A new effect replaces one that is less or equally important. The indented lines after it are its parts, played in turn, at least one: wave, `ad`, `sr`, pitch (0 to 255, the frequency's high byte), slide in a frame (-128 to 127), and frames (1 to 255). At most 255 effects, and 256 parts in the file.

The effect becomes the constant `effects.BLAST`. A name that the module uses for itself (`COUNT`, `IMPORTANCE`, `FIRST`, `WAVE` and the other tables) is an error.

### 3.7 Songs

```
song title
tempo 7
bAm = o2 a8 a8 >e8 e8 <a8 a8 >e8 <g8
v1 @flute o4 a4 >c8 e8 a4. g8
v1 : @lead o4 a4. >c8 e4 d8 c8
v2 @bass $bAm : [$bAm]2
```

- **A file has one or more songs.** `song <name>` starts one. Its address is `addr(song_<file>.<name>)`.
- **`tempo`** is the number of frames in a sixteenth, 1 to 255, 6 if it is not given.
- **`v1`, `v2`, `v3`** add to a voice. Lines of a voice follow each other. A voice without a line is silent.
- **`name = ...`** names a pattern of the song, and `$name` stands for its text. It must be defined above its use, and may use other patterns. `v1` to `v3`, `song` and `tempo` cannot be pattern names.

In a voice:

| Notation | Meaning |
|---|---|
| `c d e f g a b`, then `+` or `-` | a note, sharp or flat |
| `r` | a rest |
| a number after a note or rest | its length: 1, 2, 4, 8 or 16. A dot makes it half as long again (not on 16) |
| `l8` | the length of the notes that give none. 4 at the start |
| `^4` | makes the note or rest before it longer |
| `o4`, `<`, `>` | the octave, 0 to 7; one down, one up. 4 at the start. `a4` in octave 4 is 440 Hz |
| `@lead` | the instrument for the notes that follow |
| `[ ... ]4` | plays a part 1 to 255 times. Not inside another |
| `:` | where the song goes on after its end. Without it, the voice stops |
| `\|` | nothing; it separates bars for the reader |

**Every pass is the same.** When the instrument at the end of a `[ ]` part, or of the song's loop, is not the one that its first pass began with, the converter writes the instrument again at the start of the part. It does not when the part sets an instrument before its first note or rest.

**Errors,** besides text that cannot be read:

- an instrument or pattern that does not exist; a note before the voice's first `@`;
- a note, or its arpeggio, outside octaves 0 to 7;
- `[` without `]` or `]` without `[`; one inside another; `:` inside `[ ]`; a second `:`;
- `^` with no note or rest directly before it (`|` and `l` may stand between);
- nothing with a length in `[ ]` or after `:`. This would hang `tick`;
- `:` in some of the song's voices and not in others that have notes; voices whose parts before `:`, or whose loops, have different lengths. The message gives each voice's length in bars;
- a second `tempo` in a song;
- songs without an `instruments.txt`.

A mistake inside a pattern is reported at the pattern's own line, and one that spans lines at the line where it starts.

### 3.8 Tests

- **The old engine is the reference.** Every song and effect of both games is converted by both converters and played by both engines, and the registers are compared frame by frame. Each difference must be one of 3.2's, 3.1's volume, or the instrument of a repeated pass. The recordings of the old engine are made once and kept as test data for a few songs that cover the notation; the full comparison is run by the coding session and reported in `docs/status.md`.
- One test for each error of 3.5 to 3.7, with its line and column.
- Each change of 3.2; effects on each voice; importance; a song started during an effect; `stop`, then `song` and `play` before the next `tick`.
- NTSC: the note table, and 5 of 6 ticks.
- Without songs and without effects: the program builds, and the code and variables left out are not in it.

## 4. Examples

Each is a folder with a `grousy.json`, its sources and a `README.md` of a few lines. Each is small enough to read whole. Each builds in the tests.

- **`examples/01-joystick-sprite`:** a sprite moved by joystick 2. No kit module.
- **`examples/02-sound-tester`:** left and right choose a song or an effect, fire plays it, down stops. The screen shows its name. `tick` runs in a raster interrupt, which the example sets up itself. A person edits a text file in `music/`, builds and listens.

## 5. The starter

`starter/` is a folder to copy: `grousy.json`, `src/main.grousy`, `src/sound.grousy`, `music/` with instruments, a few effects and one short song, and a build script (`build.bat` and `build.sh`) that runs `c64kit music` and then `grousy`, and stops at the first error.

`starter/README.md` stands without the rest of the kit: what the folder is for, that it needs `grousy` (a release that is new enough, or built from source) and `c64kit`, with links to both repositories, how to build and run it, what is in each folder, and that the person replaces the text with their own.

The main loop waits for a raster line below the picture, calls `sound.tick()`, reads the joystick and moves one sprite; fire plays an effect. It uses no interrupt, so that a new person can follow the frame from top to bottom. A comment says when to move `tick` to an interrupt: when a frame's work can take longer than a frame, which would slow the music.
