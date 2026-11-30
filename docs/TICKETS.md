# Docs tickets — MVP week milestone

Milestone (week of 24 Nov 2026): docs carries the board mechanics around the MVP: cards,
decision trail, evidence pack, provenance. Repository paths follow Chapter 13 exactly;
the progress page is generated from cards, never typed. Assignees stay blank until the
Monday stand-up. One ticket = one task card `C-nnnn` in `docs/cards/`; tick boxes per line.

## DOC-001 · Repository skeleton and board
Window: day 1 · Depends: — · Done when: fresh clone opens without warnings; four TICKETS.md present
Assignee:

- [x] Four workstream folders with one TICKETS.md each
- [x] README with structure and milestone statement
- [x] Push upstream to rfl, mirror to swarm
- [ ] Link the board from the repo description

## DOC-002 · Task cards from tickets
Window: day 1 · Depends: — · Done when: every ticket row has one card file naming its chapter and stop point
Assignee:

- [ ] One file per ticket under docs/cards/ as C-nnnn
- [ ] Card names the manual chapter it implements
- [ ] Card names its stop point and its check
- [ ] Night queue loads planning and review cards only, at 18:00 on Budi's seat

## DOC-003 · Decision trail
Window: day 1–2 · Depends: — · Done when: one test CR passes the full change path end to end
Assignee:

- [ ] docs/decisions/decision-log.md with DN-nnn entries
- [ ] docs/decisions/changes/CR-nn.md template
- [ ] docs/decisions/open-questions.md exists and stays empty at day close
- [ ] Change note line for every merged CR: what, why, impact, CR number

## DOC-004 · Agent configuration
Window: day 2 · Depends: DOC-002 · Done when: a test session editing docs/manual/ is refused by the settings file
Assignee:

- [ ] CLAUDE.md manual block per Listing 1.1
- [ ] Deny Edit(./docs/manual/) in .claude/settings.json
- [ ] Sessions load section 1.2, Chapter 2, and only the card's chapter
- [ ] Gate approval stays human: agents write the pack and stop

## DOC-005 · Evidence pack template and MVP pack
Window: day 3, filled at day 7 · Depends: DOC-003 · Done when: docs/reports/gate-MVP.md holds counts, captures and a human outcome
Assignee:

- [ ] Pack template: counts, captures, outcome, approver line
- [ ] Counts versus census: clips, cues, string keys, screens
- [ ] Profiler capture link from APP-014
- [ ] Outcome committed by a human: pass, pass with conditions, fix list or stop

## DOC-006 · Generated progress page
Window: day 2 onward, every morning · Depends: DOC-002 · Done when: page rebuilt by script; no hand-typed counts
Assignee:

- [ ] Script counts card statuses in docs/cards/
- [ ] Runs each morning on the owner's seat
- [ ] Writes docs/state/progress.md

## DOC-007 · Asset provenance
Window: ongoing from day 2 · Depends: — · Done when: every generated or bought asset has one row
Assignee:

- [ ] Assets/_Project/Art/Generated/PROVENANCE.md created
- [ ] Row per file: tool, prompt or reference, licence, rights holder
- [ ] Licence filled for every shipped item

# Ticket for work found in Rafif's PRs (added 2026-11-30)

## DOC-008 · Project Fighter intake note
Window: next week, after DOC-011 · Depends: DOC-011 · Done when: note in main with corrections 3.2 to 3.6 and the five decisions linked
Assignee: Rafif (RAF)
Source: PR 3, landed in main as PR 9 (`2788be3`)

- [x] Note in the mission folder
- [ ] Corrections 3.2 to 3.6 applied
- [ ] Links the five decisions recorded by DOC-011

# Week target: 30 Nov – 5 Dec 2026

The one thing to show on Saturday: boot, main menu, select Training, control the main
character with pad or keyboard, hit a dummy, return to the menu.

| By | Deliverable | Ticket | Owner |
|---|---|---|---|
| Mon 30 Nov | Decisions and cards for the week | DOC-010 | BUD + C-BUD |
| Tue 1 Dec | Agent rules | DOC-009 | BUD + C-BUD |
| Tue 1 Dec | Boot scene and project settings | APP-001 | RAF + AI-RAF |
| Tue 1 Dec | Fixed-point ticket closed with evidence | APP-003 | RAF + AI-RAF |
| Wed 2 Dec | Local test entry script | APP-031 | RAF + AI-RAF |
| Wed 2 Dec | All designs and assets uploaded, with manifest | ART-013 | RAF + AI-RAF |
| Wed 2 Dec | String tables, ID and EN | APP-017 | RAF + AI-RAF |
| Wed 2 Dec | Manifest rows marked publish or blocked; uploaded files opened and hashes compared | ART-013 | BUD |
| Thu 3 Dec | Main character model, Blender remodel | ART-012 | RAF + AI-RAF |
| Thu 3 Dec | Simulation port, 7.1 and 7.3 fixed | APP-016 | RAF + AI-RAF |
| Fri 4 Dec | Player input | APP-032 | RAF + AI-RAF |
| Fri 4 Dec | Main menu and Training select | APP-034 | RAF + AI-RAF |
| Sat 5 Dec | Controllable main character in training | APP-033 | RAF + AI-RAF |
| Sat 5 Dec | Two-person capacity replan | DOC-011 | BUD + C-BUD |
| Sat 5 Dec | Week review | DOC-012 | BUD + C-BUD |

Asset work has run in parallel since last week, so ART-012 waits for the upload of ART-013, not for the code. The
dates are proposals; the code chain APP-016, APP-032, APP-034, APP-033 sets the pace. Hours and rest days follow
WORKING-RULES. If time runs short: first simpler surface detail, then fewer poses, then the
whole of APP-033 moves to the next week. Regression tests, provenance and review are never cut.
DOC-008 is already moved to next week.

## DOC-009 · Agent rules after PR 2
Window: 1 Dec 2026 · Depends: — · Done when: no rule binds only the Claude seat where it is meant for every agent; watchdog green
Assignee: Budi (BUD) with C-BUD
Source: Rafif's review of commit `9f17d78`

- [ ] Agent rules name every agent, AI-RAF and C-BUD
- [ ] Night queue is planning and review on Budi's seat only, in every document
- [ ] Pull-request sample carries both review verdicts and says who prepares them
- [ ] Seat wording, RSK-03 response and README team summary match the roles

## DOC-010 · Decisions and cards for the week
Window: 30 Nov 2026 · Depends: — · Done when: DN-001 to DN-010 accepted or rejected in writing; cards C-0001 to C-0015 exist; every open question of the week answered
Assignee: Budi (BUD) with C-BUD

- [ ] DN-001 to DN-010 decided by Budi; DN-001, DN-002, DN-003, DN-007, DN-008 and DN-010 also by Rafif
- [ ] Cards C-0001 to C-0015 under docs/cards/
- [ ] CR-01 and CR-02 decided by Budi in writing
- [ ] decision-log.md and open-questions.md under docs/decisions/

## DOC-011 · Two-person capacity replan
Window: 2–5 Dec 2026 · Depends: — · Done when: TIMELINE.md capacity and dates are modelled for Budi and Rafif only, or Budi records which dates stand
Assignee: Budi (BUD) with C-BUD

- [ ] Capacity model rerun for two people; inputs and method written down
- [ ] MVP ticket windows replaced by dates that follow the dependencies
- [ ] Same-day upload rule: CR for WORKING-RULES raised, or refusal recorded
- [ ] Intake-note decisions 1 to 5 answered in decision-log.md
- [ ] Keep, defer or drop recorded for APP-023 to APP-030, ART-010 and ART-011

## DOC-012 · Week review pack
Window: 5 Dec 2026 · Depends: DOC-010 · Done when: every row of the week target shows done or not done with its evidence; Budi records the outcome
Assignee: Budi (BUD) with C-BUD

- [ ] Test output quoted from main, with commit and Unity version
- [ ] Open findings and unticked boxes listed
- [ ] Next week's tickets chosen by Budi
