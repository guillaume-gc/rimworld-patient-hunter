using PatientHunter.Logic;
using Xunit;

namespace PatientHunter.Tests;

public class BloodLossTests
{
    private const float NoCap = float.PositiveInfinity;

    // The base game's blood loss stages: only the last one caps consciousness.
    private static readonly BloodLoss.Stage[] VanillaStages =
    [
        new(0f, NoCap),
        new(0.15f, NoCap),
        new(0.30f, NoCap),
        new(0.45f, NoCap),
        new(0.60f, 0.1f),
    ];

    [Fact]
    public void CollapseSeverity_VanillaStages_IsTheStageThatCapsConsciousness()
    {
        Assert.Equal(0.60f, BloodLoss.CollapseSeverity(VanillaStages, 1f));
    }

    [Fact]
    public void CollapseSeverity_NoStageCapsConsciousness_IsLethalSeverity()
    {
        Assert.Equal(1f, BloodLoss.CollapseSeverity([new(0.5f, NoCap)], 1f));
    }

    [Fact]
    public void CollapseSeverity_NoStages_IsLethalSeverity()
    {
        Assert.Equal(1f, BloodLoss.CollapseSeverity([], 1f));
    }

    [Fact]
    public void CollapseSeverity_CapThatStillAllowsBeingAwake_IsIgnored()
    {
        Assert.Equal(1f, BloodLoss.CollapseSeverity([new(0.5f, BloodLoss.MinConsciousnessToBeAwake)], 1f));
    }

    [Fact]
    public void CollapseSeverity_SeveralCappingStages_IsTheLowest()
    {
        Assert.Equal(0.4f, BloodLoss.CollapseSeverity([new(0.7f, 0f), new(0.4f, 0.1f)], 1f));
    }

    [Fact]
    public void TicksUntilSeverity_GrowingBloodLoss_IsTheTimeToReachTheTarget()
    {
        // 0.25 severity left at 0.5 per day: half a day. Values exact in binary keep the result exact.
        Assert.Equal(30000, BloodLoss.TicksUntilSeverity(0.25f, 0.5f, 0.5f));
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(0.05f)]
    [InlineData(0.0999f)]
    [InlineData(float.NaN)]
    public void TicksUntilSeverity_BloodLossNotGrowing_IsNever(float bleedRate)
    {
        Assert.Equal(int.MaxValue, BloodLoss.TicksUntilSeverity(0.3f, bleedRate, 0.6f));
    }

    [Fact]
    public void TicksUntilSeverity_SlowestGrowingBleed_IsFinite()
    {
        // 0.1 is not exact in binary, so the result may be a tick short of 3 days.
        Assert.InRange(BloodLoss.TicksUntilSeverity(0f, BloodLoss.MinBleedRateForBloodLoss, 0.3f), 179999, 180000);
    }

    [Theory]
    [InlineData(0.6f)]
    [InlineData(0.8f)]
    public void TicksUntilSeverity_TargetAlreadyReached_IsZero(float bloodLoss)
    {
        Assert.Equal(0, BloodLoss.TicksUntilSeverity(bloodLoss, 1f, 0.6f));
    }

    [Fact]
    public void TicksUntilSeverity_TooLongForAnInt_IsNever()
    {
        Assert.Equal(int.MaxValue, BloodLoss.TicksUntilSeverity(0f, 0.1f, 1e6f));
    }

    [Fact]
    public void TicksUntilCollapse_CreatureThatCanLoseConsciousness_TargetsCollapse()
    {
        Assert.Equal(60000, BloodLoss.TicksUntilCollapse(0f, 0.5f, 0.5f, 1f, neverLosesConsciousness: false));
    }

    [Fact]
    public void TicksUntilCollapse_CreatureThatNeverLosesConsciousness_TargetsDeath()
    {
        Assert.Equal(120000, BloodLoss.TicksUntilCollapse(0f, 0.5f, 0.5f, 1f, neverLosesConsciousness: true));
    }
}
