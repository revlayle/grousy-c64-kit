# Roadmap

Milestones in order. The spec session owns this file. Moved on 2026-12-26 from Grousy's roadmap (`../6502-language/docs/roadmap.md`). The reasons are in `docs/decisions.md`; Grousy's decisions of 2026-12-24 to 2026-12-26 hold the longer history.

Grousy builds what the kit needs from it: `joystick` and `random.at` (its next milestone), "`sprites` for games", the game simulator, the C64 fast loader, and the C64 Ultimate's REU and turbo speeds. They are in its roadmap. Asked for on 2026-12-26, not yet there: an option of `grousy run` that logs each write to a range of addresses, with its cycle, so that a test can check the order of writes to a chip within a frame. No milestone waits for it.

Also for Grousy's spec session, from A1 (2026-12-27); no milestone waits for these either:

- **A way for a module to say that one `private` variable is shared by main and an interrupt on purpose,** and that the module handles it. The error E0560 stays the default. `sound` has four public variables only because this is missing.
- **A variable that only left-out code uses keeps its byte** in `if COUNT != 0 && v == FX && fx_rank != 0 { return }`, with `COUNT` a constant 0: the code is left out, `fx_rank` is not. Nested `if`s leave out both.

From A2 (2026-12-27), no milestone waits:

- **An array field of a struct in an array, with two variable indexes:** `ENTRIES[chosen].name[i]` gives "Only arrays and pointers can be indexed", though `name` is an array.
- **Text in a table:** `name = addr(screen"BOOM")` is not possible, so the sound tester has a `data` line for each name besides its line in `ENTRIES`.

## Kit 1: a cavern that generates itself

The first version: modules and tools for a person who writes a C64 game in Grousy. The first game is the developer's: a vertical shooter that dives into a procedurally generated cavern, destroys a target at the bottom and flies back up the same way. The developer writes the game; the kit is what they would otherwise write by hand. Built in two parts, each with its own spec session first, its own branch, review and merge.

**Input:** the two C64 games written in Grousy, `../c64-run-and-gun` (Emberline) and `../c64-shmup` (Dawnline), with their `DESIGN.md` (budgets, measurements, reasons) and `gaps.md`. Both are the developer's. They use the same `sound`, `input`, `page`, `unpack` and `disk` modules and the same music converter, byte for byte; each wrote its own scroller and multiplexer. An agent wrote both, unattended, and the second was told to reuse the first: they show that the shared code can be reused and what it costs, not that a person finds it easy to use.

### The prototype (before part B's spec session)

A vertical scroller with a status panel, in VICE, before the interface is settled. Throwaway code in `../c64-scroll-prototype`, outside this repository, written by a session of its own. Both games scroll only sideways, so nothing yet shows how the panel's edge can be made clean while the vertical fine scroll changes (bad lines move with it), nor what it costs.

What it must measure, on PAL and NTSC, scrolling both ways at 1, 2 and 4 pixels a frame:

1. **The panel's edge,** with the panel at the top and at the bottom, at all 8 fine scroll positions. Three methods to compare: a blank row; a second screen for the panel; an invalid graphics mode, which shows black, over the gap. For each: the raster lines lost, the cycles in a frame, the memory, and how exact the interrupt's timing must be.
2. **Sprites that cross the edge:** whether it stays clean when sprites take cycles on those lines, and how they are kept out of the panel.
3. **Moving the field** into a second screen: the cycles, spread over the frames that each speed leaves, and what it costs to turn around in the middle of a copy.
4. **Color RAM:** a color for each cell, moved with the field: whether it can be done without tearing, at which speeds, and its cycles. The scroller's design is a color for each column, or one for all, which costs nothing.
5. **What is left for the game:** the cycles in a frame with `sound.tick()` and 8 sprites, then 16.
6. **Last, and only if 1 to 5 work: the panel at the side** (part B, below).

Done when: `FINDINGS.md` in its folder answers each point with numbers and screenshots from VICE, recommends a method for the edge, and says what did not work. The next spec session reads it.

### Part A: sound and the starter

Settled on 2026-12-26: `docs/design.md`. Two milestones, each with its own branch, review and merge.

#### A3: the downloads (next)

So that a person needs neither the .NET SDK nor Git. May run beside the prototype.

- **`starter/README.md`** (`docs/design.md`, section 5).
- **A release workflow** in GitHub Actions, started by a version tag, on the model of Grousy's (`../6502-language/.github/workflows/release.yml`): `c64kit` for Windows, Linux and macOS, which runs without .NET.
- **Each download also holds** `modules/`, `starter/`, `examples/`, the user guide, `README.md` and the licenses, without build output.
- **A check of the download in the workflow:** `c64kit` from it converts the starter's music.

Done when: the workflow is written; the starter from the Windows download, made on the developer's machine, builds with its script, in a folder outside this repository, with the download's `c64kit`; and `docs/status.md` lists what the developer does to release.

The workflow is not run in A3: that needs the kit's repository on GitHub, and is part of "The first release" (Not scheduled).

The user guide, `docs/guide.md`, was written on 2026-12-27. The developer can start the cavern game from here; what is hard or unclear goes in its `gaps.md`, which is input for part B.

Later: more than one effect at a time.

### Part B: the scroller, the panel and the sprites (after part A and the prototype)

- **The scroller.** Built for the direction, the panel and its place that the program chooses at build time (module parameters), so that what is not used is not in the program.
  - **Direction:** vertical or horizontal, both ways along the axis. Both axes at once with a panel comes later; until then Grousy's `scroll` does it without a panel.
  - **Status panel:** 0 rows (none) to about 6, at the top or at the bottom. It stays still.
  - **A panel at the side, a question** (the developer's interest, 2026-12-26): a vertical game with a panel 8 to 10 characters wide at the left or right. The VIC has one vertical fine scroll for the whole line, so characters in the panel would move with the field. The idea to try in the prototype: the panel's columns hold only what looks the same on every line (a plain color, vertical stripes), which hides the scroll, and its text and numbers are sprites, 3 across for 9 characters, only in the bands that have content. To measure: the sprites left for the game on those lines, the multiplexer with reserved sprites, and the copying saved by a narrower field. Built in part B only if the prototype is good.
  - **The new edge is asked for:** the scroller says which row or column it needs next, at either end, and the program fills a buffer, over several frames if it likes, from a generator or from a map of its own.
  - **Speed:** up to 4 pixels a frame.
  - To settle: the cost of turning around; a color for each cell as an option, if the prototype shows that it is good (color RAM has no second buffer; a color for each row is free when scrolling sideways, for each column when scrolling up and down); its name, which cannot be `scroll` (a module of Grousy's library); how it shares the raster handler with Grousy's `sprites`.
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
- **A view of a tile map** (the developer's idea, 2026-12-27): a framed part of the screen, for example 10 x 10 tiles of 2 x 2 characters, that moves by a whole tile when the player moves. A module of its own, apart from part B's scroller: it has no fine scroll, so it needs no interrupt, the rest of the screen stays still by itself, and a color for each cell is easy. To settle: drawing the whole view from the map each time (the spec session's proposal: one way for all directions, and changes in the map show too) or moving what is on the screen; whether the drawing can be seen; the tiles' size; whether it can be portable.
- **Text:** a message log and menus.
- **Line of sight** over a grid of cells. Portable, so it may belong in Grousy's `lib/`. See also "Grids, `g[y][x]`" (Not scheduled in Grousy's roadmap), which this game may be the reason to build.
- **Saved games** through `io`.

Done when: an example with several rooms can be left, saved, loaded and entered again with its changes kept.

## Not scheduled

- **The first release,** when the developer wants one. No milestone waits for it. The steps are in `docs/status.md`, "To release".
  - The developer makes the kit's repository on GitHub and runs the release workflow without a tag. It must give the downloads for all three systems. This is the first time that the tests and `c64kit` run on Linux and macOS, so corrections may follow.
  - It should wait for a Grousy release that has `joystick` (newer than 0.5.0). Without one, a person must build Grousy from source to use the starter.
  - Before the tag, the spec session changes what `README.md` and the guide say about how to get `c64kit`.
- A player for tunes exported from a tracker such as GoatTracker, sharing the voices with the effects; maps built from blocks of 2 x 2 characters or larger. When a game needs them. (Other platforms get kits of their own.)
