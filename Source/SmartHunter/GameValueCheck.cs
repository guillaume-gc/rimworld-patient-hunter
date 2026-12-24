using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SmartHunter.Logic;
using RimWorld;
using Verse;

namespace SmartHunter;

// Warns in the log, once at startup, when a value that BloodLossCalculator copies from the game is no longer the
// game's. It is only a warning: the mod still works, but its estimates may be wrong.
[StaticConstructorOnStartup]
public static class GameValueCheck
{
    static GameValueCheck()
    {
        foreach (string value in FindChangedValues())
        {
            Log.Warning($"[Smart Hunter] RimWorld may have changed a value this mod relies on: {value}. " +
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

        if (!UsesNumber(updateBloodLoss, BloodLossCalculator.BleedRateSharePerInterval))
        {
            yield return $"share of the bleed rate added to blood loss, expected {BloodLossCalculator.BleedRateSharePerInterval}";
        }

        MethodInfo updateHealth = AccessTools.Method(
            typeof(Pawn_HealthTracker), nameof(Pawn_HealthTracker.HealthTickInterval));
        if (!UsesInteger(updateHealth, BloodLossCalculator.BloodLossIntervalTicks))
        {
            yield return $"ticks between two updates of blood loss, expected {BloodLossCalculator.BloodLossIntervalTicks}";
        }
    }

    // Read by reflection: the compiler would copy the constant into this mod, and the check would never fail.
    // A field that is no longer a constant counts as changed: reading its constant value would throw.
    private static bool HasConstant(Type type, string name, int expected) =>
        type.GetField(name) is { IsLiteral: true } field
        && field.GetRawConstantValue() is int value && value == expected;

    // The game writes some numbers directly in its methods, without a name: look for them in the instructions.
    private static bool UsesNumber(MethodInfo method, float expected) =>
        method != null && PatchProcessor.GetOriginalInstructions(method)
            .Any(instruction => instruction.operand is float number && number == expected);

    private static bool UsesInteger(MethodInfo method, int expected) =>
        method != null && PatchProcessor.GetOriginalInstructions(method)
            .Any(instruction => instruction.LoadsConstant(expected));
}
