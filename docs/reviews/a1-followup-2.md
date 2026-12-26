# Third review of A1: the converter and the sound engine

Branch `a1-sound` at `8c01591`, 2026-12-26. The earlier reviews are `docs/reviews/a1.md` and `docs/reviews/a1-followup.md`.

Verdict: ready

Nothing must be fixed, and there are no new suggestions. The developer still has to listen to it before `/merge` (`docs/status.md`, "To listen").

## Earlier findings

The must-fix items of the first review stay fixed: `a [c : d]2` in a song with two looping voices gives one error, at the `:`, and neither `monitor.log` nor a `.pyc` file is in the branch.

The second review's four suggestions are done:

1. `tools/C64Kit/Names.cs:6` names `ConverterTests`, where the test is.
2. `tools/C64Kit/Sid/MusicCommand.cs:34`: `Instruments.txt` or `EFFECTS.txt` gives one error, "The name of this file has capitals. Rename it to ...", and no false ones in the songs. Tested, and tried by hand, also with `INSTRUMENTS.TXT`.
3. `modules/sound.grousy:293` says that the effect that plays lasts a frame longer when another is refused. The code does that.
4. `tools/C64Kit/Songs/VoiceParser.cs:152`: an empty `[ ]` gives only its own error. Tested, and tried by hand, also with the `[ ]` in a pattern.

## Provisional choices

The eight questions in `docs/status.md` are for the spec session, and none blocks the merge. Question 6 now has the error for capitals in a file's name, which the design does not list. Questions 2 and 3 change what is heard, so they should be answered before the user guide. Question 8 (`.gitignore`) is still real: `listen.py` left an empty `monitor.log` in the worktree again, which this review removed.

## Done when

- [x] **The tests of section 3.8 pass:** 191 of 191.
- [x] **Both games' music converts and differs only as the design says.** `compare.py` was run again on both games. Without the known differences, every song is the same and only the volume of effects without a song differs. With the files as they are, only pitch differs, and the gate for 2 frames in `song_stage4.stage` of `../c64-run-and-gun`. This agrees with `docs/status.md`.
- [x] **A song and effects play in VICE, PAL and NTSC.** `listen.py` was run again with the reference song: 980 frames and 13 effects as expected on both. Nobody has listened yet.
- [x] **The cost is in the module's comment and in `docs/status.md`.** Not measured again: since the first review measured it, only a comment in `modules/sound.grousy` has changed.

## Design rules

Kept. The engine and the converter were read again, and no fault was found.
