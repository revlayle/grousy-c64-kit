# Roadmap archive

Finished milestones, moved here unchanged by `/merge`. Search it; do not read it whole.

#### A1: the converter and the sound engine (next)

Needs only Grousy 0.5.0. `docs/design.md`, sections 1 to 3.

- **The repository's projects:** `tools/C64Kit/` and `tests/C64Kit.Tests/`, with tests that run the `grousy` program.
- **`c64kit music`:** instruments, effects and songs from text files to Grousy modules, with errors by file, line and column.
- **`modules/sound.grousy`:** the two games' engine, with the voice for effects, NTSC, music or effects left out, and the corrections of section 3.2.

Done when: the tests of section 3.8 pass; both games' music files convert, and differ from the old engine only as the design says, with the comparison in `docs/status.md`; a song and effects play in VICE, PAL and NTSC; and the module's comment and `docs/status.md` give its cost in bytes and cycles.

#### A2: the first examples and the starter (next)

`docs/design.md`, sections 4 and 5. What it needs is there: A1 is merged, and Grousy's `joystick` is on its `main`.

- **First, in `modules/sound.grousy`: a refused effect changes nothing** (section 3.2), with a test in place of the one that holds the old behavior, and the module's comments and its cost brought up to date. The comparison with the old engine then has one more known difference.
- **`examples/01-joystick-sprite`** and **`examples/02-sound-tester`.**
- **`starter/`** with its build script. Kit 1b adds art files to it.
- **The test that each copy of a module is the file in `modules/`.**

Done when: a refused effect leaves the one that plays as it would be without it; the examples and the starter build in the tests and run in VICE, PAL and NTSC; and a copy of `starter/` outside this repository builds with its script.

#### A3: the downloads (next)

So that a person needs neither the .NET SDK nor Git. May run beside the prototype.

- **`starter/README.md`** (`docs/design.md`, section 5).
- **A release workflow** in GitHub Actions, started by a version tag, on the model of Grousy's (`../6502-language/.github/workflows/release.yml`): `c64kit` for Windows, Linux and macOS, which runs without .NET.
- **Each download also holds** `modules/`, `starter/`, `examples/`, the user guide, `README.md` and the licenses, without build output.
- **A check of the download in the workflow:** `c64kit` from it converts the starter's music.

Done when: the workflow is written; the starter from the Windows download, made on the developer's machine, builds with its script, in a folder outside this repository, with the download's `c64kit`; and `docs/status.md` lists what the developer does to release.

The workflow is not run in A3: that needs the kit's repository on GitHub, and is part of "The first release" (Not scheduled).
