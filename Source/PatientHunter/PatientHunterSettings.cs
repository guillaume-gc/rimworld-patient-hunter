using RimWorld;
using UnityEngine;
using Verse;

namespace PatientHunter;

public class PatientHunterSettings : ModSettings
{
    public const int DefaultThresholdTicks = 6 * GenDate.TicksPerHour;
    public const int MinThresholdTicks = GenDate.TicksPerHour / 4;
    public const int MaxThresholdTicks = 12 * GenDate.TicksPerHour;
    public const bool DefaultCountDowned = true;

    // Stop hunting a prey once it is expected to be downed by blood loss in fewer ticks than this.
    public int ThresholdTicks = DefaultThresholdTicks;

    // Compare the threshold with the time until the prey is downed. When off, only the time until it dies counts.
    public bool CountDowned = DefaultCountDowned;

    public void RestoreDefaults()
    {
        ThresholdTicks = DefaultThresholdTicks;
        CountDowned = DefaultCountDowned;
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref ThresholdTicks, "thresholdTicks", DefaultThresholdTicks);
        Scribe_Values.Look(ref CountDowned, "countDowned", DefaultCountDowned);

        // The settings file can be edited by hand: keep the loaded value within the slider range.
        if (Scribe.mode == LoadSaveMode.LoadingVars)
        {
            ThresholdTicks = Mathf.Clamp(ThresholdTicks, MinThresholdTicks, MaxThresholdTicks);
        }
    }
}
