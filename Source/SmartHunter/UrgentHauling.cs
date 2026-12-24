using SmartHunter.Logic;
using RimWorld;
using Verse;

namespace SmartHunter;

// With Allow Tool, marks the corpses of animals to be hauled urgently, so that they do not rot where they died. The
// settings choose which animals. A hunter who has just killed their prey still carries it.
public static class UrgentHauling
{
    // Null without Allow Tool. Looked up by name, so that the mod does not depend on Allow Tool. The defs are loaded
    // before the patches, which are the first to use this class, are applied.
    private static readonly DesignationDef HaulUrgently =
        DefDatabase<DesignationDef>.GetNamedSilentFail("HaulUrgentlyDesignation");

    internal static bool IsActive => HaulUrgently != null;

    // To be called before the creature dies: the game then removes its hunting designation.
    internal static bool ShouldMarkCorpseOf(Pawn creature)
    {
        // Not on a map, such as in a caravan.
        Map map = creature.Map;
        if (map == null)
        {
            return false;
        }

        return UrgentHaulingDecision.ShouldHaulUrgently(
            SmartHunterMod.Settings.UrgentHaulingGroups,
            isDesignatedPrey: map.designationManager.DesignationOn(creature, DesignationDefOf.Hunt) != null,
            isAnimal: creature.RaceProps.Animal,
            isInsectoid: creature.RaceProps.Insect,
            belongsToColony: creature.Faction == Faction.OfPlayer,
            hasFaction: creature.Faction != null);
    }

    internal static void MarkCorpse(Corpse corpse)
    {
        // There may be no corpse on the map: some creatures leave none, and an explosion can destroy it. As with Allow
        // Tool's own order, a corpse that is already stored, or in a place not discovered yet, is not marked.
        if (corpse is not { Spawned: true } || corpse.IsInValidBestStorage() || corpse.Position.Fogged(corpse.Map))
        {
            return;
        }

        // Also allows the corpse, which the game may have forbidden. The game logs an error when a designation is added
        // twice.
        DesignationManager designations = corpse.Map.designationManager;
        if (designations.DesignationOn(corpse, HaulUrgently) == null)
        {
            designations.AddDesignation(new Designation(corpse, HaulUrgently));
        }
    }
}
