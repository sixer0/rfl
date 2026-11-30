# Decision and card drafts (DOC-010)

Prepared by C-BUD on 2026-11-30. Budi agreed to the recommended direction that day. Each entry
becomes binding when Budi merges this file; DN-003 also needs Rafif's written agreement on the
pull request. Afterwards the entries move unchanged to `decision-log.md` and the cards to
`docs/cards/C-nnnn.md`.

## Decisions (newest on top)

```text
DN-005 | 2026-11-30 | decider: BUD
C-BUD prepares the code-review and security-review verdicts; Budi confirms them.
Options: the author writes them vs C-BUD prepares them.
Evidence: GIT-WORKFLOW requires both verdicts and names no author for them.
Choice: C-BUD prepares, Budi confirms. The PR author does not review their own work.
Revisit: when another reviewer joins.

DN-004 | 2026-11-30 | decider: BUD
The 16-bit input frame moves from APP-006 to APP-016.
Options: move the box vs split APP-006 into two tickets (both proposed by Rafif on PR 13).
Evidence: InputFrame.cs is absent from main; three other Sim files in commit 8beff27 use it.
Choice: move the box; APP-006 now depends on APP-016 and keeps its Done when.
Revisit: if the frame layout changes while APP-006 is built.

DN-003 | 2026-11-30 | decider: BUD and RAF (waiver of SDLC rule 14)
Tuning values may stay in C# until APP-005 loads them from data.
Options: temporary waiver vs build APP-005 before the simulation port.
Evidence: no importer exists; finding 7.5 lists values that differ from the manual.
Choice: waiver for code carried from commit 8beff27 only. Every value has a backlog line: card,
file:line, manual value, code value. No new tuning literal is added.
Revisit: when APP-005 closes; the waiver ends there. APP-007 cannot close before it.

DN-002 | 2026-11-30 | decider: BUD
Windows checks of APP-001 and APP-003 move to APP-002; the frame-rate box is reworded.
Options: keep the cards open until a Windows PC is attached vs move the checks.
Evidence: GIT-WORKFLOW merges a card only with every box ticked; no Windows runner exists yet.
CODING-STANDARD asks for VSync on and lets rendering exceed 60 Hz.
Choice: move the checks; simulation stays at 60 ticks/s and rendering follows VSync. The Windows
hash comparison of APP-004 and SDLC rule 12 stays as written.
Revisit: when the Windows runner is attached.

DN-001 | 2026-11-30 | decider: BUD
PR 10 and PR 11 stay in main although boxes were open when they merged.
Options: accept in writing vs revert PR 11 and PR 10.
Evidence: main a47ccb6 compiled without errors and passed 34 RFL EditMode tests, run by C-BUD on
Unity 6000.3.29f1, macOS only. Boot scene, frame rate and Windows checks were open.
Choice: accept; the open work is in APP-001 (C-0001) and APP-002. This does not record a review.
Revisit: if C-0001 is not merged by 4 Dec 2026.
```

## Cards

Boxes and Check lines copy the tickets as revised on PR 13.

### C-0001

```markdown
# C-0001 — Unity project skeleton

Ticket: APP-001 · Chapter: 13 · Owner: RAF + AI-RAF
Stop point: after the line-endings, merge-driver and ignore-rule box
Check: project opens clean on Mac, zero console errors, boot scene shows camera + light
Status: todo

- [ ] Create Unity 6.3 LTS project, URP active
- [ ] Assembly definitions per Chapter 13 paths (RFL.Sim, RFL.Data, RFL.Game, RFL.Editor)
- [ ] Boot scene: Main Camera + Directional Light
- [ ] Fixed timestep 1/60; simulation 60 ticks/s; render follows VSync, on in the PC level (DN-002; 5.4)
- [ ] Linear color space, HDR on
- [ ] Line endings, Unity merge-driver notes and test-scene ignore rule (5.5, 5.6, 5.10)

Notes: boxes already met by main are re-checked, then ticked with evidence. The scene is
Assets/RFL/Scenes/Boot.unity, build scene 0. Merge-driver notes go in GIT-WORKFLOW.md.
Extra evidence in the PR: 34 EditMode tests still pass; watchdog green.
```

### C-0002

```markdown
# C-0002 — Local test entry script

Ticket: APP-031 · Chapter: 13 · Owner: RAF + AI-RAF
Stop point: after the docs-CI skip box
Check: one command runs the EditMode suite headless on Mac; a failing or missing test run exits non-zero
Status: todo

- [ ] tools/run-tests.sh runs the EditMode suite headless
- [ ] Unity path found from ProjectVersion.txt or an environment variable; absent Unity exits non-zero locally
- [ ] Zero tests run, compile error and test failure each exit non-zero; each shown once in the PR body
- [ ] Prints passed and failed counts of the RFL suites
- [ ] Docs CI (CI variable set, no Unity) skips with a clear message and exit 0, until APP-002 adds Unity there
```

### C-0003

```markdown
# C-0003 — Baseline fight-simulation port

Ticket: APP-016 · Chapter: 13 (plus 2, fight data, SDLC rule 7) · Owner: RAF + AI-RAF
Stop point: after the list of absent mechanics is in this card
Check: trade and time-out dash regression tests pass with every ported test; missing mechanics and differing values are listed against APP-005 to APP-009
Status: todo

- [ ] DN-003 approved by Budi and Rafif: tuning values stay in C# until APP-005, each one listed in docs/state/backlog.md (7.5)
- [ ] One 16-bit input frame per player per tick (from APP-006, DN-004)
- [ ] 7.1: simultaneous jabs both deal their damage; regression test
- [ ] 7.3: a dash asked for on the time-out tick does not repeat in RoundOver; regression test
- [ ] 7.4: stun-frame convention decided and documented; advantage test per starter move
- [ ] Determinism test uses the full input set over one full round, with a golden hash (7.7)
- [ ] Jump, crouch, walk, dash and wake-up listed in the card as carried behaviour
- [ ] List of what is absent: parry, sidestep, chord, throw, submission, per-part pools, groggy immunity (7.2)

Notes: new branch from main; commit 8beff27 is the source, with the noreply author address.
```

### C-0004

```markdown
# C-0004 — Project Fighter intake note

Ticket: DOC-008 · Chapter: none, repository note · Owner: RAF + AI-RAF
Stop point: after corrections 3.2 to 3.6; decisions 1 to 5 wait for Budi
Check: note in main and its five decisions answered
Status: todo

- [x] Note in the mission folder
- [ ] Corrections 3.2 to 3.6 applied
- [ ] Budi answers decisions 1 to 5; answers recorded in decision-log.md

Notes: Budi's answers are needed before this card's PR can merge. The proposal of the note
to merge PR 7 and PR 8 as built is replaced by C-0003 and the later cards (3.1).
```
