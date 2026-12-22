using System.Collections.Generic;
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
    // Minimum blood loss that makes a creature that can lose consciousness collapse on its own.
    internal static readonly float MinBloodLossToCollapse;

    // Blood loss at which any creature dies.
    private static readonly float LethalBloodLoss;

    static HuntingRules()
    {
        // The game uses a negative lethal severity for "never lethal". If a mod does that to blood loss, use the vanilla
        // value, 1, so that the estimates still make sense.
        float lethalSeverity = HediffDefOf.BloodLoss.lethalSeverity;
        LethalBloodLoss = lethalSeverity > 0f ? lethalSeverity : 1f;

        List<HediffStage> gameStages = HediffDefOf.BloodLoss.stages ?? [];
        IEnumerable<BloodLossCalculator.Stage> stages = gameStages.Select(ToCalculatorStage);
        MinBloodLossToCollapse = BloodLossCalculator.MinBloodLossToCollapse(stages, LethalBloodLoss);
    }

    // True when the prey is expected to collapse from blood loss within the configured threshold, so hunting it
    // further would only waste ammunition. See HuntDecision for the exceptions.
    public static bool ShouldLeaveToBleedOut(Pawn prey, Pawn hunter) =>
        HuntDecision.ShouldLeaveToBleedOut(new Situation(prey, hunter), PatientHunterMod.Settings.ThresholdTicks);

    // Ticks until the prey is expected to collapse from blood loss, or int.MaxValue for never.
    internal static int TicksUntilCollapse(Pawn prey)
    {
        HediffSet hediffSet = prey.health.hediffSet;
        return BloodLossCalculator.TicksUntilCollapse(
            hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss)?.Severity ?? 0f,
            hediffSet.BleedRateTotal,
            MinBloodLossToCollapse,
            LethalBloodLoss,
            prey.RaceProps.alwaysAwake);
    }

    // Converts a blood loss stage of the game into the calculator's own type, which uses no game type.
    private static BloodLossCalculator.Stage ToCalculatorStage(HediffStage stage) =>
        new(stage.minSeverity, ConsciousnessCap(stage));

    private static float ConsciousnessCap(HediffStage stage)
    {
        float cap = float.PositiveInfinity;
        foreach (PawnCapacityModifier capMod in stage.capMods ?? [])
        {
            if (capMod.capacity == PawnCapacityDefOf.Consciousness && capMod.setMax < cap)
            {
                cap = capMod.setMax;
            }
        }

        return cap;
    }

    private readonly struct Situation(Pawn prey, Pawn hunter) : IHuntSituation
    {
        public bool PreyIsGone => prey == null || !prey.Spawned || prey.Dead;

        public bool PreyIsDowned => prey.Downed;

        public bool HunterHasRangedWeapon => hunter.equipment?.Primary?.def.IsRangedWeapon == true;

        public int TicksUntilPreyCollapses => TicksUntilCollapse(prey);

        public bool PreyIsHostileToHunter => prey.HostileTo(hunter);
    }
}
