# S-006 · A player's contract, season by season

> **Status:** Done · 2026-12-15
>
> **Kind:** Story · **Feature:** F-12 · **Milestone:** M1 · **Size:** S · **Needs:** S-005, S-019

## Outcome

At the foot of the Player page, a full-width Contract card names the deal's seasons, then shows F-12's one-line summary and a table of this season and every season left on the deal.

## Acceptance criteria

1. **The sentence:** `ContractText.Line` reads F-12's sentence from a known contract: "3 years left · $12.4M APY · cap hit this season $14.1M · $9.0M guaranteed remaining". A deal in its last season reads "1 year left". A deal with nothing guaranteed left still ends "$0 guaranteed remaining" (owner, 2026-12-14). → `ContractTextTests`
2. **The heading** is "Contract · " and the deal's span, from the season it was signed to its last: "Contract · 2024–2027" (an en dash), or "Contract · 2026" for a one-season deal (owner, 2026-12-15: "The deal's span"). "This season on" sits at the heading's right. → `ContractTextTests`; `PlayerPageTests.The_contract_is_its_span_the_sentence_and_a_row_per_season_left`
3. **The table** has the columns Season, Base, Bonus (prorated), Guaranteed and Cap hit. Money goes through `Money.Format`, and a $0 cell shows "—" (the owner's mockup). It starts at this season: past seasons aren't shown (D-102 #3). → `ContractTextTests`; the same page test
4. **Where it sits:** a full-width card after the facts' row (S-019 #2), last on the page (the owner's mockup, 2026-12-15). → `PlayerPageTests.The_contract_comes_last_after_the_facts`
5. A free agent has no contract card. → `PlayerPageTests.A_free_agent_has_no_contract`
6. `/_gallery/player` shows the contract for a veteran, a rookie and a free agent. Nothing clips from 1,280 px up, in Dark and Light. Checked in the pane.

## Surface

- `UI/Football/ContractText.cs` (static):
  - `Line(ContractSummaryDto)`: the sentence;
  - `Heading(ContractSummaryDto)`: "Contract · 2024–2027";
  - `Rows(ContractSummaryDto)`: the table's seasons, `Seasons.TakeLast(YearsLeft)`. The read model counts `YearsLeft` from this season and orders `Seasons` by season, so the table needs no season of its own;
  - `Cell(long)`: a table cell's money, "—" for $0.
- Test ID: `contract`, on the card. Inside it, one `table` with a `thead` row of the five headings and a `tbody` row per season left. A plain `table` or `DataGrid<T>` both render one.

## Notes

- [F-12 §8](../features/F-12_CONTRACTS.md#8-ui); [D-102](../DECISIONS.md#d-102-the-roster-opens-on-your-team-and-picks-any-team-or-all-of-them-and-a-position-the-top-bar-names-your-team-the-contract-table-runs-from-this-season-every-team-name-links-to-its-page) #3. F-12 §8 listed three columns (base, bonus share, cap hit); the WP9 guide and this card add the season and the guaranteed amount.
- The [WP9 guide](../milestones/M1_WP9_GUIDE.md#2-decisions-this-guide-makes) §2 ("The contract block"), §7 (the contract-year gotcha). The guide's `Seasons.Where(s => s.Season >= current)` became `Rows` above: the same seasons, without passing the season through the page.
- The read model keeps past seasons, so showing them later only changes the table ([IDEAS.md](../IDEAS.md)).
- **The deal's type isn't shown.** On 2026-12-14 the owner chose to name it in the heading ("Contract · Rookie deal"); the next day's mockup had a plain "Contract", and asked again, the owner chose the deal's span. The type waits for M4's contract screens.
- **The contract year for this season is already pinned.** The draft's #4 asked for a test that every contracted seed-42 player has one. Two tests already do it: `PlayerQueriesTests.A_players_detail_is_as_generated_and_its_row_is_his_row_in_the_leagues_list` calls `GetPlayerAsync` (`Single(c => c.Season == current)`) for all 1,846 seed-42 players, and `LeagueGeneratorTests` reads `Single(s => s.Season == Season)` across the 20 generated leagues. No third test.
- **Seed 42 (2026-12-14):** of 1,696 contracts, 826 have 1 year left, 415 two, 264 three, 186 four and 5 five. 907 have nothing guaranteed left: all 243 Minimum deals, 320 of 478 Rookie deals and 344 of 975 Veteran deals. 114 Minimum deals have no bonus at all. 132 deals have a past season, two or more left, a bonus in each, and both a $0 and a guaranteed season left: the page test takes the first of those.
- The sentence is also the peek's line ([S-007](S-007_PLAYER_PEEK.md) #2).

## Work

- [x] Claude: the open questions (2026-12-14/15): "$0 guaranteed remaining" kept; the heading is the deal's span; full width at the foot; #4 already pinned
- [x] Claude, at Ready: the tests and the shell (2026-12-15)
- [x] `ContractText` and the card, until the tests pass (Claude built them: the owner asked, *"Complete both S-006 and S-019"*)
- [x] Claude: each test proven to fail on a planted bug; the contract in `/_gallery/player`; checked in a visible pane in Dark and Light
- [x] Docs: F-12 §8, the contract block as built; F-03 §8
- [ ] You: `./build.ps1` green, then one commit: `(feat) *players* : show a player's contract from this season on (S-006)`

## Built

- **Ready (2026-12-15):** the owner answered the open questions over two days (see Notes) and sent the mockup the card's #2 to #4 follow.
  - `ContractTextTests` (8 cases): the sentence, "1 year left" with "$0 guaranteed remaining", the heading's span and a single season, the rows from this season (a deal with a past season, and two signed this season), and the cells ($0 is "—"). All 8 fail on the shell's `NotImplementedException`.
  - `PlayerPageTests`: `The_contract_is_its_span_the_sentence_and_a_row_per_season_left` and `The_contract_comes_last_after_the_facts` fail (no `contract` card yet). `A_free_agent_has_no_contract` passes on the shell, as it must after the build too: a plant that shows a free agent a card proves it at Checking.
  - The page test computes its expectations itself (the seed's season, `Money.Format`, the span's arithmetic), not through `ContractText`, so a wrong `ContractText` fails both test classes.
- **Built (2026-12-15):**
  - `ContractText`: four static functions, each culture-free (`string.Create` with the invariant culture, money through `Money.Format`). `Rows` is `Seasons.TakeLast(YearsLeft)`.
  - `PlayerProfile`: after the facts' row, `@if (Player.Contract is { } contract)` a full-width `FluentCard` (`contract`): a `FluentStack` heading with "This season on" at its right, the sentence, then a plain `table` in a framed `div` (headings on Surface 3, money right-aligned in tabular figures, `overflow-x: auto` with `contain: inline-size`, so a narrow window scrolls the frame, not the page).
  - `/_gallery/player`: a contract for four of the five samples, seen in 2031: the mockup's deal on your player (2030 past, a dash in 2033), the widest table on the rival (five seasons at up to $38.5M), a rookie deal signed this season, and an undrafted player's minimum deal in its last season (bonus and guarantee dashes). The free agent has none.
- **Plants (2026-12-15):** 7, each caught:
  - `Rows` returning every season: `The_rows_start_at_this_season` and the page's contract test;
  - "years" for a single year: the "1 year left" test;
  - `Cell` writing "$0": the cell test and the page's contract test;
  - the span one season long: the heading test and the page's contract test;
  - the bonus and guaranteed columns traded: the page's contract test;
  - a contract card for a free agent: `A_free_agent_has_no_contract`;
  - the contract inside the facts' row: `The_contract_comes_last_after_the_facts`.
- **Screens (2026-12-15, with S-019):** six players in Dark and Light at 1,440 px (S-019's Built lists them). The card is as wide as the facts' row, below it, its sentence on one line; headings on Surface 3 are 7.7:1 (Dark) and 8.7:1 (Light), the cells 15.5:1 and 18.9:1. "Contract · 2026" for the one-season deal; Atlanta's QB is "1 year left · $49.8M APY · cap hit this season $52.2M". From 840 px up the table never scrolls; at 760–800 (DevHost only) it scrolls inside its frame, and the page doesn't.
- **Checks (2026-12-15):** `./build.ps1` green, 1,140/1,140 fast tests, with S-019.
