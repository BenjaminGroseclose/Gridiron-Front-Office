using System.Globalization;
using GridironFrontOffice.Core.Players;

namespace GridironFrontOffice.UI.Football;

/// <summary>
/// A player's words as the screens write them (F-03 §4.2, §4.3, §4.7): the enums' names aren't display text. Each map
/// throws on a value it doesn't know, as <see cref="Phases"/> does.
/// </summary>
public static class PlayerText
{
	public static string Text(this PlayerAttribute attribute) => attribute switch
	{
		PlayerAttribute.Speed => "Speed",
		PlayerAttribute.Acceleration => "Acceleration",
		PlayerAttribute.Agility => "Agility",
		PlayerAttribute.Strength => "Strength",
		PlayerAttribute.Stamina => "Stamina",
		PlayerAttribute.Toughness => "Toughness",
		PlayerAttribute.Awareness => "Awareness",
		PlayerAttribute.Discipline => "Discipline",
		PlayerAttribute.ArmStrength => "Arm strength",
		PlayerAttribute.ShortAccuracy => "Short accuracy",
		PlayerAttribute.MediumAccuracy => "Medium accuracy",
		PlayerAttribute.DeepAccuracy => "Deep accuracy",
		PlayerAttribute.ThrowOnTheRun => "Throw on the run",
		PlayerAttribute.PocketPresence => "Pocket presence",
		PlayerAttribute.DecisionMaking => "Decision making",
		PlayerAttribute.BallSecurity => "Ball security",
		PlayerAttribute.Vision => "Vision",
		PlayerAttribute.Elusiveness => "Elusiveness",
		PlayerAttribute.BreakTackle => "Break tackle",
		PlayerAttribute.Hands => "Hands",
		PlayerAttribute.RouteRunning => "Route running",
		PlayerAttribute.Release => "Release",
		PlayerAttribute.ContestedCatch => "Contested catch",
		PlayerAttribute.PassBlock => "Pass block",
		PlayerAttribute.RunBlock => "Run block",
		PlayerAttribute.LeadBlock => "Lead block",
		PlayerAttribute.PassRushPower => "Pass rush (power)",
		PlayerAttribute.PassRushFinesse => "Pass rush (finesse)",
		PlayerAttribute.BlockShedding => "Block shedding",
		PlayerAttribute.Tackling => "Tackling",
		PlayerAttribute.Pursuit => "Pursuit",
		PlayerAttribute.HitPower => "Hit power",
		PlayerAttribute.ManCoverage => "Man coverage",
		PlayerAttribute.ZoneCoverage => "Zone coverage",
		PlayerAttribute.Press => "Press",
		PlayerAttribute.BallSkills => "Ball skills",
		PlayerAttribute.KickPower => "Kick power",
		PlayerAttribute.KickAccuracy => "Kick accuracy",
		PlayerAttribute.PuntPower => "Punt power",
		PlayerAttribute.PuntAccuracy => "Punt accuracy",
		PlayerAttribute.Return => "Return",
		PlayerAttribute.SnapAccuracy => "Snap accuracy",
		_ => throw new ArgumentOutOfRangeException(nameof(attribute), attribute, null),
	};

	public static string Text(this AttributeGroup group) => group switch
	{
		AttributeGroup.Physical => "Physical",
		AttributeGroup.Mental => "Mental",
		AttributeGroup.Passing => "Passing",
		AttributeGroup.BallCarrying => "Ball carrying",
		AttributeGroup.Receiving => "Receiving",
		AttributeGroup.Blocking => "Blocking",
		AttributeGroup.Defense => "Defense",
		AttributeGroup.SpecialTeams => "Special teams",
		_ => throw new ArgumentOutOfRangeException(nameof(group), group, null),
	};

	public static string Text(this Measurable measurable) => measurable switch
	{
		Core.Players.Measurable.Height => "Height",
		Core.Players.Measurable.Weight => "Weight",
		Core.Players.Measurable.Forty => "40-yard dash",
		Core.Players.Measurable.TenSplit => "10-yard split",
		Core.Players.Measurable.ThreeCone => "3-cone drill",
		Core.Players.Measurable.Shuttle => "Short shuttle",
		Core.Players.Measurable.Bench => "Bench press",
		Core.Players.Measurable.Vertical => "Vertical jump",
		Core.Players.Measurable.BroadJump => "Broad jump",
		Core.Players.Measurable.ArmLength => "Arm length",
		Core.Players.Measurable.HandSize => "Hand size",
		_ => throw new ArgumentOutOfRangeException(nameof(measurable), measurable, null),
	};

	public static string Text(this PersonalityTrait trait) => trait switch
	{
		PersonalityTrait.WorkEthic => "Work ethic",
		PersonalityTrait.Coachability => "Coachability",
		PersonalityTrait.Greed => "Greed",
		PersonalityTrait.Loyalty => "Loyalty",
		PersonalityTrait.Competitiveness => "Competitiveness",
		PersonalityTrait.Ego => "Ego",
		_ => throw new ArgumentOutOfRangeException(nameof(trait), trait, null),
	};

	public static string Text(this TraitLevel level) => level switch
	{
		TraitLevel.Low => "Low",
		TraitLevel.Average => "Average",
		TraitLevel.High => "High",
		_ => throw new ArgumentOutOfRangeException(nameof(level), level, null),
	};

	/// <summary>
	/// A measurable's value with its unit, in the current culture: 6'2", 245 lb, 4.52 s, 22 reps, 33.5 in, 9'5". Lengths
	/// in feet and inches and whole counts are rounded half up first, so 71.6 inches is 6'0".
	/// </summary>
	public static string Measurable(Measurable measurable, double value) => measurable switch
	{
		Core.Players.Measurable.Height or Core.Players.Measurable.BroadJump => FeetAndInches(value),
		Core.Players.Measurable.Weight => $"{Whole(value).ToString(CultureInfo.InvariantCulture)} lb",
		Core.Players.Measurable.Forty or Core.Players.Measurable.TenSplit or Core.Players.Measurable.ThreeCone
			or Core.Players.Measurable.Shuttle => $"{value.ToString("0.00", CultureInfo.CurrentCulture)} s",
		Core.Players.Measurable.Bench => Whole(value) == 1 ? "1 rep" : $"{Whole(value).ToString(CultureInfo.InvariantCulture)} reps",
		Core.Players.Measurable.Vertical or Core.Players.Measurable.ArmLength or Core.Players.Measurable.HandSize =>
			$"{value.ToString("0.0", CultureInfo.CurrentCulture)} in",
		_ => throw new ArgumentOutOfRangeException(nameof(measurable), measurable, null),
	};

	private static int Whole(double value) => (int)Math.Round(value, MidpointRounding.AwayFromZero);

	private static string FeetAndInches(double inches)
	{
		var whole = Whole(inches);
		return string.Create(CultureInfo.InvariantCulture, $"{whole / 12}'{whole % 12}\"");
	}
}
