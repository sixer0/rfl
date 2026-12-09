# Open questions

Newest at the bottom. Budi's answer is recorded below the line (DN-012); an agent never answers for itself.

```text
1 | 2026-11-30 | C-BUD | card C-0006 | Height of the main character: ART-002 says about 1.9 m;
RobotView.cs at 02e5c9c draws STANDARD at 2.5 m. The design
document decides (DN-011); C-BUD has not seen its character sheets. Which height is there? Needed before the Blender remodel is exported.
1 | 2026-11-30 | answer by Budi, option picker, recorded by C-BUD: 2.3 m within 2 % (manual chapter 18), unless the
exported design document names another height.

2 | 2026-11-30 | C-BUD | card C-0006 | PROVENANCE.md path: DOC-007 and WORKING-RULES say
Assets/_Project/Art/Generated/, STRUCTURE says asset_src/Art/Generated/. Which one?
2 | 2026-11-30 | answer by Budi, option picker, recorded by C-BUD: asset_src/Art/Generated/PROVENANCE.md.

3 | 2026-11-30 | C-BUD | card C-0006 | Which manual chapter governs the robot model? C-BUD has
not read the PDF text; the card leaves it blank.
3 | 2026-11-30 | answer by Budi, option picker, recorded by C-BUD: chapter 18. Other card chapters corrected with it.

4 | 2026-11-30 | C-BUD | card C-0006 | Which Canva document and revision is the reference, and who
holds its rights? Title and revision only here: this
repository is public. C-BUD has read page 1 only, not the character
sheets. Which views are approved, and does it hold stock, template or AI-generated elements?
4 | 2026-12-01 | answer by Budi, recorded by C-BUD: "the team own it, and all member shared responsibility for the
content". Reference: Game Plan v1.2, export of 1 Dec 2026 as reported by Rafif. Still open: which pages hold stock,
templates or AI images, and which views Budi names.

5 | 2026-11-30 | C-BUD | card C-0006 | Does the asset work already done start from a generated mesh,
or only use one as reference? A remodel traced over a generated mesh may keep its licence terms.
5 | 2026-12-01 | Rafif's message, as relayed by Budi to C-BUD: earlier prototype robots came out of a generator; the new
STANDARD first pass is built in Blender by script from basic shapes and reads no generated mesh. Rafif confirms the
origin in the PROVENANCE row.
5 | 2026-12-01 | answer by Budi, recorded by C-BUD: see DN-014.

6 | 2026-11-30 | C-BUD | card C-0006 | Which robot is the main character this week? ART-012 is written
for STANDARD; the design document differs. Details are with Budi, not in this public file.
6 | 2026-11-30 | answer by Budi, option picker, recorded by C-BUD: STANDARD.

7 | 2026-11-30 | C-BUD | cards C-0007, C-0009, C-0016 | Which exported revision of the design document is
named as the source (DN-011)? Needed before APP-036; until then APP-016 continues unchanged.
7 | 2026-11-30 | answer by Budi, option picker, recorded by C-BUD: the revision is Game Plan v1.2, export still to come.
APP-036 and ART-012 start only when Budi holds the exported file.

8 | 2026-11-30 | RAF + AI-RAF | card C-0005 | Free jump: the card carries jump as ported behaviour, but the manual's
guardrail says "No free jumping" and "No jump state" (3.15, Table 3.10, p. 53). C-0005 carries it as built and lists it;
should the training slice keep the free jump, or does APP-036 remove it?

8 | 2026-12-01 | answer by Budi, week record (docs/reports/week_2026_49.md, item 5), recorded by C-BUD: "takeout jump
movement first, it can be added later on improvement cycle". APP-036 removes the free jump (card C-0016).

9 | 2026-12-07 | C-BUD | PR 26, 29, 30 | Review questions of 7 Dec.
9 | 2026-12-07 | answers by Budi, option picker, recorded by C-BUD:
- PR 29: the asset source folder is art in lowercase everywhere (replaces Art in question 2 of 30 Nov); text files
  under asset_src stay text; Unity YAML under Assets/RFL/Art stays text; the manual PDF and the timetable workbooks
  stay plain git files, not LFS. The LFS quota is still to be checked by Budi.
- PR 26: the five string rows that could read as Versus stay; the test assemblies may reference
  Unity.ResourceManager.
- PR 30: Budi approved the C-0016 controls table; its content stays outside this repository.
- PR 30, APP-032 box 1: ticked on FightInput.Sample() and its tests; the APP-033 PlayMode test proves the call once
  per tick, right before Simulation.Tick. The APP-033 driver may bind a returning pad again or tell the player.
- C-0016 questions 1 and 6: see DN-016. Questions 2 to 5: see DN-017 (9 Dec).

10 | 2026-12-09 | RAF + AI-RAF | card C-0006 | The final main character has three variants; which are in the release,
which class, which skeleton?
10 | 2026-12-09 | answer by Budi, option picker, recorded by C-BUD: see CR-06.
```
