namespace GridironFrontOffice.Core.Players;

/// <summary>Each attribute's group, as F-03 §4.2 sorts them (the Player page shows them in this order).</summary>
public static class AttributeGroups
{
	/// <summary>The group <paramref name="attribute"/> belongs to.</summary>
	public static AttributeGroup Of(this PlayerAttribute attribute) => attribute switch
	{
		PlayerAttribute.Speed or PlayerAttribute.Acceleration or PlayerAttribute.Agility or PlayerAttribute.Strength
			or PlayerAttribute.Stamina or PlayerAttribute.Toughness => AttributeGroup.Physical,
		PlayerAttribute.Awareness or PlayerAttribute.Discipline => AttributeGroup.Mental,
		PlayerAttribute.ArmStrength or PlayerAttribute.ShortAccuracy or PlayerAttribute.MediumAccuracy
			or PlayerAttribute.DeepAccuracy or PlayerAttribute.ThrowOnTheRun or PlayerAttribute.PocketPresence
			or PlayerAttribute.DecisionMaking => AttributeGroup.Passing,
		PlayerAttribute.BallSecurity or PlayerAttribute.Vision or PlayerAttribute.Elusiveness
			or PlayerAttribute.BreakTackle => AttributeGroup.BallCarrying,
		PlayerAttribute.Hands or PlayerAttribute.RouteRunning or PlayerAttribute.Release
			or PlayerAttribute.ContestedCatch => AttributeGroup.Receiving,
		PlayerAttribute.PassBlock or PlayerAttribute.RunBlock or PlayerAttribute.LeadBlock => AttributeGroup.Blocking,
		PlayerAttribute.PassRushPower or PlayerAttribute.PassRushFinesse or PlayerAttribute.BlockShedding
			or PlayerAttribute.Tackling or PlayerAttribute.Pursuit or PlayerAttribute.HitPower or PlayerAttribute.ManCoverage
			or PlayerAttribute.ZoneCoverage or PlayerAttribute.Press or PlayerAttribute.BallSkills => AttributeGroup.Defense,
		PlayerAttribute.KickPower or PlayerAttribute.KickAccuracy or PlayerAttribute.PuntPower or PlayerAttribute.PuntAccuracy
			or PlayerAttribute.Return or PlayerAttribute.SnapAccuracy => AttributeGroup.SpecialTeams,
		_ => throw new ArgumentOutOfRangeException(nameof(attribute), attribute, null),
	};

	/// <summary>A group's attributes in the table's order (the enum's).</summary>
	public static IReadOnlyList<PlayerAttribute> Members(AttributeGroup group) =>
		[.. Enum.GetValues<PlayerAttribute>().Where(a => a.Of() == group)];
}
