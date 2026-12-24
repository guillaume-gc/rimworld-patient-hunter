using System;
using SmartHunter.Logic;
using Xunit;

namespace SmartHunter.Tests;

public class HuntDecisionTests
{
    private const int ThresholdTicks = 6 * BloodLossCalculator.TicksPerHour;

    // A ranged hunter facing a prey that is not hostile, whose time left is well under the threshold: by
    // default, it is left.
    private sealed class FakeSituation : IHuntSituation
    {
        public bool PreyIsGone { get; init; }
        public bool PreyIsDowned { get; init; }
        public bool PreyNeverLosesConsciousness { get; init; }
        public bool HunterHasRangedWeapon { get; init; } = true;
        public int TicksLeft { get; init; } = ThresholdTicks / 2;
        public int TicksUntilDeath { get; init; } = ThresholdTicks * 2;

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
        public bool PreyNeverLosesConsciousness => throw new InvalidOperationException();
        public bool HunterHasRangedWeapon => true;
        public int TicksLeft => throw new InvalidOperationException();
        public int TicksUntilDeath => throw new InvalidOperationException();
        public bool PreyIsHostileToHunter => throw new InvalidOperationException();
    }

    [Fact]
    public void PreyWithTimeLeftUnderThreshold_IsLeft()
    {
        Assert.True(HuntDecision.ShouldLeaveToBleedOut(new FakeSituation(), ThresholdTicks));
    }

    [Theory]
    [InlineData(ThresholdTicks)]
    [InlineData(ThresholdTicks + 1)]
    [InlineData(int.MaxValue)]
    public void PreyWithTimeLeftOverThreshold_IsHunted(int ticksLeft)
    {
        var situation = new FakeSituation { TicksLeft = ticksLeft };
        Assert.False(HuntDecision.ShouldLeaveToBleedOut(situation, ThresholdTicks));
    }

    [Fact]
    public void PreyJustUnderThreshold_IsLeft()
    {
        var situation = new FakeSituation { TicksLeft = ThresholdTicks - 1 };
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
    public void PreyThatNeverLosesConsciousness_IsHunted()
    {
        var situation = new FakeSituation { PreyNeverLosesConsciousness = true };
        Assert.False(HuntDecision.ShouldLeaveToBleedOut(situation, ThresholdTicks));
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
    public void PreyWithTimeLeftOverThreshold_HostilityIsNotChecked()
    {
        var situation = new FakeSituation { TicksLeft = int.MaxValue, Hostile = true };
        HuntDecision.ShouldLeaveToBleedOut(situation, ThresholdTicks);
        Assert.Equal(0, situation.HostilityReads);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(ThresholdTicks * 2)]
    [InlineData(int.MaxValue - 1)]
    public void DownedPreyExpectedToDie_IsLeft(int ticksUntilDeath)
    {
        var situation = new FakeSituation { PreyIsDowned = true, TicksUntilDeath = ticksUntilDeath };
        Assert.True(HuntDecision.ShouldLeaveDownedPrey(situation));
    }

    [Fact]
    public void DownedPreyNeverExpectedToDie_IsKilled()
    {
        var situation = new FakeSituation { PreyIsDowned = true, TicksUntilDeath = int.MaxValue };
        Assert.False(HuntDecision.ShouldLeaveDownedPrey(situation));
    }

    [Fact]
    public void PreyNotDowned_IsNotLeftAsDownedPrey()
    {
        Assert.False(HuntDecision.ShouldLeaveDownedPrey(new FakeSituation()));
    }

    [Fact]
    public void GonePrey_IsNotLeftAsDownedPrey()
    {
        Assert.False(HuntDecision.ShouldLeaveDownedPrey(new FakeSituation { PreyIsGone = true, PreyIsDowned = true }));
    }

    [Fact]
    public void GonePrey_NothingElseIsReadToLeaveDownedPrey()
    {
        Assert.False(HuntDecision.ShouldLeaveDownedPrey(new MissingPreySituation()));
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, true)]
    [InlineData(false, true, false)]
    [InlineData(false, false, false)]
    public void BleedingPrey_IsLeftOnlyWithItsSetting(bool leaveBleedingPrey, bool leaveDownedPrey, bool expected)
    {
        Assert.Equal(expected, HuntDecision.ShouldLeave(
            new FakeSituation(), leaveBleedingPrey, leaveDownedPrey, ThresholdTicks));
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(false, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, false, false)]
    public void DownedPrey_IsLeftOnlyWithItsSetting(bool leaveBleedingPrey, bool leaveDownedPrey, bool expected)
    {
        var situation = new FakeSituation { PreyIsDowned = true };
        Assert.Equal(expected, HuntDecision.ShouldLeave(
            situation, leaveBleedingPrey, leaveDownedPrey, ThresholdTicks));
    }

    [Fact]
    public void DownedPrey_IsLeftWhateverTheWeaponAndHostility()
    {
        var situation = new FakeSituation { PreyIsDowned = true, HunterHasRangedWeapon = false, Hostile = true };
        Assert.True(HuntDecision.ShouldLeaveDownedPrey(situation));
    }
}
