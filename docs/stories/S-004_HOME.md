# S-004 · Home shows your team

> **Status:** Done · 2026-12-14
>
> **Kind:** Story · **Feature:** F-02 · **Milestone:** M1 · **Size:** S · **Needs:** S-003

## Outcome

Home becomes a small dashboard for your team: its band, where the season stands, your best players and your cap space. It's the stub that M3 turns into the real dashboard.

## Acceptance criteria

1. Your team's band (`TeamHero`), in your team's colors, with your conference and division as its kicker ("Heritage Conference · East"), as on the Team page. Its heading, "City Nickname", is a link to your Team page. (Added after Checking, the owner, 2026-12-14: *"it should link to your team"*, and the league's name as the kicker goes: *"No need to keep the league's name"*.)
2. The line "2026 · Training Camp · Jul 28, 2026", with "No games played yet" under it. The date is in the current culture, as the load screen writes dates (`MMM d, yyyy`). (Corrected at Ready: training camp opens on the fourth Tuesday of July, `LeagueCalendar.TrainingCampOpens`, which in 2026 is Jul 28, not Aug 1.)
3. Your five best players by OVR, each with their name, `PositionPill` and `RatingChip`. The specialists (K, P and LS, special teams by `PositionSides.Side`) are left out. (Added after Checking, the owner, 2026-12-14: *"leave those players out"*. A long snapper was Chicago's third best.)
4. A Space tile with Committed beside it, both equal to your team's summary.
5. S-001's redirects still hold: no league goes to the main menu, and no team goes to the picker. A league with a team stays home. (S-001's check of the old content, the league's name and "Your league will live here", goes: this card replaces that content.)

## Surface

- `UI/Home/HomePage.razor` (`/home`, from S-001).
- `UI/Football/TeamHero.razor`: a new parameter `LinkTitle` (`bool`, default false). When set, the `h1` holds a `TeamLink` to the team's page instead of plain text. The Team page leaves it off (S-003 #3).
- Test IDs:
  - `season-line`: the season line and "No games played yet".
  - `top-players`: one `li` per player, holding the name, a `PositionPill` and a `RatingChip`.
  - `cap-space`: one `Stat` labelled Space, with Committed and its amount named beside it (a second line or the tile's detail, either reads).

## Notes

- The [WP9 guide](../milestones/M1_WP9_GUIDE.md#2-decisions-this-guide-makes) §2 ("Home", "The shell follows the store; pages don't").
- Home reads the header and your roster itself, on the thread pool. It doesn't wait on `GameStateStore`, which lags the pick.
- It reuses S-003's parts, so it costs little.
- The names become `PlayerLink`s with S-007.

## Work

- [x] Claude, at Ready: the tests (2026-12-12)
- [x] The page, until the tests pass: written by Claude on the owner's request (2026-12-12: "implement the page"). 9 of 9 pass, and all 309 fast UI tests. Looked at in Dark and Light on Minneapolis. It stays Ready until S-003 is committed (one card in Building or Checking at a time); Checking then proves the tests on planted bugs and writes UI_DESIGN_SYSTEM §7
- [x] Claude: each test proven to fail on a planted bug; the page checked in a visible pane in Dark and Light with several team colors (2026-12-13, done while S-003 still reads Checking: its code went into bd251a6, but its card, its 2026-12-12 layout and the board weren't committed)
- [x] Docs: UI_DESIGN_SYSTEM §7 (what Home holds in M1)
- [x] The owner's answers after Checking (2026-12-14): the heading links to your Team page, the kicker is your conference and division, and the specialists are left out. Criteria #1 and #3 changed first, then four tests (failing), then `TeamHero.LinkTitle` and the page, each test proven on a plant and the band checked in the pane
- [ ] You: `./build.ps1` green, then one commit: `(feat) *home* : show your team, the season and your best players on home (S-004)`

## Built

**Ready (2026-12-12):** the tests are `HomePageTests`, on a real seed-42 save, reading every expected value from `LeagueQueries` and `PlayerQueries`. No new surface: the page is S-001's `/home`.

| # | Test |
| --- | --- |
| 1 | `The_band_is_your_teams_in_its_colors` (team 5, white text; team 26, near-black), `The_kicker_is_your_conference_and_division`, `The_heading_is_a_link_to_your_team_page` (teams 5 and 26; added 2026-12-14) |
| 2 | `The_season_line_says_the_season_the_phase_and_the_date` (en-US), `The_date_is_in_the_current_culture` (de-DE: the month in German, and the season never written "2.026") |
| 3 | `Your_five_best_players_by_OVR_with_their_position_and_rating` (the roster sorted by `Overall.Estimate`, the shown number through `OverallCalculator.Display`), `The_specialists_are_left_out` (added 2026-12-14: the first seed-42 team with a K, P or LS among its five highest, which is a kicker) |
| 4 | `The_space_tile_and_committed_beside_it_equal_your_summary` |
| 5 | `With_a_team_it_stays_home`, `A_league_without_a_team_goes_to_the_picker`, `Without_an_open_league_it_goes_to_the_main_menu` |

6 of 9 fail, each `failed (canceled)` after the 10 s wait for `top-players`, which Home doesn't have yet. The three redirect tests pass: S-001 built them.

**Page (2026-12-12, changed 2026-12-14):** `TeamHero` with "Conference · Division" as its kicker (the league's name until 2026-12-14), its title a `TeamLink` to your Team page (`LinkTitle`), and the stadium line. Under it two equal columns (one under 1,100 px): the season card with the Space `Stat` under it ("$274.4M committed of $300.0M" as its detail), and **Your best players**, a row each of `PositionPill`, name and `RatingChip`. K, P and LS are left out (`PositionSides.Side`), and a tie in OVR keeps the roster's order. The link keeps the band's text color, underlined on hover (`TeamLink`'s own style).

**Each proven on a planted bug (2026-12-13):** 13 swap builds with `CustomAfterMicrosoftCommonTargets` (a copy of `HomePage.razor` as a `RazorComponent`), the repository untouched, each plant confirmed in the built DLL. Every plant failed its criterion's tests, and only those:

| Plant | Tests that failed |
| --- | --- |
| The band in the secondary color | #1 (both teams) |
| The season as a number ("2,026") | #2 (both) |
| The date always in English | #2 de-DE |
| "No games played yet" missing | #2 en-US |
| The worst five, not the best | #3 |
| The roster's first five, not by OVR | #3 |
| Four players | #3 |
| No position pill | #3 |
| The Space tile showing Committed | #4 |
| Committed not named beside the tile | #4 |
| No redirect without a league | #5 main menu |
| No redirect without a team | #5 picker (`failed (canceled)`) |
| Leaving home with a team | #5 stays home |
| The league's name as the kicker (2026-12-14) | #1 kicker |
| The heading not a link (2026-12-14) | #1 link (both teams) |
| The specialists back in (2026-12-14) | #3 specialists |

**Build:** UI.Tests rebuilt `--no-incremental` after the plants: 309 of 309 fast tests pass. Then `./build.ps1`: all gates passed, 1,076 of 1,076 fast tests (2026-12-13, on the whole working tree, S-003's layout and D-106 #3's docs included). After the 2026-12-14 changes: every test project built with warnings as errors, 1,080 of 1,080 fast tests (313 in UI.Tests). `./build.ps1` itself wasn't rerun: the owner's DevHost held its DLLs.

**Screens (2026-12-13):** a visible Edge window over a separate DevHost build on port 5190, on three check copies of "Start Check" with another team picked (deleted afterwards; Settings back to Dark). Chicago (#2A8FC4, near-black text, 5.39:1), Tampa (#E1AD21, 9.44:1) and Atlanta (#D9541E, 4.85:1), each in Dark and Light at 1,440 px, and Atlanta at 1,000 px (one column). No clipped names or pills, no sideways scroll, and the date reads "Jul 28, 2026". **2026-12-14:** Chicago in Dark and Tampa in Light again: the heading links to `/team/5` and `/team/26`, not underlined at rest, at the band's own contrast (5.39:1 and 9.44:1); the kickers read "Heritage Conference · North" and "Frontier Conference · South"; Chicago's long snapper (88) is gone from its best five.
