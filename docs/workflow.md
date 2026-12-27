# Development workflow

The same as Grousy's (`../6502-language/docs/workflow.md`). Each session starts with `/clear` and its command, and knows only what is in the files.

| Session | Works on | Edits |
|---|---|---|
| `/spec` | Design discussions, the user guide | `docs/guide.md`, `docs/design.md`, `docs/decisions.md`, `docs/roadmap.md`, `docs/roadmap-archive.md`, `docs/workflow.md`, `CLAUDE.md`, `README.md`, `.claude/commands/`, `tools/cycle.ps1`, `.gitignore` |
| `/code` | One milestone, or part of one, on a branch | everything else but `docs/reviews/` and the licenses |
| `/review <branch>` | A milestone's branch | `docs/reviews/` |
| `/merge <branch>` | A branch whose review says `Verdict: ready` | the milestone's entry, from `docs/roadmap.md` to `docs/roadmap-archive.md` |
| `/cycle [branch]` | Running the code and review loop unattended | nothing; the spec session's files once it answers a blocking question |

A session never edits another's files. The spec, review and merge sessions use this checkout; coding uses a worktree, made once:

```
git worktree add ../grousy-c64-kit-dev main --detach
```

Each `/code` and `/review` session ends with a line `Next: review <branch>`, `Next: code <branch>`, `Next: merge <branch>`, `Next: spec <questions>` or `Next: human <reason>`.

`/review` also gives `Review: <file>` and `Suggestions: <number>` before it.

## Running the loop unattended

`tools/cycle.ps1 <branch>` runs `/code` in the coding worktree, then `/review` in this checkout, again and again, each a new headless Claude session. `/cycle` runs the script from a Claude session and reports on it.

```
pwsh tools/cycle.ps1 a1-sound -Task "A1"       # a new milestone: the first /code creates the branch
pwsh tools/cycle.ps1 a1-sound -Rounds 1        # code, then review
pwsh tools/cycle.ps1 a1-sound -Start review    # review first
```

- **It stops** when the branch is ready to merge, on a blocking question, on `Next: human`, when the worktree is on another branch, or after `-Rounds` reviews (3 by default). A ready review with suggestions gets one more round first. It never merges.
- **Permissions:** the steps run in `auto` permission mode, and what would need a prompt is denied.
- **Cost:** `-BudgetUsd` limits each run of a step (25 by default). A step stopped by a usage limit is tried again every 30 minutes, for at most 12 hours.
- **Logs** are in `cycle-logs/`, one file for each step.
- **What nobody has heard or seen is not finished:** the developer listens to sound and looks at the screen in VICE before `/merge`.
- **Never run the loop and another session on the same branch at the same time.**
