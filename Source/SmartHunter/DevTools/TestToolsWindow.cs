using RimWorld;
using UnityEngine;
using Verse;

namespace SmartHunter.DevTools;

// The window with a button for each test of HuntingTests. It stays open without pausing the game or blocking the map, so
// that the player can watch the test and read its expected result.
public class TestToolsWindow : Window
{
    private const float ButtonHeight = 26f;

    private const float ColumnGap = 10f;

    // The last started test, or null.
    private static HuntingTest currentTest;

    // The game in which the player accepted the warning. Loading a save creates another one. A weak reference, so that
    // a game that is no longer played can be freed from memory.
    private static readonly System.WeakReference<Game> WarnedGame = new(null);

    public override Vector2 InitialSize => new(640f, 908f);

    // Null outside a game with a map.
    private static Map CurrentMap => Current.ProgramState == ProgramState.Playing ? Find.CurrentMap : null;

    private TestToolsWindow()
    {
        optionalTitle = "SmartHunter.TestTools".Translate();
        doCloseX = true;
        draggable = true;
        forcePause = false;
        absorbInputAroundWindow = false;
        closeOnClickedOutside = false;

        // Closing the window ends the test: only its close button does it, not a key pressed to open the game's menu.
        closeOnCancel = false;
        closeOnAccept = false;
        preventCameraMotion = false;
    }

    // Draws the button of the mod's settings that opens this window. The tools change the current game, so the player
    // confirms before the window opens, once per game: again after loading a save.
    public static void DoOpenButton(Listing_Standard listing)
    {
        Map map = CurrentMap;
        if (map == null)
        {
            listing.Label("SmartHunter.TestTools.NeedGame".Translate());
        }

        if (Button(listing, "SmartHunter.TestTools.Open", map, "SmartHunter.TestTools.Open.Tooltip"))
        {
            if (WarnedGame.TryGetTarget(out Game game) && game == Current.Game)
            {
                Open();
            }
            else
            {
                Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                    "SmartHunter.TestTools.Warning".Translate(), Open, destructive: true));
            }
        }
    }

    public override void DoWindowContents(Rect inRect)
    {
        var listing = new Listing_Standard();
        listing.Begin(inRect);

        Map map = CurrentMap;
        listing.Label("SmartHunter.TestTools.Description".Translate());

        (Rect left, Rect right) = Columns(listing);
        if (Button(left, "SmartHunter.TestTools.Reset", map))
        {
            currentTest = null;
            HuntingTests.Cancel();
            HuntingTestTools.Reset(map, showResult: true);
        }

        if (Button(right, "SmartHunter.TestTools.BackToSettings", map))
        {
            BackToSettings();
        }

        (left, right) = Columns(listing);
        SpawnButton(left, "SmartHunter.TestTools.SpawnPeaceful", map, HuntingTestTools.PreyTemper.Peaceful);
        SpawnButton(right, "SmartHunter.TestTools.SpawnHostile", map, HuntingTestTools.PreyTemper.Hostile);

        (left, right) = Columns(listing);
        SpawnButton(left, "SmartHunter.TestTools.SpawnDangerous", map, HuntingTestTools.PreyTemper.Dangerous);
        SpawnButton(right, "SmartHunter.TestTools.SpawnNeutralized", map, HuntingTestTools.PreyTemper.Neutralized);

        if (Button(listing, "SmartHunter.TestTools.CleanUpBlood", map))
        {
            HuntingTestTools.CleanUpBlood(map);
        }

        listing.GapLine();

        for (int i = 0; i < HuntingTests.All.Count; i += 2)
        {
            (left, right) = Columns(listing);
            TestButton(left, HuntingTests.All[i], map);
            if (i + 1 < HuntingTests.All.Count)
            {
                TestButton(right, HuntingTests.All[i + 1], map);
            }
        }

        if (currentTest != null)
        {
            listing.GapLine();
            listing.Label(currentTest.LabelKey.Translate());
            listing.Label(currentTest.ExpectedKey.Translate());
        }

        listing.End();
    }

    public override void WindowUpdate()
    {
        base.WindowUpdate();
        if (CurrentMap != null)
        {
            HuntingTests.Update();
        }
    }

    // Not called when a save is loaded, which removes every window at once: the test settings still apply then, as the
    // test about loading a save needs.
    public override void PostClose()
    {
        base.PostClose();
        EndTest();
    }

    // Forgets the running test, and applies the player's settings again.
    internal static void EndTest()
    {
        currentTest = null;
        HuntingTests.Cancel();
        SmartHunterMod.DropTestSettings();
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

    // Replaces this window with the mod's settings, which pause the game. This ends the running test.
    private void BackToSettings()
    {
        Close(doCloseSound: false);
        Find.WindowStack.Add(new Dialog_ModSettings(LoadedModManager.GetMod<SmartHunterMod>()));
    }

    private static void TestButton(Rect rect, HuntingTest test, Map map)
    {
        bool canRun = test.CanRun == null || test.CanRun();
        if (!canRun)
        {
            TooltipHandler.TipRegion(rect, test.UnavailableKey.Translate());
        }

        if (Button(rect, test.LabelKey, canRun ? map : null))
        {
            currentTest = test;
            HuntingTests.Start(test, map);
        }
    }

    // Lets the player click the cell where the prey spawns.
    private static void SpawnButton(Rect rect, string labelKey, Map map, HuntingTestTools.PreyTemper temper)
    {
        if (!Button(rect, labelKey, map))
        {
            return;
        }

        Messages.Message("SmartHunter.TestTools.ChooseCell".Translate(), MessageTypeDefOf.SilentInput, historical: false);
        // The player can switch to another map before clicking: spawn on the map that was clicked.
        Find.Targeter.BeginTargeting(
            TargetingParameters.ForCell(),
            target =>
            {
                Map clickedMap = Find.CurrentMap;
                HuntingTestTools.SpawnAnimal(clickedMap, target.Cell, HuntingTestTools.PreyState.Healthy, temper);
                HuntingTestTools.SendHunters(clickedMap);
            },
            requiresCastedSelected: false);
    }

    // The next row of the listing, split into two buttons side by side.
    private static (Rect Left, Rect Right) Columns(Listing_Standard listing)
    {
        Rect row = Row(listing);
        float width = (row.width - ColumnGap) / 2f;
        return (new Rect(row.x, row.y, width, row.height), new Rect(row.xMax - width, row.y, width, row.height));
    }

    private static Rect Row(Listing_Standard listing)
    {
        Rect row = listing.GetRect(ButtonHeight);
        listing.Gap(listing.verticalSpacing);
        return row;
    }

    private static bool Button(Listing_Standard listing, string labelKey, Map map, string tooltipKey = null)
    {
        Rect rect = Row(listing);
        if (tooltipKey != null)
        {
            TooltipHandler.TipRegion(rect, tooltipKey.Translate());
        }

        return Button(rect, labelKey, map);
    }

    // Greyed out, and never pressed, without a map.
    private static bool Button(Rect rect, string labelKey, Map map)
    {
        if (map == null)
        {
            DrawDisabledButton(rect, labelKey.Translate());
            return false;
        }

        return Widgets.ButtonText(rect, labelKey.Translate());
    }

    // The game draws an inactive button like any other, and highlights it under the mouse: draw it here instead.
    private static void DrawDisabledButton(Rect rect, string label)
    {
        Color previousColor = GUI.color;
        TextAnchor previousAnchor = Text.Anchor;
        bool previousWordWrap = Text.WordWrap;

        GUI.color = ColoredText.SubtleGrayColor;
        Text.Anchor = TextAnchor.MiddleCenter;
        Text.WordWrap = false;
        Widgets.DrawAtlas(rect, Widgets.ButtonBGAtlas);
        Widgets.Label(rect, label);

        GUI.color = previousColor;
        Text.Anchor = previousAnchor;
        Text.WordWrap = previousWordWrap;
    }
}
