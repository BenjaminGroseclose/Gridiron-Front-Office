# S-020 · The groups that matter for a player's position

> **Status:** Draft · 2026-12-15
>
> **Kind:** Story · **Feature:** F-03 · **Milestone:** M1 · **Size:** S · **Needs:** S-019

## Outcome

On the Player page, the rating groups that count toward the player's OVR are in full color, each with its average, and the others are muted and say they aren't used at his position. A GM sees at a glance which numbers matter for a QB and which are noise.

## Acceptance criteria

1. **The read model says which groups count:** `PlayerDetailDto.CountedGroups` is the set of groups with any OVR weight at the player's position (`positions.json`'s `ovrWeights`, owner 2026-12-15: "any OVR weight"). For a QB that's Physical, Mental, Passing and Ball carrying; for a kicker Physical, Mental and Special teams. → `PlayerQueriesTests`, every seed-42 player against his position's profile.
2. **A counted group** shows "Avg" and a `RatingChip` at its heading's right: the plain average of the group's shown ratings (each `OverallCalculator.Display(estimate)`), rounded like any rating and colored by its tier (owner 2026-12-15: "plain average"). Its bars are as S-005 drew them.
3. **A group that doesn't count** shows "Not used at QB" (the player's position) instead of the chip, and its bars are muted: the value's chip and the marker in a neutral color, not the tier's (the number is a chip since [D-108](../DECISIONS.md#d-108-an-attribute-bars-number-is-a-tier-chip)). `RatingBar` gains `Muted`.
4. The Ratings heading has "42 attributes · groups that matter for QB in full color" at its right.
5. `/_gallery/player` shows a QB, a kicker and a TE (five counted groups, as many as any position has). Checked in the pane, in Dark and Light: a muted value still reaches 4.5:1 on Surface 1.

## Surface

- `Application/Players/PlayerReadModels.cs`: `PlayerDetailDto` gains `IReadOnlySet<AttributeGroup> CountedGroups`, filled by `GetPlayerAsync` from the position's profile.
- `UI/Football/RatingBar.razor`: `[Parameter] public bool Muted`, which adds the class `is-muted`.
- In `ratings`, each `section[data-group]` carries `data-counted="true"` or `"false"`; a counted group's average is the `RatingChip` with `data-testid="group-average"` (every bar's number is a `.gfo-tier-chip` too, since D-108).

## Notes

- [F-03 §4.5](../features/F-03_PLAYERS.md) (OVR as a weighted sum), §8.
- **Measured (positions.json, 2026-12-15), each group's share of the OVR:** QB Passing 73%, Mental 13%, Physical 11%, Ball carrying 3%; RB Ball carrying 48%, Physical 39%, Receiving 9%, Blocking 4%; WR Receiving 53%, Physical 31%, Ball carrying 12%, Mental 4%; K and P Special teams 90%, Physical 5%, Mental 5%. Every position counts Physical and Mental, except RB (no Mental).
- **Not taken:** a 5% cutoff (it matched the mockup's QB but greyed an RB's Blocking and a WR's Mental), and a hand-picked list per position in `positions.json`.
- **Fog of war:** the average is of what the viewer sees (`PerceivedRating`), so from M6 it's an average of estimates. With σ = 0 until then, it's exact.
- AI counterpart: none. The AI reads the true ratings and the profiles directly.

## Work

- [ ] You: approve this card (then Ready)
- [ ] Claude, at Ready: the tests and the shells
- [ ] You: the read model and the page, until the tests pass
- [ ] Claude: each test proven to fail on a planted bug; the samples in `/_gallery/player`; checked in a visible pane in Dark and Light
- [ ] Docs: F-03 §8, the Player page as built; the WP6 guide's `PlayerDetailDto`
- [ ] You: `./build.ps1` green, then one commit: `(feat) *players* : the groups that matter for a player's position (S-020)`

## Built

—
