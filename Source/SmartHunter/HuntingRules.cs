using System.Collections.Generic;
using System.Linq;
using SmartHunter.Logic;
using RimWorld;
using Verse;

namespace SmartHunter;

// Connects the hunting decision in SmartHunter.Logic to the game's pawns. Static data is read from the defs,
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

    // True when the player lets hunters leave a prey, and its time left is under the configured threshold, so hunting it further would only waste
    // ammunition. See HuntDecision for the exceptions.
    public static bool ShouldLeaveToBleedOut(Pawn prey, Pawn hunter) =>
        SmartHunterMod.Settings.LeaveBleedingPrey
        && HuntDecision.ShouldLeaveToBleedOut(new Situation(prey, hunter), SmartHunterMod.Settings.ThresholdTicks);

    // Tells the player why a prey is left: its time left. The game's Health tab only shows the time until death, which
    // is much longer than the time until it is downed.
    internal static string BleedingOutReason(Pawn prey)
    {
        string timeLeft = TicksLeft(prey).ToStringTicksToPeriod(allowSeconds: false);
        string key = SmartHunterMod.Settings.CountDowned
            ? "SmartHunter.BleedingOut"
            : "SmartHunter.BleedingOutUntilDeath";
        return key.Translate(timeLeft);
    }

    // These return the ticks until blood loss downs or kills the prey, or int.MaxValue for never. They are not meant for
    // a prey that never loses consciousness: HuntDecision excludes it first.
    internal static int TicksUntilDowned(Pawn prey) => TicksLeft(prey, untilDeath: false);

    internal static int TicksUntilDeath(Pawn prey) => TicksLeft(prey, untilDeath: true);

    // The time compared with the threshold.
    private static int TicksLeft(Pawn prey) => TicksLeft(prey, untilDeath: !SmartHunterMod.Settings.CountDowned);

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

        public bool PreyNeverLosesConsciousness => prey.RaceProps.alwaysAwake;

        public bool HunterHasRangedWeapon => hunter.equipment?.Primary?.def.IsRangedWeapon == true;

        public int TicksLeft => HuntingRules.TicksLeft(prey);

        public bool PreyIsHostileToHunter => prey.HostileTo(hunter);
    }
}
