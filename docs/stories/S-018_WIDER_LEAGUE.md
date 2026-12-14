# S-018 · A wider league that leans good

> **Status:** Draft · 2026-12-14
>
> **Kind:** Enabler · **Feature:** F-03 · **Milestone:** M1 · **Size:** S · **Needs:** —

## Outcome

A new league opens with a wider field: contenders well above the bottom teams (about 14.6 OVR apart best to worst, where today's are 10), more good players than bad, and no team under 70. The numbers are [D-107](../DECISIONS.md#d-107-team-strength-widens-and-leans-good-the-ladder-runs-from-20-to-30-and-the-starter-spread-narrows-to-6)'s.

## Acceptance criteria

Each is measured over the shared seeds 1–20 (`GeneratedLeagues.Twenty`) unless it says otherwise.

1. `generation.json` holds `teamStrength.range` 2.5, a new required `teamStrength.center` 0.5, and the Starter tier's `spread` 6.
2. Each league's ladder is 32 strengths evenly spaced from `center − range` to `center + range` (−2.0 to +3.0), with a mean of `center`, and each seed shuffles it differently.
3. The best and worst teams' roster strength (the mean of the 25 starters, `PerceiveRoster`) are 13.5 OVR apart or more on average, and the leagues average 0.5 teams or fewer shown under 70.
4. More good than bad: rostered players shown at 80 or more outnumber those shown under 60, in every league.
5. Each position and tier's OVR matches its tier's target, at the test's unchanged tolerance (±3 on the mean, ±2 on the SD), and the 90+ count falls in its band. The targets and the band are re-set to what this league measures (D-107 #4).
6. The ladder's top quarter still fields Starters at least 3 OVR better than its bottom quarter, every league fits the cap band without warnings, and the draft order still correlates negatively with OVR.
7. Seed 42's golden league changes only in what the ladder moves (strengths, ratings, the cap trades), never in roster counts, player count or each team's place on the ladder. Its diff is read before it's approved.

## Surface

- `TeamStrengthSettings(double Range, double Center, double YoungWeight, double VeteranWeight)` (`Application/Players/PlayerData.cs`), read from `generation.json`'s `teamStrength`.
- `LeagueGenerator.TeamStrengths`: `center + range × (2(i + 0.5)/n − 1)`, shuffled as today.
- The tests that change: `LeagueShapeTests.The_ladder_is_evenly_spaced_with_mean_0_and_each_seed_shuffles_it` (mean `center`), the tier-target and 90+ tests (through the re-set targets), and new checks for #3 and #4 in `LeagueShapeTests`.

## Notes

- D-107 has the probe's table (today, the symmetric 2.5, and the chosen +0.5) and the options not taken. It replaces D-098's numbers, which [F-03](../features/F-03_PLAYERS.md) §4.4 and §9 and the tests' comments still quote: update them with this card.
- The probe ran the shipped data with only these numbers swapped, so the built league should land near its row: 14.6 apart (11.9–19.4 by seed), 13.0 teams a league at 80+, 67.5 players at 90+, Starter-tier mean 77.2, Backup SDs about 9.
- Pay is untouched (D-082 #2): contracts follow ranks within each position, so the cap band should still fit. #6 checks it.
- Every league changes, the owner's dev saves included only when made again; existing saves keep their players.

## Work

- [ ] Claude, at Ready: the tests and the shells (the `Center` field; the failing ladder, spread and good-versus-bad checks)
- [ ] You: `generation.json`, `TeamStrengthSettings` and `TeamStrengths`, until the tests pass; then the re-set targets (Claude measures them)
- [ ] Claude: each test proven to fail on a planted bug; the team picker checked in a visible pane on a new league
- [ ] Docs: F-03 §4.4 and §9; D-107's measured row as built; the tests' comments that quote D-098
- [ ] You: `./build.ps1` green, then one commit: `(feat) *generation* : a wider league that leans good (S-018)`

## Built

—
