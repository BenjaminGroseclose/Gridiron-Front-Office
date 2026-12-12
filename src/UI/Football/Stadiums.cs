using System.Globalization;
using GridironFrontOffice.Core.Leagues;

namespace GridironFrontOffice.UI.Football;

/// <summary>A team's stadium as the screens name it (F-02 §8). The roof's enum names aren't display text.</summary>
public static class Stadiums
{
	public static string Text(this Roof roof) => roof switch
	{
		Roof.Open => "Open air",
		Roof.Dome => "Dome",
		Roof.Retractable => "Retractable roof",
		_ => throw new ArgumentOutOfRangeException(nameof(roof), roof, null),
	};

	/// <summary>"Skyline Field · 82,500 · Open air": the same in every culture, as Money's amounts are.</summary>
	public static string Line(string name, int capacity, Roof roof) =>
		string.Create(CultureInfo.InvariantCulture, $"{name} · {capacity:#,0} · {roof.Text()}");
}
