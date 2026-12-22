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
    internal static readonly float LethalBloodLoss;

    static HuntingRules()
    {
        HediffDef bloodLossDef = HediffDefOf.BloodLoss;
        LethalBloodLoss = bloodLossDef.lethalSeverity > 0f ? bloodLossDef.lethalSeverity : 1f;
        MinBloodLossToCollapse = BloodLossCalculator.MinBloodLossToCollapse(
            (bloodLossDef.stages ?? []).Select(stage =>
                new BloodLossCalculator.Stage(stage.minSeverity, ConsciousnessCap(stage))),
            LethalBloodLoss);
    }

    // True when the prey is expected to collapse from blood loss within the configured threshold, so hunting it
    // further would only waste ammunition. See HuntDecision for the exceptions.
    public static bool ShouldLeaveToBleedOut(Pawn prey, Pawn hunter) =>
        HuntDecision.ShouldLeaveToBleedOut(new Situation(prey, hunter), PatientHunterMod.Settings.ThresholdTicks);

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

        public int TicksUntilPreyCollapses
        {
            get
            {
                HediffSet hediffSet = prey.health.hediffSet;
                return BloodLossCalculator.TicksUntilCollapse(
                    hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss)?.Severity ?? 0f,
                    hediffSet.BleedRateTotal,
                    MinBloodLossToCollapse,
                    LethalBloodLoss,
                    prey.RaceProps.alwaysAwake);
            }
        }

        public bool PreyIsHostileToHunter => prey.HostileTo(hunter);
    }
}
