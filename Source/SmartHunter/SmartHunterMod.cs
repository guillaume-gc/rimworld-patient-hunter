using SmartHunter.DevTools;
using SmartHunter.Logic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SmartHunter;

// The mod's settings: loads them at startup and draws the content of their window. HarmonyInit applies the patches.
// The game uses this class's name in the settings file's name: renaming it would reset the players' settings.
public class SmartHunterMod : Mod
{
    private const float ThresholdHoursStep = 0.25f;

    public static SmartHunterSettings Settings { get; private set; }

    public SmartHunterMod(ModContentPack content) : base(content)
    {
        Settings = GetSettings<SmartHunterSettings>();
    }

    public override string SettingsCategory() => "SmartHunter.SettingsCategory".Translate();

    public override void DoSettingsWindowContents(Rect inRect)
    {
        var listing = new Listing_Standard();
        listing.Begin(inRect);

        listing.CheckboxLabeled("SmartHunter.LeaveBleedingPrey".Translate(), ref Settings.LeaveBleedingPrey,
            "SmartHunter.LeaveBleedingPrey.Tooltip".Translate());
        if (Settings.LeaveBleedingPrey)
        {
            DoBleedingSettings(listing);
        }

        listing.GapLine();

        // Has no effect without Allow Tool.
        if (UrgentHauling.IsActive)
        {
            listing.Label("SmartHunter.UrgentHauling".Translate());
            DoScopeChoice(listing, UrgentHaulingScope.AllAnimals, "SmartHunter.UrgentHauling.AllAnimals");
            DoScopeChoice(listing, UrgentHaulingScope.AllExceptColonyAnimals, "SmartHunter.UrgentHauling.AllExceptColonyAnimals");
            DoScopeChoice(listing, UrgentHaulingScope.DesignatedPrey, "SmartHunter.UrgentHauling.DesignatedPrey");
            DoScopeChoice(listing, UrgentHaulingScope.None, "SmartHunter.UrgentHauling.None");
            listing.GapLine();
        }

        if (listing.ButtonText("SmartHunter.RestoreDefaults".Translate()))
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

    // Only shown when hunters leave a prey that is bleeding out.
    private static void DoBleedingSettings(Listing_Standard listing)
    {
        float thresholdHours = Settings.ThresholdTicks / (float)GenDate.TicksPerHour;
        string thresholdKey = Settings.CountDowned ? "SmartHunter.Threshold" : "SmartHunter.ThresholdUntilDeath";
        listing.Label(thresholdKey.Translate(thresholdHours.ToString("0.##")));

        float minHours = SmartHunterSettings.MinThresholdTicks / (float)GenDate.TicksPerHour;
        float maxHours = SmartHunterSettings.MaxThresholdTicks / (float)GenDate.TicksPerHour;
        float sliderHours = listing.Slider(thresholdHours, minHours, maxHours);

        float roundedHours = Mathf.Round(sliderHours / ThresholdHoursStep) * ThresholdHoursStep;
        Settings.ThresholdTicks = Mathf.RoundToInt(roundedHours * GenDate.TicksPerHour);

        listing.CheckboxLabeled("SmartHunter.CountDowned".Translate(), ref Settings.CountDowned,
            "SmartHunter.CountDowned.Tooltip".Translate());
    }

    private static void DoScopeChoice(Listing_Standard listing, UrgentHaulingScope scope, string labelKey)
    {
        if (listing.RadioButton(labelKey.Translate(), Settings.UrgentHaulingScope == scope, tabIn: 12f))
        {
            Settings.UrgentHaulingScope = scope;
        }
    }
}
