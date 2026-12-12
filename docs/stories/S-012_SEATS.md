# S-012 · A league has seats, and every screen looks through one

> **Status:** Draft · 2026-12-12
>
> **Kind:** Enabler · **Feature:** F-31 · **Milestone:** Online · **Size:** M · **Needs:** —

## Outcome

The league records who runs each team in a `Seats` table instead of the single `SaveInfo.UserTeamID`, and every read model and command takes its viewer from one port, `IViewer`. A local league has one seat, the commissioner's, and plays exactly as before. Nothing a player sees changes.

## Acceptance criteria

1. A new league has exactly one seat: the commissioner's, with no team.
2. Picking a team gives the viewer's seat that team. The header, Home, the top bar and the load screen's save card show it as they do today, and every existing test of them passes unchanged.
3. A team has at most one seat: picking a team another seat holds fails with `TeamTaken`, and nothing changes.
4. A seat that has a team can't pick another: `SeatHasTeam`.
5. The read models take their viewer from `IViewer`: with two seats on one save, each sees personality only on its own roster, and a seat without a team sees none ([D-092](../DECISIONS.md#d-092-before-the-pick-an-outsider-looks-personality-shows-for-your-own-roster-roster-strength-is-the-starters-mean-ovr)).
6. `SaveInfo.UserTeamID` is gone from the entity, the schema and the code. `InitialCreate` is regenerated, and the golden league doesn't change.
7. `LeagueQueries`, `PlayerQueries` and `LeagueCommands` are registered scoped, and the architecture and naming tests pass.

## Surface

- `Core/IDs/EntityIDs.cs`: `SeatID`.
- `Core/Leagues/Seat.cs`: `SeatID`, `TeamID` (nullable, unique), `Name`, `IsCommissioner`, `KeyHash` (`byte[]?`) and `HasJoined`. The last two are written from S-014.
- `ILeagueDb.Seats` and `ILeagueReadDb.Seats`.
- `Application/Seats/IViewer.cs`: `Task<Viewer> GetAsync(IQueryable<Seat> seats, CancellationToken ct)`, and `sealed record Viewer(SeatID? Seat, TeamID? Team, bool IsCommissioner)` with `Viewer.None`.
- `Application/Seats/LocalViewer.cs`: the commissioner's seat. `AddGfoApplication` registers it with `TryAdd`, so the server can replace it.
- `LeagueCommands.PickUserTeamAsync(TeamID)` keeps its signature and acts on the viewer's seat. The event becomes `UserTeamPicked(SeatID Seat, TeamID Team)`.
- `LeagueErrors.TeamTaken(TeamID)` and `LeagueErrors.SeatHasTeam`.
- `LeagueHeaderDto.UserTeam` keeps its name.
- Test double: `FakeViewer` (a settable seat) in the Application and UI tests.

## Notes

- [F-31](../features/F-31_ONLINE_LEAGUES.md) §4 (rules 1 to 6), §5 and §6.
- **Seats in every league, not only online ones.** The option not taken keeps `UserTeamID` for local leagues and adds seats beside it: less to change now, but every later feature would ask "whose team is this?" in two places.
- `SaveCatalog`'s raw SQL joins `SaveInfo.UserTeamID` to show the crest on a save card: it joins the commissioner's seat instead.
- The viewer is read inside the query or command it serves, from the same data: `GetAsync` takes the seats it should look in.
- Rule 4 is new behaviour: today a second pick would simply overwrite the first. If a test relies on that, strike the criterion before Ready (F-31 §14).
- **It's built right after M1's exit, before M2** ([D-106](../DECISIONS.md#d-106-the-seats-are-built-right-after-m1-and-the-league-server-after-m3)): it changes what M1's screens read, and every feature after it should be built on seats.

## Work

- [ ] Claude, at Ready: the tests and the shells (`Seat`, `IViewer`, `Viewer`, `LocalViewer`, the two errors)
- [ ] You: the code, until the tests pass
- [ ] Claude: `InitialCreate` regenerated and its diff read; each test proven to fail on a planted bug (a query that ignores `IViewer`; a pick that skips the taken check)
- [ ] Docs: PERSISTENCE.md §5 (`Seats`, and `SaveInfo` without the team); DATA_ACCESS_GUIDE.md (the viewer port); F-01 (the pick); CLAUDE.md ("Read models": the viewer comes from `IViewer`)
- [ ] You: `./build.ps1` green, then one commit: `(refactor) *league* : a league has seats, and every screen looks through one (S-012)`

## Built

—
