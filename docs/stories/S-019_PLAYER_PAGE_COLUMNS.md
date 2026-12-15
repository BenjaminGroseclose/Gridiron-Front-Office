# S-019 · The Player page: the ratings across, the facts in a row

> **Status:** Done · 2026-12-15
>
> **Kind:** Story · **Feature:** F-03 · **Milestone:** M1 · **Size:** S · **Needs:** S-005

## Outcome

The Player page reads like a scouting sheet. Under the band, one wide Ratings card holds the eight groups in three columns. Under it, the Measurables, Bio and Personality cards sit side by side. The owner drew it in a mockup on 2026-12-15, replacing this card's first version (offense on one side, the facts in a column on the right; see Built), which was never committed.

## Acceptance criteria

1. **The ratings across the page:** the Ratings card is first under the band and spans the page. Its eight groups are in three columns, in F-03 §4.2's order:
   - Physical, Mental, Passing;
   - Ball carrying, Receiving, Blocking;
   - Defense, Special teams.

   Each group is under its name, and each attribute is a `RatingBar` labeled with its name, 42 in all, showing the player's perceived rating. The columns wrap when the card is narrower than three 260 px columns. ([S-022](S-022_HIDE_UNUSED_GROUPS.md) #3 replaces the three columns with one, beside the facts, and opens on the groups the position counts.) → `PlayerPageTests.The_ratings_are_three_columns_of_groups_each_attribute_a_named_bar` (now S-022's `The_ratings_are_one_column_of_groups_each_attribute_a_named_bar`)
2. **The facts in a row:** under the ratings, one row (`player-facts`) of the Measurables, Bio and Personality cards, in that order, side by side from the 1,280 px minimum window up. Narrower, they wrap. ([S-022](S-022_HIDE_UNUSED_GROUPS.md) #3 stacks them beside the ratings.) → `PlayerPageTests.The_facts_are_one_row_after_the_ratings` (the order; now S-022's `The_facts_stack_beside_the_ratings`); side by side is checked in the pane.
3. **Measurables in pairs:** the card's heading has "Combine" at its right, and its list shows two measurables per row, in the enum's order: Height and Weight, 40-yard and 10-yard split, and so on. The list stays one `dl` of `dt`/`dd` pairs in that order (S-005 #5's tests). Checked in the pane.
4. **Nothing clips and nothing scrolls sideways** from 1,280 px up, in Dark and Light, on the page and in `/_gallery/player`. Checked in the pane.

## Surface

- `PlayerProfile`: no parameter changes.
- Test IDs and classes:
  - inside `ratings`, three `div.gfo-player-column`s, each holding its groups' `section[data-group]`s;
  - `player-facts`: the row, holding the `measurables`, `bio` and `personality` lists, in that order.
- A pair in `measurables` may be wrapped in a `div` (HTML allows it in a `dl`): the tests read `dt` and `dd` wherever they are.

## Notes

- **Spec:** [F-03 §8](../features/F-03_PLAYERS.md#8-ui), the Player page as built (S-005).
- **The mockup's other parts** are other cards: the groups that matter for the player's position, in full color with an average ([S-020](S-020_POSITION_GROUPS.md)), and the contract, full width under the facts ([S-006](S-006_CONTRACT_BLOCK.md)).
- **The mockup's text isn't copied** where it differs from what the page already says: its Bio reads "6th season" (the page reads "5 seasons", F-03 §4.8's accrued seasons), and its Measurables say "Arm" and "Hand" (the page uses `PlayerText`'s names). The layout is what this card takes from it.
- The columns are F-03 §4.2's order flowed 3, 3, 2: no grouping of its own, unlike the first version's two sides.

## Work

- [x] Claude, at Ready: the tests (2026-12-15)
- [x] The layout, until the tests pass (Claude built it: the owner asked, *"Complete both S-006 and S-019"*)
- [x] Claude, after: each test proven to fail on a planted bug; the page and `/_gallery/player` checked in a visible pane in Dark and Light, with several team colors, from 1,280 px up
- [x] Docs: F-03 §8, the Player page as built; S-005 #2's pointer
- [ ] You: `./build.ps1` green, then one commit: `(feat) *players* : the Player page with the ratings across and the facts in a row (S-019)`

## Built

- **Ready (2026-12-15):** the owner's mockup, and *"Rewrite S-019 to the mockup"* when asked how to replace the uncommitted first version. The ratings test became `The_ratings_are_three_columns_of_groups_each_attribute_a_named_bar`, and the facts test `The_facts_are_one_row_after_the_ratings`. The ratings test fails on the first version (it has no `.gfo-player-column`); the facts test passes on it, because the first version's facts column has the same order. A row and a column differ only in CSS, so that's the pane's.
- **Built (2026-12-15):**
  - `PlayerProfile`: under the band, the Ratings card with `.gfo-player-columns` (`auto-fit`, columns at least 260 px) holding three `div.gfo-player-column`s from one array of arrays, F-03 §4.2's order flowed 3, 3, 2. Then `.gfo-player-facts-row` (`player-facts`), a grid of `3fr 3fr 2fr`, one column under 1,200 px. Measurables is a `dl.gfo-player-pairs` of two columns, each pair a `div` holding its `dt` and `dd`, under a `FluentStack` heading with "Combine" at its right.
  - The facts' breakpoint was 1,100 px at first: the sweep found the measurables wrapping and clipping at 1,120–1,160, so it's 1,200.
- **Plants (2026-12-15):** 4, each caught:
  - Mental moved to the second column, and Special teams dropped: caught by the ratings test (the second also by `Going_from_one_player_to_another_loads_the_second`, which waits for 42 bars);
  - the facts' row before the ratings: caught by the facts test;
  - Bio's and Personality's lists traded places: caught by the facts test and by seven of S-005's tests (nine cases).
- **Screens (2026-12-15, the scratch DevHost in a visible Edge, with S-006):**
  - Players: your Chicago QB (5 seasons left), a Tampa TE, Atlanta's QB (the league's highest cap hit), a New York FB, a one-season minimum DT and a free agent, in Dark and Light at 1,440 px.
  - A sweep from 760 to 1,920 px: three rating columns and three fact cards from 1,200 px up (columns of 297 px at 1,280, 350 at 1,440 and 510 at 1,920), and no label overlapping its value. Nothing clips and nothing scrolls sideways from 840 px up. At 760 the band's name is squeezed by its chips, which is S-005's band, below the window's minimum.
  - The draft line fits on one line in Bio, or two for a long team name ("New York Shipwrights").
  - `/_gallery/player` in Dark and Light at 1,440 and 1,280 px: three columns and three fact cards in every sample, nothing clipped.
- **Checks (2026-12-15):** `./build.ps1` green, 1,140/1,140 fast tests, with S-006 (the plants' DLLs rebuilt `--no-incremental` and checked clean first).
- **The first version (2026-12-14, never committed):** the owner asked in chat for *"the Measurables, Bio, Personality all in its own column on the right. On the Left column … ratings with offensive ratings on one side and the rest (including defensive) on the other."* Claude built it: a CSS grid of `minmax(0, 1fr) 360px` under the band; in the ratings card, `data-side="offense"` (Passing, Ball carrying, Receiving, Blocking) and `data-side="other"` (the rest), at least 260 px each. Its four plants were caught and its pane check passed from 1,280 to 1,920 px, but the owner's mockup the next day replaced it before the commit.
