# CI pipeline: handoff

For Rafif and AI-RAF. Built by Budi's side (BUD + C-BUD), cards C-0003 and C-0017.
You run and read it every day; changes in `.github/` and `tools/` are reviewed by Budi.

## Before you push

```bash
tools/run-tests.sh              # core suite: Sim and Data, .NET SDK 11.0.100 (the version CI uses), no Unity
tools/run-tests.sh --editmode   # Unity EditMode, Unity 6000.3.28f1, project closed
tools/run-tests.sh --playmode   # fails while no PlayMode test exists
bash tools/watchdog.sh          # documents, then the core suite
```

Other Unity location: set `UNITY_PATH`. Results and logs: `Logs/tests/`. Quote the count line, the
version and the commit in the PR.

| Output | Meaning |
|---|---|
| `N passed, 0 failed, 0 skipped or other` and `ok` | Tests ran and all passed |
| `no result file` | Compile error, or nothing ran: read the output above it |
| `0 tests ran` | Nothing was tested. This is a failure |
| `skipped or other` above 0 | An ignored or inconclusive test. This is a failure |
| `lock file is inconsistent` | A package changed without `packages.lock.json` |
| `is not Unity <version>` | Wrong editor. `RFL_ANY_UNITY=1` only in a throw-away copy: it rewrites project files |
| `at least N expected` | Tests disappeared. Find out why |
| `build files outside` | Remove the file named |
| `skipped: 0 tests run` | Only in the docs job. Never evidence |

## On GitHub

- `watchdog`: documents only. Green says nothing about tests.
- `core-tests`: the core suite on Linux, Mac and Windows. It uses no secret, so every pull request
  runs it without approval.
- Not covered: Unity itself (scenes, prefabs, Game and Editor code, PlayMode). Run those on your Mac
  and quote them. Green `core-tests` says nothing about them.
- Read the count in the log. Fewer tests than `main` needs a reason in the PR.

## Rules for code in the core suite

- `Assets/RFL/Sim` and `Assets/RFL/Data` never use Unity, and build as netstandard2.1 with C# 9. Newer
  .NET types do not compile. Code inside `#if UNITY_...` is not compiled here at all.
- A change to Sim or Data also needs `tools/run-tests.sh --editmode` on your Mac, quoted in the PR.
- An EditMode test that needs Unity goes in `Assets/RFL/Tests/EditMode/Unity/`. No file in `tools/` changes for that.
- `minimum_tests.txt` in the root: the run fails below this count. Raise it when tests are added (every
  card allows that line); lowering it needs Budi.
- Build files (`Directory.*`, `nuget.config`, `global.json`, `*.runsettings`) outside `tools/core_tests`, and any unexpected file inside it, fail the run.
  That includes a worktree inside the checkout (use `../wt-...`) and IDE files in `tools/core_tests`.
- One core run at a time per checkout: `watchdog.sh` beside `run-tests.sh` stops with a lock message.
- New package: Budi's review first, then restore with a new lock file on the reviewed content.
- A PR that touches `.github/` or `tools/`, or lowers `minimum_tests.txt`, can change its own checker: its
  green is no evidence. CI also fails when the minimum drops below `main`; a wanted drop needs a DN
  that names the PR; Budi alone then merges that PR with `core-minimum` as the only red job. Budi
  reads it and runs `main`'s version of the check on it.

## Take-over check

1. Branch from `main`, add one failing EditMode test, open a draft PR: `core-tests` must be red on all three.
2. Replace it with a compile error: red. Remove it: green, with the same count as `main`. Close without merging.
3. Write the run links in card C-0017.

## Do not

- set `RFL_DOCS_ONLY` outside the docs step, except to check the documents of an unreviewed branch
- delete, skip or weaken a test to get green
- add a secret, an environment, `pull_request_target` or write permissions to a workflow
- use a tag instead of a commit for an action
- add a self-hosted runner while the repository is public
- make a missing tool pass, or run an unreviewed branch's tests on your machine
- merge, or ask to merge, with `core-tests` red: an admin bypass does not make it green
  (only exception: the DN for a lower minimum, above)

## Once, by Budi

After the first green run on `main`, add `core-tests` to the required checks of `protect-main`.
