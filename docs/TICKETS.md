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

- [ ] asset_src/art/Generated/PROVENANCE.md created
- [ ] Row per file: tool, prompt or reference, licence, rights holder
- [ ] Licence filled for every shipped item

# Ticket for work found in Rafif's PRs (added 2026-11-30)

## DOC-008 · Project Fighter intake note
Window: next week, after DOC-014 · Depends: DOC-014 · Done when: note in main with corrections 3.2 to 3.6 and the five decisions linked
Assignee: Rafif (RAF)
Source: PR 3, landed in main as PR 9 (`2788be3`)

- [x] Note in the mission folder
- [ ] Corrections 3.2 to 3.6 applied
- [ ] Links the five decisions recorded by DOC-014

# Week target: 30 Nov – 5 Dec 2026

To show at the end of the week: boot, main menu, select Training, control the main
character with pad or keyboard, hit a dummy, return to the menu. No ticket is tied to a day;
all of them are delivered within the week, in the order their Depends lines allow.

| Owner | Tickets |
|---|---|
| BUD + C-BUD | APP-031, APP-035, DOC-009, DOC-010, DOC-011, DOC-012, DOC-013, DOC-014, DOC-015, DOC-016 |
| RAF + AI-RAF | APP-001, APP-003, APP-016, APP-017, APP-032, APP-033, APP-034, APP-036, ART-012, ART-013, ART-014 |

The code chain APP-016, APP-036, APP-032, APP-034, APP-033 sets the pace; asset work runs beside it.
Hours and rest days follow WORKING-RULES. If time runs short: first simpler surface detail,
then fewer poses, then the whole of APP-033 moves to the next week. Regression tests,
provenance and review are never cut. DOC-008 is already moved to next week.

## DOC-009 · Agent rules after PR 2
Window: this week (by 5 Dec 2026) · Depends: — · Done when: no rule binds only the Claude seat where it is meant for every agent; watchdog green
Assignee: Budi (BUD) with C-BUD
Source: Rafif's review of commit `9f17d78`

- [ ] Agent rules name every agent, AI-RAF and C-BUD
- [ ] Night queue is planning and review on Budi's seat only, in every document
- [ ] Pull-request sample carries both review verdicts and says who prepares them
- [ ] Agents also write programs; the AI engineer supervises (CR-01)
- [ ] Seat wording, RSK-03 response and README team summary match the roles

## DOC-010 · Decisions and cards for the week
Window: this week (by 5 Dec 2026) · Depends: — · Done when: DN-001 to DN-011 accepted or rejected in writing; cards C-0001 to C-0021 exist; every open question of the week answered
Assignee: Budi (BUD) with C-BUD

- [x] DN-001 to DN-011 decided by Budi; DN-001, DN-002, DN-003, DN-007, DN-008, DN-010 and DN-011 also by Rafif
- [x] Cards C-0001 to C-0021 under docs/cards/
- [x] CR-01, CR-02 and CR-03 decided by Budi, recorded under DN-012
- [x] DN-012 and CR-04 in main by Budi's merge
- [x] decision-log.md and open-questions.md under docs/decisions/

## DOC-011 · Two-person capacity replan
Window: this week (by 5 Dec 2026) · Depends: — · Done when: TIMELINE.md capacity and dates are modelled for Budi and Rafif only, or Budi records which dates stand
Assignee: Budi (BUD) with C-BUD

- [ ] Capacity model rerun for two people; inputs and method written down
- [ ] MVP ticket windows replaced by dates that follow the dependencies

## DOC-012 · Week review pack
Window: this week (by 5 Dec 2026) · Depends: DOC-010 · Done when: every row of the week target shows done or not done with its evidence; Budi records the outcome
Assignee: Budi (BUD) with C-BUD

- [ ] Test output quoted from main, with commit and Unity version
- [ ] Open findings and unticked boxes listed
- [ ] Next week's tickets chosen by Budi

## DOC-013 · Checks of the asset pull requests
Window: this week (by 5 Dec 2026) · Depends: — · Done when: every asset pull request of the week has Budi's recorded check or a recorded refusal
Assignee: Budi (BUD) with C-BUD

- [ ] Each asset PR checked against the ART-013 list before merge; reviewer agents check it first
- [ ] Files that should not have been pushed: stop, tell Budi, PR not merged, secrets rotated, branch deleted; LFS objects, PR refs and copies may remain
- [ ] Budi's answer for each file in doubt recorded
- [ ] Copyright notice given

## DOC-014 · Intake and held-ticket decisions
Window: this week (by 5 Dec 2026) · Depends: DOC-010 · Done when: intake decisions 1 to 5 and every held ticket have a recorded answer
Assignee: Budi (BUD) with C-BUD

- [ ] Intake-note decisions 1 to 5 answered in decision-log.md
- [ ] Keep, defer or drop recorded for APP-023 to APP-030, ART-010 and ART-011

## DOC-015 · Same-day upload rule
Window: this week (by 5 Dec 2026) · Depends: DOC-010 · Done when: a CR for WORKING-RULES is merged or the refusal is recorded
Assignee: Budi (BUD) with C-BUD

- [ ] CR drafted: new design and asset work goes into a PR, or is named to Budi as kept out, the same working day
- [ ] Budi decides in writing

## DOC-016 · Manual edition for publication
Window: this week (by 5 Dec 2026) · Depends: — · Done when: Budi records which edition of the manual the repository carries
Assignee: Budi (BUD)

- [ ] Edition chosen and recorded
