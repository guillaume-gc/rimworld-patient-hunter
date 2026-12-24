using System;

namespace SmartHunter.Logic;

// The setting: the groups whose corpses are hauled urgently. A creature belongs to one group at most.
[Flags]
public enum UrgentHaulingGroups
{
    None = 0,

    // Designated for hunting, whatever the creature is: an animal, an insectoid or a wild man.
    DesignatedPrey = 1,

    // Without a faction, and not designated for hunting.
    WildAnimals = 2,

    ColonyAnimals = 4,

    // Except those of the colony.
    Insectoids = 8,

    // Those of visitors, traders or raiders, for example.
    OtherFactionAnimals = 16,

    All = DesignatedPrey | WildAnimals | ColonyAnimals | Insectoids | OtherFactionAnimals,
}

// The setting that UrgentHaulingGroups replaced, only read from the settings files written up to version 1.2.1. The names
// are those written in these files.
public enum OldUrgentHaulingScope
{
    AllAnimals,
    AllExceptColonyAnimals,
    DesignatedPrey,
    None,
}

public static class UrgentHaulingDecision
{
    // Without insectoids: hauling their corpses can send colonists into an infestation.
    public const UrgentHaulingGroups DefaultGroups = UrgentHaulingGroups.All & ~UrgentHaulingGroups.Insectoids;

    public static bool ShouldHaulUrgently(
        UrgentHaulingGroups groups,
        bool isDesignatedPrey,
        bool isAnimal,
        bool isInsectoid,
        bool belongsToColony,
        bool hasFaction)
    {
        UrgentHaulingGroups group = GroupOf(isDesignatedPrey, isAnimal, isInsectoid, belongsToColony, hasFaction);
        return (groups & group) != 0;
    }

    // The groups that keep what the player chose with the old setting. AllAnimals was its default, which was never written in
    // the settings file: it cannot be told from a player who chose nothing, and gives the default groups.
    public static UrgentHaulingGroups GroupsOf(OldUrgentHaulingScope scope) => scope switch
    {
        OldUrgentHaulingScope.AllExceptColonyAnimals => UrgentHaulingGroups.All & ~UrgentHaulingGroups.ColonyAnimals,
        OldUrgentHaulingScope.DesignatedPrey => UrgentHaulingGroups.DesignatedPrey,
        OldUrgentHaulingScope.None => UrgentHaulingGroups.None,
        _ => DefaultGroups,
    };

    // The first group that matches. None for a creature that is never hauled urgently, such as a colonist.
    private static UrgentHaulingGroups GroupOf(
        bool isDesignatedPrey,
        bool isAnimal,
        bool isInsectoid,
        bool belongsToColony,
        bool hasFaction)
    {
        if (isDesignatedPrey)
        {
            return UrgentHaulingGroups.DesignatedPrey;
        }

        if (!isAnimal)
        {
            return UrgentHaulingGroups.None;
        }

        if (belongsToColony)
        {
            return UrgentHaulingGroups.ColonyAnimals;
        }

        if (isInsectoid)
        {
            return UrgentHaulingGroups.Insectoids;
        }

        return hasFaction ? UrgentHaulingGroups.OtherFactionAnimals : UrgentHaulingGroups.WildAnimals;
    }
}
