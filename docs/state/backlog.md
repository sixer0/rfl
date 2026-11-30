# Review backlog: MINOR findings

One line per finding: `file:line`, finding, finder (GIT-WORKFLOW, Pull requests). Triage in the next
tuning window; close or date each line before the next gate. IDs match the review handoff.

## In main

- `tools/ci_handoff.md`: on a wanted drop of the minimum, core-minimum and through it core-tests are red, not one job (Y1, N19-4; finder: review agents, PR 19)
- `docs/2026-11-24_rfl-timeline-github/project-fighter-intake.md:35`: APP-001 row lists scenes and ProjectSetup.cs, which are in PR 8 (3.2; finder: review agent A)
- `docs/2026-11-24_rfl-timeline-github/project-fighter-intake.md:28, 37, 92`: SeededRandom called ported; it is new code (3.3; finder: review agent A)
- `docs/2026-11-24_rfl-timeline-github/project-fighter-intake.md:82-85`: card order omits APP-006, APP-008, STO-007 (3.4; finder: review agent A)
- `docs/2026-11-24_rfl-timeline-github/project-fighter-intake.md:49`: ART-006 mapped to the league ring; say whether it is a stand-in (3.5; finder: review agent A)
- `docs/2026-11-24_rfl-timeline-github/project-fighter-intake.md:58-80`: say where decisions and CRs are recorded; use full PR URLs (3.6; finder: review agent A)
- `Assets/RFL/Game/RFL.Game.asmdef:7-9; Assets/RFL/Editor/RFL.Editor.asmdef:8-13; Packages/manifest.json:6`: references nothing uses yet; Addressables only transitive in the manifest (5.3; finder: review agent A)
- `ProjectSettings/QualitySettings.asset:32, 86`: vSyncCount 0; CODING-STANDARD asks VSync on (5.4; finder: review agent A)
- `.gitattributes:1-13`: no text=auto or *.sh eol=lf; unityyamlmerge driver setup undocumented (5.5; finder: review agent A)
- `ProjectSettings/EditorSettings.asset:8`: OS-native line endings for new scripts against *.cs eol=lf (5.6; finder: review agent A)
- `ProjectSettings/EditorSettings.asset:29-30`: domain reload off, undocumented (5.7; finder: review agent A)
- `ProjectSettings/ProjectSettings.asset:173-176`: template app IDs and Mobile remnants (5.8; finder: review agent A)
- `docs/STRUCTURE.md:29-30`: comment column off by one (5.9; finder: review agent A)
- `.gitignore`: Assets/InitTestScene* not ignored (5.10; finder: review agent A)
- `Assets/RFL/Sim/RFL.Sim.asmdef`: nullable not enforced at project level (no csc.rsp) (5.11; finder: review agent A)
- `Assets/RFL/Sim/Fix.cs:58`: Fix*Fix wraps past about 46,341 squared; pin the limit in a test (6.1; finder: review agent B)
- `Assets/RFL/Sim/Fix.cs:97-100`: ToString overflows on very large values (6.2; finder: review agent B)
- `Assets/RFL/Sim/Fix.cs:91, 97-100`: ToMilli and ToString round halves differently (6.3; finder: review agent B)
- `Assets/RFL/Sim/Fix.cs:58, 60`: mul floors, div truncates; sim code must not rely on sign symmetry (6.4; finder: review agent B)
- `apps/TICKETS.md`: APP-003 Windows test run missing; proposed move to APP-002, close it there (6.5; finder: review agent B)

## Not in main: PR 7, paths and lines at `8beff27`

- `Assets/RFL/Sim/MatchState.cs`: no SeededRandom in MatchState (7.6; finder: review agent B)
- `Assets/RFL/Tests/EditMode/SimulationTests.cs:320-376`: weak determinism test, no golden hash (7.7; finder: review agent B)
- `Assets/RFL/Tests/EditMode/FightRulesTests.cs:518-556`: corner-break test recomputes the production formula (7.8; finder: review agent B)
- `Assets/RFL/Sim/Simulation.Damage.cs:15; Assets/RFL/Data/StarterTypes.cs:14`: mutable static arrays (7.9; finder: review agent B)
- `Assets/RFL/Data/Strings.meta`: meta for an untracked empty folder (7.10; finder: review agent B)
- `Assets/RFL/Sim/`: API wider than the standard allows (7.11; finder: review agent B)
- `Assets/RFL/Sim/MatchState.cs:44-64`: fifth event in a tick dropped silently (7.12; finder: review agent B)

## Not in main: PR 8, paths and lines at `02e5c9c`

- `Assets/RFL/Game/Profile/ProfileStore.cs:41`: corrupt-file copy catches only IOException (8 MINOR 1; finder: review agent C)
- `Assets/RFL/Game/Profile/SettingsService.cs:35`: loaded values not clamped (8 MINOR 2; finder: review agent C)
- `Assets/RFL/Editor/CsvTable.cs:41-43`: quote handling, line numbers, no unit tests (8 MINOR 3; finder: review agent C)
- `Assets/RFL/Editor/StringTableImporter.cs`: no check that {n} placeholders match between ID and EN (8 MINOR 4; finder: review agent C)
- `Assets/RFL/Data/Strings/ui_strings.csv`: 41 of 146 rows identical in ID and EN (8 MINOR 5; finder: review agent C)
- `Assets/RFL/Game/UI/Loc.cs:66-70; Assets/RFL/Game/GreyBox/FightHud.cs:220-241`: missing key warns every call; labels reformatted every frame (8 MINOR 6; finder: review agent C)
- `Assets/RFL/Game/GreyBox/RobotView.cs:88-420`: unused art-prefab path (8 MINOR 7; finder: review agent C)
- `Assets/RFL/Game/GreyBox/GreyBoxController.cs:32-33; Assets/RFL/Game/UI/Screens/RobotSelectScreen.cs:22`: duplicated scene-name constants (8 MINOR 8; finder: review agent C)
- `Assets/RFL/Game/Input/NavFrame.cs; Assets/RFL/Game/Input/DeviceKind.cs`: unused usings (8 MINOR 9; finder: review agent C)
- `Assets/RFL/Game/DevTools/ShotRunner.cs:160-165`: Until gives up silently after 30 s (8 MINOR 10; finder: review agent C)
- `Assets/RFL/Game/Input/FightInput.cs:24, 32`: no pause on controller disconnect (8 MINOR 11; finder: review agent C)
- `Assets/RFL/Tests/PlayMode/MenuFlowTests.cs:217-227`: test gaps and wall-clock timing (8 MINOR 12; finder: review agent C)
