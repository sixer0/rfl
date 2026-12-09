# Decision log

Newest on top. DN-001 to DN-011 were drafted by C-BUD on 2026-11-30. How an acceptance is recorded:

- **Budi** answers in an option picker in the C-BUD session. C-BUD writes the answer here with its date
  and the commit of the text then in main. It takes effect when Budi merges that change (DN-012).
- **Rafif** writes on the PR the entry names (PR 15 for DN-001 to DN-011) in Rafif's own words, naming the DN and the commit. A comment on
  an earlier commit does not count when that entry changed. No agent writes it for Rafif.
- An entry with two deciders is in force only when both lines are there. An unanswered item stays open.

```text
DN-017 | 2026-12-09 | decider: BUD (approves the plan of DOC-011 and unblocks C-0016 and ART-014)
Budi approves the two-person plan with release on Tuesday 9 Feb 2027, and lets the blocked cards go on.
Evidence: Budi, 9 Dec: "jawab sesuai keputusan saya dan rekomendasi terbaik untuk semua blocker. supaya rafif bisa
melanjutkan pekerjaan". C-BUD answered each blocker below as recommended; Budi had not seen C-0016 questions 2 to 5
in this session, so no answer to them is written for him.
Choice:
- DOC-011: the plan in docs/timeline/ (Rev E, 7 Dec) is approved; G0 on 18 Dec 2026, release on 9 Feb 2027. Each
  week is filled to the highest weekly output of W48 and W49 and recalibrated each Friday.
- C-0016 questions 2 to 5: Rafif applies the recommendation his own table gives for each and names it by question
  number in the C-0016 pull request; where the table gives none, the design document applies, and a rule the port
  cannot express gets a ticket or a backlog line (the card's check). Budi confirms or changes them in that review.
- ART-014 may start before Budi checks the Git LFS quota: no asset is in the repository yet and every file is 10 MB
  or smaller. Budi checks the quota before the first asset pull request is merged; the ART-013 quota box stays open.
- Review response: Budi answers a ready pull request within one working day.
- CR-05: the move to Unity 6000.3.29f1 is made at G0, as its own pull request.
Open, not decided here: the Steam account holder (K2), held tickets (DOC-014), the cut list, the animation pack, the
generator licence answer and the rest of question 4.
Revisit: at G0, or when a week ends below its planned output.
Status: BUD, 2026-12-09, recorded by C-BUD. In force when Budi merges this line.

DN-016 | 2026-12-07 | decider: BUD (adds four buttons to InputFrame, as card C-0016 asks for any InputFrame change)
InputFrame gains LB, RB, LT and RT as four new button bits; the keyboard maps them one to one.
Options: questions 1 and 6 of the C-0016 controls table, which Rafif gave to Budi directly; the table itself stays
outside this repository. Budi asked C-BUD to answer them as recommended (7 Dec).
Evidence: Assets/RFL/Sim/InputFrame.cs: Buttons is a byte and uses four bits (X, Y, A, B), so four bits are free.
Choice: LB, RB, LT and RT take the four free bits of InputFrame.Buttons; the struct keeps its size and layout.
FightInput fills them from pad and keyboard and the pad-keyboard parity test covers them (APP-032 box 2). Keyboard:
movement WASD or arrows, U I J K for the four attack buttons as before, LB = Y, LT = H, RB = O, RT = L. Where the
design document names other keys, the design document wins. An action the simulation does not have yet ignores its
bit, with a test that the bit changes no state; each action is wired when its ticket lands.
Revisit: when an action needs a fifth new button, or when the design document names keyboard keys.
Status: BUD, 2026-12-07, answer given on PR 30 (comment of 7 Dec), recorded by C-BUD. In force when Budi merges this line.

DN-015 | 2026-12-04 | decider: BUD (directive as repository admin; adds an exception to "main moves only by merged pull requests" in GIT-WORKFLOW.md)
The project timetable lives in docs/timeline/ and Budi updates it by pushing directly to main; nothing else is pushed directly.
Options (option picker, 4 Dec): who pushes directly: "Hanya Budi" vs Budi and Rafif on a separate branch vs Rafif through
pull requests; content: "Apa adanya" vs without the per-person evaluation vs the schedule only; text copies: "xlsx + CSV per
minggu" vs xlsx only; first upload: "Langsung push sekarang" vs through a pull request.
Evidence: Budi, 4 Dec: "upload the timetable into the main repository and only those file can be direct changes align
with progres". Picked: "Hanya Budi", "Apa adanya", "xlsx + CSV per minggu", "Langsung push sekarang".
Choice: docs/timeline/rfl-timetable.xlsx plus docs/timeline/csv/*.csv, exported by tools/timeline_csv.py in the same
commit. Only Budi (sixer0, admin bypass) pushes directly, and a direct push changes nothing outside docs/timeline/.
Every other path, tools/timeline_csv.py included, keeps the pull-request path. Rafif proposes timetable changes to
Budi or in a pull request. The workbook is published as it is, with the per-person evaluation and the risk list;
Budi was told the repository is public and that history cannot be withdrawn. This first commit also adds this entry,
the export tool and the workflow lines, and is pushed directly on Budi's pick "Langsung push sekarang".
C-BUD recommended the first upload through a pull request and the workbook without the per-person evaluation.
Revisit: at G0, or when a direct push touches anything outside docs/timeline/.
Status: BUD, 2026-12-04, option picker, recorded by C-BUD. In force with this commit.

DN-014 | 2026-12-01 | decider: BUD (replaces parts of DN-009, DN-010 and DN-013, named below)
A robot model may come from any process; the model file that is uploaded is a Blender file.
Evidence: Budi, 1 Dec: "we can accept huanyuan3d. but the final file must modified in blender"; then, typed in the
picker: "the final file that uploaded must be on blender format. we dont care the process. i assume that rafif
will create 2d sample with flux, convert to mesh with huayuan3d, then improvement using blender".
Choice: the uploaded model is a .blend, modified in Blender; a generated base is allowed. Budi was told the generator
licence terms and picked "I accept the risk, push allowed" for the public push. A written licence answer is
needed before any build or store page leaves the team. Details are in a private note of 1 Dec kept outside this
repository (SHA-256 3e94d51039c1b53504e600a45430496d19aa575ae4b998ad8c7832994e61afbe).
C-BUD's reading, decided by the merge: an FBX exported from the .blend may stand beside it for Unity. "Modified" means
visible work on the shape: the PR carries the "after" capture and a list of changes; a "before" capture of generated
material goes to Budi directly, never into the PR or the repository. Unedited generated meshes, textures
and images are not uploaded, also not inside a .blend or FBX (hidden objects, packed files, orphan data: purge
before saving). The base is Rafif's own work or Rafif's own generator output, not a downloaded model.
Replaced, for models that meet this entry only: in DN-009 the headline "the model of this training slice is a Blender
remodel" and "Generated meshes and textures are reference only"; in DN-010 "uncleared generator output" and
"unclear licence" among the files never pushed; in DN-013 "generator output is reference only" in (e); ART-012 and
ART-013 boxes to match. SDLC rule 21 stays: PROVENANCE names every tool and the AI share and marks the file as
machine generated in part. "In doubt, no push" stays for everything else; ART-010 keeps its licence box.
Departure 10. C-BUD recommended a local base only.
Revisit: when the written licence answer exists, or before any build or store page.
Status: BUD, 2026-12-01. In force when Budi merges this line.

DN-013 | 2026-11-30 | decider: BUD (directive as repository admin; replaces parts of DN-010 and DN-012, named below)
Rafif brings assets in through pull requests; Budi checks them there. No publish mark before the push.
Options (written by C-BUD afterwards, not shown in a picker): publish mark before any push vs check in the PR.
Evidence: Budi in the session, 30 Nov, free text: "rafif jika menaikkan asset tetap lewaty jalur PR dan saya
yang cek. bukan saya yang push langsung". Earlier: Budi gave the prototypes to Rafif, who continues the asset
work. "Tetap public" was picked for the repository.
Choice: (a) Rafif himself, not an agent, runs the ART-013 list on every file of every commit before pushing any
branch; in doubt, no push. Budi checks in the PR and alone merges. (b) Design documents and their exports are
not pushed unless Budi says so in writing first. (c) ART-012 may start locally from the prototypes; the
dated export is needed before its final model is pushed. (d) Pushing starts after the Git LFS rules are in main.
(e) DN-009 and SDLC rule 21 stay: generator output is reference only.
Replaced in DN-010: "file by file after Budi marks the manifest row publish"; the sentences on blocked files
handed to Budi and on two copies kept by Budi; "Budi alone marks rows; no agent sets, changes or infers
publish"; the full manifest kept by Budi and the publish rows. Instead: files kept out are named to Budi and kept
by Rafif in two copies; asset_src/manifest.csv has a row per pushed file. In DN-009, "only as DN-010 allows" reads
"only as (b) allows". For ART-012, (c) replaces the second sentence of
the answer to open question 7. In DN-012, "publish marks" falls away; merges stay Budi's alone. Everything else in
DN-010 stays. C-BUD noted that a pushed branch is public before the check, and recommended a private repository.
Revisit: if a file is pushed that fails the list, or the repository becomes private.
Status: BUD, 2026-11-30, in the session: "atau anggap DN 013 sebagai arahan langsung dari saya. tidak perlu
persetujuan rafif, karena ini aturan saya sebagai admin". In force when Budi merges this line; until then
DN-010 holds. Rafif's acceptance is not part of this entry (departure 9).

DN-012 | 2026-11-30 | decider: BUD (replaces the confirmation sentence of DN-005, for Budi only)
Budi's decisions and review confirmations are taken by option picker and recorded by C-BUD.
Options: Budi writes each one on the PR vs option picker, recorded by C-BUD.
Evidence: PRs 13 to 17 were merged while the written decisions were still missing on GitHub.
Choice: option picker. C-BUD records only what Budi picked, with date, question, options and source, and
infers nothing. Decisions go into the files; a review confirmation goes into the PR body, so that the
confirmed commit does not change. Never for Rafif. Not by picker: publish marks and merges, which Budi does
alone. SDLC rule 3 stays: only a human writes a gate commit; agents approve no CI run. No review trailers by
an agent. Repository settings: C-BUD changes one only after a picker answer for that change, compares
before and after, and records it as done by C-BUD.
Revisit: if a record ever differs from what Budi picked.
Status: in force when Budi merges it. Direction and limits picked by Budi 2026-11-30 (week_2026_49.md).

DN-011 | 2026-11-30 | decider: BUD and RAF (exception to SDLC rules 7 and 8; their text follows in a later CR)
The Canva design document is the main source of truth for game design, look and controls.
Options: design document vs production manual and tickets as first source.
Evidence: Budi's instruction of 30 Nov; the document and the tickets differ (open question 7).
Choice: the design document wins over the manual and the tickets on game design, look and controls. It
counts only as an exported, dated revision named by Budi, not as the live link. Process rules,
engineering standards and determinism stay with the repository documents. Unity stays 6000.3.28f1.
Where the document contradicts itself or is silent: open-questions.md.
Revisit: at each new exported revision.
Status: BUD accepted 2026-11-30, option picker, text then in main adc26b7, recorded by C-BUD. RAF accepted 2026-11-30, own comment [1]. In force when Budi merges this line.

DN-010 | 2026-11-30 | decider: BUD and RAF (RAF for RAF's own work; BUD and RAF for the exception, C-0015 only, to one PR per card and all boxes ticked)
Designs and asset sources are stored in this public repository, under asset_src/, with Git LFS.
Options: this public repository vs a private repository vs a folder on Budi's computer only.
Evidence: nothing may exist only in Canva or on one computer. Files pushed here are public for
good, even if deleted later; some generator licences are open (intake note, decision 4).
Choice: this repository, file by file after Budi marks the manifest row publish. Blocked files
(unclear licence, uncleared generator output, third-party elements) are never pushed; Rafif hands
them to Budi, who keeps two copies, unless the licence forbids sharing; then it is listed only. Storing a file here does
not change who owns it. Covers work made for RFL only; nothing comes from swarm. Budi alone marks rows;
no agent sets, changes or infers publish. The full manifest, kept by Budi, covers every file, and
"listed only" means listed there; asset_src/manifest.csv holds publish rows; PROVENANCE.md has a row for
every asset file added here (SDLC rule 21); ledger.csv stays the census. C-0015 may land in several
PRs: each ticks only its own boxes and the card closes with the last. C-BUD recommended a private repository.
Revisit: when a blocked licence is cleared, or storage passes the Git LFS quota.
Status: BUD accepted 2026-11-30, option picker, text then in main adc26b7, recorded by C-BUD. RAF accepted 2026-11-30, own comment [1]. In force when Budi merges this line.

DN-009 | 2026-11-30 | decider: BUD
The Canva design document sets the look of the main character; the model
of this training slice is a Blender remodel.
Options: Blender remodel from the design document vs shipping generated meshes vs buying now.
Evidence: Budi named both sources; intake-note decision 4 on generator licences is open; lever
L2 buys robot art; .gitattributes holds binaries back until a decision.
Choice: Blender remodel; shipped files up to 10 MB each, through Git LFS (DN-010). Generated meshes and textures are
reference only. ART-002 and lever L2 stay until Budi decides otherwise. Design pages are cited
by title and revision; their exports enter this repository only as DN-010 allows.
Revisit: when the final body is chosen for ART-002, or a file would exceed 10 MB.
Status: BUD accepted 2026-11-30, option picker, text then in main adc26b7, recorded by C-BUD. In force when Budi merges this line.

DN-008 | 2026-11-30 | decider: BUD and RAF (waiver of SDLC rule 7)
Until docs/manual/ exists, the manual PDF at the repository root is the source for cards.
Options: wait for the import vs read the PDF.
Evidence: SDLC rule 7 names docs/manual/, which is not in main.
Choice: read the PDF; quote chapter and page in the PR. An unclear value goes to open-questions.md.
Revisit: when docs/manual/ lands.
Status: BUD accepted 2026-11-30, option picker, text then in main adc26b7, recorded by C-BUD. RAF accepted 2026-11-30, own comment [1]. In force when Budi merges this line.

DN-007 | 2026-11-30 | decider: BUD and RAF (waiver of SDLC rule 11 and, for the pipeline PR, of two GIT-WORKFLOW rules)
Budi's side builds a CI pipeline without secrets first and hands it to Rafif; a narrow waiver covers the gap.
Options: waiver for every card; Unity in CI with licence secrets; engine-free tests without secrets.
Evidence: RFL.Sim and RFL.Data do not reference Unity, and their tests run with .NET on Linux, Mac and
Windows (github.com/sixer0/rfl/actions/runs/46378873786). Both reviewers found that Unity in CI would run pull-request code beside the licence secrets.
Choice: engine-free tests (APP-031, APP-035, by BUD + C-BUD, then handed to RAF). Until core-tests is a required
check, only documents, the asset manifest with its
.gitattributes rules, and the pipeline may merge. After that every code card needs
core-tests green, plus a Mac run of the Unity EditMode suite on 6000.3.28f1 when it touches C# or
assets, and of PlayMode when it adds or touches PlayMode tests. Waived until
APP-002 lands: Unity jobs in CI. Rule 12 is not waived; no gate or release passes on this waiver. No licence
secret and no self-hosted runner while the repository is public. The pipeline PR may carry C-0003 and
C-0017 together and merge with the boxes open that only GitHub, Budi or Rafif can close afterwards.
Revisit: ends on 11 Dec 2026 or when APP-002 lands; Budi and Rafif decide the Unity route before that date.
Status: BUD accepted 2026-11-30, option picker, text then in main adc26b7, recorded by C-BUD. RAF accepted 2026-11-30, own comment [1]. In force when Budi merges this line.

DN-006 | 2026-11-30 | decider: BUD
POWER and SPEED rows, MatchMode and CpuLevel enter main as inert data with APP-016.
Options: carry inert vs strip them and rewrite the tests that use them.
Evidence: three ported tests use POWER or SPEED at 8beff27; MatchConfig uses VersusCpu and CpuLevel; STO-005 stores both rows as future.
Choice: carry inert. No screen, selection or CPU behaviour; the Mode field of MatchConfig.Default may keep its
ported value, because the simulation does not act on it; APP-027 and APP-028 stay held.
Revisit: when Budi decides APP-027 and APP-028.
Status: BUD accepted 2026-11-30, option picker, text then in main adc26b7, recorded by C-BUD. In force when Budi merges this line.

DN-005 | 2026-11-30 | decider: BUD
Reviewer agents that did not write the diff prepare the code and security verdicts; Budi confirms them.
Options: the author writes them vs C-BUD writes them vs separate reviewer agents.
Evidence: GIT-WORKFLOW requires both verdicts and names no author; C-BUD also writes PRs.
Choice: separate reviewer agents on Budi's seat. Budi reads line by line and confirms on the PR at the commit SHA. No agent writes that confirmation or a review trailer.
Revisit: when another reviewer joins.
Status: BUD accepted 2026-11-30, option picker, text then in main adc26b7, recorded by C-BUD. In force when Budi merges this line.

DN-004 | 2026-11-30 | decider: BUD
The 16-bit input frame moves from APP-006 to APP-016; device polling moves to APP-032.
Options: move the box vs split APP-006 (both proposed by Rafif on PR 13).
Evidence: InputFrame.cs is absent from main; three other Sim files at 8beff27 use it.
Choice: move the boxes; APP-006 keeps its Done when and follows APP-016 and APP-032.
Revisit: if the frame layout changes.
Status: BUD accepted 2026-11-30, option picker, text then in main adc26b7, recorded by C-BUD. In force when Budi merges this line.

DN-003 | 2026-11-30 | decider: BUD and RAF (waiver of SDLC rule 14 and the matching CODING-STANDARD rules under Data and tuning)
Tuning values may stay in C# until APP-005 loads them from data.
Options: temporary waiver vs APP-005 before the port.
Evidence: no importer exists; finding 7.5 lists values that differ from the manual.
Choice: waiver for values carried from 8beff27 only. Each has a backlog line: card, file:line, manual value, code value. No new tuning literal.
Revisit: ends when APP-005 closes; APP-007 cannot close before it.
Status: BUD accepted 2026-11-30, option picker, text then in main adc26b7, recorded by C-BUD. RAF accepted 2026-11-30, own comment [1]. In force when Budi merges this line.

DN-002 | 2026-11-30 | decider: BUD and RAF
The Windows check of APP-001 moves to APP-002; APP-003 gets its Windows proof from core-tests; the frame-rate box is reworded.
Options: keep the cards open vs move the check.
Evidence: a card merges only with every box ticked; core-tests runs the APP-003 tests on Windows;
CODING-STANDARD asks for VSync and allows rendering above 60 Hz.
Choice: move the APP-001 check; simulation stays at 60 ticks/s and rendering follows VSync. APP-004 and SDLC
rule 12 stay. Cards may merge before Windows Unity evidence; no gate or release may.
Revisit: when a Windows Unity route is decided, and by 11 Dec 2026 at the latest.
Status: BUD accepted 2026-11-30, option picker, text then in main adc26b7, recorded by C-BUD. RAF accepted 2026-11-30, own comment [1]. In force when Budi merges this line.

DN-001 | 2026-11-30 | decider: BUD and RAF
PR 10 and PR 11 stay in main although boxes were open when they merged.
Options: accept in writing vs revert PR 11 and PR 10.
Evidence: a47ccb6 compiled without errors and passed 34 RFL EditMode tests, run by C-BUD on Unity 6000.3.29f1, macOS only.
Choice: accept; open work is in C-0001 (APP-001), C-0002 (APP-003) and APP-002. This records no review.
Revisit: if C-0001 or C-0002 is not merged by 5 Dec 2026.
Status: BUD accepted 2026-11-30, option picker, text then in main adc26b7, recorded by C-BUD. RAF accepted 2026-11-30, own comment [1]. In force when Budi merges this line.
```

[1] Comment by rafif-glitch on PR 15, 2026-11-30 09:18 UTC, read on GitHub and not edited then: "agree to DN 001 - 011
ref `adc26b7`". https://github.com/sixer0/rfl/pull/15#issuecomment-7274026478
The texts of DN-001 to DN-011 were compared by script between adc26b7 and f4a832f: unchanged apart from
Status lines. C-BUD links the comment and wrote nothing for Rafif. The account was checked; who typed the comment cannot be
seen on GitHub.
