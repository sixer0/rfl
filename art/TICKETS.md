# Art tickets — MVP week milestone

Milestone (week of 24 Nov 2026): art supports exactly what the menu layout and training
mode show, nothing more. Assignees stay blank until the Monday stand-up. One ticket = one
task card `C-nnnn` in `docs/cards/`; tick boxes per line as work lands.

Counts for the week: 1 body + skeleton with sparring-unit livery, about 24 clips, 1 arena,
about 10 VFX, about 45 sound cues from 104 files, UI art for the MVP screens. Every clip's
length equals startup + active + recovery frames or the importer rejects it; clips play at
the exact simulation frame, no Animator state machine, no root motion.

## ART-001 · Art bible for the MVP
Window: day 1 · Depends: — · Done when: one A4 page signed by the director; every later asset is checked against it
Assignee:

- [ ] Palette: ring canvas, robot steel, HUD accent
- [ ] Material rules for the STANDARD body: metal plates, joints, paint
- [ ] Silhouette rule: hero robot reads at the side-camera distance
- [ ] One hero shot reference in the page

## ART-002 · STANDARD body and skeleton
Window: day 1–3 · Depends: ART-001, ART-012 · Done when: FBX imports with one mesh, one rig, zero scale warnings; real size as in open question 1
Assignee:

- [ ] Blockout body first; refine only after the grey box passes review
- [ ] One skeleton shared by all starter types
- [ ] Sparring-unit livery on the same body for the training dummy
- [ ] Pivot at foot base; import scale normalized

## ART-003 · Damage state visuals
Window: day 3–4 · Depends: ART-002 · Done when: a paused frame after round 2 shows the most damaged part without the HUD
Assignee:

- [ ] Five-part mask: head, torso, two arms, legs
- [ ] Cracked, spark and vent-open states per part
- [ ] OVERLOAD vent glow tied to the gauge value
- [ ] Break states slow that limb visibly

## ART-004 · Animation set A: locomotion and attacks
Window: day 2–5 · Depends: ART-002 · Done when: importer reports 0 rejected clips; each length matches its move row exactly
Assignee:

- [ ] Walk forward and back, sidestep, dash, crouch, get-up
- [ ] Jab, straight, hook, uppercut launcher, haymaker
- [ ] Hold key poses 3–4 frames on heavy attacks
- [ ] Write the travel distance per clip into the move row

## ART-005 · Animation set B: defence, reactions, tech
Window: day 5–7 · Depends: ART-004 · Done when: all about 24 demo clips import clean
Assignee:

- [ ] Block and parry poses
- [ ] Throw, escape and submission hold
- [ ] Hit reactions light/heavy, groggy, KO
- [ ] Three tech moves
- [ ] Share clips between a string and its single moves where timing matches both

## ART-006 · Arena: Malioboro underworld ring
Window: day 4–6 · Depends: ART-001 · Done when: ring is 9.0 m inside the ropes; one lightmap bake passes
Assignee:

- [ ] Ring floor, ropes, corner pads
- [ ] Static crowd cards behind the ropes
- [ ] Backdrop readable from the side camera
- [ ] Bake once; 60 fps with the hero robot in frame

## ART-007 · VFX
Window: day 5–7 · Depends: ART-003 · Done when: every effect reads at 60 fps; 1% low stays ≥ 58 fps
Assignee:

- [ ] Hit sparks light and heavy
- [ ] Block flash and parry flash
- [ ] Groggy stars and OVERLOAD vent burst
- [ ] Part-break debris and KO burst

## ART-008 · UI art for the MVP screens
Window: day 5–7 · Depends: ART-001 · Done when: smallest text ≥ 10.4 px at 1280x800 and readable on a handheld
Assignee:

- [ ] HUD bars, round pips, timer frame
- [ ] Menu frame and button styles
- [ ] Controller prompt icons for pad and keyboard
- [ ] Banner styles for round start and end

## ART-009 · Audio cues for the MVP
Window: day 6–7 · Depends: ART-007 · Done when: mix −24 LUFS home, peaks ≤ −1 dBTP; every cue ≤ 45 ms after picture
Assignee:

- [ ] Layered hits: transient + body + tail, 3–5 variants per layer
- [ ] Whooshes per limb weight
- [ ] Block, parry, throw, escape, submission clicks
- [ ] Part breaks, groggy thud, OVERLOAD chime
- [ ] Ring bell and crowd loop
- [ ] UI confirm, back and error clicks
- [ ] One menu loop track; paid-tool output on adult accounts with rights to the holder, Content ID check passes

Deferred after the MVP review: extra liveries, store capsules and screenshots, trailer
stills, extra arenas.

# Held: art found in Rafif's intake note (added 2026-11-30)

Built locally and not pushed (intake note, decision 4). These tickets record the work and
do not approve it. The STANDARD body stays under ART-002. Nothing enters the repository
before the licence and Git LFS decision.

## ART-010 · POWER and SPEED robot bodies
Window: held · Depends: ART-002, APP-028, Budi decision · Done when: licence approved in writing and both bodies meet the ART-002 checks
Assignee:
Source: Rafif's local project, not pushed

- [ ] Budi decides: keep, defer or drop
- [ ] Licence terms of the generator checked against the sale territories
- [ ] PROVENANCE.md row per file (DOC-007)
- [ ] Shared skeleton with STANDARD

## ART-011 · League ring
Window: held · Depends: Budi decision · Done when: licence approved in writing; role against ART-006 stated
Assignee:
Source: Rafif's local project, not pushed, `RFL_ARN_LeagueRing`

- [ ] Budi decides: keep, defer or drop
- [ ] Grey-box stand-in, or replacement for ART-006 through a CR
- [ ] Licence checked and PROVENANCE.md row per file (DOC-007)

# New this week (30 Nov – 5 Dec 2026)

## ART-012 · Main character model
Window: this week (by 5 Dec 2026) · Depends: ART-013 · Done when: the STANDARD prefab imports with zero errors and zero scale warnings, every joint of the list turns freely, the model matches the views Budi names in open-questions.md, and its PROVENANCE.md row is complete
Assignee: Rafif (RAF)
Source: the Canva design document of open question 4 (look and proportions); final remodel in Blender by RAF + AI-RAF (DN-009); existing work as listed by ART-013

- [ ] Budi holds the dated export of Game Plan v1.2; questions 1 to 6 answered by Budi before the final model is pushed; a mesh traced, retopologised or baked from generator output is not pushed to this repository until its licence is approved in writing
- [ ] Final mesh remodelled in Blender from the design document; generator output is reference only and no generated mesh or texture is shipped
- [ ] Joints: Hips, Spine, Head, and Left/Right UpperArm, LowerArm, Hand, UpperLeg, LowerLeg, Foot
- [ ] Height 2.3 m within 2 % unless the exported design document names another (open question 1); pivot at foot base, import scale 1, forward +Z
- [ ] Hero livery and sparring-unit livery as two materials on the same body
- [ ] Front and back, left and right read apart in a 1280x800 capture with the model 300 px tall
- [ ] Prefab at Assets/RFL/Art/Robots/; every file 10 MB or smaller; sizes quoted in the PR
- [ ] PROVENANCE.md row per file in the same commit: tool, AI involvement, design-document revision, licence, holder
- [ ] No personal name, address or local path in file metadata or captures

## ART-013 · Mandatory upload of designs and assets
Window: this week (by 5 Dec 2026) · Depends: — (pushing files waits for the marks of DOC-013) · Done when: every design and asset made for RFL so far has a manifest row and is in this repository or, if blocked, in Budi's own copy; Budi has opened each file; nothing exists only in Canva or on one personal computer, except files whose licence forbids sharing, which are in Budi's full manifest only
Assignee: Rafif (RAF)
Source: Budi's instruction of 30 Nov 2026; storage in this repository per DN-010

- [ ] Full manifest written locally and given to Budi, who alone marks each row publish or blocked; no agent sets, changes or infers publish; Budi's own comment on the manifest PR gives the list's SHA-256 before any file is pushed to any branch; asset_src/manifest.csv holds only the publish rows
- [ ] Git LFS on for everything under asset_src/design/, asset_src/art/, asset_src/audio/ and for binaries under Assets/RFL/Art/, in .gitattributes before the first binary; git lfs install documented; quota checked; no file over 100 MB
- [ ] Layout: asset_src/design/ (Canva and document exports), asset_src/art/, asset_src/audio/
- [ ] Publish rows only go to this repository. Canva design document exported in full, for Budi: PDF, and PNG per character sheet at original resolution, with title, revision and export date
- [ ] Every document the design refers to exported too, for Budi
- [ ] Questions 4 and 5 answered before any model or design row is marked publish
- [ ] Design document shared with named people only
- [ ] Source files listed, and pushed where marked publish: .blend, textures, references, audio, concept images; not only the exports
- [ ] Manifest row per file: path, type, maker and holder as owner codes, tool and AI involvement, origin, licence, status (reference, draft, final), SHA-256, size
- [ ] Files with unclear licence, generator output not cleared, or third-party elements are marked blocked: never committed, handed to Budi directly and kept in two copies; listed only where the licence forbids sharing
- [ ] Before the first push on any branch: no personal data, account name, local path, password or token in files or metadata
- [ ] Published files get a PROVENANCE.md row; the copyright notice Budi gives stands beside them
- [ ] Budi opens the files from a fresh clone, and the blocked ones Budi holds, and compares SHA-256
