using RimWorld;
using UnityEngine;
using Verse;

namespace PatientHunter;

public class PatientHunterSettings : ModSettings
{
    public const int DefaultThresholdTicks = 6 * GenDate.TicksPerHour;
    public const int MinThresholdTicks = GenDate.TicksPerHour / 4;
    public const int MaxThresholdTicks = 12 * GenDate.TicksPerHour;

    public const int DefaultFollowDistance = 12;
    public const int MinFollowDistance = 3;
    public const int MaxFollowDistance = 30;

    // Stop firing once the prey is expected to bleed out in fewer ticks than this.
    public int ThresholdTicks = DefaultThresholdTicks;

    // Distance, in cells, at which the hunter follows a prey that is bleeding out.
    public int FollowDistance = DefaultFollowDistance;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref ThresholdTicks, "thresholdTicks", DefaultThresholdTicks);
        Scribe_Values.Look(ref FollowDistance, "followDistance", DefaultFollowDistance);

        // The settings file can be edited by hand: keep loaded values within the slider ranges.
        if (Scribe.mode == LoadSaveMode.LoadingVars)
        {
            ThresholdTicks = Mathf.Clamp(ThresholdTicks, MinThresholdTicks, MaxThresholdTicks);
            FollowDistance = Mathf.Clamp(FollowDistance, MinFollowDistance, MaxFollowDistance);
        }
    }
}
