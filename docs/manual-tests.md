# Manual tests in game

The unit tests cover the hunting logic on its own. These tests check what they cannot: that the patches reach the game, and that the game, Combat Extended and Yayo's Combat 3 behave as `docs/game-internals.md` says. Most tests follow an item of the "Behaviour" section of the README; the last ones check the test tools and the translations.

Run them before a release, and after an update of RimWorld, Combat Extended or Yayo's Combat 3.

## Setup

- Mods, in this order: Harmony, then Combat Extended or Yayo's Combat 3 (with its ammunition setting on), then Patient Hunter. Run the whole list once with each of the two.
- Development mode on. Keep the debug log open (the bug icon): no test should log an error. Each prey spawned by the test tools is described there, with the time until it is expected to be downed.
- Launching the game with the `-quicktest` argument starts a new test colony directly, without the menus.
- The threshold at its default, 6 hours, and "Also take into account when the prey is downed" on, unless a test says otherwise.
- Open the test tools from the mod's settings and use "Set up the hunters", which also fills their weapons with ammunition. The home area must not cover the whole map.

"Set up the hunting test and save it" prepares tests 1, 2, 3, 6 and 7 at once and saves the game as `PatientHunter-Test`, to run them again later. The other buttons spawn one prey each. Turn on "Peaceful prey: elk instead of muffalos" for tests 1 and 10 to 13, so that the prey does not turn manhunter during the hunt. [Menu options](#menu-options) describes every option.

The game's own debug actions named below are in the Pawns category. In a creature's Health tab, the time until death is the game's estimate, not the mod's: the mod counts until the creature is downed, at 60 % blood loss.

## Tests

1. **A prey that is bleeding out is left.** Spawn a healthy prey and let a hunter shoot it. Expected: once it would be downed within the threshold, the hunter stops and moves on to another prey or to other work. The prey keeps its hunting designation.
2. **Nobody hunts it.** Spawn a prey bleeding out, select a hunter and right-click the prey. Expected: prioritizing its hunt is unavailable, with the reason "will be downed in about 3 hours" (half the threshold when it was just spawned), and no hunter takes it on its own.
3. **The downed prey is finished off.** Wait for the prey of test 2 to be downed. Expected: it is downed at about the time given in the debug log when it was spawned, or earlier because of pain or other injuries, but not clearly later. Then a hunter kills it as in the vanilla game and carries the corpse to storage.
4. **A prey that dies while left is collected.** Spawn a prey bleeding out outside the home area, and before any hunter comes for it, kill it with the debug action "10 damage until dead": open the debug actions, choose it, then click the prey. Expected: the corpse has no red cross, which would mean that it is forbidden, and a colonist brings it back to storage.
5. **A prey whose bleeding slows down is hunted again.** Spawn a prey bleeding out and use "Heal random injury (10)" on it until it would be downed after the threshold. Expected: a hunter takes it.
6. **A prey with minor bleeding is hunted.** Spawn a prey with minor bleeding. Expected: hunters hunt it as in the vanilla game.
7. **A downed prey is hunted.** Spawn a downed prey. Expected: a hunter comes to kill it.
8. **A hostile prey keeps being shot.** Spawn a hostile prey bleeding out within range of a hunter. Expected: the hunter keeps shooting it, until the prey comes within about 8 cells and the hunter's hostility response (Flee by default) makes it run away.
9. **A melee hunter hunts as in the vanilla game** (Combat Extended only). Turn on melee hunting in Combat Extended's settings, give a hunter only a melee weapon ("Equip primary (selected)..."), and spawn a prey bleeding out. Expected: it attacks the prey until it is dead or downed.
10. **Ending the hunt during a burst.** Give a hunter a burst weapon and repeat test 1. Expected: the burst being fired finishes, then the hunter stops aiming at the prey.
11. **The threshold setting is applied.** Repeat test 1 with the threshold at 0.25 hours, then at 12 hours. Expected: the hunter shoots much longer, then stops much earlier. After a restart of the game, the setting is kept.
12. **Loading a save during a hunt.** Save while a hunter shoots a healthy prey, and load that save. Expected: the hunter still stops as in test 1.
13. **Out of ammunition.** Let a hunter run out of ammunition during a hunt, without using "Set up the hunters" again: it would refill the weapon. With Combat Extended, drop the reserve from the hunter's inventory first, to get there sooner. Expected: the hunt ends as it does without Patient Hunter.
14. **Creatures that never lose consciousness** (Anomaly or Odyssey, if one of their creatures that never sleeps can be hunted). Hunt it until it bleeds. Expected: it is left only once it is expected to die from blood loss within the threshold, and the reason in the right-click menu says "will die" instead of "will be downed".
15. **No value of the game has changed.** Start the game and read the log. Expected: no warning from Patient Hunter about a value that RimWorld may have changed. If there is one, check that value in the game's code before going on.
16. **The test tools warn before they open.** Give a colonist a melee weapon, then use "Open the test tools" in the mod's settings. Expected: a warning appears, and going back changes nothing. Once confirmed, the menus close and the window opens. It stays open, without pausing the game, while several prey are spawned. Closing the window and opening it again shows no warning, and keeps the "Peaceful prey" checkbox as it was. After loading a save, the warning appears again. "Set up the hunters" makes the colonist drop the melee weapon and gives them a rifle, and a message counts what was changed. Using it again shows a message saying that there is nothing to do.
17. **The translations are shown.** Switch the game to French, then open the mod's settings and the test tools, and repeat test 2. Expected: every text of the mod is in French, accents included, and fits on its button.
18. **Counting until death.** Spawn a prey bleeding out, then turn off "Also take into account when the prey is downed". Expected: the threshold's text says "die" instead of "be downed", and hunters hunt this prey until it is downed, then finish it off, since it would only die in about 19 hours. Turn the setting on again and spawn another one: it is left. After a restart of the game, the setting is kept, on or off.

## Menu options

What each option of the mod does, and the tests that use it.

### Mod settings

In Options > Mod options > Patient Hunter.

- **"Stop hunting a prey expected to be downed by blood loss within … in-game hours"**: the threshold, from 0.25 to 12 hours in steps of 0.25, 6 by default. A higher value makes hunters leave a prey earlier and saves more ammunition; a lower value makes them shoot longer. It applies at once, including to hunts in progress. Used by test 11.
- **"Also take into account when the prey is downed"**: on by default. Off, the threshold is compared with the time until the prey dies from blood loss, so hunters shoot longer. A prey is usually downed long before it dies: unless it bleeds very fast, it is downed, then finished off, before it can be left. It applies at once. Used by test 18.
- **"Open the test tools"**: opens the window below, after a warning that is only shown once until a save is loaded. It is only shown in development mode, as its tooltip says, and greyed out outside a game with a map. Used by test 16.

### Test tools

These buttons change the current game. The spawn buttons wait for a click on the map, then spawn a prey designated for hunting on that cell, and describe it in the debug log.

- **"Peaceful prey: elk instead of muffalos"**: a checkbox, off when RimWorld starts and kept until it is closed, that applies to every prey spawned afterwards. Off, the prey are muffalos, which can turn manhunter each time they are hurt: hunters then keep shooting them, as in test 8. On, they are elk, which never do. Used by tests 1 and 10 to 13.
- **"Set up the hunting test and save it"**: does the same as "Set up the hunters", spawns a healthy prey, a prey bleeding out, a prey with minor bleeding and a downed prey, usually 15 to 30 cells from a colonist, then saves the game as `PatientHunter-Test`, replacing any earlier save of that name. Each use adds four more prey. Used by tests 1, 2, 3, 6 and 7.
- **"Set up the hunters"**: gives hunting the highest priority for every colonist that can hunt, and a bolt-action rifle to those without a ranged weapon, who drop any other weapon they hold. It also refills the weapon of every hunter, at no cost. With Combat Extended, whose magazines are small, it completes a reserve of three magazines in their inventory too, or 30 pieces of ammunition for a weapon without a magazine; a custom loadout can make them drop it. It acts on every colonist on the map, selected or not, and a message says what was changed, or why nothing was. Used by the setup and test 16.
- **"Spawn a healthy prey"**: a prey without injuries, to follow a hunt from the first shot. Used by tests 1 and 10 to 13.
- **"Spawn a prey bleeding out"**: a prey expected to be downed within half the threshold, whatever the "Also take into account when the prey is downed" setting, so hunters leave it from the start. The threshold is read when the prey spawns: change it before, not after. Used by tests 2 to 5, 9 and 17.
- **"Spawn a prey with minor bleeding"**: a prey whose bleeding is too weak for its blood loss to grow. The debug log says it is expected to be downed "never", and to die "never". Used by test 6.
- **"Spawn a downed prey"**: a prey already downed by injuries that do not bleed. Used by test 7.
- **"Spawn a hostile prey bleeding out"**: the same as a prey bleeding out, but manhunter, whatever the checkbox says: it attacks the colonists. Used by test 8.
