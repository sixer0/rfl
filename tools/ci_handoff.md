# CI pipeline: handoff

For Rafif and AI-RAF. Built by Budi's side (BUD + C-BUD), cards C-0003 and C-0017.
You run and read it every day; changes in `.github/` and `tools/` are reviewed by Budi.

## Before you push

```bash
tools/run-tests.sh              # core suite: Sim and Data, .NET SDK 10 or newer, no Unity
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
| `skipped: 0 tests run` | Only in the docs job. Never evidence |

## On GitHub

- `watchdog`: documents only. Green says nothing about tests.
- `core-tests`: the core suite on Linux, Mac and Windows. It uses no secret, so every pull request
  runs it without approval.
- Not covered: Unity itself (scenes, prefabs, Game and Editor code, PlayMode). Run those on your Mac
  and quote them. Green `core-tests` says nothing about them.
- Read the count in the log. Fewer tests than `main` needs a reason in the PR.

## Rules for code in the core suite

- `Assets/RFL/Sim` and `Assets/RFL/Data` never use Unity. If they do, the suite stops compiling.
- An EditMode test that needs Unity gets a `Compile Remove` line in `tools/core_tests/RFL.CoreTests.csproj`.
  Budi reviews each line.
- New package: change the version, run `dotnet restore tools/core_tests`, commit the lock file.

## Take-over check

1. Branch from `main`, add one failing EditMode test, open a draft PR: `core-tests` must be red on all three.
2. Replace it with a compile error: red. Remove it: green, with the same count as `main`. Close without merging.
3. Write the run links in card C-0017.

## Do not

- set `RFL_DOCS_ONLY` outside the docs step, or make a missing tool pass
- delete, skip or weaken a test to get green
- add a secret, an environment, `pull_request_target` or write permissions to a workflow
- use a tag instead of a commit for an action
- add a self-hosted runner while the repository is public
- run an unreviewed branch on your machine; `RFL_DOCS_ONLY=1 bash tools/watchdog.sh` checks documents only

## Once, by Budi

After the first green run on `main`, add `core-tests` to the required checks of `protect-main`.
The `unity-ci` environment that GitHub created is unused and holds no secret; delete it when convenient.
