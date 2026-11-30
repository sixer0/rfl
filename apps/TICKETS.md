# Apps tickets — MVP week milestone

Milestone (week of 24 Nov 2026): game menu layout + training mode carrying every base
mechanic. Assignees stay blank until the Monday stand-up. One ticket = one task card
`C-nnnn` in `docs/cards/`; tick the checklist boxes per line as work lands; the
"Done when" line is the acceptance check for the review pack.

Stack: Unity 6.3 LTS + URP, C#. Own deterministic core: Q48.16 fixed-point, 60 ticks/s,
one MatchState block (~448 bytes), no engine physics, no floats or wall clocks in the core.
Tick budget ≤ 0.30 ms on the minimum PC (4-core, GTX 1060/RX 580 class, 8 GB).
REQ-019a: 1% low ≥ 58 fps. REQ-019b: press-to-screen ≤ 50 ms. Tests run through
`tools/run-tests.sh`; CI: GameCI Linux + per-Mac + Windows IL2CPP self-hosted runner.

## APP-001 · Unity project skeleton
Window: 30 Nov – 1 Dec 2026 · Depends: — · Done when: project opens clean on Mac, zero console errors, boot scene shows camera + light
Assignee:

- [ ] Create Unity 6.3 LTS project, URP active
- [ ] Assembly definitions per Chapter 13 paths (RFL.Sim, RFL.Data, RFL.Game, RFL.Editor)
- [ ] Boot scene: Main Camera + Directional Light
- [ ] Fixed timestep 1/60; simulation 60 ticks/s; render follows VSync, on in the PC level (DN-002; 5.4)
- [ ] Linear color space, HDR on
- [ ] Line endings, Unity merge-driver notes and test-scene ignore rule (5.5, 5.6, 5.10)

## APP-002 · Test runner and CI
Window: day 1–2 · Depends: APP-001, APP-031 · Done when: every push runs all suites; a failing suite blocks merge
Assignee:

- [ ] GitHub Actions workflow with GameCI on Linux runners
- [ ] Per-Mac check job and Windows IL2CPP self-hosted job
- [ ] Windows 11 PC: project opens, boot scene loads, zero errors (from APP-001, DN-002)
- [ ] Windows: APP-003 EditMode tests green (from APP-003, DN-002)
- [ ] Status badge on repo home
- [ ] Branch protection: checks must pass before merge

## APP-003 · Q48.16 fixed-point type
Window: day 2 · Depends: APP-001 · Done when: EditMode tests green on Mac; no floats in core code
Assignee:

- [ ] Fix struct: fromInt, fromRaw, add, sub, mul, div, compare, toString
- [ ] Seeded deterministic RNG; no UnityEngine.Random or System.Random in core
- [ ] EditMode test per operation
- [ ] State-hash helper for snapshots

## APP-004 · Determinism guard
Window: day 2–3 · Depends: APP-003 · Done when: same seed + inputs give equal hash after 10,000 ticks on Mac and Windows CI
Assignee:

- [ ] Scripted match: fixed input frames, 10,000 ticks
- [ ] Emit state hash at tick 10,000
- [ ] CI compares hashes across both machines
- [ ] Result line stored in the MVP evidence pack

## APP-005 · Data importer
Window: day 3 · Depends: APP-003, STO-002, STO-005 · Done when: importer exits 0; report lists every value with source file and row
Assignee:

- [ ] Read tuning.json and moves.csv into read-only tables at load
- [ ] Validate clip length = startup + active + recovery per row
- [ ] Reject fixture: one bad clip length fails the import
- [ ] Import report prints file and row per value
- [ ] CI grep guard: 0 tuning numbers in Assets/RFL/Sim/

## APP-006 · Input layer
Window: day 3 · Depends: APP-003, APP-016 (input frame) · Done when: pad and keyboard produce identical frames for the same presses; CPU writes the same format
Assignee:

- [ ] Input polled once per tick, right before the sim step
- [ ] Buffer 8 f, chord 3 f, double-tap 12 f
- [ ] CPU opponent writes the same frame format

## APP-007 · Combat mechanics core
Window: day 3–4 · Depends: APP-005, APP-006 · Done when: punch-block-sidestep exchange reads as fun in a grey box
Assignee:

- [ ] Health and stamina pools; regen 2.5%/s, x1.5 while blocking
- [ ] Block with arm chip 15% of hit
- [ ] Parry: fresh press back/LT only, highs and mids, window 6/5/4 f, lockout 8 f
- [ ] Sidestep dodges straights on frames 4–12; dash 1.8 m in 16 f; steps and dashes cost stamina, walk/duck/block free
- [ ] Hit-stop: light 4 f, heavy 8 f, both robots freeze, render keeps drawing, round timer pauses
- [ ] Pushback: block 0.3 m, hit 0.4 m

## APP-008 · Damage model
Window: day 4 · Depends: APP-007 · Done when: a paused frame after round 2 shows the most damaged part without the HUD
Assignee:

- [ ] Part pools 35/50/25/25/35% of HP; a broken part slows that limb
- [ ] All-damage multiplier x1.5
- [ ] Groggy 40 f on counter-hit during startup; immune 3 s after
- [ ] OVERLOAD builds 6–20% on clean hits, drains 3%/s after 1.5 s unhit, stalls 90 f with +25% damage taken
- [ ] Juggle scaling 100/80/65/50/40/30%; cap 2 hits and 20% of max HP
- [ ] Corner break heals 30% of lost HP; KO'd robot starts the next round at ≥ 40% HP

## APP-009 · Round and match flow
Window: day 4–5 · Depends: APP-008 · Done when: a full best-of-5 ends on KO, submission or time-out with carry-over
Assignee:

- [ ] Best of 5, first to 3, rounds of 90 s
- [ ] Round ends on KO, submission, or larger share of max HP at time-out; no judges
- [ ] HP, part damage and stamina carry between rounds
- [ ] Submission: lock read, defender matches direction within 30 f, stamina check ±20 points
- [ ] Throw: same-side punch + kick within 3 f; break with matching punch within 12 f
- [ ] Wake-up invulnerable for the first 6 f

## APP-010 · Training mode
Window: day 5–6 · Depends: APP-007 to APP-009 · Done when: every base mechanic is demonstrable inside training mode, one by one
Assignee:

- [ ] Infinite-round toggle (timer off)
- [ ] Dummy presets: idle, blocks seen hits, punishes minus moves
- [ ] Frame-data panel: startup, active, recovery, on block, on hit per move
- [ ] Input history strip for both sides
- [ ] Hitbox/hurtbox debug overlay
- [ ] Instant reset: positions, meters, parts

## APP-011 · Menu layout
Window: day 5–6 · Depends: APP-001 · Done when: boot → title → mode select → settings → pause → credits all reachable; smallest text ≥ 10.4 px at 1280x800
Assignee:

- [ ] Title screen with league framing
- [ ] Mode select: Training first choice, Versus stub visible
- [ ] Settings: screen-shake slider 0–100%, reduced-motion sets 30%, language ID/EN
- [ ] Pause overlay with resume and quit
- [ ] Credits strip
- [ ] Controller prompts on every screen

## APP-012 · HUD
Window: day 6 · Depends: APP-011 · Done when: HUD readable through a full match without hiding the fight read
Assignee:

- [ ] Health bars with damage chip, drained after 400 ms
- [ ] Stamina bar; OVERLOAD gauge with vent glow
- [ ] Round pips and round timer
- [ ] Groggy and OVERLOAD status icons

## APP-013 · Audio integration hooks
Window: day 6–7 · Depends: APP-010, ART-009 · Done when: every cue lands ≤ 45 ms after picture in a captured playtest
Assignee:

- [ ] Play layered hit sounds from simulation events
- [ ] Pitch variation ±2 semitones on repeated cues
- [ ] Whooshes tied to startup frames
- [ ] Menu and UI click cues

## APP-014 · Performance pass
Window: day 7 · Depends: APP-013 · Done when: profiler capture meets budget on the minimum PC
Assignee:

- [ ] Tick ≤ 0.30 ms on a GTX 1060/RX 580 class machine
- [ ] 60 fps steady; 1% low ≥ 58
- [ ] Press-to-screen ≤ 50 ms (maxQueuedFrames=1, vsync on, no triple buffering)
- [ ] Frame-time graph flat through hit-stop

## APP-015 · MVP build and review pack
Window: day 7 · Depends: APP-014 · Done when: Budi reviews the build and commits the outcome
Assignee:

- [ ] IL2CPP Windows build from CI
- [ ] Smoke test: boot → training → full match → quit, zero errors in Player.log
- [ ] Evidence pack docs/reports/gate-MVP.md with counts and captures
- [ ] Review ends in pass, pass with conditions, fix list or stop

# Tickets for work found in Rafif's PRs (added 2026-11-30)

Work built in PRs 7 and 8 that no ticket named. The code exists on Rafif's branches and is
not in main. Boxes stay empty until reviewed code lands. `Source` says where the code is;
finding numbers (7.1, 8.3 ...) refer to
`docs/2026-11-24_rfl-timeline-github/rafif_review_handoff.md`.

# Rework for the MVP

## APP-016 · Baseline fight-simulation port
Window: 2–4 Dec 2026 · Depends: APP-001, APP-003, APP-031 · Done when: trade and time-out dash regression tests pass with every ported test; missing mechanics and differing values are listed against APP-005 to APP-009
Assignee: Rafif (RAF)
Source: PR 7, commit `8beff27`, `Assets/RFL/Sim/`, `StarterMoves.cs`, `StarterTypes.cs`

- [ ] DN-003 approved by Budi and Rafif: tuning values stay in C# until APP-005, each one listed in docs/state/backlog.md (7.5)
- [ ] One 16-bit input frame per player per tick (from APP-006, DN-004)
- [ ] 7.1: simultaneous jabs both deal their damage; regression test
- [ ] 7.3: a dash asked for on the time-out tick does not repeat in RoundOver; regression test
- [ ] 7.4: stun-frame convention decided and documented; advantage test per starter move
- [ ] Determinism test uses the full input set over one full round, with a golden hash (7.7)
- [ ] Jump, crouch, walk, dash and wake-up listed in the card as carried behaviour
- [ ] List of what is absent: parry, sidestep, chord, throw, submission, per-part pools, groggy immunity (7.2)

## APP-017 · String-table importer and localization runtime
Window: to be set by Budi · Depends: APP-001 · Done when: importer rejects every bad fixture; language switches at runtime; 0 missing keys in ID and EN
Assignee: Rafif (RAF)
Source: PR 8, commit `02e5c9c`, `CsvTable`, `StringRow`, `StringTableImporter`, `Loc`, `LocLabel`, `Localization/`, `AddressableAssetsData/`

- [ ] Import ui_strings.csv into the ID and EN tables; copy itself stays in STO-007
- [ ] CSV tests: quotes, commas, CRLF, BOM, unterminated quote
- [ ] Reject a row whose {n} placeholders differ between ID and EN
- [ ] Missing key warns once, not every frame
- [ ] Addressables listed as a direct package; only resolvable entries in EditorBuildSettings

## APP-018 · Profile store and settings service
Window: to be set by Budi · Depends: APP-001, APP-017 · Done when: profile tests pass, including newer schema, out-of-range values and failed save
Assignee: Rafif (RAF)
Source: PR 8, commit `02e5c9c`, `Game/Profile/`

- [ ] Atomic save, corrupt file kept as .bad
- [ ] 8.7: a newer schema is never downgraded or overwritten
- [ ] 8.8: a failed save does not leave the menu stuck
- [ ] Volume and resolution values clamped on load
- [ ] No write outside Application.persistentDataPath

## APP-019 · Scene builder tool
Window: to be set by Budi · Depends: APP-001 · Done when: running it twice leaves no diff and loses no unsaved or committed scene edit
Assignee: Rafif (RAF)
Source: PR 8, commit `02e5c9c`, `Editor/ProjectSetup.cs`, `Menu.unity`, `GreyBox.unity`

- [ ] 8.9: offer to save open scenes before NewScene
- [ ] 8.9: remove the unconditional template deletes
- [ ] 8.9: keep bundleVersion and app identifier when already set
- [ ] Generated scenes contain no reference to art that is not in the repository

## APP-020 · Grey-box match view
Window: to be set by Budi · Depends: APP-006, APP-016 · Done when: one full match plays in capsules from simulation state only; two runs with the same inputs give equal hashes
Assignee: Rafif (RAF)
Source: PR 8, commit `02e5c9c`, `GreyBoxController`, `RobotView`, `MatchRequest`, `GameServices`

- [ ] 60 Hz accumulator drives Simulation.Tick; view never writes MatchState
- [ ] Capsule robots, placeholder ring, follow camera
- [ ] Unused art-prefab path removed from RobotView
- [ ] PlayMode walk test counts ticks, not real time
- [ ] Pause on controller disconnect

## APP-021 · Corner-break choice
Window: to be set by Budi · Depends: APP-009, APP-020 · Done when: a match with a corner break replays to the same hash from seed and recorded inputs
Assignee: Rafif (RAF)
Source: PR 8, commit `02e5c9c`, `CornerBreak.uxml`, `GreyBoxController` corner-break code

- [ ] 8.6: choice travels in the input stream or MatchState
- [ ] 8.6: countdown runs on ticks and its length is tuning data
- [ ] Both sides have a defined choice rule
- [ ] Screen text in ID and EN through STO-007

## APP-022 · Results screen and rematch flow
Window: to be set by Budi · Depends: APP-009, APP-011, APP-020 · Done when: match end shows winner and score; rematch and main menu both work on pad and keyboard
Assignee: Rafif (RAF)
Source: PR 8, commit `02e5c9c`, `Results.uxml`, `GreyBoxController` results code

- [ ] Winner and round score
- [ ] Rematch and main menu; no robot select in the MVP
- [ ] PlayMode test covers both exits

# New this week (30 Nov – 4 Dec 2026)

## APP-031 · Local test entry script
Window: 1–2 Dec 2026 · Depends: APP-001 · Done when: one command runs the EditMode suite headless on Mac; a failing or missing test run exits non-zero
Assignee: Rafif (RAF)
Source: first box of APP-002, split off so APP-016 can quote its output

- [ ] tools/run-tests.sh runs the EditMode suite headless
- [ ] Unity path found from ProjectVersion.txt or an environment variable; absent Unity exits non-zero locally
- [ ] Zero tests run, compile error and test failure each exit non-zero; each shown once in the PR body
- [ ] Prints passed and failed counts of the RFL suites
- [ ] Docs CI (CI variable set, no Unity) skips with a clear message and exit 0, until APP-002 adds Unity there

# Held: built, but not approved for the MVP

A ticket here records work that exists. It is not approval: no card, no merge until Budi
decides. Yes means the decision goes to `decision-log.md`, a scope change goes through a
CR; no means the ticket is closed and the code dropped. Assignee stays blank until then.

## APP-023 · Audio and display settings tabs
Window: held · Depends: APP-011, APP-018, Budi decision · Done when: every option applies, persists and has ID and EN text
Assignee:
Source: PR 8, commit `02e5c9c`, `SettingsScreen`, `SettingsTab`

- [ ] Budi decides: keep, defer or drop
- [ ] Four volume sliders
- [ ] Window mode, resolution and VSync; VSync default follows CODING-STANDARD

## APP-024 · Screenshot runner and debug hooks
Window: held · Depends: APP-020, Budi decision · Done when: a release build contains neither the runner nor the DevSet hooks
Assignee:
Source: PR 8, commit `02e5c9c`, `ShotRunner.cs`, `DevSet*` in `GreyBoxController`

- [ ] Budi decides: keep, defer or drop
- [ ] 8.3: own assembly limited to editor and development builds
- [ ] 8.5: DevSet hooks compiled out of release builds
- [ ] A step that times out fails the run

## APP-025 · Player build script
Window: held · Depends: APP-002, Budi decision · Done when: both targets build headless and a failed build exits non-zero
Assignee:
Source: PR 8, commit `02e5c9c`, `Editor/BuildScript.cs`

- [ ] Budi decides: keep, defer or drop
- [ ] Windows and macOS targets, Addressables built first
- [ ] IL2CPP set for Windows; CI use stays in APP-002 and APP-015

## APP-026 · Versus: player against player
Window: held · Depends: APP-021, MVP review, Budi decision · Done when: two devices finish a match
Assignee:
Source: PR 8, commit `02e5c9c`, `VersusScreen`, P2 join in `RobotSelectScreen`

- [ ] Budi decides: keep, defer or drop
- [ ] Until approved, APP-011 ships the visible Versus stub
- [ ] Both sides choose at the corner break

## APP-027 · Versus CPU and difficulty screen
Window: held · Depends: APP-006, MVP review, Budi decision · Done when: each level behaves as its on-screen description says
Assignee:
Source: PR 8, commit `02e5c9c`, `DifficultyScreen`, `CpuLevel`

- [ ] Budi decides: keep, defer or drop
- [ ] CPU behaviour does not exist yet: today it returns no input
- [ ] 8.2: no difficulty text ships before the behaviour it describes

## APP-028 · Robot select and POWER, SPEED types
Window: held · Depends: STO-005, MVP review, Budi decision · Done when: each selectable type plays from imported data
Assignee:
Source: PR 7, commit `8beff27` and PR 8, commit `02e5c9c`, `RobotSelectScreen`, `StarterTypes`

- [ ] Budi decides: keep, defer or drop
- [ ] Until approved, one robot in a mirror match
- [ ] POWER and SPEED rows stored marked future (STO-005)

## APP-029 · Versus intro sequence
Window: held · Depends: APP-020, Budi decision · Done when: intro plays once, can be skipped, and does not replay on training reset
Assignee:
Source: PR 8, commit `02e5c9c`, `Intro.uxml`, intro code in `GreyBoxController`

- [ ] Budi decides: keep, defer or drop
- [ ] Training instant reset (APP-010) skips it

## APP-030 · Art import tool
Window: held · Depends: ART-010, ART-011, Budi decision · Done when: re-import of an approved asset gives no diff
Assignee:
Source: Rafif's local project, `Editor/ArtImport.cs`, not pushed

- [ ] Budi decides: keep, defer or drop
- [ ] Waits for the art licence and Git LFS decision
