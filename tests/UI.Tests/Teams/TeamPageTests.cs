using System.Globalization;
using Bunit;
using GridironFrontOffice.Application.Data;
using GridironFrontOffice.Application.Leagues;
using GridironFrontOffice.Application.Players;
using GridironFrontOffice.Core.IDs;
using GridironFrontOffice.Core.Leagues;
using GridironFrontOffice.UI.Components.Formatting;
using GridironFrontOffice.UI.Components.Theming;
using GridironFrontOffice.UI.Teams;
using GridironFrontOffice.UI.Tests.State;
using GridironFrontOffice.UI.Tests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GridironFrontOffice.UI.Tests.Teams;

/// <summary>
/// S-003: any team's page at /team/{id}, on a real seed-42 save with team 5 picked. The band and stadium of the team in
/// the route, its strength, its cap tiles, its top five cap hits and its roster, each checked against the read models;
/// an unknown id; and the page reused from one team to the next, with a load the next id overtook dropped (the reader
/// sits behind a <see cref="TeamGate"/>). #11 and #12's contrast are <c>TeamHeroTests</c>; #12's look is the pane's.
/// </summary>
public sealed class TeamPageTests : RealScreenContext, IClassFixture<GeneratedSeed42>
{
	private const int Yours = 5;
	private const int Rival = 12;

	private readonly GeneratedSeed42 _seed;

	public TeamPageTests(GeneratedSeed42 seed)
	{
		_seed = seed;

		// The app's reader, behind the gate: SaveReader is Infrastructure's own, so it's built from its registration
		var reader = Services.Single(s => s.ServiceType == typeof(ISaveReader));
		Services.Replace(ServiceDescriptor.Singleton<ISaveReader>(sp =>
			new TeamGate((ISaveReader)ActivatorUtilities.CreateInstance(sp, reader.ImplementationType!))));
	}

	private TeamGate Gate => (TeamGate)Services.GetRequiredService<ISaveReader>();

	private PlayerQueries Players => Services.GetRequiredService<PlayerQueries>();

	[Fact]
	public async Task The_band_is_the_route_teams_own_colors_not_yours()   // #1
	{
		var cut = await OpenPageAsync(Rival);
		var rival = await SummaryAsync(Rival);
		var yours = await SummaryAsync(Yours);

		var fill = AccentColors.Normalize(rival.Identity.PrimaryColor);
		fill.ShouldNotBe(AccentColors.Normalize(yours.Identity.PrimaryColor), "The two teams must differ for this test to mean anything.");
		var style = cut.Find("header.gfo-team-hero").GetAttribute("style").ShouldNotBeNull();
		style.ShouldContain($"--gfo-team-fill: {fill}");
		style.ShouldContain($"--gfo-team-on-fill: {AccentColors.OnAccent(fill)}");
	}

	[Fact]
	public async Task The_band_holds_the_crest_the_name_as_h1_and_the_stadium()   // #2
	{
		var cut = await OpenPageAsync(Rival);
		var rival = await SummaryAsync(Rival);

		var band = cut.Find("header.gfo-team-hero");
		var crest = band.QuerySelector("svg.gfo-team-mark").ShouldNotBeNull();
		crest.GetAttribute("width").ShouldBe("64");
		crest.GetAttribute("aria-hidden").ShouldBe("true");
		Squash(cut.FindAll("h1").ShouldHaveSingleItem().TextContent).ShouldBe($"{rival.Identity.City} {rival.Identity.Nickname}");
		var capacity = rival.StadiumCapacity.ToString("#,0", CultureInfo.InvariantCulture);
		Squash(band.TextContent).ShouldContain($"{rival.StadiumName} · {capacity} · {RoofText(rival.StadiumRoof)}");
		band.QuerySelector(".gfo-team-hero-ghost").ShouldBeNull("No ghost monogram (the owner, 2026-12-08).");
	}

	[Fact]
	public async Task The_heading_is_not_a_link()   // #3
	{
		var cut = await OpenPageAsync(Rival);

		var heading = cut.Find("h1");
		heading.Closest("a").ShouldBeNull();
		heading.QuerySelector("a").ShouldBeNull();
		cut.FindAll($"a[href='/team/{Rival}']").ShouldBeEmpty("The page doesn't link to itself (D-102 #4).");
	}

	[Fact]
	public async Task The_roster_strength_is_three_chips_OVR_OFF_DEF()   // #4
	{
		var cut = await OpenPageAsync(Rival);
		var strength = (await SummaryAsync(Rival)).RosterStrength;

		var chips = cut.Find("[data-testid=roster-strength]");
		chips.QuerySelectorAll(".gfo-tier-chip").Length.ShouldBe(3);
		Squash(chips.TextContent).ShouldBe($"OVR {Shown(strength.Overall)} OFF {Shown(strength.Offense)} DEF {Shown(strength.Defense)}");
	}

	[Fact]
	public async Task The_four_cap_tiles_equal_the_teams_summary()   // #5
	{
		var cut = await OpenPageAsync(Rival);
		var rival = await SummaryAsync(Rival);

		var tiles = cut.Find("[data-testid=cap-tiles]").QuerySelectorAll(".gfo-stat");
		tiles.Select(t => Squash(t.QuerySelector(".gfo-stat-label")!.TextContent)).ShouldBe(["Cap", "Committed", "Space", "Utilization"]);
		Tile(cut, "Cap").ShouldBe(Money.Format(rival.Cap));
		Tile(cut, "Committed").ShouldBe(Money.Format(rival.CapCommitted));
		Tile(cut, "Space").ShouldBe(Money.Format(rival.CapSpace));

		// Committed ÷ cap to one decimal, worked out here in decimal rather than the page's integers
		var utilization = Math.Round((decimal)rival.CapCommitted * 100 / rival.Cap, 1, MidpointRounding.AwayFromZero);
		Tile(cut, "Utilization").ShouldBe(utilization.ToString("0.0", CultureInfo.InvariantCulture) + "%");
	}

	[Fact]
	public async Task The_top_five_cap_hits_are_the_teams_five_largest_in_order()   // #6
	{
		var cut = await OpenPageAsync(Rival);
		var roster = await Players.GetRosterAsync(new TeamID(Rival), Ct);

		var expected = roster.Where(p => p.CapHit is not null).OrderByDescending(p => p.CapHit).Take(5)
			.Select(p => $"{p.Position} {p.FirstName} {p.LastName} {Money.Format(p.CapHit!.Value)}");
		cut.Find("[data-testid=top-cap-hits]").QuerySelectorAll("li").Select(li => Squash(li.TextContent)).ShouldBe(expected);
	}

	[Fact]
	public async Task The_roster_lists_the_teams_53_active_players()   // #7
	{
		var cut = await OpenPageAsync(Rival);
		var roster = await Players.GetRosterAsync(new TeamID(Rival), Ct);
		roster.Count.ShouldBe(53, "M1 generates 53 active players a team.");

		var rows = cut.Find("[data-testid=roster]").QuerySelectorAll("li");
		rows.Length.ShouldBe(53);
		for (var i = 0; i < rows.Length; i++)
		{
			Squash(rows[i].TextContent).ShouldContain($"{roster[i].FirstName} {roster[i].LastName}", Case.Sensitive, $"row {i + 1}");
		}
	}

	[Fact]
	public async Task An_unknown_id_shows_the_empty_state_with_a_link_to_the_League_page()   // #8
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		GoTo("/team/99");

		var cut = Render<TeamPage>(p => p.Add(x => x.ID, 99));

		var missing = await cut.WaitForElementAsync("[data-testid=team-missing]", Bound);
		Squash(missing.TextContent).ShouldContain("There's no team 99 in this league");
		missing.QuerySelector("[href]").ShouldNotBeNull().GetAttribute("href").ShouldBe("/league");
		cut.FindAll("h1").ShouldHaveSingleItem("Every page has an h1 for FocusOnNavigate.");
		cut.FindAll("header.gfo-team-hero").ShouldBeEmpty();
	}

	[Fact]
	public async Task Going_from_one_team_to_another_loads_the_second()   // #9
	{
		var cut = await OpenPageAsync(3);
		var seventh = await SummaryAsync(7);

		cut.Render(p => p.Add(x => x.ID, 7));   // the router reuses the page and sets its new id

		await cut.WaitForAssertionAsync(() => Squash(cut.Find("h1").TextContent)
			.ShouldBe($"{seventh.Identity.City} {seventh.Identity.Nickname}"), Bound);
		await cut.WaitForAssertionAsync(() => cut.Find("[data-testid=roster]").QuerySelectorAll("li").Length.ShouldBe(53), Bound);
	}

	[Fact]
	public async Task A_load_the_next_team_overtook_is_dropped()   // #9
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var seventh = await SummaryAsync(7);
		GoTo("/team/3");

		Gate.HoldNext();
		var cut = Render<TeamPage>(p => p.Add(x => x.ID, 3));
		await Gate.HeldAsync(Ct);                    // team 3's summary has been read and waits

		cut.Render(p => p.Add(x => x.ID, 7));        // the user moves on before it lands
		var seventhName = $"{seventh.Identity.City} {seventh.Identity.Nickname}";
		await cut.WaitForAssertionAsync(() => Squash(cut.Find("h1").TextContent).ShouldBe(seventhName), Bound);

		var renders = cut.RenderCount;
		Gate.Release();                              // team 3's load lands late
		await cut.WaitForStateAsync(() => cut.RenderCount > renders, Bound);   // the page renders once its load is done

		Squash(cut.Find("h1").TextContent).ShouldBe(seventhName, "The overtaken load must not paint team 3 over team 7.");
		cut.Find("[data-testid=roster]").QuerySelectorAll("li").Length.ShouldBe(53);
	}

	[Fact]
	public async Task Without_an_open_league_it_goes_to_the_main_menu()   // #10
	{
		GoTo($"/team/{Rival}");

		var cut = Render<TeamPage>(p => p.Add(x => x.ID, Rival));

		await cut.WaitForAssertionAsync(() => Location.ShouldBe(""), Bound);
		cut.Markup.Trim().ShouldBeEmpty();
	}

	/// <summary>Seed 42 with team 5 picked, on <paramref name="team"/>'s page once its reads have rendered the roster.</summary>
	private async Task<IRenderedComponent<TeamPage>> OpenPageAsync(int team)
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		GoTo($"/team/{team}");
		var cut = Render<TeamPage>(p => p.Add(x => x.ID, team));
		await cut.WaitForElementAsync("[data-testid=roster]", Bound);   // read off the thread
		return cut;
	}

	private async Task<TeamSummaryDto> SummaryAsync(int team) =>
		(await Queries.GetTeamSummaryAsync(new TeamID(team), Ct)).ShouldNotBeNull();

	/// <summary>The value of the cap tile labelled <paramref name="label"/>.</summary>
	private static string Tile(IRenderedComponent<TeamPage> cut, string label) =>
		Squash(cut.Find("[data-testid=cap-tiles]").QuerySelectorAll(".gfo-stat")
			.Single(t => Squash(t.QuerySelector(".gfo-stat-label")!.TextContent) == label)
			.QuerySelector(".gfo-stat-value")!.TextContent);

	private static int Shown(PerceivedRating rating) => OverallCalculator.Display(rating.Estimate);

	// F-02 §8's words, written out here so a change to the page's map shows up
	private static string RoofText(Roof roof) => roof switch
	{
		Roof.Open => "Open air",
		Roof.Dome => "Dome",
		Roof.Retractable => "Retractable roof",
		_ => throw new ArgumentOutOfRangeException(nameof(roof), roof, null),
	};

	private static string Squash(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

	protected override async ValueTask DisposeAsyncCore()
	{
		Gate.Release();   // a test that failed while a read was held doesn't leave it waiting
		await base.DisposeAsyncCore();
	}
}

/// <summary>
/// The app's reader, which can hold the next team-summary read after it has run: the read sees the save as it was, and
/// its result reaches the page only when the test releases it. Every other read passes straight through.
/// </summary>
internal sealed class TeamGate(ISaveReader inner) : ISaveReader
{
	private TaskCompletionSource _release = new(TaskCreationOptions.RunContinuationsAsynchronously);
	private TaskCompletionSource _held = new(TaskCreationOptions.RunContinuationsAsynchronously);
	private int _armed;

	/// <summary>Waits, at most 10 s, until the held read has run and waits for <see cref="Release"/>.</summary>
	public async Task HeldAsync(CancellationToken cancellationToken)
	{
#pragma warning disable VSTHRD003 // The gate's own signal, which QueryAsync sets; nothing here needs a synchronization context.
		await _held.Task.WaitAsync(TimeSpan.FromSeconds(10), cancellationToken);
#pragma warning restore VSTHRD003
	}

	/// <summary>Holds the next team-summary read once it has run.</summary>
	public void HoldNext()
	{
		_release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		_held = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		Volatile.Write(ref _armed, 1);
	}

	public void Release() => _release.TrySetResult();

	public async Task<T> QueryAsync<T>(Func<ILeagueReadDb, CancellationToken, Task<T>> query, CancellationToken cancellationToken = default)
	{
		var result = await inner.QueryAsync(query, cancellationToken);
		if (typeof(T) == typeof(TeamSummaryDto) && Interlocked.Exchange(ref _armed, 0) == 1)
		{
			_held.TrySetResult();
#pragma warning disable VSTHRD003 // The gate's own signal, which the test sets; nothing here needs a synchronization context.
			await _release.Task;
#pragma warning restore VSTHRD003
		}

		return result;
	}
}
