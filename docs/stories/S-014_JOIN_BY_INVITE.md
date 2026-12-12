# S-014 · Join a league with an invite link

> **Status:** Draft · 2026-12-12
>
> **Kind:** Story · **Feature:** F-31 · **Milestone:** Online · **Size:** M · **Needs:** S-013

## Outcome

A friend opens the link the commissioner sent, types a name, picks a free team and is that team's GM on that browser from then on. A browser without a link sees nothing of the league.

## Acceptance criteria

1. On its first start with a league, the server logs the commissioner's link once. Later starts don't. Started with `--commissioner-link`, it logs a new one, and the old one stops working.
2. `/join/<key>` with a valid key asks for a name (1 to 30 characters), binds the browser to the seat and goes on to the league. A seat that has joined before skips the name.
3. A browser without a seat gets the invite page on every league route, and the response holds no league data.
4. An unknown or replaced key shows "This link doesn't work anymore. Ask your commissioner for a new one."
5. A seat without a team lands on the team picker. Teams other seats hold are marked taken and can't be selected. Start on a team taken in the meantime shows the `TeamTaken` message and stays on the picker, where the team now shows as taken.
6. Each browser sees the league as its seat: its team in the top bar, its accent color, personality only on its own roster. Two seats side by side differ.
7. Only the key's SHA-256 is in the save, and restarting the server leaves every GM signed in.
8. The cookie is HttpOnly and SameSite=Lax, Secure when the page is served over HTTPS, and lasts a year.

## Surface

- `Routes.Join(string key)` (`/join/{key}`) and `Routes.Invite` (`/invite`).
- `Application/Seats/SeatCommands.cs`: `JoinAsync(string key, string name)` → `Result<SeatID>`. `SeatErrors.UnknownKey` and `SeatErrors.InvalidName`.
- `Application/Seats/SeatKeys.cs`: `New()` → the key and its hash; `Hash(string key)`.
- `Server/SeatViewer.cs`: the server's `IViewer`, one per connection, reading the seat from the save on every use.
- The cookie `gfo-seat`, and the argument `--commissioner-link`.
- The picker's team read model gains `IsTaken`.
- Test IDs: `join-name`, `join-submit`, `invite-message`, and `team-taken` on a taken team in the picker.

## Notes

- [F-31](../features/F-31_ONLINE_LEAGUES.md) §4 (rules 5 to 9 and 13), §8 and §10.
- **Use ASP.NET Core's cookie authentication,** which is in the framework: no package, and nothing security-sensitive written by hand. The cookie names the seat and carries its key's hash, and `SeatViewer` compares both with the save, so a removed seat or a replaced link stops on the next read.
- **The cookie keys go in the server's data folder** (`--data`). Left at their default, a restart can sign everyone out (#7).
- The picker and its summary are the existing flow ([D-099](../DECISIONS.md#d-099-new-league-ends-on-a-summary-of-the-league-and-the-team-where-start-picks-it-the-leagues-settings-join-it-later)): a joined GM without a team is today's "open league without a user team".
- One link open on two devices is the same seat on both (rule 13).
- The join page is the only one a browser without a seat can post to. It answers a wrong key the same way however it's wrong.

## Work

- [ ] Claude, at Ready: the tests and the shells (the two routes, `SeatCommands.JoinAsync`, `SeatKeys`, `SeatViewer`, `IsTaken`)
- [ ] You: the code, until the tests pass
- [ ] Claude: each test proven to fail on a planted bug (a league route that renders without a seat; a key stored unhashed); two browsers as two seats checked in a visible pane, with several team colors
- [ ] Docs: PERSISTENCE.md §5 (`KeyHash`, `HasJoined`); UI_DESIGN_SYSTEM §7 (the join and invite pages); F-01 §4 (taken teams in the picker)
- [ ] You: `./build.ps1` green, then one commit: `(feat) *online* : join a league with an invite link (S-014)`

## Built

—
