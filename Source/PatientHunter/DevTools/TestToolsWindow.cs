using RimWorld;
using UnityEngine;
using Verse;

namespace PatientHunter.DevTools;

// The window with the buttons of HuntingTestTools. It stays open without pausing the game or blocking the map, so
// that several prey can be spawned in a row.
public class TestToolsWindow : Window
{
    private const float ButtonHeight = 30f;

    // The state of the checkbox: whether the prey to spawn never turn manhunter when hurt. Static, so that it is kept
    // when the window is closed, until RimWorld is closed.
    private static bool peacefulPrey;

    // The game in which the player accepted the warning. Loading a save creates another one. A weak reference, so that
    // a game that is no longer played can be freed from memory.
    private static readonly System.WeakReference<Game> WarnedGame = new(null);

    public override Vector2 InitialSize => new(500f, 460f);

    // Null outside a game with a map.
    private static Map CurrentMap => Current.ProgramState == ProgramState.Playing ? Find.CurrentMap : null;

    private TestToolsWindow()
    {
        optionalTitle = "PatientHunter.TestTools".Translate();
        doCloseX = true;
        draggable = true;
        forcePause = false;
        absorbInputAroundWindow = false;
        closeOnClickedOutside = false;
        preventCameraMotion = false;
    }

    // Draws the button of the mod's settings that opens this window. The tools change the current game, so the player
    // confirms before the window opens, once per game: again after loading a save.
    public static void DoOpenButton(Listing_Standard listing)
    {
        Map map = CurrentMap;
        if (map == null)
        {
            listing.Label("PatientHunter.TestTools.NeedGame".Translate());
        }

        if (Button(listing, "PatientHunter.TestTools.Open", map, "PatientHunter.TestTools.Open.Tooltip"))
        {
            if (WarnedGame.TryGetTarget(out Game game) && game == Current.Game)
            {
                Open();
            }
            else
            {
                Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                    "PatientHunter.TestTools.Warning".Translate(), Open, destructive: true));
            }
        }
    }

    public override void DoWindowContents(Rect inRect)
    {
        var listing = new Listing_Standard();
        listing.Begin(inRect);

        Map map = CurrentMap;
        listing.Label("PatientHunter.TestTools.Description".Translate());
        listing.CheckboxLabeled("PatientHunter.TestTools.PeacefulPrey".Translate(), ref peacefulPrey);

        if (Button(listing, "PatientHunter.TestTools.SetUpTest", map))
        {
            HuntingTestTools.SetUpHuntingTest(map, peacefulPrey);
        }

        if (Button(listing, "PatientHunter.TestTools.SetUpHunters", map))
        {
            HuntingTestTools.SetUpHunters(map);
        }

        SpawnButton(listing, "PatientHunter.TestTools.SpawnHealthy", map, HuntingTestTools.PreyState.Healthy);
        SpawnButton(listing, "PatientHunter.TestTools.SpawnBleedingOut", map, HuntingTestTools.PreyState.BleedingOut);
        SpawnButton(listing, "PatientHunter.TestTools.SpawnMinorBleeding", map, HuntingTestTools.PreyState.MinorBleeding);
        SpawnButton(listing, "PatientHunter.TestTools.SpawnDowned", map, HuntingTestTools.PreyState.Downed);
        SpawnButton(listing, "PatientHunter.TestTools.SpawnHostileBleedingOut", map,
            HuntingTestTools.PreyState.HostileBleedingOut);

        listing.End();
    }

    // Closes the menus, so that the map is visible, and opens the window. The settings window is opened from the
    // options window, itself opened from the in-game menu.
    private static void Open()
    {
        WarnedGame.SetTarget(Current.Game);

        Find.WindowStack.TryRemove(typeof(Dialog_ModSettings), doCloseSound: false);
        Find.WindowStack.TryRemove(typeof(Dialog_Options), doCloseSound: false);
        Find.MainTabsRoot.EscapeCurrentTab(playSound: false);

        Find.WindowStack.TryRemove(typeof(TestToolsWindow), doCloseSound: false);
        Find.WindowStack.Add(new TestToolsWindow());
    }

    // Lets the player click the cell where the prey spawns.
    private static void SpawnButton(Listing_Standard listing, string labelKey, Map map, HuntingTestTools.PreyState state)
    {
        if (!Button(listing, labelKey, map))
        {
            return;
        }

        Messages.Message("PatientHunter.TestTools.ChooseCell".Translate(), MessageTypeDefOf.SilentInput, historical: false);
        bool peaceful = peacefulPrey;
        // The player can switch to another map before clicking: spawn on the map that was clicked.
        Find.Targeter.BeginTargeting(
            TargetingParameters.ForCell(),
            target => HuntingTestTools.SpawnPrey(Find.CurrentMap, target.Cell, state, peaceful),
            requiresCastedSelected: false);
    }

    // Greyed out, and never pressed, without a map.
    private static bool Button(Listing_Standard listing, string labelKey, Map map, string tooltipKey = null)
    {
        Rect rect = listing.GetRect(ButtonHeight);
        listing.Gap(listing.verticalSpacing);
        if (tooltipKey != null)
        {
            TooltipHandler.TipRegion(rect, tooltipKey.Translate());
        }

        return Widgets.ButtonText(rect, labelKey.Translate(), active: map != null) && map != null;
    }
}
