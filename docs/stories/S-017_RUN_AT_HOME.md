# S-017 · The league server runs at home

> **Status:** Draft · 2026-12-12
>
> **Kind:** Enabler · **Feature:** F-31 · **Milestone:** Online · **Size:** M · **Needs:** S-014

## Outcome

The league server runs unattended on a machine at home: it starts with the machine, friends reach it through a tunnel over HTTPS, the league is backed up every night, and its real costs are measured instead of guessed.

## Acceptance criteria

1. `dotnet publish src/Server -c Release -r linux-x64 --self-contained` gives a folder that starts on Linux and passes the smoke check: open a league, join, pick a team. The same for `win-x64`.
2. Installed as a service, the server comes back after a reboot and after its process is killed.
3. Through the tunnel, a browser outside the house joins over HTTPS: the cookie is Secure, and the connection is a WebSocket, not long polling.
4. Started with `--backups <folder>`, the server writes a snapshot of the league there once a day with `VACUUM INTO`, while GMs are connected, and keeps the last 14. A backup opens in the desktop app.
5. The server writes only inside its `--data` and `--backups` folders and beside the league file.
6. F-31 §12's four numbers are measured on the machine the league runs on and recorded, each against its budget: memory with 8 browsers, start to first page, a click's round trip through the tunnel, a roster page for 8 GMs at once.

## Surface

- `docs/architecture/LEAGUE_SERVER.md`: install, the service, the tunnel, backups and restoring one, moving the league to another machine, and the measured numbers.
- `deploy/gfo-league.service`: the systemd unit.
- The argument `--backups <folder>`.

## Notes

- [F-31](../features/F-31_ONLINE_LEAGUES.md) §12, and [D-105](../DECISIONS.md#d-105-online-leagues-come-into-scope-a-league-server-you-host-for-a-league-of-friends) #3.
- **Prove it on the PC you already have first,** with the tunnel. The machine to buy is parked in [IDEAS.md](../IDEAS.md) until this card is Ready.
- **A tunnel, not port forwarding:** the server makes an outbound connection, so the router opens nothing and the home address stays private. Cloudflare Tunnel's free plan carried WebSockets in December 2026. Check its terms and the ISP's before relying on either.
- The backup is the existing snapshot mechanism (`VACUUM INTO`, never a file copy), on a daily timer from `TimeProvider`.
- A budget that's missed is a finding, not a failure of the card: record it, and decide then whether the fix is code or hosting ([the plan](../milestones/ONLINE_LEAGUES.md) §6).
- Nothing in the server path uses WPF, but Linux is untested until #1.

## Work

- [ ] Claude, at Ready: the tests for #4 and #5 (a backup taken during writes opens; nothing is written elsewhere), and the outline of `LEAGUE_SERVER.md`
- [ ] You: `--backups`, the service unit and the machine
- [ ] Claude: the measuring script for #6 (8 browsers against the running server), and the numbers written up
- [ ] Docs: `LEAGUE_SERVER.md`; README.md (the deep-dive list); F-31 §12 (the budgets, corrected to what was measured)
- [ ] You: `./build.ps1` green, then one commit: `(chore) *server* : run the league server at home, backed up and measured (S-017)`

## Built

—
