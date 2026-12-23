# Manual tests in game

The unit tests cover the hunting logic on its own. These tests check what they cannot: that the patches reach the game, and that the game, Combat Extended and Yayo's Combat 3 behave as [game-internals.md](game-internals.md) says.

Run them before a release, and after an update of RimWorld, Combat Extended or Yayo's Combat 3. Write the results in [test-results.md](test-results.md).

## Setup

- Mods, in this order: Harmony, then Combat Extended or Yayo's Combat 3 (with its ammunition setting on), then Patient Hunter. Run the whole list once with each of the two.
- Development mode on. Keep the debug log open (the bug icon): nothing may log an error, and Patient Hunter may not log a warning. At startup, a warning about a value that RimWorld may have changed means that this value has to be checked in the game's code before going on.
- Launching the game with the `-quicktest` argument starts a new test colony directly, without the menus.
- Open the test tools with the button in the mod's settings (Options > Mod options > Patient Hunter).

## Tests

Each test has a button in the test tools. It resets everything, sets up the situation near the hunters, and shows the expected result in the window. A test with a second step shows a second button under its expected result.

The debug log gives the time until each prey is expected to be downed and to die. In a creature's Health tab, the game only shows the time until death, which is much longer.

1. **Left when bleeding out.** The hunter shoots the prey, then stops once it would be downed within 6 hours, and moves on to other work. The prey keeps its hunting designation.
2. **Not hunted until downed.** No hunter takes the prey. Right-click it with a hunter selected: its hunt is unavailable, because it "will be downed in about 3 hours". Once it is downed, a hunter finishes it off and carries it to storage. It is downed at about the time given in the debug log, or earlier because of pain, but not clearly later.
3. **Hunted again when bleeding slows.** No hunter takes the prey. Then use "Slow the bleeding" before it is downed: a hunter takes it.
4. **Hunted with minor bleeding.** A hunter hunts the prey as in the vanilla game.
5. **Hunted when downed.** A hunter comes to finish off the prey.
6. **Hostile prey still shot.** The hunters keep shooting the prey although it is bleeding out, until it comes close enough to make them flee.
7. **Melee hunting.** Combat Extended only. Turn on melee hunting in Combat Extended's settings first. The hunters attack the prey in melee until it is downed or dead, although it is bleeding out.
8. **Stop during a burst.** As in test 1, with a weapon that fires in bursts: the burst being fired finishes, then the hunter stops aiming at the prey.
9. **Threshold.** The threshold is now 0.25 hours: the hunter shoots much longer than in test 1. Then use the second button: with 12 hours, the hunter stops much earlier.
10. **Loading a save.** Save while a hunter shoots the prey, then load that save. The hunter still stops as in test 1.
11. **Out of ammunition.** Needs Combat Extended or Yayo's Combat 3. The hunters have two shots left. When a hunter has no ammunition left, the hunt ends without an error in the log.
12. **Only death counts.** The setting "Also take into account when the prey is downed" is turned off, so being downed is no longer taken into account: a hunter hunts the prey until it is downed, then finishes it off. Then use the second button: the new prey is left.

After a change to the texts, also look at the mod's settings and at the test tools in French: every text has to fit. A unit test already checks that no text is missing.

## Options

### Mod settings

- **"Stop hunting a prey expected to be downed by blood loss within … in-game hours"**: the threshold, from 0.25 to 12 hours in steps of 0.25, 6 by default. A higher value makes hunters leave a prey earlier and saves more ammunition; a lower value makes them shoot longer. It applies at once, including to hunts in progress.
- **"Also take into account when the prey is downed"**: on by default. Off, the threshold is compared with the time until the prey dies from blood loss, so hunters shoot longer. A prey is usually downed long before it dies: unless it bleeds very fast, it is downed, then finished off, before it can be left. It applies at once.
- **"Restore the default settings"**: sets every setting of the mod back to its default, at once and without asking.
- **"Open the test tools"**: opens the window below, after a warning that is only shown once until a save is loaded. It is only shown in development mode, as its tooltip says, and greyed out outside a game with a map.

### Test tools

- **"Reset everything"**: removes the prey and the weapons that the tools added, restores the mod's default settings, and sets up every colonist that can hunt, selected or not. They get hunting at the highest priority, a bolt-action rifle if they have no ranged weapon (they drop any other weapon), a full weapon, and all their needs filled, so that they hunt instead of eating or sleeping. With Combat Extended, they also get three magazines in reserve, or 30 pieces of ammunition for a weapon without a magazine. A message says what was done, or why there is nothing to test. After loading a save, the prey and weapons added before are no longer known, and stay in the game.
- **"Spawn a peaceful prey"**: spawns a healthy elk designated for hunting, on the next clicked cell. An elk never turns manhunter when hurt. The tests use elk too.
- **"Spawn a hostile prey"**: the same with a manhunter muffalo, which attacks the colonists. Test 6 uses one that is bleeding out.
- **The buttons of the tests**: see [Tests](#tests). They change the weapons of the hunters and the mod's settings when the test needs it: "Reset everything" restores the settings and takes back the weapons given. A test that needs a missing mod is greyed out, and its tooltip says why.
