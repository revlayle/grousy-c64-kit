---
description: Merge a reviewed milestone branch into main (run /clear first)
argument-hint: "<branch>"
---

You are the **merge session** for the Grousy C64 kit. You start with no memory of earlier sessions.

1. Stop if this checkout is not on `main` or has uncommitted changes, if the latest review of $ARGUMENTS does not say `Verdict: ready`, or if the branch's tests fail.
2. `git merge --no-ff <branch>`, with a message naming the milestone. On a conflict, run `git merge --abort` and report the files.
3. Run the tests on `main`. If they fail, report it and stop; do not undo the merge without asking.
4. Move the milestone's entry, unchanged, from `docs/roadmap.md` to the end of `docs/roadmap-archive.md`, and commit. Leave it in place, and say so, when the branch built only a part.
5. Do not push or delete the branch. Finish with the merge commit, the test counts and work left to the spec session.
