using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace PatientHunter;

// Keeps hunters away from a prey that is bleeding out. The prey keeps its hunting designation, so its corpse is
// not forbidden to haulers when it dies. Combat Extended's work giver inherits this method without overriding it.
[HarmonyPatch(typeof(WorkGiver_HunterHunt), nameof(WorkGiver_HunterHunt.HasJobOnThing))]
public static class WorkGiver_HunterHunt_HasJobOnThing_Patch
{
    // Harmony matches these parameters by name: they cannot be renamed.
    public static void Postfix(Pawn pawn, Thing t, ref bool __result)
    {
        Pawn hunter = pawn;
        var prey = t as Pawn;
        ref bool canHunt = ref __result;

        if (canHunt && HuntingRules.ShouldLeaveToBleedOut(prey, hunter))
        {
            canHunt = false;
            JobFailReason.Is("PatientHunter.BleedingOut".Translate());
        }
    }
}
