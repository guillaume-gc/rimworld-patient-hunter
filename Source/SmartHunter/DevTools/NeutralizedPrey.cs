using System.Collections.Generic;
using HarmonyLib;
using Verse;
using Verse.AI;

namespace SmartHunter.DevTools;

// Keeps chosen prey from moving, and from ever turning manhunter, whatever the hunters do to them. Only the first is saved
// by the game: after loading a save, they still cannot move, but can turn manhunter.
public static class NeutralizedPrey
{
    private static readonly HashSet<Pawn> All = [];

    private static bool isPatched;

    public static void Add(Pawn prey)
    {
        PatchOnce();
        All.Add(prey);

        // The game's own debug switch. The prey still chooses where to go, and can turn around, but never gets there.
        prey.pather.debugDisabled = true;
    }

    public static void Clear() => All.Clear();

    // Applied here rather than by HarmonyInit, so that players who never use the test tools do not run this patch.
    private static void PatchOnce()
    {
        if (isPatched)
        {
            return;
        }

        new Harmony(HarmonyInit.ModId + ".testtools").Patch(
            AccessTools.Method(typeof(MentalStateHandler), nameof(MentalStateHandler.MentalBreaksBlocked)),
            postfix: new HarmonyMethod(typeof(NeutralizedPrey), nameof(BlockForNeutralizedPrey)));
        isPatched = true;
    }

    // The game asks this before it starts any mental state that is not forced, and manhunter is one of them.
    private static void BlockForNeutralizedPrey(Pawn ___pawn, ref bool __result) =>
        __result = __result || All.Contains(___pawn);
}
