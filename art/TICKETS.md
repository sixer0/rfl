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
Window: this week (by 5 Dec 2026) · Depends: — · Done when: the MC-2 prefab (CR-06: STANDARD type, class Middle) imports with zero errors and zero scale warnings, every joint of the list turns freely, the model matches the views Budi names in open-questions.md, and its PROVENANCE.md row is complete
Assignee: Rafif (RAF)
Source: the Canva design document of open question 4 (look and proportions); final remodel in Blender by RAF + AI-RAF (DN-009); existing work as listed by ART-013; CR-06 (MC-2 only in the release)

- [ ] Every file passes the ART-013 list before any push; no push before DN-013 is in force and the Git LFS rules are in main
- [ ] Stock-body sheet (front, back, side) designed in Canva first, and exported with a new revision and date; Budi holds that export before the final model is pushed
- [ ] The uploaded model is a .blend modified in Blender: "after" capture and list of changes in the PR, "before" of generated material to Budi only; an FBX exported from it may stand beside it (DN-014)
- [ ] Open questions 1 to 6 answered before the final model is pushed; the stand-in of ART-014 replaced
- [ ] MC-2 is the one model of the release (CR-06): STANDARD type, class Middle, no new weight class; MC-1 may be made on the way to MC-2 but is not finished here; MC-1 and MC-3 are in the backlog
- [ ] Joints: Hips, Spine, Head, and Left/Right UpperArm, LowerArm, Hand, UpperLeg, LowerLeg, Foot; the same 15 joints and names for MC-1 and MC-3 (CR-06)
- [ ] Height 2.3 m within 2 % unless the exported design document names another (open question 1); pivot at foot base, import scale 1, forward +Z
- [ ] Hero livery and sparring-unit livery as two materials on the same body
- [ ] Front and back, left and right read apart in a 1280x800 capture with the model 300 px tall
- [ ] Prefab at Assets/RFL/Art/Robots/; every file 10 MB or smaller; sizes quoted in the PR
- [ ] PROVENANCE.md row per file in the same commit: tool, AI involvement, design-document revision, licence, holder
- [ ] No personal name, address or local path in file metadata or captures
- [ ] File, object, material and prefab names use the code name MC-2; the design document's character and variant names stay out of this repository (CR-06, question 6)

## ART-013 · Mandatory upload of designs and assets
Window: this week (by 5 Dec 2026) · Depends: — · Done when: every design and asset made for RFL so far is in this repository through a pull request Budi checked, or is named to Budi as kept out with the reason; nothing that may be here exists only in Canva or on one personal computer
Assignee: Rafif (RAF)
Source: Budi's instructions of 30 Nov 2026; DN-010 as changed by DN-013

- [ ] Before any push to any branch, Rafif himself (no agent) runs the list below on every file of every commit: a pushed branch is public before Budi can check it, and a file removed in a later commit stays public
- [ ] Own work, a licence that allows publication in a public repository, or a model under DN-014 whose base is Rafif's own work or own generator output; no downloaded model, no stock, template or third-party element without such a licence
- [ ] Nothing Budi has asked to withhold; design documents and their exports only after Budi's written yes
- [ ] Embedded fonts, linked files, names, faces and text inside images, PDF and .blend checked too
- [ ] No unedited generated mesh, texture or image, also not inside a .blend or FBX: hidden objects, packed files and orphan data purged before saving
- [ ] Doubt means no push: the file stays local, Rafif tells Budi, and Budi decides in writing
- [ ] No asset from swarm
- [ ] Git LFS on for everything under asset_src/design/, asset_src/art/, asset_src/audio/ and for binaries under Assets/RFL/Art/, in .gitattributes before the first binary; git lfs install documented; quota checked; no file over 100 MB
- [x] Layout: asset_src/design/ (Canva and document exports), asset_src/art/, asset_src/audio/
- [ ] Canva design document exported in full and kept by Rafif and Budi: PDF, and PNG per character sheet at original resolution, with title, revision and export date; not pushed without Budi's written yes
- [ ] Every document the design refers to exported and kept the same way
- [ ] The open part of question 4 (stock, templates, AI images) answered before a design file is pushed
- [ ] Design document shared with named people only
- [ ] Source files pushed where they pass the list: .blend, own textures, audio; generated concept images stay out
- [ ] asset_src/manifest.csv row per pushed file, in the same PR: path, type, maker and holder as owner codes, tool and AI involvement, origin, licence, status (reference, draft, final), SHA-256, size
- [ ] Files kept out (unedited generator output, unclear licence outside DN-014, third-party elements) are named to Budi directly; Rafif keeps them, with a second copy
- [ ] No personal data, account name, local path, password or token in files or metadata
- [ ] PROVENANCE.md row per pushed file in the same commit; the copyright notice Budi gives stands beside them
- [ ] Budi checks each asset PR against this list, opens the files from a fresh clone and compares SHA-256; only Budi merges

## ART-014 · Stand-in body for the training slice
Window: this week (by 5 Dec 2026) · Depends: — · Done when: the first-pass STANDARD body is in the project through a pull request Budi checked, is named a stand-in, and captures show both liveries with every joint turning freely
Assignee: Rafif (RAF)
Source: Rafif's local first pass of 1 Dec 2026; Budi's answers of 1 Dec

- [ ] Starts when the Git LFS rules of ART-013 are in main; every file passes the ART-013 list before any push
- [ ] One model only, for player and dummy, told apart by the two liveries
- [ ] Joints: Hips, Spine, Head, and Left/Right UpperArm, LowerArm, Hand, UpperLeg, LowerLeg, Foot
- [ ] Height 2.3 m within 2 %; pivot at foot base, import scale 1, forward +Z
- [ ] Uploaded as .blend, with the FBX for Unity beside it; captures and Unity checks in the PR
- [ ] Prefab under Assets/RFL/Art/Robots/, named as a stand-in; every file 10 MB or smaller; PROVENANCE.md row per file, origin confirmed by Rafif
