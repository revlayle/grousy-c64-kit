# Grousy C64 kit

Modules and tools for a person who writes a C64 game in Grousy. Grousy itself (the language, the compiler, the standard library and the C64's `sprites`, `scroll` and `joystick`) is a separate repository, `../6502-language` on this machine.

## Key documents

| File | What it is | Owner |
|---|---|---|
| `docs/roadmap.md` | Milestones to do, in order, with "done when" | spec session |
| `docs/decisions.md` | Decisions and their reasons. Read before proposing a change | spec session |
| `docs/design.md` | How each module and file format works | spec session |
| `docs/guide.md` | The user guide. Its samples are built and run before a change is committed | spec session |
| `docs/status.md` | Current state, handoff notes, questions for the spec session | coding session |
| `docs/reviews/` | Review findings, one file per milestone | review session |
| `docs/workflow.md` | How the sessions work together | spec session |

Start a session with `/spec`, `/code`, `/review` or `/merge`. `/cycle` runs coding and review unattended.

## Layout

```
modules/     the Grousy modules that a game copies (MIT-0)
starter/     a project to copy (MIT-0)
examples/    step examples, each adding one thing (MIT-0)
tools/       c64kit, the converter program, in C#, and cycle.ps1 (MIT)
tests/       tests of all of the above (MIT)
```

Edit a module in `modules/` only; the examples and the starter have copies, and a test compares them.

## Design rules

1. **The person stays in control.** The game calls the kit; the kit never calls the game. The game has its own main loop and says what happens in a frame and in what order.
2. **Each module works without the others,** or can be left out for the game's own code. Where two must share something (the raster interrupt), the design says how.
3. **Nothing runs in an interrupt until the game starts it.** The module's comment says what it costs in each frame.
4. **What is not used costs nothing.** Options are module parameters.
5. **The source is written to be read,** so that a person can learn from it, copy it and change it.
6. **Converters are separate programs.** They read files that a person edits and write ordinary `.grousy` modules or binary files. Nothing is asked of `grousy` or `grousy.json`.
7. **What belongs where.** What exposes the machine or is a general technique goes in Grousy. What decides how a game is organised, or brings a file format of its own, goes here.

## Conventions

- Use the Grousy skill (`grousy`) for writing Grousy and `grousy-emulators` for running it in VICE (`C:\Vice\bin\x64sc.exe`). Both are in `../6502-language/.claude/skills/`.
- Every public name in a module has a `///` comment, as in Grousy's library: what it does, `@param`, `@returns`, with units or a range.
- A converter's error names the file and line, says what is wrong, then how to fix it. Each has a test.
- Something Grousy lacks or gets wrong goes in `docs/status.md` as a question for the spec session, which takes it to Grousy's repository. It is not worked around silently.
- No new NuGet dependencies without asking.
- Commit messages: a short summary line, then what changed and why. No co-author lines.
- `README.md` and the user documentation are written in Simplified Technical English, with the `ste-writing` skill.
