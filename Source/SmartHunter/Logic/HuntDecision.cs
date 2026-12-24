namespace SmartHunter.Logic;

// What the hunting decision needs to know about a hunter and its prey. The game implements it on top of its pawns;
// tests implement it with plain values. Each member is only read when the decision needs it.
public interface IHuntSituation
{
    // The prey is missing, despawned or dead. Read first: nothing else can be read about a missing prey.
    bool PreyIsGone { get; }

    bool PreyIsDowned { get; }

    // Only a ranged weapon uses ammunition.
    bool HunterHasRangedWeapon { get; }

    // Blood loss never downs such a prey: it is hunted until it dies, as in the vanilla game.
    bool PreyNeverLosesConsciousness { get; }

    // Until the prey is downed or dies, depending on the settings.
    int TicksLeft { get; }

    // Until the prey dies from blood loss, whatever the settings, or int.MaxValue for never.
    int TicksUntilDeath { get; }

    // The most expensive member: read last.
    bool PreyIsHostileToHunter { get; }
}

public static class HuntDecision
{
    // True when a setting lets the hunter leave the prey. The two settings are independent.
    // Generic so that a struct situation is not boxed: the end condition calls this every tick.
    public static bool ShouldLeave<TSituation>(
        TSituation situation, bool leaveBleedingPrey, bool leaveDownedPrey, int thresholdTicks)
        where TSituation : IHuntSituation =>
        (leaveBleedingPrey && ShouldLeaveToBleedOut(situation, thresholdTicks))
        || (leaveDownedPrey && ShouldLeaveDownedPrey(situation));

    // True when the hunter should leave the prey to bleed out instead of spending more ammunition on it.
    public static bool ShouldLeaveToBleedOut<TSituation>(TSituation situation, int thresholdTicks)
        where TSituation : IHuntSituation
    {
        if (situation.PreyIsGone || situation.PreyIsDowned || situation.PreyNeverLosesConsciousness
            || !situation.HunterHasRangedWeapon)
        {
            return false;
        }

        return situation.TicksLeft < thresholdTicks && !situation.PreyIsHostileToHunter;
    }

    // True when the hunter should let a downed prey die from blood loss instead of killing it. A prey that blood loss is
    // not expected to kill is still killed: it would stay downed until it recovers or starves. The hunter's weapon and
    // the prey's hostility do not matter: a downed prey is no threat, and is usually killed without ammunition.
    public static bool ShouldLeaveDownedPrey<TSituation>(TSituation situation)
        where TSituation : IHuntSituation =>
        !situation.PreyIsGone && situation.PreyIsDowned && situation.TicksUntilDeath != int.MaxValue;
}
