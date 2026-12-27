# Second review of A3: the downloads

Branch `a3-release` at `33844e2`, 2026-12-27. The first review is `docs/reviews/a3.md`.

Verdict: ready

Since the first review only `.github/workflows/release.yml` and `docs/status.md` have changed, besides what came from `main`.

## The first review's must-fix item

1. **No longer asked for: a run of the workflow on GitHub.** The roadmap and `docs/decisions.md` (2026-12-27, "A3 does not wait for GitHub") moved it to "The first release".

A run was made all the same, [52142326271](https://github.com/revlayle/grousy-c64-kit/actions/runs/52142326271), of the commit before the correction. GitHub's list of its jobs agrees with `docs/status.md`: Linux and macOS on Intel passed, Windows failed at "Get Grousy", and macOS on Apple silicon still waits for a machine.

## The correction

On Windows the workflow now unpacks with `Expand-Archive`, for Grousy and for the download. The cause, a missing `unzip`, is taken from the exit code 127; the log was not read here either. Nothing else in that step is likely to give 127: `curl` is the only other program in it. **The corrected workflow has not run on GitHub.** That is step 2 of "To release".

## Must fix

None.

## Suggestions

None.

## What was checked

All on Windows, in a new clone of the branch in a temporary folder with a space in its name.

- **The tests:** 202 of 202 with a debug build of Grousy's repository. With the workflow's filter and the released zip of Grousy 0.5.0, unpacked with `Expand-Archive`: 196 of 196.
- **`package.ps1 win-x64`,** started from Git Bash and from PowerShell, which use different `tar` programs. The zip has what the roadmap asks for and no build output.
- **The workflow's "Try the download"** step, taken from the file, passes.
- **The download's starter,** copied outside the repository to a folder with a space in its name, with the download's `c64kit`: `build.bat` and `build.sh` write the same `game.prg`. With a mistake in `game.txt`, both stop with exit code 1 and the file, line and column.
- **A version and a tag,** as the workflow gives them, are in the zip's name, in `c64kit.exe` and in the links.
- **`actionlint`,** its newest version, finds nothing in the corrected workflow. `docs/status.md` says that this was not done after the correction.

Not checked: the Linux and macOS downloads, beyond the result of the run above, and the macOS command in the release notes.

No converter code changed, so there are no new converter errors to test. The modules are unchanged.

## For the spec session

- `docs/roadmap.md`, "The first release", says that the tests have not yet run on Linux and macOS, and that the repository must still be made. Both are out of date.
- The three questions in `docs/status.md` do not block the merge. The first review's remarks on them still hold.
- `README.md` and the guide in the download still say to build `c64kit` from the repository. This is step 4 of "To release", to be done before the tag.

## Done when

- [x] **The workflow is written.**
- [x] **The starter from the Windows download, made on the developer's machine, builds with its script,** outside this repository, with the download's `c64kit`.
- [x] **`docs/status.md` lists what the developer does to release.**

The rest of the milestone's entry: `starter/README.md` has what `docs/design.md`, section 5, asks for, and the workflow tries each download by converting the starter's music.

## Design rules

Kept. No new NuGet package, and nothing is asked of `grousy` or `grousy.json`.
