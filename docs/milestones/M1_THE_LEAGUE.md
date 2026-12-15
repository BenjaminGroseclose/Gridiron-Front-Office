# M1 · The League Exists: the Plan

> **Status:** **Accepted** (owner answered §12 on 2026-10-20) · 2026-10-20 · Milestone definition: [ROADMAP.md §M1](../ROADMAP.md#m1--the-league-exists) · Branch: `main` (D-076) · Version: `0.1.x` ([D-072](../DECISIONS.md#d-072-versions-are-0milestonebuild-until-10))
>
> This is the detailed plan for M1. It turns the roadmap's scope into **eleven ordered work packages** (from WP9 on, **story cards** on the board in §3.1, [D-103](../DECISIONS.md#d-103-work-is-planned-as-story-cards-their-tests-come-first)), names what each one builds and how it's checked, and ends with the exit checklist and the questions only the owner can answer. **M1 is the first football:** a generated, believable league you can browse, with no games yet (those are M2 and M3).
>
> **Specs for M1:** [F-02 League & teams](../features/F-02_LEAGUE_AND_TEAMS.md), [F-03 Players](../features/F-03_PLAYERS.md) and [F-01's M1 slice](../features/F-01_LEAGUE_CREATION.md) (the New League wizard v0, [D-096](../DECISIONS.md#d-096-f-01s-m1-slice-accepted)) are accepted. F-12's M1 slice (the contract structure and generation, D-074) gets a short spec in WP0.
>
> **Who builds it:** the owner writes the code. Claude writes a builder's guide per work package (files, signatures, the tests to pass, reference values), prepares the data files, and reviews each package before it's committed (§11). From WP9 on, Claude drafts story cards instead of guides, and writes each card's tests before the code (D-103). Start here: [M1_WP1_GUIDE.md](M1_WP1_GUIDE.md). Everything else is specified by [PERSISTENCE.md](../architecture/PERSISTENCE.md), [DATA_ACCESS_GUIDE.md](../architecture/DATA_ACCESS_GUIDE.md), [UI_DESIGN_SYSTEM.md](../architecture/UI_DESIGN_SYSTEM.md) and [VISUAL_DESIGN.md](../VISUAL_DESIGN.md).

---

## 1. What you'll have at the end of M1

1. **New League** asks for a name and a seed, generates a whole league in under 5 seconds with progress, then lets you pick your team from all 32 (crest, roster strength, cap space).
2. **A believable league:** 32 fictional teams in real metros with original names, colors, generated crests and stadiums; about 1,850 players with measurables, 42 ratings, hidden potential and personality, names, ages, colleges and hometowns, all from data files.
3. **Real contracts** (D-074): every player is mid-contract, with years, base salaries, a prorated signing bonus, guarantees and real cap hits, and every team sits under the first-season cap.
4. **The same seed always makes the same league** (a golden test), and a different seed makes a different, equally plausible one (distribution tests).
5. **Screens to browse it all:** a Home stub, the League page (both conferences), a Team page with its hero band and roster, the Roster grid (2,000 rows, sticky, sortable, keyboard), the Player page, and a peek sheet from every player name.
6. **The app wears your team's colors** once the league is open, readable in both modes.
7. **Ratings are fog-of-war ready:** every rating travels with an estimate _and_ an uncertainty. In M1 the uncertainty is always zero; M6 adds the range display without touching read models (D-078).
8. **Ctrl+K jumps** to any player or team by name.

## 2. Decisions M1 builds on

| Decision                                        | What it means for M1                                                                                      |
| ----------------------------------------------- | --------------------------------------------------------------------------------------------------------- |
| **D-012** (xoshiro256\*\*, accepted 2026-10-20) | Every random draw in generation comes from it, with derived seeds                                         |
| **D-073**                                       | The first season is the real-world year at creation; seed + year → the same league                        |
| **D-074**                                       | Real contract data in M1; contract actions in M4                                                          |
| **D-075**                                       | No color-blind tuning until the pre-release audit                                                         |
| D-014                                           | Fixed 2 × 4 × 4 structure, 53 + 16 rosters                                                                |
| D-015                                           | Integer keys with strongly typed IDs: the first real ones (`TeamID`, `PlayerID`, …) arrive here           |
| D-032, D-034                                    | Ratings shown 0–99 with ranges; potential as a letter grade; `IPerception` from day one (σ = 0)           |
| D-033, D-035, D-064                             | The curated 32 teams, fictional colleges, both as data files with published schemas                       |
| D-043, D-050, D-065                             | Six personality traits, 42 attributes each with a sim consumer, 80% ranges, roster mix as league averages |
| D-049                                           | M1–M4 leagues start at Training Camp (the offseason start arrives in M5)                                  |
| D-070                                           | Read models are `sealed record …Dto` next to their query services                                         |
| D-077                                           | Data files carry no version number and only grow: a field added later is optional                         |
| D-078                                           | Fifteen simplifications: each piece arrives with its first consumer (see the WPs)                         |
| D-079                                           | No traits.json; measurable priors deferred; F-12's M1 spec before contracts.json                          |
| D-071                                           | No screen-reader work; keyboard, contrast and color-blind safety stay                                     |
| D-072                                           | This milestone is `0.1.x`                                                                                 |

## 3. Work packages at a glance

| WP   | Name                               | Size | Needs    | Done when                                                                                               |
| ---- | ---------------------------------- | ---- | -------- | ------------------------------------------------------------------------------------------------------- |
| WP0  | Decisions and docs prep            | S    | —        | §12 answered ✅; F-01 and F-12 M1 specs written                                                         |
| WP1  | Core: IDs, positions and the PRNG  | M    | WP0      | ✅ Done 2026-10-20                                                                                      |
| WP2  | Team and college data              | M    | WP1      | ✅ Done 2026-10-21                                                                                       |
| WP3  | Player data                        | M–L  | WP1      | ✅ Done 2026-10-21                                                                                       |
| WP4  | The player model and generator     | L    | WP2, WP3 | ✅ Done 2026-10-29                                                                                       |
| WP5  | Schema and `CreateLeague`          | M    | WP4      | ✅ Done 2026-11-01                                                                                       |
| WP6  | Perception and read models         | M    | WP5      | ✅ Done 2026-11-04                                                                                       |
| WP7  | Football components                | M    | WP6      | ✅ Done 2026-11-04                                                                                       |
| WP8  | New League wizard v0 and team tint | M    | WP5–WP7  | Name + seed → generate → pick a team → the app in your colors                                           |
| WP9  | The screens                        | L    | WP6, WP7 | Cards S-001 to S-010 (§3.1)                                                                             |
| WP10 | Command palette v0 and the M1 exit | S–M  | WP9      | Card S-011 (§3.1); the exit checklist (§10) passes; tag `m1-complete`                                   |

### 3.1 The board (D-103)

The rest of M1 is story cards, in the order of work. A card's status is one word and the date it got there, the same here and on the card's first line, both changed in the same edit (D-104); what's blocking or left is on the card. **Draft** (Claude wrote it) → **Ready** (you approved its criteria; Claude writes its tests and shells) → **Building** (you build until the tests pass) → **Checking** (Claude proves each test on a planted bug, checks the screens, builds the gallery and updates the docs) → **Done** (`./build.ps1` green, committed). One card is in Building or Checking at a time.

| Card | Outcome | Status |
| --- | --- | --- |
| [S-001](../stories/S-001_HOME_AND_TOP_BAR.md) | Home at `/home`, and the top bar names your team (half-built; finishing it makes `main` build again) | ✅ Done · 2026-11-19 |
| [S-002](../stories/S-002_LEAGUE_PAGE.md) | Browse the league by conference and division | ✅ Done · 2026-11-25 |
| [S-003](../stories/S-003_TEAM_PAGE.md) | Every team has a page | ✅ Done · 2026-12-14 |
| [S-004](../stories/S-004_HOME.md) | Home shows your team | ✅ Done · 2026-12-14 |
| [S-005](../stories/S-005_PLAYER_PAGE.md) | A player's full profile | Done · 2026-12-14 |
| [S-006](../stories/S-006_CONTRACT_BLOCK.md) | A player's contract, season by season | Done · 2026-12-15 |
| [S-007](../stories/S-007_PLAYER_PEEK.md) | Every player name opens the peek | Draft · 2026-11-19 |
| [S-008](../stories/S-008_ROSTER_GRID.md) | A team's roster in a grid | Draft · 2026-11-19 |
| [S-009](../stories/S-009_ROSTER_PAGE.md) | Browse any roster by team and position | Draft · 2026-11-19 |
| [S-010](../stories/S-010_GRID_BUDGET.md) | The grid stays fast at 2,000 rows (enabler) | Draft · 2026-11-19 |
| [S-011](../stories/S-011_COMMAND_PALETTE.md) | Ctrl+K jumps to any player or team (three questions first) | Draft · 2026-11-19 |
| [S-018](../stories/S-018_WIDER_LEAGUE.md) | A wider league that leans good (D-107) | Draft · 2026-12-14 |
| [S-019](../stories/S-019_PLAYER_PAGE_COLUMNS.md) | The Player page: the ratings across, the facts in a row | Done · 2026-12-15 |
| [S-020](../stories/S-020_POSITION_GROUPS.md) | The groups that matter for a player's position | Done · 2026-12-15 |
| [S-021](../stories/S-021_RATING_BAR_CHIP.md) | An attribute bar's number is a tier chip (D-108) | Done · 2026-12-15 |
| [S-022](../stories/S-022_HIDE_UNUSED_GROUPS.md) | Hide the groups a player's position doesn't use | Done · 2026-12-15 |

## 4. The work packages in detail

### WP0 · Decisions and docs prep (S)

**Goal:** settle what only you can decide, and write the one missing spec.

- ✅ Your answers to §12 (2026-10-20): D-012 accepted, D-073, D-074, D-075, the route change, the data downloads, saved views in M3.
- **F-12's M1 spec** (`docs/features/F-12_CONTRACTS.md`, the M1 slice; Claude drafts, you review): the contract structure, the cap-hit formula, the first-season cap, salary bands by position and tier, contract length by age and tier, bonus and guarantee shares, rookie-style deals, and how a team's total is kept under the cap. Checked against real references. _Drafted 2026-10-21 ([F-12](../features/F-12_CONTRACTS.md), Proposed): its §14 lists six questions for you; `contracts.json` follows its acceptance._
- **F-01's M1 spec** (`docs/features/F-01_LEAGUE_CREATION.md`, from the template; Claude drafts, you review): the wizard steps, what the team picker shows, progress, cancel, the error cases, and what the load screen's cards gain (crest, team, season, phase). _Drafted 2026-11-04 with the WP8 guide ([F-01](../features/F-01_LEAGUE_CREATION.md)); its four questions were answered the same day as [D-095](../DECISIONS.md#d-095-accent-states-move-away-from-their-text-the-picker-can-start-over-a-team-is-selected-then-taken-the-desktop-end-to-end-is-a-ui-flow-plus-a-check), and you accepted it on 2026-11-05 ([D-096](../DECISIONS.md#d-096-f-01s-m1-slice-accepted))._
- **Route fix from M0:** F-02 puts the League page (all teams) at `/league`, which M0 used for the league home. The home becomes `/home`, the League page `/league` (UI_DESIGN_SYSTEM.md §7; done in [S-001](../stories/S-001_HOME_AND_TOP_BAR.md): `Routes.Home`).

### WP1 · Core: IDs, positions and the PRNG (M) ✅ Done 2026-10-20

**Goal:** the deterministic building blocks every later package uses. **Builder's guide:** [M1_WP1_GUIDE.md](M1_WP1_GUIDE.md).

- **PRNG** (Core, D-012): xoshiro256\*\* seeded through SplitMix64, with `Normal`, `Range` and weighted pick. **Derived seeds:** a stable 64-bit hash of `(leagueSeed, purpose, ids…)` written in-house (never `string.GetHashCode`, which changes between runs). A golden test pins the first values for fixed seeds, so an accidental algorithm change can't pass.
- **Typed IDs:** `TeamID`, `PlayerID`, `ConferenceID`, `DivisionID`, `StadiumID`, `CollegeID`, `ContractID`, on the M0 `IStronglyTypedID` convention with `UseAutoincrement()`.
- **The cap-hit formula (D-074):** a pure Core function in `long` dollars: the year's base salary plus the signing bonus prorated evenly over the first min(years, 5) seasons.
- **Enums and value types:** `Position` (16), `PlayerStatus`, `CrestShape`, `CrestStripe`, `Roof`, `Surface`, `ClimateZone`, `Attribute` (42), potential grades.
- **Tests:** the PRNG's distributions (mean and SD within tolerance), seed independence across purposes, the golden sequence.

**Results (2026-10-20):** the PRNG, seed derivation, typed IDs, enums and the cap-hit formula, with 42 Core tests; details and the review in [M1_WP1_GUIDE.md §6](M1_WP1_GUIDE.md#6-done-when). Changed from this plan: the typed IDs live in one file (`EntityIDs.cs`, one line each, owner's call), `Position.EDGE` is upper case so every name is its abbreviation, and the crest stripes are `Bar`/`TwinBars` (F-02 updated). Later, D-078 removes `StadiumID` (in WP5) and the correlated multivariate draws.

### WP2 · Team and college data (M) ✅ Done 2026-10-21

**Goal:** the league's identity, as data, with every guardrail proven. **Builder's guide:** [M1_WP2_GUIDE.md](M1_WP2_GUIDE.md).

- `data/league/teams.json` from F-02 Appendix A, and its public schema `teams.schema.json`. The data is copied into the save at creation, so a save stays self-contained. Data files carry no version number and only grow (D-077).
- `data/league/colleges.json`: **230 fictional** colleges (D-035), each with a **region** (`Northeast, Southeast, Midwest, Southwest, West`, for scouting coverage) and a **tier** (`Power` 50, `Major` 80, `Small` 100, for prospect quality), plus its schema.
- **Blocklists** (`data/blocklists/`, **test-only**, never in the app): pro football team names across every league F-02 §4.3 lists, current same-metro major-league names, real stadium names, each metro's real NFL colors for the ΔE check, and real college names (the IPEDS directory plus a hand-compiled list).
- **`ISeedData`** (an Application port, Infrastructure implementation): loads the two embedded files and parses them strictly. Tests check the shipped data's structure; a reusable validator arrives with M11's import (D-078).
- **Color checks** (a test helper, not production code): WCAG contrast and CIEDE2000, used only by the guardrail tests. Imported colors need no check at import time, because the UI's `AccentColors` already corrects contrast for any color at runtime.
- **Tests (F-02 §4.3, §13):** the 2 × 4 × 4 structure, unique abbreviations, shared metros split across conferences, the blocklists, no echo of the metro's NFL colors (both colors within ΔE 12), primaries ≥ ΔE 20 apart within a division, every primary's on-color at ≥ 4.5:1, distinct crests within a division, no real college names. _The data is ready and approved (2026-10-20, recorded under D-064): four names, one stadium and eight primaries changed to pass, listed in F-02 Appendix A._
- **Logging:** events 1200 (team set loaded) and 1201 (college list loaded).

**Results (2026-10-21):** the definition records and `ISeedData` (Application), `EmbeddedSeedData` and `SeedLog` (Infrastructure), and 31 tests: the loader (8), the color checks (8), the team guardrails (12) and the college guardrails (3). Each guardrail was proven to fail on a planted problem. Details and the review in [M1_WP2_GUIDE.md §6](M1_WP2_GUIDE.md#6-done-when). Changed from this plan: Claude writes the tests from here on (§11).

### WP3 · Player data (M–L) ✅ Done 2026-10-21

**Goal:** every number the generator needs, as data with first-pass values. **Builder's guide:** [M1_WP3_GUIDE.md](M1_WP3_GUIDE.md).

- `data/players/positions.json`: roster averages, ranges and floors (F-03 §4.1); hand-set OVR weights (recalibrated by SimLab in M2); archetype profiles; age and measurable distributions by position.
- `generation.json` (the tiers, the athletic maps, hidden ratings, the personality distribution and the test targets, F-03 §4.10; no `traits.json`, D-079), `jersey-rules.json` (the current NFL numbering rule, **checked against the real rule** when written).
- **Names and places** (approved 2026-10-20): `data/names/first.json`, `last.json` and `data/places/hometowns.json`, frequency-weighted from public-domain U.S. government data (SSA baby names, the Census surname list, the Census places gazetteer). Each download is named, with its source and size, for approval before it happens; the sources go in THIRD_PARTY_NOTICES.
- `data/contracts/contracts.json` (F-12's M1 slice): the first-season cap, minimum salaries by experience, one APY maximum per position with a curve and a wiggle, length, bonus and guarantee shares by contract tier, rookie-scale deals by draft round. _Built 2026-10-21 against [F-12 §4.9](../features/F-12_CONTRACTS.md) and D-080._
- `data/blocklists/famous-people.json` (F-03 §4.11): Hall of Fame members, notable players of the last ~25 seasons, and a short list of other very famous people.
- **Tests:** every file parses and validates; weights sum to 1; every attribute appears in at least one position's weights or archetypes.

### WP4 · The player model and generator (L) ✅ Done 2026-10-29

**Goal:** a generator that makes believable, deterministic players. **Builder's guide:** [M1_WP4_GUIDE.md](M1_WP4_GUIDE.md).

- **Core (pure):** `PersonalityTrait`, a weighted picker, the new seed purposes.
- **`Players/OverallCalculator` (Application, pure; D-081 moved it from Core, beside the data it reads):** OVR by position from the weights (the identity onto 0–99 in M1), the potential grade bands, archetype labels from the attribute profile.
- **Application (`Players/PlayerGenerator`):** position → body → athletic testing → physical ratings (with the ±3 "football speed vs. track speed" noise) → archetype → skills (the archetype's means, a shared quality draw by tier, and noise) → hidden ratings → personality → bio. Each player's seed is `Hash(leagueSeed, "gen", season, slot)`.
- **Contracts (D-074):** a contract per player from the bands: mid-contract at creation (signed in an earlier season, so proration started then), rookie-style deals for players drafted in the last four seasons, minimum deals for fringe players, and each team's total brought into the 85–97% band by trading veterans between teams, never by changing a contract (D-081).
- **League generation:** 32 rosters of 53 (no practice squad in 1.0, D-080), with the league-wide roster mix averaging to the targets and every floor kept; about 150 unsigned free agents; a team-strength ladder, so contenders and bottom teams exist from day one (D-082); draft history from ranked classes (D-081); unique jersey numbers per team; names re-rolled on a blocklist hit or a same-team duplicate.
- **Tests (F-03 §13):** the OVR calculator per position, grade bands, measurable → physical mapping (monotonic, within the noise), archetypes; **distributions** over 20 seeds (tier means and SDs, ~15–25 players at 90+, mean age 26.5 ± 1, roster mix within ±0.3 of each average, floors kept); **golden** `GenerateLeague(seed: 42)` summary (a JSON snapshot, D-085); the **blocklist re-roll** (a unit test); **contracts** (every team under the cap, cap hits from the formula, salaries shaped by position within tolerance). Generating ~1,850 players targets < 2 s (read from the log, not asserted).
- **Logging:** `LeagueGenerated` (1300), the cap trades (1301) and a team outside the band (1302), in the 1300–1329 range.

**Results (2026-10-29):** `WeightedPicker`, `GfoRandom.Draw` and the seed purposes (Core); `OverallCalculator`, `PlayerGenerator`, `PersonNames`, `LeagueGenerator` (all ten steps), `ContractGenerator` and `CapTrades` (Application); events 1300–1303; and 153 tests (606 in all): distributions and shape over seeds 1–20, the golden seed-42 snapshot, the blocklist re-roll, every contract to the dollar and the cap band, each proven to fail on planted problems. Seed 42 generates in about 400 ms in Debug. Details and the review in [M1_WP4_GUIDE.md §6](M1_WP4_GUIDE.md#6-done-when). Changed from this plan: D-083 to D-088 (required fields in built-in data, balanced archetypes, a hand-rolled golden instead of Verify, the premium guard, the stuck-pair trades with a one-time scaling and its event 1303, and the specialists' spread and draft rules), and Claude wrote parts of the code at the owner's request.

### WP5 · Schema and `CreateLeague` (M) ✅ Done 2026-11-01

**Goal:** a generated league written safely into the save. **Builder's guide:** [M1_WP5_GUIDE.md](M1_WP5_GUIDE.md).

- **Migration** (the regenerated `InitialCreate`: one migration until 1.0, [D-090](../DECISIONS.md#d-090-until-10-the-schema-is-one-migration-regenerated-on-each-change-a-save-from-an-older-build-is-deleted-by-hand)): `Conferences`, `Divisions`, `Teams` (the stadium as columns), `Colleges`, `Players` (wide: measurables, 42 attributes, hidden ratings, six personality traits), `Contracts` + `ContractYears` (D-074: type, signed season, total value, signing bonus, guarantees, and per year the base salary, prorated bonus, guaranteed amount and cap hit), `Seasons (Season, Cap)` (the save keeps its own cap, [D-089](../DECISIONS.md#d-089-a-league-and-its-save-are-written-in-one-command-the-cap-lives-in-a-seasons-table)), and `SaveInfo`'s league position (`UserTeamID`, `CurrentSeason`, `CurrentPhase`, `CurrentDate`, `Seed`). `StadiumID` leaves `EntityIDs.cs` (D-078).
- **`CreateLeague`:** generation runs **outside** the write transaction; then one command creates the save and bulk-inserts the league through `uow.InsertAsync` (D-091; EF change tracking costs ~100 µs per entity; this is ~1,850 players). Either the whole league exists or none of it does, and no save file is left without one (D-089: `ISaveManager.CreateAsync` runs the write step in its own command). Progress is reported per step; the league starts at Training Camp.
- **Typed-ID keys need opting in to `AUTOINCREMENT`** (found 2026-10-20): EF treats a key with a value converter as _not generated_, so `TypedIDs.UseAutoincrementForGeneratedKeys` skips it unless the entity says `.ValueGeneratedOnAdd()` (M0's convention test does). Either mark every typed-ID key generated in one place (preferred: extend the convention so no entity can forget), or have the bulk insert assign IDs itself; rows added later (contracts in M4, prospects in M5) still need `AUTOINCREMENT`. **Settled (2026-10-30): both.** `TypedIDs.UseAutoincrementForTypedIDKeys` sets every typed-ID key, and the bulk insert still writes its own IDs ([WP5 guide](M1_WP5_GUIDE.md) §2).
- **The user's team:** picking a team after generation is a second, small command (`SaveInfo.UserTeamID`, the only place the user's team is stored).
- **Tests:** the bulk insert round-trips every column; a failure mid-write leaves no partial league; the torture tests stay green. Generate + write is timed in the log; the < 5 s budget is checked at the exit (§10).

**Results (2026-11-01):** the league's eight tables and `SaveInfo`'s league position in one regenerated `InitialCreate` (D-090: one migration until 1.0, and a save from an older build gets its own status); `CreateLeague` and `LeagueWriter`, writing the save and the league in one command (D-089) through the shared bulk insert `uow.InsertAsync` (D-091) and `PlayerRows.ToPlayer`; `LeagueCommands.PickUserTeamAsync`; events 1304–1305; and 75 tests (681 in all): every column of a seed-42 league read back as generated, the IDs and counts, all-or-nothing on a failed or cancelled write, the `created` snapshot, determinism and the pick, each proven to fail on planted problems. Seed 42's whole create takes about 230 ms warm in Debug. Details and the review in [M1_WP5_GUIDE.md §6](M1_WP5_GUIDE.md#6-done-when). Changed from this plan: D-089 to D-091, and Claude wrote parts of the code at the owner's request.

### WP6 · Perception and read models (M) ✅ Done 2026-11-04

**Goal:** what screens read, through the fog-of-war boundary. **Builder's guide:** [M1_WP6_GUIDE.md](M1_WP6_GUIDE.md).

- **`IPerception`** (Application): `Perceive(viewer, player)` → estimates with sigmas. No viewer (before the pick) sees everyone as another team's player, and only the viewer's own players show personality ([D-092](../DECISIONS.md#d-092-before-the-pick-an-outsider-looks-personality-shows-for-your-own-roster-roster-strength-is-the-starters-mean-ovr)). σ = 0 for everyone until M6. The sim never calls it.
- **Read models** (D-070): `TeamIdentityDto`, `TeamSummaryDto`, `LeagueStructureDto`, `PlayerRowDto`, `PlayerDetailDto`, each rating an estimate + sigma, potential a grade + spread; a player's contract and a team's cap totals ride on them (F-12's `ContractQueries` folds in).
- **Query services:** `LeagueQueries` (the header, the structure, the team summaries, and the identities, read each time, [D-093](../DECISIONS.md#d-093-ui-tests-read-a-real-save-a-rows-ratings-are-read-back-line-by-line-team-identities-arent-cached)), `PlayerQueries` (`GetRoster`, `GetLeaguePlayers` for WP9's 2,000-player grid, `GetPlayer`; `SearchPlayers` arrives with WP10's palette, [D-092](../DECISIONS.md#d-092-before-the-pick-an-outsider-looks-personality-shows-for-your-own-roster-roster-strength-is-the-starters-mean-ovr)), always with the user's team as the viewer. Team summaries carry WP8's roster strength (the starters' mean OVR, D-092) and cap space.
- **`GameStateStore` v0** (UI): the user team summary, season, phase and date, loaded when the save opens and again on `UserTeamPicked`, since WP8's pick comes after the open ([WP5 guide](M1_WP5_GUIDE.md) §2). Refreshing from other domain events arrives with the moving calendar (M3, D-078).
- **Tests:** own roster exact, σ = 0 everywhere; UI tests read a real save, with no test-only code in Application (D-093).

**Results (2026-11-04):**
- **Built:**
  - Core: `TraitLevel`, `SideOfBall`, `Player.AgeOn` and `Player.IsUndrafted`.
  - Application: `Perception` and `PlayerRows.ToSnapshot`; `LeagueQueries` and `PlayerQueries` with their read models; `AddGfoApplication`, called by both hosts.
  - Event 1306 in the renamed `PlayerLog`, and the `Players(TeamID, Status)` index in a regenerated `InitialCreate`.
  - UI: `GameStateStore` v0 (scoped, `UI/State`) with event 8004.
- **Tests:** 55 new ones (749 in all) plus the 13 age cases, each proven to fail on planted problems (34 plants, all caught). They cover:
  - perception and roster strength;
  - every row and every player's detail of a seed-42 save, checked against the generated league;
  - the structure, the header and the summaries;
  - the store on real saves, including overlapping loads, a restore and a failed load.

  UI.Tests got a test-only reference to Infrastructure (D-093).
- **Timing:** reading the league's 1,846 rows takes about 160 ms the first time and 70 ms after, in Debug, reads included.
- **More:** details and the review are in [M1_WP6_GUIDE.md §6](M1_WP6_GUIDE.md#6-done-when).
- **Changed from this plan:**
  - D-092 and D-093.
  - The structure and the lists sort in SQL, since a typed ID doesn't compare in memory.
  - Claude wrote parts of the code at the owner's request (the fixes, `AddGfoApplication` and slice 3).

### WP7 · Football components (M) ✅ Done 2026-11-04

**Goal:** the pieces every football screen is built from. **Builder's guide:** [M1_WP7_GUIDE.md](M1_WP7_GUIDE.md).

- **`TeamMark`:** the parametric SVG crest (5 shapes × 5 stripes, monogram in condensed Archivo 800), readable at 16 px, with an accessible name and the on-color fallback when the accent fails contrast.
- **`PositionPill`, `RatingChip`, `RatingBar`:** a plain value (σ = 0 until M6, which adds the range display, D-078); the potential grade chip.
- **`Money`:** compact dollar display ($24.5M, $850K) for grids and contract panels.
- **Gallery:** `/_gallery/teams` (all 32 crests at 16, 32 and 96 px, both modes) and a ratings page (every tier).
- **Tests:** bUnit for every shape and stripe, the contrast fallback, accessible names, the chips.

**Results (2026-11-04):**
- **Built:**
  - UI.Components: `Money.Format` (`Formatting/`); in gfo-tokens.css, `--gfo-quiet-fill` (Surface 3), the `.gfo-tier-*` utilities and the opaque `.gfo-tier-chip`.
  - UI (`Football/`): `RatingTiers` and `PotentialGrades`; `RatingChip`, `PotentialChip`, `RatingBar` and `PositionPill`; `CrestGeometry` and `TeamMark`.
  - DevHost (Claude): `/_gallery/ratings` and `/_gallery/teams`, and the DataGrid page on the real pieces.
- **Tests:** 151 new ones (900 in all), each proven to fail on planted problems (22 plants, all caught):
  - every money rounding edge, under a German culture too;
  - every tier edge and grade, and the stylesheet's classes;
  - the chips, the bar and the pill;
  - the crest's geometry, all 25 shape × stripe pairs, and all 32 shipped teams with their 15 fallbacks;
  - the SVG under de-DE.
- **Checked in the gallery:** both modes, all four tints, Comfortable and Compact. Every chip, bar number and pill holds 4.5:1, a selected row included.
- **More:** details are in [M1_WP7_GUIDE.md §5](M1_WP7_GUIDE.md#5-done-when) and §8.
- **Changed from this plan:**
  - D-094: the crest's rim and halo, the monogram's on-color below 3:1 with no warning logged, potential grades colored by letter, and a bar with a marker and no fill.
  - The chip's tint is opaque, so a selected row doesn't drop it below 4.5:1.
  - `Money` is `Money.Format`, a function.
  - Claude built the gallery pages and, at the owner's request, `PositionPill`'s markup and the chip's tint.

### WP8 · New League wizard v0 and team tint (M) ✅ Done 2026-11-09

**Goal:** start a real league. **Builder's guide:** [M1_WP8_GUIDE.md](M1_WP8_GUIDE.md), with [F-01's M1 spec](../features/F-01_LEAGUE_CREATION.md).

- **The wizard** replaces M0's name-only page: a name and an optional seed (random by default) → **Generate**, with progress → **pick a team** from 32 cards (crest, name, roster strength, cap space) → open the league at Home.
- **Team tint:** opening a league re-themes the app from the team's primary through `GfoThemeService` (the M0 plumbing; `AppearanceMapping` gets the team color), contrast-adjusted, in both modes.
- **The load screen and Continue** gain the crest, team, season and phase (PERSISTENCE.md §9).
- **AI counterpart:** none; every team is generated the same way.
- **Tests:** bUnit for each wizard step and the error cases, and the whole create → pick → home flow over a real save. Claude runs the same flow in the desktop app after each slice, through WebView2's DevTools port ([D-095](../DECISIONS.md#d-095-accent-states-move-away-from-their-text-the-picker-can-start-over-a-team-is-selected-then-taken-the-desktop-end-to-end-is-a-ui-flow-plus-a-check) #4).

**Results (2026-11-09):**
- **Built:**
  - Application: `SaveRules.CheckLeagueName` (used by `SaveManager`), `LeagueHeaderDto.Seed`, `SaveCard`'s team, season and phase, and the wizard's services registered; `LeagueQueries` returns no summaries for a save with no league in it.
  - Infrastructure: `SaveCatalog` reads a Ready save's league position and user team.
  - UI.Components: `AccentColors.StateFills` and `StadiumTheme`'s three brand state slots (D-095 #1); the danger button (`.gfo-danger`).
  - UI: the wizard's three steps in `MenuLayout` (`NewLeaguePage` with `SeedText`, `TeamPickerPage` with `TeamPickCard`, and the summary `Finalize`, sharing `LeagueHero`); `SaveActions`' landing, create and pick; `AppearanceSync` on `GameStateStore`; the crest and league line on save cards and Continue; `Phases.Text`; and the Settings page in Fluent's components (D-100).
  - DevHost (Claude): `/_gallery/team-picker`, `/_gallery/save-cards`, the Theme page's button states and danger button, and the 32 team colors in the toolbar.
- **Tests:** about 140 new ones (1,040 in all), on real saves through `RealScreenContext` (D-093), each proven to fail on planted problems (71 plants, all caught, `.razor` files included):
  - the name rule and the seed field;
  - each wizard step, the picker, the summary, and where a league lands;
  - every button state for the neutral blue and all 32 teams, the theme's slots, and the tint following the pick and the close;
  - the catalog's league line, from seed-42 saves and tampered copies;
  - the danger button's colors, read from the stylesheet.
- **Checked:**
  - **In the DevHost:** all three gallery pages, in Dark and Light. For the 7 dark-text teams, every live button state matches its computed fill, at 5.33–10.91:1.
  - **In the desktop app** (D-095 #4), over WebView2's DevTools port: create → pick → summary → Start → Home in the team's color, Close league back to neutral, Continue naming the team, the load screen, and Continue on an unpicked league landing on the picker.
  - **The marked card** holds 12.9:1 (Dark) and 16.5:1 (Light) for its name, and 7.0:1 and 5.0:1 for its chips.
- **More:** details are in [M1_WP8_GUIDE.md §5](M1_WP8_GUIDE.md#5-done-when).
- **Changed from this plan:**
  - D-097: the seed field opens with a random seed, and only Generate generates.
  - D-098: the strength ladder widens to ±1.5, so teams sit about 10 OVR apart.
  - D-099: a summary page after the picker, where Start makes the pick, with a placeholder for the league's settings.
  - D-100: screens are built from Fluent's layout and text components.
  - D-101: Start over is dropped; another league is Close league, then New league.
  - The danger button, at the owner's request.
  - Claude wrote slice 3's code and parts of slices 1 and 2 at the owner's request.

### WP9 · The screens (L)

**Goal:** browse every team and player. **Builder's guide:** [M1_WP9_GUIDE.md](M1_WP9_GUIDE.md). **Planned as cards S-001 to S-010** (§3.1, D-103, 2026-11-17): the guide's §2 rules and §7 gotchas still hold, and the cards link to them.

- **Home** (`/home`): a stub dashboard (your team's identity, record placeholder, top players).
- **League** (`/league`): both conferences, four division cards each, every team a link (F-02 §8).
- **Team** (`/team/{id}`): the hero band in the team color with the ghost monogram, crest, stadium, its roster, and its cap totals (cap, committed, space).
- **Roster** (DataGrid v1): virtualized, sticky header, pinned name column, sorting, the M0 keyboard map, Enter opens the peek. Name, position, age, OVR chip, potential grade, archetype, cap hit. It opens on your team, with a Team picker (All teams, then the 32) and a Position picker ([D-102](../DECISIONS.md#d-102-the-roster-opens-on-your-team-and-picks-any-team-or-all-of-them-and-a-position-the-top-bar-names-your-team-the-contract-table-runs-from-this-season-every-team-name-links-to-its-page) #1).
- **Player** (`/player/{id}`): the header, attributes grouped as in F-03 §4.2 with `RatingBar`, measurables, bio, personality descriptors, and the contract panel (each year's base, bonus, guarantee and cap hit, from this season on, D-102 #3).
- **`PlayerPeekSheet`** and `PeekService.OpenPlayer(id)`: **every player name is a link that opens it**; "Open full profile" navigates. **Every team name is a link to its Team page** (D-102 #4).
- **The top bar** names your team once it's picked: crest, "City Nickname" and "League · season · phase" (D-102 #2).
- **The nav** grows: Home, Roster, League (team pages from links), Settings.
- **Tests:** bUnit per screen; the 2,000-row grid sorts and scrolls under budget (Spike S0b's numbers as the bar).

### WP10 · Command palette v0 and the M1 exit (S–M)

**Goal:** jump anywhere, then prove the milestone.

- **Command palette v0** (`Ctrl+K`): a Fluent dialog with a search box and results; players and teams by name, through `PlayerQueries.SearchPlayers`, built here with its first consumer ([D-092](../DECISIONS.md#d-092-before-the-pick-an-outsider-looks-personality-shows-for-your-own-roster-roster-strength-is-the-starters-mean-ovr)); Enter navigates. The command registry comes later (P1).
- **The palette is card [S-011](../stories/S-011_COMMAND_PALETTE.md)** (D-103), with three questions to answer before it's Ready.
- **The walk-through** (Claude, before the tag): Home → League → a rival's Team page → a name's peek → Open full profile → the Player page → its team's name, and the Roster through both pickers, then Back. In a visible pane in Dark and Light with several team colors, then in the desktop app (D-095 #4).
- **Run the exit checklist** (§10), record the generation time, update the docs, tag **`m1-complete`**, set `VersionPrefix` to `0.2.0`.

## 5. What the repository gains in M1

```
data/
├─ league/      teams.json, teams.schema.json, colleges.json, colleges.schema.json
├─ players/     positions.json, generation.json, jersey-rules.json
├─ names/       first.json, last.json
├─ places/      hometowns.json
└─ blocklists/  football-teams.json, major-league-teams.json, stadiums.json, metro-nfl-colors.json, real-colleges.json,
                famous-people.json (all test-only except famous-people, which the name generator needs)
src/
├─ Core/        IDs/ (TeamID, PlayerID, …), Random/ (PRNG, seed derivation, weighted picker), Leagues/ (Team, Phase, …), Players/ (Player,
│               Position, PlayerAttribute, PersonalityTrait, …), Contracts/ (Contract, ContractYear)
├─ Application/ Leagues/ (LeagueGenerator, CreateLeague, LeagueWriter, LeagueCommands, LeagueQueries, ISeedData), Players/
│               (OverallCalculator, PlayerGenerator, IPerception, PlayerQueries), Contracts/ (ContractGenerator, CapTrades)
├─ Infrastructure/ Data/ (the configurations and the migration), Seed/ (EmbeddedSeedData, SeedLog)
├─ UI.Components/ Formatting/ (Money)
├─ UI/          Football/ (TeamMark, CrestGeometry, PositionPill, RatingChip, PotentialChip, RatingBar, RatingTiers), League/ (Home, League, Team, Roster, Player, PlayerPeekSheet),
│               Menu/ (the wizard), State/ (GameStateStore), Shell/ (CommandPalette)
└─ DevHost/     Gallery/ (teams, ratings)
```

## 6. Packages

No new packages are planned. JSON is read with System.Text.Json and validated in code; ΔE and contrast are small formulas written in-house, in the tests; the PRNG and the seed hash are in-house by design (D-012). If one becomes necessary, its license is checked and recorded in THIRD_PARTY_NOTICES.md before it's added.

## 7. Docs that change during M1

- **New:** F-01's M1 spec, this plan's results as each WP lands.
- **Updated:** DECISIONS (D-012 accepted, plus any decision from §12), PERSISTENCE §5 (the as-built schema), UI_DESIGN_SYSTEM (the new components and screens, routes), VISUAL_DESIGN (crests, rating colors), LOGGING (events 1200–1219, 1300–1329), THIRD_PARTY_NOTICES (the data sources and their licenses), ROADMAP and CLAUDE.md at the end.

## 8. Not in M1

- **Games and the sim** (M2), the schedule, standings and the calendar advancing (M3).
- **The depth chart** (F-04's editing, M3); the roster here is a view.
- **Contract actions and cap rules** (M4): signing, releases and dead money, tags, extensions, Top 51, the cap sheet. M1's contracts are real data you can read, not yet change (D-074).
- **Fog-of-war data** (σ > 0, M6), scouting, draft classes (M5).
- **Saved views** in the grid (M3, with the stats screens), user import of team sets and colleges (M11).
- **Color-blind re-tuning** of the rating colors (the pre-release audit, D-075).
- **Spike S1** (Draft Room feel) runs after M1, on M1's generated prospects; it isn't part of this milestone.

## 9. Risks and fallbacks

| Risk                                          | Fallback                                                                                          |
| --------------------------------------------- | ------------------------------------------------------------------------------------------------- |
| The generator misses its distribution targets | Tune the data (that's why targets live in files); widen tolerances only with a written reason     |
| A guardrail test rejects a team name or color | Swap it in review, as F-02 expects; record the change in F-02                                     |
| League creation over 5 s                      | The bulk path is already measured in Spike S0a; generation is pure and can be profiled on its own |
| The 2,000-row grid misses its budget          | Spike S0b passed with 2,000 × 25; fall back to fewer default columns                              |
| Name or place data licensing                  | Only public-domain U.S. government sources; verified and recorded before the files are added      |

## 10. M1 exit checklist

From [ROADMAP.md §M1](../ROADMAP.md#m1--the-league-exists) and the specs' test plans:

- [ ] Same seed → identical league (golden test). A different seed → a different, equally plausible league.
- [ ] Generating a new league takes < 5 s, with progress (Release build).
- [ ] Every attribute has a planned consumer in the attribute → resolver matrix (D-050); the enforcing test lands with the engine in M2.
- [ ] Rating distributions per position match their targets (a test), and the roster mix averages hold with every floor kept.
- [ ] Every F-02 guardrail test passes against the shipped team data.
- [ ] Every player has a real contract, every team is under the first-season cap, and cap hits match the formula.
- [ ] A blocklisted name is always re-rolled (a unit test).
- [ ] Sorting and scrolling a 2,000-player grid stays under budget.
- [ ] Every player name is a link that opens a peek sheet.
- [ ] The app wears the user team's colors in both modes, with readable text.
- [ ] `./build.ps1` is green; THIRD_PARTY_NOTICES lists every data source.
- [ ] Tag `m1-complete`, set `VersionPrefix` to `0.2.0`.

## 11. How M1 lands

On `main` (D-076): a commit per work package (or per meaningful slice of a large one; from WP9 on, a commit per story card, D-103), `./build.ps1` before every commit, and the `m1-complete` tag when §10 passes.

**The owner writes the production code** (2026-10-20), **and Claude writes the tests** (2026-10-21). For each work package:

1. **Claude writes its builder's guide** (`M1_WPn_GUIDE.md`): what to build and where, the signatures, the tests that define "done", reference values, and the gotchas from earlier milestones.
2. **Claude prepares the package's data files** (team and college JSON, blocklists, the downloaded name and place lists after approval), so the code has real inputs.
3. **You build the production code.** Claude writes the tests the guide specifies, and proves each one can fail.
4. **Ask for a review:** Claude runs `./build.ps1`, reads the diff against the guide and the specs, and reports what to fix before you commit.

**From WP9 on, story cards replace the guides** ([D-103](../DECISIONS.md#d-103-work-is-planned-as-story-cards-their-tests-come-first), 2026-11-17). Claude drafts each card from the specs; you approve it by moving it to Ready on the board (§3.1); Claude writes its failing tests and empty shells; you build until they pass; Claude proves the tests, checks the screens and updates the docs; you commit once, with the card's ID at the end of the message.

## 12. Questions for the owner (answered 2026-10-20)

1. ~~The PRNG~~ → **xoshiro256\*\*** ([D-012](../DECISIONS.md#d-012-deterministic-simulation-with-an-in-house-prng), accepted).
2. ~~The first season's year~~ → **the real-world year at creation**, 2026 today ([D-073](../DECISIONS.md#d-073-a-leagues-first-season-is-the-real-world-year-its-created-in)).
3. ~~The route change~~ → **yes**: the league home moves to `/home`, and `/league` is the League page.
4. ~~Name and place data~~ → **yes**, public-domain U.S. government lists trimmed into JSON files; each download is approved before it happens.
5. ~~M1's contracts~~ → **real contract data now, the actions in M4** ([D-074](../DECISIONS.md#d-074-contracts-are-real-from-m1-contract-actions-arrive-in-m4)).
6. ~~Saved views~~ → **M3**, with the stats screens.
7. ~~Light-mode rating colors~~ → **not now**; reviewed before any public or paid release ([D-075](../DECISIONS.md#d-075-color-blind-tuning-is-reviewed-before-a-public-release)).
