using System;
using System.Collections.Generic;
using SmartHunter.Logic;
using RimWorld;
using Verse;
using static SmartHunter.DevTools.HuntingTestTools;

namespace SmartHunter.DevTools;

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
// within seconds. They run one at a time, because they share the hunters and the test settings.
public static class HuntingTests
{
    private const string MeleeWeapon = "MeleeWeapon_LongSword";

    // Bleeds, but its blood loss never grows.
    private const string PreyWithoutBloodLoss = "Dryad_Basic";

    // Hours until the prey is downed, to compare with the default threshold of 6 hours.
    private const float JustAboveThreshold = 6.5f;
    private const float AboveThreshold = 7f;
    private const float UnderThreshold = 3f;
    private const float DownedSoon = 1f;

    // Hours until a prey that is already downed dies.
    private const float DeadSoon = 1f;

    // For the test that only counts death: above DownedSoon, so that the prey would be left if being downed counted, but low
    // enough that the wounds of the hunt do not bring its death under the threshold before it is downed.
    private const int UntilDeathThresholdTicks = BloodLossCalculator.TicksPerHour * 3 / 2;

    // Long enough to see that no hunter takes the prey: 10 seconds at normal speed.
    private const int TicksBeforeBleedingSlows = 600;

    // Long enough to see the animal alive: 1 second at normal speed.
    private const int TicksBeforeDeath = 60;

    // Long enough to see that a hunter hunts the prey: 1 second at normal speed.
    private const int TicksBeforeDowned = 60;

    public static readonly IReadOnlyList<HuntingTest> All =
    [
        new("SmartHunter.Test.Left", "SmartHunter.Test.Left.Expected",
            map => Begin(map, PreyState.BleedingOut, JustAboveThreshold)),

        new("SmartHunter.Test.NotHunted", "SmartHunter.Test.NotHunted.Expected",
            map => Begin(map, PreyState.BleedingOut, DownedSoon)),

        new("SmartHunter.Test.BleedingSlows", "SmartHunter.Test.BleedingSlows.Expected",
            map => Begin(map, PreyState.BleedingOut, UnderThreshold))
        {
            NextIsDue = ticks => ticks >= TicksBeforeBleedingSlows,
            Next = SlowBleeding,
        },

        new("SmartHunter.Test.MinorBleeding", "SmartHunter.Test.MinorBleeding.Expected",
            map => Begin(map, PreyState.MinorBleeding)),

        new("SmartHunter.Test.Downed", "SmartHunter.Test.Downed.Expected",
            map => Begin(map, PreyState.Downed)),

        new("SmartHunter.Test.Hostile", "SmartHunter.Test.Hostile.Expected",
            map => Begin(map, PreyState.BleedingOut, UnderThreshold, temper: PreyTemper.Hostile)),

        new("SmartHunter.Test.Melee", "SmartHunter.Test.Melee.Expected",
            map => Begin(map, PreyState.BleedingOut, UnderThreshold, weapon: MeleeWeapon))
        {
            CanRun = () => HunterAmmunition.UsesCombatExtended,
            UnavailableKey = "SmartHunter.Test.NeedsCombatExtended",
        },

        new("SmartHunter.Test.Threshold", "SmartHunter.Test.Threshold.Expected",
            map => Begin(map, PreyState.BleedingOut, UnderThreshold,
                thresholdTicks: SmartHunterSettings.MinThresholdTicks)),

        new("SmartHunter.Test.Loading", "SmartHunter.Test.Loading.Expected",
            map => Begin(map, PreyState.BleedingOut, AboveThreshold))
        {
            // Pauses during the hunt, so that the save holds a hunt in progress.
            NextIsDue = _ => PreyIsBeingHunted(),
            Next = () =>
            {
                Find.TickManager.Pause();
                Messages.Message("SmartHunter.Test.Loading.Save".Translate(), MessageTypeDefOf.CautionInput, historical: false);
            },
        },

        // A rifle for everyone: a weapon that hunters already had may not use ammunition. The prey is never left, so that
        // only the lack of ammunition can end the hunt.
        new("SmartHunter.Test.OutOfAmmunition", "SmartHunter.Test.OutOfAmmunition.Expected",
            map => Begin(map, PreyState.Healthy, weapon: Rifle, oneShot: true, leaveBleedingPrey: false))
        {
            CanRun = () => HunterAmmunition.IsUsedBy(Rifle),
            UnavailableKey = "SmartHunter.Test.NeedsAmmunition",
        },

        new("SmartHunter.Test.UntilDeath", "SmartHunter.Test.UntilDeath.Expected",
            map => Begin(map, PreyState.BleedingOut, DownedSoon,
                thresholdTicks: UntilDeathThresholdTicks, countDowned: false)),

        UrgentHaulingTest("SmartHunter.Test.HaulPrey", "SmartHunter.Test.HaulPrey.Expected",
            AnimalRole.DesignatedPrey, UrgentHaulingGroups.DesignatedPrey),

        new("SmartHunter.Test.NeverLeft", "SmartHunter.Test.NeverLeft.Expected",
            map => Begin(map, PreyState.BleedingOut, UnderThreshold, leaveBleedingPrey: false)),

        // Each group of urgent hauling is tested with this group only. Only this test checks a group that is off: the unit
        // tests cover the others, which follow the same code.
        UrgentHaulingTest("SmartHunter.Test.PreyNotHauled", "SmartHunter.Test.PreyNotHauled.Expected",
            AnimalRole.DesignatedPrey, UrgentHaulingGroups.All & ~UrgentHaulingGroups.DesignatedPrey),

        UrgentHaulingTest("SmartHunter.Test.HaulWildAnimal", "SmartHunter.Test.HaulWildAnimal.Expected",
            AnimalRole.WildAnimal, UrgentHaulingGroups.WildAnimals),

        UrgentHaulingTest("SmartHunter.Test.HaulColonyAnimal", "SmartHunter.Test.HaulColonyAnimal.Expected",
            AnimalRole.ColonyAnimal, UrgentHaulingGroups.ColonyAnimals),

        // With the setting that would mark the corpse if Allow Tool was enabled.
        UrgentHaulingTest("SmartHunter.Test.WithoutAllowTool", "SmartHunter.Test.WithoutAllowTool.Expected",
            AnimalRole.WildAnimal, UrgentHaulingGroups.All, withAllowTool: false),

        new("SmartHunter.Test.DownedLeft", "SmartHunter.Test.DownedLeft.Expected",
            map => Begin(map, PreyState.DownedBleedingOut, DeadSoon, leaveDownedPrey: true)),

        new("SmartHunter.Test.DownedNotBleeding", "SmartHunter.Test.DownedNotBleeding.Expected",
            map => Begin(map, PreyState.Downed, leaveDownedPrey: true)),

        // The same situation as DownedLeft, with the setting off.
        new("SmartHunter.Test.DownedNotLeft", "SmartHunter.Test.DownedNotLeft.Expected",
            map => Begin(map, PreyState.DownedBleedingOut, DeadSoon, leaveDownedPrey: false)),

        // Leaving a prey that is bleeding out is off, so that the prey is hunted until it is downed. This also checks that
        // the two settings are independent.
        new("SmartHunter.Test.DownedDuringHunt", "SmartHunter.Test.DownedDuringHunt.Expected",
            map => Begin(map, PreyState.BleedingOut, UnderThreshold, leaveBleedingPrey: false, leaveDownedPrey: true))
        {
            NextIsDue = ticks => ticks >= TicksBeforeDowned && PreyIsBeingHunted(),
            Next = () => DownPrey(DeadSoon),
        },

        // The player gives the order in the right-click menu.
        new("SmartHunter.Test.ForceHunt", "SmartHunter.Test.ForceHunt.Expected",
            map => Begin(map, PreyState.BleedingOut, UnderThreshold)),

        new("SmartHunter.Test.ForceHuntDowned", "SmartHunter.Test.ForceHuntDowned.Expected",
            map => Begin(map, PreyState.DownedBleedingOut, UnderThreshold, leaveDownedPrey: true)),

        new("SmartHunter.Test.WithoutBloodLoss", "SmartHunter.Test.WithoutBloodLoss.Expected",
            map => Begin(map, PreyState.DownedBleedingOut, DeadSoon, leaveDownedPrey: true, kindName: PreyWithoutBloodLoss))
        {
            CanRun = () => ModsConfig.IdeologyActive,
            UnavailableKey = "SmartHunter.Test.NeedsIdeology",
        },

        UrgentHaulingTest("SmartHunter.Test.HaulInsectoid", "SmartHunter.Test.HaulInsectoid.Expected",
            AnimalRole.Insectoid, UrgentHaulingGroups.Insectoids),

        UrgentHaulingTest("SmartHunter.Test.HaulOtherFactionAnimal", "SmartHunter.Test.HaulOtherFactionAnimal.Expected",
            AnimalRole.OtherFactionAnimal, UrgentHaulingGroups.OtherFactionAnimals),

        // The player orders the hunt before the prey is left. The same situation as Left, where the hunters start by
        // themselves.
        new("SmartHunter.Test.PrioritizedHunt", "SmartHunter.Test.PrioritizedHunt.Expected",
            map => Begin(map, PreyState.BleedingOut, JustAboveThreshold, waitForOrder: true)),

        // The prey is only hunted once the player forces its hunt. The same situation as DownedDuringHunt, where the hunt
        // is not forced.
        new("SmartHunter.Test.ForceHuntThenDowned", "SmartHunter.Test.ForceHuntThenDowned.Expected",
            map => Begin(map, PreyState.BleedingOut, UnderThreshold, leaveDownedPrey: true))
        {
            NextIsDue = ticks => ticks >= TicksBeforeDowned && PreyIsBeingHunted(),
            Next = () => DownPrey(DeadSoon),
        },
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

    // A test in which an animal dies by itself. It is bleeding out, so that no hunter is hunting it when it dies, even when
    // it is designated for hunting. withAllowTool tells whether the test needs Allow Tool, or needs it to be disabled.
    private static HuntingTest UrgentHaulingTest(
        string labelKey, string expectedKey, AnimalRole role, UrgentHaulingGroups groups, bool withAllowTool = true) =>
        new(labelKey, expectedKey,
            map => Begin(map, PreyState.BleedingOut, UnderThreshold, role: role, urgentHaulingGroups: groups))
        {
            NextIsDue = ticks => ticks >= TicksBeforeDeath,
            Next = KillAnimal,
            CanRun = () => UrgentHauling.IsActive == withAllowTool,
            UnavailableKey = withAllowTool ? "SmartHunter.Test.NeedsAllowTool" : "SmartHunter.Test.NeedsNoAllowTool",
        };

    // Resets everything, applies the settings of the test, spawns its animal and sends the hunters to work. With
    // waitForOrder, pauses the game instead, so that the player gives the first order. Returns false when there is no
    // hunter.
    private static bool Begin(
        Map map,
        PreyState state,
        float hoursLeft = 0f,
        PreyTemper temper = PreyTemper.Peaceful,
        string weapon = null,
        bool oneShot = false,
        int thresholdTicks = SmartHunterSettings.DefaultThresholdTicks,
        bool countDowned = SmartHunterSettings.DefaultCountDowned,
        bool leaveBleedingPrey = SmartHunterSettings.DefaultLeaveBleedingPrey,
        bool leaveDownedPrey = SmartHunterSettings.DefaultLeaveDownedPrey,
        AnimalRole role = AnimalRole.DesignatedPrey,
        UrgentHaulingGroups urgentHaulingGroups = SmartHunterSettings.DefaultUrgentHaulingGroups,
        string kindName = null,
        bool waitForOrder = false)
    {
        if (!Reset(map, weapon))
        {
            return false;
        }

        if (oneShot)
        {
            foreach (Pawn hunter in Hunters(map))
            {
                HunterAmmunition.LeaveOneShot(hunter);
            }
        }

        SmartHunterMod.Settings.ThresholdTicks = thresholdTicks;
        SmartHunterMod.Settings.CountDowned = countDowned;
        SmartHunterMod.Settings.LeaveBleedingPrey = leaveBleedingPrey;
        SmartHunterMod.Settings.LeaveDownedPrey = leaveDownedPrey;
        SmartHunterMod.Settings.UrgentHaulingGroups = urgentHaulingGroups;
        if (waitForOrder)
        {
            // Before the prey is there: a hunter who is no longer drafted looks for work at once, and would hunt it.
            Undraft(map);
            Find.TickManager.Pause();
        }

        SpawnAnimalNearHunters(map, state, temper, hoursLeft, role, kindName);
        if (!waitForOrder)
        {
            SendHunters(map);
        }

        return true;
    }
}
