# S-005 · A player's full profile

> **Status:** Done · 2026-12-14
>
> **Kind:** Story · **Feature:** F-03 · **Milestone:** M1 · **Size:** M · **Needs:** S-003

## Outcome

`/player/{id}` shows everything F-03 generates for a player: the ratings by group, the measurables, the bio and the personality, under a band in their team's colors. The contract block is S-006.

## Acceptance criteria

1. **The band** is in the player's team colors, with the team's crest. A free agent's is neutral: a panel like the cards (Surface 1, Border strong, the normal text color), with no crest. (Corrected while checking: Surface 3 is a hair off the Ground in light mode and is the position pill's own fill.) It holds:
    - the name, as the page's `h1`;
    - under it, `PositionPill`, the jersey number ("#12") and a `TeamLink` to the team, or "Free agent";
    - at its right end, the OVR and potential chips, on a tray of the page's Ground as on the Team page.
2. **Ratings:** the eight groups in F-03 §4.2's order, each under its name. ([S-019](S-019_PLAYER_PAGE_COLUMNS.md) #1 lays them out in three columns, in this order.) Each attribute is a `RatingBar` labeled with its name, 42 in all, showing the player's perceived rating.
3. **`AttributeGroups`** (Core):
    - every attribute has a group;
    - the groups hold 6, 2, 7, 4, 4, 3, 10 and 6 attributes, in the enum's order;
    - `Of` and `Members` agree.
4. **`PlayerText`:** every attribute, group, measurable, personality trait and trait level has a name of its own, and each one throws on a value it doesn't know. (Measurables added at Ready: the page labels them.)
5. **Measurables,** in the enum's order:
    - height in feet and inches, rounded to the inch (74 is 6'2");
    - weight in pounds, rounded ("245 lb");
    - the timed drills in seconds, with two decimals ("4.52 s");
    - bench in reps ("22 reps");
    - vertical, arm and hand in inches, with one decimal ("33.5 in");
    - broad jump in feet and inches (113 is 9'5").

    Decimals follow the current culture, de-DE included.

6. **Bio:**
    - age and birth date ("27 · born Mar 4, 1999", the date as the load screen writes dates), hometown ("Austin, TX"), college, experience ("Rookie", "1 season", "4 seasons");
    - the draft as "2023 · Round 2, pick 41 · " and the drafting team as a `TeamLink` (its own text, "City Nickname"), or "Undrafted". (Corrected at Ready: the card's "Boston" is the city alone, and `TeamLink` writes the full name.)
7. **Personality:** each of the six traits with its level for your own player. Each shows "Unknown" for a rival's player, for a free agent, and before the pick.
8. **An unknown id:** `/player/99999` shows an empty state with a link to the League page.
9. **Switching players:** going from one player to another loads the second, and a stale load is dropped.
10. **No league open:** the page goes to the main menu.
11. **The gallery:** `/_gallery/player` shows the page's blocks from sample DTOs: your player, a rival's, a free agent, a rookie and an undrafted player. Checked in the pane.

## Surface

- `Core/Players/AttributeGroups.cs`: `Of(this PlayerAttribute)` and `Members(AttributeGroup)`.
- `UI/Football/PlayerText.cs`: `Text()` for `PlayerAttribute`, `AttributeGroup`, `Measurable`, `PersonalityTrait` and `TraitLevel`, and `Measurable(Measurable, double)`.
- `Routes.Player(PlayerID)`.
- `UI/Players/PlayerPage.razor`: `@page "/player/{ID:int}"`. It loads the detail and the team identities and renders `PlayerProfile`.
- `UI/Players/PlayerProfile.razor` (added at Ready, so the gallery can show the blocks from sample DTOs): `Player` (`PlayerDetailDto`), `Team` (`TeamIdentityDto?`, null for a free agent), `DraftTeam` (`TeamIdentityDto?`, null when undrafted).
- `UI/Football/TeamHero.razor`: `Team` may be null (added at Ready): no crest and no inline colors, so the band is neutral. And `SubtitleContent` (added while building): markup in the subtitle's place, for the pill, the number and the team link.
- Test IDs and classes:
    - in the band, `player-chips` (the OVR chip, then the potential chip) and `.gfo-player-number`;
    - `ratings`: each group a `section` with `data-group` (the enum's name) and its `RatingBar`s;
    - `measurables`, `bio` and `personality`: each a `dl` of `dt`/`dd` pairs;
    - `player-missing`.

## Notes

- **Spec:** [F-03 §8](../features/F-03_PLAYERS.md#8-ui) with §4.2 (the groups), §4.3 (measurables), §4.7 (personality) and §4.8 (bio).
- **Decisions:** [D-092](../DECISIONS.md#d-092-before-the-pick-an-outsider-looks-personality-shows-for-your-own-roster-roster-strength-is-the-starters-mean-ovr) #2 (whose personality shows).
- **The guide:** [WP9 guide](../milestones/M1_WP9_GUIDE.md#2-decisions-this-guide-makes) §2, the rows "The Player page", "Attribute groups" and "The team of a row".
- **Code to follow:**
    - `AttributeGroups`: §3.3 has the sketch.
    - Load pattern: S-003's.
    - Team colors: they come from `GetTeamIdentitiesAsync`, read once.
- **How it's reached:** by URL only until S-007 makes every name open a peek with "Open full profile".

## Work

- [x] Claude, at Ready: the tests and the shells
- [x] `AttributeGroups`, `PlayerText` and the page, until the tests pass (Claude built them, on the owner's "Completed")
- [x] Claude, after:
    - each test proven to fail on a planted bug;
    - `/_gallery/player`;
    - the page checked in a visible pane in Dark and Light, for your player, a rival's and a free agent.
- [x] Docs: F-03 §8, the Player page as built
- [ ] You: `./build.ps1` green, then one commit: `(feat) *players* : show a player's full profile (S-005)`

## Built

- **Ready (2026-12-14):** 48 new tests, all failing as expected: 3 in `AttributeGroupsTests` (Core), and 45 in `PlayerTextTests` and `PlayerPageTests` (UI). The page tests failed (canceled) waiting for `ratings`, and the race test because the gate was never held. Corrected at Ready, for the owner to veto:
    - the free agent's neutral band;
    - measurables named in `PlayerText`;
    - the draft team written in full by `TeamLink`;
    - "Unknown" for each trait;
    - `PlayerProfile` split from the page, so the gallery can show it;
    - `TeamHero`'s nullable `Team`, and `SubtitleContent` added while building.
- **Built:**
    - `AttributeGroups` (Core) is a switch with a throwing default.
    - `PlayerText` has a name for every attribute, group, measurable, trait and level, and `Measurable(…)` gives the units (the drills and inches in the current culture, whole numbers invariant).
    - `Routes.Player`.
    - `PlayerPage` loads the detail, then the 32 identities once, and drops a load the next id overtook.
    - `PlayerProfile` holds the band, the ratings grid (`auto-fill`, columns at least 260 px: 4 across at 1,440 px, 3 at the 1,280 px minimum window) and the three fact cards (one column under 1,100 px).
    - The empty `PlayerPage.razor.css` placeholder was removed: the profile holds the styles.
- **Plants (2026-12-14):** 32 plants, each caught by its own criterion's tests:
    - 6 band (#1);
    - 3 ratings (#2);
    - 2 `AttributeGroups` (#3);
    - 2 names (#4);
    - 5 measurables (#5);
    - 7 bio (#6);
    - 2 personality (#7);
    - 2 unknown id (#8);
    - 2 switching (#9);
    - 1 no league (#10).

    One plant, Round and pick swapped, passed at first: the test took the first player drafted by another team, a Round 1 pick whose numbers could match. The test now takes a player from round 2 or later, which catches it (no criterion changed). The DLLs were rebuilt `--no-incremental` and checked clean of every marker.

- **Screens (2026-12-14, DevHost in a visible Edge):**
    - The test cases: your Chicago QB, an undrafted Chicago QB, a Tampa TE and a free agent, in Dark and Light at 1,440 px and in Dark at 1,000 px. Then a width sweep from 760 to 1,920 px.
    - Band text contrast: Chicago 5.39:1 and Tampa 9.44:1. The free agent's band reads 15.5:1 (Dark) and 18.9:1 (Light).
    - Team links go to `/team/5` and `/team/26`, not underlined. Nothing clips, and nothing scrolls sideways from 800 px up. At 760 px, below the 1,280 px minimum window, a long name's h1 is squeezed by the chips.
    - Two fixes came out of the check:
        - A free agent's band used Fluent's Background3. GFO maps that to the Ground, so the band vanished into the page and its chips' tray (1.0:1). It's now `is-neutral`, a panel like the cards: Surface 1 and Border strong. The card's #1 was corrected to match.
        - At 240 px columns, "Pass rush (finesse)" clipped by 6 px, so the floor is now 260 px and the column gap 24 px.
    - `/_gallery/player` shows all five samples in both modes, with nothing clipped at any width.
- **Checks:** `./build.ps1` green (1,128/1,128 fast tests) on 2026-12-14. The check save, the scratch DevHost and Edge were removed afterwards, and the theme is back to Dark.
