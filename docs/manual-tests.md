# Manual tests in game

The unit tests cover the hunting logic on its own. These tests check what they cannot: that the patches reach the game, and that the game, Combat Extended and Yayo's Combat 3 behave as `docs/game-internals.md` says. Each test follows an item of the "Behaviour" section of the README.

Run them before a release, and after an update of RimWorld, Combat Extended or Yayo's Combat 3.

## Setup

- Mods, in this order: Harmony, then Combat Extended or Yayo's Combat 3 (with its ammunition setting on), then Patient Hunter. Run the whole list once with each of the two.
- Development mode on. Keep the debug log open (the bug icon): no test should log an error. Each prey spawned by the test tools is described there, with the time until it is expected to collapse.
- Launching the game with the `-quicktest` argument starts a new test colony directly, without the menus.
- The threshold at its default, 6 hours, unless a test says otherwise.
- Open the test tools from the mod's settings and use "Set up the hunters", then give the hunters ammunition with the ammunition mod. The home area must not cover the whole map.

"Set up the hunting test and save it" prepares tests 1, 2, 3, 6 and 7 at once and saves the game as `PatientHunter-Test`, to run them again later. The other buttons spawn one prey each.

The game's own debug actions named below are in the Pawns category. In a creature's Health tab, the time until death is the game's estimate, not the mod's: the mod counts until the creature collapses, at 60 % blood loss.

## Tests

1. **A prey that is bleeding out is left.** Spawn a healthy prey and let a hunter shoot it. Expected: once it would collapse within the threshold, the hunter stops and moves on to another prey or to other work. The prey keeps its hunting designation.
2. **Nobody hunts it.** Spawn a prey bleeding out, select a hunter and right-click the prey. Expected: prioritizing its hunt is unavailable, with the reason "bleeding out", and no hunter takes it on its own.
3. **The downed prey is finished off.** Wait for the prey of test 2 to collapse. Expected: a hunter kills it as in the vanilla game and carries the corpse to storage.
4. **A prey that dies while left is collected.** Spawn a prey bleeding out outside the home area and use "10 damage until dead" on it. Expected: the corpse is not forbidden, and it is brought back.
5. **A prey whose bleeding slows down is hunted again.** Spawn a prey bleeding out and use "Heal random injury (10)" on it until it would collapse after the threshold. Expected: a hunter takes it.
6. **A prey with minor bleeding is hunted.** Spawn a prey with minor bleeding. Expected: hunters hunt it as in the vanilla game.
7. **A downed prey is hunted.** Spawn a downed prey. Expected: a hunter comes to kill it.
8. **A hostile prey keeps being shot.** Spawn a hostile prey bleeding out within range of a hunter. Expected: the hunter keeps shooting it, until the prey comes within about 8 cells and the hunter's hostility response (Flee by default) makes it run away.
9. **A melee hunter hunts as in the vanilla game** (Combat Extended only). Turn on melee hunting in Combat Extended's settings, give a hunter only a melee weapon ("Equip primary (selected)..."), and spawn a prey bleeding out. Expected: it attacks the prey until it is dead or downed.
10. **Ending the hunt during a burst.** Give a hunter a burst weapon and repeat test 1. Expected: the burst being fired finishes, then the hunter stops aiming at the prey.
11. **The threshold setting is applied.** Repeat test 1 with the threshold at 0.25 hours, then at 12 hours. Expected: the hunter shoots much longer, then stops much earlier. After a restart of the game, the setting is kept.
12. **Loading a save during a hunt.** Save while a hunter shoots a healthy prey, and load that save. Expected: the hunter still stops as in test 1.
13. **Out of ammunition.** Let a hunter run out of ammunition during a hunt. Expected: the hunt ends as it does without Patient Hunter.
14. **Creatures that never lose consciousness** (Anomaly or Odyssey, if one of their creatures that never sleeps can be hunted). Hunt it until it bleeds. Expected: it is left only once it is expected to die from blood loss within the threshold.
