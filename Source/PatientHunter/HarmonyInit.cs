using HarmonyLib;
using Verse;

namespace PatientHunter;

// Runs once the defs are loaded, so the hunt job's driver class is known when patching.
[StaticConstructorOnStartup]
public static class HarmonyInit
{
    public const string HarmonyId = "gc.patienthunter";

    static HarmonyInit()
    {
        new Harmony(HarmonyId).PatchAll(typeof(HarmonyInit).Assembly);
    }
}
