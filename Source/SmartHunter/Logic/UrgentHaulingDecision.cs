namespace SmartHunter.Logic;

// The setting: whose corpses are hauled urgently. The names are written in the settings file: renaming one would reset
// the players' choice.
public enum UrgentHaulingScope
{
    AllAnimals,
    AllExceptColonyAnimals,
    DesignatedPrey,
    None,
}

public static class UrgentHaulingDecision
{
    // Unless nothing is hauled urgently, a prey designated for hunting always counts, even one that is not an animal, such as a wild man.
    public static bool ShouldHaulUrgently(
        UrgentHaulingScope scope,
        bool isDesignatedPrey,
        bool isAnimal,
        bool belongsToColony) => scope switch
    {
        UrgentHaulingScope.AllAnimals => isDesignatedPrey || isAnimal,
        UrgentHaulingScope.AllExceptColonyAnimals => isDesignatedPrey || (isAnimal && !belongsToColony),
        UrgentHaulingScope.DesignatedPrey => isDesignatedPrey,
        _ => false,
    };
}
