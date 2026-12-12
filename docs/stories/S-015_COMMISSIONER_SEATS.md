# S-015 · The commissioner invites and removes GMs

> **Status:** Draft · 2026-12-12
>
> **Kind:** Story · **Feature:** F-31 · **Milestone:** Online · **Size:** M · **Needs:** S-014

## Outcome

The commissioner has a page in the league that lists its GMs. From it they invite a friend, give a GM a new link, and remove a GM, whose team goes back to the AI.

## Acceptance criteria

1. `/commissioner` lists the seats: each GM's name, their team or "No team yet", and "Invited" until their link is first used. Under them is how many teams the AI runs.
2. Invite takes a name, creates a seat and shows its link once, with a Copy button. The link starts with the address the commissioner is browsing.
3. New link on a seat replaces its link: the old one stops working, and every browser that joined with it goes to the invite page.
4. Remove is the danger button, confirmed by a dialog that names the GM and the team. It deletes the seat: the team is the AI's again, and that GM's open pages go to the invite page at once.
5. The commissioner's own seat has no Remove.
6. Only the commissioner gets the nav entry and the page: another GM who opens `/commissioner` lands on Home, and the three commands refuse them with `NotCommissioner`.
7. An open commissioner's page and an open picker update when a seat is invited, joins, picks or is removed, without a reload.

## Surface

- `Routes.Commissioner` (`/commissioner`), and `UI/Seats/CommissionerPage.razor`.
- `Application/Seats/SeatQueries.cs`: `GetSeatsAsync()` → `IReadOnlyList<SeatDto>`, with `SeatDto(SeatID SeatID, string Name, TeamIdentityDto? Team, bool IsCommissioner, bool HasJoined)`.
- `SeatCommands`: `InviteAsync(string name)` → `Result<string>` (the key), `NewLinkAsync(SeatID)` → `Result<string>`, `RemoveAsync(SeatID)` → `Result<Unit>`.
- Events: `SeatInvited(SeatID)`, `SeatJoined(SeatID)` (raised by S-014's join), `SeatRemoved(SeatID, TeamID?)`.
- `SeatErrors.NotCommissioner` and `SeatErrors.CommissionerStays`.
- Test IDs: `seat-row`, `seat-invite`, `seat-link`, `seat-new-link`, `seat-remove`, `ai-teams`.

## Notes

- [F-31](../features/F-31_ONLINE_LEAGUES.md) §4 (rules 8 to 11) and §8.
- The link is shown once because only its hash is kept. A GM who lost theirs gets a new one (#3).
- Remove is `<FluentButton Appearance="ButtonAppearance.Primary" Class="gfo-danger">`, and the dialog is `IGfoDialogs` (UI_DESIGN_SYSTEM §5.1).
- The page is offered only where the shell is hosted (`ShellOptions.Hosted`): a local league has one seat and nobody to invite.
- A removed GM's pages leave because `SeatViewer` finds no seat on the next read. `SeatRemoved` is what triggers that read at once (#4).

## Work

- [ ] Claude, at Ready: the tests and the shells (the route and page, `SeatQueries`, the three commands, the events and errors)
- [ ] You: the page and the commands, until the tests pass
- [ ] Claude: each test proven to fail on a planted bug (a command that skips the commissioner check; a remove that leaves the team taken); the page checked in a visible pane in Dark and Light with several team colors ([VISUAL_DESIGN.md §10](../VISUAL_DESIGN.md#10-qa-checklist-for-every-new-screen)); the gallery, if the page gains a component of its own
- [ ] Docs: UI_DESIGN_SYSTEM §7 (the commissioner's page and its nav entry)
- [ ] You: `./build.ps1` green, then one commit: `(feat) *online* : the commissioner invites and removes GMs (S-015)`

## Built

—
