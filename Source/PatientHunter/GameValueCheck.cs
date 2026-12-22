using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using PatientHunter.Logic;
using RimWorld;
using Verse;

namespace PatientHunter;

// Warns in the log, once at startup, when a value that BloodLossCalculator copies from the game is no longer the
// game's. It is only a warning: the mod still works, but its estimates may be wrong.
[StaticConstructorOnStartup]
public static class GameValueCheck
{
    static GameValueCheck()
    {
        foreach (string value in FindChangedValues())
        {
            Log.Warning($"[Patient Hunter] RimWorld may have changed a value this mod relies on: {value}. " +
                        "Hunters may leave a prey too early or too late.");
        }
    }

    internal static IEnumerable<string> FindChangedValues()
    {
        if (!HasConstant(typeof(GenDate), nameof(GenDate.TicksPerHour), BloodLossCalculator.TicksPerHour))
        {
            yield return $"ticks per hour, expected {BloodLossCalculator.TicksPerHour}";
        }

        if (!HasConstant(typeof(GenDate), nameof(GenDate.TicksPerDay), BloodLossCalculator.TicksPerDay))
        {
            yield return $"ticks per day, expected {BloodLossCalculator.TicksPerDay}";
        }

        MethodInfo canBeAwake = AccessTools.PropertyGetter(
            typeof(PawnCapacitiesHandler), nameof(PawnCapacitiesHandler.CanBeAwake));
        if (!UsesNumber(canBeAwake, BloodLossCalculator.MinConsciousnessToBeAwake))
        {
            yield return $"consciousness needed to be awake, expected {BloodLossCalculator.MinConsciousnessToBeAwake}";
        }

        MethodInfo updateBloodLoss = AccessTools.Method(
            typeof(HediffGiver_Bleeding), nameof(HediffGiver_Bleeding.OnIntervalPassed));
        if (!UsesNumber(updateBloodLoss, BloodLossCalculator.MinBleedRateForBloodLoss))
        {
            yield return $"bleed rate needed for blood loss, expected {BloodLossCalculator.MinBleedRateForBloodLoss}";
        }
    }

    // Read by reflection: the compiler would copy the constant into this mod, and the check would never fail.
    private static bool HasConstant(Type type, string name, int expected) =>
        type.GetField(name)?.GetRawConstantValue() is int value && value == expected;

    // The game writes some numbers directly in its methods, without a name: look for them in the instructions.
    private static bool UsesNumber(MethodInfo method, float expected) =>
        method != null && PatchProcessor.GetOriginalInstructions(method)
            .Any(instruction => instruction.operand is float number && number == expected);
}
