# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project status

Gridiron Front Office (GFO) is a single-player pro football GM simulation for Windows desktop. It was **restarted from scratch on 2026-10-13. Ignore all git history before that.** **M0 is complete** (tagged `m0-complete`, 2026-10-20; `docs/milestones/M0_FOUNDATIONS.md` records what was built). **M1 · The League Exists is in progress** (`docs/milestones/M1_THE_LEAGUE.md`: WP1–WP8 are done; the rest of M1 is story cards S-001 to S-011 on the plan's board, §3.1, D-103). **Online leagues are in scope** (D-105): a league server that one of a league of friends hosts, specified in `docs/features/F-31_ONLINE_LEAGUES.md`, with its own board beside the milestones (`docs/milestones/ONLINE_LEAGUES.md`: cards S-012 to S-017, all Draft). S-012 (seats) is built right after M1's exit, and S-013 to S-017 (the server) after M3 (D-106). Nothing in the code is online yet. Design changes from the Claude Design review land throughout development. `docs/` is the source of truth. Start with `docs/README.md` (reading order), `docs/DECISIONS.md` (what's Accepted vs. Proposed) and `docs/ROADMAP.md` (the current milestone and its exit criteria).

## Commands

```powershell
./build.ps1                       # restore → build (warnings as errors) → fast tests (not Category=Slow), incl. architecture rules
./build.ps1 -Full                 # + slow tests and a Release ReadyToRun publish of the desktop app → ./artifacts/
dotnet test --project tests/Architecture.Tests --filter-class "*PackageRules*"   # one test class (also: --filter-method "*Name*")
dotnet watch --project src/DevHost                                                # browser host with hot reload on http://localhost:5180 (VS Code: task "watch: DevHost")
dotnet run --project src/Desktop -- --diag-test=crash                             # Debug: prove a failure path (page|js|task|crash|ui)
dotnet run --project tools/SimLab -- calibrate --seasons 200 --seed 42           # SimLab commands arrive in M2
Remove-Item src/Infrastructure/Data/Migrations/*.cs; dotnet ef migrations add InitialCreate --project src/Infrastructure --output-dir Data/Migrations   # a schema change before 1.0 (D-090; dotnet tool restore first)
```
Run `./build.ps1` before every commit. CI doesn't exist yet. It's deferred to F-30 and will just call `build.ps1`.

## Stack (all Accepted; see DECISIONS)

.NET 10 LTS · **WPF + `BlazorWebView`** host (not MAUI) · Blazor UI in Razor Class Libraries · **Fluent UI Blazor v5** · **EF Core 10 + SQLite** (one `.gfo` file per league) · Serilog to `%LOCALAPPDATA%\GridironFrontOffice\logs\gfo-YYYYMMDD.log` · xUnit v3, bUnit, Shouldly, `FakeTimeProvider`, NetArchTest, and hand-rolled JSON snapshots instead of Verify (D-085: a mismatch writes `*.received.json`; rename it over `*.verified.json` to approve).

## Architecture: the rules that span many files

**Projects** (`docs/ARCHITECTURE.md` §4): folders use short names, and projects and namespaces use full names (`src/Core/GridironFrontOffice.Core.csproj`). Dependencies flow `Desktop/DevHost/SimLab → UI → UI.Components` and `UI → Application → Simulation → Core`, with `Infrastructure → Application`. These are enforced by `tests/Architecture.Tests`:
- `Core`: pure domain + rules, no dependencies. `Simulation`: depends only on Core. Pure and deterministic.
- `Application`: use cases organized in **feature folders** (`Draft/`, `FreeAgency/`, …), ports, AI GMs (pure: snapshot in → intents out), the phase machine, the live event runner. Its only data dependency is the `Microsoft.EntityFrameworkCore` core package (via `ILeagueDb`).
- `Infrastructure`: `LeagueDbContext`, migrations, `SaveWriter`/`SaveReader`, `SaveManager`, snapshots, logging bootstrap.
- `UI.Components`: app-only, football-agnostic layer over Fluent. `UI`: screens + football composites. Neither references Infrastructure, EF or WPF.
- `Desktop`: a thin WPF composition root. `DevHost`: a browser host for UI work and the `/_gallery` route.

**Data access** (read `docs/architecture/DATA_ACCESS_GUIDE.md` before touching data):
- Writes go **only** through `ISaveWriter.ExecuteAsync(op, (uow, ct) => …)`. One command = one `DbContext` = one connection = one transaction. `SaveWriter` is the **only** code that begins, commits or rolls back.
- Reads go through `ISaveReader.QueryAsync` and **project to DTOs**: `sealed record`s named `…Dto`, next to their query service (D-070). Entities never reach the UI.
- **Never** `AddDbContext`/`AddDbContextFactory`, inject a context or connection, call `BeginTransaction`/`TransactionScope`, `new SqliteConnection` outside Infrastructure, or call a command from inside a command (it throws). Share logic as operations that take `IUnitOfWork`.
- Business-rule failures return `Result.Fail(DomainError…)`, never exceptions. Never catch persistence exceptions inside a command.
- Bulk inserts build entities and call `uow.InsertAsync(rows)`: one prepared `INSERT` built from EF's model (table, columns, converters), on the command's transaction, untracked, with every row's key set (D-091). Set-based updates and deletes use EF's `ExecuteUpdateAsync`/`ExecuteDeleteAsync`; other raw SQL goes through `uow.CreateCommand(sql)`. Long operations ("Play Week") are **many short commands** recorded in the step journal, never one giant transaction. Simulation and AI thinking run *outside* write transactions.
- Real-time commands (draft picks, offers) carry an expected `Version` that's checked inside the transaction.
- Money is `long` dollars (never `decimal`/`double`). In-game dates are `DateOnly`. Saves are WAL mode. Snapshots and exports use `VACUUM INTO`, never a file copy.

**Determinism:** all randomness comes from the in-house PRNG with **derived seeds** (`Hash(leagueSeed, purpose, id)`). `System.Random`, `DateTime.Now/UtcNow`, `Thread.Sleep`, `.Result`/`.Wait()` and `async void` are banned in Core, Simulation and Application. Time comes from `TimeProvider` (live events) or the league date.

**Two clocks:** the league calendar (`DateOnly` + `Phase`) moves only on Advance. Wall-clock `TimeProvider` is used only by live events (the draft). Live events honor the save's **clock mode** (Live = accelerate, never pause; Pausable). Restore, duplicate and export are disabled during live events. **Ironman** requires Live and disables restore and duplicate (D-026).

**UI** (`docs/architecture/UI_DESIGN_SYSTEM.md`): use Fluent v5 primitives directly in screens, **layout and text included** (D-100): `FluentStack` for rows and columns, `FluentCard` with `Shadow="CardShadow.None"` for panels, `FluentText` for text, `FluentDivider` between rows, and Fluent's `Padding`/`Margin` utilities for spacing (`Padding.All5` is 20 px). Scoped CSS only for what those can't say: CSS grids, sticky footers, display type, the hero band, GFO's tokens. Use GFO wrappers only for `DataGrid<T>`, `GfoThemeService`, `IGfoDialogs`, `IGfoToasts` and `Icon`. Style with Fluent tokens + `--gfo-*` extension tokens only: no raw hex, no deep selectors into Fluent internals (the one exception is `DataGrid<T>`'s scoped stylesheet: the two layout fixes from D-067 and the selected-row paint). Theme changes go through `GfoThemeService`, which builds a custom `Theme` from the **exact** team color + an explicit Dark/Light mode (never `ThemeMode.System`; mode and color always together, v5 issue #5351), computes the accent text colors itself, and re-applies on every Windows light/dark switch (Fluent's own listener is disabled in the host page, D-068). Blazor handlers return `Task`. Refresh UI from domain events, not manual cross-page calls. **Visual values** (Stadium direction; Dark default + Light + Match Windows; Archivo with a condensed display width; 8/14/20 px radii and pills; team-color hero bands) come from `docs/VISUAL_DESIGN.md`. Check new screens against its §10 QA checklist in both modes and with several team colors.

## Gotchas already found

- `Desktop` **must** target `net10.0-windows10.0.19041.0`. The .NET 10 WPF `BlazorWebView` uses WebView2's composition control and crashes at startup on plain `net10.0-windows`. Publish with `PublishReadyToRun=true` (`docs/architecture/HOST_BENCHMARK.md`).
- **Fluent UI Blazor v5** (5.0.1 pinned) was verified in Spike S0b (D-067). The non-obvious API names:
  - drawers are `IDialogService.ShowDrawerAsync<T>`, with the content inside `<FluentDialogBody>`;
  - toasts use `INotificationService` (there's no `IToastService` or `FluentDrawer`);
  - `ShowConfirmationAsync(message, title, primaryButton, secondaryButton)` takes its arguments in that order;
  - `FluentIcon` takes `Value`, not `Icon`.
- **Fluent layout and text (D-100, UI_DESIGN_SYSTEM §4):**
  - `FluentStack` is `width: 100%` inline: a gutter is its `Padding`, never its `Margin` (the margin adds to the 100% and the page scrolls sideways). A stack inside a horizontal stack takes `Width="auto"`, or it squeezes the control beside it.
  - `Padding`/`Margin` take Fluent's utility names, several space-separated: `Padding.Vertical5 + " " + Padding.Horizontal6` is the shell's 20 × 24 gutter. Keep such a value `const`: a `static readonly` field added during a hot reload stays null until a restart.
  - `FluentText`'s `Color` never gives Foreground2 or 3: Muted is `Color="Color.Custom"` with `CustomColor="var(--colorNeutralForeground2)"`. Body L is `Size400` (16 px), Small `Size200` (12 px).
  - A vertical `FluentStack` starts its children at their content's width: a band or a grid that should fill the column needs `HorizontalAlignment="HorizontalAlignment.Stretch"` on the stack (S-003).
  - `FluentCard` defaults to a shadow and 12 px padding: a panel sets `Shadow="CardShadow.None"` and `Padding="@Padding.All5"`. It also sizes to its content: a card that fills its column or grid cell sets `Width="100%"`.
  - `FluentText` renders an inline `<fluent-text>` around its tag, so a vertical `Margin` does nothing without `Block="true"`.
  - Fluent's stylesheet sets every horizontal `fluent-divider` to `width: 100%`: beside a heading in a flex row it squeezes the heading until it wraps. Give it a class and `flex: 1 1 0; width: auto` through `::deep` (S-002).
  - Fluent adopts an unlayered `h1`–`h6 { font-weight: Medium }`, which beats `.gfo-display`'s 800 in `@layer utilities`: a display heading sets `font-weight: 800` in its scoped CSS (S-002; the app-wide fix belongs in gfo-tokens.css).
  - Fluent's button has no danger appearance: a destructive action is `<FluentButton Appearance="ButtonAppearance.Primary" Class="gfo-danger">` (gfo-tokens.css sets the primary button's four brand tokens to `--gfo-danger` on that button; UI_DESIGN_SYSTEM §5.1).
  - A Razor attribute value isn't HTML-decoded: `Check="… &quot;Start&quot; …"` shows `&quot;` on the page. Use typographic quotes (“ ”) in text passed to a component.
  - Fluent's `Id` parameter fails D-069's naming test (`NamingRulesTests`): write the HTML `id`, which binds the same, since Blazor matches parameter names without regard to case.
  - The Settings page sits in both shells: without a league `MainLayout` bleeds (no page padding), so it pads itself only when `Saves.Current is null`.
- **`FluentDataGrid` rules** (UI_DESIGN_SYSTEM §5.3):
  - row height is `ItemSize` (`RowSize` is ignored when virtualized);
  - never put `height: 100%` on the grid (it breaks the sticky header);
  - set `MinWidth` = `Width` (Fluent defaults to 100 px);
  - define `SortBy` ascending.
- **Verify UI in a visible browser pane.** In a hidden pane `IntersectionObserver` stalls, so virtualized grids look broken.
- **Desktop host (Spike S0c, D-068):**
  - `app.manifest` must keep PerMonitorV2: without it WPF is only system DPI aware, which looks blurry on mixed-scale monitors.
  - The first paint depends on static state: `<html class="gfo-booting">` in `index.html`, plus native Ground backgrounds. A script registered with `AddScriptToExecuteOnDocumentCreatedAsync` can run *after* Blazor's first navigation.
  - WebView2 persists `PreferredColorScheme` in its profile, so never set it.
  - The app bar is the title bar: put interactive elements inside it as real buttons and inputs, or mark them `[data-no-drag]`, so they aren't drag area.
- **Tests run on Microsoft.Testing.Platform** (`global.json` → `"test": { "runner": … }`). The .NET 10 SDK refuses the old VSTest bridge for xUnit v3, so don't add `Microsoft.NET.Test.Sdk` or `xunit.runner.visualstudio`. Filters are xUnit v3 options (`--filter-class`, `--filter-method`, `--filter-trait`, `--filter-not-trait "Category=Slow"`), not VSTest `--filter` expressions. A test project with zero tests exits with code 8, which `build.ps1` accepts.
- **Guardrails live in the build:** banned APIs are three tiers in `build/BannedSymbols.*.txt` (transactions everywhere, purity rules for Core/Simulation/Application, raw SQLite outside Infrastructure), wired by `Directory.Build.props`. EF Core is referenced by Application with `PrivateAssets="compile"`, so UI code that touches EF types doesn't compile. Package versions live only in `Directory.Packages.props`.
- **Logging (WP5, LOGGING.md):**
  - Log through `ILogger<T>` with `[LoggerMessage]` methods. The analyzers require it (CA1848) and want computed arguments in a local first (CA1873).
  - Serilog types stay in Infrastructure and the hosts (architecture test).
  - Logs: the real app writes to `%LOCALAPPDATA%\GridironFrontOffice\logs`, the DevHost to `GridironFrontOffice-Dev\logs`.
  - The DevHost **doesn't prerender**: a disposed prerender scope makes Fluent v5 fault background tasks, and the desktop WebView never prerenders anyway.
- **Persistence (WP6, DATA_ACCESS_GUIDE.md §3):**
  - The schema version **is** the number of EF migrations. Until 1.0 there's one, `InitialCreate`, regenerated on every schema change and never edited or renamed (D-090), so the version stays 1 and an older dev save holds an unknown, earlier migration ID: the list marks it `FromOlderBuild` (`LeagueSchema.Mismatch` compares the IDs' timestamps), it can't be opened, and it's deleted by hand.
  - A save with an unknown migration is "from a newer app" and is refused.
  - Domain-event subscribers run on the thread that finished the command (`ConfigureAwait(false)`), not the UI thread, so marshal with `InvokeAsync`.
  - The torture tests (`tests/Infrastructure.Tests/Data`) must stay green on every build. The Crasher kill test launches a separate process.
- **Save lifecycle (WP7, PERSISTENCE.md §2, §9, §10):**
  - Open save files read-only only through `SqliteFile.ReadOnly`. A plain read-only connection to a closed WAL save leaves `-wal`/`-shm` files behind, and SQLite can't remove them from a read-only connection.
  - `VACUUM INTO` writes a rollback-journal file, so a snapshot that becomes the live save is switched back to WAL.
  - Every host registers `IPlatformServices` (the Crasher too); `AddGfoInfrastructure` doesn't. Tests use `FakePlatformServices`, so a build never touches the real Recycle Bin.
  - Restore and delete are `SaveManager` operations, and their rules (`SaveRules`) are checked there, not just in the UI.
  - A name read back from a save goes through `Enum.TryParse` **and** `Enum.IsDefined`: TryParse alone takes "42" and returns a value the enum doesn't have, and `Enum.Parse` throws `ArgumentException`, which `SaveCatalog`'s filter doesn't list (one odd save would break the load screen).
- **Design system (WP8, UI_DESIGN_SYSTEM.md):**
  - `UI.Components` can't see Application, so `GfoThemeService.ApplyAsync` takes a `GfoAppearance`; `AppearanceSync` maps the settings onto it and re-applies on every change.
  - Fluent's grid only collects columns rendered directly in its content: GFO's `DataGridColumn`/`DataGridTemplateColumn` subclass Fluent's columns. Set `TItem` explicitly on `DataGrid` when binding its callbacks.
  - Fluent sets `body { overflow: hidden }`: pages scroll inside the shell's content area. A scroll frame in a flex or grid layout needs `contain: inline-size`.
  - Fluent's cells swallow key events inside Blazor's dispatch, and Fluent's `Element` references can't be focused from .NET: grid keys and focus moves go through small modules (`gfo-grid.js`, `gfo-dom.js`).
  - A folder `_Imports.razor` with `@layout X` also applies to `X` if it's in that folder, and the router then loops silently. Keep layouts outside the folder.
  - `::deep` needs an element of the component's own to anchor on. Style Fluent elements only through classes GFO adds via parameters (`Class`, `ActiveClass`).
  - Fluent's `IDialogService`/`INotificationService` can't be faked (internal members): test the overlay wrappers against real `FluentProviders` in bUnit.
  - The running DevHost locks its DLLs: stop it before building. Two ways to run it, never both at once (one port, one output folder): the `watch: DevHost` task (`dotnet watch`, also what the Claude preview uses) applies saved `.razor`, `.razor.css` and `.cs` changes to the running app and refreshes the browser, and restarts it for an edit hot reload can't apply; F5 "DevHost (browser)" is the debugger, where C# Dev Kit applies `.cs` and `.razor` changes but not CSS. A debugger can't be attached to the watcher's app: the runtime then refuses the watcher's code patches. The watcher only knows files that existed when it started: after adding a `.cs` or `.razor` file, restart it.
- **Desktop window (WP9, UI_DESIGN_SYSTEM.md §7):**
  - The page talks to the window through WebView2's own `chrome.webview.postMessage` (JSON strings from `gfo-host.js`, read by `PageMessages`), not Blazor interop. Pages mark drag areas with `data-drag-region`, and custom controls inside them with `data-no-drag`.
  - Page zoom stays off: the hit test assumes CSS px = DIPs.
  - Don't mark the caption buttons `IsHitTestVisibleInChrome`: WindowChrome then answers `HTCLIENT` over them even in the top resize band.
  - A window restored maximized is positioned while hidden, then shown with `ShowWindow(SW_SHOWMAXIMIZED)`. `WindowState = Maximized` in the constructor creates it maximized, and Restore then goes to Windows' default spot.
  - The app is single-instance: a second launch only brings the running window forward, so close it before running a new build.
  - The composition control is invisible to UI Automation (only an `Image`), so screen readers aren't supported in 1.0 (D-071). To script the running page, launch with `WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS=--remote-debugging-port=9222` and use the DevTools protocol. The page's origin is `https://0.0.0.1/`.
- **Core (M1 WP1):**
  - Never use `string.GetHashCode()` or `HashCode.Combine` for anything that must repeat: .NET randomizes them per process. Seeds come from `Seeds.Derive` (FNV-1a 64 + SplitMix64's `Mix`).
  - Naming analyzers fail the build: CA1720 rejects members named after types (`Single`, `Double`), CA1711 reserves the `Attribute` suffix (`PlayerAttribute` carries a justified suppression), and CA1716 rejects members named after Visual Basic keywords (`Exit`: the platform port's member is `Quit`).
  - Typed IDs are one line each in `Core/IDs/EntityIDs.cs`. EF treats a converted key as not generated, so `TypedIDs.UseAutoincrementForTypedIDKeys` sets every single-column typed-ID key generated and `AUTOINCREMENT` (M1 WP5): no entity opts in. A bulk insert may still write its own IDs, and SQLite moves its counter past them.
- **Built-in data (M1 WP2–WP3):**
  - The built-in team set and college list are embedded in Infrastructure (`league/teams.json`, `league/colleges.json`) and parsed by `EmbeddedSeedData.JsonOptions`, which rejects unknown, missing and null fields. A field added later to these two (the formats M11 imports) needs a default value, or every older file fails (D-077). The built-in-only files (player, generation, jersey, name, place, contract data) take new fields as required, in the same commit as their records (D-083).
  - The blocklists (`data/blocklists/`) are test-only except `famous-people.json`, which ships; `RepoFiles` reads the others from the repository. A failing guardrail test means fixing the data (F-02 Appendix A records it), never loosening a threshold.
  - The WP3 files key dictionaries on enums (`"CB"`, `"Forty"`, `"Starter"`): the strict options parse them as the C# names, and a misspelled key is a `JsonException`. The records in `Application/Players/PlayerData.cs` and `Application/Contracts/ContractData.cs` are the files' shapes, not tables: the tables arrive with WP5.
  - The build doesn't enforce whitespace (`.editorconfig`'s tabs and final newline). `dotnet format whitespace --folder --include <paths>` fixes it.
- **League generation (M1 WP4):**
  - Every draw has a fixed order and a derived seed (`Seeds.Derive(seed, SeedPurpose.…, …)`; purpose names never change), and `GfoRandom.Draw` draws once even when `Sd` is 0. Moving a draw, or any data change that moves a number, changes every league, and the golden league (`GoldenLeagueTests.Seed42.verified.json`) then mismatches. Read the `.received.json` diff before approving it: approving it is committing it.
  - The league tests share `GeneratedLeagues.Twenty` (seeds 1–20, generated once, about 4 s). Add new checks there instead of generating again, and check shape over all 20 seeds, not just 42.
  - A rule for one position is a field on every position in `positions.json` (D-088's `spreadScale`, `earliestRound` and `draftPenalty` for K, P and LS), never a `Position` check in the generator.
  - The cap trades move veterans between teams and never change a contract (D-081 #1). No premium deal arrives by trade beside another at its position (D-086), and a league whose pay can't fit the band is scaled once (D-087).
  - To measure the shipped generator or plant a bug without editing the repository, build with `-p:CustomAfterMicrosoftCommonTargets=<file>.targets` (a `Compile Remove`/`Include` pair, or an `EmbeddedResource` swap with its `LogicalName`) and `-p:TreatWarningsAsErrors=false`. A `.razor` file is swapped through `Content`: the Razor SDK builds `RazorComponent` items from `Content` inside a target, so remove the original from `Content` (and its `.razor.css` from `Content` and `None`, or BLAZOR102 fails the build) and add the copy as a `RazorComponent` with `Link` and `TargetPath` set to the original's path. A swap that misses leaves both copies, and the only sign is warning CS8785 (the Razor generator failed): every component then vanishes. Rebuild with `--no-incremental` before trusting the gate: an incremental build after one of those can hide analyzer errors.
- **Schema and New League (M1 WP5):**
  - EF 10 refuses to migrate a model that doesn't match its migration (`PendingModelChangesWarning`, thrown): after any entity or configuration change, regenerate `InitialCreate` (D-090), or every test that creates a save fails at once. `LeagueSchemaTests.The_model_matches_the_migration` names the cause.
  - Every foreign key restricts deletes (one loop in `LeagueDbContext`), and foreign keys are on for every connection: parents go in first and children are deleted first. Entities carry foreign-key properties only, no navigations.
  - The bulk insert writes keys as they are and doesn't track its rows: set every ID, and query a row before changing it in the same command. Inside a command, flush before you query (`SaveManager` flushes `SaveInfo` before the write step).
  - A rating set from the wrong key compiles (`Speed = p.Ratings[PlayerAttribute.Agility]`). `PlayerRows.ToPlayer` is the one place a generated player becomes a row, and `PlayerRowsTests` catches a crossed or missing line.
  - Generation and other slow work stay outside the command: the writer's gate is held for the whole write step. Application's awaits all use `ConfigureAwait(false)`, `await using` included.
- **Read models (M1 WP6):**
  - Every rating a screen or an AI sees passes through `IPerception`. The queries take the viewer from `SaveInfo.UserTeamID` (null before the pick, an outsider), never from their caller. OVR isn't a column: load, perceive, then sort or average in memory.
  - Typed IDs and `PerceivedRating` don't sort in memory: they're record structs without `IComparable`, so `OrderBy(t => t.TeamID)` on a list throws "Failed to compare two elements in the array". Sort in SQL, or by `.Value` / `.Estimate`.
  - A lookup that may miss needs nullable values: `ToDictionaryAsync(x => x.PlayerID, x => (long?)x.CapHit)`. With `long` values, `GetValueOrDefault` gives a free agent a $0 cap hit.
  - `[MemberNotNullWhen]` isn't checked against the body for `int?` members (`PlayerTests` pins `Player.IsUndrafted`). A get-only property doesn't translate to SQL: in a query, write `p.DraftSeason == null`.
  - SQLite's async calls complete synchronously, so `GameStateStore` starts each load with `Task.Run`. Otherwise a load started in an event handler holds the thread that finished the command. Tests await `store.Loading`.
  - UI tests read read models from a real save (D-093): `TestDoubles/RealApp` (UI.Tests' test-only Infrastructure reference). Its `HeaderGate` holds a header read, so overlapping loads are tested in a fixed order. Bound every wait on a store or a gate (`Settled`, `HeldAsync`: 10 s): an unbounded `await store.Loading` turned a planted bug into a hung run. VSTHRD003 rejects awaiting a `TaskCompletionSource`'s task outside its owner, even through a property.
  - Screen tests (M1 WP8, `UI.Tests/TestDoubles`): a screen that reads or writes a league runs on `RealScreenContext`, the hosts' real Infrastructure, Application and UI services in bUnit over a temp folder, with fakes only for the platform, dialogs, toasts, settings and a `FixedClock` in 2031, so "this year" can't pass by chance. M0's fake-driven `SaveScreenContext` takes its league services from a `RealApp` beside it, whose reader has nothing open: a test whose screen lands a league (`SaveActions.LandingAsync`) generates one there first.
  - A page's reads run on the thread pool, so a test waits for what they render (`WaitForElementAsync`, `WaitForAssertionAsync`) within the 10 s `Bound`; a list read off the thread wasn't there yet under a full parallel run. `ComponentBase` renders again when `OnInitializedAsync` finishes, so `RenderCount > 1` says a page that navigates nowhere is done. `Bunit.TestContext` and `Xunit.TestContext` collide in a file that imports Bunit: use the contexts' `Ct`. A wait that times out is reported as `failed (canceled) <test>`, not `failed <test>`: a script that counts failures must read both. bUnit re-checks a `WaitFor…` only when that component renders: for one that renders nothing (`AppearanceSync`), wait on what drives it (the store's `Loading`), flush the renderer (`InvokeAsync(() => { })`), then assert.
- **Football components (M1 WP7, `UI/Football`):**
  - Keep every SVG number an `int`. Blazor writes a `double` attribute in the current culture, so a German Windows gets `51,48` and a broken crest (`TeamMarkTests` renders under de-DE). `var()` never resolves in SVG presentation attributes: team colors go in as hex from the read model, and token colors go through a scoped stylesheet.
  - Each SVG instance owns its ids (`TeamMark`'s clip path, `TitleBackground`'s marker): two crests sharing one clip each other's stripe.
  - Scoped CSS doesn't cross components, so the tier colors are global utilities in gfo-tokens.css (`.gfo-tier-*`, `.gfo-tier-chip`), and `--gfo-quiet-fill` is Surface 3. Fluent's `--colorNeutralBackground3`–`5` are GFO's **Ground**, not Surface 3: a band of it vanishes into the page (S-005's free-agent band is `is-neutral`, Surface 1 with Border strong). Tint anything that carries text opaquely (`color-mix(…, var(--colorNeutralBackground1))`): a see-through chip on a selected row fell to 3.17:1.
  - Tier the shown number, never the estimate: `RatingTiers.Of(OverallCalculator.Display(x))`, so 89.5 is a teal 90. `Position`'s names are its abbreviations, so render the enum; `PotentialGrade`'s aren't (`BPlus`), so use `Text()`.
  - In .NET 10, `array.Reverse()` binds to the in-place `Span` extension and returns nothing: use `OrderDescending()` or `Enumerable.Reverse`.
  - A `DataGrid` column with a pill or chip needs its widest pill plus the cell padding (36 px Comfortable), or the cell clips with an ellipsis: 88 px for `EDGE`, 76 px for a grade.
- **EF Core + SQLite (Spike S0a):** EF's SQLite convention doesn't give typed-ID keys `AUTOINCREMENT`, so `LeagueDbContext` must apply `UseAutoincrement()` to them (EF 10 ignores the raw `Sqlite:Autoincrement` annotation). EF change tracking costs about 100 µs per inserted entity, so league generation and draft classes use the bulk insert, `uow.InsertAsync` (D-091). Migration files are marked as generated code in `.editorconfig`.
- The sim calibration bands in `SIMULATION_ENGINE.md` §9.2 are from memory. Verify them against a real reference before tuning.

## Workflow

- **Docs first.** Write a feature spec (`docs/features/_TEMPLATE.md` → `F-xx_NAME.md`) right before building a feature. Keep code and docs in agreement within the same change.
- **Story cards (D-103).** Work is planned as cards (`docs/stories/_TEMPLATE.md` → `S-xxx_NAME.md`): one outcome, S or M, numbered acceptance criteria, the surface the tests depend on, and links into the spec. No new builder's guides. A card's status is one word and a date, on the card's first line (`> **Status:** Building · 2026-11-24`) and on its milestone plan's board, both changed in the same edit; what's blocking or left goes in the card's Work list, never on the board (D-104). The words: Draft (Claude drafts) → Ready (the owner approved it; Claude writes the failing tests and empty shells for the surface, no markup) → Building (the owner codes until the tests pass) → Checking (Claude proves each test on a planted bug, checks the screens, builds the gallery, updates the docs) → Done (committed). One card in Building or Checking at a time. A test changes only when its card's criteria change, and the card changes first.
- **Git (D-066, D-076):** commit messages are `(type) *module* : summary` (types `feat`, `bugfix`, `fix`, `refactor`, `perf`, `test`, `doc`, `style`, `chore`, `revert`), never Conventional Commits. **Work on `main`**, no branches. A commit per story card, with its code, tests and docs, ending with the card's ID: `(feat) *league* : browse the league by conference and division (S-002)` (D-103). A tag (`m1-complete`, …) when a milestone's exit checklist passes. Spike code is deleted once its results are recorded.
- **Versions (D-072):** `0.<milestone>.<build>` until 1.0, set only in `Directory.Build.props` (`VersionPrefix`). Raise the middle number when a milestone starts (right after the previous milestone's tag), the last for each build handed out. Save compatibility is the schema version, never the app version.
- **Write `ID`, never `Id` (D-069):** `SaveID`, `PlayerID`, `IStronglyTypedID`, `saveID`, `IDs`, in code, columns, log properties and docs. Only outside names keep `Id` (`EventId`, `MigrationId`); `NamingRulesTests` enforces it.
- **IDs:** features `F-xx`, milestones `M-x`, story cards `S-xxx` (in the order written, never reused), decisions `D-xxx`, questions `Q-xx`. When a question is answered: add a `D-xxx` (quote the owner's exact words), replace the question body with a pointer, update every affected doc, and update **this file** if a rule changed.
- Stay inside the current milestone's scope (`docs/ROADMAP.md`). Park new ideas in `docs/IDEAS.md` instead of building them.
- Every feature ships with its **AI counterpart** (AI teams use the same commands and validation as the user; no information cheating). There are no difficulty presets (D-042): the AI judges the user's offers with exactly the logic it applies to other AI teams.
- **Online leagues (D-105, D-106):** every feature spec from M2 on has a short "With several GMs" section (the template's §7.1): who may do it, what an absent GM's team does, and what waits for everyone. A feature that several GMs don't change says so in a line.
- **Fog of war (D-032):** a team sees its own roster's current ratings exactly, other teams' players with a fixed derived fuzz that never sharpens, and prospects only through scouting. The sim always uses true ratings. Read models carry an estimate *and* an uncertainty everywhere a rating is shown.
- **Steam-ready licensing:** check a package's license before adding it. No MediatR, AutoMapper, FluentAssertions v8+ or other commercial-license packages. Fictional teams, players and names only (real city names with original nicknames are fine, D-033). Team sets and college lists are data files; generators never hard-code them (D-035). Data files carry no version number and only grow (D-077). A field added later to an importable format (team sets, colleges) is optional, with a default; a built-in-only file's new field is required and lands with its record (D-083).
- Definition of Done: `docs/architecture/TESTING_AND_QUALITY.md` §8.5. The data-change checklist: `DATA_ACCESS_GUIDE.md` §10.
