# Manual tests in game

The unit tests cover the hunting logic on its own. These tests check what they cannot: that the patches reach the game, and that the game, Combat Extended and Yayo's Combat 3 behave as [game-internals.md](game-internals.md) says.

Run them before a release, and after an update of RimWorld, Combat Extended or Yayo's Combat 3. Write the results in [test-results.md](test-results.md).

## Setup

- Mods, in this order: Harmony, then Combat Extended or Yayo's Combat 3 (with its ammunition setting on), then Smart Hunter. Run the whole list once with each of the two. Add Allow Tool for tests 12, 14 to 16, 25 and 26, and disable it for test 17.
- Development mode on. Keep the debug log open (the bug icon): nothing may log an error, and Smart Hunter may not log a warning. At startup, a warning about a value that RimWorld may have changed means that this value has to be checked in the game's code before going on.
- Launching the game with the `-quicktest` argument starts a new test colony directly, without the menus.
- Open the test tools with the button in the mod's settings (Options > Mod options > Smart Hunter).

## Tests

Each test runs with one button of the test tools: press them in order, and check each result before starting the next test. The button resets everything, sets up the situation near the hunters just before what the test checks, sends the hunters to work, and shows the expected result in the window. Only some tests need more: test 9 needs saving and loading, and tests 22, 23, 27 and 28 need an order from the right-click menu.

Hunters stop whatever they are doing, and one of them starts to hunt at once if the game and the mod allow it. Only one hunter hunts a given prey: the others may wander or do other work.

The tests run one at a time, because they share the hunters and the test settings. These replace the player's settings during the tests, start from the default values, and are never saved. The player's settings apply again once the test tools are closed or the mod's settings are opened, which also ends the running test. Use at least one hunter, and a map with a stockpile that accepts corpses for tests 2, 12, 15, 16, 25 and 26.

The debug log gives the time until each prey is expected to be downed and to die. In a creature's Health tab, the game only shows the time until death, which is much longer.

1. **Left when bleeding out.** A hunter shoots the prey, then stops at the first wound, or after half an hour at most, and moves on to other work. The prey keeps its hunting designation.
2. **Not hunted until downed.** No hunter takes the prey. Right-click it with a hunter selected: the menu offers to force its hunt, because it "will be downed in less than 1 hour". Do not choose it. One hour later it is downed: a hunter finishes it off and carries it to storage. It is downed at about the time given in the debug log, or earlier because of pain, but not clearly later.
3. **Hunted again when bleeding slows.** No hunter takes the prey at first. After 10 seconds at normal speed, its bleeding slows by itself: a hunter takes it. Keep the window open until then.
4. **Hunted with minor bleeding.** A hunter hunts the prey as in the vanilla game.
5. **Hunted when downed.** A hunter comes to finish off the prey.
6. **Hostile prey still shot.** The hunters keep shooting the prey although it is bleeding out, until it comes close enough to make them flee.
7. **Melee hunting.** Combat Extended only. Turn on melee hunting in Combat Extended's settings first. The hunters attack the prey in melee until it is downed or dead, although it is bleeding out.
8. **Threshold.** The threshold is now 0.25 hours: a hunter hunts the prey, although it will be downed in 3 hours. With the default threshold, it would be left as in test 2.
9. **Loading a save.** The game pauses as soon as a hunter hunts the prey: save, load that save, then unpause. The hunter goes on hunting, then stops as in test 1. Keep the window open until you load the save. Loading closes it without ending the test: do not open the mod's settings before the end, because this would apply the player's settings again.
10. **Out of ammunition.** Needs Combat Extended or Yayo's Combat 3. The hunters have one shot left, and the setting "Leave a prey that is bleeding out" is turned off, so that only the lack of ammunition can end the hunt. When a hunter has no ammunition left, the hunt ends without an error in the log.
11. **Only death counts.** The setting "Also take into account when the prey is downed" is turned off, so being downed is no longer taken into account, and the threshold is now 1.5 hours: a hunter hunts the prey, although it will be downed in 1 hour, then finishes it off. The threshold is lower than the default because each wound brings death closer: with 6 hours, the prey could be left before it is downed.
12. **Prey hauled urgently.** Only "Prey designated for hunting" is checked. The prey dies by itself after 1 second. Its corpse is marked to be hauled urgently, and a colonist carries it to storage before other work. The mark is then gone.
13. **Bleeding prey not left.** The setting "Leave a prey that is bleeding out" is turned off: a hunter hunts the prey as in the vanilla game, although it will be downed in 3 hours.
14. **Prey not hauled urgently.** As test 12, but every group except "Prey designated for hunting" is checked: the corpse is not marked to be hauled urgently. It is hauled as in the vanilla game.
15. **Wild animal hauled urgently.** Only "Other wild animals" is checked. A wild animal, not designated for hunting, dies by itself after 1 second. Its corpse is marked and hauled as in test 12.
16. **Colony animal hauled urgently.** Only "Animals of the colony" is checked. An animal of the colony dies by itself after 1 second. Its corpse is marked and hauled as in test 12.
17. **No urgent hauling without Allow Tool.** Only runs when Allow Tool is disabled. Every group is checked. A wild animal dies by itself after 1 second. Nothing else happens: its corpse is not marked, it is hauled or left as in the vanilla game, and the debug log has no error. In the mod's settings, the checkboxes under "Haul urgently, when they die" are greyed out.
18. **Downed prey left to die.** The setting "Let a downed prey die from blood loss" is turned on. No hunter comes to kill the prey, which is already downed. Right-click it with a hunter selected: the menu offers to force its hunt, because it "will die in less than 1 hour". Do not choose it. One hour later it dies from blood loss, and its corpse is not forbidden.
19. **Downed prey not bleeding.** As test 18, but the prey is not bleeding, so blood loss would never kill it: a hunter comes to finish it off.
20. **Downed prey not left to die.** As test 18, but the setting is turned off, as it is by default: a hunter comes to finish off the prey as in the vanilla game, although it would die from blood loss in 1 hour.
21. **Prey downed during the hunt.** The setting "Leave a prey that is bleeding out" is turned off, and "Let a downed prey die from blood loss" is turned on. A hunter hunts the prey, which is downed by itself after 1 second: the hunter stops, and no hunter comes to kill it. One hour later it dies from blood loss.
22. **Force hunt.** No hunter takes the prey. Right-click it with a hunter selected, and choose "Force hunt elk (will be downed in about 3 hours)", whose tooltip explains why hunters leave this prey: the hunter hunts it until it is downed, then finishes it off. Do it again, and save then load during the hunt: the hunter goes on hunting.
23. **Force hunt a downed prey.** The setting "Let a downed prey die from blood loss" is turned on. No hunter comes to kill the prey, which is already downed. Right-click it with a hunter selected, and choose to force its hunt: the hunter comes to finish it off.
24. **Prey without blood loss.** Needs the Ideology expansion. As test 18, but the prey is a dryad, which bleeds but would never die from it: a hunter comes to finish it off.
25. **Insectoid hauled urgently.** Only "Insectoids" is checked. An insectoid of the hives' faction, hostile to the colony, dies by itself after 1 second. Its corpse is marked and hauled as in test 12.
26. **Other faction: hauled urgently.** Only "Animals of other factions, such as visitors or raiders" is checked. An animal of another faction dies by itself after 1 second. Its corpse is marked and hauled as in test 12.
27. **Prioritized hunt stops.** The game is paused, and no hunter has started to hunt. Right-click the prey with a hunter selected: the menu offers the game's own option to prioritize hunting it, not "Force hunt". Choose it, then unpause: the hunter shoots the prey, then stops as in test 1, although the player gave the order.
28. **Force hunt, then downed.** The setting "Let a downed prey die from blood loss" is turned on. No hunter takes the prey. Right-click it with a hunter selected, and choose to force its hunt: the prey is downed by itself once the hunt starts, and the hunter goes on and finishes it off, unlike in test 21. Keep the window open until then.

Tests 12, 14 to 16, 25 and 26 need Allow Tool. They check the setting "Haul urgently, when they die", which each of them changes. When a corpse is not marked, a colonist may still haul it, as in the vanilla game: look at the mark, not at the hauling.

No button tests the checkboxes themselves, because the tests use their own settings. With Allow Tool enabled, restore the default settings, then for each checkbox under "Haul urgently, when they die": change it, close the settings, and restart the game. Only the boxes changed so far differ from the default. At the end, "Restore the default settings" checks them all again, except insectoids.

The settings of versions up to 1.2.1 have no button to test them. With the game closed, open the mod's settings file. Remove the lines whose names start with `haul`, if there are any: the game does not write the settings left at their default. Add `<urgentHaulingScope>DesignatedPrey</urgentHaulingScope>` inside the `ModSettings` element, then start the game: only "Prey designated for hunting" is checked. Change another checkbox, close the settings and restart the game: the checkboxes stay as they were left.

After a change to the texts, also look at the mod's settings and at the test tools in French: every text has to fit. A unit test already checks that no text is missing.

## Options

### Mod settings

- **Version**: in small grey text under the mod's name, the same as `modVersion` in `About/About.xml`.
- **"Leave a prey that is bleeding out"**: on by default. Off, hunters hunt every prey as in the vanilla game, and the next two settings are hidden. It applies at once, including to hunts in progress.
- **"Stop hunting a prey expected to be downed by blood loss within … in-game hours"**: the threshold, from 0.25 to 12 hours in steps of 0.25, 6 by default. A higher value makes hunters leave a prey earlier and saves more ammunition; a lower value makes them shoot longer. It applies at once, including to hunts in progress.
- **"Also take into account when the prey is downed"**: on by default. Off, the threshold is compared with the time until the prey dies from blood loss, so hunters shoot longer. A prey is usually downed long before it dies: unless it bleeds very fast, it is downed, then finished off, before it can be left. It applies at once.
- **"Let a downed prey die from blood loss"**: off by default, and shown whether or not "Leave a prey that is bleeding out" is on. On, hunters do not kill a downed prey that blood loss is expected to kill. It applies at once, including to hunts in progress: a hunter walking up to a downed prey stops.
- **"Haul urgently, when they die"**: a checkbox for each group: prey designated for hunting, other wild animals, animals of the colony, insectoids, and animals of other factions. All are checked by default, except insectoids. It applies to the animals that die from then on. Without Allow Tool, they are greyed out, clicking a checkbox does nothing, and a message says that Allow Tool is needed.
- **"Restore the default settings"**: sets every setting of the mod back to its default, at once and without asking.
- **"Open the test tools"**: opens the window below, after a warning that is only shown once until a save is loaded. It is only shown in development mode, as its tooltip says, and greyed out outside a game with a map.

### Test tools

Only the close button closes the window, not Escape or Enter, because closing it ends the running test. After a test that changes settings, such as test 13, the mod's settings show the same values as before the test, also after restarting the game.

- **"Reset everything"**: removes the animals and the weapons that the tools added, and every wild animal of the map, so that hunters have no other prey; the animals of the colony stay. It sets the time to 6 in the morning of the same day, the hour at which a new game starts, so that the day never changes. It heals every colonist (their implants stay), ends their mental breaks and gives them the default schedule. It also applies the mod's default settings while the test tools are open, without changing the player's, and sets up every colonist that can hunt, selected or not. They get hunting at the highest priority, shooting and melee skills of 20 so that they rarely miss, a bolt-action rifle if they have no ranged weapon (they drop any other weapon), a full weapon, and all their needs filled, so that they hunt instead of eating or sleeping. With Combat Extended, they also get three magazines in reserve, or 30 pieces of ammunition for a weapon without a magazine. A message says what was done, or why there is nothing to test. After loading a save, the weapons given before and the corpses of the animals are no longer known, and stay in the game. The skills are never set back.
- **"Back to the settings"**: closes the test tools and opens the mod's settings, which pause the game. This ends the running test, and shows the player's settings, not those of the test. Closing the settings returns to the game.
- **"Spawn a peaceful prey"**: spawns a healthy elk designated for hunting, on the next clicked cell, and sends a hunter that is not already hunting, healed first if they are downed or in a mental break. An elk never turns manhunter when hurt. The tests use elk too.
- **"Spawn a hostile prey"**: the same with a manhunter muffalo, which attacks the colonists. Test 6 uses one that is bleeding out.
- **"Spawn a dangerous prey"**: the same with a muffalo that is not hostile yet. Each wound can turn it manhunter, as in the vanilla game, but this is not certain: the hunters' shooting skill of 20 makes it rarer, the more so when their animals skill is high.
- **"Spawn a neutralized prey"**: the same with a muffalo that never moves from its cell, although it may turn around, and never turns manhunter, even when hurt. After loading a save, it still cannot move, but it can turn manhunter again.
- **"Clean up blood"**: removes the blood on the ground of the whole map, at once. A message says how many stains were removed. What mechanoids leave is not blood, and stays.
- **The buttons of the tests**: see [Tests](#tests). They change the weapons of the hunters and the test settings when the test needs it: "Reset everything" applies the default settings and takes back the weapons given. A test that needs a missing mod, or a mod to be disabled, is greyed out, and its tooltip says why.
