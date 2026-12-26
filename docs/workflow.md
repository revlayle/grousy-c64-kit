# Development workflow

The same as Grousy's (`../6502-language/docs/workflow.md`), without its unattended loop. Each session starts with `/clear` and its command, and knows only what is in the files.

| Session | Works on | Edits |
|---|---|---|
| `/spec` | Design discussions | `docs/design.md`, `docs/decisions.md`, `docs/roadmap.md`, `docs/roadmap-archive.md`, `docs/workflow.md`, `CLAUDE.md`, `README.md`, `.claude/commands/`, `.gitignore` |
| `/code` | One milestone, or part of one, on a branch | everything else but `docs/reviews/` and the licenses |
| `/review <branch>` | A milestone's branch | `docs/reviews/` |
| `/merge <branch>` | A branch whose review says `Verdict: ready` | the milestone's entry, from `docs/roadmap.md` to `docs/roadmap-archive.md` |

A session never edits another's files. The spec, review and merge sessions use this checkout; coding uses a worktree, made once:

```
git worktree add ../grousy-c64-kit-dev main --detach
```

Each `/code` and `/review` session ends with a line `Next: review <branch>`, `Next: code <branch>`, `Next: merge <branch>`, `Next: spec <questions>` or `Next: human <reason>`.
