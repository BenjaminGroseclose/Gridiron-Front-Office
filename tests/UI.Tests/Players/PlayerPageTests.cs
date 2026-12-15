using System.Globalization;
using AngleSharp.Dom;
using Bunit;
using GridironFrontOffice.Application.Data;
using GridironFrontOffice.Application.Leagues;
using GridironFrontOffice.Application.Players;
using GridironFrontOffice.Core.IDs;
using GridironFrontOffice.Core.Players;
using GridironFrontOffice.UI.Components.Formatting;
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
/// <c>AttributeGroupsTests</c> and <c>PlayerTextTests</c>; #11 is the pane's. S-020 marks the groups the player's position weighs, and S-022 hides the others until "Show all". S-019 laid the page out, S-022 puts
/// the ratings in one column beside the facts, and S-006 adds the contract at its foot, whose words are
/// <c>ContractTextTests</c>'.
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

	// ---- #2 Ratings (S-019 #1, S-022 #3: one column of groups, in F-03 §4.2's order) ----

	[Fact]
	public async Task The_ratings_are_one_column_of_groups_each_attribute_a_named_bar()   // S-019 #1, S-022 #3
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var player = await DetailAsync((await FirstOnAsync(Rival)).PlayerID);
		var cut = await RenderPageAsync(player.Row.PlayerID);
		await ToggleAsync(cut);   // S-022: every group, not just the counted ones

		GroupsOf(cut).ShouldBe(Enum.GetValues<AttributeGroup>().Select(g => g.ToString()), "Every group, in F-03 §4.2's order.");
		cut.Find("[data-testid=ratings]").Children.ShouldAllBe(c => c.LocalName == "section", "One column: the groups with no wrappers.");

		foreach (var section in cut.FindAll("[data-testid=ratings] section[data-group]"))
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

	// ---- S-020 The groups that matter for the position ----

	[Theory]
	[InlineData(Position.QB, new[] { AttributeGroup.Physical, AttributeGroup.Mental, AttributeGroup.Passing, AttributeGroup.BallCarrying })]
	[InlineData(Position.K, new[] { AttributeGroup.Physical, AttributeGroup.Mental, AttributeGroup.SpecialTeams })]
	public async Task Counted_groups_show_their_average_and_the_rest_are_not_used_at_the_position(Position position, AttributeGroup[] counted)   // S-020 #1 to #3
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var player = await FindAsync(d => d.Row.Position == position, $"a rostered {position}");
		var cut = await RenderPageAsync(player.Row.PlayerID);
		await ToggleAsync(cut);   // S-022: the others show only on demand

		foreach (var section in cut.FindAll("[data-testid=ratings] section[data-group]"))
		{
			var group = Enum.Parse<AttributeGroup>(section.GetAttribute("data-group")!);
			var members = AttributeGroups.Members(group);
			var bars = section.QuerySelectorAll(".gfo-rating-bar");
			var text = Squash(section.TextContent);
			if (counted.Contains(group))
			{
				section.GetAttribute("data-counted").ShouldBe("true", $"{group} counts at {position}.");
				// The plain average of the shown ratings, rounded like any rating, in its tier's chip
				var average = OverallCalculator.Display(members.Average(a => (double)Shown(player.Attributes[a])));
				var chip = section.QuerySelectorAll("[data-testid=group-average]").ShouldHaveSingleItem();
				Squash(chip.TextContent).ShouldBe(average.ToString(CultureInfo.InvariantCulture), $"{group}'s average");
				chip.ClassList.ShouldContain($"gfo-tier-{RatingTiers.Of(average).Token()}");
				text.ShouldContain($"Avg {average}");
				text.ShouldNotContain("Not used");
				bars.ShouldAllBe(b => !b.ClassList.Contains("is-muted"), $"{group}'s bars are in full color.");
			}
			else
			{
				section.GetAttribute("data-counted").ShouldBe("false", $"{group} doesn't count at {position}.");
				section.QuerySelectorAll("[data-testid=group-average]").ShouldBeEmpty();
				text.ShouldContain($"Not used at {position}");
				bars.ShouldAllBe(b => b.ClassList.Contains("is-muted"), $"{group}'s bars are muted.");
			}
		}

		cut.FindAll("[data-testid=ratings] section[data-counted=true]").Count.ShouldBe(counted.Length);
		cut.FindAll("[data-testid=ratings] section[data-group]").Count.ShouldBe(8);
	}

	// ---- S-022 The others hidden until "Show all" ----

	[Theory]
	[InlineData(Position.QB, new[] { AttributeGroup.Physical, AttributeGroup.Mental, AttributeGroup.Passing, AttributeGroup.BallCarrying })]
	[InlineData(Position.K, new[] { AttributeGroup.Physical, AttributeGroup.Mental, AttributeGroup.SpecialTeams })]
	public async Task Only_the_counted_groups_show_until_show_all(Position position, AttributeGroup[] counted)   // S-022 #1 to #3
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var player = await FindAsync(d => d.Row.Position == position, $"a rostered {position}");
		var cut = await RenderPageAsync(player.Row.PlayerID);
		var shown = counted.Sum(g => AttributeGroups.Members(g).Count);

		// #1: only the counted groups, in order
		GroupsOf(cut).ShouldBe(counted.Select(g => g.ToString()), $"A {position} opens on the groups his OVR weighs.");
		cut.FindAll("[data-testid=ratings] section[data-counted=false]").ShouldBeEmpty("The others aren't in the page.");
		cut.FindAll("[data-testid=ratings] .gfo-rating-bar").Count.ShouldBe(shown);
		Squash(cut.Find("[data-testid=ratings-count]").TextContent).ShouldBe($"{shown} of 42 attributes");
		Squash(cut.Find("[data-testid=ratings-toggle]").TextContent).ShouldBe("Show all");

		// #2: pressed, every group, the others muted
		await ToggleAsync(cut);
		GroupsOf(cut).ShouldBe(Enum.GetValues<AttributeGroup>().Select(g => g.ToString()), "Every group, in order.");
		cut.FindAll("[data-testid=ratings] section[data-counted=false]").Count.ShouldBe(8 - counted.Length);
		cut.FindAll("[data-testid=ratings] .gfo-rating-bar").Count.ShouldBe(42);
		Squash(cut.Find("[data-testid=ratings-count]").TextContent).ShouldBe("42 of 42 attributes");
		Squash(cut.Find("[data-testid=ratings-toggle]").TextContent).ShouldBe("Hide unused");

		// Pressed again, hidden again
		await ToggleAsync(cut);
		GroupsOf(cut).ShouldBe(counted.Select(g => g.ToString()));
		Squash(cut.Find("[data-testid=ratings-count]").TextContent).ShouldBe($"{shown} of 42 attributes");
		Squash(cut.Find("[data-testid=ratings-toggle]").TextContent).ShouldBe("Show all");
	}

	private static Task ToggleAsync(IRenderedComponent<PlayerPage> cut) => cut.Find("[data-testid=ratings-toggle]").ClickAsync(new());

	private static string[] GroupsOf(IRenderedComponent<PlayerPage> cut) =>
		[.. cut.Find("[data-testid=ratings]").QuerySelectorAll("section[data-group]").Select(s => s.GetAttribute("data-group") ?? "")];

	// ---- S-019 #2, S-022 #3 The facts beside the ratings ----

	[Fact]
	public async Task The_facts_stack_beside_the_ratings()   // S-019 #2, S-022 #3
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var player = await FirstOnAsync(Yours);
		var cut = await RenderPageAsync(player.PlayerID);

		var facts = cut.Find("[data-testid=player-facts]");
		facts.QuerySelectorAll("dl[data-testid]").Select(d => d.GetAttribute("data-testid")).ShouldBe(["measurables", "bio", "personality"]);
		facts.QuerySelector("[data-testid=ratings]").ShouldBeNull("The ratings are their own card, beside the facts.");
		facts.ParentElement.ShouldNotBeNull().ClassList.ShouldContain("gfo-player-body", "The facts are the body's second column.");
		cut.Find("[data-testid=ratings]").Closest(".gfo-player-body").ShouldBe(facts.ParentElement, "The ratings are its first.");

		// One query, so both come from the same render, in document order
		cut.FindAll("[data-testid=ratings], [data-testid=player-facts]").Select(e => e.GetAttribute("data-testid"))
			.ShouldBe(["ratings", "player-facts"], "The ratings on the left, then the facts.");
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

	// ---- S-006 The contract ----

	[Fact]
	public async Task The_contract_is_its_span_the_sentence_and_a_row_per_season_left()   // S-006 #2, #3
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		// A season already past, two or more left, a bonus in each, and both a $0 and a guaranteed season left: the rows
		// must start at this season, and no two money columns can trade places unseen
		var player = await FindAsync(d => d.Contract is { } c && c.Seasons.Count > c.YearsLeft && c.YearsLeft >= 2
			&& Left(c).All(s => s.ProratedBonus > 0) && Left(c).Any(s => s.GuaranteedAmount == 0) && Left(c).Any(s => s.GuaranteedAmount > 0),
			"a deal with a past season, a bonus, and both a $0 and a guaranteed season left");
		var contract = player.Contract.ShouldNotBeNull();
		var cut = await RenderPageAsync(player.Row.PlayerID);

		var card = cut.Find("[data-testid=contract]");
		var text = Squash(card.TextContent);
		text.ShouldStartWith($"Contract · {contract.SignedSeason}–{contract.SignedSeason + contract.Years - 1}", Case.Sensitive, "The deal's span.");
		text.ShouldContain("This season on");
		text.ShouldContain($"{contract.YearsLeft} years left · {Money.Format(contract.Apy)} APY · cap hit this season {Money.Format(contract.CapHit)} · "
			+ $"{Money.Format(contract.GuaranteedLeft)} guaranteed remaining");

		var table = card.QuerySelectorAll("table").ShouldHaveSingleItem();
		table.QuerySelectorAll("thead th").Select(h => Squash(h.TextContent)).ShouldBe(["Season", "Base", "Bonus (prorated)", "Guaranteed", "Cap hit"]);
		var rows = table.QuerySelectorAll("tbody tr").Select(r => string.Join(" | ", r.QuerySelectorAll("td").Select(d => Squash(d.TextContent))));
		rows.ShouldBe(Left(contract).Select(s => string.Join(" | ",
			s.Season.ToString(CultureInfo.InvariantCulture), Dollars(s.BaseSalary), Dollars(s.ProratedBonus), Dollars(s.GuaranteedAmount), Dollars(s.CapHit))),
			"This season and the ones left, each with its money, and a dash for $0.");
	}

	[Fact]
	public async Task The_contract_comes_last_after_the_facts()   // S-006 #4
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var player = await FirstOnAsync(Yours);
		var cut = await RenderPageAsync(player.PlayerID);

		// One query, so all three come from the same render, in document order
		cut.FindAll("[data-testid=ratings], [data-testid=player-facts], [data-testid=contract]").Select(e => e.GetAttribute("data-testid"))
			.ShouldBe(["ratings", "player-facts", "contract"]);
		cut.Find("[data-testid=player-facts]").QuerySelector("[data-testid=contract]").ShouldBeNull("The contract is its own card, under the facts' row.");
	}

	[Fact]
	public async Task A_free_agent_has_no_contract()   // S-006 #5
	{
		await OpenLeagueAsync(_seed.League);
		await PickAsync(Yours);
		var agent = (await Players.GetLeaguePlayersAsync(Ct)).First(p => p.TeamID is null);
		var cut = await RenderPageAsync(agent.PlayerID);

		cut.FindAll("[data-testid=contract]").ShouldBeEmpty();
		Squash(cut.Markup).ShouldNotContain("APY");
	}

	/// <summary>This season and the ones left, by the seed's own season rather than the read model's count.</summary>
	private IEnumerable<ContractYearDto> Left(ContractSummaryDto contract) => contract.Seasons.Where(s => s.Season >= _seed.League.Season);

	/// <summary>A table cell's money, as S-006 #3 writes it.</summary>
	private static string Dollars(long dollars) => dollars == 0 ? "—" : Money.Format(dollars);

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
		var bars = (await DetailAsync(second.PlayerID)).CountedGroups.Sum(g => AttributeGroups.Members(g).Count);   // S-022: his counted groups
		var cut = await RenderPageAsync(first.PlayerID);

		cut.Render(p => p.Add(x => x.ID, second.PlayerID.Value));   // the router reuses the page and sets its new id

		await cut.WaitForAssertionAsync(() => Squash(cut.Find("h1").TextContent).ShouldBe($"{second.FirstName} {second.LastName}"), Bound);
		await cut.WaitForAssertionAsync(() => cut.FindAll("[data-testid=ratings] .gfo-rating-bar").Count.ShouldBe(bars), Bound);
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
