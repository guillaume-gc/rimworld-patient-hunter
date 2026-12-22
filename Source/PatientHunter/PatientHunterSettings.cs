using RimWorld;
using UnityEngine;
using Verse;

namespace PatientHunter;

public class PatientHunterSettings : ModSettings
{
    public const int DefaultThresholdTicks = 6 * GenDate.TicksPerHour;
    public const int MinThresholdTicks = GenDate.TicksPerHour / 4;
    public const int MaxThresholdTicks = 12 * GenDate.TicksPerHour;

    // Stop hunting a prey once it is expected to collapse from blood loss in fewer ticks than this.
    public int ThresholdTicks = DefaultThresholdTicks;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref ThresholdTicks, "thresholdTicks", DefaultThresholdTicks);

        // The settings file can be edited by hand: keep the loaded value within the slider range.
        if (Scribe.mode == LoadSaveMode.LoadingVars)
        {
            ThresholdTicks = Mathf.Clamp(ThresholdTicks, MinThresholdTicks, MaxThresholdTicks);
        }
    }
}
