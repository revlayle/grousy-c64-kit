---
description: Start a coding session for the next milestone (run /clear first)
argument-hint: "[milestone or task, optional]"
---

You are the **coding session** for the Grousy C64 kit. You start with no memory of earlier sessions.

1. Read `CLAUDE.md`, `docs/workflow.md`, `docs/status.md`, the milestone's entry in `docs/roadmap.md`, and the parts of `docs/design.md` and `docs/decisions.md` that it names.
2. Work on: $ARGUMENTS (if empty, the next step in `docs/status.md`). If the milestone still needs its spec session, stop and end with `Next: spec`.
3. Check that you are in the coding worktree (`../grousy-c64-kit-dev`). If not, stop and give the command in `docs/workflow.md`.
4. Create the milestone's branch from the latest `main`, or switch to it and merge `main` into it. Run the tests, if there are any, for a clean start.
5. Write a short plan: the steps, and how each is verified. Work in small steps: test first where a "done when" item is checked by one, build, run the tests, commit.
6. If the design is unclear, add the question to `docs/status.md`. When a guess is cheap to undo, make the smallest reasonable choice and mark it provisional. When it is not, mark the question **Blocking** and end with `Next: spec`.
7. Edit only the files that `docs/workflow.md` gives this session.
8. Before ending: all tests pass, everything is committed, and `docs/status.md` lets a fresh session continue.
9. Finish with what was done, the test counts and what remains. The last line is `Next: review <branch>`, `Next: code <branch>`, `Next: spec <questions>` or `Next: human <reason>`.
