using RimWorld;
using Verse;

namespace PatientHunter;

public class PatientHunterSettings : ModSettings
{
    public const int DefaultThresholdTicks = 6 * GenDate.TicksPerHour;
    public const int DefaultFollowDistance = 12;

    // Stop firing once the prey is expected to bleed out in fewer ticks than this.
    public int ThresholdTicks = DefaultThresholdTicks;

    // Distance, in cells, at which the hunter follows a prey that is bleeding out.
    public int FollowDistance = DefaultFollowDistance;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref ThresholdTicks, "thresholdTicks", DefaultThresholdTicks);
        Scribe_Values.Look(ref FollowDistance, "followDistance", DefaultFollowDistance);
    }
}
