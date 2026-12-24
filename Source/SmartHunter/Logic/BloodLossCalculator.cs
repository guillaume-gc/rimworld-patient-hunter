using System;
using System.Collections.Generic;

namespace SmartHunter.Logic;

// Blood loss arithmetic, kept free of game types so that it can be unit tested. The numbers mirror the vanilla game;
// Docs/game-internals.md describes where they come from, and Docs/glossary.md defines the words used here.
public static class BloodLossCalculator
{
    public const int TicksPerHour = 2500;
    public const int TicksPerDay = TicksPerHour * 24;

    // A creature needs at least this much consciousness to stay awake.
    public const float MinConsciousnessToBeAwake = 0.3f;

    // The game adds blood loss at this interval, in ticks.
    public const int BloodLossIntervalTicks = 60;

    // The share of the bleed rate that the game adds at each interval: it makes the bleed rate the blood loss gained per
    // day, as TicksUntilBloodLoss expects.
    public const float BleedRateSharePerInterval = BloodLossIntervalTicks / (float)TicksPerDay;

    // Below this total bleed rate, blood loss recovers instead of growing.
    public const float MinBleedRateForBloodLoss = 0.1f;

    // One stage of blood loss: the blood loss it starts at, and the lowest cap it puts on consciousness (positive
    // infinity when it puts none).
    public readonly record struct Stage(float MinBloodLoss, float ConsciousnessCap);

    // Minimum blood loss that downs a creature on its own, or the lethal blood loss when no stage does.
    public static float MinBloodLossToDown(IEnumerable<Stage> stages, float lethalBloodLoss)
    {
        float minBloodLoss = lethalBloodLoss;

        // Look for the stage that downs the creature at the lowest blood loss, and keep the blood loss it
        // starts at.
        foreach (Stage stage in stages)
        {
            if (stage.ConsciousnessCap < MinConsciousnessToBeAwake && stage.MinBloodLoss < minBloodLoss)
            {
                minBloodLoss = stage.MinBloodLoss;
            }
        }

        return minBloodLoss;
    }

    // False when the bleeding is too weak for blood loss to grow, or when the bleed rate is invalid (NaN).
    public static bool BloodLossGrows(float bleedRate) => bleedRate >= MinBleedRateForBloodLoss;

    // Ticks until blood loss reaches the target, or int.MaxValue when blood loss is not growing or a value is
    // invalid (NaN), so that the prey keeps being hunted as in the vanilla game.
    public static int TicksUntilBloodLoss(float currentBloodLoss, float bleedRate, float targetBloodLoss)
    {
        if (!BloodLossGrows(bleedRate) || float.IsNaN(currentBloodLoss))
        {
            return int.MaxValue;
        }

        // The bleed rate is the blood loss gained per day.
        double bloodLossLeft = Math.Max(0.0, targetBloodLoss - currentBloodLoss);
        double daysLeft = bloodLossLeft / bleedRate;
        return int.CreateSaturating(daysLeft * TicksPerDay);
    }

    // Ticks until blood loss downs the creature, or kills it when counting until death. Never when its blood loss cannot
    // grow, even if it bleeds.
    public static int TicksLeft(
        float currentBloodLoss,
        float bleedRate,
        float minBloodLossToDown,
        float lethalBloodLoss,
        bool untilDeath,
        bool bloodLossCanGrow)
    {
        if (!bloodLossCanGrow)
        {
            return int.MaxValue;
        }

        float targetBloodLoss = untilDeath ? lethalBloodLoss : minBloodLossToDown;
        return TicksUntilBloodLoss(currentBloodLoss, bleedRate, targetBloodLoss);
    }
}
