using SmartHunter.Logic;
using Xunit;

namespace SmartHunter.Tests;

public class UrgentHaulingDecisionTests
{
    // Each creature is hauled urgently when its own group is on, whatever the others, and never when it is off.
    [Theory]
    // An animal designated for hunting.
    [InlineData(UrgentHaulingGroups.DesignatedPrey, true, true, false, false, false)]
    // A wild man designated for hunting.
    [InlineData(UrgentHaulingGroups.DesignatedPrey, true, false, false, false, false)]
    // An insectoid designated for hunting, wild or from a hive.
    [InlineData(UrgentHaulingGroups.DesignatedPrey, true, true, true, false, false)]
    [InlineData(UrgentHaulingGroups.DesignatedPrey, true, true, true, false, true)]
    // A wild animal.
    [InlineData(UrgentHaulingGroups.WildAnimals, false, true, false, false, false)]
    // An animal of the colony, insectoid or not.
    [InlineData(UrgentHaulingGroups.ColonyAnimals, false, true, false, true, true)]
    [InlineData(UrgentHaulingGroups.ColonyAnimals, false, true, true, true, true)]
    // An insectoid, wild or from a hive.
    [InlineData(UrgentHaulingGroups.Insectoids, false, true, true, false, false)]
    [InlineData(UrgentHaulingGroups.Insectoids, false, true, true, false, true)]
    // An animal of another faction.
    [InlineData(UrgentHaulingGroups.OtherFactionAnimals, false, true, false, false, true)]
    public void Creature_FollowsItsOwnGroupOnly(
        UrgentHaulingGroups group,
        bool isDesignatedPrey,
        bool isAnimal,
        bool isInsectoid,
        bool belongsToColony,
        bool hasFaction)
    {
        Assert.True(IsHauledUrgently(group));
        Assert.True(IsHauledUrgently(UrgentHaulingGroups.All));
        Assert.False(IsHauledUrgently(UrgentHaulingGroups.All & ~group));
        Assert.False(IsHauledUrgently(UrgentHaulingGroups.None));

        bool IsHauledUrgently(UrgentHaulingGroups groups) => UrgentHaulingDecision.ShouldHaulUrgently(
            groups, isDesignatedPrey, isAnimal, isInsectoid, belongsToColony, hasFaction);
    }

    [Fact]
    public void DefaultGroups_AreAllExceptInsectoids()
    {
        Assert.Equal(
            UrgentHaulingGroups.DesignatedPrey | UrgentHaulingGroups.WildAnimals | UrgentHaulingGroups.ColonyAnimals
            | UrgentHaulingGroups.OtherFactionAnimals,
            UrgentHaulingDecision.DefaultGroups);
    }

    // A colonist, a visitor, and a wild man not designated for hunting.
    [Theory]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void NotAnAnimal_IsNeverHauledUrgently(bool belongsToColony, bool hasFaction)
    {
        Assert.False(UrgentHaulingDecision.ShouldHaulUrgently(
            UrgentHaulingGroups.All,
            isDesignatedPrey: false,
            isAnimal: false,
            isInsectoid: false,
            belongsToColony,
            hasFaction));
    }

    [Theory]
    // The old default, never written in the settings file: it has to give the new default.
    [InlineData(OldUrgentHaulingScope.AllAnimals, UrgentHaulingDecision.DefaultGroups)]
    [InlineData(OldUrgentHaulingScope.AllExceptColonyAnimals,
        UrgentHaulingGroups.DesignatedPrey | UrgentHaulingGroups.WildAnimals | UrgentHaulingGroups.Insectoids
        | UrgentHaulingGroups.OtherFactionAnimals)]
    [InlineData(OldUrgentHaulingScope.DesignatedPrey, UrgentHaulingGroups.DesignatedPrey)]
    [InlineData(OldUrgentHaulingScope.None, UrgentHaulingGroups.None)]
    public void OldSetting_KeepsThePlayersChoice(OldUrgentHaulingScope scope, UrgentHaulingGroups expected)
    {
        Assert.Equal(expected, UrgentHaulingDecision.GroupsOf(scope));
    }
}
