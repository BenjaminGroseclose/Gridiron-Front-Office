using System.Globalization;
using GridironFrontOffice.Core.Players;
using GridironFrontOffice.UI.Football;

namespace GridironFrontOffice.UI.Tests.Football;

/// <summary>
/// S-005 #4 and #5: a player's words. Every attribute, group, measurable, trait and level has a name of its own, each map
/// throws on a value it doesn't know, and each measurable carries its unit, with decimals in the current culture.
/// </summary>
public sealed class PlayerTextTests
{
	[Fact]
	public void Every_attribute_has_a_name_of_its_own()   // #4
	{
		var names = Enum.GetValues<PlayerAttribute>().Select(a => a.Text()).ToList();

		names.ShouldAllBe(n => !string.IsNullOrWhiteSpace(n));
		names.Distinct().Count().ShouldBe(42);
		PlayerAttribute.ThrowOnTheRun.Text().ShouldBe("Throw on the run");
		PlayerAttribute.PassRushPower.Text().ShouldBe("Pass rush (power)");
		PlayerAttribute.ShortAccuracy.Text().ShouldBe("Short accuracy");
	}

	[Fact]
	public void Every_group_measurable_trait_and_level_has_a_name_of_its_own()   // #4
	{
		Distinct(Enum.GetValues<AttributeGroup>().Select(g => g.Text()), 8);
		Distinct(Enum.GetValues<Measurable>().Select(m => m.Text()), 11);
		Distinct(Enum.GetValues<PersonalityTrait>().Select(t => t.Text()), 6);

		AttributeGroup.BallCarrying.Text().ShouldBe("Ball carrying");
		AttributeGroup.SpecialTeams.Text().ShouldBe("Special teams");
		Measurable.Forty.Text().ShouldBe("40-yard dash");
		PersonalityTrait.WorkEthic.Text().ShouldBe("Work ethic");
		Enum.GetValues<TraitLevel>().Select(l => l.Text()).ShouldBe(["Low", "Average", "High"]);
	}

	[Fact]
	public void Each_map_throws_on_a_value_it_does_not_know()   // #4
	{
		Should.Throw<ArgumentOutOfRangeException>(() => ((PlayerAttribute)999).Text());
		Should.Throw<ArgumentOutOfRangeException>(() => ((AttributeGroup)999).Text());
		Should.Throw<ArgumentOutOfRangeException>(() => ((Measurable)999).Text());
		Should.Throw<ArgumentOutOfRangeException>(() => ((PersonalityTrait)999).Text());
		Should.Throw<ArgumentOutOfRangeException>(() => ((TraitLevel)999).Text());
		Should.Throw<ArgumentOutOfRangeException>(() => PlayerText.Measurable((Measurable)999, 1));
	}

	[Theory]
	[InlineData(Measurable.Height, 74.0, "6'2\"")]
	[InlineData(Measurable.Height, 74.49, "6'2\"")]
	[InlineData(Measurable.Height, 74.5, "6'3\"")]    // rounded to the inch, half up
	[InlineData(Measurable.Height, 71.6, "6'0\"")]    // the inch rounds into the next foot
	[InlineData(Measurable.Weight, 244.6, "245 lb")]
	[InlineData(Measurable.Forty, 4.519, "4.52 s")]
	[InlineData(Measurable.Forty, 4.5, "4.50 s")]     // always two decimals
	[InlineData(Measurable.TenSplit, 1.6, "1.60 s")]
	[InlineData(Measurable.ThreeCone, 7.13, "7.13 s")]
	[InlineData(Measurable.Shuttle, 4.3, "4.30 s")]
	[InlineData(Measurable.Bench, 22.4, "22 reps")]
	[InlineData(Measurable.Bench, 1.2, "1 rep")]
	[InlineData(Measurable.Vertical, 33.46, "33.5 in")]
	[InlineData(Measurable.ArmLength, 32.0, "32.0 in")]   // always one decimal
	[InlineData(Measurable.HandSize, 9.62, "9.6 in")]
	[InlineData(Measurable.BroadJump, 113.0, "9'5\"")]
	[InlineData(Measurable.BroadJump, 119.6, "10'0\"")]
	public void Each_measurable_is_written_with_its_unit(Measurable measurable, double value, string expected)   // #5
	{
		InCulture("en-US", () => PlayerText.Measurable(measurable, value)).ShouldBe(expected);
	}

	[Theory]
	[InlineData(Measurable.Forty, 4.5, "4,50 s")]
	[InlineData(Measurable.Vertical, 33.46, "33,5 in")]
	[InlineData(Measurable.HandSize, 9.62, "9,6 in")]
	[InlineData(Measurable.Height, 74.0, "6'2\"")]
	[InlineData(Measurable.Weight, 1244.6, "1245 lb")]   // no thousands separator in any culture
	public void Decimals_follow_the_current_culture(Measurable measurable, double value, string expected)   // #5
	{
		InCulture("de-DE", () => PlayerText.Measurable(measurable, value)).ShouldBe(expected);
	}

	private static void Distinct(IEnumerable<string> names, int count)
	{
		var list = names.ToList();
		list.ShouldAllBe(n => !string.IsNullOrWhiteSpace(n));
		list.Distinct().Count().ShouldBe(count);
	}

	private static string InCulture(string name, Func<string> format)
	{
		var (current, ui) = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
		try
		{
			CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = new CultureInfo(name);
			return format();
		}
		finally
		{
			(CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = (current, ui);
		}
	}
}
