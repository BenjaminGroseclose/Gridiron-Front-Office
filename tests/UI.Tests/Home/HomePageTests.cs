using System.Globalization;
using Bunit;
using GridironFrontOffice.Application.Leagues;
using GridironFrontOffice.Application.Players;
using GridironFrontOffice.Core.IDs;
using GridironFrontOffice.Core.Players;
using GridironFrontOffice.UI.Components.Formatting;
using GridironFrontOffice.UI.Components.Theming;
using GridironFrontOffice.UI.Home;
using GridironFrontOffice.UI.Menu;
using GridironFrontOffice.UI.Tests.State;
using GridironFrontOffice.UI.Tests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;

namespace GridironFrontOffice.UI.Tests.Home;

/// <summary>
/// S-004: Home at /home shows your team on a real seed-42 save: its band, where the season stands, your five best
/// players and your cap space, each checked against the read models. S-001 #2's redirects still hold (#5).
/// </summary>
public sealed class HomePageTests(GeneratedSeed42 seed) : RealScreenContext, IClassFixture<GeneratedSeed42>
{
	private PlayerQueries Players => Services.GetRequiredService<PlayerQueries>();

	[Theory]
	[InlineData(5)]    // Chicago, white on blue
	[InlineData(26)]   // Tampa, near-black on gold
	public async Task The_band_is_your_teams_in_its_colors(int yours)   // #1
	{
		var cut = await OpenHomeAsync(yours);
		var team = await SummaryAsync(yours);

		var fill = AccentColors.Normalize(team.Identity.PrimaryColor);
		var style = cut.Find("header.gfo-team-hero").GetAttribute("style").ShouldNotBeNull();
		style.ShouldContain($"--gfo-team-fill: {fill}");
		style.ShouldContain($"--gfo-team-on-fill: {AccentColors.OnAccent(fill)}");
		Squash(cut.FindAll("h1").ShouldHaveSingleItem().TextContent).ShouldBe($"{team.Identity.City} {team.Identity.Nickname}");
	}

	[Fact]
	public async Task The_kicker_is_your_conference_and_division()   // #1 (the owner, 2026-12-14)
	{
		var cut = await OpenHomeAsync(5);
		var team = await SummaryAsync(5);

		Squash(cut.Find("header.gfo-team-hero .gfo-team-hero-kicker").TextContent).ShouldBe($"{team.ConferenceName} · {team.DivisionName}");
	}

	[Theory]
	[InlineData(5)]
	[InlineData(26)]
	public async Task The_heading_is_a_link_to_your_team_page(int yours)   // #1 (the owner, 2026-12-14)
	{
		var cut = await OpenHomeAsync(yours);
		var team = await SummaryAsync(yours);

		var link = cut.Find("header.gfo-team-hero h1").QuerySelectorAll("a").ShouldHaveSingleItem();
		link.GetAttribute("href").ShouldBe(Routes.Team(new TeamID(yours)));
		Squash(link.TextContent).ShouldBe($"{team.Identity.City} {team.Identity.Nickname}");
	}

	[Fact]
	public async Task The_season_line_says_the_season_the_phase_and_the_date()   // #2
	{
		var line = await SeasonLineAsync(new CultureInfo("en-US"));

		line.ShouldContain("2026 · Training Camp · Jul 28, 2026");   // the fourth Tuesday of July (LeagueCalendar)
		line.ShouldContain("No games played yet");
	}

	[Fact]
	public async Task The_date_is_in_the_current_culture()   // #2
	{
		var german = new CultureInfo("de-DE");
		var date = new DateOnly(2026, 7, 28).ToString("MMM d, yyyy", german);
		date.ShouldNotBe("Jul 28, 2026", "German abbreviates the month its own way, so this test means something.");

		var line = await SeasonLineAsync(german);

		line.ShouldContain($"2026 · Training Camp · {date}", Case.Sensitive, "The season is a year, never \"2.026\".");
	}

	[Fact]
	public async Task Your_five_best_players_by_OVR_with_their_position_and_rating()   // #3
	{
		var cut = await OpenHomeAsync(5);
		var roster = await Players.GetRosterAsync(new TeamID(5), Ct);
		ShouldShowTheBestFive(cut, roster);
	}

	[Fact]
	public async Task The_specialists_are_left_out()   // #3 (the owner, 2026-12-14)
	{
		// A team whose kicker, punter or long snapper is among its five highest OVRs, so leaving them out shows
		await OpenLeagueAsync(seed.League);
		var team = 0;
		for (var t = 1; t <= 32 && team == 0; t++)
		{
			var top = (await Players.GetRosterAsync(new TeamID(t), Ct)).OrderByDescending(p => p.Overall.Estimate).Take(5);
			if (top.Any(p => p.Position.Side() == SideOfBall.SpecialTeams))
				team = t;
		}
		team.ShouldNotBe(0, "Seed 42 has a team with a specialist among its best five, or this test means nothing.");
		await PickAsync(team);
		GoTo("/home");
		var cut = Render<HomePage>();
		await cut.WaitForElementAsync("[data-testid=top-players] li", Bound);

		var roster = await Players.GetRosterAsync(new TeamID(team), Ct);
		roster.OrderByDescending(p => p.Overall.Estimate).Take(5).ShouldContain(p => p.Position.Side() == SideOfBall.SpecialTeams,
			"Seen as your own team, a specialist is still among the five highest.");
		ShouldShowTheBestFive(cut, roster);
		foreach (var pill in cut.FindAll("[data-testid=top-players] .gfo-position-pill"))
			Squash(pill.TextContent).ShouldNotBeOneOf("K", "P", "LS");
	}

	[Fact]
	public async Task The_space_tile_and_committed_beside_it_equal_your_summary()   // #4
	{
		var cut = await OpenHomeAsync(5);
		var team = await SummaryAsync(5);

		var cap = cut.Find("[data-testid=cap-space]");
		var space = cap.QuerySelectorAll(".gfo-stat").ShouldHaveSingleItem("One tile: Space.");
		Squash(space.QuerySelector(".gfo-stat-label")!.TextContent).ShouldBe("Space");
		Squash(space.QuerySelector(".gfo-stat-value")!.TextContent).ShouldBe(Money.Format(team.CapSpace));
		var words = Squash(cap.TextContent);
		words.ShouldContain("committed", Case.Insensitive, "Committed is named beside the tile.");
		words.ShouldContain(Money.Format(team.CapCommitted));
	}

	[Fact]
	public async Task With_a_team_it_stays_home()   // #5 (S-001 #2)
	{
		await OpenLeagueAsync(seed.League);
		await PickAsync(5);
		GoTo("/home");

		var cut = Render<HomePage>();

		await cut.WaitForStateAsync(() => cut.RenderCount > 1, Bound);   // ComponentBase renders again once OnInitializedAsync is done
		Location.ShouldBe("home");
	}

	[Fact]
	public async Task A_league_without_a_team_goes_to_the_picker()   // #5 (S-001 #2)
	{
		await OpenLeagueAsync(seed.League);
		GoTo("/home");

		var cut = Render<HomePage>();

		await cut.WaitForAssertionAsync(() => Location.ShouldBe("pick-team"), Bound);
	}

	[Fact]
	public void Without_an_open_league_it_goes_to_the_main_menu()   // #5 (S-001 #2)
	{
		GoTo("/home");

		var cut = Render<HomePage>();

		Location.ShouldBe("");
		cut.Markup.Trim().ShouldBeEmpty();
	}

	/// <summary>Seed 42 with <paramref name="yours"/> picked, on Home once its reads have rendered the best players.</summary>
	private async Task<IRenderedComponent<HomePage>> OpenHomeAsync(int yours)
	{
		await OpenLeagueAsync(seed.League);
		await PickAsync(yours);
		GoTo("/home");
		var cut = Render<HomePage>();
		await cut.WaitForElementAsync("[data-testid=top-players] li", Bound);   // read off the thread
		return cut;
	}

	/// <summary>The season line's words with the page rendered under <paramref name="culture"/>.</summary>
	private async Task<string> SeasonLineAsync(CultureInfo culture)
	{
		var (current, ui) = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
		try
		{
			CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = culture;
			var cut = await OpenHomeAsync(5);
			return Squash(cut.Find("[data-testid=season-line]").TextContent);
		}
		finally
		{
			(CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = (current, ui);
		}
	}

	/// <summary>
	/// The five rows are the roster's five highest OVRs leaving out the specialists, in order, each with its name, its
	/// position pill and its OVR chip (the shown number, <c>OverallCalculator.Display</c>).
	/// </summary>
	private static void ShouldShowTheBestFive(IRenderedComponent<HomePage> cut, IReadOnlyList<PlayerRowDto> roster)
	{
		var best = roster.Where(p => p.Position.Side() != SideOfBall.SpecialTeams).OrderByDescending(p => p.Overall.Estimate).Take(5).ToList();

		var rows = cut.Find("[data-testid=top-players]").QuerySelectorAll("li");
		rows.Length.ShouldBe(5);
		for (var i = 0; i < rows.Length; i++)
		{
			var player = best[i];
			var row = rows[i];
			Squash(row.TextContent).ShouldContain($"{player.FirstName} {player.LastName}", Case.Sensitive, $"row {i + 1}");
			Squash(row.QuerySelector(".gfo-position-pill").ShouldNotBeNull($"row {i + 1}").TextContent).ShouldBe(player.Position.ToString());
			Squash(row.QuerySelector(".gfo-tier-chip").ShouldNotBeNull($"row {i + 1}").TextContent)
				.ShouldBe(OverallCalculator.Display(player.Overall.Estimate).ToString(CultureInfo.InvariantCulture));
		}
	}

	private async Task<TeamSummaryDto> SummaryAsync(int team) =>
		(await Queries.GetTeamSummaryAsync(new TeamID(team), Ct)).ShouldNotBeNull();

	private static string Squash(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}
