# S-016 · A dropped connection comes back

> **Status:** Draft · 2026-12-12
>
> **Kind:** Story · **Feature:** F-31 · **Milestone:** Online · **Size:** S · **Needs:** S-013

## Outcome

When a GM's connection to the league server drops, the page says so in GFO's own look, reconnects by itself and carries on. After a server restart the browser comes back to the page it was on.

## Acceptance criteria

1. While the connection is down, a band over the page says "Reconnecting to the league…". The page under it can't be clicked. Checked in the pane, in Dark and Light.
2. When the connection returns in time, the band goes and the page carries on where it was, with what was typed still there.
3. When the server was restarted in between, the browser reloads the route it was on by itself, and it's the same seat (from S-014).
4. When every retry fails, the band says "Can't reach the league." with a Try again button that reloads the page.
5. The band follows the reduced-motion setting, and its text meets contrast in both modes.

## Surface

- `Server/Components/ReconnectBand.razor`, with its scoped stylesheet and a small script module.
- Test IDs: `reconnect-band` and `reconnect-retry`.
- The server's `App.razor` renders the band in place of Blazor's default reconnect dialog.

## Notes

- [F-31](../features/F-31_ONLINE_LEAGUES.md) §8 ("Connection lost").
- The connection will drop in normal use: the tunnel restarts now and then, and phones sleep. That makes this part of the first slice, not polish.
- Start from the reconnect component the .NET Blazor template ships, and check what .NET 10's looks like before writing one.
- #1 to #4 are checked in the pane by stopping and starting the server. A test holds what it can: the band's markup, its two states, and the retry button's reload.

## Work

- [ ] Claude, at Ready: the tests and the shell (`ReconnectBand`)
- [ ] You: the band, until the tests pass
- [ ] Claude: the four states checked in a visible pane by stopping and restarting the server, in Dark and Light with several team colors ([VISUAL_DESIGN.md §10](../VISUAL_DESIGN.md#10-qa-checklist-for-every-new-screen))
- [ ] Docs: UI_DESIGN_SYSTEM §7 (the reconnect band)
- [ ] You: `./build.ps1` green, then one commit: `(feat) *server* : a dropped connection comes back (S-016)`

## Built

—
