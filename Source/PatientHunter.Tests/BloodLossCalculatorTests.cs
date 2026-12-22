using PatientHunter.Logic;
using Xunit;

namespace PatientHunter.Tests;

public class BloodLossCalculatorTests
{
    private const float NoCap = float.PositiveInfinity;

    // The vanilla blood loss stages: only the last one caps consciousness.
    private static readonly BloodLossCalculator.Stage[] VanillaStages =
    [
        new(0f, NoCap),
        new(0.15f, NoCap),
        new(0.30f, NoCap),
        new(0.45f, NoCap),
        new(0.60f, 0.1f),
    ];

    [Fact]
    public void MinBloodLossToCollapse_VanillaStages_IsTheStageThatCapsConsciousness()
    {
        Assert.Equal(0.60f, BloodLossCalculator.MinBloodLossToCollapse(VanillaStages, 1f));
    }

    [Fact]
    public void MinBloodLossToCollapse_NoStageCapsConsciousness_IsLethalBloodLoss()
    {
        Assert.Equal(1f, BloodLossCalculator.MinBloodLossToCollapse([new(0.5f, NoCap)], 1f));
    }

    [Fact]
    public void MinBloodLossToCollapse_NoStages_IsLethalBloodLoss()
    {
        Assert.Equal(1f, BloodLossCalculator.MinBloodLossToCollapse([], 1f));
    }

    [Fact]
    public void MinBloodLossToCollapse_CapThatStillAllowsBeingAwake_IsIgnored()
    {
        Assert.Equal(1f, BloodLossCalculator.MinBloodLossToCollapse([new(0.5f, BloodLossCalculator.MinConsciousnessToBeAwake)], 1f));
    }

    [Fact]
    public void MinBloodLossToCollapse_SeveralCappingStages_IsTheLowest()
    {
        Assert.Equal(0.4f, BloodLossCalculator.MinBloodLossToCollapse([new(0.7f, 0f), new(0.4f, 0.1f)], 1f));
    }

    [Fact]
    public void TicksUntilBloodLoss_GrowingBloodLoss_IsTheTimeToReachTheTarget()
    {
        // 0.25 blood loss left at 0.5 per day: half a day. Values exact in binary keep the result exact.
        Assert.Equal(30000, BloodLossCalculator.TicksUntilBloodLoss(0.25f, 0.5f, 0.5f));
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(0.05f)]
    [InlineData(0.0999f)]
    [InlineData(float.NaN)]
    public void TicksUntilBloodLoss_BloodLossNotGrowing_IsNever(float bleedRate)
    {
        Assert.Equal(int.MaxValue, BloodLossCalculator.TicksUntilBloodLoss(0.3f, bleedRate, 0.6f));
    }

    [Fact]
    public void TicksUntilBloodLoss_SlowestGrowingBleed_IsFinite()
    {
        // 0.1 is not exact in binary, so the result may be a tick short of 3 days.
        Assert.InRange(BloodLossCalculator.TicksUntilBloodLoss(0f, BloodLossCalculator.MinBleedRateForBloodLoss, 0.3f), 179999, 180000);
    }

    [Theory]
    [InlineData(0.6f)]
    [InlineData(0.8f)]
    public void TicksUntilBloodLoss_TargetAlreadyReached_IsZero(float currentBloodLoss)
    {
        Assert.Equal(0, BloodLossCalculator.TicksUntilBloodLoss(currentBloodLoss, 1f, 0.6f));
    }

    [Fact]
    public void TicksUntilBloodLoss_TooLongForAnInt_IsNever()
    {
        Assert.Equal(int.MaxValue, BloodLossCalculator.TicksUntilBloodLoss(0f, 0.1f, 1e6f));
    }

    [Fact]
    public void TicksUntilCollapse_CreatureThatCanLoseConsciousness_TargetsCollapse()
    {
        Assert.Equal(60000, BloodLossCalculator.TicksUntilCollapse(0f, 0.5f, 0.5f, 1f, neverLosesConsciousness: false));
    }

    [Fact]
    public void TicksUntilCollapse_CreatureThatNeverLosesConsciousness_TargetsDeath()
    {
        Assert.Equal(120000, BloodLossCalculator.TicksUntilCollapse(0f, 0.5f, 0.5f, 1f, neverLosesConsciousness: true));
    }
}
