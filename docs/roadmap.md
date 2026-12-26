# Roadmap

Milestones in order. The spec session owns this file. Moved on 2026-12-26 from Grousy's roadmap (`../6502-language/docs/roadmap.md`). The reasons are in `docs/decisions.md`; Grousy's decisions of 2026-12-24 to 2026-12-26 hold the longer history.

Grousy builds what the kit needs from it: `joystick` and `random.at` (its next milestone), "`sprites` for games", the game simulator, the C64 fast loader, and the C64 Ultimate's REU and turbo speeds. They are in its roadmap.

## Kit 1: a cavern that generates itself

The first version: modules and tools for a person who writes a C64 game in Grousy. The first game is the developer's: a vertical shooter that dives into a procedurally generated cavern, destroys a target at the bottom and flies back up the same way. The developer writes the game; the kit is what they would otherwise write by hand. Built in two parts, each with its own spec session first, its own branch, review and merge.

**Input:** the two C64 games written in Grousy, `../c64-run-and-gun` (Emberline) and `../c64-shmup` (Dawnline), with their `DESIGN.md` (budgets, measurements, reasons) and `gaps.md`. Both are the developer's. They use the same `sound`, `input`, `page`, `unpack` and `disk` modules and the same music converter, byte for byte; each wrote its own scroller and multiplexer. An agent wrote both, unattended, and the second was told to reuse the first: they show that the shared code can be reused and what it costs, not that a person finds it easy to use.

### The prototype (before part B's spec session)

- **A vertical scroller with a status panel,** in VICE, before the interface is settled. Throwaway code in a folder outside this repository, written by a session of its own, which may run beside part A; the spec session first lists what it must measure. Both games scroll only sideways, so nothing yet shows how the panel's edge can be made clean while the vertical fine scroll changes (bad lines move with it), nor what it costs: a blank row, or a second screen for the panel.

### Part A: sound and the starter (next)

Starts with a spec session, which writes `docs/design.md`.

- **Sound: the two games' engine, kept** (the developer likes how it works). `src/sound.grousy` and `tools/music.py`, the same in both games, are the design, not only a starting point.
  - **What stays:** the three kinds of text file (instruments, songs, effects) and their notation, with patterns by name (`$name`), repeats (`[ ]n`) and the loop mark (`:`); effects made of parts, with an importance; `play`, `song`, `stop`, and `tick` once a frame from the game's own interrupt.
  - **The converter is a separate tool,** written in C# so that nobody needs Python, and run before `grousy`. It writes `.grousy` modules, as `tools/music.py` does. Its errors name the file and line, say what is wrong and how to fix it, as the compiler's do.
  - **The voice that effects take** is the program's choice, voice 3 by default (today always 3, where these songs have their drums and chords).
  - **PAL and NTSC:** the note table and the speed of a song. Today both are PAL's, so on NTSC a song is about 20% faster and slightly sharp. PAL by default, with a setting for NTSC.
  - **Music or effects can be left out,** so that a program does not pay for the one it does not use.
  - To settle: the converter's name, whether the kit's later converters (art, packing) are the same program or others, and where the song notation lives when another platform's kit wants it. The song format is meant for every machine; instruments and effects belong to a sound chip. Later: more than one effect at a time.
- **Step examples** in `examples/`, each small enough to read whole and written with the module it shows, not at the end: a sprite moved by the joystick; a sound tester, which plays a song and the effects from the joystick, so that a person can edit a text file, build and listen.
- **To settle for the repository:** where the converters and the tests go; how the tests run a program (the sound is checked by the values written to the SID); which Grousy the kit names. The joystick example needs `joystick`, which is after Grousy 0.5.0, so until the next release the kit uses a build of Grousy's `main`.
- **A simple starter:** a folder to copy, with a `grousy.json`, a main loop and one sprite, that builds and runs, and a small script that runs the converter and then `grousy`. Kit 1b adds art files to it.

Done when: a song and effects from text files play in VICE, PAL and NTSC, with a test for each kind of mistake in the files; each module's cost is in `docs/design.md`; and the step examples and the starter build in the tests and run in VICE. After the merge the spec session writes the kit's user guide, with a section on writing instruments, songs and effects. The developer can start the cavern game from here; what is hard or unclear goes in its `gaps.md`, which is input for part B.

### Part B: the scroller, the panel and the sprites (after part A and the prototype)

- **The scroller.** Built for the direction, the panel and its place that the program chooses at build time (module parameters), so that what is not used is not in the program.
  - **Direction:** vertical or horizontal, both ways along the axis. Both axes at once with a panel comes later; until then Grousy's `scroll` does it without a panel.
  - **Status panel:** 0 rows (none) to about 6, at the top or at the bottom. It stays still.
  - **A panel at the side, a question** (the developer's interest, 2026-12-26): a vertical game with a panel 8 to 10 characters wide at the left or right. The VIC has one vertical fine scroll for the whole line, so characters in the panel would move with the field. The idea to try in the prototype: the panel's columns hold only what looks the same on every line (a plain color, vertical stripes), which hides the scroll, and its text and numbers are sprites, 3 across for 9 characters, only in the bands that have content. To measure: the sprites left for the game on those lines, the multiplexer with reserved sprites, and the copying saved by a narrower field. Built in part B only if the prototype is good.
  - **The new edge is asked for:** the scroller says which row or column it needs next, at either end, and the program fills a buffer, over several frames if it likes, from a generator or from a map of its own.
  - To settle: speeds above 1 pixel a frame; the cost of turning around; color RAM, which has no second buffer (a color for each row is free when scrolling sideways, for each column when scrolling up and down; a color for each cell is an option with its cost); its name, which cannot be `scroll` (a module of Grousy's library); how it shares the raster handler with Grousy's `sprites`.
- **From Grousy:** `sprites` that are never left out, which ones give way, and staying out of the panel. This is Grousy's milestone "`sprites` for games", in its own roadmap; the prototype's findings go there.
- **What is at a pixel:** the character under a point, for walls and targets, and changing it on the screen, with either direction of scroller. In this part because it depends on how the scroller keeps its screens.
- **More step examples:** a field that scrolls, the panel, walls, several sprites, shots, each adding one thing to the one before.

Done when: an example scrolls generated rows down and back up under a status panel, with multiplexed sprites over them, flown by the joystick, stopped by the walls, with part A's music and sound effects, without visible glitches in VICE; the scroller is checked in both directions, with the panel at the top and at the bottom, with 0, 1 and 4 rows; a test shows each generated row the same in both directions; what is at a pixel is tested at the edges of a character and at each scroll position; each module's cost is in `docs/design.md`; every step example builds in the tests and runs in VICE; and the developer has started the cavern game from the starter and written down what was hard or unclear in a `gaps.md`, which is input for kits 1b and 2. After the merge the spec session extends the kit's user guide, which follows the step examples.

## Kit 1b: files and disks (after kit 1)

Tools that both games had to write (a build script of about 250 lines each), as separate programs in the kit, like kit 1's music converter. Starts with a spec session.

- **Sprite and tile files:** an indexed PNG in the C64's palette, with a text file that names the cells. A tool converts them and reports mistakes by file and place (a color that does not fit, by cell). SpritePad and CharPad files wait until someone asks. Not level files: a level's contents are each game's own, and a game converts them itself.
- **Packed files:** a packer, as a tool, and a small unpacker module, for overlays, art and music. To compare: the games' format with published ones, in size and speed, with their licenses.
- **Disk images, a question:** Grousy's decision of 2026-12-15 leaves disks to the programmer's own tools. Both games needed a boot file, packed overlays and an image with its sectors spaced for the loader. `grousy` itself writes none. The spec session decides whether a separate tool writes a `.d64`, together with the interleave question of "C64 fast loader" (Grousy's roadmap).
- **The starter project with files:** kit 1's starter, with its sprites, tiles and music in files. To settle: whether a tool makes a copy of it.

Done when: the starter project builds its sprites, tiles and music from files a person can edit, with a test for each kind of mistake in them, and runs in VICE.

## Kit 2: moving things (after kit 1, when the cavern game needs it)

Starts with a spec session, from what the developer's game wrote by hand and from the two games named in kit 1. The parts marked (portable) use nothing of the C64's, so that another platform's kit can take them.

- **`actors`:** position with a fraction, speed, animation frames and box collision, feeding `sprites`. The collision and movement parts are portable where they can be.
- **`aim`** (portable): the direction from one place to another in 64 steps, and a speed in a direction.
- **Paths and waves:** enemies that fly a path of simple steps (move, bend, hover, aim, repeat), alone or in groups. To settle: whether paths are text files as in the shooter, or `data` in the source.
- **Bullets drawn as characters,** for more shots than the sprites allow, with either direction of scroller.
- **Score** (portable): points in decimal, extra lives, and a top 10 with a checksum; saving it is each machine's `io`.

Done when: the cavern example has enemies, targets that stay destroyed on the way back, and a score, in VICE without visible glitches.

## Kit 3: a roguelike (after kit 2, when the developer starts that game)

For a single-player, turn-based RPG of many screens. Starts with a spec session.

- **Rooms:** each generated from the world's seed and its number (Grousy's `random.at`), with only the changes stored; moving from room to room.
- **Text:** a message log and menus.
- **Line of sight** over a grid of cells. Portable, so it may belong in Grousy's `lib/`. See also "Grids, `g[y][x]`" (Not scheduled in Grousy's roadmap), which this game may be the reason to build.
- **Saved games** through `io`.

Done when: an example with several rooms can be left, saved, loaded and entered again with its changes kept.

## Not scheduled

- A player for tunes exported from a tracker such as GoatTracker, sharing the voices with the effects; maps built from blocks of 2 x 2 characters or larger. When a game needs them. (Other platforms get kits of their own.)
