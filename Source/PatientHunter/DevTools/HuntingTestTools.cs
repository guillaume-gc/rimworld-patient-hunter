using System.Collections.Generic;
using System.Linq;
using PatientHunter.Logic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace PatientHunter.DevTools;

// What the tests of HuntingTests are made of: resetting the situation, setting up the hunters and spawning prey.
public static class HuntingTestTools
{
    // A muffalo can turn manhunter when hurt. An elk never does, and is about as large and as tough.
    private const string HostilePreyKind = "Muffalo";
    private const string PeacefulPreyKind = "Elk";

    public const string Rifle = "Gun_BoltActionRifle";

    // Bleed rates, in blood loss gained per day.
    private const float FastBleedRate = 0.6f;
    private const float MinorBleedRate = BloodLossCalculator.MinBleedRateForBloodLoss / 2f;

    // An injury never takes more than this share of the torso's health, so that it cannot destroy it.
    private const float MaxTorsoDamageShare = 0.6f;

    // Prey are spawned at this distance from a hunter, in cells: near enough to be shot soon.
    private const float MinPreyDistance = 15f;
    private const int MaxPreyDistance = 30;

    // The prey spawned and the weapons given since the last reset. Not saved: after loading a save, they stay in the game.
    private static readonly List<Pawn> SpawnedPrey = [];
    private static readonly List<Thing> GivenWeapons = [];

    public enum PreyState
    {
        Healthy,
        BleedingOut,
        MinorBleeding,
        Downed,
    }

    // Removes what the tools added, restores the mod's default settings and sets up the hunters. Returns false, after
    // telling the player why, when there is no hunter.
    public static bool Reset(Map map, string weaponForAll = null, bool showResult = false)
    {
        foreach (Pawn prey in SpawnedPrey)
        {
            DestroyIfPresent(prey.Dead ? prey.Corpse : prey);
        }

        foreach (Thing weapon in GivenWeapons)
        {
            DestroyIfPresent(weapon);
        }

        SpawnedPrey.Clear();
        GivenWeapons.Clear();
        PatientHunterMod.Settings.RestoreDefaults();
        return SetUpHunters(map, weaponForAll, showResult);
    }

    public static IEnumerable<Pawn> Hunters(Map map) =>
        map.mapPawns.FreeColonistsSpawned.Where(colonist => !colonist.WorkTypeIsDisabled(WorkTypeDefOf.Hunting));

    // Spawns a prey near a hunter.
    public static void SpawnPreyNearHunters(Map map, PreyState state, bool hostile, float hoursUntilDowned)
    {
        IntVec3 root = Hunters(map).FirstOrDefault()?.Position ?? map.Center;
        if (!CellFinder.TryFindRandomCellNear(root, map, MaxPreyDistance,
                cell => cell.Standable(map) && !cell.Fogged(map) && cell.DistanceTo(root) >= MinPreyDistance,
                out IntVec3 preyCell))
        {
            preyCell = root;
        }

        SpawnPrey(map, preyCell, state, hostile, hoursUntilDowned);
    }

    // Spawns a prey designated for hunting: a manhunter muffalo when hostile, or else an elk. hoursUntilDowned is only
    // used for a prey that is bleeding out.
    public static void SpawnPrey(Map map, IntVec3 cell, PreyState state, bool hostile, float hoursUntilDowned = 0f)
    {
        if (!cell.InBounds(map))
        {
            return;
        }

        PawnKindDef kind = DefDatabase<PawnKindDef>.GetNamedSilentFail(hostile ? HostilePreyKind : PeacefulPreyKind)
                           ?? DefDatabase<PawnKindDef>.AllDefs.First(def => def.RaceProps.Animal);
        Pawn prey = PawnGenerator.GeneratePawn(kind);
        GenSpawn.Spawn(prey, cell, map);
        SpawnedPrey.Add(prey);

        switch (state)
        {
            case PreyState.BleedingOut:
                MakeBleedOut(prey, hoursUntilDowned);
                break;
            case PreyState.MinorBleeding:
                Bleed(prey, MinorBleedRate);
                break;
            case PreyState.Downed:
                HealthUtility.DamageUntilDowned(prey, allowBleedingWounds: false);
                break;
        }

        if (hostile)
        {
            prey.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter, forced: true);
        }

        if (!prey.Dead)
        {
            map.designationManager.AddDesignation(new Designation(prey, DesignationDefOf.Hunt));
        }

        Report(prey, state);
    }

    // Reduces the injuries of the last spawned prey until its blood loss no longer grows.
    public static void SlowBleeding()
    {
        Pawn prey = SpawnedPrey.LastOrDefault();
        if (!IsInCurrentGame(prey) || prey.Dead || prey.Downed)
        {
            Messages.Message("PatientHunter.TestTools.TooLate".Translate(), MessageTypeDefOf.RejectInput, historical: false);
            return;
        }

        HediffSet hediffSet = prey.health.hediffSet;
        float bleedRate = hediffSet.BleedRateTotal;
        if (bleedRate <= MinorBleedRate)
        {
            return;
        }

        // The bleed rate grows linearly with the severity of the injuries.
        float severityFactor = MinorBleedRate / bleedRate;
        foreach (Hediff_Injury injury in hediffSet.hediffs.OfType<Hediff_Injury>())
        {
            injury.Severity *= severityFactor;
        }

        hediffSet.DirtyCache();
    }

    // Whether a hunter has started to hunt the last spawned prey.
    public static bool PreyIsBeingHunted()
    {
        Pawn prey = SpawnedPrey.LastOrDefault();
        return IsInCurrentGame(prey) && prey.Spawned && Hunters(prey.Map).Any(hunter =>
            hunter.CurJobDef == JobDefOf.Hunt && hunter.CurJob.targetA.Thing == prey);
    }

    // Makes the hunters look for work at once, instead of finishing what they are doing.
    public static void InterruptHunters(Map map)
    {
        foreach (Pawn hunter in Hunters(map).ToList())
        {
            if (hunter.Downed || hunter.InMentalState)
            {
                continue;
            }

            if (hunter.Drafted)
            {
                hunter.drafter.Drafted = false;
            }

            if (hunter.CurJob != null)
            {
                hunter.jobs.EndCurrentJob(JobCondition.InterruptForced);
            }
        }
    }

    // Every hunter gets hunting enabled, a weapon, ammunition if an ammunition mod is used, and all their needs filled,
    // so that they hunt instead of eating or sleeping. The weapon is weaponForAll when given, or else a rifle for those
    // without a ranged weapon. Any other weapon they hold is dropped.
    private static bool SetUpHunters(Map map, string weaponForAll, bool showResult)
    {
        List<Pawn> hunters = Hunters(map).ToList();
        int unableToHunt = map.mapPawns.FreeColonistsSpawned.Count - hunters.Count;
        if (hunters.Count == 0)
        {
            Messages.Message(
                unableToHunt == 0
                    ? "PatientHunter.TestTools.NoColonist".Translate()
                    : "PatientHunter.TestTools.NoHunter".Translate(unableToHunt),
                MessageTypeDefOf.RejectInput, historical: false);
            return false;
        }

        int weaponsGiven = 0;
        int weaponsRefilled = 0;
        foreach (Pawn hunter in hunters)
        {
            hunter.workSettings?.SetPriority(WorkTypeDefOf.Hunting, 1);

            bool needsWeapon = weaponForAll != null || hunter.equipment?.Primary?.def.IsRangedWeapon != true;
            if (needsWeapon && GiveWeapon(hunter, weaponForAll ?? Rifle))
            {
                weaponsGiven++;
            }

            if (HunterAmmunition.Refill(hunter))
            {
                weaponsRefilled++;
            }

            FillNeeds(hunter);
        }

        if (showResult)
        {
            Messages.Message(
                "PatientHunter.TestTools.ResetDone".Translate(hunters.Count, weaponsGiven, weaponsRefilled, unableToHunt),
                MessageTypeDefOf.TaskCompletion, historical: false);
        }

        return true;
    }

    private static bool GiveWeapon(Pawn hunter, string weaponDefName)
    {
        ThingDef weaponDef = DefDatabase<ThingDef>.GetNamed(weaponDefName);
        if (weaponDef == null || hunter.equipment == null)
        {
            return false;
        }

        var weapon = (ThingWithComps)ThingMaker.MakeThing(weaponDef, GenStuff.DefaultStuffFor(weaponDef));
        hunter.equipment.MakeRoomFor(weapon);
        hunter.equipment.AddEquipment(weapon);
        GivenWeapons.Add(weapon);
        return true;
    }

    // Fills every need: food, rest, recreation, and those that DLCs or other mods add.
    private static void FillNeeds(Pawn hunter)
    {
        if (hunter.needs == null)
        {
            return;
        }

        foreach (Need need in hunter.needs.AllNeeds)
        {
            need.CurLevelPercentage = 1f;
        }
    }

    // False for what was added before loading a save: it belongs to a game that is no longer played.
    private static bool IsInCurrentGame(Thing thing) =>
        thing is { Destroyed: false, MapHeld: not null } && Find.Maps.Contains(thing.MapHeld);

    private static void DestroyIfPresent(Thing thing)
    {
        if (IsInCurrentGame(thing))
        {
            thing.Destroy();
        }
    }

    // Bleeds fast, with enough blood loss to be downed in the given time.
    private static void MakeBleedOut(Pawn prey, float hoursUntilDowned)
    {
        float bleedRate = Bleed(prey, FastBleedRate);
        float daysUntilDowned = hoursUntilDowned / GenDate.HoursPerDay;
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
        Log.Message($"[Patient Hunter] Spawned {state} prey {prey.LabelShort}: " +
                    $"bleed rate {prey.health.hediffSet.BleedRateTotal:0.###}/day, downed {prey.Downed}, dead {prey.Dead}, " +
                    $"expected to be downed {downed}, to die {death}.");
    }

    private static string Delay(int ticks)
    {
        float hours = ticks / (float)GenDate.TicksPerHour;
        return ticks == int.MaxValue ? "never" : $"in {hours:0.#} h";
    }
}
