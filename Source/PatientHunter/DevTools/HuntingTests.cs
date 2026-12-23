using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using static PatientHunter.DevTools.HuntingTestTools;

namespace PatientHunter.DevTools;

// A test of Docs/manual-tests.md that runs with one button. The player checks the expected result. start returns false
// when the test cannot start, because there is no hunter.
public sealed class HuntingTest(string labelKey, string expectedKey, Func<Map, bool> start)
{
    public string LabelKey => labelKey;

    public string ExpectedKey => expectedKey;

    public Func<Map, bool> Start => start;

    // What the test does by itself once it is running, if anything: Next runs once, as soon as NextIsDue returns true
    // for the number of ticks since the start.
    public Func<int, bool> NextIsDue { get; init; }

    public Action Next { get; init; }

    // Null when the test can always run. Otherwise, tells whether it can, and UnavailableKey tells why not.
    public Func<bool> CanRun { get; init; }

    public string UnavailableKey { get; init; }
}

// The tests, in the order of Docs/manual-tests.md. Each one starts just before what it checks, so that its result shows
// within seconds. They run one at a time, because they share the hunters and the mod's settings.
public static class HuntingTests
{
    private const string MeleeWeapon = "MeleeWeapon_LongSword";
    private const string BurstWeapon = "Gun_LMG";

    // Hours until the prey is downed, to compare with the default threshold of 6 hours.
    private const float JustAboveThreshold = 6.5f;
    private const float AboveThreshold = 7f;
    private const float UnderThreshold = 3f;
    private const float DownedSoon = 1f;

    // Long enough to see that no hunter takes the prey: 10 seconds at normal speed.
    private const int TicksBeforeBleedingSlows = 600;

    public static readonly IReadOnlyList<HuntingTest> All =
    [
        new("PatientHunter.Test.Left", "PatientHunter.Test.Left.Expected",
            map => Begin(map, PreyState.BleedingOut, JustAboveThreshold)),

        new("PatientHunter.Test.NotHunted", "PatientHunter.Test.NotHunted.Expected",
            map => Begin(map, PreyState.BleedingOut, DownedSoon)),

        new("PatientHunter.Test.BleedingSlows", "PatientHunter.Test.BleedingSlows.Expected",
            map => Begin(map, PreyState.BleedingOut, UnderThreshold))
        {
            NextIsDue = ticks => ticks >= TicksBeforeBleedingSlows,
            Next = SlowBleeding,
        },

        new("PatientHunter.Test.MinorBleeding", "PatientHunter.Test.MinorBleeding.Expected",
            map => Begin(map, PreyState.MinorBleeding)),

        new("PatientHunter.Test.Downed", "PatientHunter.Test.Downed.Expected",
            map => Begin(map, PreyState.Downed)),

        new("PatientHunter.Test.Hostile", "PatientHunter.Test.Hostile.Expected",
            map => Begin(map, PreyState.BleedingOut, UnderThreshold, hostile: true)),

        new("PatientHunter.Test.Melee", "PatientHunter.Test.Melee.Expected",
            map => Begin(map, PreyState.BleedingOut, UnderThreshold, weapon: MeleeWeapon))
        {
            CanRun = () => HunterAmmunition.UsesCombatExtended,
            UnavailableKey = "PatientHunter.Test.NeedsCombatExtended",
        },

        new("PatientHunter.Test.Burst", "PatientHunter.Test.Burst.Expected",
            map => Begin(map, PreyState.BleedingOut, JustAboveThreshold, weapon: BurstWeapon)),

        new("PatientHunter.Test.Threshold", "PatientHunter.Test.Threshold.Expected",
            map => Begin(map, PreyState.BleedingOut, UnderThreshold,
                thresholdTicks: PatientHunterSettings.MinThresholdTicks)),

        new("PatientHunter.Test.Loading", "PatientHunter.Test.Loading.Expected",
            map => Begin(map, PreyState.BleedingOut, AboveThreshold))
        {
            // Pauses during the hunt, so that the save holds a hunt in progress.
            NextIsDue = _ => PreyIsBeingHunted(),
            Next = () =>
            {
                Find.TickManager.Pause();
                Messages.Message("PatientHunter.Test.Loading.Save".Translate(), MessageTypeDefOf.CautionInput, historical: false);
            },
        },

        // A rifle for everyone: a weapon that hunters already had may not use ammunition.
        new("PatientHunter.Test.OutOfAmmunition", "PatientHunter.Test.OutOfAmmunition.Expected",
            map => Begin(map, PreyState.Healthy, weapon: Rifle, fewShots: true))
        {
            CanRun = () => HunterAmmunition.IsUsedBy(Rifle),
            UnavailableKey = "PatientHunter.Test.NeedsAmmunition",
        },

        new("PatientHunter.Test.UntilDeath", "PatientHunter.Test.UntilDeath.Expected",
            map => Begin(map, PreyState.BleedingOut, UnderThreshold, countDowned: false)),
    ];

    private static HuntingTest pendingTest;
    private static int startTick;

    public static void Start(HuntingTest test, Map map)
    {
        Cancel();
        if (test.Start(map) && test.Next != null)
        {
            pendingTest = test;
            startTick = Find.TickManager.TicksGame;
        }
    }

    // Forgets what the running test still had to do.
    public static void Cancel() => pendingTest = null;

    // Called every frame while the test tools are open.
    public static void Update()
    {
        if (pendingTest == null || !pendingTest.NextIsDue(Find.TickManager.TicksGame - startTick))
        {
            return;
        }

        Action next = pendingTest.Next;
        Cancel();
        next();
    }

    // Resets everything, applies the settings of the test, spawns its prey and sends the hunters to work. Returns false
    // when there is no hunter.
    private static bool Begin(
        Map map,
        PreyState state,
        float hoursUntilDowned = 0f,
        bool hostile = false,
        string weapon = null,
        bool fewShots = false,
        int thresholdTicks = PatientHunterSettings.DefaultThresholdTicks,
        bool countDowned = PatientHunterSettings.DefaultCountDowned)
    {
        if (!Reset(map, weapon))
        {
            return false;
        }

        if (fewShots)
        {
            foreach (Pawn hunter in Hunters(map))
            {
                HunterAmmunition.LeaveFewShots(hunter);
            }
        }

        PatientHunterMod.Settings.ThresholdTicks = thresholdTicks;
        PatientHunterMod.Settings.CountDowned = countDowned;
        SpawnPreyNearHunters(map, state, hostile, hoursUntilDowned);
        InterruptHunters(map);
        return true;
    }
}
