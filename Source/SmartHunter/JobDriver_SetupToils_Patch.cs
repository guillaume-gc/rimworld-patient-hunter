using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SmartHunter;

// SetupToils runs for every job driver when its job starts and when a save is loaded. Patching it, rather than a
// specific driver, covers the vanilla hunt driver as well as the one Combat Extended replaces it with.
[HarmonyPatch(typeof(JobDriver), "SetupToils")]
public static class JobDriver_SetupToils_Patch
{
    public static void Postfix(JobDriver __instance)
    {
        if (__instance.job?.def == JobDefOf.Hunt)
        {
            AddLeaveCondition(__instance);
        }
    }

    // In its own method, so that the closure is only allocated for hunt jobs, not for every job in the game.
    private static void AddLeaveCondition(JobDriver driver)
    {
        driver.AddEndCondition(() =>
        {
            if (ForcedHunt.IsForced(driver.job))
            {
                return JobCondition.Ongoing;
            }

            // Target A stays the prey's pawn until the hunter picks up the corpse. A dead prey is never left, so the
            // hunter goes on and collects it as usual.
            var prey = driver.job.GetTarget(TargetIndex.A).Thing as Pawn;
            return HuntingRules.ShouldLeave(prey, driver.pawn) ? JobCondition.Succeeded : JobCondition.Ongoing;
        });
    }
}
