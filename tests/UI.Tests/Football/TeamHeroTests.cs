using System.Globalization;
using System.Text.RegularExpressions;
using Bunit;
using GridironFrontOffice.Application.Leagues;
using GridironFrontOffice.Core.IDs;
using GridironFrontOffice.Core.Leagues;
using GridironFrontOffice.UI.Components.Theming;
using GridironFrontOffice.UI.Football;
using GridironFrontOffice.UI.Tests.TestDoubles;

namespace GridironFrontOffice.UI.Tests.Football;

/// <summary>
/// S-003 #1, #2, #11 and #12's contrast: a team's band in its own colors. The fill is the team's primary and the text
/// the on-color <c>AccentColors.OnAccent</c> picks, both inline custom properties; the crest is decorative and the
/// title the page's h1. The Team page's own tests check the band of the team in the route.
/// </summary>
public sealed partial class TeamHeroTests : BunitContext
{
	[Fact]
	public void The_band_is_the_teams_primary_with_the_on_color_for_it()   // #1
	{
		var cut = Render<TeamHero>(p => p.Add(h => h.Team, Team("#a6192e")));   // lower case in the data, as a file may have it

		var style = Style(cut);
		style["--gfo-team-fill"].ShouldBe("#A6192E");
		style["--gfo-team-on-fill"].ShouldBe(AccentColors.OnAccent("#A6192E"));
		style["--gfo-team-on-fill"].ShouldBe("#FFFFFF", "A dark red takes white text.");
	}

	[Fact]
	public void A_pale_team_takes_near_black_text()   // #1
	{
		var cut = Render<TeamHero>(p => p.Add(h => h.Team, Team("#F2C14E")));

		Style(cut)["--gfo-team-on-fill"].ShouldBe(AccentColors.OnAccent("#F2C14E"));
		Style(cut)["--gfo-team-on-fill"].ShouldNotBe("#FFFFFF", "White on a pale yellow doesn't read.");
	}

	[Fact]
	public async Task Every_shipped_teams_text_holds_4_5_to_1_on_its_fill()   // #12, the part a test can check
	{
		await using var app = new RealApp();

		foreach (var (definition, index) in app.Data.TeamSet.Teams.Select((t, i) => (t, i)))
		{
			var cut = Render<TeamHero>(p => p.Add(h => h.Team, Identity(definition, index)));

			var style = Style(cut);
			AccentColors.Contrast(style["--gfo-team-fill"], style["--gfo-team-on-fill"])
				.ShouldBeGreaterThanOrEqualTo(4.5, definition.Abbr);
		}
	}

	[Fact]
	public void It_holds_the_decorative_crest_the_title_as_h1_and_the_subtitle()   // #2
	{
		var cut = Render<TeamHero>(p => p
			.Add(h => h.Team, Team("#A6192E"))
			.Add(h => h.Subtitle, "Skyline Field · 82,500 · Open air"));

		var crest = cut.Find(".gfo-team-hero svg.gfo-team-mark");
		crest.GetAttribute("width").ShouldBe("64");
		crest.GetAttribute("aria-hidden").ShouldBe("true", "The heading beside it already names the team.");
		cut.FindAll("h1").ShouldHaveSingleItem().TextContent.ShouldBe("New York Excelsiors", "City Nickname when no Title is given.");
		cut.Find(".gfo-team-hero-subtitle").TextContent.ShouldBe("Skyline Field · 82,500 · Open air");
	}

	[Fact]
	public void There_is_no_ghost_monogram()   // #2 (the owner, 2026-12-08)
	{
		var cut = Render<TeamHero>(p => p.Add(h => h.Team, Team("#A6192E")));

		// The crest's own monogram is the only place the letters appear
		var outsideTheCrest = cut.FindAll(".gfo-team-hero *").Where(e => e.Closest("svg") is null);
		outsideTheCrest.ShouldNotContain(e => e.TextContent.Trim() == "NY", "The band's letters are the crest's, nothing else.");
	}

	[Fact]
	public void Title_kicker_heading_id_and_child_content_are_passed_through()
	{
		var cut = Render<TeamHero>(p => p
			.Add(h => h.Team, Team("#A6192E"))
			.Add(h => h.Title, "Roster")
			.Add(h => h.Kicker, "Heritage Conference · East")
			.Add(h => h.HeadingID, "roster-heading")
			.AddChildContent("<span class=\"chips\">OVR 74</span>"));

		var heading = cut.Find("h1");
		heading.TextContent.ShouldBe("Roster");
		heading.GetAttribute("id").ShouldBe("roster-heading");
		cut.Find(".gfo-team-hero-kicker").TextContent.ShouldBe("Heritage Conference · East");
		cut.Find(".gfo-team-hero-right .chips").TextContent.ShouldBe("OVR 74");
	}

	[Fact]
	public void It_renders_the_same_under_de_DE()   // #11
	{
		var english = Markup(new CultureInfo("en-US"));
		var german = Markup(new CultureInfo("de-DE"));

		german.ShouldBe(english, "No number in the band or its crest may follow the culture.");
	}

	/// <summary>The band's markup under <paramref name="culture"/>, with the crest's random clip-path id masked.</summary>
	private string Markup(CultureInfo culture)
	{
		var (current, ui) = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
		try
		{
			CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = culture;
			var cut = Render<TeamHero>(p => p
				.Add(h => h.Team, Team("#A6192E"))
				.Add(h => h.Kicker, "Heritage Conference · East")
				.Add(h => h.Subtitle, "Skyline Field · 82,500 · Open air"));
			return ClipID().Replace(cut.Markup, "gfo-crest-*");
		}
		finally
		{
			(CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = (current, ui);
		}
	}

	/// <summary>The band's inline custom properties, by name.</summary>
	private static Dictionary<string, string> Style(IRenderedComponent<TeamHero> cut) =>
		cut.Find("header.gfo-team-hero").GetAttribute("style").ShouldNotBeNull()
			.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			.Select(d => d.Split(':', 2, StringSplitOptions.TrimEntries))
			.ToDictionary(d => d[0], d => d[1], StringComparer.Ordinal);

	private static TeamIdentityDto Team(string primary) =>
		new(new TeamID(1), "NYX", "New York", "Excelsiors", primary, "#2B2E34", "#C9CDD2", CrestShape.Shield, "NY",
			CrestStripe.TwinBars);

	// As LeagueWriter numbers them: in the team set's order, from 1
	private static TeamIdentityDto Identity(TeamDefinition t, int index) => new(new TeamID(index + 1), t.Abbr, t.City,
		t.Nickname, t.Colors.Primary, t.Colors.Secondary, t.Colors.Accent, t.Crest.Shape, t.Crest.Monogram, t.Crest.Stripe);

	[GeneratedRegex("gfo-crest-[0-9a-f]+")]
	private static partial Regex ClipID();
}
