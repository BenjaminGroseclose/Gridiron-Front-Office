# F-31: Online Leagues

> **Status:** Draft · **Milestone:** beside the milestones: S-012 after M1, S-013 to S-017 after M3 ([D-106](../DECISIONS.md#d-106-the-seats-are-built-right-after-m1-and-the-league-server-after-m3)) · **Owner:** Ben · **Last updated:** 2026-12-12
>
> Decided in [D-105](../DECISIONS.md#d-105-online-leagues-come-into-scope-a-league-server-you-host-for-a-league-of-friends). The plan and the board are in [milestones/ONLINE_LEAGUES.md](../milestones/ONLINE_LEAGUES.md). This spec covers the **first slice** (cards S-012 to S-017): several GMs in one league, each browsing it as their own team. What several GMs do with Advance, the draft and trades is specified with those features (§2).

---

## 1. Summary

A league of friends plays the same league. One of them, the **commissioner**, runs a **league server**: a program that holds the league's `.gfo`, runs the game and serves GFO's screens to browsers. Every other GM opens an **invite link**, types a name, picks a free team and from then on sees the league through that team's eyes. Teams nobody picked are AI teams, as they are today. It serves pillar 2 (the draft with friends is the same pressure, shared) and pillar 5 (a league worth remembering has other people in it).

**The words**

| Word | Meaning |
|---|---|
| **League server** | The host program (`GridironFrontOffice.Server`) serving one league file to browsers |
| **Seat** | A GM's place in a league: a name, a team once picked, and the key of their invite link |
| **Commissioner** | The seat created with the league. It invites and removes GMs. On the desktop app, you are the commissioner |
| **Viewer** | The seat a screen or a command acts as: on the desktop the commissioner's, on the server the seat of the browser's invite |
| **Invite link** | `/join/<key>`: opening it binds a browser to a seat |

## 2. Goals / non-goals

**Goals**
- A league has seats instead of one user team, and a local league is a league with one seat: one code path.
- A league server that serves one league, on Windows or Linux.
- Joining with a link: no accounts, no passwords, no service of ours.
- Fog of war holds: a browser receives only what its seat may see.
- The commissioner can invite a GM, give a seat a new link, and remove a GM.

**Non-goals (out of this slice)**
- **Advancing together** (ready-up, a deadline, the AI for an absent GM): with F-05 in M3.
- **The draft with several GMs:** with F-18 and F-26 in M6. **Trades and offers between GMs:** with F-19 in M7.
- **Telling a GM it's their move** (a Discord webhook): with the first deadline, in M3.
- **Joining from the desktop app.** A browser is enough, and it needs nothing installed.
- **A GM's own appearance settings.** The server gives everyone Dark with their team's color.
- **More than one league per server.** A second league is a second process.
- **Leagues for strangers:** accounts, matchmaking, moderation, a service we run (D-105 #1).
- **Keeping a league's host from reading its file.** A league trusts its host.

## 3. Player stories
- As the commissioner, I want to start my league on a machine at home and send each friend a link, so that nobody installs or configures anything.
- As a GM, I want to open my link, pick a team and see my own players exactly and everyone else's as an outsider does, so that the league is fair.
- As the commissioner, I want to remove a GM who left and hand their team to the AI, so that the league carries on.

## 4. Rules and formulas

| # | Rule | Detail |
|---|---|---|
| 1 | A league is created with one seat | The commissioner's, with no team. It can't be removed |
| 2 | A team has at most one seat | Enforced by a unique index and checked in the command: `TeamTaken` |
| 3 | A seat picks its team once | From the team picker, as today. A seat with a team can't pick another: `SeatHasTeam`. To change teams, the commissioner removes the seat and invites again |
| 4 | A team without a seat is an AI team | Nothing marks it: the AI runs every team no seat holds |
| 5 | The viewer comes from `IViewer`, never from the caller | On the desktop app (and the DevHost) it's the commissioner's seat. On the server it's the seat the browser joined, read from the save on every use, so a removed seat stops at once |
| 6 | A seat without a team is an outsider | Exactly today's "before the pick" ([D-092](../DECISIONS.md#d-092-before-the-pick-an-outsider-looks-personality-shows-for-your-own-roster-roster-strength-is-the-starters-mean-ovr)) |
| 7 | A browser without a seat sees only the invite page | On every league route, and no league data is in the response |
| 8 | An invite key is 32 random bytes, URL-safe | Only its SHA-256 is stored. The link is shown once, when it's made |
| 9 | A new link replaces the old | The old link stops working, and so does every browser that joined with it |
| 10 | Removing a seat frees its team at once | The team is the AI's again, and that GM's open pages go to the invite page |
| 11 | Only the commissioner invites, renews and removes | Checked in the command from the viewer: `NotCommissioner` |
| 12 | The server opens one league and keeps it open | Nothing on the server creates, closes, restores or deletes a league. `SaveManager` refuses, not just the screens |
| 13 | One link may be open on several devices | A phone and a PC are both that seat |

From M3, every command a screen sends acts as the viewer's team, taken from `IViewer` inside Application. That rule is written into F-05's spec with its first such command.

## 5. Data model

**New table `Seats`** ([PERSISTENCE.md](../architecture/PERSISTENCE.md) conventions; typed key `SeatID`):

| Column | Type | Notes |
|---|---|---|
| `SeatID` | INTEGER, key | `AUTOINCREMENT`, as every typed ID |
| `TeamID` | INTEGER, null | Foreign key to `Teams`, **unique**. Null until the seat picks |
| `Name` | TEXT | The GM's name, 1 to 30 characters. The commissioner types it when inviting; the GM can change it when joining |
| `IsCommissioner` | INTEGER | True for exactly one seat |
| `KeyHash` | BLOB, null | SHA-256 of the invite key. Null for a seat that has no link (the commissioner's, until the server makes one) |
| `HasJoined` | INTEGER | False from the invite until the link is first used |

**Removed:** `SaveInfo.UserTeamID`. The user's team is the commissioner seat's team. `InitialCreate` is regenerated ([D-090](../DECISIONS.md#d-090-until-10-the-schema-is-one-migration-regenerated-on-each-change-a-save-from-an-older-build-is-deleted-by-hand)); league generation doesn't change, so the golden league doesn't either.

**Read models**
- `LeagueHeaderDto.UserTeam` keeps its name and now means the viewer's team.
- `SeatDto(SeatID, Name, Team, IsCommissioner, HasJoined)` for the commissioner's page, with `Team` a `TeamIdentityDto?`.
- The picker's teams gain `IsTaken`.

## 6. Application services

| Service | Commands | Queries | Domain events |
|---|---|---|---|
| `LeagueCommands` | `PickUserTeamAsync(team)`: the viewer's seat takes the team | — | `UserTeamPicked(Seat, Team)` |
| `SeatCommands` | `InviteAsync(name)` → the key; `NewLinkAsync(seat)` → the key; `RemoveAsync(seat)`; `JoinAsync(key, name)` → the seat | — | `SeatInvited`, `SeatJoined`, `SeatRemoved` |
| `SeatQueries` | — | `GetSeatsAsync()` | — |
| `IViewer` (port) | — | `GetAsync(seats, ct)` → `Viewer(Seat, Team, IsCommissioner)` | — |

`LocalViewer` (Application) answers with the commissioner's seat. `SeatViewer` (Server, one per connection) answers with the browser's seat. Because the server's viewer lives per connection, `LeagueQueries`, `PlayerQueries`, `LeagueCommands` and the seat services are registered **scoped**.

## 7. AI counterpart

A team without a seat is an AI team, so this slice adds no AI. From M3 the AI also makes an absent GM's required moves when a deadline passes, with the logic it uses for its own teams ([D-042](../DECISIONS.md#d-042-no-difficulty-presets-in-10): one code path). **Exploit risk:** a GM reading another team's exact ratings. The guard is rule 5: the viewer is never an argument a page can set, and on the server the read models are built per connection and only rendered pages leave the process.

## 8. UI

| Route | Where | What |
|---|---|---|
| `/join/{key}` | Server | Asks for the GM's name, binds the browser to the seat, then goes on to the league. A seat that has joined before skips the name |
| `/invite` | Server | "You need an invite link from your commissioner." The message for a link that no longer works: "This link doesn't work anymore. Ask your commissioner for a new one." |
| `/pick-team` | Both | The existing picker. Teams another seat holds are marked taken and can't be selected |
| `/commissioner` | Server, commissioner only | The seats: name, team or "No team yet", "Invited" until joined. **Invite** (a name, then the link once, with Copy), **New link**, **Remove** (the danger button, confirmed by naming the GM and the team). Under them, how many teams the AI runs |

- **The shell on the server** (`ShellOptions.Hosted`): no main menu, no New League, no Load, no Close league, no Settings. The menu routes go to Home.
- **A link is built from the address the commissioner is browsing,** so it's right behind a tunnel without configuration.
- **Connection lost:** a band over the page says so and reconnects. After a server restart the browser reloads the route it was on and is the same seat.
- **Appearance:** Dark, with the viewer's team color. No "Match Windows" on the server in this slice.

## 9. Calendar and phase integration

None in this slice. The league's date moves only on Advance, and Advance doesn't exist yet.

## 10. Edge cases
- **Two GMs pick the same team at once:** the second gets `TeamTaken` and stays on the picker, where the team now shows as taken.
- **A GM clears their cookies:** they need a new link from the commissioner.
- **The commissioner loses their browser:** the server, started with `--commissioner-link`, logs a new link and the old one stops working.
- **The server restarts:** every GM stays signed in (the cookie keys are kept in the server's data folder).
- **A removed GM with a page open:** the next read finds no seat, and the page goes to the invite page.
- **The league file is opened in the desktop app while the server is stopped:** it opens as the commissioner, as any league does. While the server runs, the file is the server's.
- **A save from before `Seats`:** an older development build's save, deleted by hand (D-090).

## 11. Logging

Information: the server's start (league, address, version), a seat invited, joined, renewed and removed (by seat ID and team, never the key), the server's stop. Warning: a join with an unknown key (the key's first four characters only). The commissioner's link is logged once, at first start, and it's the only place a key is written. The event ID range is taken from [LOGGING.md](../architecture/LOGGING.md) when S-013 is Ready.

## 12. Performance

Measured by [S-017](../stories/S-017_RUN_AT_HOME.md) and recorded in `LEAGUE_SERVER.md`. The budgets are first guesses until then:

| What | Budget |
|---|---|
| The server's memory with 8 browsers connected | Under 500 MB |
| Start to the first page served | Under 5 s |
| A click's round trip through the tunnel | Under 150 ms |
| A roster page for 8 GMs at once | Each within the single-user budget ([ARCHITECTURE.md §9](../ARCHITECTURE.md#9-performance-budgets)) plus 100 ms |

## 13. Test plan
- **Application (SQLite temp file):** the seat rules (§4 #1–#4, #8–#11), and the read models through two viewers on one save.
- **UI (bUnit, `RealScreenContext`):** the picker's taken teams, the commissioner's page, the hosted shell. A second viewer is a `FakeViewer` over the same save.
- **Server (`tests/Server.Tests`, the server's real composition root in a test host):** start and refuse, join and the cookie, the invite page on every league route, the restart.
- **Checked in the pane:** two browsers side by side as two seats; the reconnect band with the server stopped.
- **Measured:** §12, on the machine the league runs on.

## 14. Open questions
- **A "With several GMs" section in each later spec** is proposed, not yet accepted ([D-106](../DECISIONS.md#d-106-the-seats-are-built-right-after-m1-and-the-league-server-after-m3) #3).
- **Rule 3, one pick per seat:** today nothing stops a second pick, because a league with a team never returns to the picker. If a test relies on picking twice, the rule is struck at S-012's Ready.

## 15. Decisions made while specifying
- [D-105](../DECISIONS.md#d-105-online-leagues-come-into-scope-a-league-server-you-host-for-a-league-of-friends): online leagues, a hosted league server, at home first.
- [D-106](../DECISIONS.md#d-106-the-seats-are-built-right-after-m1-and-the-league-server-after-m3): the seats right after M1, the league server after M3.
- Proposed with the cards, yours to approve at each card's Ready: seats replace `UserTeamID` in every league, not only online ones (S-012); a GM picks their own team from the picker (S-014); the browser is the only client (this spec, §2).
