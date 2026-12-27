# Status

Owned by the coding session. Updated at the end of every coding session.

## Current

**A2, the first examples and the starter, is built** on the branch `a2-starter`, and waits for its first review. A1 is merged. Nobody has listened to the music of the example and the starter yet: the developer does that before `/merge` (below).

- `modules/sound.grousy`: a refused effect changes nothing (design 3.2).
- `examples/01-joystick-sprite`, `examples/02-sound-tester`, and `starter/` with `build.bat` and `build.sh`.
- `tests/C64Kit.Tests/`: 202 tests, about 20 seconds. They need the `grousy` program (`GROUSY`, or in `PATH`), a build of Grousy's `main` that has `joystick`.
- `tests/C64Kit.Tests/ProjectTests.cs`: each folder in `examples/`, and the starter, builds for PAL and NTSC without a warning; a copy of the starter in another folder builds with its script, which stops at the first error; each copy of a module is the file in `modules/`. After a change in `modules/`, copy the file to the examples and the starter.
- `tests/vice/projects.py`: the examples and the starter in VICE, with a joystick that presses itself.
- `tests/vice/listen.py`: a song and all effects in VICE, PAL and NTSC, checked store by store; with `--hear`, for a person to listen.
- `tests/old-engine/compare.py`: the comparison with the two games' engine, and the recordings for `ReferenceTests`.
- `tools/C64Kit/`: `c64kit music`. `Songs/` is the notation, which knows nothing of the SID; `Sid/` is the instruments, the effects, the stream and the modules that it writes.

The scripts need Python 3; `compare.py` and `projects.py` also Pillow. All use the debug build of `c64kit` (`dotnet build GrousyC64Kit.slnx`).

### A2 in VICE (2026-12-27)

`python tests/vice/projects.py`, all as expected on PAL and NTSC:

- **The ship** of the example and of the starter stops with its whole shape inside the picture, at the lower right and the upper left.
- **`sound.tick()` runs once in each frame,** at most 8 cycles early or late, in the starter's main loop and in the tester's interrupt.
- **The calls:** each press of fire is one `play()` or `song()`, and down is one `stop()`. The tester shows the right name after going past the end of the list.

The script presses by writing to CIA 1's port A, which pulls the joystick's lines low. A real joystick was not tried. `listen.py` gives the same registers as the emulator for the three new songs with their effects.

`build.bat` is run by the tests. `build.sh` was run by hand in Git Bash, from a copy outside the repository; the tests run it on other systems than Windows.

### To see and hear A2

In `starter/`, run `build.bat` (with `C64KIT` and `GROUSY` set, or both programs in `PATH`) and start `build/game/game.prg`. In `examples/02-sound-tester`, the commands are in its `README.md`. The songs and effects are new, written without hearing them.

### The refused effect

- One byte more. The average is the same; a frame with a refused effect costs 20 cycles more than without it, so an effect's worst frame is now about 170 cycles.
- The recording for `ReferenceTests` leaves out the SHOT that BOOM refuses, and the test plays it: it must change nothing.
- `compare.py` gives the same as for A1 with both games. Its plan has no refused effect, so this known difference does not show there.

## From A1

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
| Effects | 181 | 71 (`DIE`) | 169, with a refused effect (149, and 20 for refusing) |
| Both | 1,350 | about 300 less than music while an effect plays | as music |
| Nothing plays | | 42 | 42 |

- The tick that starts a song: up to 2,678 cycles.
- Variables: about 95 bytes, 50 of them in zero page. NTSC: 15 bytes and 13 cycles more.
- The old engine took about 100 cycles a frame less (1,199 against 1,319 in `song_stage6.boss`).
- The worst frames were looked for in the busiest songs, not in all.

## Known limitations

- `vib` on the highest notes: on B in octave 7 the vibrato goes past the SID's highest pitch and wraps to a low one. The old engine has this too.
- `short` acts only in a note's last sixteenth (design 3.5).

## Questions for the spec session

None is blocking. What the code does now is provisional.

1. **`.gitignore` files in `starter/` and `examples/02-sound-tester/`** leave out `build/` and what `c64kit` writes. They are there, not in the repository's own, because a person's copy needs them too. The design does not list them.
2. **`.gitattributes`** is new: `*.grousy` and `*.sh` have LF in every checkout, `*.bat` CRLF. Without it Git on Windows gives `build.sh` line ends that a shell cannot read.
3. **The starter has no `README.md`,** as the design lists none. What the scripts need is in their first lines. Should it have one, or does the user guide do this?
4. **The repository's `README.md`** still says "There is nothing to use yet", and does not name the Grousy version.
5. **For Grousy:** in an array of structs with an array field, `ENTRIES[chosen].name[i]` with two variable indexes gives "Only arrays and pointers can be indexed", though `name` is an array. And text cannot stand in a table (`name = addr(screen"BOOM")`), so the sound tester has a `data` line for each name besides its line in `ENTRIES`.
