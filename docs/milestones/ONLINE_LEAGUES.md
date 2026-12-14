# Online Leagues: the Plan

> **Status:** Draft · 2026-12-12
>
> The plan for [F-31](../features/F-31_ONLINE_LEAGUES.md), decided in [D-105](../DECISIONS.md#d-105-online-leagues-come-into-scope-a-league-server-you-host-for-a-league-of-friends). It sits **beside** the numbered milestones, and its cards are drafted. **When** ([D-106](../DECISIONS.md#d-106-the-seats-are-built-right-after-m1-and-the-league-server-after-m3)): S-012 right after M1's exit, before M2; S-013 to S-017 after M3, and before M6's spec is written. On a card, its milestone is "Online".

## 1. What you'll have at the end of the first slice

A league server running on a machine at home. You start it with a league file, it logs your commissioner's link, and you invite each friend from a page in the league. A friend opens their link in a browser, types a name and picks a free team. From then on each of you browses the same league as your own team: your crest in the top bar, your accent color, your own players exactly and everyone else's as an outsider sees them. The AI runs every team nobody picked.

**Not yet:** advancing together, drafting together, trading with each other (§4). The server is built after M3, so advancing together is the first thing a league does on it once F-05 says how.

## 2. Decisions this plan builds on

| Decision | What it gives this plan |
|---|---|
| [D-105](../DECISIONS.md#d-105-online-leagues-come-into-scope-a-league-server-you-host-for-a-league-of-friends) | Friends who trust the host; a hosted league server; at home first; cards now |
| [D-016](../DECISIONS.md) (single-writer command queue) | One writer per league file is the server's model already |
| [D-032](../DECISIONS.md#d-032-fog-of-war-your-roster-exact-other-pros-slightly-fuzzy-prospects-scouted), [D-092](../DECISIONS.md#d-092-before-the-pick-an-outsider-looks-personality-shows-for-your-own-roster-roster-strength-is-the-starters-mean-ovr) | Every rating passes through perception with a viewer: the viewer becomes the seat |
| [D-106](../DECISIONS.md#d-106-the-seats-are-built-right-after-m1-and-the-league-server-after-m3) | The order: the seats right after M1, the league server after M3 |
| [D-090](../DECISIONS.md#d-090-until-10-the-schema-is-one-migration-regenerated-on-each-change-a-save-from-an-older-build-is-deleted-by-hand) | The schema change is a regenerated `InitialCreate`, with no upgrade path to write |
| [D-103](../DECISIONS.md#d-103-work-is-planned-as-story-cards-their-tests-come-first), [D-104](../DECISIONS.md#d-104-a-cards-status-is-on-the-card-and-on-the-board-one-word-and-a-date) | Cards, tests first, one in Building or Checking at a time across **both** boards |

## 3. The board (D-103)

In the order of work. A card moves to Ready when you approve its criteria.

| Card | Outcome | When | Status |
|---|---|---|---|
| [S-012](../stories/S-012_SEATS.md) | A league has seats, and every screen looks through one (enabler) | After M1's exit | Draft · 2026-12-12 |
| [S-013](../stories/S-013_LEAGUE_SERVER.md) | A league server serves one league to browsers | After M3 | Draft · 2026-12-12 |
| [S-014](../stories/S-014_JOIN_BY_INVITE.md) | Join a league with an invite link | After M3 | Draft · 2026-12-12 |
| [S-015](../stories/S-015_COMMISSIONER_SEATS.md) | The commissioner invites and removes GMs | After M3 | Draft · 2026-12-12 |
| [S-016](../stories/S-016_RECONNECT.md) | A dropped connection comes back | After M3 | Draft · 2026-12-12 |
| [S-017](../stories/S-017_RUN_AT_HOME.md) | The league server runs at home (enabler) | After M3 | Draft · 2026-12-12 |

**What needs what:** S-012 stands alone. It changes what M1's screens read, so it follows M1's last card and precedes M2's first. S-013 needs S-012. S-014 needs S-013. S-015 needs S-014. S-016 needs only S-013. S-017 needs S-014, and is better after S-016.

## 4. What waits for its feature

No card yet: each of these needs a feature that doesn't exist, so its surface can't be pinned. It becomes a "With several GMs" section in that feature's spec (D-106 #3, the template's §7.1) and cards on that milestone's board.

| Online behaviour | Waits for | Why |
|---|---|---|
| Advancing together: ready-up, a deadline, the AI for an absent GM | F-05 (M3) | There's no Advance yet |
| The commissioner forces an advance, lends a team to the AI, rolls the league back to a snapshot | F-05 (M3) | Same |
| Telling a GM it's their move (a Discord webhook) | The first deadline (M3) | Nothing to tell them yet |
| The draft with several GMs on one clock; an absent GM drafts from their queue | F-18, F-26 (M6) | The live event runner arrives in M6 |
| Trades and offers between GMs, waiting in an inbox | F-19 (M7) | No trades yet |
| Who's online | Its first consumer, ready-up (M3) | Nothing reads it before |
| A GM's own appearance settings (mode, density) | When a GM asks | Dark with the team's color covers the first slice |
| Joining from the desktop app | When a browser proves not enough | It adds a second client to keep working |

## 5. What the repository gains

- `src/Server` (`GridironFrontOffice.Server`): the league server, a third host beside Desktop and DevHost. It references UI and Infrastructure, as the DevHost does.
- `tests/Server.Tests`: the server's composition root in a test host.
- `Core/Leagues/Seat.cs`, `Application/Seats/` (the viewer port, the seat commands and queries), `UI/Seats/` (the commissioner's page, the join and invite pages).
- `docs/architecture/LEAGUE_SERVER.md`: how to run it, back it up and reach it, and the measured numbers (S-017).
- **A package to check at S-013's Ready:** `Microsoft.AspNetCore.Mvc.Testing` for the server tests (license, and that it runs on Microsoft.Testing.Platform).

## 6. Risks and fallbacks

| Risk | Fallback |
|---|---|
| **Scope** ([C-1](../OPEN_QUESTIONS.md#c-1-scope-is-the-real-enemy)): six cards that add nothing to the single-player loop | D-106: only S-012 early. The rest waits for M3, and doesn't get dearer by waiting |
| **Fluent v5 with several connections in one process.** The DevHost found that a disposed prerender scope faults Fluent's background tasks | The server doesn't prerender either. S-013's two-browser criterion is the first proof |
| **A singleton that assumes one user.** `ISettingsStore` is one file per process | The server offers no Settings page in this slice (F-31 §2) |
| **Every click is a round trip** on a home upload link | Measured in S-017 against F-31 §12. If it's too slow, the fix is hosting, not code: the same program runs on a VM |
| **The cookie keys are lost on restart,** and every GM is signed out | They're kept in the server's data folder (S-014 #7, S-017 #6) |
| **The house is the league's single point of failure** | Accepted in D-105. S-017's backups make a move to another machine a file copy |

## 7. Exit checklist for the first slice

- [ ] Two browsers as two seats in one league: each shows its own team in the top bar, its own accent, and personality only on its own roster.
- [ ] A browser with no seat gets the invite page on every league route.
- [ ] The commissioner invites, renews and removes a GM, and the removed GM's page goes to the invite page.
- [ ] The server restarts and every GM is still signed in, on the page they were on.
- [ ] A week at home behind the tunnel, with a nightly backup that opens.
- [ ] F-31 §12's numbers are measured and recorded in `LEAGUE_SERVER.md`.
- [ ] `./build.ps1` is green, with `Server` in the architecture rules.
