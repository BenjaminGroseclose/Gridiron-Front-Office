using GridironFrontOffice.Application.Players;
using GridironFrontOffice.Core.Contracts;
using GridironFrontOffice.UI.Football;

namespace GridironFrontOffice.UI.Tests.Football;

/// <summary>
/// S-006 #1 to #3: a contract's words, from known contracts seen in the 2026 season. The heading is the deal's span, the
/// sentence is F-12 §8's, and the table runs from this season on, a $0 cell a dash. The page's use of them is
/// <c>PlayerPageTests</c>'.
/// </summary>
public sealed class ContractTextTests
{
	/// <summary>
	/// The mockup's deal: signed in 2025 for four seasons, so 2025 is past and three are left. $12.4M a year, $14.1M on
	/// this season's cap, and $9.0M of the guarantees still ahead ($6.0M this season, $3.0M the next, none in 2028).
	/// </summary>
	private static readonly ContractSummaryDto Veteran = new(ContractType.Veteran, SignedSeason: 2025, Years: 4,
		TotalValue: 49_600_000, Apy: 12_400_000, CapHit: 14_100_000, YearsLeft: 3, GuaranteedLeft: 9_000_000,
		[
			new(2025, 9_000_000, 3_000_000, 9_000_000, 12_000_000),
			new(2026, 11_100_000, 3_000_000, 6_000_000, 14_100_000),
			new(2027, 11_400_000, 3_000_000, 3_000_000, 14_400_000),
			new(2028, 5_700_000, 3_000_000, 0, 8_700_000),
		]);

	/// <summary>A one-season minimum deal signed this season: no bonus, nothing guaranteed.</summary>
	private static readonly ContractSummaryDto Minimum = new(ContractType.Minimum, SignedSeason: 2026, Years: 1,
		TotalValue: 1_100_000, Apy: 1_100_000, CapHit: 1_100_000, YearsLeft: 1, GuaranteedLeft: 0,
		[new(2026, 1_100_000, 0, 0, 1_100_000)]);

	/// <summary>A rookie deal drafted this season: four seasons, every one of them left.</summary>
	private static readonly ContractSummaryDto Rookie = new(ContractType.Rookie, SignedSeason: 2026, Years: 4,
		TotalValue: 6_000_000, Apy: 1_500_000, CapHit: 1_300_000, YearsLeft: 4, GuaranteedLeft: 2_000_000,
		[
			new(2026, 800_000, 500_000, 2_000_000, 1_300_000),
			new(2027, 1_000_000, 500_000, 0, 1_500_000),
			new(2028, 1_200_000, 500_000, 0, 1_700_000),
			new(2029, 1_300_000, 500_000, 0, 1_800_000),
		]);

	[Fact]
	public void The_line_is_F12s_sentence()   // #1
	{
		ContractText.Line(Veteran).ShouldBe("3 years left · $12.4M APY · cap hit this season $14.1M · $9.0M guaranteed remaining");
	}

	[Fact]
	public void A_last_season_reads_1_year_left_and_nothing_guaranteed_still_reads_0()   // #1
	{
		ContractText.Line(Minimum).ShouldBe("1 year left · $1.1M APY · cap hit this season $1.1M · $0 guaranteed remaining");
	}

	[Fact]
	public void The_heading_is_the_deals_span_from_its_signing_to_its_last_season()   // #2
	{
		ContractText.Heading(Veteran).ShouldBe("Contract · 2025–2028", "An en dash between the seasons.");
		ContractText.Heading(Rookie).ShouldBe("Contract · 2026–2029");
		ContractText.Heading(Minimum).ShouldBe("Contract · 2026", "One season is a season, not a span.");
	}

	[Fact]
	public void The_rows_start_at_this_season()   // #3
	{
		ContractText.Rows(Veteran).ShouldBe(Veteran.Seasons.Skip(1), "2025 is past: the table runs from 2026.");
		ContractText.Rows(Rookie).ShouldBe(Rookie.Seasons, "A deal signed this season shows every season.");
		ContractText.Rows(Minimum).ShouldBe(Minimum.Seasons);
	}

	[Theory]
	[InlineData(0, "—")]
	[InlineData(3_000_000, "$3.0M")]
	[InlineData(850_000, "$850K")]
	[InlineData(999, "$999")]
	public void A_cell_is_its_money_or_a_dash_for_nothing(long dollars, string expected)   // #3
	{
		ContractText.Cell(dollars).ShouldBe(expected);
	}
}
