# S-022 · Hide the groups a player's position doesn't use

> **Status:** Done · 2026-12-15
>
> **Kind:** Story · **Feature:** F-03 · **Milestone:** M1 · **Size:** S · **Needs:** S-020

## Outcome

The Player page's Ratings card opens with only the groups that count at the player's position, one column of them beside the facts, so the groups that matter and the player's facts sit side by side. A button shows the rest, muted as S-020 drew them, and hides them again.

## Acceptance criteria

1. **Hidden by default:** the Ratings card renders only the counted groups (`PlayerDetailDto.CountedGroups`, S-020), in F-03 §4.2's order. The others aren't in the page (owner 2026-12-15: *"unused attributes should be hidden by default"*). → `PlayerPageTests.Only_the_counted_groups_show_until_show_all` (a QB and a kicker)
2. **The count and the button:** S-020's note is replaced by "19 of 42 attributes" (the attributes shown, of all 42) and an outline button (owner: *"X of 42 Attributes {{Show / Hide button}}"*, then *"Make the Show all button an outline button"*). The button reads "Show all" while groups are hidden. Pressed, every group shows (the others muted, with "Not used at QB", as S-020 #3 drew them), the count reads "42 of 42 attributes" and the button "Hide unused". Pressed again, they hide. → the same test
3. **Ratings beside the facts** (owner: *"Make the rating section a single column"*, then "Ratings beside the facts"): under the band, one row (`gfo-player-body`) of two columns. On the left, the Ratings card, its shown groups in one column in F-03 §4.2's order. On the right, the Measurables, Bio and Personality cards stacked (`player-facts`), in that order. The contract stays full width at the foot. → `PlayerPageTests.The_ratings_are_one_column_of_groups_each_attribute_a_named_bar` and `The_facts_stack_beside_the_ratings`; side by side is checked in the pane
4. Checked in the pane, in Dark and Light at 1,280 and 1,920 px: the button sits on the heading's line beside the count, the two columns sit side by side, the measurables' pairs don't wrap, and nothing clips or scrolls sideways; `/_gallery/player` shows it for a QB, a kicker and a TE.

## Surface

- Test IDs `ratings-count` (replaces S-020's `ratings-note`) and `ratings-toggle` (the button).
- Inside `ratings`, the groups' `section[data-group]`s with `data-counted`, in order, with no column wrappers (S-019's `div.gfo-player-column`s go).
- `div.gfo-player-body` holds the Ratings card and `player-facts`, side by side.

## Notes

- Changes [S-020](S-020_POSITION_GROUPS.md) #3 (the other groups show only on demand) and #4 (the note), and [S-019](S-019_PLAYER_PAGE_COLUMNS.md) #1 and #2 (the ratings' three columns and the facts' row become the two columns of #3). Their tests change with them: S-019's become #3's, S-020's page test presses "Show all" first, and `The_ratings_note_names_the_position` becomes this card's count.
- **Not taken:** three columns balanced by attribute count (built first, `RatingColumns`, then dropped for #3: one column has nothing to balance); hiding with CSS, which would keep the hidden bars in the page; and the groups in one column across the whole page, whose tracks would run about 1,000 px.
- The choice lasts while the page is open and isn't saved: a new visit opens hidden. Blazor reuses the page from one player to the next, so a GM who pressed "Show all" keeps it while paging through players.
- Fog of war: nothing changes, the count is of groups, not ratings.
- AI counterpart: none.

## Work

- [x] You: the request (owner, 2026-12-15: *"On the player page, unused attributes should be hidden by default. This should allow more room and flex based off how many attributes are shown"*)
- [x] Owner, 2026-12-15: *"Make the Show all button an outline button"* and *"Make the rating section a single column"*, as ratings beside the facts
- [x] Claude: this card, the tests, then the code until they pass (as S-020 was built)
- [x] Claude: each test proven to fail on a planted bug; the gallery; checked in a visible pane in Dark and Light
- [x] Docs: F-03 §8, the Player page as built; S-019's and S-020's pointers here
- [ ] You: `./build.ps1` green, then one commit: `(feat) *players* : hide the groups a player's position doesn't use (S-022)`

## Built

- **The page:** `PlayerProfile` keeps `_showAll` and renders the shown groups straight into `ratings`. `div.gfo-player-body` is a grid of `3fr 2fr` (`align-items: start`), one column under 1,200 px; `.gfo-player-side` stacks the three fact cards. The heading's right is a `FluentStack` of the count (muted Size 200) and an Outline, Small `FluentButton`.
- **Built first, then dropped:** three columns balanced by attribute count (`RatingColumns.Split`, with its tests and planted bugs). The owner then asked for one column beside the facts, which left nothing to balance, so it and its tests were removed.
- **Tests changed with the card:** S-019's ratings and facts tests became `The_ratings_are_one_column_of_groups_each_attribute_a_named_bar` and `The_facts_stack_beside_the_ratings`; S-020's page test presses "Show all" first; S-020's note test is gone (its #4 is now this card's #2); S-005's "one player to another" test counts the second player's counted bars, not 42.
- **The gallery:** the check texts for the QB and the K describe the layout, the count and the button.

**Planted bugs** (each in a throwaway build in a scratch artifacts folder, apart from the repository's `obj`, which a running `dotnet watch` shares; checked in the DLL by a marker string):

| Plant | Caught by |
|---|---|
| The card opens with every group | `Only_the_counted_groups_show_until_show_all`, the one-column test, S-020's and S-005's |
| The facts sit below the ratings, outside the body | `The_facts_stack_beside_the_ratings` |
| The counted groups in reverse order | `Only_the_counted_groups_show_until_show_all` (QB, K) |
| The count is always of all 42 | the same |
| The button always reads "Show all" | the same |
| Each group wrapped in a column `div` | `The_ratings_are_one_column_of_groups_each_attribute_a_named_bar` |

**Screens** (`/_gallery/player`, a visible Edge pane, Dark and Light at 1,280 and 1,920 px, before and after "Show all"): the columns are 716 / 477 px at 1,280 and 1,100 / 733 at 1,920, side by side. With groups hidden the ratings card is 590 px (K) to 826 px (TE) against the facts' 728, and 1,614 px with all eight. The measurables keep two to a row, the heading, the count and the button share one center line, nothing clips and nothing scrolls sideways. The bar's cell stays 150 px (D-108), so at 1,920 a name sits about 900 px from its bar.
