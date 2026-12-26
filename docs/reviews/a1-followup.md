# Second review of A1: the converter and the sound engine

Branch `a1-sound` at `11824fd`, 2026-12-26. The first review is `docs/reviews/a1.md`.

Verdict: ready

Both must-fix items are fixed, and nothing new must be fixed. The developer still has to listen to it before `/merge`.

## The first review's must-fix items

1. **Fixed: a misplaced `:`, `[` or `]`, or a second `:`, gives only its own error.** `tools/C64Kit/Songs/VoiceParser.cs:104` (`Unclear`). Five new cases with two looping voices are in `ErrorTests`. Tried by hand as well, also with the `:` in a pattern that is used inside `[ ]`: one error each time, at the right place. The coding session found the same fault in a second dot on a length from `l` and fixed it too. The column in the first review's example was wrong: 2:12 is right.
2. **Fixed: `monitor.log` and `compare.cpython-314.pyc` are removed.** `listen.py` makes `monitor.log` again in the folder it is started from, so `.gitignore` should get both (question 8 in `docs/status.md`, for the spec session).

## Suggestions

The first three are the first review's, still open.

1. `tools/C64Kit/Names.cs:6`: the comment names `NamesTests`, which does not exist. The test is `ConverterTests.The_keywords_are_those_of_Grousy`.
2. `tools/C64Kit/Sid/MusicCommand.cs:24`: `Instruments.txt` with a capital is read as a file of songs, with errors that are hard to understand on Windows. Compare the two names without case, or say so in an error.
3. `modules/sound.grousy`, `play_effect`: say in a comment that a refused effect holds up the one that plays for a frame (question 2).
4. `tools/C64Kit/Songs/VoiceParser.cs:152`: an empty `[ ]` still has its voice compared with the others. With `v1 @lead c : c d` and `v2 @lead c : [ ]2 c`, only "The voices' loops have different lengths: v1 0.5 bars, v2 0.25 bars" is shown, at v2's `:`, and the empty `[ ]` on the same line is not. The message is true and leads to the place, so this is not a must fix. `Complete = false` there is enough, with a test.

## Provisional choices

The eight questions in `docs/status.md` are unchanged but for the new one on `.gitignore`. None blocks the merge. Questions 2 and 3 change what is heard, so the spec session should answer them before the user guide.

## Done when

- [x] **The tests of section 3.8 pass:** 189 of 189.
- [x] **Both games' music converts and differs only as the design says.** `compare.py` was run again on both games. The part of its output that was read (`../c64-run-and-gun`) agrees with `docs/status.md`: with the files as they are, only the pitch of voices with changed vibrato and the gate for 2 frames in `song_stage4.stage` differ, and the volume of effects without a song. The first review read both games' output; since then only error reporting in the converter has changed.
- [x] **A song and effects play in VICE, PAL and NTSC.** `listen.py` was run again with the reference song: 980 frames and 13 effects as expected on both. Nobody has listened yet.
- [x] **The cost is in the module's comment and in `docs/status.md`.** Not measured again: `modules/sound.grousy` is the file that the first review measured.

## Design rules

Kept, as in the first review. The engine and the converter were read again in full, and no fault was found in `song`, `play` and `stop` when `tick` interrupts them.
