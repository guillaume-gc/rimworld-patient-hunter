using PatientHunter.DevTools;
using RimWorld;
using UnityEngine;
using Verse;

namespace PatientHunter;

// The mod's settings: loads them at startup and draws the content of their window. HarmonyInit applies the patches.
// The game uses this class's name in the settings file's name: renaming it would reset the players' settings.
public class PatientHunterMod : Mod
{
    private const float ThresholdHoursStep = 0.25f;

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

        float thresholdHours = Settings.ThresholdTicks / (float)GenDate.TicksPerHour;
        string thresholdKey = Settings.CountDowned ? "PatientHunter.Threshold" : "PatientHunter.ThresholdUntilDeath";
        listing.Label(thresholdKey.Translate(thresholdHours.ToString("0.##")));

        float minHours = PatientHunterSettings.MinThresholdTicks / (float)GenDate.TicksPerHour;
        float maxHours = PatientHunterSettings.MaxThresholdTicks / (float)GenDate.TicksPerHour;
        float sliderHours = listing.Slider(thresholdHours, minHours, maxHours);

        float roundedHours = Mathf.Round(sliderHours / ThresholdHoursStep) * ThresholdHoursStep;
        Settings.ThresholdTicks = Mathf.RoundToInt(roundedHours * GenDate.TicksPerHour);

        listing.CheckboxLabeled("PatientHunter.CountDowned".Translate(), ref Settings.CountDowned,
            "PatientHunter.CountDowned.Tooltip".Translate());

        if (listing.ButtonText("PatientHunter.RestoreDefaults".Translate()))
        {
            Settings.RestoreDefaults();
        }

        if (Prefs.DevMode)
        {
            listing.GapLine();
            TestToolsWindow.DoOpenButton(listing);
        }

        listing.End();
    }
}
