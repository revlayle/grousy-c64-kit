# Status

Owned by the coding session. Updated at the end of every coding session.

## Current

**A3, the downloads, is built** on the branch `a3-release`, and waits for its second review. A1 and A2 are merged. The roadmap no longer asks for a run on GitHub in A3 (`docs/decisions.md`, 2026-12-27), which was the only open point of the first review. The repository now exists, and a first run there failed on Windows. That is corrected, but the corrected workflow has not run on GitHub.

- `tools/package.ps1`: makes the download for one system, `dist/grousy-c64-kit-<version>-<rid>.zip`. By hand: `pwsh tools/package.ps1 win-x64`. It takes everything but `c64kit` from the last commit, so commit first.
- `.github/workflows/release.yml`: for each of four systems (macOS has two), the tests, the package and a try of it; for a tag, a draft release.
- `docs/release-notes/v<version>.md`: the text of the release. The workflow needs one with the tag's name.
- `starter/README.md`.
- `modules/sound.grousy`: a refused effect changes nothing (design 3.2).
- `examples/01-joystick-sprite`, `examples/02-sound-tester`, and `starter/` with `build.bat` and `build.sh`.
- `tests/C64Kit.Tests/`: 202 tests, about 20 seconds. They need the `grousy` program (`GROUSY`, or in `PATH`), a build of Grousy's `main` that has `joystick`.
- `tests/C64Kit.Tests/ProjectTests.cs`: each folder in `examples/`, and the starter, builds for PAL and NTSC without a warning; a copy of the starter in another folder builds with its script, which stops at the first error; each copy of a module is the file in `modules/`. After a change in `modules/`, copy the file to the examples and the starter.
- `tests/vice/projects.py`: the examples and the starter in VICE, with a joystick that presses itself.
- `tests/vice/listen.py`: a song and all effects in VICE, PAL and NTSC, checked store by store; with `--hear`, for a person to listen.
- `tests/old-engine/compare.py`: the comparison with the two games' engine, and the recordings for `ReferenceTests`.
- `tools/C64Kit/`: `c64kit music`. `Songs/` is the notation, which knows nothing of the SID; `Sid/` is the instruments, the effects, the stream and the modules that it writes.

The scripts need Python 3; `compare.py` and `projects.py` also Pillow. All use the debug build of `c64kit` (`dotnet build GrousyC64Kit.slnx`).

### The downloads (2026-12-27)

Checked on Windows, by hand:

- **The Windows download:** the workflow's "Try the download" step passes. A copy of its starter, in a folder outside this repository with spaces in its name, builds with `build.bat` and with `build.sh`, with the download's `c64kit` and a build of Grousy's `main`. Both give the same program.
- **`c64kit` in it** is one file of 13 MB (the zip is 6 MB). It writes the same modules as the debug build for the reference music and the sound tester's.
- **A link that names nothing** in the repository stops `package.ps1`, with the page and the link.
- **The workflow file** was checked with `actionlint` (not again after the correction below). It does not know the runner `macos-15-intel`, which Grousy's workflow also uses.
- **The workflow's tests** were run on Windows with the released Grousy 0.5.0: 196 pass, and its filter leaves out 6. With a build of Grousy's `main`, all 202 pass.

### The first run on GitHub (2026-12-27)

[Run 52142326271](https://github.com/revlayle/grousy-c64-kit/actions/runs/52142326271), of the tag `v0.0.1-test` at `cd5ef68`:

- **Linux and macOS on Intel passed:** the tests (without those that `TEST_FILTER` leaves out), the download and its try.
- **macOS on Apple silicon** was still waiting for a machine when this was written.
- **Windows failed at "Get Grousy"** with exit code 127, "command not found". The log needs a login and was not read; the cause is taken to be `unzip`, which the bash of that machine does not have. The workflow now unpacks with `Expand-Archive` on Windows, there and before "Try the download".
- **The correction was tried on the developer's machine only:** the Windows job's own steps, in order, in a new clone, with `unzip` made to fail and the released zip of Grousy 0.5.0. All pass, with 196 tests. The workflow before the correction stops there with 127, as on GitHub.

### To release

1. Push `a3-release`, and `main` after the merge. The repository `revlayle/grousy-c64-kit` exists and is public. Its default branch is `a3-release`, the first one pushed: make it `main` after the merge (Settings, General).
2. Run the workflow without a tag: Actions, Release, Run workflow. It must give four artifacts. "Re-run" on the first run does not help: it uses the old commit. Use no trial tag: when all four systems pass, a tag also makes a draft release, which fails without release notes of its name. The tag `v0.0.1-test` can be deleted.
3. Wait for a Grousy release that has `joystick`. Then set `GROUSY_VERSION` in `release.yml` to it and make `TEST_FILTER` empty, so that the starter and the examples are tested too.
4. The spec session changes what `README.md` and `docs/guide.md` say about how to get `c64kit` (they say to build it), and the Grousy version there, in `starter/README.md`, in the examples' `README.md` files and in `docs/release-notes/v0.1.0.md`.
5. Run the workflow again. Try the download of your system.
6. Tag and push: `git tag v0.1.0`, then `git push origin v0.1.0`. For another version, also change it in `tools/C64Kit/C64Kit.csproj` and write its release notes.
7. Read the draft release on GitHub and publish it.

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

1. **The version of the first release is 0.1.0,** in `C64Kit.csproj` and the release notes. `c64kit` cannot print its version; the download's folder has it in its name. Should it have `--version`, as `grousy` does?
2. **The tests in the workflow run with a Grousy release, not with a build of its `main`.** With 0.5.0 the tests of the starter and the examples are left out until there is a newer release.
3. **macOS stops the first run of `c64kit`,** since it is not signed. The release notes say what to do. The guide should too.
