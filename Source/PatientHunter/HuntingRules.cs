using Verse;

namespace PatientHunter;

public static class HuntingRules
{
    // True when the prey is expected to bleed out within the configured threshold, so hunting it further would
    // only waste ammunition. A downed prey is still hunted: the hunter kills it in melee, as in the base game.
    public static bool ShouldLeaveToBleedOut(Pawn prey)
    {
        if (prey == null || !prey.Spawned || prey.Dead || prey.Downed)
        {
            return false;
        }

        return HealthUtility.TicksUntilDeathDueToBloodLoss(prey) < PatientHunterMod.Settings.ThresholdTicks;
    }
}
