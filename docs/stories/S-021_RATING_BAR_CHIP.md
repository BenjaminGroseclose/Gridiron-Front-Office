# S-021 · An attribute bar's number is a tier chip

> **Status:** Done · 2026-12-15
>
> **Kind:** Story · **Feature:** F-03 · **Milestone:** M1 · **Size:** S · **Needs:** S-019

## Outcome

Every attribute bar shows its number in the same tier chip as the OVR, so the Player page's 42 ratings read like the band's chips ([D-108](../DECISIONS.md#d-108-an-attribute-bars-number-is-a-tier-chip)).

## Acceptance criteria

1. **The number is a chip:** `RatingBar`'s number is a `.gfo-tier-chip` with its tier's class, showing the shown value. The track, the marker and the meter are unchanged. → `RatingBarTests.The_number_is_a_tier_chip`
2. **The bar keeps its room:** on the Player page a bar's cell is 150 px (it was 120), so the track keeps about 107 px at the 1,280 px window. Checked in the pane.
3. **Nothing clips and nothing scrolls sideways** from 1,280 px up, in Dark and Light, on `/_gallery/player` and `/_gallery/ratings`. The chips line up in a column within each group. Checked in the pane.

## Surface

- `UI/Football/RatingBar.razor`: no parameter changes. Its `.value` span also carries `gfo-tier-chip`.
- `RatingBar.razor.css`: the `.value` rule goes, so the chip's own size, alignment and weight apply (scoped CSS would beat the global chip).

## Notes

- [D-108](../DECISIONS.md#d-108-an-attribute-bars-number-is-a-tier-chip), amending [D-094](../DECISIONS.md#d-094-the-crest-gets-a-rim-and-a-halo-and-its-monogram-falls-back-below-31-potential-grades-take-the-rating-colors-the-bar-is-a-marker) #4. VISUAL_DESIGN §6 ("Rating chip + range") and UI_DESIGN_SYSTEM §3.4 and §5.4 (`RatingBar`) change with it.
- **The preview (2026-12-15):** the chip injected on `/_gallery/player` at 1,280 px is 33 × 22 px. In the 120 px cell the track fell from 93 to 77 px; in a 150 px cell it's 107 px, and "Pass rush (finesse)" still fits.
- The chip's tint is opaque (UI_DESIGN_SYSTEM §3.4), so its text keeps 4.5:1 on any surface; `RatingTiersTests` already checks every tier's class and color exist.
- [S-020](S-020_POSITION_GROUPS.md)'s muted bars will need a muted chip.

## Work

- [x] Claude, at Ready: the test (2026-12-15)
- [x] The chip and the cell, until the test passes (Claude built it: the owner asked, *"Yes build those"*)
- [x] Claude: the test proven to fail on a planted bug; the gallery's Player and Ratings pages checked in a visible pane in Dark and Light, from 1,280 px up
- [x] Docs: VISUAL_DESIGN §6, UI_DESIGN_SYSTEM §3.4 and §5.4, F-03 §8; the Ratings gallery's check text; S-020's muted chip and its average's test ID
- [ ] You: `./build.ps1` green, then one commit: `(feat) *players* : an attribute bar's number is a tier chip (S-021, D-108)`

## Built

- **Ready (2026-12-15):** `RatingBarTests.The_number_is_a_tier_chip` (two cases, a poor 42 and a good 88). Both failed on the bare number: no `gfo-tier-chip` class.
- **Built (2026-12-15):**
  - `RatingBar`'s `.value` span carries `gfo-tier-chip` (in place of `gfo-num`: the chip has its own tabular figures). The scoped `.value` rule is gone: it would have beaten the global chip's width, alignment and weight.
  - `PlayerProfile.razor.css`: `.gfo-player-bar`'s second column is 150 px.
- **Plants (2026-12-15):** 1, caught: the chip class removed (the bare number back): both cases of `The_number_is_a_tier_chip`.
- **Screens (2026-12-15, the scratch DevHost in a visible Edge):** `/_gallery/player` (210 bars) and `/_gallery/ratings` (14) in Dark and Light at 1,280, 1,440 and 1,920 px. Every number is a chip, 33 × 22 px (31 for one digit); the track is 107 px at every width; within each group the chips line up; chip text is at least 4.63:1 (Dark) and 4.51:1 (Light); nothing clips, and nothing scrolls sideways.
- **Checks (2026-12-15):** every test project built with warnings as errors; 1,142/1,142 fast tests. `./build.ps1` wasn't run: the owner's watch DevHost (5180) was running.
