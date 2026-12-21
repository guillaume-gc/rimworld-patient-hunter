using RimWorld;
using Verse;

namespace PatientHunter;

public static class HuntingRules
{
    // True when the prey is expected to bleed out within the configured threshold, so hunting it further would
    // only waste ammunition. A downed prey is still hunted, as in the base game. A prey that attacks the hunter
    // (an animal that turned on it after being wounded, or a predator) keeps being shot, so the hunter can defend
    // itself.
    public static bool ShouldLeaveToBleedOut(Pawn prey, Pawn hunter)
    {
        if (prey == null || !prey.Spawned || prey.Dead || prey.Downed)
        {
            return false;
        }

        // Hostility is checked last: it is the most expensive test, and only matters for a prey that is bleeding out.
        return HealthUtility.TicksUntilDeathDueToBloodLoss(prey) < PatientHunterMod.Settings.ThresholdTicks
               && !prey.HostileTo(hunter);
    }
}
