# Decision log

Newest on top. DN-001 to DN-010 were drafted by C-BUD on
2026-11-30 as proposals. Each named decider accepts or rejects in their own words on PR 15, naming
the DN and the commit SHA. A comment on an earlier SHA does not count when that entry changed. No
agent writes, posts, edits or records an acceptance for a person. PR 15 merges only when every
entry is accepted; a rejected entry is removed or rewritten first. Deciders put the link of
their comment in the Status line themselves, in the PR that closes C-0011.

```text
DN-010 | 2026-11-30 | decider: BUD and RAF (for RAF's own work)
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
Status: proposed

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
Status: proposed

DN-008 | 2026-11-30 | decider: BUD and RAF (waiver of SDLC rule 7)
Until docs/manual/ exists, the manual PDF at the repository root is the source for cards.
Options: wait for the import vs read the PDF.
Evidence: SDLC rule 7 names docs/manual/, which is not in main.
Choice: read the PDF; quote chapter and page in the PR. An unclear value goes to open-questions.md.
Revisit: when docs/manual/ lands.
Status: proposed

DN-007 | 2026-11-30 | decider: BUD and RAF (waiver of SDLC rule 11)
Until APP-002 lands, PRs 13 to 16 and cards C-0001 to C-0015 may merge without Linux, Mac and Windows test jobs.
Options: interim waiver vs build APP-002 before any other card.
Evidence: no Unity job exists; rule 11 read strictly would block every merge, APP-002 included.
Choice: waiver. APP-002 itself brings its own green jobs. Code cards quote a local Mac run with Unity version and commit; after APP-031 through tools/run-tests.sh. Rule 12 is not waived, and no gate or release passes on this waiver.
Revisit: ends on 11 Dec 2026 or when APP-002 lands, whichever is first.
Status: proposed

DN-006 | 2026-11-30 | decider: BUD
POWER and SPEED rows, MatchMode and CpuLevel enter main as inert data with APP-016.
Options: carry inert vs strip them and rewrite the tests that use them.
Evidence: three ported tests use POWER or SPEED at 8beff27; MatchConfig uses VersusCpu and CpuLevel; STO-005 stores both rows as future.
Choice: carry inert. No screen, selection or CPU behaviour; the Mode field of MatchConfig.Default may keep its
ported value, because the simulation does not act on it; APP-027 and APP-028 stay held.
Revisit: when Budi decides APP-027 and APP-028.
Status: proposed

DN-005 | 2026-11-30 | decider: BUD
Reviewer agents that did not write the diff prepare the code and security verdicts; Budi confirms them.
Options: the author writes them vs C-BUD writes them vs separate reviewer agents.
Evidence: GIT-WORKFLOW requires both verdicts and names no author; C-BUD also writes PRs.
Choice: separate reviewer agents on Budi's seat. Budi reads line by line and confirms on the PR at the commit SHA. No agent writes that confirmation or a review trailer.
Revisit: when another reviewer joins.
Status: proposed

DN-004 | 2026-11-30 | decider: BUD
The 16-bit input frame moves from APP-006 to APP-016; device polling moves to APP-032.
Options: move the box vs split APP-006 (both proposed by Rafif on PR 13).
Evidence: InputFrame.cs is absent from main; three other Sim files at 8beff27 use it.
Choice: move the boxes; APP-006 keeps its Done when and follows APP-016 and APP-032.
Revisit: if the frame layout changes.
Status: proposed

DN-003 | 2026-11-30 | decider: BUD and RAF (waiver of SDLC rule 14 and the matching CODING-STANDARD rules under Data and tuning)
Tuning values may stay in C# until APP-005 loads them from data.
Options: temporary waiver vs APP-005 before the port.
Evidence: no importer exists; finding 7.5 lists values that differ from the manual.
Choice: waiver for values carried from 8beff27 only. Each has a backlog line: card, file:line, manual value, code value. No new tuning literal.
Revisit: ends when APP-005 closes; APP-007 cannot close before it.
Status: proposed

DN-002 | 2026-11-30 | decider: BUD and RAF
Windows checks of APP-001 and APP-003 move to APP-002; the frame-rate box is reworded.
Options: keep the cards open vs move the checks.
Evidence: a card merges only with every box ticked; CODING-STANDARD asks for VSync and allows rendering above 60 Hz.
Choice: move them; simulation stays at 60 ticks/s and rendering follows VSync. APP-004 and SDLC rule 12 stay. Cards may merge before Windows evidence; no gate or release may.
Revisit: when the Windows runner is attached, and by 11 Dec 2026 at the latest.
Status: proposed

DN-001 | 2026-11-30 | decider: BUD and RAF
PR 10 and PR 11 stay in main although boxes were open when they merged.
Options: accept in writing vs revert PR 11 and PR 10.
Evidence: a47ccb6 compiled without errors and passed 34 RFL EditMode tests, run by C-BUD on Unity 6000.3.29f1, macOS only.
Choice: accept; open work is in C-0001 (APP-001), C-0002 (APP-003) and APP-002. This records no review.
Revisit: if C-0001 or C-0002 is not merged by 5 Dec 2026.
Status: proposed
```
