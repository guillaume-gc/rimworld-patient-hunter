using System.Linq;
using PatientHunter.Logic;
using RimWorld;
using Verse;

namespace PatientHunter;

// Connects the hunting decision in PatientHunter.Logic to the game's pawns. Static data is read from the defs,
// which are loaded before this class is initialized.
[StaticConstructorOnStartup]
public static class HuntingRules
{
    // Blood loss severity at which a creature that can lose consciousness collapses.
    internal static readonly float CollapseSeverity;

    // Blood loss severity at which any creature dies.
    internal static readonly float LethalSeverity;

    static HuntingRules()
    {
        HediffDef bloodLoss = HediffDefOf.BloodLoss;
        LethalSeverity = bloodLoss.lethalSeverity > 0f ? bloodLoss.lethalSeverity : 1f;
        CollapseSeverity = BloodLoss.CollapseSeverity(
            (bloodLoss.stages ?? []).Select(stage => new BloodLoss.Stage(stage.minSeverity, ConsciousnessMax(stage))),
            LethalSeverity);
    }

    // True when the prey is expected to collapse from blood loss within the configured threshold, so hunting it
    // further would only waste ammunition. See HuntDecision for the exceptions.
    public static bool ShouldLeaveToBleedOut(Pawn prey, Pawn hunter) =>
        HuntDecision.ShouldLeaveToBleedOut(new Situation(prey, hunter), PatientHunterMod.Settings.ThresholdTicks);

    private static float ConsciousnessMax(HediffStage stage)
    {
        float max = float.PositiveInfinity;
        foreach (PawnCapacityModifier capMod in stage.capMods ?? [])
        {
            if (capMod.capacity == PawnCapacityDefOf.Consciousness && capMod.setMax < max)
            {
                max = capMod.setMax;
            }
        }

        return max;
    }

    private readonly struct Situation(Pawn prey, Pawn hunter) : IHuntSituation
    {
        public bool PreyIsGone => prey == null || !prey.Spawned || prey.Dead;

        public bool PreyIsDowned => prey.Downed;

        public bool HunterHasRangedWeapon => hunter.equipment?.Primary?.def.IsRangedWeapon == true;

        public int TicksUntilPreyCollapses
        {
            get
            {
                HediffSet hediffSet = prey.health.hediffSet;
                return BloodLoss.TicksUntilCollapse(
                    hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss)?.Severity ?? 0f,
                    hediffSet.BleedRateTotal,
                    CollapseSeverity,
                    LethalSeverity,
                    prey.RaceProps.alwaysAwake);
            }
        }

        public bool PreyIsHostileToHunter => prey.HostileTo(hunter);
    }
}
