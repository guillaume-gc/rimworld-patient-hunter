using SmartHunter.Logic;
using Xunit;

namespace SmartHunter.Tests;

public class UrgentHaulingDecisionTests
{
    [Theory]
    [InlineData(UrgentHaulingScope.AllAnimals, true)]
    [InlineData(UrgentHaulingScope.AllExceptColonyAnimals, true)]
    [InlineData(UrgentHaulingScope.DesignatedPrey, false)]
    [InlineData(UrgentHaulingScope.None, false)]
    public void OtherAnimal(UrgentHaulingScope scope, bool expected)
    {
        Assert.Equal(expected, UrgentHaulingDecision.ShouldHaulUrgently(
            scope, isDesignatedPrey: false, isAnimal: true, belongsToColony: false));
    }

    [Theory]
    [InlineData(UrgentHaulingScope.AllAnimals, true)]
    [InlineData(UrgentHaulingScope.AllExceptColonyAnimals, false)]
    [InlineData(UrgentHaulingScope.DesignatedPrey, false)]
    [InlineData(UrgentHaulingScope.None, false)]
    public void ColonyAnimal(UrgentHaulingScope scope, bool expected)
    {
        Assert.Equal(expected, UrgentHaulingDecision.ShouldHaulUrgently(
            scope, isDesignatedPrey: false, isAnimal: true, belongsToColony: true));
    }

    [Theory]
    [InlineData(UrgentHaulingScope.AllAnimals)]
    [InlineData(UrgentHaulingScope.AllExceptColonyAnimals)]
    [InlineData(UrgentHaulingScope.DesignatedPrey)]
    public void DesignatedPrey_IsHauledUrgentlyUnlessNone(UrgentHaulingScope scope)
    {
        Assert.True(UrgentHaulingDecision.ShouldHaulUrgently(
            scope, isDesignatedPrey: true, isAnimal: false, belongsToColony: false));
    }

    [Theory]
    [InlineData(UrgentHaulingScope.AllAnimals)]
    [InlineData(UrgentHaulingScope.AllExceptColonyAnimals)]
    [InlineData(UrgentHaulingScope.DesignatedPrey)]
    [InlineData(UrgentHaulingScope.None)]
    public void Colonist_IsNeverHauledUrgently(UrgentHaulingScope scope)
    {
        Assert.False(UrgentHaulingDecision.ShouldHaulUrgently(
            scope, isDesignatedPrey: false, isAnimal: false, belongsToColony: true));
    }

    [Fact]
    public void NoScope_NothingIsHauledUrgently()
    {
        Assert.False(UrgentHaulingDecision.ShouldHaulUrgently(
            UrgentHaulingScope.None, isDesignatedPrey: true, isAnimal: true, belongsToColony: false));
    }
}
