# Working Rules — RFL

How the team and its agents operate on this repo. Derived from Production Manual
`002/GSP/KT-XI-2026 Rev A` (Chapter 1 grammar, FM decisions, CD decisions). Binding for
humans and agents alike.

## Purpose and team

This repository is a practice project: it familiarises Rafif with professional,
team-grade development work: cards, branches, pull requests, review, gates and evidence.
The project is worked by two people only, Budi and Rafif. No one else contributes.

- **Rafif is the main developer trainee** and gives the project most of the working time:
  specs, tuning data, code, art and audio, playtests. The AI agent writes programs too: code, tests,
  tools and documents. Rafif, as AI engineer, is its supervisor, opens a pull request per
  card, responds to review and is accountable for everything the agent produces.
- **Budi reviews and plans**: he plans the work timeline, writes and sequences the cards,
  reviews every pull request, merges into main and holds the gates. Budi's Claude seat
  supports that and writes programs on cards owned BUD + C-BUD, under Budi's supervision
  (for example the CI pipeline, then handed to Rafif). It does not do Rafif's cards.

## Roles and seats

| Code | Who | Owns |
|---|---|---|
| RAF | Rafif | Main developer trainee, AI engineer and game director: design specs, tuning data, code, art, audio, playtests, one pull request per card |
| BUD | Budi | Timeline and card planning, pull-request review, merges, repository rules, triage, money, accounts, legal holder, Steamworks, gate approval |
| AI-RAF | Rafif's pair agent: any AI coding agent Rafif chooses, on his own account | Writes programs on Rafif's cards under Rafif's supervision; never accountable, never approves |
| C-BUD | Claude seat on Budi's account | Planning drafts, review support, checks, and programs on BUD + C-BUD cards; acts only for Budi |

- Budi holds one Claude Ultra seat personally (C-BUD). Rafif picks his own pair agent
  and runs it on his own account, under that tool's terms of use. Accounts are not shared.
- A combined owner like `RAF + AI-RAF` or `BUD + C-BUD` means the agent may write
  the work and the person supervises it. The first code named in an owner cell is accountable for the step.
- C-BUD's output is reviewed by Budi before it reaches Rafif or the repository.
- Further people (for example art, audio or a producer) join only if the work needs
  them; each one is added here with an owner code before taking a card.

### Agent writes, AI engineer supervises

- The agent writes the program from the card: code, tests, tools, documents. Rafif
  supervises as AI engineer: sets the approach and limits, gives the card, reads every
  diff, runs the checks, and keeps, corrects or rejects the work.
- The agent never commits, pushes or opens a pull request on its own judgement. Rafif reads
  the diff before each push, because a push to this repository is public. The agent never merges,
  approves, approves a CI run, changes a gate or a decision, or speaks for a person.
  Recording Budi's picked answer under DN-012 is not a change of a decision.
- The same limits bind C-BUD on BUD + C-BUD cards, with Budi as supervisor.
- Rafif is accountable for every line in his pull requests, whoever typed it. "The agent
  wrote it" is never an answer at review; Rafif MUST be able to explain any line he submits.
- The agent works from the card like any other agent: nothing outside the card, questions
  go to `docs/decisions/open-questions.md`.
- Each pull request names the pair agent used (tool and model) in its body, so Budi can
  review with that in mind and the team can compare against the `swarm` benchmark.
- No secret, account credential or private data is pasted into the agent.

## Hours and rhythm

- Days are relative: Phase 0 D−28→D0, production D1→D30, demo live D30, review D44.
- Adults: at most 9 hours a day, 54 a week, 6 days in 7, rest days staggered.
- The night queue loads at 18:00 on Budi's seat, for planning and review tasks only.
  Rafif's cards run only while Rafif supervises.

## Task cards

- Every ticket row becomes one card file `docs/cards/C-nnnn.md`.
- A card names: its owner code, the manual chapter it implements, its stop point, and
  the measurable check from the ticket's Done when line.
- Agents work only from cards. A diff that adds anything no card names is rejected; the
  question goes to `docs/decisions/open-questions.md` and the card stops.
- Progress page `docs/state/progress.md` is generated from card statuses by script,
  never typed by hand.

## Gates

- Eight gates: G0 ready to build (D0), G1 core loop (D6), G2 vertical slice (D12),
  G3 content complete alpha (D20), G4 feature freeze beta (D24), G5 release candidate
  (D28), G6 launch (D30), G7 review (D44).
- Only a human approves a gate: Budi commits `gate: Gn approved`, with Rafif as director.
  The gate auditor runs read-only on Budi's seat, writes `docs/reports/gate-Gn.md`, then
  stops. Agent-approved gates do not exist.
- Outcomes: pass, pass with conditions (SHOULD items only, at most 3), fix list, or stop.
- After feature freeze (G4) only S1 changes may land.

## Changes, decisions, questions

- Anyone — including an agent via the open-questions file — may raise a change
  request. Budi triages within one working day: severity S1/S2/S3, whether it touches a
  framing decision, money, accounts or a gate; copy to
  `docs/decisions/changes/CR-nn.md`.
- Decisions needing Budi: framing defaults, money, accounts, gate approval. Recorded as `DN-nnn` in `docs/decisions/decision-log.md`: decider, options,
  evidence, choice, revisit condition.
- Severity timing: S1 same day and every reader told; S2 with the next daily build; S3
  held for Edition 2. Waiving a hero item or an S1/S2 defect needs Rafif and Budi together.
- Manual edits happen only on a `manual-cr-nn` branch after an approved CR; the folder
  `docs/manual/` will be deny-edited in `.claude/settings.json` (planned, DOC-004). The PDF rebuilds from the
  same Markdown files so print and repository cannot drift.

## Evidence before done

- A ticket closes only when its Done when check ran and the output is quoted in the PR
  body or the gate pack. Tests run through `tools/run-tests.sh`; CI must be green.
- Where a playtest and a written value disagree, the playtest wins and the change goes
  through the CR path.
- Every generated or bought asset gets one row in
  `asset_src/Art/Generated/PROVENANCE.md`: tool, prompt or reference image, licence,
  rights holder. Paid AI tools ship only with commercial terms, on adult accounts, rights
  assigned to the legal holder; every track passes a Content ID check; free tiers and
  beta features never ship.

## Reading paths

- First read by D−25: Rafif chapters 1, 2, 3, 5, 6; Budi 1, 2, 4, 5, 13 and sections
  1.7–1.8. Then each role opens its working chapters per the
  manual's Table 1.5; agents load section 1.2, Chapter 2, and only the chapter on the card.
- One 60-minute review closes the first reading; each reader confirms in one line:
  "I have read my path and know my first three tasks."

## Repository pair workflow

- `rfl` is the team repo: Rafif's branches live here, main is protected, merges only by
  pull request and only by Budi as admin. Rebase your own branch freely; never force-push main.
- `swarm` is information only: worked exclusively by the agent swarm as a benchmark
  against the team's output. The team never pushes, branches or merges there.
- Full commit, push, merge and tag rules: `docs/GIT-WORKFLOW.md`.
- Commit style: imperative subject under 72 chars ("Add determinism hash test"), body
  links the card ID. Gate approvals use the exact `gate: Gn approved` form.
