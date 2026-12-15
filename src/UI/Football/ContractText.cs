using System.Globalization;
using GridironFrontOffice.Application.Players;
using GridironFrontOffice.UI.Components.Formatting;

namespace GridironFrontOffice.UI.Football;

/// <summary>
/// A contract's words (S-006, F-12 §8): the Player page's heading, its sentence (also the peek's line, S-007) and its
/// table from this season on. Money goes through <see cref="Money.Format"/>, the same in every culture.
/// </summary>
public static class ContractText
{
	/// <summary>"Contract · 2024–2027": the season it was signed to its last, or one season alone ("Contract · 2026").</summary>
	public static string Heading(ContractSummaryDto contract)
	{
		var last = contract.SignedSeason + contract.Years - 1;
		return last == contract.SignedSeason
			? string.Create(CultureInfo.InvariantCulture, $"Contract · {contract.SignedSeason}")
			: string.Create(CultureInfo.InvariantCulture, $"Contract · {contract.SignedSeason}–{last}");
	}

	/// <summary>"3 years left · $12.4M APY · cap hit this season $14.1M · $9.0M guaranteed remaining" ("1 year left", "$0 guaranteed remaining").</summary>
	public static string Line(ContractSummaryDto contract)
	{
		var years = contract.YearsLeft == 1 ? "year" : "years";
		return string.Create(CultureInfo.InvariantCulture,
			$"{contract.YearsLeft} {years} left · {Money.Format(contract.Apy)} APY · cap hit this season {Money.Format(contract.CapHit)} · {Money.Format(contract.GuaranteedLeft)} guaranteed remaining");
	}

	/// <summary>
	/// The table's seasons: this season and the ones left, the last <see cref="ContractSummaryDto.YearsLeft"/> of its
	/// seasons. The read model counts those from this season and orders the seasons by season (D-102 #3).
	/// </summary>
	public static IReadOnlyList<ContractYearDto> Rows(ContractSummaryDto contract) => [.. contract.Seasons.TakeLast(contract.YearsLeft)];

	/// <summary>A table cell's money: "$3.0M", or "—" for $0.</summary>
	public static string Cell(long dollars) => dollars == 0 ? "—" : Money.Format(dollars);
}
