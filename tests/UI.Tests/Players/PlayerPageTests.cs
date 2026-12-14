using System.Globalization;
using AngleSharp.Dom;
using Bunit;
using GridironFrontOffice.Application.Data;
using GridironFrontOffice.Application.Leagues;
using GridironFrontOffice.Application.Players;
using GridironFrontOffice.Core.IDs;
using GridironFrontOffice.Core.Players;
using GridironFrontOffice.UI.Components.Theming;
using GridironFrontOffice.UI.Football;
using GridironFrontOffice.UI.Menu;
using GridironFrontOffice.UI.Players;
using GridironFrontOffice.UI.Tests.State;
using GridironFrontOffice.UI.Tests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GridironFrontOffice.UI.Tests.Players;

/// <summary>
/// S-005: a player's page at /player/{id}, on a real seed-42 save with team 5 picked unless a test says otherwise. The
/// band, the ratings by group, the measurables, the bio and the personality, each checked against the player's own
/// detail read; an unknown id; and the page reused from one player to the next, with a load the next id overtook dropped
/// (the reader sits behind a <see cref="ReadGate{THeld}"/> on the detail). #3, #4 and #5's formats are
/// <c>AttributeGroupsTests</c> and <c>PlayerTextTests</c>; #11 is the pane's.
/// </summary>
public sealed class PlayerPageTests : RealScreenContext, IClassFixture<GeneratedSeed42>
{
	private const int Yours = 5;
	private const int Rival = 12;

	private readonly GeneratedSeed42 _seed;

	public PlayerPageTests(GeneratedSeed42 seed)
	{
		_seed = seed;

		// The app's reader, behind the gate: SaveReader is Infrastructure's own, so it's built from its registration
		var reader = Services.Single(s => s.ServiceType == typeof(ISaveReader));
		Services.Replace(ServiceDescriptor.Singleton<ISaveReader>(sp =>
			new ReadGate<PlayerDetailDto>((ISaveReader)ActivatorUtilities.CreateInstance(sp, reader.ImplementationType!))));
	}

	private ReadGate<PlayerDetailDto> Gate => (ReadGate<PlayerDetailDto>)Services.GetRequiredService<ISaveReader>();

	private PlayerQueries Players => Services.GetRequiredService<PlayerQueries>();

	// ---- #1 The band ----

	[Theory]
	[InlineData(Yours)]
	[InlineData(Rival)]
	public async Task The_band_is_the_players_team_with_the_name_pill_number_and_team_link(int team)   // #1
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var player = await FirstOnAsync(team);
		var cut = await RenderPageAsync(player.PlayerID);
		var identity = await IdentityAsync(new TeamID(team));

		var band = cut.Find("header.gfo-team-hero");
		var fill = AccentColors.Normalize(identity.PrimaryColor);
		band.GetAttribute("style").ShouldNotBeNull().ShouldContain($"--gfo-team-fill: {fill}");
		band.QuerySelector("svg.gfo-team-mark").ShouldNotBeNull("The team's crest.");
		Squash(cut.FindAll("h1").ShouldHaveSingleItem().TextContent).ShouldBe($"{player.FirstName} {player.LastName}");
		Squash(band.QuerySelector(".gfo-position-pill").ShouldNotBeNull().TextContent).ShouldBe(player.Position.ToString());
		Squash(band.QuerySelector(".gfo-player-number").ShouldNotBeNull().TextContent).ShouldBe($"#{player.JerseyNumber}");
		var link = band.QuerySelectorAll("a[href]").ShouldHaveSingleItem();
		link.GetAttribute("href").ShouldBe(Routes.Team(new TeamID(team)));
		Squash(link.TextContent).ShouldBe($"{identity.City} {identity.Nickname}");
	}

	[Fact]
	public async Task The_chips_are_the_OVR_then_the_potential()   // #1
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var player = await FirstOnAsync(Yours);
		var cut = await RenderPageAsync(player.PlayerID);

		var chips = cut.Find("header.gfo-team-hero [data-testid=player-chips]").QuerySelectorAll(".gfo-tier-chip");
		chips.Length.ShouldBe(2);
		Squash(chips[0].TextContent).ShouldBe(Shown(player.Overall).ToString(CultureInfo.InvariantCulture));
		Squash(chips[1].TextContent).ShouldBe(player.Potential.Grade.Text());
	}

	[Fact]
	public async Task A_free_agents_band_is_neutral_with_no_crest_and_no_team()   // #1
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var agent = (await Players.GetLeaguePlayersAsync(Ct)).First(p => p.TeamID is null);
		var cut = await RenderPageAsync(agent.PlayerID);

		var band = cut.Find("header.gfo-team-hero");
		(band.GetAttribute("style") ?? "").ShouldNotContain("--gfo-team-fill", Case.Sensitive, "No team, no team colors.");
		band.QuerySelector("svg.gfo-team-mark").ShouldBeNull();
		band.QuerySelectorAll("a[href]").ShouldBeEmpty();
		Squash(band.TextContent).ShouldContain("Free agent");
		Squash(cut.Find("h1").TextContent).ShouldBe($"{agent.FirstName} {agent.LastName}");
	}

	// ---- #2 Ratings ----

	[Fact]
	public async Task The_ratings_are_the_eight_groups_in_order_each_attribute_a_named_bar()   // #2
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var player = await DetailAsync((await FirstOnAsync(Rival)).PlayerID);
		var cut = await RenderPageAsync(player.Row.PlayerID);

		var sections = cut.Find("[data-testid=ratings]").QuerySelectorAll("section[data-group]");
		sections.Select(s => s.GetAttribute("data-group")).ShouldBe(Enum.GetValues<AttributeGroup>().Select(g => g.ToString()));
		foreach (var section in sections)
		{
			var group = Enum.Parse<AttributeGroup>(section.GetAttribute("data-group")!);
			Squash(section.TextContent).ShouldStartWith(group.Text(), Case.Sensitive, "Each group under its name.");
			var bars = section.QuerySelectorAll(".gfo-rating-bar");
			var members = AttributeGroups.Members(group);
			bars.Select(b => b.GetAttribute("aria-label")).ShouldBe(members.Select(a => a.Text()), $"{group}'s bars");
			bars.Select(b => b.GetAttribute("aria-valuenow")).ShouldBe(
				members.Select(a => Shown(player.Attributes[a]).ToString(CultureInfo.InvariantCulture)), $"{group}'s values");
			foreach (var attribute in members)
			{
				Squash(section.TextContent).ShouldContain(attribute.Text(), Case.Sensitive, "The name shows beside the bar.");
			}
		}

		cut.FindAll("[data-testid=ratings] .gfo-rating-bar").Count.ShouldBe(42);
	}

	// ---- #5 Measurables ----

	[Fact]
	public async Task The_measurables_are_written_with_their_units_in_the_enums_order()   // #5
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var player = await DetailAsync((await FirstOnAsync(Yours)).PlayerID);
		var cut = await RenderPageAsync(player.Row.PlayerID);

		var (labels, values) = Pairs(cut, "measurables");
		labels.ShouldBe(Enum.GetValues<Measurable>().Select(m => m.Text()));
		values.ShouldBe(Enum.GetValues<Measurable>().Select(m => PlayerText.Measurable(m, player.Measurables[m])));
	}

	[Fact]
	public async Task The_measurables_follow_the_current_culture()   // #5
	{
		var (current, ui) = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
		try
		{
			CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = new CultureInfo("de-DE");
			await OpenLeagueAsync(_seed.League);
			await PickAsync(Yours);
			var player = await DetailAsync((await FirstOnAsync(Yours)).PlayerID);
			var cut = await RenderPageAsync(player.Row.PlayerID);

			var forty = Value(cut, "measurables", Measurable.Forty.Text());
			forty.ShouldBe(player.Measurables[Measurable.Forty].ToString("0.00", CultureInfo.GetCultureInfo("de-DE")) + " s");
			forty.ShouldContain(",");
		}
		finally
		{
			(CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = (current, ui);
		}
	}

	// ---- #6 Bio ----

	[Fact]
	public async Task The_bio_has_age_and_birth_date_hometown_and_college()   // #6
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var player = await DetailAsync((await FirstOnAsync(Yours)).PlayerID);
		var cut = await RenderPageAsync(player.Row.PlayerID);

		Value(cut, "bio", "Age").ShouldBe($"{player.Row.Age} · born {player.BirthDate.ToString("MMM d, yyyy", CultureInfo.CurrentCulture)}");
		Value(cut, "bio", "Hometown").ShouldBe($"{player.HometownName}, {player.HometownState}");
		Value(cut, "bio", "College").ShouldBe(player.College);
	}

	[Theory]
	[InlineData(0, "Rookie")]
	[InlineData(1, "1 season")]
	[InlineData(4, "4 seasons")]
	public async Task Experience_reads_Rookie_one_season_or_its_seasons(int experience, string expected)   // #6
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var player = await FindAsync(d => d.Experience == experience, $"a player with {experience} seasons");
		var cut = await RenderPageAsync(player.Row.PlayerID);

		Value(cut, "bio", "Experience").ShouldBe(expected);
	}

	[Fact]
	public async Task A_drafted_players_line_names_the_season_round_pick_and_team()   // #6
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		// Round 2 or later, so the round and the overall pick can't be the same number and trade places unseen
		var player = await FindAsync(d => d.Draft is { Round: > 1 } draft && draft.Team.Value != Yours, "a player drafted by another team after round 1");
		var draft = player.Draft.ShouldNotBeNull();
		var team = await IdentityAsync(draft.Team);
		var cut = await RenderPageAsync(player.Row.PlayerID);

		var cell = Cell(cut, "bio", "Draft");
		Squash(cell.TextContent).ShouldBe($"{draft.Season} · Round {draft.Round}, pick {draft.Pick} · {team.City} {team.Nickname}");
		cell.QuerySelectorAll("a[href]").ShouldHaveSingleItem().GetAttribute("href").ShouldBe(Routes.Team(draft.Team));
	}

	[Fact]
	public async Task An_undrafted_player_says_Undrafted()   // #6
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var player = await FindAsync(d => d.Draft is null, "an undrafted player");
		var cut = await RenderPageAsync(player.Row.PlayerID);

		var cell = Cell(cut, "bio", "Draft");
		Squash(cell.TextContent).ShouldBe("Undrafted");
		cell.QuerySelectorAll("a[href]").ShouldBeEmpty();
	}

	// ---- #7 Personality ----

	[Fact]
	public async Task Your_players_personality_shows_each_traits_level()   // #7
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var player = await DetailAsync((await FirstOnAsync(Yours)).PlayerID);
		var personality = player.Personality.ShouldNotBeNull("Your own player's personality is known (D-092 #2).");
		var cut = await RenderPageAsync(player.Row.PlayerID);

		var (labels, values) = Pairs(cut, "personality");
		labels.ShouldBe(Enum.GetValues<PersonalityTrait>().Select(t => t.Text()));
		values.ShouldBe(Enum.GetValues<PersonalityTrait>().Select(t => personality[t].Text()));
	}

	[Fact]
	public async Task A_rival_players_and_a_free_agents_personality_is_Unknown()   // #7
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var rival = await FirstOnAsync(Rival);
		var agent = (await Players.GetLeaguePlayersAsync(Ct)).First(p => p.TeamID is null);

		foreach (var id in new[] { rival.PlayerID, agent.PlayerID })
		{
			var cut = await RenderPageAsync(id);
			ShouldBeUnknown(cut);
		}
	}

	[Fact]
	public async Task Before_the_pick_your_teams_player_is_Unknown()   // #7
	{
		await OpenLeagueAsync(_seed.League);   // no team picked: an outsider looks
		var player = await FirstOnAsync(Yours);
		var cut = await RenderPageAsync(player.PlayerID);

		ShouldBeUnknown(cut);
	}

	// ---- #8 to #10 ----

	[Fact]
	public async Task An_unknown_id_shows_the_empty_state_with_a_link_to_the_League_page()   // #8
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		GoTo("/player/99999");

		var cut = Render<PlayerPage>(p => p.Add(x => x.ID, 99999));

		var missing = await cut.WaitForElementAsync("[data-testid=player-missing]", Bound);
		Squash(missing.TextContent).ShouldContain("There's no player 99999 in this league");
		missing.QuerySelector("[href]").ShouldNotBeNull().GetAttribute("href").ShouldBe("/league");
		cut.FindAll("h1").ShouldHaveSingleItem("Every page has an h1 for FocusOnNavigate.");
		cut.FindAll("header.gfo-team-hero").ShouldBeEmpty();
	}

	[Fact]
	public async Task Going_from_one_player_to_another_loads_the_second()   // #9
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var first = await FirstOnAsync(Yours);
		var second = await FirstOnAsync(Rival);
		var cut = await RenderPageAsync(first.PlayerID);

		cut.Render(p => p.Add(x => x.ID, second.PlayerID.Value));   // the router reuses the page and sets its new id

		await cut.WaitForAssertionAsync(() => Squash(cut.Find("h1").TextContent).ShouldBe($"{second.FirstName} {second.LastName}"), Bound);
		await cut.WaitForAssertionAsync(() => cut.FindAll("[data-testid=ratings] .gfo-rating-bar").Count.ShouldBe(42), Bound);
	}

	[Fact]
	public async Task A_load_the_next_player_overtook_is_dropped()   // #9
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var first = await FirstOnAsync(Yours);
		var second = await FirstOnAsync(Rival);
		GoTo(Routes.Player(first.PlayerID));

		Gate.HoldNext();
		var cut = Render<PlayerPage>(p => p.Add(x => x.ID, first.PlayerID.Value));
		await Gate.HeldAsync(Ct);                                     // the first player's detail has been read and waits

		cut.Render(p => p.Add(x => x.ID, second.PlayerID.Value));      // the user moves on before it lands
		var secondName = $"{second.FirstName} {second.LastName}";
		await cut.WaitForAssertionAsync(() => Squash(cut.Find("h1").TextContent).ShouldBe(secondName), Bound);

		var renders = cut.RenderCount;
		Gate.Release();                                               // the first load lands late
		await cut.WaitForStateAsync(() => cut.RenderCount > renders, Bound);   // the page renders once its load is done

		Squash(cut.Find("h1").TextContent).ShouldBe(secondName, "The overtaken load must not paint the first player over the second.");
	}

	[Fact]
	public async Task Without_an_open_league_it_goes_to_the_main_menu()   // #10
	{
		GoTo("/player/1");

		var cut = Render<PlayerPage>(p => p.Add(x => x.ID, 1));

		await cut.WaitForAssertionAsync(() => Location.ShouldBe(""), Bound);
		cut.Markup.Trim().ShouldBeEmpty();
	}

	// ---- Helpers ----

	/// <summary>The page for <paramref name="player"/>, once its reads have rendered the ratings.</summary>
	private async Task<IRenderedComponent<PlayerPage>> RenderPageAsync(PlayerID player)
	{
		GoTo(Routes.Player(player));
		var cut = Render<PlayerPage>(p => p.Add(x => x.ID, player.Value));
		await cut.WaitForElementAsync("[data-testid=ratings]", Bound);   // read off the thread
		return cut;
	}

	private async Task<PlayerRowDto> FirstOnAsync(int team) => (await Players.GetRosterAsync(new TeamID(team), Ct))[0];

	private async Task<PlayerDetailDto> DetailAsync(PlayerID player) => (await Players.GetPlayerAsync(player, Ct)).ShouldNotBeNull();

	/// <summary>The first player on your roster, then anyone in the league, that <paramref name="match"/> takes.</summary>
	private async Task<PlayerDetailDto> FindAsync(Func<PlayerDetailDto, bool> match, string what)
	{
		foreach (var row in await Players.GetLeaguePlayersAsync(Ct))
		{
			if (row.TeamID is null)
			{
				continue;   // a rostered player, so the band has its team
			}

			var detail = await DetailAsync(row.PlayerID);
			if (match(detail))
			{
				return detail;
			}
		}

		throw new InvalidOperationException($"Seed 42 has no {what}.");
	}

	private async Task<TeamIdentityDto> IdentityAsync(TeamID team) =>
		(await Queries.GetTeamIdentitiesAsync(Ct)).Single(t => t.TeamID == team);

	/// <summary>A block's <c>dt</c>/<c>dd</c> pairs, squashed.</summary>
	private static (List<string> Labels, List<string> Values) Pairs(IRenderedComponent<PlayerPage> cut, string block)
	{
		var list = cut.Find($"dl[data-testid={block}]");
		return ([.. list.QuerySelectorAll("dt").Select(d => Squash(d.TextContent))],
			[.. list.QuerySelectorAll("dd").Select(d => Squash(d.TextContent))]);
	}

	/// <summary>The <c>dd</c> after the <c>dt</c> named <paramref name="label"/>.</summary>
	private static IElement Cell(IRenderedComponent<PlayerPage> cut, string block, string label)
	{
		var term = cut.Find($"dl[data-testid={block}]").QuerySelectorAll("dt").Single(d => Squash(d.TextContent) == label);
		var cell = term.NextElementSibling.ShouldNotBeNull();
		cell.LocalName.ShouldBe("dd");
		return cell;
	}

	private static string Value(IRenderedComponent<PlayerPage> cut, string block, string label) => Squash(Cell(cut, block, label).TextContent);

	private static void ShouldBeUnknown(IRenderedComponent<PlayerPage> cut)
	{
		var (labels, values) = Pairs(cut, "personality");
		labels.ShouldBe(Enum.GetValues<PersonalityTrait>().Select(t => t.Text()));
		values.ShouldAllBe(v => v == "Unknown");
	}

	private static int Shown(PerceivedRating rating) => OverallCalculator.Display(rating.Estimate);

	private static string Squash(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

	protected override async ValueTask DisposeAsyncCore()
	{
		Gate.Release();   // a test that failed while a read was held doesn't leave it waiting
		await base.DisposeAsyncCore();
	}
}
