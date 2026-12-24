using System.Collections.Generic;
using System.Linq;
using SmartHunter.Logic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SmartHunter.DevTools;

// What the tests of HuntingTests are made of: resetting the situation, setting up the hunters and spawning animals.
public static class HuntingTestTools
{
    // A muffalo can turn manhunter when hurt. An elk never does, and is about as large and as tough.
    private const string DangerousPreyKind = "Muffalo";
    private const string PeacefulPreyKind = "Elk";
    private const string InsectoidKind = "Spelopede";

    public const string Rifle = "Gun_BoltActionRifle";

    // Bleed rates, in blood loss gained per day.
    private const float FastBleedRate = 0.6f;
    private const float MinorBleedRate = BloodLossCalculator.MinBleedRateForBloodLoss / 2f;

    // An injury never takes more than this share of the torso's health, so that it cannot destroy it.
    private const float MaxTorsoDamageShare = 0.6f;

    // Prey are spawned at this distance from a hunter, in cells: near enough to be shot soon.
    private const float MinPreyDistance = 15f;
    private const int MaxPreyDistance = 30;

    // The animals spawned and the weapons given since the last reset. Not saved: after loading a save, the weapons and the
    // corpses of the animals stay in the game.
    private static readonly List<Pawn> SpawnedAnimals = [];
    private static readonly List<Thing> GivenWeapons = [];

    // The hour at which a new game starts.
    private const int StartHour = 6;

    public enum PreyState
    {
        Healthy,
        BleedingOut,
        MinorBleeding,
        Downed,
        DownedBleedingOut,
    }

    // How the spawned animal reacts to being hunted.
    public enum PreyTemper
    {
        // Never turns manhunter when hurt.
        Peaceful,

        // Can turn manhunter when hurt.
        Dangerous,

        // Of a dangerous kind, but kept from moving and from ever turning manhunter.
        Neutralized,

        // Already manhunter.
        Hostile,
    }

    // What the spawned animal is for the colony.
    public enum AnimalRole
    {
        DesignatedPrey,
        WildAnimal,
        ColonyAnimal,

        // Of the faction of the hives, hostile to the colony.
        Insectoid,
        OtherFactionAnimal,
    }

    // Removes what could keep a test from running: what the tools added, the wild animals, the time of day, and the wounds,
    // mental states and schedules of the colonists. Then applies the mod's default settings, without changing the
    // player's, and sets up the hunters. Returns false, after telling the player why, when there is no hunter.
    public static bool Reset(Map map, string weaponForAll = null, bool showResult = false)
    {
        foreach (Pawn animal in SpawnedAnimals)
        {
            DestroyIfPresent(animal.Dead ? animal.Corpse : animal);
        }

        foreach (Thing weapon in GivenWeapons)
        {
            DestroyIfPresent(weapon);
        }

        SpawnedAnimals.Clear();
        GivenWeapons.Clear();
        NeutralizedPrey.Clear();
        RemoveWildAnimals(map);
        SetClockToMorning(map);
        foreach (Pawn colonist in map.mapPawns.FreeColonistsSpawned.ToList())
        {
            MakeAble(colonist);
            if (colonist.timetable != null)
            {
                // The game's default schedule.
                colonist.timetable = new Pawn_TimetableTracker(colonist);
            }
        }

        SmartHunterMod.UseTestSettings();
        return SetUpHunters(map, weaponForAll, showResult);
    }

    public static IEnumerable<Pawn> Hunters(Map map) =>
        map.mapPawns.FreeColonistsSpawned.Where(colonist => !colonist.WorkTypeIsDisabled(WorkTypeDefOf.Hunting));

    // Spawns an animal near a hunter.
    public static void SpawnAnimalNearHunters(
        Map map, PreyState state, PreyTemper temper, float hoursLeft, AnimalRole role, string kindName = null)
    {
        Pawn nearbyHunter = Hunters(map).FirstOrDefault();
        IntVec3 root = nearbyHunter?.Position ?? map.Center;
        if (!CellFinder.TryFindRandomCellNear(root, map, MaxPreyDistance,
                cell => cell.Standable(map) && !cell.Fogged(map) && cell.DistanceTo(root) >= MinPreyDistance
                        && (nearbyHunter == null || nearbyHunter.CanReach(cell, PathEndMode.OnCell, Danger.Deadly)),
                out IntVec3 cellNearHunter))
        {
            cellNearHunter = root;
        }

        SpawnAnimal(map, cellNearHunter, state, temper, hoursLeft, role, kindName);
    }

    // Spawns an animal of the given kind, or else an insectoid for this role, an elk when peaceful, or a muffalo.
    // hoursLeft is only used for an animal that is bleeding out: the time until it is downed, or until it dies when it is
    // already downed.
    public static void SpawnAnimal(
        Map map,
        IntVec3 cell,
        PreyState state,
        PreyTemper temper,
        float hoursLeft = 0f,
        AnimalRole role = AnimalRole.DesignatedPrey,
        string kindName = null)
    {
        if (!cell.InBounds(map))
        {
            return;
        }

        kindName ??= role == AnimalRole.Insectoid ? InsectoidKind
            : temper == PreyTemper.Peaceful ? PeacefulPreyKind
            : DangerousPreyKind;
        PawnKindDef kind = DefDatabase<PawnKindDef>.GetNamedSilentFail(kindName)
                           ?? DefDatabase<PawnKindDef>.AllDefs.First(def => def.RaceProps.Animal);
        Pawn animal = PawnGenerator.GeneratePawn(kind, FactionOf(role));
        GenSpawn.Spawn(animal, cell, map);
        SpawnedAnimals.Add(animal);

        switch (state)
        {
            case PreyState.BleedingOut:
                MakeBleedOut(animal, HuntingRules.MinBloodLossToDown, hoursLeft);
                break;
            case PreyState.MinorBleeding:
                Bleed(animal, MinorBleedRate);
                break;
            case PreyState.Downed:
                HealthUtility.DamageUntilDowned(animal, allowBleedingWounds: false);
                break;
            case PreyState.DownedBleedingOut:
                // Downed by its blood loss alone. An animal can die at random when it is downed: this flag of the game
                // prevents it.
                animal.health.forceDowned = true;
                MakeBleedOut(animal, HuntingRules.LethalBloodLoss, hoursLeft);
                animal.health.forceDowned = false;
                break;
        }

        switch (temper)
        {
            case PreyTemper.Neutralized:
                NeutralizedPrey.Add(animal);
                break;
            case PreyTemper.Hostile:
                animal.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter, forced: true);
                break;
        }

        if (role == AnimalRole.DesignatedPrey && !animal.Dead)
        {
            map.designationManager.AddDesignation(new Designation(animal, DesignationDefOf.Hunt));
        }

        Report(animal, role, state);
    }

    // Null for a wild animal. The ancients are a hidden faction, in every game: the death of their animal changes no
    // relation with the colony.
    private static Faction FactionOf(AnimalRole role) => role switch
    {
        AnimalRole.ColonyAnimal => Faction.OfPlayer,
        AnimalRole.Insectoid => Faction.OfInsects,
        AnimalRole.OtherFactionAnimal => Faction.OfAncients,
        _ => null,
    };

    // Removes the blood on the ground of the whole map, old or new, and tells the player how much there was.
    public static void CleanUpBlood(Map map)
    {
        HashSet<ThingDef> bloodDefs = BloodDefs();

        // A copy, because destroying filth removes it from the game's list.
        List<Thing> blood = map.listerThings.ThingsInGroup(ThingRequestGroup.Filth)
            .Where(filth => bloodDefs.Contains(filth.def))
            .ToList();
        foreach (Thing filth in blood)
        {
            filth.Destroy();
        }

        Messages.Message("SmartHunter.TestTools.BloodCleanedUp".Translate(blood.Count),
            MessageTypeDefOf.TaskCompletion, historical: false);
    }

    // The blood and blood smears of every creature of flesh. What mechanoids leave is not blood.
    private static HashSet<ThingDef> BloodDefs() =>
        DefDatabase<ThingDef>.AllDefs
            .Where(def => def.race is { IsFlesh: true })
            .SelectMany(def => new[] { def.race.BloodDef, def.race.BloodSmearDef })
            .Where(def => def != null)
            .ToHashSet();

    // Reduces the injuries of the last spawned prey until its blood loss no longer grows.
    public static void SlowBleeding()
    {
        Pawn prey = SpawnedAnimals.LastOrDefault();
        if (!IsInCurrentGame(prey) || prey.Dead || prey.Downed)
        {
            Messages.Message("SmartHunter.TestTools.TooLate".Translate(), MessageTypeDefOf.RejectInput, historical: false);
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
        SendHunters(prey.Map);
    }

    // Kills the last spawned animal without a killer, and makes the hunters look for work.
    public static void KillAnimal()
    {
        Pawn animal = SpawnedAnimals.LastOrDefault();
        if (!IsInCurrentGame(animal) || animal.Dead)
        {
            Messages.Message("SmartHunter.TestTools.TooLate".Translate(), MessageTypeDefOf.RejectInput, historical: false);
            return;
        }

        Map map = animal.Map;
        animal.Kill(null);
        SendHunters(map);
    }

    // Downs the last spawned prey by blood loss alone, whatever its hunter is doing, so that it dies in the given time.
    public static void DownPrey(float hoursLeft)
    {
        Pawn prey = SpawnedAnimals.LastOrDefault();
        if (!IsInCurrentGame(prey) || prey.Dead || prey.Downed)
        {
            Messages.Message("SmartHunter.TestTools.TooLate".Translate(), MessageTypeDefOf.RejectInput, historical: false);
            return;
        }

        HediffSet hediffSet = prey.health.hediffSet;
        float daysLeft = hoursLeft / GenDate.HoursPerDay;
        float bloodLossLeft = hediffSet.BleedRateTotal * daysLeft;
        float targetBloodLoss = HuntingRules.LethalBloodLoss - bloodLossLeft;
        float currentBloodLoss = hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss)?.Severity ?? 0f;

        // An animal can die at random when it is downed: this flag of the game prevents it.
        prey.health.forceDowned = true;
        HealthUtility.AdjustSeverity(prey, HediffDefOf.BloodLoss, targetBloodLoss - currentBloodLoss);
        prey.health.forceDowned = false;
    }

    // Whether a hunter has started to hunt the last spawned prey.
    public static bool PreyIsBeingHunted()
    {
        Pawn prey = SpawnedAnimals.LastOrDefault();
        return IsInCurrentGame(prey) && prey.Spawned && Hunters(prey.Map).Any(hunter =>
            hunter.CurJobDef == JobDefOf.Hunt && hunter.CurJob.targetA.Thing == prey);
    }

    // A drafted hunter cannot be ordered to hunt.
    public static void Undraft(Map map)
    {
        foreach (Pawn hunter in Hunters(map).ToList())
        {
            if (hunter.Drafted)
            {
                hunter.drafter.Drafted = false;
            }
        }
    }

    // Interrupts what the hunters are doing, and gives the last spawned prey to the first one allowed to hunt it. Left to
    // choose, a hunter could wander, relax or do other work first, depending on their schedule and work priorities.
    public static void SendHunters(Map map)
    {
        Pawn prey = SpawnedAnimals.LastOrDefault();
        foreach (Pawn hunter in Hunters(map).ToList())
        {
            // Several prey can be spawned in a row: a hunt in progress goes on, unless its prey was removed.
            bool isHunting = hunter.CurJobDef == JobDefOf.Hunt && hunter.CurJob.targetA.Thing is { Destroyed: false };
            if (isHunting)
            {
                continue;
            }

            if (hunter.Downed || hunter.InMentalState)
            {
                MakeAble(hunter);
            }

            if (hunter.Drafted)
            {
                hunter.drafter.Drafted = false;
            }

            Job hunt = IsInCurrentGame(prey) && prey.Spawned ? HuntAllowedByTheGame(hunter, prey) : null;
            if (hunt != null)
            {
                hunter.jobs.StartJob(hunt, JobCondition.InterruptForced);
            }
            else if (hunter.CurJob != null)
            {
                hunter.jobs.EndCurrentJob(JobCondition.InterruptForced);
            }
        }
    }

    // Asks the game's own work giver, which this mod patches: null for a prey that has to be left, or that another hunter
    // already hunts.
    private static Job HuntAllowedByTheGame(Pawn hunter, Pawn prey)
    {
        foreach (WorkGiverDef workGiverDef in WorkTypeDefOf.Hunting.workGiversByPriority)
        {
            if (workGiverDef.Worker is WorkGiver_Scanner workGiver
                && !workGiver.ShouldSkip(hunter)
                && workGiver.HasJobOnThing(hunter, prey))
            {
                return workGiver.JobOnThing(hunter, prey);
            }
        }

        return null;
    }

    // Every hunter gets hunting enabled, the best shooting and melee skills so that they rarely miss, a weapon, ammunition
    // if an ammunition mod is used, and all their needs filled, so that they hunt instead of eating or sleeping.
    // The weapon is weaponForAll when given, or else a rifle for those without a ranged weapon. Any other weapon they hold
    // is dropped.
    private static bool SetUpHunters(Map map, string weaponForAll, bool showResult)
    {
        List<Pawn> hunters = Hunters(map).ToList();
        int unableToHunt = map.mapPawns.FreeColonistsSpawned.Count - hunters.Count;
        if (hunters.Count == 0)
        {
            Messages.Message(
                unableToHunt == 0
                    ? "SmartHunter.TestTools.NoColonist".Translate()
                    : "SmartHunter.TestTools.NoHunter".Translate(unableToHunt),
                MessageTypeDefOf.RejectInput, historical: false);
            return false;
        }

        int weaponsGiven = 0;
        int weaponsRefilled = 0;
        foreach (Pawn hunter in hunters)
        {
            hunter.workSettings?.SetPriority(WorkTypeDefOf.Hunting, 1);
            MaximizeSkill(hunter, SkillDefOf.Shooting);
            MaximizeSkill(hunter, SkillDefOf.Melee);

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
                "SmartHunter.TestTools.ResetDone".Translate(hunters.Count, weaponsGiven, weaponsRefilled, unableToHunt),
                MessageTypeDefOf.TaskCompletion, historical: false);
        }

        return true;
    }

    private static void MaximizeSkill(Pawn hunter, SkillDef skillDef)
    {
        SkillRecord skill = hunter.skills?.GetSkill(skillDef);
        if (skill != null)
        {
            skill.Level = SkillRecord.MaxLevel;
        }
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

    // Sets the clock to 6 in the morning of the same day, so that starting many tests does not make days go by. It moves the
    // date of the game's start, not the ticks counted since: going back on these would leave cooldowns and cached values
    // in the future, and block them for hours.
    private static void SetClockToMorning(Map map)
    {
        TickManager tickManager = Find.TickManager;
        int ticksSinceMorning = GenLocalDate.DayTick(map) - StartHour * GenDate.TicksPerHour;
        int gameStartTick = tickManager.gameStartAbsTick - ticksSinceMorning;

        // The game takes 0 for "not set".
        tickManager.gameStartAbsTick = gameStartTick == 0 ? 1 : gameStartTick;
    }

    // Heals the colonist, and ends their mental state and stun.
    private static void MakeAble(Pawn colonist)
    {
        // Does not return the parts replaced by an artificial one.
        foreach (Hediff_MissingPart missingPart in colonist.health.hediffSet.GetMissingPartsCommonAncestors().ToList())
        {
            colonist.health.RestorePart(missingPart.Part);
        }

        // Wounds, illnesses, blood loss, addictions. The game marks what cannot be cured, such as the effects of genes.
        foreach (Hediff hediff in colonist.health.hediffSet.hediffs.ToList())
        {
            bool isCurable = hediff.def.isBad && hediff.def.everCurableByItem;
            bool isBodyPart = hediff.def.countsAsAddedPartOrImplant || hediff is Hediff_AddedPart or Hediff_MissingPart;

            // Removing one can remove others.
            if (isCurable && !isBodyPart && colonist.health.hediffSet.hediffs.Contains(hediff))
            {
                colonist.health.RemoveHediff(hediff);
            }
        }

        colonist.MentalState?.RecoverFromState();
        colonist.stances?.stunner?.StopStun();
    }

    // So that hunters have no other prey than the one of the test. This also removes the prey spawned before loading a
    // save. The animals of the colony, or of visitors, have a faction: they stay.
    private static void RemoveWildAnimals(Map map)
    {
        // A copy, because destroying an animal removes it from the game's list.
        foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned.ToList())
        {
            if (pawn.RaceProps.Animal && pawn.Faction == null)
            {
                DestroyIfPresent(pawn);
            }
        }
    }

    private static void DestroyIfPresent(Thing thing)
    {
        if (IsInCurrentGame(thing))
        {
            thing.Destroy();
        }
    }

    // Bleeds fast, with enough blood loss to reach the target in the given time.
    private static void MakeBleedOut(Pawn prey, float targetBloodLoss, float hoursLeft)
    {
        float bleedRate = Bleed(prey, FastBleedRate);
        float daysLeft = hoursLeft / GenDate.HoursPerDay;
        float bloodLossLeft = bleedRate * daysLeft;
        float currentBloodLoss = targetBloodLoss - bloodLossLeft;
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

    private static void Report(Pawn animal, AnimalRole role, PreyState state)
    {
        string downed = Delay(HuntingRules.TicksUntilDowned(animal));
        string death = Delay(HuntingRules.TicksUntilDeath(animal));
        Log.Message($"[Smart Hunter] Spawned {state} {role} {animal.LabelShort}: " +
                    $"bleed rate {animal.health.hediffSet.BleedRateTotal:0.###}/day, downed {animal.Downed}, dead {animal.Dead}, " +
                    $"expected to be downed {downed}, to die {death}.");
    }

    private static string Delay(int ticks)
    {
        float hours = ticks / (float)GenDate.TicksPerHour;
        return ticks == int.MaxValue ? "never" : $"in {hours:0.#} h";
    }
}
