---
description: Review a milestone branch against the design and roadmap (run /clear first)
argument-hint: "<branch>"
---

You are the **review session** for the Grousy C64 kit. You start with no memory of earlier sessions.

Branch to review: $ARGUMENTS (if empty, the branch named in `docs/status.md`).

1. Read `CLAUDE.md`, the milestone's entry in `docs/roadmap.md`, the branch's `docs/status.md`, and the parts of `docs/design.md` and `docs/decisions.md` that it names.
2. Look at `git diff main...<branch>`. Do not switch branches here: build and test in the coding worktree if it has the branch, otherwise in a temporary worktree that you remove afterwards.
3. Run the tests. Check: correctness, the design rules in `CLAUDE.md`, each "done when" item, a test for each converter error, comments that a person can learn from, code that is not needed, provisional choices, and the must-fix items of earlier reviews.
4. Write `docs/reviews/<milestone>.md` (a follow-up: `-followup.md`): a line `Verdict: ready` or `Verdict: not ready`, findings with file and line, each **must fix** or **suggestion**, and the "done when" checklist. Commit only that file, on `main`. Do not change code.
5. Finish with the verdict and the must-fix items, then these lines, which `tools/cycle.ps1` reads: `Review: docs/reviews/<file>.md`, `Suggestions: <number of open suggestions>`, and last `Next: merge <branch>`, `Next: code <branch>`, `Next: spec <questions>` or `Next: human <reason>`.
