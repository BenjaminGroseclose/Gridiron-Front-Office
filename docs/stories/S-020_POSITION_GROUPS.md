# S-020 · The groups that matter for a player's position

> **Status:** Done · 2026-12-15
>
> **Kind:** Story · **Feature:** F-03 · **Milestone:** M1 · **Size:** S · **Needs:** S-019

## Outcome

On the Player page, the rating groups that count toward the player's OVR are in full color, each with its average, and the others are muted and say they aren't used at his position. A GM sees at a glance which numbers matter for a QB and which are noise.

## Acceptance criteria

1. **The read model says which groups count:** `PlayerDetailDto.CountedGroups` is the set of groups with any OVR weight at the player's position (`positions.json`'s `ovrWeights`, owner 2026-12-15: "any OVR weight"). For a QB that's Physical, Mental, Passing and Ball carrying; for a kicker Physical, Mental and Special teams. → `PlayerQueriesTests.A_players_counted_groups_are_the_groups_his_positions_OVR_weighs`, every seed-42 player against his position's profile, and a QB's and a kicker's sets by name.
2. **A counted group** shows "Avg" and a `RatingChip` at its heading's right: the plain average of the group's shown ratings (each `OverallCalculator.Display(estimate)`), rounded like any rating and colored by its tier (owner 2026-12-15: "plain average"). Its bars are as S-005 drew them. → `PlayerPageTests.Counted_groups_show_their_average_and_the_rest_are_not_used_at_the_position` (a QB and a kicker)
3. **A group that doesn't count** shows "Not used at QB" (the player's position) instead of the chip, and its bars are muted: the value's chip and the marker in a neutral color, not the tier's (the number is a chip since [D-108](../DECISIONS.md#d-108-an-attribute-bars-number-is-a-tier-chip)). `RatingBar` gains `Muted`. ([S-022](S-022_HIDE_UNUSED_GROUPS.md) hides these groups until "Show all".) → the same page test; `RatingBarTests.A_muted_bar_carries_is_muted_and_keeps_its_chip`
4. The Ratings heading has "42 attributes · groups that matter for QB in full color" at its right (`ratings-note`). ([S-022](S-022_HIDE_UNUSED_GROUPS.md) replaces it with "19 of 42 attributes" and its button, and the test with its own.) → `PlayerPageTests.The_ratings_note_names_the_position`
5. `/_gallery/player` shows a QB, a kicker and a TE (five counted groups, as many as any position has). Checked in the pane, in Dark and Light: a muted value still reaches 4.5:1 on Surface 1.

## Surface

- `Application/Players/PlayerReadModels.cs`: `PlayerDetailDto` gains `IReadOnlySet<AttributeGroup> CountedGroups`, filled by `GetPlayerAsync` from the position's profile.
- `UI/Football/RatingBar.razor`: `[Parameter] public bool Muted`, which adds the class `is-muted`.
- Test ID `ratings-note` on the Ratings heading's note.
- In `ratings`, each `section[data-group]` carries `data-counted="true"` or `"false"`; a counted group's average is the `RatingChip` with `data-testid="group-average"` (every bar's number is a `.gfo-tier-chip` too, since D-108).

## Notes

- [F-03 §4.5](../features/F-03_PLAYERS.md) (OVR as a weighted sum), §8.
- **Measured (positions.json, 2026-12-15), each group's share of the OVR:** QB Passing 73%, Mental 13%, Physical 11%, Ball carrying 3%; RB Ball carrying 48%, Physical 39%, Receiving 9%, Blocking 4%; WR Receiving 53%, Physical 31%, Ball carrying 12%, Mental 4%; K and P Special teams 90%, Physical 5%, Mental 5%. Every position counts Physical and Mental, except RB (no Mental).
- **Not taken:** a 5% cutoff (it matched the mockup's QB but greyed an RB's Blocking and a WR's Mental), and a hand-picked list per position in `positions.json`.
- **Fog of war:** the average is of what the viewer sees (`PerceivedRating`), so from M6 it's an average of estimates. With σ = 0 until then, it's exact.
- AI counterpart: none. The AI reads the true ratings and the profiles directly.

## Work

- [x] You: approve this card (owner, 2026-12-15: *"Approve S-020 and build it"*)
- [x] Claude, at Ready: the tests and the shells
- [x] The read model and the page, until the tests pass (Claude builds them, on the same message)
- [x] Claude: each test proven to fail on a planted bug; the samples in `/_gallery/player`; checked in a visible pane in Dark and Light
- [x] Docs: F-03 §8, the Player page as built; the WP6 guide's `PlayerDetailDto`; UI_DESIGN_SYSTEM's `RatingBar` row
- [ ] You: `./build.ps1` green, then one commit: `(feat) *players* : the groups that matter for a player's position (S-020)`

## Built

- **The read model:** `PlayerQueries` builds each position's set once, from `positions.json`'s `ovrWeights` (`AttributeGroups.Of` of every weighted attribute, a frozen set), and `GetPlayerAsync` hands the player's position's set to `PlayerDetailDto.CountedGroups`.
- **The page:** each group's head is a `FluentStack` (class `gfo-player-group-head`, the chip's 22 px tall, so a head with "Avg" and one with "Not used at QB" line up side by side). The average is `Average(group)`: the members' `OverallCalculator.Display` values averaged into a `PerceivedRating` with σ 0, which `RatingChip` rounds and tiers. `RatingBar`'s `Muted` adds `is-muted`, which sets the chip's `--gfo-tier` to Foreground 2 and the marker to Foreground 3.
- **The gallery:** the free-agent sample is now a K (so `/_gallery/player` has a QB, a K and a TE), and each sample's check text names its counted groups.
- **A test made stronger at Checking:** `The_ratings_note_names_the_position` read the first player on your roster, a QB, so a note hard-coded to "QB" passed it. It's now a theory over a QB and a K. The criterion didn't change.

**Planted bugs** (each in a throwaway build, checked in the DLL by a marker string, then a clean `--no-incremental` rebuild):

| Plant | Caught by |
|---|---|
| A group counts only from a 0.05 weight | `A_players_counted_groups_are_the_groups_his_positions_OVR_weighs` |
| Every player gets a QB's groups | the same |
| The average is the group's best rating | `Counted_groups_show_…` (QB, K) |
| No bar is ever muted | `Counted_groups_show_…` (QB, K) |
| The note always says QB | `The_ratings_note_names_the_position` (K) |
| `RatingBar` ignores `Muted` | `A_muted_bar_carries_is_muted_and_keeps_its_chip`, `Counted_groups_show_…` (QB, K) |

A first plant that dropped the weight filter changed nothing: no weight in `positions.json` is 0 (the lowest is 0.02).

**Screens** (`/_gallery/player`, a visible Edge pane, Dark and Light at 1,280, 1,440 and 1,920 px): 40 groups, 21 muted, every muted bar `is-muted`. Contrast on the chip's own fill: muted values at least 6.11:1 (Dark) and 8.03:1 (Light), counted values and Avg chips at least 4.51:1, "Not used at …" at least 9.61:1. Every head is 22 px, nothing clips and nothing scrolls sideways. The pane showed one flaw, now fixed: a "Not used" head was 20 px against an "Avg" head's 22 px, so Passing and Blocking sat 3 px apart.

