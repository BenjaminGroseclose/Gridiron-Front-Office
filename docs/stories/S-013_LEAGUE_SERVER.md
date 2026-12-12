# S-013 · A league server serves one league to browsers

> **Status:** Draft · 2026-12-12
>
> **Kind:** Story · **Feature:** F-31 · **Milestone:** Online · **Size:** M · **Needs:** S-012

## Outcome

A new host, `GridironFrontOffice.Server`, opens one league file and serves the league's screens to any browser that reaches it. Until S-014 every browser is the commissioner.

## Acceptance criteria

1. Started with `--league <file>`, the server opens the save and serves the league shell: `/` goes to Home, or to the team picker while the commissioner has no team.
2. Started without a file, with a missing one, or with one the app can't open (damaged, from a newer app, from an older build), it logs the reason and exits with code 2 without listening.
3. Nothing on the server creates, closes, restores or deletes a league: the menu routes go to Home, their buttons aren't rendered, and `SaveManager` refuses each with `Hosted`.
4. The Settings page isn't offered, and every browser gets Dark with the viewer's team color.
5. Two browsers at once each keep their own page (navigating one doesn't move the other), and a team picked in one shows in the other's top bar without a reload.
6. Stopped with Ctrl+C or a terminate signal, the server closes the save: no `-wal` or `-shm` file is left beside it.
7. `Server` is a host in the architecture rules: it may reference what the DevHost may, and nothing references it.

## Surface

- `src/Server/GridironFrontOffice.Server.csproj` (`Microsoft.NET.Sdk.Web`, `net10.0`), `Program.cs`.
- Arguments: `--league <file>` and `--data <folder>` (logs now, the cookie keys from S-014). Exit code 2 for a league it can't serve.
- `Server/ServerPlatformServices.cs`: `Quit` and the Recycle Bin do nothing.
- `Server/Components/App.razor` and `Routes.razor`: the host page, the DevHost's without the gallery and without prerendering.
- `ShellOptions(bool AppBarIsTitleBar = false, bool Hosted = false)`.
- `SaveErrors.Hosted(string action)`.
- `tests/Server.Tests`, with a `ServerApp` fixture: the server's real composition root in a test host, over a temp folder.

## Notes

- [F-31](../features/F-31_ONLINE_LEAGUES.md) §4 (rule 12) and §8 ("The shell on the server").
- The DevHost's `Program.cs` is the model: the same registrations, `ServerPlatformServices` for `DevPlatformServices`, and the league opened before the host listens.
- The server doesn't prerender, for the DevHost's reason (CLAUDE.md, "Logging": a disposed prerender scope makes Fluent fault background tasks).
- `GameStateStore` already reloads on `UserTeamPicked` from any connection, which is what #5 needs.
- The log's event ID range and the server's data folder (`AppPaths`) are settled at Ready, with LOGGING.md.
- `Microsoft.AspNetCore.Mvc.Testing` for the fixture: check its license and that it runs on Microsoft.Testing.Platform before adding it. Without it, the fixture starts the real host on a free port.

## Work

- [ ] Claude, at Ready: the tests and the shells (the project, `Program.cs` that exits, `ServerPlatformServices`, `ShellOptions.Hosted`, `SaveErrors.Hosted`, the test project)
- [ ] You: the host, until the tests pass
- [ ] Claude: each test proven to fail on a planted bug; two browsers side by side checked in a visible pane, in Dark with several team colors
- [ ] Docs: ARCHITECTURE.md §4 (the third host); LOGGING.md (the server's log folder and IDs); CLAUDE.md (Commands: how to run the server)
- [ ] You: `./build.ps1` green, then one commit: `(feat) *server* : a league server serves one league to browsers (S-013)`

## Built

—
