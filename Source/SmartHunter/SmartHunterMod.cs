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
    private const float GroupIndent = 12f;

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

        DoVersion(listing);

        listing.CheckboxLabeled("SmartHunter.LeaveBleedingPrey".Translate(), ref Settings.LeaveBleedingPrey,
            "SmartHunter.LeaveBleedingPrey.Tooltip".Translate());
        if (Settings.LeaveBleedingPrey)
        {
            DoBleedingSettings(listing);
        }

        listing.GapLine();

        listing.CheckboxLabeled("SmartHunter.LeaveDownedPrey".Translate(), ref Settings.LeaveDownedPrey,
            "SmartHunter.LeaveDownedPrey.Tooltip".Translate());
        listing.GapLine();

        DoUrgentHaulingSettings(listing);
        listing.GapLine();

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

    // The game draws the mod's name just above the settings: the version comes first, to be right under it.
    private void DoVersion(Listing_Standard listing)
    {
        // The game no longer finds the mod's metadata if its folder was removed while the game runs.
        string version = Content.ModMetaData?.ModVersion;
        if (version.NullOrEmpty())
        {
            return;
        }

        GameFont previousFont = Text.Font;
        Color previousColor = GUI.color;
        Text.Font = GameFont.Tiny;
        GUI.color = ColoredText.SubtleGrayColor;

        listing.Label("SmartHunter.Version".Translate(version));

        GUI.color = previousColor;
        Text.Font = previousFont;
        listing.Gap();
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

    // Greyed out without Allow Tool, with the reason: these settings then have no effect.
    private static void DoUrgentHaulingSettings(Listing_Standard listing)
    {
        Color previousColor = GUI.color;
        if (!UrgentHauling.IsActive)
        {
            listing.Label("SmartHunter.UrgentHauling.NeedsAllowTool".Translate());
            GUI.color = ColoredText.SubtleGrayColor;
        }

        listing.Label("SmartHunter.UrgentHauling".Translate());
        GUI.color = previousColor;

        DoGroupCheckbox(listing, UrgentHaulingGroups.DesignatedPrey, "SmartHunter.UrgentHauling.DesignatedPrey");
        DoGroupCheckbox(listing, UrgentHaulingGroups.WildAnimals, "SmartHunter.UrgentHauling.WildAnimals");
        DoGroupCheckbox(listing, UrgentHaulingGroups.ColonyAnimals, "SmartHunter.UrgentHauling.ColonyAnimals");
        DoGroupCheckbox(listing, UrgentHaulingGroups.Insectoids, "SmartHunter.UrgentHauling.Insectoids");
        DoGroupCheckbox(listing, UrgentHaulingGroups.OtherFactionAnimals, "SmartHunter.UrgentHauling.OtherFactionAnimals");
    }

    // Drawn without the listing's own checkbox, which cannot be disabled.
    private static void DoGroupCheckbox(Listing_Standard listing, UrgentHaulingGroups group, string labelKey)
    {
        bool isDisabled = !UrgentHauling.IsActive;
        Rect rect = listing.GetRect(Text.LineHeight);
        rect.xMin += GroupIndent;
        if (!isDisabled)
        {
            Widgets.DrawHighlightIfMouseover(rect);
        }

        Color previousColor = GUI.color;
        if (isDisabled)
        {
            GUI.color = ColoredText.SubtleGrayColor;
        }

        bool isOn = Settings.IsHauledUrgently(group);
        Widgets.CheckboxLabeled(rect, labelKey.Translate(), ref isOn, isDisabled);
        Settings.SetHauledUrgently(group, isOn);

        GUI.color = previousColor;
        listing.Gap(listing.verticalSpacing);
    }
}
