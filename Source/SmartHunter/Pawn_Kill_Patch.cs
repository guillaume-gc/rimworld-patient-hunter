using HarmonyLib;
using Verse;

namespace SmartHunter;

// Marks the corpses of animals to be hauled urgently. See UrgentHauling.
[HarmonyPatch(typeof(Pawn), nameof(Pawn.Kill))]
public static class Pawn_Kill_Patch
{
    // Harmony does not apply this patch when this returns false.
    public static bool Prepare() => UrgentHauling.IsActive;

    // A prefix, because the game removes the hunting designation while it kills the prey. It never skips the original
    // method.
    public static void Prefix(Pawn __instance, out bool __state)
    {
        bool shouldMarkCorpse = UrgentHauling.ShouldMarkCorpseOf(__instance);
        __state = shouldMarkCorpse;
    }

    public static void Postfix(Pawn __instance, bool __state)
    {
        bool shouldMarkCorpse = __state;
        if (shouldMarkCorpse)
        {
            UrgentHauling.MarkCorpse(__instance.Corpse);
        }
    }
}
