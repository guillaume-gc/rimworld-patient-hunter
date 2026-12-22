using System;
using System.Collections.Generic;

namespace PatientHunter.Logic;

// Blood loss arithmetic, kept free of game types so that it can be unit tested. The numbers mirror the vanilla game;
// docs/game-internals.md describes where they come from, and docs/glossary.md defines the words used here.
public static class BloodLossCalculator
{
    public const int TicksPerHour = 2500;
    public const int TicksPerDay = TicksPerHour * 24;

    // A creature needs at least this much consciousness to stay awake.
    public const float MinConsciousnessToBeAwake = 0.3f;

    // Below this total bleed rate, blood loss recovers instead of growing.
    public const float MinBleedRateForBloodLoss = 0.1f;

    // One stage of blood loss: the blood loss it starts at, and the lowest cap it puts on consciousness (positive
    // infinity when it puts none).
    public readonly record struct Stage(float MinBloodLoss, float ConsciousnessCap);

    // Minimum blood loss that makes a creature collapse on its own, or the lethal blood loss when no stage does.
    public static float MinBloodLossToCollapse(IEnumerable<Stage> stages, float lethalBloodLoss)
    {
        float minBloodLoss = lethalBloodLoss;

        // Look for the stage that makes the creature collapse at the lowest blood loss, and keep the blood loss it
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

    // Ticks until blood loss reaches the target, or int.MaxValue when blood loss is not growing or a value is
    // invalid (NaN), so that the prey keeps being hunted as in the vanilla game.
    public static int TicksUntilBloodLoss(float currentBloodLoss, float bleedRate, float targetBloodLoss)
    {
        if (!(bleedRate >= MinBleedRateForBloodLoss) || float.IsNaN(currentBloodLoss))
        {
            return int.MaxValue;
        }

        // The bleed rate is the blood loss gained per day.
        double bloodLossLeft = Math.Max(0.0, targetBloodLoss - currentBloodLoss);
        double daysLeft = bloodLossLeft / bleedRate;
        return int.CreateSaturating(daysLeft * TicksPerDay);
    }

    // Ticks until blood loss makes the creature collapse, or kills it when it never loses consciousness.
    public static int TicksUntilCollapse(
        float currentBloodLoss,
        float bleedRate,
        float minBloodLossToCollapse,
        float lethalBloodLoss,
        bool neverLosesConsciousness)
    {
        float targetBloodLoss = neverLosesConsciousness ? lethalBloodLoss : minBloodLossToCollapse;
        return TicksUntilBloodLoss(currentBloodLoss, bleedRate, targetBloodLoss);
    }
}
