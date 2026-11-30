# CI pipeline: handoff

For Rafif and AI-RAF. Built by Budi's side (BUD + C-BUD), cards C-0003 and C-0017.
You run and read it every day; changes in `.github/` and `tools/` are reviewed by Budi.

## Before you push

```bash
tools/run-tests.sh
tools/run-tests.sh --playmode   # fails while no PlayMode test exists
bash tools/watchdog.sh          # documents, then the EditMode suite
```

Needs Unity 6000.3.28f1 from the Hub, project closed. Other location: set `UNITY_PATH`. Results
and log are in `Logs/tests/`. Quote the count line, the Unity version and the commit in the PR.

| Output | Meaning |
|---|---|
| `N passed, 0 failed` and `ok` | Tests ran and passed |
| `no result file` | Compile error, missing licence, or Unity did not start: read the log |
| `0 tests ran` | Nothing was tested. This is a failure |
| `is not Unity <version>` | Wrong editor. `RFL_ANY_UNITY=1` only in a throw-away copy: it rewrites project files |
| `skipped: 0 Unity tests run` | Only in the docs job. Never evidence |

## On GitHub

- `watchdog`: documents only. Green says nothing about tests.
- `unity-linux`: EditMode on Unity 6000.3.28f1. Waits for Budi's approval on every run, because
  it can read the licence secrets. Not approved means not run. Results: artifact `unity-linux-results`.
- Windows and Mac have no job yet (APP-002). PlayMode runs on your Mac until a card adds the job.

## Take-over check

1. Branch from `main`, add one failing EditMode test, open a draft PR: `unity-linux` must be red.
2. Remove the test: it must be green, with the count in the log. Close the PR without merging.
3. Write the two run links in card C-0017.

## Changing the Unity version

In one PR: `ProjectVersion.txt`, the version line and the image tag with its digest in
`unity-tests.yml`, and this file. Needs a DN.

## Do not

- set `RFL_DOCS_ONLY` outside the docs step, or make a missing Unity pass
- delete, skip or weaken a test to get green
- print, copy or upload a secret, or add a job that uses the `unity-ci` environment
- use a tag instead of a commit or digest for an action or image
- add a self-hosted runner while the repository is public

## Once, by Budi

1. Create a Unity account used for CI only. Activate a Personal licence for it in Unity Hub; the file is
   `/Library/Application Support/Unity/Unity_lic.ulf` on Mac. Sign out of the Hub afterwards.
2. GitHub, Settings, Environments: create `unity-ci`, required reviewer Budi, administrators may not bypass.
3. Put `UNITY_LICENSE` (whole file), `UNITY_EMAIL` and `UNITY_PASSWORD` in that environment, not in the repository secrets.
4. After the first green run: add `unity-linux` to the required checks of `protect-main`, and turn on
   review from code owners.
