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
Window: this week (by 5 Dec 2026) · Depends: APP-035 · Done when: project opens clean on Mac, zero console errors, boot scene shows camera + light
Assignee:

- [x] Create Unity 6.3 LTS project, URP active
- [x] Assembly definitions per Chapter 13 paths (RFL.Sim, RFL.Data, RFL.Game, RFL.Editor)
- [x] Boot scene: Main Camera + Directional Light
- [x] Fixed timestep 1/60; simulation 60 ticks/s; render follows VSync, on in the PC level (DN-002; 5.4)
- [x] Linear color space, HDR on
- [x] Line endings, Unity merge-driver notes and test-scene ignore rule (5.5, 5.6, 5.10)

## APP-002 · Test runner and CI
Window: day 1–2 · Depends: APP-001, APP-035 · Done when: every push runs all suites; a failing suite blocks merge
Assignee:

- [ ] Unity suites in CI (GameCI, Mac, Windows IL2CPP) without exposing licence secrets to pull-request code; route decided in a DN
- [ ] No Unity job may skip: a Unity job without Unity fails
- [ ] Windows 11 PC: project opens, boot scene loads, zero errors (from APP-001, DN-002)
- [ ] Status badge on repo home
- [ ] Branch protection: checks must pass before merge

## APP-003 · Q48.16 fixed-point type
Window: this week (by 5 Dec 2026) · Depends: APP-001 · Done when: core suite green on Mac and Windows; no floats in core code
Assignee:

- [x] Fix struct: fromInt, fromRaw, add, sub, mul, div, compare, toString
- [x] Seeded deterministic RNG; no UnityEngine.Random or System.Random in core
- [x] EditMode test per operation
- [x] State-hash helper for snapshots

## APP-004 · Determinism guard
Window: day 2–3 · Depends: APP-002, APP-003, APP-016 · Done when: same seed + inputs give equal hash after 10,000 ticks on Mac and Windows CI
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
Window: day 3 · Depends: APP-016, APP-032 · Done when: pad and keyboard produce identical frames for the same presses; CPU writes the same format
Assignee:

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
Window: day 5–6 · Depends: APP-007, APP-008, APP-009, APP-033 · Done when: every base mechanic is demonstrable inside training mode, one by one
Assignee:

- [ ] Infinite-round toggle for the APP-033 timer-off
- [ ] Dummy presets beyond idle: blocks seen hits, punishes minus moves
- [ ] Frame-data panel: startup, active, recovery, on block, on hit per move
- [ ] Input history strip for both sides
- [ ] Hitbox/hurtbox debug overlay

## APP-011 · Menu layout
Window: day 5–6 · Depends: APP-017, APP-018, APP-034 · Done when: boot → title → mode select → settings → pause → credits all reachable; smallest text ≥ 10.4 px at 1280x800
Assignee:

- [ ] Settings: screen-shake slider 0–100%, reduced-motion sets 30%, language ID/EN
- [ ] Pause overlay: settings entry added to the APP-033 pause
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
Window: this week (by 5 Dec 2026) · Depends: APP-003, APP-031 · Done when: trade and time-out dash regression tests pass with every ported test; missing mechanics and differing values are listed against APP-005 to APP-009
Assignee: Rafif (RAF)
Source: PR 7, commit `8beff27`, `Assets/RFL/Sim/`, `Assets/RFL/Data/` (StarterMoves, StarterTypes, StarterTypeDef, WeightClass), `FightRulesTests.cs`, `SimulationTests.cs`

- [x] DN-003 approved by Budi and Rafif: tuning values stay in C# until APP-005, each one listed in docs/state/backlog.md (7.5); no new tuning literal
- [x] One 16-bit input frame per player per tick (from APP-006, DN-004)
- [x] 7.1: simultaneous jabs both deal their damage; regression test
- [x] 7.3: a dash asked for on the time-out tick does not repeat in RoundOver; regression test
- [x] POWER and SPEED rows, MatchMode and CpuLevel carried as inert data only: nothing outside the tests selects them (DN-006)
- [x] 7.4: stun-frame convention decided and documented; advantage test per starter move; the rope-stun assertion in FightRulesTests may change with it, with the reason in the PR
- [x] 7.6: seeded random inside MatchState, seeded in NewMatch and hashed
- [x] 7.9: no mutable static arrays in the carried code
- [x] Determinism test uses the full input set over one full round, with a golden hash (7.7)
- [x] Jump, crouch, walk, dash and wake-up listed in the card as carried behaviour
- [x] List of what is absent: parry, sidestep, chord, throw, submission, per-part pools, groggy immunity (7.2)

## APP-017 · String-table importer and localization runtime
Window: this week (by 5 Dec 2026) · Depends: APP-001 · Done when: importer rejects every bad fixture; language switches at runtime; 0 missing keys in ID and EN
Assignee: Rafif (RAF)
Source: PR 8, commit `02e5c9c`, `CsvTable`, `StringRow`, `StringTableImporter`, `Loc`, `LocLabel`, `Localization/`, `AddressableAssetsData/`, `ui_strings.csv`, `StringTableTests.cs`, each with its `.meta`

- [ ] Tests that need Unity go in Assets/RFL/Tests/EditMode/Unity/ (StringTableTests included); the core suite skips that folder
- [ ] LocDir inlined; no reference to ProjectSetup or Glyphs
- [ ] Rows that promise Versus or CPU features removed; robot.*, move.* and ui.class.* rows kept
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
Window: to be set by Budi · Depends: APP-006, APP-009, APP-033 · Done when: one full match plays from simulation state only; two runs with the same inputs give equal hashes
Assignee: Rafif (RAF)
Source: PR 8, commit `02e5c9c`, `GreyBoxController`, `RobotView`, `MatchRequest`, `GameServices`

- [ ] Full rounds run on the APP-033 scene; round and match end shown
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

# New this week (30 Nov – 5 Dec 2026)

## APP-031 · Local test entry script
Window: this week (by 5 Dec 2026) · Depends: — · Done when: one command runs the core suite without Unity and one runs each Unity suite; a failing, skipped or missing test run exits non-zero
Assignee: Budi (BUD) with C-BUD, then handed to Rafif
Source: first box of APP-002, split off so APP-016 can quote its output

- [ ] tools/run-tests.sh runs the engine-free suite (RFL.Sim, RFL.Data) with .NET; --editmode and --playmode run the Unity suites
- [ ] Unity path found from ProjectVersion.txt or an environment variable; absent Unity exits non-zero
- [ ] Zero tests, skipped test, compile error and failing test each exit non-zero; each shown once in the PR body
- [ ] Prints passed, failed and skipped counts of the RFL suites
- [ ] Another Unity version than the project's is refused unless RFL_ANY_UNITY=1, and then says so
- [ ] Docs CI only: RFL_DOCS_ONLY=1, set in .github/workflows/ci.yml, exits 77; no other variable skips
- [ ] Existing watchdog checks and workflow permissions unchanged; the variable is set on the docs step only
- [ ] Exit 77 without the variable, a missing script and a non-executable script each shown failing once in the PR body
- [ ] tools/watchdog.sh prints "skipped: 0 tests run" on exit 77 under RFL_DOCS_ONLY=1, fails on 77 otherwise, and fails when the script is missing or not executable

## APP-032 · Player input slice
Window: this week (by 5 Dec 2026) · Depends: APP-036 · Done when: scripted pad and keyboard presses give identical InputFrame sequences, including a tap shorter than one tick
Assignee: Rafif (RAF)
Source: PR 8, commit `02e5c9c`, `FightInput.cs`, `DeviceKind.cs`; new tests

- [x] One InputFrame sampled per tick, right before the sim step (from APP-006)
- [ ] Pad and keyboard: controls as in the design document (APP-036)
- [x] Presses latched every rendered frame, so a tap shorter than a tick is kept; nothing latched survives a focus loss; a disconnect gives empty frames
- [x] No test-only injection path in player builds
- [x] Parity test pad against keyboard

## APP-033 · Controllable main character in training
Window: this week (by 5 Dec 2026) · Depends: APP-032, APP-034, APP-036, ART-014 · Done when: from boot, with pad and with keyboard, a player opens Training, controls the main character with the controls of the design document, hits a dummy, resets, pauses and returns to the menu, with zero console errors
Assignee: Rafif (RAF)
Source: new `Assets/RFL/Game/Training/` and Training scene; reference only: PR 8, commit `02e5c9c`, `RobotView.cs`, `GreyBoxController.cs`

- [ ] 60 Hz accumulator in the match driver runs Simulation.Tick; the driver owns MatchState, the view only reads it
- [ ] ART-014 stand-in prefab (ART-012 when it closes) follows position, facing and move phase of P1; same body with the dummy livery for P2
- [ ] Procedural poses from simulation frames for every action APP-036 exposes, plus hit, block and knockdown
- [ ] Idle dummy; placeholder floor, light and side camera
- [ ] Timer off, set once by the driver after NewMatch; instant reset of positions, meters and parts (from APP-010)
- [ ] A knock-out resets by itself; the scene never stops in RoundOver or CornerBreak
- [ ] Pause: resume, reset, back to menu
- [ ] PlayMode test: scripted walk and jab counted in ticks; same inputs give the same state hash
- [ ] The PlayMode test shows FightInput.Sample() runs once per tick, right before Simulation.Tick (APP-032 box 1)
- [ ] The driver disposes every FightInput it makes, and binds a pad that comes back as a new device again or tells the player (APP-032 review)
- [ ] Screen text through the string tables; capture of the whole path in the PR

## APP-034 · Main menu and Training select
Window: this week (by 5 Dec 2026) · Depends: APP-001, APP-017, APP-032 · Done when: boot opens the main menu; Training can be selected and left again with pad and keyboard; Versus is visible and disabled
Assignee: Rafif (RAF)
Source: PR 8, commit `02e5c9c`: `MenuInput.cs`, `NavFrame.cs`, `MenuScreen.cs`, `MenuList.cs`, `TitleScreen.cs`, `MainMenuScreen.cs`, `MenuController.cs`, `Title.uxml`, `MainMenu.uxml`, `Menu.uxml`, `Theme.uss`, `RFLTheme.tss`, `RFLPanelSettings.asset`, each with its `.meta`; `Menu.unity` is made new

- [ ] Title screen with league framing (from APP-011)
- [ ] Mode select: Training first choice, Versus stub visible (from APP-011)
- [ ] Training opens the Training scene; until APP-033 lands, an empty scene with a way back
- [ ] Carried code compiles without AudioService, GameServices, MatchRequest, Glyphs, PromptBar, PromptSet and the screens not named in Source
- [ ] Language follows the system locale, English as fallback; the language setting stays in APP-011 and APP-018
- [ ] Quit works; focus is always visible; smallest text at least 10.4 px at 1280x800
- [ ] All text from the string tables in ID and EN; nothing describes a feature that is absent
- [ ] PlayMode test: boot, menu, Training, back

## APP-035 · CI pipeline and handoff
Window: this week (by 5 Dec 2026) · Depends: APP-031 · Done when: the required core-tests check runs the engine-free suite on Linux, Mac and Windows for a pull request, a failing test and a compile error turn it red, and Rafif has run the pipeline once from the handoff
Assignee: Budi (BUD) with C-BUD, then handed to Rafif
Source: first box of APP-002; DN-007

- [ ] .github/workflows/core-tests.yml: three systems, actions pinned by commit, packages locked
- [ ] No secret, environment, write permission or pull_request_target in any workflow
- [ ] A failing test and a compile error each shown red once on GitHub
- [x] core-tests in the required checks of protect-main (set by C-BUD on Budi's answer, 30 Nov)
- [ ] No build file outside tools/core_tests can change the run; minimum test count enforced; Sim and Data build as Unity builds them
- [ ] tools/ci_handoff.md: how to run, read results, what is not covered, what not to touch
- [ ] Rafif repeats the red and green run and takes over day-to-day upkeep; .github/ and tools/ stay reviewed by Budi

## APP-036 · Controls and rules from the design document
Window: this week (by 5 Dec 2026) · Depends: APP-016 · Done when: every control and movement rule of the named design revision that the port can express is tested, and each one it cannot express has a ticket or a backlog line
Assignee: Rafif (RAF)
Source: DN-011, CR-03; the design document revision named in open-questions.md

- [ ] Open question 7 answered: Game Plan v1.2, export of 1 Dec 2026, held by Budi
- [ ] Table of design rule, port behaviour, and kept, changed or later given to Budi directly; Budi agrees before code changes; the repository holds rule numbers and results only
- [ ] Attack buttons and movement of the training slice follow the design document; actions it excludes cannot be reached from input
- [ ] Free jump taken out (Budi, 1 Dec, week record): no input reaches it, with a test; it may return in a later improvement cycle
- [ ] Test per changed control; InputFrame change, if any, needs a new DN
- [ ] Rules outside controls and movement listed for APP-005 and APP-009, not changed here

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
- [ ] The inert CpuLevel and MatchMode enums of APP-016 are not approval of this ticket (DN-006)
- [ ] CPU behaviour does not exist yet: today it returns no input
- [ ] 8.2: no difficulty text ships before the behaviour it describes

## APP-028 · Robot select and POWER, SPEED types
Window: held · Depends: STO-005, MVP review, Budi decision · Done when: each selectable type plays from imported data
Assignee:
Source: PR 7, commit `8beff27` and PR 8, commit `02e5c9c`, `RobotSelectScreen`, `StarterTypes`

- [ ] Budi decides: keep, defer or drop
- [ ] The inert POWER and SPEED rows of APP-016 are not approval of this ticket (DN-006)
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
