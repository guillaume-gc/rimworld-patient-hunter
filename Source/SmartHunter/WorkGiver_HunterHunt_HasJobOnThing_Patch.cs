using HarmonyLib;
using RimWorld;
using Verse;

namespace SmartHunter;

// Keeps hunters away from a prey that is left. The prey keeps its hunting designation, so its corpse is
// not forbidden to haulers when it dies. Combat Extended's work giver inherits this method without overriding it.
[HarmonyPatch(typeof(WorkGiver_HunterHunt), nameof(WorkGiver_HunterHunt.HasJobOnThing))]
public static class WorkGiver_HunterHunt_HasJobOnThing_Patch
{
    // A prefix that skips the original method, for performance: the original looks for a firing position, which can check
    // thousands of cells, and it would do so for every prey that is left each time a hunter looks for work.
    // Harmony matches these parameters by name: they cannot be renamed.
    public static bool Prefix(Pawn pawn, Thing t, bool forced, ref bool __result)
    {
        // The player decides in the right-click menu, which always asks with forced on: see ForcedHunt.
        if (forced || !HuntingRules.ShouldLeave(t as Pawn, pawn))
        {
            return true;
        }

        __result = false;
        return false;
    }
}
