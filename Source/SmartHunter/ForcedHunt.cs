using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SmartHunter;

// Lets the player hunt a prey that is left, with "Force hunt" in the right-click menu. Such a hunt goes on until the prey
// is dead, instead of stopping because the prey is left.
public static class ForcedHunt
{
    // The game's own flag to also kill a downed target. The vanilla hunt driver does not use it, and Combat Extended's only
    // does for melee hunting, where it means the same. The game saves it with the job, so this mod adds nothing to saves.
    public static bool IsForced(Job job) => job.killIncappedTarget;

    public static void Mark(Job job) => job.killIncappedTarget = true;
}

// Marks the hunts that the player orders on a prey that is left. An order on any other prey stays a normal hunt, which
// stops once the prey is left.
[HarmonyPatch(typeof(WorkGiver_HunterHunt), nameof(WorkGiver_HunterHunt.JobOnThing))]
public static class WorkGiver_HunterHunt_JobOnThing_Patch
{
    // Harmony matches these parameters by name: they cannot be renamed.
    public static void Postfix(Pawn pawn, Thing t, bool forced, Job __result)
    {
        if (forced && __result != null && HuntingRules.ShouldLeave(t as Pawn, pawn))
        {
            ForcedHunt.Mark(__result);
        }
    }
}

// Replaces the text of the game's option, "Prioritize hunting", when the prey is left. Everything else stays the game's,
// such as the reasons that make the option unavailable.
[HarmonyPatch(typeof(FloatMenuOptionProvider_WorkGivers), "GetWorkGiverOption")]
public static class FloatMenuOptionProvider_WorkGivers_GetWorkGiverOption_Patch
{
    // Harmony matches these parameters by name: they cannot be renamed.
    public static void Postfix(Pawn pawn, WorkGiverDef workGiver, LocalTargetInfo target, FloatMenuOption __result)
    {
        if (__result is not { Disabled: false } || workGiver.Worker is not WorkGiver_HunterHunt
            || target.Thing is not Pawn prey || !HuntingRules.ShouldLeave(prey, pawn))
        {
            return;
        }

        __result.Label = "SmartHunter.ForceHunt".Translate(prey.LabelShort, HuntingRules.LeaveReason(prey));
        __result.tooltip = "SmartHunter.ForceHunt.Tooltip".Translate();

        // Adds back who else is already hunting the prey, if anyone.
        FloatMenuUtility.DecoratePrioritizedTask(__result, pawn, target);
    }
}
