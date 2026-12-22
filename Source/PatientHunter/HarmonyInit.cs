using HarmonyLib;
using Verse;

namespace PatientHunter;

// Applies the mod's Harmony patches once, when the game starts.
[StaticConstructorOnStartup]
public static class HarmonyInit
{
    public const string HarmonyId = "gc.patienthunter";

    static HarmonyInit()
    {
        new Harmony(HarmonyId).PatchAll(typeof(HarmonyInit).Assembly);
    }
}
