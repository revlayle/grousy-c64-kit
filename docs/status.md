# Status

Owned by the coding session. Updated at the end of every coding session.

## Current

**A1, the converter and the sound engine, is built** on the branch `a1-sound`. The two must-fix findings of its first review (`docs/reviews/a1.md`) are fixed, and the second (`docs/reviews/a1-followup.md`) found it ready to merge. That review's four suggestions are done too. Nobody has listened to it yet: the developer does that before `/merge` (below).

- `tools/C64Kit/`: `c64kit music`. `Songs/` is the notation, which knows nothing of the SID; `Sid/` is the instruments, the effects, the stream and the modules that it writes.
- `modules/sound.grousy`: the engine.
- `tests/C64Kit.Tests/`: 191 tests, about 11 seconds. They need the `grousy` program (`GROUSY`, or in `PATH`).
- `tests/old-engine/compare.py`: the comparison with the two games' engine, and the recordings for `ReferenceTests`.
- `tests/vice/listen.py`: a song and all effects in VICE, PAL and NTSC, checked store by store; with `--hear`, for a person to listen.

The scripts need Python 3; `compare.py` also Pillow, since the games' converter imports it. Both use the debug build of `c64kit` (`dotnet build GrousyC64Kit.slnx`).

### To listen

```
python tests/vice/listen.py --hear pal ../c64-shmup/music song_front.title
python tests/vice/listen.py --hear ntsc ../c64-run-and-gun/music song_stage4.stage
```

What to compare with the games: vibrato (`flute` is deeper, `drone` is flatter), the `bell` with its octave (`song_stage3.stage` and `song_stage4.stage` of `../c64-shmup`), and the tied note in the last line of voice 1 before the second part of `song_stage4.stage` in `../c64-run-and-gun`.

### The comparison with the old engine (2026-12-26)

`python tests/old-engine/compare.py compare ../c64-shmup ../c64-run-and-gun`: all 30 songs, each once through and at least 600 frames more, and all 28 effects, each alone and over a song.

- **The streams are the same bytes** in all songs. No song has a repeated part whose instrument must be written again.
- **With the known differences taken out of the files** (vibrato 1 and 3 made 2, the bell's `arp 0 12 0` removed, one `a2^4` written `a2.`), every register is the same in every frame, but the volume: the old engine left it at 0 for an effect without a song.
- **With the files as they are,** only these differ: the pitch of voices with vibrato 1 or 3, or the bell; and the gate of the one tied note, for 2 frames. No note in the songs is longer than 255 frames.

### In VICE

`listen.py` compares the SID's registers after each frame with those of the `grousy` program's emulator. They are the same on PAL and NTSC, with `stop()` at the end, for the reference song and for `song_front.title` and `song_stage6.boss` of `../c64-shmup` and `song_stage4.boss` of `../c64-run-and-gun`, each with all effects of its game.

### Cost

Measured in the emulator, `tick()` with its call. Bytes are without the tables of instruments, effects and songs.

| | Bytes | Cycles, average | Cycles, worst |
|---|---|---|---|
| Music | 1,150 | 950 to 1,320, by song | 2,207 (`song_stage4.boss`, `../c64-run-and-gun`) |
| Effects | 180 | 71 (`DIE`) | 149 |
| Both | 1,350 | about 300 less than music while an effect plays | as music |
| Nothing plays | | 42 | 42 |

- The tick that starts a song: up to 2,678 cycles.
- Variables: about 95 bytes, 50 of them in zero page. NTSC: 15 bytes and 13 cycles more.
- The old engine took about 100 cycles a frame less (1,199 against 1,319 in `song_stage6.boss`).
- The worst frames were looked for in the busiest songs, not in all.

### The first review's findings

- **A misplaced `:`, `[` or `]`, or a second `:`, gives only its own error.** The voice's lengths are then not compared with the other voices'. The same now goes for a second dot on a length from `l`, which had the same fault. In the review's example the `:` is at 2:12, not 2:10.
- **`monitor.log` and `compare.py`'s `__pycache__` are out of the repository.** Until `.gitignore` has them (question 8), do not add them again with `git add -A`.

### The second review's suggestions

- **`Instruments.txt` or `Effects.txt` with capitals** gives an error that says to rename it, on every system. It is not accepted, since Linux can have both spellings in one folder (question 6).
- **An empty `[ ]`** gives only its own error: the voices are then not compared.
- **Comments:** `play_effect` says that a refused effect holds up the one that plays, and `Names.cs` names the right test.

## Known limitations

- `vib` on the highest notes: on B in octave 7 the vibrato goes past the SID's highest pitch and wraps to a low one. The old engine has this too.
- `short` acts only in a note's last sixteenth (question 3).

## Questions for the spec session

None is blocking. What the code does now is provisional.

1. **Four variables of the engine are public** (`ask`, `wanted`, `new_song`, `hush`), though section 3.1 says `private`. Grousy refuses a private variable that main and an interrupt both use (E0560), also when it is `volatile`. Their comments say "for the engine only". Should Grousy get a way to say that a module handles this itself?
2. **A refused effect holds up the one that plays.** When `play` asks for a less important effect, the one that plays stands still for that frame, so that shots during an explosion make it longer. The old engine does the same, and section 3.2 does not list it, so it is kept (a test has it). The fix is a few bytes; should it be made?
3. **`short` larger than the tempo.** Section 3.5 allows 0 to 255 frames before the note's end, but the engine looks only at the last sixteenth: `short 10` at tempo 6 stops 6 frames before the end. Kept as it was. Should the engine count further back, or the text say so?
4. **"A note's age stops at 255 frames"** would also stop the vibrato at one pitch. The age goes back to 240 instead, where the vibrato is at the same place, so that it goes on without a break.
5. **The instrument of a repeated part** is written again only when a note or rest comes before the part's first `@`. In `[@kick c @hat c]4` it would be a wasted byte. It sounds the same as section 3.7's words.
6. **Errors that the design does not list:** a second `tempo` in a song, a folder that does not exist (without a file and line), and `instruments.txt` or `effects.txt` with capitals in its name.
7. **For Grousy:** in `if COUNT != 0 && v == FX && fx_rank != 0 { return }` with `COUNT` a constant 0, the code is left out but the variable `fx_rank` keeps its byte. Nested `if`s leave it out too, and the engine is written so.
8. **`.gitignore`** should get `__pycache__/` and `monitor.log`: running the Python scripts and VICE can make them again.
