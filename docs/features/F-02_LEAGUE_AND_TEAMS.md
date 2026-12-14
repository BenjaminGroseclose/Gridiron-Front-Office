# F-02: League Structure & Team Identity

> **Status:** Accepted (owner review 2026-10-15, [D-064](../DECISIONS.md#d-064-f-02-team-set-accepted-shared-city-labels)). Names and colors may still change if the §4.3 data tests flag them. · **Milestone:** M1 · **Owner:** Ben · **Last updated:** 2026-10-15
>
> Decisions this spec implements: [D-033](../DECISIONS.md#d-033-default-teams-32-curated-franchises-real-cities-original-nicknames) (curated teams, NFL footprint, original names), [D-035](../DECISIONS.md#d-035-fictional-colleges-teams-and-colleges-as-data-files-user-import-in-m11) (data files, M11 import), [D-014](../DECISIONS.md#d-014-fixed-32-team-league-structure-for-10) (fixed structure), [D-031](../DECISIONS.md#d-031-visual-direction-stadium-light--dark-dark-by-default) (Stadium visuals).

---

## 1. Summary

The league is 32 fictional franchises in the same metros as the real league, organized into 2 conferences of 4 divisions. Each franchise has a hand-written identity: a nickname rooted in its city, original colors, a generated SVG crest and a stadium. The goal is a league that feels like it has existed for decades, so rivalries and history mean something from the first season. Serves pillars **4 (modern and elegant)** and **5 (your league, your story)** ([ONE_PAGER.md](../ONE_PAGER.md#design-pillars)).

## 2. Goals / non-goals

**Goals (M1)**
- The default team set (Appendix A) in a JSON data file with a published schema.
- Structure: 2 conferences × 4 divisions × 4 teams, aligned by geography.
- The `TeamMark` crest component, generated from per-team parameters.
- Identity guardrails enforced by tests (§4.3).
- Team identity copied into the save at creation (a save is self-contained).
- Screens: League (all teams by conference and division), and the Team page header (hero band, crest, colors).

**Non-goals**
- User import of a custom team set (M11, F-01).
- Team editing, relocation, expansion (F-28 or later).
- Any gameplay effect from stadium roof, surface or climate (post-1.0 weather).
- "Randomize identities" ([IDEAS.md](../IDEAS.md)).

## 3. Player stories
- As the GM, I want every team to have a distinct, believable identity so the league feels real and rivalries feel earned.
- As the GM, I want to recognize a team instantly by crest and colors in grids, standings and the scorebug.
- As the GM, I want my team's colors to tint the app, readable in both light and dark themes.
- As a player who wants real teams, I want to import my own team set later (M11), without the game shipping anything real.

## 4. Rules

### 4.1 Structure

| Rule | Detail | Test |
|---|---|---|
| Fixed shape | 2 conferences × 4 divisions (East, North, South, West) × 4 teams = 32 | `The_league_is_2_conferences_of_4_divisions_of_4_teams_and_every_team_is_in_exactly_one` |
| Conference names | **Heritage Conference** and **Frontier Conference** (original; accepted for the base set. An imported set can rename conferences and divisions) | — |
| Geographic alignment | Divisions group nearby metros. Each conference spans the country. | Review |
| Two-team metros split | New York and Los Angeles each have two teams, one per conference | `Teams_sharing_a_metro_play_in_different_conferences` |
| Shared city, distinct identity | Teams that share a city label have different abbreviations, monograms and primary colors | `Teams_sharing_a_city_label_differ_in_monogram_and_primary_color` |
| Unique abbreviations | 2–3 uppercase letters, unique league-wide | `Abbreviations_are_2_or_3_capital_letters_and_unique` |
| Division rivalries | Mean the schedule only (6 division games) until storylines in M10 | — |

### 4.2 Team identity fields

| Field | Rule |
|---|---|
| `City` | A real metro label. Two-team metros **share** the label ("New York", "Los Angeles"), like the real league. Nickname and abbreviation tell them apart. |
| `Nickname` | Original, plural, classic and rooted in place (tone chosen by the owner, 2026-10-14). |
| `Abbreviation` | 2–3 letters (§4.1). |
| `Colors` | `Primary`, `Secondary`, `Accent` as hex. The UI derives on-colors and the accent tint ([VISUAL_DESIGN.md](../VISUAL_DESIGN.md)). |
| `Crest` | `Shape`, `Monogram`, `Stripe` (§4.4). |
| `Stadium` | `Name`, `Capacity`, `Roof` (Open / Dome / Retractable), `Surface` (Grass / Turf), `ClimateZone` (Cold / Temperate / Hot). Flavor only in 1.0. |

### 4.3 Guardrails (each one is a test against the data file)

| Guardrail | Detail | Test |
|---|---|---|
| No real pro football names | Every nickname is checked against a blocklist of pro football team names, past and present: NFL, AFL, AAFC, WFL, USFL (all eras), XFL (all eras), UFL (all eras), AAF, CFL, World League / NFL Europe, and arena and indoor leagues | `No_nickname_is_a_pro_football_name` |
| No same-metro major-league names | A nickname can't match a **current** NBA, MLB, NHL, MLS, WNBA or NWSL team in the same metro | `No_nickname_is_a_major_league_name_in_its_own_metro` |
| No echo of the real team's colors | Each metro lists the real NFL team's colors. A team's primary/secondary pair can't have both colors within ΔE 12 (CIEDE2000) of that pair, in either order | `No_team_echoes_the_colors_of_its_metros_NFL_team` |
| Distinct within a division | The four primaries in a division are pairwise ≥ ΔE 20 apart | `Primaries_in_a_division_are_clearly_different` |
| Readable | Text on each primary meets WCAG AA (4.5:1) in both themes, using the derived on-color | `Text_on_every_primary_is_readable` |
| Distinct crests | No two teams in a division share the same `Shape` + `Stripe` pair | `Crests_in_a_division_differ_in_shape_or_stripe` |
| No real stadium names | Stadium names are checked against a list of current and former pro stadium names | `No_stadium_is_a_real_stadium_name` |
| Sensitive names | No nickname uses Confederate, Indigenous or other cultural imagery | Review checklist |

The blocklists live in `data/blocklists/` as plain JSON lists, compiled once (team and stadium names are facts) and extended whenever a collision is found. *The draft names in Appendix A were checked by hand against the leagues above. Running the automated test may still force a swap or two.*

### 4.4 Crest system (`TeamMark`)

A small parametric SVG, so 32 crests look like one family and can be read at 16 px:

| Parameter | Values |
|---|---|
| `Shape` | Shield, Roundel, Hexagon, Diamond, Banner |
| `Monogram` | 1–3 characters, Archivo condensed 800 ([VISUAL_DESIGN.md](../VISUAL_DESIGN.md)) |
| `Stripe` | None, Bar, TwinBars, Chevron, Sash (one stripe, two stripes; the code can't use "Single" and "Double", which are .NET type names) |
| Colors | Field = Primary; stripe = Secondary, clipped to the field; a rim in the Secondary, 4 units inside the edge; monogram = Accent, outlined in the Primary (a halo), or the Primary's on-color when the Accent is below 3:1 on it ([D-094](../DECISIONS.md#d-094-the-crest-gets-a-rim-and-a-halo-and-its-monogram-falls-back-below-31-potential-grades-take-the-rating-colors-the-bar-is-a-marker)) |

- Rendered by `TeamMark` (`GridironFrontOffice.UI.Football`, M1 WP7) at the sizes used in grids (16–20 px) and cards (32–48 px), and on the Team page's hero band (64 px, decorative). The band has no ghost monogram (S-003, [VISUAL_DESIGN.md §6](../VISUAL_DESIGN.md#6-signature-elements)).
- **As built (M1 WP7):**
  - **The drawing:** `CrestGeometry` draws it in a 100 × 100 box: five fields, four stripes, and the monogram's size (52, 42 or 31 for one, two or three letters, about 82% of that in a diamond) and center. A longer monogram takes the three-letter size.
  - **The fallback:** the monogram takes `AccentColors.OnAccent(primary)` (white or `#0B0D12`, 4.5:1 on every primary) when its accent is below `TeamMark.MonogramContrast` (3.0). That is 15 of the 32 shipped teams.
  - **The rim and the halo:** without the halo, five monograms vanish into their own stripes (JAX, NYS, LAN, PHI, TPA). Without the rim, dark crests lose their edge on Dark's surfaces.
  - **Parameters:** `Team` (a `TeamIdentityDto`), `Size` (px, default 32) and `Decorative`.
  - **Markup:** each crest owns its clip path, and every SVG number is an integer, so no culture's decimal comma reaches the markup.
- **Imported logos (M11)** are rendered as `<img>` (or sanitized) and never inlined, because SVG can carry script ([D-033](../DECISIONS.md#d-033-default-teams-32-curated-franchises-real-cities-original-nicknames)).
- Replaces the placeholder crest in [VISUAL_DESIGN.md](../VISUAL_DESIGN.md).

## 5. Data model

**Data file:** `data/league/teams.json` (embedded resource), with a JSON Schema at `data/league/teams.schema.json`. The schema is **public**, because M11 import validates against it. Neither has a version number: the format only grows, and a field added later is optional ([D-077](../DECISIONS.md#d-077-data-files-carry-no-version-numbers-they-change-only-additively)).

```json
{
  "name": "Default",
  "conferences": [
    { "key": "HER", "name": "Heritage Conference",
      "divisions": [ { "key": "HER-E", "name": "East", "teams": ["NYX", "PHI", "WAS", "BAL"] } ] }
  ],
  "teams": [
    { "abbr": "NYX", "city": "New York", "nickname": "Excelsiors", "metro": "new-york",
      "colors": { "primary": "#A6192E", "secondary": "#2B2E34", "accent": "#C9CDD2" },
      "crest": { "shape": "Shield", "monogram": "NY", "stripe": "TwinBars" },
      "stadium": { "name": "Skyline Field", "capacity": 82500, "roof": "Open", "surface": "Grass", "climate": "Cold" } }
  ]
}
```

**Save tables** (copied from the data file at creation, [PERSISTENCE.md §5.2](../architecture/PERSISTENCE.md#52-league-structure)):
- `Conferences (ConferenceID, Key, Name)`, `Divisions (DivisionID, ConferenceID, Key, Name)`
- `Teams (TeamID, DivisionID, Abbreviation, City, Nickname, PrimaryColor, SecondaryColor, AccentColor, CrestShape, CrestMonogram, CrestStripe, StadiumName, StadiumCapacity, StadiumRoof, StadiumSurface, StadiumClimate)`: the stadium is part of the team, with no table of its own
- The user's team is `SaveInfo.UserTeamID`. `SaveInfo.TeamSetName` joins the save with M11's import, and `metro` stays in the data file for its tests ([D-078](../DECISIONS.md#d-078-m1-builds-for-todays-consumers-fifteen-simplifications))

**Read models:** `TeamIdentityDto` (ID, abbreviation, city, nickname, colors, crest), `TeamSummaryDto` (+ conference, division, stadium, roster strength and cap totals, record later; the [WP6 guide](../milestones/M1_WP6_GUIDE.md) §4.2), `LeagueStructureDto` (conferences → divisions → teams).

## 6. Application services

| Service | Commands | Queries | Domain events |
|---|---|---|---|
| `Leagues/CreateLeague` (M1 WP5) | Generates the league, then writes the save and the league in one command; `LeagueWriter` copies the team set into it ([D-089](../DECISIONS.md#d-089-a-league-and-its-save-are-written-in-one-command-the-cap-lives-in-a-seasons-table)) | — | None until a consumer needs one (the save's `SaveOpened` follows) |
| `Leagues/LeagueQueries` (M1 WP6) | — | `GetHeaderAsync()`, `GetStructureAsync()`, `GetTeamIdentitiesAsync()` (read each time, [D-093](../DECISIONS.md#d-093-ui-tests-read-a-real-save-a-rows-ratings-are-read-back-line-by-line-team-identities-arent-cached)), `GetTeamSummariesAsync()`, `GetTeamSummaryAsync(teamID)` | — |
| `Leagues/TeamSetLoader` (Infrastructure port `ISeedData`) | — | Loads `teams.json` with strict parsing. Tests check the shipped data; a reusable validator arrives with M11's import ([D-078](../DECISIONS.md#d-078-m1-builds-for-todays-consumers-fifteen-simplifications)) | — |

## 7. AI counterpart
None. Structure and identity are static data. (Every team, user or AI, is defined the same way.)

## 8. UI

- **League page** (`/league`): 2 conference columns × 4 division cards, each team row showing crest, city + nickname and (from M3) record. Every team name is a link to its Team page, here and everywhere else a team is named; there's no team peek ([D-102](../DECISIONS.md#d-102-the-roster-opens-on-your-team-and-picks-any-team-or-all-of-them-and-a-position-the-top-bar-names-your-team-the-contract-table-runs-from-this-season-every-team-name-links-to-its-page) #4).
  - **As built (S-002, `UI/League/LeaguePage.razor`):**
    - "League" in Display L (52 px).
    - The two conferences sit side by side in a CSS grid with a 24 px gap, and stack into one column under 1,100 px.
    - Each conference is a `FluentStack` (16 px gap): its name in condensed display type (26 px, 800), then a divider filling the rest of the line, then its four flat full-width division cards, one under another.
    - A card opens with the division name (12 px semibold, Muted, an `h3`), then its four `TeamLink`s with 24 px crests, 12 px apart.
    - One read of `GetStructureAsync`, on the thread pool.
    - Fluent's unlayered `h1`–`h6` rule sets weight Medium and beats `.gfo-display`'s 800, which sits in `@layer utilities`. So the page's scoped CSS sets the headings' weight itself.
- **Team page** (`/team/{id}`): the **hero band** in the team's own primary ([VISUAL_DESIGN.md §6](../VISUAL_DESIGN.md#6-signature-elements)), crest, city and nickname, and the stadium as a subtitle; then the team's strength, its cap ([F-12 §8](F-12_CONTRACTS.md#8-ui)), its top five cap hits and its roster.
  - **As built (S-003, `UI/Teams/TeamPage.razor`, `UI/Football/TeamHero.razor`):**
    - `TeamHero` paints any team's band from its `TeamIdentityDto`: the fill is the exact primary and the text `AccentColors.OnAccent`'s white or near-black (4.5:1 or better for all 32), both inline as `--gfo-team-fill` and `--gfo-team-on-fill`, so the stylesheet holds no hex. A rival's page is in the rival's colors, not yours.
    - The band: the crest (64 px, decorative), a kicker "Heritage Conference · East", "City Nickname" as the page's `h1` (Display L), and the stadium as "Skyline Field · 82,500 · Open air" (`Stadiums.Line`, the same in every culture). No ghost monogram. The heading isn't a link (D-102 #4).
    - The band's right end holds the roster strength as three chips, OVR, OFF and DEF, as the team picker shows them, on a tray of the page's Ground (`--colorNeutralBackground3`, Radius M) with the normal text color, so they read the same on every team's fill (the owner, 2026-12-12).
    - The cap beside its biggest contracts (the owner, 2026-12-12), each half the width: four `Stat` tiles two by two (Cap, Committed, Space and Utilization), their rows sharing the height of the flat **Top cap hits** card (position, name and cap hit of the five largest, largest first). One column under 1,100 px, the tiles then a row of four.
    - Then, across the page, the heading **Roster · 53** above a flat card listing the players (position, number, name, OVR and cap hit, in the roster's order). S-008 replaces the list with `RosterGrid`, under the same heading.
    - Two reads, the team's summary and its roster (`GetRosterAsync`), on the thread pool in `OnParametersSetAsync`: Blazor reuses the page from one team to the next, and a load the next id overtook is dropped.
    - An unknown id shows an `EmptyState`, "There's no team 99 in this league", with a link to the League page. Without an open league the page goes to the main menu.
- **New League wizard, team selection** (F-01): a grid of all 32 cards (crest, name, and from M5 the inherited situation).
- **Theme tint:** taking over a team re-tints the app through `GfoThemeService` (accent from Primary, contrast-adjusted).
- **Gallery:** `/_gallery/teams` (M1 WP7) renders all 32 crests from the shipped data, by division, at 96, 32 and 16 px and on their own color, with each team's shape, stripe and accent contrast ("→ on-color" below 3:1), in both modes. It's the manual QA view for §4.3.
- Keyboard: the League page is a grid of links in reading order, with no custom key handling needed.

## 9. Calendar and phase integration
None. Identity is fixed at creation.

## 10. Edge cases
- **Two teams in one metro:** both use the same city label, as in the real league. Anywhere a city alone would be ambiguous, the UI shows the nickname or the abbreviation: the scorebug and dense grids use abbreviations (NYX/NYS, LAC/LAN), and lists use "City Nickname". Pickers and search never show the city alone.
- **Monogram collisions in a division** (e.g., Boston and Buffalo): use a 2–3 letter monogram (`BUF`). The test only requires distinct shape + stripe, but review should also catch look-alike monograms.
- **Imported sets (M11):** must have exactly 32 teams in a 2 × 4 × 4 structure (D-014). Validation errors name the field and team. Blocklist checks are **not** applied to imported sets (the user's own content), but the schema, contrast fixes and the SVG safety rule are.

## 11. Logging
- Information: `TeamSetLoaded {Name} {TeamCount}` at league creation.
- The crest's on-color fallback logs nothing. It's a drawing rule, and it applies to 15 of the 32 shipped teams on every render, so it isn't a data error ([D-094](../DECISIONS.md#d-094-the-crest-gets-a-rim-and-a-halo-and-its-monogram-falls-back-below-31-potential-grades-take-the-rating-colors-the-bar-is-a-marker) #2).
- Event IDs: 1200–1219.

## 12. Performance
- Loading the team set: < 20 ms. Identities are read from the save each time, about a millisecond a page ([D-093](../DECISIONS.md#d-093-ui-tests-read-a-real-save-a-rows-ratings-are-read-back-line-by-line-team-identities-arent-cached) #3).
- These are targets read from the timed log, not test assertions ([D-078](../DECISIONS.md#d-078-m1-builds-for-todays-consumers-fifteen-simplifications)).
- `TeamMark` renders as inline SVG from parameters with no image requests. 32 crests on the League page render in < 16 ms.

## 13. Test plan
- **Unit (Core):** structure invariants (§4.1).
- **Data tests:** every guardrail in §4.3 runs against `teams.json`, plus the structure checks (2 × 4 × 4, unique abbreviations, colors).
- **bUnit:** `TeamMark` renders each shape and stripe, falls back to the on-color when the accent fails contrast, and exposes an accessible name ("New York Excelsiors"). As built (M1 WP7, `tests/UI.Tests/Football`):
  - `TeamMarkTests` covers all 25 shape × stripe pairs, the rim, the halo, unique clip ids, `Decorative`, `Size`, and all 32 shipped teams with exactly the 15 expected fallbacks.
  - It renders under de-DE to keep commas out of the SVG.
  - `CrestGeometryTests` checks the geometry's structure, not its path data, so the drawing can be tuned without a test edit.
- **No UI golden snapshot in M1** ([D-078](../DECISIONS.md#d-078-m1-builds-for-todays-consumers-fifteen-simplifications)): design changes keep landing, and the gallery is the visual check.
- **Autoplay:** no impact.

## 14. Open questions (for owner review)
*All resolved in the 2026-10-15 review ([D-064](../DECISIONS.md#d-064-f-02-team-set-accepted-shared-city-labels)):*
1. ~~Two-team metro labels~~ → shared "New York" and "Los Angeles", like the real league.
2. ~~Conference names~~ → Heritage and Frontier for the base set (most players are expected to import their own real-league set in M11).
3. ~~Changes to the 32~~ → none for now.

## 15. Decisions made while specifying
- [D-064](../DECISIONS.md#d-064-f-02-team-set-accepted-shared-city-labels): the default team set is accepted, with shared city labels for the two-team metros and Heritage/Frontier conference names.
- [D-094](../DECISIONS.md#d-094-the-crest-gets-a-rim-and-a-halo-and-its-monogram-falls-back-below-31-potential-grades-take-the-rating-colors-the-bar-is-a-marker) (M1 WP7): the crest's rim and halo, and the monogram's on-color below 3:1 with no warning logged.

---

## Appendix A: The default team set

This is `data/league/teams.json` in table form; the file wins if they ever disagree. Every team passes the §4.3 tests. "Avoids" names the real NFL team colors in that metro.

### Heritage Conference

| Div | Abbr | Team | Rooted in | Colors (P / S / A) | Avoids | Crest | Stadium (roof, cap.) |
|---|---|---|---|---|---|---|---|
| East | NYX | **New York Excelsiors** | "Excelsior", the state motto | Crimson `#A6192E` / Charcoal `#2B2E34` / Silver `#C9CDD2` | Royal blue + red, green | Shield · NY · TwinBars | Skyline Field (Open, 82,500) |
| East | PHI | **Philadelphia Continentals** | The Continental Congress and Army | Colonial blue `#1F3F7A` / Buff `#D8C39A` / White `#FFFFFF` | Midnight green, silver, black | Roundel · P · Bar | Founders Field (Open, 68,000) |
| East | WAS | **Washington Statesmen** | The capital | Forest `#1F5B3F` / Marble `#ECE6D6` / Bronze `#9C7A4A` | Burgundy + gold | Banner · W · Chevron | Federal Park (Open, 67,000) |
| East | BAL | **Baltimore Privateers** | The War of 1812 privateers | Cannon grey `#4C4C4D` / Rust `#C2562B` / Sailcloth `#F0E6D2` | Purple, black, gold | Diamond · B · Sash | Harborview Stadium (Open, 70,500) |
| North | CHI | **Chicago Zephyrs** | The Windy City and its famous Zephyr train | Flag blue `#2A8FC4` / Star red `#D7263D` / White `#FFFFFF` | Navy + orange | Hexagon · C · Bar | Lakefront Field (Open, 61,500) |
| North | GB | **Green Bay Voyageurs** | The French voyageurs who reached the bay | Oxblood `#7A1F1F` / Birch `#E9E0CC` / Pine `#2E4A3A` | Green + gold | Shield · GB · Chevron | Bayshore Field (Open, 78,000) |
| North | MIN | **Minneapolis Millers** | The Mill City's flour mills | Mill iron `#343A40` / Flour `#F4F1EA` / Wheat `#D98E04` | Purple + gold | Roundel · M · TwinBars | Mill City Dome (Dome, 66,800) |
| North | KC | **Kansas City Drovers** | The cattle drives and stockyards | Saddle `#6B481D` / Hide tan `#E7D7B5` / Prairie sky `#2C5F8A` | Red + gold | Banner · KC · Sash | Stockyard Stadium (Open, 76,400) |
| South | ATL | **Atlanta Railmen** | Atlanta began as Terminus, a railroad junction | Safety orange `#D9541E` / Steel `#2F3E46` / White `#F2F2F2` | Red + black | Diamond · A · Chevron | Terminus Dome (Retractable, 71,000) |
| South | CHA | **Charlotte Prospectors** | The first U.S. gold rush and the Charlotte Mint | Nugget gold `#B88A1B` / Deep pine `#1E3B2F` / Cream `#F5F0E1` | Black, process blue, silver | Shield · C · Sash | Queen City Stadium (Open, 74,800) |
| South | NSH | **Nashville Longhunters** | Tennessee's 18th-century longhunters | Hunter green `#4E6B3A` / Buckskin `#C9A36B` / Dark brown `#2B1E16` | Navy, light blue, red | Hexagon · N · TwinBars | Cumberland Field (Open, 69,000) |
| South | JAX | **Jacksonville Commodores** | The city's naval stations | Navy `#1B2A4A` / White `#E8EDF2` / Signal red `#B22234` | Teal, gold, black | Roundel · J · Bar | St. Johns Stadium (Open, 67,800) |
| West | LAC | **Los Angeles Condors** | The California condor | Sunset orange `#E07A2F` / Night `#1F2E4A` / Sand `#F4E1C1` | Royal blue + yellow (and the other LA team's powder blue + gold) | Roundel · LA · Sash | Sunset Bowl (Open, 70,000) |
| West | SF | **San Francisco Sea Lions** | The sea lions of the bay | Bay blue `#2E6F8E` / Fog `#B8C4CC` / Ink `#1B1F24` | Red + gold | Shield · SF · Bar | Bayside Stadium (Open, 68,500) |
| West | SEA | **Seattle Steelheads** | Washington's state fish | Steelhead rose `#A33B57` / Silver `#D6DEE3` / Rain slate `#23343F` | Navy, action green, wolf grey | Diamond · S · TwinBars | Sound Field (Open, 68,000) |
| West | LV | **Las Vegas Sidewinders** | The Mojave desert | Turquoise `#1F9E94` / Sand `#E3C9A0` / Charcoal `#2B2B2B` | Silver + black | Hexagon · LV · Chevron | Mojave Dome (Dome, 65,000) |

### Frontier Conference

| Div | Abbr | Team | Rooted in | Colors (P / S / A) | Avoids | Crest | Stadium (roof, cap.) |
|---|---|---|---|---|---|---|---|
| East | NYS | **New York Shipwrights** | The Brooklyn Navy Yard, near their Kings County stadium | Ship oak `#60452C` / Cream `#F3E9D7` / Black `#1A1A1A` | Green, royal blue + red, black + white | Shield · S · Bar | Kings County Field (Open, 72,000) |
| East | BOS | **Boston Ironsides** | USS *Constitution*, "Old Ironsides", berthed in Boston | Hull black `#1C1C1C` / White `#F2F2F2` / Copper `#B87333` | Navy, red, silver | Banner · B · TwinBars | Harbor Point Stadium (Open, 65,900) |
| East | BUF | **Buffalo Canalers** | The Erie Canal's western terminus | Canal green `#3B6E4F` / Towpath tan `#C9B37E` / Ink `#1D2A33` | Royal blue + red | Hexagon · BUF · Chevron | Erie Field (Open, 71,600) |
| East | PIT | **Pittsburgh Forgemen** | The steel mills | Furnace red `#B23A1E` / Iron grey `#5A5F66` / White `#EDEDED` | Black + gold (all three local teams) | Diamond · P · Sash | Confluence Field (Open, 68,400) |
| North | DET | **Detroit Motormen** | The Motor City | Gunmetal `#2F2F36` / Signal amber `#E0A100` / Chrome `#C0C7CE` | Honolulu blue + silver | Hexagon · D · TwinBars | Motor City Dome (Dome, 65,000) |
| North | CLE | **Cleveland Freighters** | The Great Lakes ore freighters | Lake blue `#2C5E7A` / Ore rust `#9E4A2F` / Off-white `#F0EDE6` | Brown + orange | Shield · C · Sash | Lakeshore Stadium (Open, 67,400) |
| North | CIN | **Cincinnati Rivermen** | The Ohio River trade | River green `#2F5D3A` / Buff `#E8D9B5` / Maroon `#7A2E2E` | Orange + black | Roundel · CIN · Bar | Queensgate Field (Open, 65,500) |
| North | IND | **Indianapolis Drivers** | The city's racing heritage | Racing red `#C1121F` / Black `#111111` / White `#FFFFFF` | Royal blue + white | Banner · I · Chevron | Crossroads Dome (Retractable, 67,000) |
| South | MIA | **Miami Tarpons** | Tarpon fishing in Biscayne Bay | Deep sea `#093B70` / Tarpon silver `#A9B8C3` / Coral `#F26B4A` | Aqua + orange | Roundel · M · Sash | Biscayne Stadium (Open, 65,300) |
| South | TPA | **Tampa Captains** | The port and Gulf shipping | Sun gold `#E1AD21` / Palm green `#1F4E3D` / White `#FFFFFF` | Red + pewter | Banner · T · Bar | Bayfront Stadium (Open, 69,200) |
| South | NO | **New Orleans Crescents** | The Crescent City | Mardi Gras purple `#642683` / Green `#2E8B57` / Gold `#E3B505` | Black + old gold | Diamond · NO · Chevron | Crescent Dome (Dome, 73,000) |
| South | HOU | **Houston Riggers** | The Gulf's offshore oil rigs | Crude black `#2A2A2A` / Flame `#E86A10` / White `#F5F5F5` | Steel blue + red (and the old Columbia blue + red) | Shield · H · TwinBars | Bayou Dome (Retractable, 72,200) |
| West | LAN | **Los Angeles Navigators** | The twin ports of Los Angeles and Long Beach | Harbor teal `#136F72` / Cream `#F7F3EA` / Deep harbor `#0B2B30` | Royal blue + yellow, powder blue + gold | Diamond · N · Bar | Harbor Gate Stadium (Open, 62,000) |
| West | PHX | **Phoenix Javelinas** | The Sonoran Desert's javelina | Copper `#B8651D` / Sand `#F0D9B5` / Charcoal `#2B2B2B` | Cardinal red, black, white | Banner · P · TwinBars | Saguaro Dome (Retractable, 63,400) |
| West | DEN | **Denver Bighorns** | The Rocky Mountain bighorn, Colorado's state animal | Mountain sky `#396EA5` / Snow `#EEF2F3` / Alpine green `#2E5E4E` | Orange + navy | Shield · D · Chevron | Summit Field (Open, 76,100) |
| West | DAL | **Dallas Marshals** | The frontier lawmen | Black `#1E1E1E` / Badge gold `#C8A04B` / Cream `#F2EFE6` | Navy, silver, royal blue | Hexagon · DAL · Sash | Trinity Dome (Retractable, 80,000) |

### Changes from the first draft (2026-10-20, M1 WP2)
The first run of the §4.3 checks changed the draft, as D-064 allows:
- **Four names** were already in pro football: Atlanta **Aviators** and New York **Kings** (Columbus Aviators and Louisville Kings, UFL 2026), Houston **Wildcatters** (indoor teams in West Texas and Lafayette) and Phoenix **Scorpions** (Florida Scorpions, indoor). They became the **Railmen**, the **Shipwrights** (`NYK` → `NYS`, monogram `K` → `S`), the **Riggers** and the **Javelinas**. Colors and crests stayed, except the Shipwrights' primary below.
- **One stadium:** Empire Field was the BC Lions' home in 2010–11, so the Excelsiors play at **Skyline Field**.
- **Eight primaries** moved, each the smallest change that passes (ΔE₀₀ is how far it moved):

| Team | Was | Now | Moved | Why |
|---|---|---|---|---|
| PHX | `#B5651D` | `#B8651D` | 0.8 | Contrast 4.48:1, under 4.5 |
| DEN | `#3C6E9F` | `#396EA5` | 0.8 | 19.5 from LAN |
| NO | `#5B2C83` | `#642683` | 2.3 | 18.0 from MIA |
| MIA | `#12355B` | `#093B70` | 3.4 | 16.9 from HOU |
| KC | `#6B4226` | `#6B481D` | 5.9 | 14.7 from GB |
| DET | `#2F3B45` | `#2F2F36` | 6.9 | 13.8 from CLE |
| BAL | `#3D4F5C` | `#4C4C4D` | 8.6 | 12.1 from PHI |
| NYS | `#8A4B32` | `#60452C` | 12.0 | 9.5 from PIT, and too close to NYX across town |

"Captains" and "Navigators" passed the blocklist. Nothing here is legal clearance; that's the M11 trademark check ([Q-22](../OPEN_QUESTIONS.md#q-22-name--trademark-check)).
