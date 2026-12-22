using System;
using PatientHunter.Logic;
using Xunit;

namespace PatientHunter.Tests;

public class HuntDecisionTests
{
    private const int ThresholdTicks = 6 * BloodLossCalculator.TicksPerHour;

    // A ranged hunter facing a prey that is not hostile and collapses well within the threshold: by default, it is
    // left.
    private sealed class FakeSituation : IHuntSituation
    {
        public bool PreyIsGone { get; init; }
        public bool PreyIsDowned { get; init; }
        public bool HunterHasRangedWeapon { get; init; } = true;
        public int TicksUntilPreyCollapses { get; init; } = ThresholdTicks / 2;

        public bool Hostile { get; init; }
        public int HostilityReads { get; private set; }

        public bool PreyIsHostileToHunter
        {
            get
            {
                HostilityReads++;
                return Hostile;
            }
        }
    }

    // A prey that is missing: as in the game, reading anything else about it is an error.
    private sealed class MissingPreySituation : IHuntSituation
    {
        public bool PreyIsGone => true;
        public bool PreyIsDowned => throw new InvalidOperationException();
        public bool HunterHasRangedWeapon => true;
        public int TicksUntilPreyCollapses => throw new InvalidOperationException();
        public bool PreyIsHostileToHunter => throw new InvalidOperationException();
    }

    [Fact]
    public void PreyCollapsingWithinThreshold_IsLeft()
    {
        Assert.True(HuntDecision.ShouldLeaveToBleedOut(new FakeSituation(), ThresholdTicks));
    }

    [Theory]
    [InlineData(ThresholdTicks)]
    [InlineData(ThresholdTicks + 1)]
    [InlineData(int.MaxValue)]
    public void PreyNotCollapsingWithinThreshold_IsHunted(int ticksUntilCollapse)
    {
        var situation = new FakeSituation { TicksUntilPreyCollapses = ticksUntilCollapse };
        Assert.False(HuntDecision.ShouldLeaveToBleedOut(situation, ThresholdTicks));
    }

    [Fact]
    public void PreyJustUnderThreshold_IsLeft()
    {
        var situation = new FakeSituation { TicksUntilPreyCollapses = ThresholdTicks - 1 };
        Assert.True(HuntDecision.ShouldLeaveToBleedOut(situation, ThresholdTicks));
    }

    [Fact]
    public void GonePrey_IsNotLeft()
    {
        Assert.False(HuntDecision.ShouldLeaveToBleedOut(new FakeSituation { PreyIsGone = true }, ThresholdTicks));
    }

    [Fact]
    public void GonePrey_NothingElseIsReadAboutIt()
    {
        Assert.False(HuntDecision.ShouldLeaveToBleedOut(new MissingPreySituation(), ThresholdTicks));
    }

    [Fact]
    public void DownedPrey_IsHunted()
    {
        Assert.False(HuntDecision.ShouldLeaveToBleedOut(new FakeSituation { PreyIsDowned = true }, ThresholdTicks));
    }

    [Fact]
    public void HunterWithoutRangedWeapon_Hunts()
    {
        var situation = new FakeSituation { HunterHasRangedWeapon = false };
        Assert.False(HuntDecision.ShouldLeaveToBleedOut(situation, ThresholdTicks));
    }

    [Fact]
    public void HostilePrey_IsHunted()
    {
        Assert.False(HuntDecision.ShouldLeaveToBleedOut(new FakeSituation { Hostile = true }, ThresholdTicks));
    }

    [Fact]
    public void PreyNotCollapsingWithinThreshold_HostilityIsNotChecked()
    {
        var situation = new FakeSituation { TicksUntilPreyCollapses = int.MaxValue, Hostile = true };
        HuntDecision.ShouldLeaveToBleedOut(situation, ThresholdTicks);
        Assert.Equal(0, situation.HostilityReads);
    }
}
