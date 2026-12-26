# Roadmap archive

Finished milestones, moved here unchanged by `/merge`. Search it; do not read it whole.

#### A1: the converter and the sound engine (next)

Needs only Grousy 0.5.0. `docs/design.md`, sections 1 to 3.

- **The repository's projects:** `tools/C64Kit/` and `tests/C64Kit.Tests/`, with tests that run the `grousy` program.
- **`c64kit music`:** instruments, effects and songs from text files to Grousy modules, with errors by file, line and column.
- **`modules/sound.grousy`:** the two games' engine, with the voice for effects, NTSC, music or effects left out, and the corrections of section 3.2.

Done when: the tests of section 3.8 pass; both games' music files convert, and differ from the old engine only as the design says, with the comparison in `docs/status.md`; a song and effects play in VICE, PAL and NTSC; and the module's comment and `docs/status.md` give its cost in bytes and cycles.
