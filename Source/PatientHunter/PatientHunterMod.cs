using RimWorld;
using UnityEngine;
using Verse;

namespace PatientHunter;

public class PatientHunterMod : Mod
{
    private const float MinThresholdHours = 0.25f;
    private const float MaxThresholdHours = 12f;
    private const float ThresholdHoursStep = 0.25f;
    private const int MinFollowDistance = 3;
    private const int MaxFollowDistance = 30;

    public static PatientHunterSettings Settings { get; private set; }

    public PatientHunterMod(ModContentPack content) : base(content)
    {
        Settings = GetSettings<PatientHunterSettings>();
    }

    public override string SettingsCategory() => "PatientHunter.SettingsCategory".Translate();

    public override void DoSettingsWindowContents(Rect inRect)
    {
        var listing = new Listing_Standard();
        listing.Begin(inRect);

        float hours = Settings.ThresholdTicks / (float)GenDate.TicksPerHour;
        listing.Label("PatientHunter.Threshold".Translate(hours.ToString("0.##")));
        hours = listing.Slider(hours, MinThresholdHours, MaxThresholdHours);
        hours = Mathf.Round(hours / ThresholdHoursStep) * ThresholdHoursStep;
        Settings.ThresholdTicks = Mathf.RoundToInt(hours * GenDate.TicksPerHour);

        listing.Gap();

        listing.Label("PatientHunter.FollowDistance".Translate(Settings.FollowDistance));
        Settings.FollowDistance = Mathf.RoundToInt(
            listing.Slider(Settings.FollowDistance, MinFollowDistance, MaxFollowDistance));

        listing.End();
    }
}
