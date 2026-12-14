# S-003 · Every team has a page

> **Status:** Done · 2026-12-14
>
> **Kind:** Story · **Feature:** F-02, F-12 · **Milestone:** M1 · **Size:** M · **Needs:** S-001

## Outcome

`/team/{id}` shows any team in its own colors: its band and stadium, how strong it is, its cap, its biggest contracts and its roster.

## Acceptance criteria

1. The band is painted in the team's own primary color, with the text color `AccentColors.OnAccent` picks for it. A rival's page is in the rival's colors, not yours.
2. The band holds the crest (64 px, decorative), "City Nickname" as the page's `h1`, and the stadium's name capacity and roof. There's no ghost monogram (the owner, 2026-12-08: "remove the water mark first letter from the Team Hero").
3. The heading isn't a link (D-102 #4).
4. The roster strength appears as three chips, OVR, OFF and DEF, as the team picker shows them.
5. There are four tiles: Cap, Committed, Space, and Utilization (committed ÷ cap, one decimal). Each equals the team's summary.
6. The top five cap hits (name, position, cap hit) are the team's five largest, in order.
7. The roster lists the team's 53 active players. A plain list is enough; S-008 replaces it with the grid.
8. `/team/99` shows an empty state, "There's no team 99 in this league", with a link to the League page.
9. Going from one team's page to another loads the second. A load that the next id overtook is dropped.
10. With no league open, the page goes to the main menu.
11. `TeamHero` renders the same under de-DE.
12. `/_gallery/team-hero` shows all 32 bands in both modes. Each band's text holds 4.5:1 or better on its fill. Checked in the pane.

## Surface

- `UI/Football/TeamHero.razor`: parameters `Team` (`TeamIdentityDto`), `Title`, `Kicker`, `Subtitle`, `HeadingID` and `ChildContent` (rendered in `.gfo-team-hero-right`, the band's right end, only when given). It writes the inline custom properties `--gfo-team-fill` and `--gfo-team-on-fill` on `.gfo-team-hero`.
- `UI/Teams/TeamPage.razor`: `@page "/team/{ID:int}"`.
- Test IDs: `roster-strength`, `cap-tiles` (one `Stat` per tile, found by its label), `top-cap-hits`, `roster`, `team-missing`.

## Notes

- [F-02 §8](../features/F-02_LEAGUE_AND_TEAMS.md#8-ui) and [F-12 §8](../features/F-12_CONTRACTS.md#8-ui) (the cap tiles); [VISUAL_DESIGN.md §6](../VISUAL_DESIGN.md#6-signature-elements) (the band; the ghost monogram is gone).
- The [WP9 guide](../milestones/M1_WP9_GUIDE.md#2-decisions-this-guide-makes) §2 rows "A team's own colors", "The Team page" and "An unknown id".
- §3.1 has two sketches: `TeamHero`'s markup, and the load pattern every page with an id follows (`OnParametersSetAsync`, `Task.Run`, drop a stale load). The load pattern settles the race behind criterion 9.
- The top five come from `GetRosterAsync`'s rows sorted by `CapHit`. No new query is needed.
- Team colors stay out of the stylesheet. It only reads the two variables, so it holds no raw hex.

## Work

- [x] Claude: the tests (written after the owner's first `TeamHero` and page, 2026-12-10)
- [x] `TeamHero` and the page, until the tests pass (the owner started them; Claude finished them on the owner's request, 2026-12-10: "Lets implement the rest of S-003")
- [x] Claude: each test proven to fail on a planted bug; `/_gallery/team-hero`; the page checked in a visible pane in Dark and Light, on your team and several rivals
- [x] Docs: F-02 §8 and F-12 §8 as built; UI_DESIGN_SYSTEM §5.4 (`TeamHero`, `TeamLink`); VISUAL_DESIGN §6 (no ghost)
- [x] You: `./build.ps1` green, then one commit (the code and the two fixes below went into bd251a6 with the online docs; the 2026-12-12 layout and this card follow in their own commit): `(feat) *teams* : give every team a page in its own colors (S-003)`. NuGet's audit failed restore on `Microsoft.Extensions.Validation` 10.0.13 (NU1903, GHSA-rqwp-67g9-2w53, pulled in by `Microsoft.AspNetCore.Components.Web` 10.0.13); `Directory.Packages.props` now pins `Microsoft.AspNetCore.Components.Web` 10.0.16, the patched release (2026-12-11): commit it apart, as `(fix) *build* : …`. The move of Close league to the nav's foot (2026-12-11) is in the same working tree: commit it apart, as `(feat) *shell* : …`

## Built

**Page (2026-12-10):**
- `TeamHero`: the route team's crest (64 px), a kicker "Heritage Conference · East" (conference and division, not in the criteria), "City Nickname" in Display L as the `h1`, and the stadium line (`Stadiums.Line`, the same in every culture). The roster strength sits at the band's right end as three chips, the picker's markup, on a tray of the page's Ground with the normal text color (the owner, 2026-12-12; checked in Dark and Light on Jacksonville and Tampa).
- Four `Stat` tiles two by two beside the **Top cap hits** card, half the width each, the tiles' rows sharing its height (the owner, 2026-12-12; one column under 1,100 px, the tiles then a row of four). Utilization is committed ÷ cap in integers, rounded half up: "91.4%" in every culture.
- Then the heading **Roster · 53** above a full-width flat card. Both lists are an `ol` of rows on a CSS grid (pill, number, name, OVR chip, cap hit) so the columns line up.
- The load follows the guide's §3.1 sketch: summary, then roster, both on the thread pool, dropped when `ID` moved on.
- The unknown id: a visually hidden `h1` "No such team" (FocusOnNavigate), the `EmptyState`, and a primary `FluentAnchorButton` to `/league`. A `FluentLink` read as plain text in the empty state.

**Two traps found:**
- A vertical `FluentStack` starts its children at their content's width: the band stopped after the chips. `HorizontalAlignment.Stretch` fills the column.
- The position pill stretched to its grid column in one list and not the other: `justify-self: start` through `::deep` on the row.

**Tests:** `TeamHeroTests` (7) and `TeamPageTests` (11), 18 in all. #9's race holds team 3's summary read behind a `TeamGate` (the reader, wrapped as `RealApp`'s `HeaderGate` is), moves to team 7, then releases it. #12's look is the pane's; its contrast is a test over the 32 shipped teams.

| # | Test |
| --- | --- |
| 1 | `The_band_is_the_teams_primary_with_the_on_color_for_it`, `A_pale_team_takes_near_black_text`, `The_band_is_the_route_teams_own_colors_not_yours` |
| 2 | `It_holds_the_decorative_crest_the_title_as_h1_and_the_subtitle`, `There_is_no_ghost_monogram`, `The_band_holds_the_crest_the_name_as_h1_and_the_stadium` |
| 3 | `The_heading_is_not_a_link` |
| 4 | `The_roster_strength_is_three_chips_OVR_OFF_DEF` |
| 5 | `The_four_cap_tiles_equal_the_teams_summary` |
| 6 | `The_top_five_cap_hits_are_the_teams_five_largest_in_order` |
| 7 | `The_roster_lists_the_teams_53_active_players` |
| 8 | `An_unknown_id_shows_the_empty_state_with_a_link_to_the_League_page` |
| 9 | `Going_from_one_team_to_another_loads_the_second`, `A_load_the_next_team_overtook_is_dropped` |
| 10 | `Without_an_open_league_it_goes_to_the_main_menu` |
| 11 | `It_renders_the_same_under_de_DE` |
| 12 | `Every_shipped_teams_text_holds_4_5_to_1_on_its_fill` |

**Each proven on a planted bug:** 17 swap builds with `CustomAfterMicrosoftCommonTargets`, the repository untouched. Every plant failed its criterion's tests:

| Plant | Tests that failed |
| --- | --- |
| The fill from the secondary color | #1 (three) |
| The on-color always white | #1 pale team, #12 |
| The crest not decorative | #2 (both) |
| The ghost monogram back | #2 (both) |
| The heading wrapped in a link to the team | #3 |
| A `double` in the band's style (`1,5` under de-DE) | #11 |
| The page's band in another color | #1 page |
| The stadium's name alone | #2 page |
| OFF showing the defense | #4 |
| Committed showing the space | #5 |
| Utilization truncated, off by a tenth | #5 |
| The top five smallest first | #6 |
| 50 of the 53 | #7, and both #9 tests |
| The empty state's link to Home | #8 |
| Loading only the first id | both #9 (`failed (canceled)`) |
| No stale-load check | #9's race |
| No redirect without a league | #10 (`failed (canceled)`) |

**Build:** the UI tests' project rebuilt `--no-incremental` after the plants. Its fast tests pass 303 of 303 (2026-12-11, after the Close league move). Architecture tests 33 of 33. `./build.ps1` wasn't run: the owner's `watch: DevHost` holds the DevHost's DLLs, and restore fails on NU1903 (Work).

**Screens (2026-12-10):**
- **Setup:** a visible Edge window over a separate DevHost build on port 5190 (the running watcher didn't know the new stylesheets), on the owner's "Start Check" save (Minneapolis Millers). The league was closed and Settings switched back to Dark afterwards.
- **Gallery:** `/_gallery/team-hero` in Dark and Light, all 32 bands, no ghost. The lowest text contrast is 4.55:1 (Phoenix Javelinas); one band (Tampa Captains) takes near-black text.
- **Team pages,** at 1,440 px, Dark and Light: your Minneapolis (#343A40, 11.51:1), rivals Jacksonville (#1B2A4A, 14.22:1), Houston (#2A2A2A, 14.35:1) and Tampa (#E1AD21, near-black text, 9.44:1). No sideways scroll. `/team/99` shows the empty state, and with no league open the page lands on the main menu.
