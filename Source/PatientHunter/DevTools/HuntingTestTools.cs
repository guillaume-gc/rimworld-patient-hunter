using System.Linq;
using PatientHunter.Logic;
using RimWorld;
using UnityEngine;
using Verse;

namespace PatientHunter.DevTools;

// Sets up the situations of docs/manual-tests.md. TestToolsWindow offers these tools, in development mode only.
public static class HuntingTestTools
{
    private const string TestSaveName = "PatientHunter-Test";
    // A muffalo can turn manhunter when hurt. An elk never does, and is about as large and as tough.
    private const string DefaultPreyKind = "Muffalo";
    private const string PeacefulPreyKind = "Elk";
    private const string HuntingWeapon = "Gun_BoltActionRifle";

    // Bleed rates, in blood loss gained per day.
    private const float FastBleedRate = 0.6f;
    private const float MinorBleedRate = BloodLossCalculator.MinBleedRateForBloodLoss / 2f;

    // An injury never takes more than this share of the torso's health, so that it cannot destroy it.
    private const float MaxTorsoDamageShare = 0.6f;

    public enum PreyState
    {
        Healthy,
        BleedingOut,
        MinorBleeding,
        Downed,
        HostileBleedingOut,
    }

    // Sets up the hunters, spawns one prey of each state but the hostile one near the colonists, and saves the game.
    public static void SetUpHuntingTest(Map map, bool peaceful)
    {
        SetUpHunters(map);

        IntVec3 root = map.mapPawns.FreeColonistsSpawned.FirstOrDefault()?.Position ?? map.Center;
        foreach (PreyState state in new[] { PreyState.Healthy, PreyState.BleedingOut, PreyState.MinorBleeding, PreyState.Downed })
        {
            if (!CellFinder.TryFindRandomCellNear(root, map, 30,
                    cell => cell.Standable(map) && !cell.Fogged(map) && cell.DistanceTo(root) >= 15f, out IntVec3 cell))
            {
                cell = root;
            }

            SpawnPrey(map, cell, state, peaceful);
        }

        // Saved the way the game's save dialog does it.
        LongEventHandler.QueueLongEvent(() => GameDataSaveLoader.SaveGame(TestSaveName), "SavingLongEvent",
            doAsynchronously: false, null);
        Messages.Message("PatientHunter.TestTools.SetUpDone".Translate(TestSaveName), MessageTypeDefOf.TaskCompletion,
            historical: false);
    }

    // Every free colonist that can hunt gets hunting enabled, and a rifle if they have no ranged weapon: any other weapon
    // is dropped. Their weapon is refilled if an ammunition mod is used. A message says what was done, or why
    // nothing was.
    public static void SetUpHunters(Map map)
    {
        ThingDef weaponDef = DefDatabase<ThingDef>.GetNamed(HuntingWeapon);
        int hunters = 0;
        int unableToHunt = 0;
        int prioritiesChanged = 0;
        int riflesGiven = 0;
        int weaponsRefilled = 0;
        foreach (Pawn colonist in map.mapPawns.FreeColonistsSpawned)
        {
            if (colonist.WorkTypeIsDisabled(WorkTypeDefOf.Hunting))
            {
                unableToHunt++;
                continue;
            }

            hunters++;
            if (colonist.workSettings != null)
            {
                // Without manual priorities, the game reads every enabled work type as 3: compare what it reads before
                // and after, rather than with 1, to count only the changes the player can see.
                int priorityBefore = colonist.workSettings.GetPriority(WorkTypeDefOf.Hunting);
                colonist.workSettings.SetPriority(WorkTypeDefOf.Hunting, 1);
                if (colonist.workSettings.GetPriority(WorkTypeDefOf.Hunting) != priorityBefore)
                {
                    prioritiesChanged++;
                }
            }

            if (weaponDef != null && colonist.equipment != null && colonist.equipment.Primary?.def.IsRangedWeapon != true)
            {
                var weapon = (ThingWithComps)ThingMaker.MakeThing(weaponDef, GenStuff.DefaultStuffFor(weaponDef));
                colonist.equipment.MakeRoomFor(weapon);
                colonist.equipment.AddEquipment(weapon);
                riflesGiven++;
            }

            if (WeaponRefill.Refill(colonist))
            {
                weaponsRefilled++;
            }
        }

        bool changed = prioritiesChanged > 0 || riflesGiven > 0 || weaponsRefilled > 0;
        Messages.Message(HuntersMessage(changed, hunters, unableToHunt, prioritiesChanged, riflesGiven, weaponsRefilled),
            changed ? MessageTypeDefOf.TaskCompletion : MessageTypeDefOf.NeutralEvent, historical: false);
    }

    private static string HuntersMessage(
        bool changed, int hunters, int unableToHunt, int prioritiesChanged, int riflesGiven, int weaponsRefilled)
    {
        if (hunters == 0)
        {
            return unableToHunt == 0
                ? "PatientHunter.TestTools.NoColonist".Translate()
                : "PatientHunter.TestTools.NoHunter".Translate(unableToHunt);
        }

        return changed
            ? "PatientHunter.TestTools.HuntersSetUp".Translate(
                hunters, prioritiesChanged, riflesGiven, weaponsRefilled, unableToHunt)
            : "PatientHunter.TestTools.HuntersAlreadySetUp".Translate(hunters, unableToHunt);
    }

    // A peaceful prey never turns manhunter when hurt. A prey spawned hostile is manhunter all the same.
    public static void SpawnPrey(Map map, IntVec3 cell, PreyState state, bool peaceful)
    {
        if (!cell.InBounds(map))
        {
            return;
        }

        PawnKindDef kind = DefDatabase<PawnKindDef>.GetNamedSilentFail(peaceful ? PeacefulPreyKind : DefaultPreyKind)
                           ?? DefDatabase<PawnKindDef>.AllDefs.First(def => def.RaceProps.Animal);
        Pawn prey = PawnGenerator.GeneratePawn(kind);
        GenSpawn.Spawn(prey, cell, map);

        switch (state)
        {
            case PreyState.BleedingOut:
            case PreyState.HostileBleedingOut:
                MakeBleedOut(prey);
                break;
            case PreyState.MinorBleeding:
                Bleed(prey, MinorBleedRate);
                break;
            case PreyState.Downed:
                HealthUtility.DamageUntilDowned(prey, allowBleedingWounds: false);
                break;
        }

        if (state == PreyState.HostileBleedingOut)
        {
            prey.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter, forced: true);
        }

        if (!prey.Dead)
        {
            map.designationManager.AddDesignation(new Designation(prey, DesignationDefOf.Hunt));
        }

        Report(prey, state);
    }

    // Bleeds fast, with enough blood loss to be downed within half the configured threshold.
    private static void MakeBleedOut(Pawn prey)
    {
        float bleedRate = Bleed(prey, FastBleedRate);
        float ticksUntilDowned = PatientHunterMod.Settings.ThresholdTicks / 2f;
        float daysUntilDowned = ticksUntilDowned / BloodLossCalculator.TicksPerDay;
        float bloodLossLeft = bleedRate * daysUntilDowned;
        float currentBloodLoss = HuntingRules.MinBloodLossToDown - bloodLossLeft;
        if (currentBloodLoss > 0f)
        {
            Hediff hediff = HediffMaker.MakeHediff(HediffDefOf.BloodLoss, prey);
            hediff.Severity = currentBloodLoss;
            prey.health.AddHediff(hediff);
        }
    }

    // Cuts the torso so that the prey bleeds at about the given rate, and returns the rate it actually bleeds at.
    private static float Bleed(Pawn prey, float bleedRate)
    {
        BodyPartRecord torso = prey.RaceProps.body.corePart;
        var cut = (Hediff_Injury)HediffMaker.MakeHediff(HediffDefOf.Cut, prey, torso);
        cut.Severity = 1f;
        prey.health.AddHediff(cut, torso);

        // The bleed rate grows linearly with the cut's severity: measure it at 1, then scale.
        float bleedRatePerSeverity = prey.health.hediffSet.BleedRateTotal;
        if (bleedRatePerSeverity > 0f)
        {
            float severityForBleedRate = bleedRate / bleedRatePerSeverity;
            float maxSeverity = torso.def.GetMaxHealth(prey) * MaxTorsoDamageShare;
            cut.Severity = Mathf.Min(severityForBleedRate, maxSeverity);
            prey.health.hediffSet.DirtyCache();
        }

        return prey.health.hediffSet.BleedRateTotal;
    }

    private static void Report(Pawn prey, PreyState state)
    {
        string downed = Delay(HuntingRules.TicksUntilDowned(prey));
        string death = Delay(HuntingRules.TicksUntilDeath(prey));
        Log.Message($"[Patient Hunter] Spawned {state} prey {prey.LabelShort}: bleed rate {prey.health.hediffSet.BleedRateTotal:0.###}/day, " +
                    $"downed {prey.Downed}, dead {prey.Dead}, expected to be downed {downed}, to die {death}.");
    }

    private static string Delay(int ticks)
    {
        float hours = ticks / (float)GenDate.TicksPerHour;
        return ticks == int.MaxValue ? "never" : $"in {hours:0.#} h";
    }
}
