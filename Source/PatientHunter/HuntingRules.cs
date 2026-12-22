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
    // Minimum blood loss that downs, on its own, a creature that can lose consciousness.
    internal static readonly float MinBloodLossToDown;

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
        MinBloodLossToDown = BloodLossCalculator.MinBloodLossToDown(stages, LethalBloodLoss);
    }

    // True when the prey's time left is under the configured threshold, so hunting it further would only waste
    // ammunition. See HuntDecision for the exceptions.
    public static bool ShouldLeaveToBleedOut(Pawn prey, Pawn hunter) =>
        HuntDecision.ShouldLeaveToBleedOut(new Situation(prey, hunter), PatientHunterMod.Settings.ThresholdTicks);

    // Tells the player why a prey is left: its time left. The game's Health tab only shows the time until death, which
    // is much longer than the time until it is downed.
    internal static string BleedingOutReason(Pawn prey)
    {
        string timeLeft = TicksLeft(prey).ToStringTicksToPeriod(allowSeconds: false);
        string key = CountsUntilDeath(prey) ? "PatientHunter.BleedingOutUntilDeath" : "PatientHunter.BleedingOut";
        return key.Translate(timeLeft);
    }

    // These return the ticks until blood loss downs or kills the prey, or int.MaxValue for never. A prey that
    // never loses consciousness is not downed by blood loss: it is always estimated until it dies.
    internal static int TicksUntilDowned(Pawn prey) => TicksLeft(prey, untilDeath: prey.RaceProps.alwaysAwake);

    internal static int TicksUntilDeath(Pawn prey) => TicksLeft(prey, untilDeath: true);

    // The time compared with the threshold.
    private static int TicksLeft(Pawn prey) => TicksLeft(prey, CountsUntilDeath(prey));

    private static bool CountsUntilDeath(Pawn prey) =>
        !PatientHunterMod.Settings.CountDowned || prey.RaceProps.alwaysAwake;

    private static int TicksLeft(Pawn prey, bool untilDeath)
    {
        HediffSet hediffSet = prey.health.hediffSet;
        return BloodLossCalculator.TicksLeft(
            hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss)?.Severity ?? 0f,
            hediffSet.BleedRateTotal,
            MinBloodLossToDown,
            LethalBloodLoss,
            untilDeath);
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

        public int TicksLeft => HuntingRules.TicksLeft(prey);

        public bool PreyIsHostileToHunter => prey.HostileTo(hunter);
    }
}
