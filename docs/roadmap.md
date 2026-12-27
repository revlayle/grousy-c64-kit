# Roadmap

Milestones in order. The spec session owns this file. Moved on 2026-12-26 from Grousy's roadmap (`../6502-language/docs/roadmap.md`). The reasons are in `docs/decisions.md`; Grousy's decisions of 2026-12-24 to 2026-12-26 hold the longer history.

Grousy builds what the kit needs from it: `joystick` and `random.at` (its next milestone), "`sprites` for games", the game simulator, the C64 fast loader, and the C64 Ultimate's REU and turbo speeds. They are in its roadmap. Asked for on 2026-12-26, not yet there: an option of `grousy run` that logs each write to a range of addresses, with its cycle, so that a test can check the order of writes to a chip within a frame. No milestone waits for it.

Also for Grousy's spec session, from A1 (2026-12-27); no milestone waits for these either:

- **A way for a module to say that one `private` variable is shared by main and an interrupt on purpose,** and that the module handles it. The error E0560 stays the default. `sound` has four public variables only because this is missing.
- **A variable that only left-out code uses keeps its byte** in `if COUNT != 0 && v == FX && fx_rank != 0 { return }`, with `COUNT` a constant 0: the code is left out, `fx_rank` is not. Nested `if`s leave out both.

## Kit 1: a cavern that generates itself

The first version: modules and tools for a person who writes a C64 game in Grousy. The first game is the developer's: a vertical shooter that dives into a procedurally generated cavern, destroys a target at the bottom and flies back up the same way. The developer writes the game; the kit is what they would otherwise write by hand. Built in two parts, each with its own spec session first, its own branch, review and merge.

**Input:** the two C64 games written in Grousy, `../c64-run-and-gun` (Emberline) and `../c64-shmup` (Dawnline), with their `DESIGN.md` (budgets, measurements, reasons) and `gaps.md`. Both are the developer's. They use the same `sound`, `input`, `page`, `unpack` and `disk` modules and the same music converter, byte for byte; each wrote its own scroller and multiplexer. An agent wrote both, unattended, and the second was told to reuse the first: they show that the shared code can be reused and what it costs, not that a person finds it easy to use.

### The prototype (before part B's spec session)

- **A vertical scroller with a status panel,** in VICE, before the interface is settled. Throwaway code in a folder outside this repository, written by a session of its own, which may run beside part A; the spec session first lists what it must measure. Both games scroll only sideways, so nothing yet shows how the panel's edge can be made clean while the vertical fine scroll changes (bad lines move with it), nor what it costs: a blank row, or a second screen for the panel.

### Part A: sound and the starter

Settled on 2026-12-26: `docs/design.md`. Two milestones, each with its own branch, review and merge.

#### A2: the first examples and the starter (next)

`docs/design.md`, sections 4 and 5. What it needs is there: A1 is merged, and Grousy's `joystick` is on its `main`.

- **First, in `modules/sound.grousy`: a refused effect changes nothing** (section 3.2), with a test in place of the one that holds the old behavior, and the module's comments and its cost brought up to date. The comparison with the old engine then has one more known difference.
- **`examples/01-joystick-sprite`** and **`examples/02-sound-tester`.**
- **`starter/`** with its build script. Kit 1b adds art files to it.
- **The test that each copy of a module is the file in `modules/`.**

Done when: a refused effect leaves the one that plays as it would be without it; the examples and the starter build in the tests and run in VICE, PAL and NTSC; and a copy of `starter/` outside this repository builds with its script.

After A2's merge the spec session writes the kit's user guide, with a section on writing instruments, songs and effects. The developer can start the cavern game from here; what is hard or unclear goes in its `gaps.md`, which is input for part B.

Later: more than one effect at a time.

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
