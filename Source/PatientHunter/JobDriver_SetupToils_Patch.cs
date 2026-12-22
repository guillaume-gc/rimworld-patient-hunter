using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace PatientHunter;

// SetupToils runs for every job driver when its job starts and when a save is loaded. Patching it, rather than a
// specific driver, covers the vanilla hunt driver as well as the one Combat Extended replaces it with.
[HarmonyPatch(typeof(JobDriver), "SetupToils")]
public static class JobDriver_SetupToils_Patch
{
    public static void Postfix(JobDriver __instance)
    {
        if (__instance.job?.def != JobDefOf.Hunt)
        {
            return;
        }

        JobDriver driver = __instance;
        driver.AddEndCondition(() =>
        {
            // Target A stays the prey's pawn until the hunter picks up the corpse. A dead prey is never left, so the
            // hunter goes on and collects it as usual.
            var prey = driver.job.GetTarget(TargetIndex.A).Thing as Pawn;
            return HuntingRules.ShouldLeaveToBleedOut(prey, driver.pawn) ? JobCondition.Succeeded : JobCondition.Ongoing;
        });
    }
}
