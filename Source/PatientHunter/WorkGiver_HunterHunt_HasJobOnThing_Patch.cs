using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace PatientHunter;

// Keeps hunters away from a prey that is bleeding out. The prey keeps its hunting designation, so its corpse is
// left allowed for haulers when it dies. Combat Extended's work giver inherits this method without overriding it.
[HarmonyPatch(typeof(WorkGiver_HunterHunt), nameof(WorkGiver_HunterHunt.HasJobOnThing))]
public static class WorkGiver_HunterHunt_HasJobOnThing_Patch
{
    public static void Postfix(Pawn pawn, Thing t, ref bool __result)
    {
        if (__result && HuntingRules.ShouldLeaveToBleedOut(t as Pawn, pawn))
        {
            __result = false;
            JobFailReason.Is("PatientHunter.BleedingOut".Translate());
        }
    }
}
