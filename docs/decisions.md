# Decisions

Each with its date and reason, newest last. Taken over on 2026-12-26 from Grousy's `docs/decisions.md`, which has the full entries of 2026-12-24 to 2026-12-26 ("The C64 game kit" and later).

## 2026-12-26: Taken over from Grousy

- **The kit is a repository of its own, with its own releases,** and names the Grousy version it needs. Reason: its parts would grow with each platform, and Grousy stays a language, a compiler and a basic library. The trade-off: a change in Grousy can break the kit without Grousy's tests showing it.
- **What exposes the machine or is a general technique goes in Grousy; what decides how a game is organised, or brings a file format of its own, goes here.**
- **Modules that the game calls, not a framework.** Reason: a person who builds a game with the kit must feel in control, and learns how a game works.
- **A game gets the modules by copying them into its project.** Reason: no new mechanism in Grousy, and a person can read and change them. The trade-off: a fix reaches a game only when it is copied again.
- **The sound engine of Emberline and Dawnline is kept as designed,** with its instrument, song and effect files (the developer likes how it works). What changes is in the roadmap, part A.
- **Converters are separate C# programs** that write `.grousy` modules or binary files. Reason: the compiler must not fill up with data formats, and a user need not have Python. No setting in `grousy.json` runs them; the starter has a script. The trade-off: a program builds with its old music, without a message, if the converter was not run.
- **PNG and text files before SpritePad and CharPad files. No level files:** a level's contents are each game's own.
- **Rows are generated as the screen scrolls, not kept as a map,** each from the seed and its number alone (`random.at`), so that they are the same in both directions.
- **Kit 1 is in two parts.** Reason: only the scroller needs the prototype, and the developer can start the cavern game after part A.

## 2026-12-26: Licenses

- **The tools are MIT; the modules, the starter, the examples and what the tools write are MIT No Attribution (MIT-0).** Reason: a game contains them, and must owe no notice. The same split as Grousy's.

## 2026-12-26: Part A, sound and the starter

`docs/design.md`. The developer accepted the spec session's proposals.

- **Part A is two milestones.** Reason: only the examples and the starter need Grousy's `joystick`, which is not built yet, so the converter and the engine need not wait.
- **One converter program, `c64kit`, with a command for each kind of file.** Reason: one download, one version and one style of error. Rejected: a program for each kind. How another platform's kit shares the song notation is decided when that kit exists; until then its parser only stays apart from what is the SID's.
- **Music or effects are left out by themselves,** when the music folder has none, not by a parameter. Reason: nothing to set, and it cannot disagree with the files. The trade-off: a program cannot have the files and leave the code out.
- **NTSC is a build setting: another note table, and every sixth `tick` skipped.** Reason: it costs a PAL program nothing. The trade-off: one program file for each system. Rejected for now: finding the system at run time, about 200 bytes in every game.
- **Three corrections change how the games' songs sound:** vibrato has the depth that the file says (2 is as before), `arp 0 12 0` plays, and a tied note is not struck again. Reason: the files already say so and the engine did not do it. Rejected: vibrato only on or off, which would have kept each song as it was.
- **Errors that the old converter did not find:** an empty loop, which hung `tick`; voices of different length before `:`; a note before the first instrument; an arpeggio above the highest note. No song of the two games has one of these.
- **A repeated part starts each pass with the same instrument.** Reason: the notation reads that way.
- **`tick` runs in the main loop in the starter, and in an interrupt in the sound tester.** Reason: the starter should be easy to follow. The engine allows both.
- **Each example has its own copy of the modules, checked by a test.** Reason: Grousy finds a module only in its library or beside the importing file, and a folder that is copied must build.
- **Tests run the `grousy` program, not its source code.** Reason: they test what a user has, and do not depend on Grousy's internals. The trade-off: they see the SID's registers once a frame, not the order of writes. Grousy is asked for a log of writes.

## 2026-12-26: The unattended loop

- **The kit has Grousy's `/cycle` and `tools/cycle.ps1`, copied.** The developer's. Replaces "without its unattended loop" in `docs/workflow.md`. Reason: part A's design is settled, and tests check most of it. The trade-off: a second copy of the script to keep up to date.

## 2026-12-27: The questions from A1

The developer accepted the spec session's proposals.

- **A refused effect changes nothing.** Reason: "refused" should mean that; shots during an explosion made it longer. The trade-off: explosions under rapid fire end sooner than in the two games. Built at the start of A2.
- **`short` acts at most in the note's last sixteenth, as built.** Reason: counting further back costs work for each voice in each frame, and the games use only 1 and 2, with tempos from 3 up. Rejected: an error or a warning, since songs of different tempos share the instruments.
- **Four variables of the engine stay public,** marked as for the engine only, until Grousy can mark a private variable as shared on purpose (asked for in the roadmap). The trade-off: only a comment keeps a game from using them.
- **As built, now in the design:** a note's age goes from 255 back to 240; a repeated part writes its instrument again only where it is needed; errors for a second `tempo`, a missing folder, and capitals in the names of `instruments.txt` and `effects.txt`.

## 2026-12-27: READMEs that say what is needed

- **The repository's `README.md` and the starter's say what they are for, and that Grousy is needed,** as a release or built from source. The developer's. Reason: the kit is hosted apart from Grousy, so a person who finds it, or a copy of the starter, sees nothing else that says so. The trade-off: a person who copies the starter must replace its README. Rejected: no README in the starter.

## 2026-12-27: What the prototype measures, and the questions from A2

- **The scroller goes up to 4 pixels a frame, to start with.** The developer's. Reason: at 4, a row is copied every 2 frames, which leaves most of the frame for the game (about 4,000 of 19,656 cycles, an estimate until the prototype). Not 8: that is a whole character a frame, so nothing scrolls smoothly, memory is only moved.
- **The scroller is designed for a color for each column, or one for all.** The prototype also measures a color for each cell, which part B may offer as an option. Reason: the first costs nothing when scrolling up and down, and the second must be copied while the screen is drawn.
- **The panel at the side is the prototype's last part, and optional.** Reason: the scroller's design must not wait for it.
- **The starter and the sound tester keep their own `.gitignore`, and the repository its `.gitattributes`,** as built.
- **Grousy is asked for two more things** (roadmap): two variable indexes into an array field, and text in a table.

## 2026-12-27: A first release after part A

- **Milestone A3: downloads of `c64kit` for Windows, Linux and macOS that need no .NET, with the modules, the starter and the examples in them.** Reason: without it a person must install the .NET SDK and build the tool before their first game. The trade-off: a release workflow to keep up. Rejected: building from source until part B is done. The release waits for a Grousy release that has `joystick`.
- **The tile view for a turn-based game is a module of its own, in kit 3,** not a mode of the scroller. Reason: it has no fine scroll, so it needs none of the scroller's timing.

## 2026-12-27: A3 does not wait for GitHub

- **A3 is done without a run of the release workflow; the first release is an item of its own, without a date.** The developer's. Replaces the "done when" of A3 that asked for a run. Reason: only the run needs a repository on GitHub, and when to make the first release is the developer's choice, not a condition for the work after A3. The trade-off: the workflow, and the downloads for Linux and macOS, are not tried until that first run.
