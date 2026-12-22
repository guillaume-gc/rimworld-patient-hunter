using System;
using System.Collections.Generic;

namespace PatientHunter.Logic;

// Blood loss arithmetic, kept free of game types so that it can be unit tested. The numbers mirror the base game;
// docs/game-internals.md describes where they come from.
public static class BloodLoss
{
    public const int TicksPerDay = 60000;

    // A creature needs at least this much consciousness to stay awake.
    public const float MinConsciousnessToBeAwake = 0.3f;

    // Below this total bleed rate, blood loss recovers instead of growing.
    public const float MinBleedRateForBloodLoss = 0.1f;

    // One stage of the blood loss hediff: the severity it starts at, and the lowest cap it puts on consciousness
    // (positive infinity when it puts none).
    public readonly record struct Stage(float MinSeverity, float ConsciousnessMax);

    // Blood loss severity at which a creature that can lose consciousness collapses: the lowest stage that caps
    // consciousness below what is needed to stay awake, or the lethal severity when no stage does.
    public static float CollapseSeverity(IEnumerable<Stage> stages, float lethalSeverity)
    {
        float collapse = lethalSeverity;
        foreach (Stage stage in stages)
        {
            if (stage.ConsciousnessMax < MinConsciousnessToBeAwake && stage.MinSeverity < collapse)
            {
                collapse = stage.MinSeverity;
            }
        }

        return collapse;
    }

    // Ticks until blood loss reaches the target severity, or int.MaxValue when blood loss is not growing.
    public static int TicksUntilSeverity(float bloodLoss, float bleedRate, float targetSeverity)
    {
        if (!(bleedRate >= MinBleedRateForBloodLoss))
        {
            return int.MaxValue;
        }

        // The bleed rate is the blood loss severity gained per day.
        double ticks = Math.Max(0.0, targetSeverity - bloodLoss) / bleedRate * TicksPerDay;
        return ticks >= int.MaxValue ? int.MaxValue : (int)ticks;
    }

    // Ticks until blood loss downs the creature, or kills it when it never loses consciousness.
    public static int TicksUntilCollapse(
        float bloodLoss,
        float bleedRate,
        float collapseSeverity,
        float lethalSeverity,
        bool neverLosesConsciousness)
    {
        float target = neverLosesConsciousness ? lethalSeverity : collapseSeverity;
        return TicksUntilSeverity(bloodLoss, bleedRate, target);
    }
}
