using GridironFrontOffice.Core.Players;

namespace GridironFrontOffice.Core.Tests.Players;

/// <summary>S-005 #3: each attribute's group, as F-03 §4.2 sorts them, which is the order the Player page shows.</summary>
public sealed class AttributeGroupsTests
{
	private static readonly PlayerAttribute[] Attributes = Enum.GetValues<PlayerAttribute>();
	private static readonly AttributeGroup[] Groups = Enum.GetValues<AttributeGroup>();

	[Fact]
	public void Every_attribute_has_a_group()
	{
		foreach (var attribute in Attributes)
		{
			Enum.IsDefined(attribute.Of()).ShouldBeTrue(attribute.ToString());
		}
	}

	[Fact]
	public void The_groups_hold_6_2_7_4_4_3_10_and_6_attributes_in_the_enums_order()
	{
		Groups.Select(g => AttributeGroups.Members(g).Count).ShouldBe([6, 2, 7, 4, 4, 3, 10, 6]);

		// Read group by group, the members are the enum from Speed to SnapAccuracy: no attribute in another's place
		Groups.SelectMany(AttributeGroups.Members).ShouldBe(Attributes);
		AttributeGroups.Members(AttributeGroup.Mental).ShouldBe([PlayerAttribute.Awareness, PlayerAttribute.Discipline]);
		AttributeGroups.Members(AttributeGroup.Blocking).ShouldBe([PlayerAttribute.PassBlock, PlayerAttribute.RunBlock, PlayerAttribute.LeadBlock]);
	}

	[Fact]
	public void Of_and_Members_agree()
	{
		foreach (var group in Groups)
		{
			foreach (var attribute in AttributeGroups.Members(group))
			{
				attribute.Of().ShouldBe(group, attribute.ToString());
			}
		}

		foreach (var attribute in Attributes)
		{
			AttributeGroups.Members(attribute.Of()).ShouldContain(attribute);
		}
	}
}
