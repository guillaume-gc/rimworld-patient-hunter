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
    private const float ButtonHeight = 30f;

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
        listing.Label("PatientHunter.Threshold".Translate(thresholdHours.ToString("0.##")));

        float minHours = PatientHunterSettings.MinThresholdTicks / (float)GenDate.TicksPerHour;
        float maxHours = PatientHunterSettings.MaxThresholdTicks / (float)GenDate.TicksPerHour;
        float sliderHours = listing.Slider(thresholdHours, minHours, maxHours);

        float roundedHours = Mathf.Round(sliderHours / ThresholdHoursStep) * ThresholdHoursStep;
        Settings.ThresholdTicks = Mathf.RoundToInt(roundedHours * GenDate.TicksPerHour);

        if (Prefs.DevMode)
        {
            DoTestTools(listing);
        }

        listing.End();
    }

    // Development mode only: buttons that set up the situations of the manual tests. They need a game with a map.
    private static void DoTestTools(Listing_Standard listing)
    {
        listing.GapLine();
        listing.Label("PatientHunter.TestTools".Translate());

        Map map = Current.ProgramState == ProgramState.Playing ? Find.CurrentMap : null;
        listing.Label(map == null
            ? "PatientHunter.TestTools.NeedGame".Translate()
            : "PatientHunter.TestTools.Description".Translate());

        if (Button(listing, "PatientHunter.TestTools.SetUpTest", map))
        {
            CloseMenus();
            HuntingTestTools.SetUpHuntingTest(map);
        }

        if (Button(listing, "PatientHunter.TestTools.SetUpHunters", map))
        {
            CloseMenus();
            HuntingTestTools.SetUpHunters(map);
        }

        SpawnButton(listing, "PatientHunter.TestTools.SpawnHealthy", map, HuntingTestTools.PreyState.Healthy);
        SpawnButton(listing, "PatientHunter.TestTools.SpawnBleedingOut", map, HuntingTestTools.PreyState.BleedingOut);
        SpawnButton(listing, "PatientHunter.TestTools.SpawnMinorBleeding", map, HuntingTestTools.PreyState.MinorBleeding);
        SpawnButton(listing, "PatientHunter.TestTools.SpawnDowned", map, HuntingTestTools.PreyState.Downed);
        SpawnButton(listing, "PatientHunter.TestTools.SpawnHostileBleedingOut", map, HuntingTestTools.PreyState.HostileBleedingOut);
    }

    // Closes the settings and lets the player click the cell where the prey spawns.
    private static void SpawnButton(Listing_Standard listing, string labelKey, Map map, HuntingTestTools.PreyState state)
    {
        if (!Button(listing, labelKey, map))
        {
            return;
        }

        CloseMenus();
        Messages.Message("PatientHunter.TestTools.ChooseCell".Translate(), MessageTypeDefOf.SilentInput, historical: false);
        Find.Targeter.BeginTargeting(
            TargetingParameters.ForCell(),
            target => HuntingTestTools.SpawnPrey(map, target.Cell, state),
            requiresCastedSelected: false);
    }

    // Greyed out, and never pressed, without a map.
    private static bool Button(Listing_Standard listing, string labelKey, Map map)
    {
        Rect rect = listing.GetRect(ButtonHeight);
        listing.Gap(listing.verticalSpacing);
        return Widgets.ButtonText(rect, labelKey.Translate(), active: map != null) && map != null;
    }

    // The settings window is opened from the options window, itself opened from the in-game menu.
    private static void CloseMenus()
    {
        Find.WindowStack.TryRemove(typeof(Dialog_ModSettings), doCloseSound: false);
        Find.WindowStack.TryRemove(typeof(Dialog_Options), doCloseSound: false);
        Find.MainTabsRoot.EscapeCurrentTab(playSound: false);
    }
}
