using SmartHunter.Logic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SmartHunter;

public class SmartHunterSettings : ModSettings
{
    public const bool DefaultLeaveBleedingPrey = true;
    public const int DefaultThresholdTicks = 6 * GenDate.TicksPerHour;
    public const int MinThresholdTicks = GenDate.TicksPerHour / 4;
    public const int MaxThresholdTicks = 12 * GenDate.TicksPerHour;
    public const bool DefaultCountDowned = true;
    public const bool DefaultLeaveDownedPrey = false;
    public const UrgentHaulingScope DefaultUrgentHaulingScope = UrgentHaulingScope.AllAnimals;

    // Leave a prey that is bleeding out. When off, prey are hunted as in the vanilla game, and the next two settings have no
    // effect.
    public bool LeaveBleedingPrey = DefaultLeaveBleedingPrey;

    // Stop hunting a prey once it is expected to be downed by blood loss in fewer ticks than this.
    public int ThresholdTicks = DefaultThresholdTicks;

    // Compare the threshold with the time until the prey is downed. When off, only the time until it dies counts.
    public bool CountDowned = DefaultCountDowned;

    // Let a downed prey die from blood loss instead of killing it. Independent of the settings above.
    public bool LeaveDownedPrey = DefaultLeaveDownedPrey;

    // With Allow Tool, whose corpses are hauled urgently.
    public UrgentHaulingScope UrgentHaulingScope = DefaultUrgentHaulingScope;

    public void RestoreDefaults()
    {
        LeaveBleedingPrey = DefaultLeaveBleedingPrey;
        ThresholdTicks = DefaultThresholdTicks;
        CountDowned = DefaultCountDowned;
        LeaveDownedPrey = DefaultLeaveDownedPrey;
        UrgentHaulingScope = DefaultUrgentHaulingScope;
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref LeaveBleedingPrey, "leaveBleedingPrey", DefaultLeaveBleedingPrey);
        Scribe_Values.Look(ref ThresholdTicks, "thresholdTicks", DefaultThresholdTicks);
        Scribe_Values.Look(ref CountDowned, "countDowned", DefaultCountDowned);
        Scribe_Values.Look(ref LeaveDownedPrey, "leaveDownedPrey", DefaultLeaveDownedPrey);
        Scribe_Values.Look(ref UrgentHaulingScope, "urgentHaulingScope", DefaultUrgentHaulingScope);

        // The settings file can be edited by hand: keep the loaded value within the slider range.
        if (Scribe.mode == LoadSaveMode.LoadingVars)
        {
            ThresholdTicks = Mathf.Clamp(ThresholdTicks, MinThresholdTicks, MaxThresholdTicks);
        }
    }
}
