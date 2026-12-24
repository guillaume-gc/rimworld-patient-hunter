using SmartHunter.Logic;
using Xunit;

namespace SmartHunter.Tests;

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
    public void MinBloodLossToDown_VanillaStages_IsTheStageThatCapsConsciousness()
    {
        Assert.Equal(0.60f, BloodLossCalculator.MinBloodLossToDown(VanillaStages, lethalBloodLoss: 1f));
    }

    [Fact]
    public void MinBloodLossToDown_NoStageCapsConsciousness_IsLethalBloodLoss()
    {
        Assert.Equal(1f, BloodLossCalculator.MinBloodLossToDown([new(0.5f, NoCap)], lethalBloodLoss: 1f));
    }

    [Fact]
    public void MinBloodLossToDown_NoStages_IsLethalBloodLoss()
    {
        Assert.Equal(1f, BloodLossCalculator.MinBloodLossToDown([], lethalBloodLoss: 1f));
    }

    [Fact]
    public void MinBloodLossToDown_CapThatStillAllowsBeingAwake_IsIgnored()
    {
        // 0.3 is the game's limit. It is written out here and in the next test, so that changing the constant by
        // mistake fails one of them.
        BloodLossCalculator.Stage stage = new(0.5f, 0.3f);
        Assert.Equal(1f, BloodLossCalculator.MinBloodLossToDown([stage], lethalBloodLoss: 1f));
    }

    [Fact]
    public void MinBloodLossToDown_CapJustTooLowToBeAwake_IsTheStage()
    {
        BloodLossCalculator.Stage stage = new(0.5f, 0.29f);
        Assert.Equal(0.5f, BloodLossCalculator.MinBloodLossToDown([stage], lethalBloodLoss: 1f));
    }

    [Fact]
    public void MinBloodLossToDown_SeveralCappingStages_IsTheLowest()
    {
        Assert.Equal(0.4f, BloodLossCalculator.MinBloodLossToDown([new(0.7f, 0f), new(0.4f, 0.1f)], lethalBloodLoss: 1f));
    }

    [Fact]
    public void MinBloodLossToDown_CappingStageAboveLethalBloodLoss_IsLethalBloodLoss()
    {
        // The creature dies before it reaches the stage.
        Assert.Equal(1f, BloodLossCalculator.MinBloodLossToDown([new(1.5f, 0.1f)], lethalBloodLoss: 1f));
    }

    [Fact]
    public void TicksUntilBloodLoss_GrowingBloodLoss_IsTheTimeToReachTheTarget()
    {
        // 0.25 blood loss left at 0.5 per day: half a day. Values exact in binary keep the result exact.
        int ticks = BloodLossCalculator.TicksUntilBloodLoss(
            currentBloodLoss: 0.25f, bleedRate: 0.5f, targetBloodLoss: 0.5f);
        Assert.Equal(30000, ticks);
    }

    [Fact]
    public void BleedRateSharePerInterval_IsTheNumberWrittenInTheGame()
    {
        // GameValueCheck looks for this exact number in the game's code.
        Assert.Equal(0.001f, BloodLossCalculator.BleedRateSharePerInterval);
    }

    // 0.1 is the game's limit. It is written out here, so that changing the constant by mistake fails this test.
    [Theory]
    [InlineData(0f, false)]
    [InlineData(0.0999f, false)]
    [InlineData(0.1f, true)]
    [InlineData(1f, true)]
    [InlineData(float.NaN, false)]
    public void BloodLossGrows_OnlyFromTheMinimumBleedRate(float bleedRate, bool expected)
    {
        Assert.Equal(expected, BloodLossCalculator.BloodLossGrows(bleedRate));
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(0.05f)]
    [InlineData(0.0999f)]
    [InlineData(float.NaN)]
    public void TicksUntilBloodLoss_BloodLossNotGrowing_IsNever(float bleedRate)
    {
        int ticks = BloodLossCalculator.TicksUntilBloodLoss(
            currentBloodLoss: 0.3f, bleedRate: bleedRate, targetBloodLoss: 0.6f);
        Assert.Equal(int.MaxValue, ticks);
    }

    [Fact]
    public void TicksUntilBloodLoss_InvalidCurrentBloodLoss_IsNever()
    {
        int ticks = BloodLossCalculator.TicksUntilBloodLoss(
            currentBloodLoss: float.NaN, bleedRate: 1f, targetBloodLoss: 0.6f);
        Assert.Equal(int.MaxValue, ticks);
    }

    [Fact]
    public void TicksUntilBloodLoss_SlowestGrowingBleed_IsFinite()
    {
        // 0.1 is not exact in binary, so the result may be a tick short of 3 days.
        int ticks = BloodLossCalculator.TicksUntilBloodLoss(
            currentBloodLoss: 0f, bleedRate: BloodLossCalculator.MinBleedRateForBloodLoss, targetBloodLoss: 0.3f);
        Assert.InRange(ticks, 179999, 180000);
    }

    [Theory]
    [InlineData(0.6f)]
    [InlineData(0.8f)]
    public void TicksUntilBloodLoss_TargetAlreadyReached_IsZero(float currentBloodLoss)
    {
        int ticks = BloodLossCalculator.TicksUntilBloodLoss(
            currentBloodLoss: currentBloodLoss, bleedRate: 1f, targetBloodLoss: 0.6f);
        Assert.Equal(0, ticks);
    }

    [Fact]
    public void TicksUntilBloodLoss_TooLongForAnInt_IsNever()
    {
        int ticks = BloodLossCalculator.TicksUntilBloodLoss(
            currentBloodLoss: 0f, bleedRate: 0.1f, targetBloodLoss: 1e6f);
        Assert.Equal(int.MaxValue, ticks);
    }

    [Fact]
    public void TicksLeft_UntilDowned_TargetsMinBloodLossToDown()
    {
        int ticks = BloodLossCalculator.TicksLeft(
            currentBloodLoss: 0f,
            bleedRate: 0.5f,
            minBloodLossToDown: 0.5f,
            lethalBloodLoss: 1f,
            untilDeath: false,
            bloodLossCanGrow: true);
        Assert.Equal(60000, ticks);
    }

    [Fact]
    public void TicksLeft_UntilDeath_TargetsDeath()
    {
        int ticks = BloodLossCalculator.TicksLeft(
            currentBloodLoss: 0f,
            bleedRate: 0.5f,
            minBloodLossToDown: 0.5f,
            lethalBloodLoss: 1f,
            untilDeath: true,
            bloodLossCanGrow: true);
        Assert.Equal(120000, ticks);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TicksLeft_BloodLossCannotGrow_IsNever(bool untilDeath)
    {
        int ticks = BloodLossCalculator.TicksLeft(
            currentBloodLoss: 0.9f,
            bleedRate: 5f,
            minBloodLossToDown: 0.5f,
            lethalBloodLoss: 1f,
            untilDeath: untilDeath,
            bloodLossCanGrow: false);
        Assert.Equal(int.MaxValue, ticks);
    }
}
