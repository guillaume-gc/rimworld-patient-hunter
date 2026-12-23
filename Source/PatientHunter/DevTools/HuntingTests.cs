using System;
using System.Collections.Generic;
using Verse;
using static PatientHunter.DevTools.HuntingTestTools;

namespace PatientHunter.DevTools;

// A test of Docs/manual-tests.md that starts with one button. The player checks the expected result.
public sealed class HuntingTest(string labelKey, string expectedKey, Action<Map> start)
{
    public string LabelKey => labelKey;

    public string ExpectedKey => expectedKey;

    public Action<Map> Start => start;

    // The second step of the test, when it has one, started by its own button.
    public string NextLabelKey { get; init; }

    public Action<Map> Next { get; init; }

    // Null when the test can always run. Otherwise, tells whether it can, and UnavailableKey tells why not.
    public Func<bool> CanRun { get; init; }

    public string UnavailableKey { get; init; }
}

// The tests, in the order of Docs/manual-tests.md.
public static class HuntingTests
{
    private const string MeleeWeapon = "MeleeWeapon_LongSword";
    private const string BurstWeapon = "Gun_LMG";

    public static readonly IReadOnlyList<HuntingTest> All =
    [
        new("PatientHunter.Test.Left", "PatientHunter.Test.Left.Expected",
            map => Begin(map, PreyState.Healthy)),

        new("PatientHunter.Test.NotHunted", "PatientHunter.Test.NotHunted.Expected",
            map => Begin(map, PreyState.BleedingOut)),

        new("PatientHunter.Test.BleedingSlows", "PatientHunter.Test.BleedingSlows.Expected",
            map => Begin(map, PreyState.BleedingOut))
        {
            NextLabelKey = "PatientHunter.Test.BleedingSlows.Next",
            Next = _ => SlowBleeding(),
        },

        new("PatientHunter.Test.MinorBleeding", "PatientHunter.Test.MinorBleeding.Expected",
            map => Begin(map, PreyState.MinorBleeding)),

        new("PatientHunter.Test.Downed", "PatientHunter.Test.Downed.Expected",
            map => Begin(map, PreyState.Downed)),

        new("PatientHunter.Test.Hostile", "PatientHunter.Test.Hostile.Expected",
            map => Begin(map, PreyState.BleedingOut, hostile: true)),

        new("PatientHunter.Test.Melee", "PatientHunter.Test.Melee.Expected",
            map => Begin(map, PreyState.BleedingOut, weapon: MeleeWeapon))
        {
            CanRun = () => HunterAmmunition.UsesCombatExtended,
            UnavailableKey = "PatientHunter.Test.NeedsCombatExtended",
        },

        new("PatientHunter.Test.Burst", "PatientHunter.Test.Burst.Expected",
            map => Begin(map, PreyState.Healthy, weapon: BurstWeapon)),

        new("PatientHunter.Test.Threshold", "PatientHunter.Test.Threshold.Expected",
            map => Begin(map, PreyState.Healthy, thresholdTicks: PatientHunterSettings.MinThresholdTicks))
        {
            NextLabelKey = "PatientHunter.Test.Threshold.Next",
            Next = map => Begin(map, PreyState.Healthy, thresholdTicks: PatientHunterSettings.MaxThresholdTicks),
        },

        new("PatientHunter.Test.Loading", "PatientHunter.Test.Loading.Expected",
            map => Begin(map, PreyState.Healthy)),

        new("PatientHunter.Test.OutOfAmmunition", "PatientHunter.Test.OutOfAmmunition.Expected",
            map =>
            {
                // A rifle for everyone: a weapon that hunters already had may not use ammunition.
                if (Begin(map, PreyState.Healthy, weapon: Rifle))
                {
                    foreach (Pawn hunter in Hunters(map))
                    {
                        HunterAmmunition.LeaveFewShots(hunter);
                    }
                }
            })
        {
            CanRun = () => HunterAmmunition.IsUsedBy(Rifle),
            UnavailableKey = "PatientHunter.Test.NeedsAmmunition",
        },

        new("PatientHunter.Test.UntilDeath", "PatientHunter.Test.UntilDeath.Expected",
            map => Begin(map, PreyState.BleedingOut, countDowned: false))
        {
            NextLabelKey = "PatientHunter.Test.UntilDeath.Next",
            Next = map => Begin(map, PreyState.BleedingOut),
        },
    ];

    // Resets everything, applies the settings of the test and spawns its prey. Returns false when there is no hunter.
    private static bool Begin(
        Map map,
        PreyState state,
        bool hostile = false,
        string weapon = null,
        int thresholdTicks = PatientHunterSettings.DefaultThresholdTicks,
        bool countDowned = PatientHunterSettings.DefaultCountDowned)
    {
        if (!Reset(map, weapon))
        {
            return false;
        }

        PatientHunterMod.Settings.ThresholdTicks = thresholdTicks;
        PatientHunterMod.Settings.CountDowned = countDowned;
        SpawnPreyNearHunters(map, state, hostile);
        return true;
    }
}
