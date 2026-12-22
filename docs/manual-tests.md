# Manual tests in game

The unit tests cover the hunting logic on its own. These tests check what they cannot: that the patches reach the game, and that the game, Combat Extended and Yayo's Combat 3 behave as `docs/game-internals.md` says. Each test follows an item of the "Behaviour" section of the README.

Run them before a release, and after an update of RimWorld, Combat Extended or Yayo's Combat 3.

## Setup

- Mods, in this order: Harmony, then Combat Extended or Yayo's Combat 3 (with its ammunition setting on), then Patient Hunter. Run the whole list once with each of the two.
- Development mode on (Options > Development mode), to use the debug actions named below. Open the debug log (the bug icon) and keep an eye on it: no test should log an error.
- A colony with at least two hunters, each with a ranged weapon and ammunition, and a home area that does not cover the whole map.
- Patient Hunter's threshold at its default, 6 hours, unless a test says otherwise.
- The Health tab of a creature shows its bleed rate and blood loss. Its estimate of the time until death is not the mod's estimate: the mod counts until the creature collapses, at 60 % blood loss, not until it dies.

Wound a creature with the "Apply damage" debug action (Pawns), choosing a cut or a gunshot, and repeat until it bleeds at the rate the test needs.

## Tests

### 1. A prey that is bleeding out is left

1. Designate a large animal for hunting, such as a muffalo, and let a hunter shoot it.
2. Watch its blood loss and bleed rate in its Health tab.

Expected: once the prey would reach 60 % blood loss within 6 hours, the hunter stops shooting and moves on to another prey or to other work. The prey keeps its hunting designation.

### 2. Nobody hunts a prey that is bleeding out

1. Repeat test 1.
2. Select another hunter and right-click the prey.

Expected: the option to prioritize hunting it is unavailable, with the reason "bleeding out". No hunter takes the prey on its own either.

### 3. The collapsed prey is finished off

1. Let the prey from test 1 collapse from blood loss.

Expected: a hunter comes back, kills it as in the base game, and carries the corpse to storage.

### 4. A prey that dies while left is collected

1. Leave a prey to bleed out outside the home area. To make it die before it collapses, use the "10 damage until dead" debug action (Pawns) on it.

Expected: the corpse is not forbidden, and a hauler or a hunter brings it back.

### 5. A prey whose bleeding slows down is hunted again

1. Repeat test 1.
2. Use "Heal random injury (10)" (Pawns) on the prey until its estimated time to collapse is above 6 hours.

Expected: the prey can be hunted again, and a hunter takes it.

### 6. A prey that bleeds slowly is always hunted

1. Wound a prey so that it bleeds less than 10 % per day.

Expected: hunters keep hunting it, as in the base game. At that rate the game makes blood loss recover instead of grow.

### 7. A downed prey is always hunted

1. Down a prey from pain or a destroyed leg, with little blood loss.

Expected: a hunter comes to kill it, as in the base game.

### 8. A prey that attacks the hunter keeps being shot

1. Let a hunter shoot a prey until it would be left (test 1).
2. Use "Mental state..." (Pawns) to make the prey manhunter.

Expected: the hunter does not leave the prey and keeps shooting it, until the prey comes within about 8 cells and the hunter's hostility response (Flee by default) makes it run away.

### 9. A melee hunter hunts as in the base game (Combat Extended only)

1. Turn on melee hunting in Combat Extended's settings.
2. Give a hunter only a melee weapon, with "Equip primary (selected)..." (Pawns) if needed, and let it attack a prey.

Expected: it keeps attacking the prey until it is dead or downed, whatever its blood loss.

### 10. Ending the hunt during a burst

1. Give a hunter a burst weapon and let it shoot a prey until it is left.

Expected: the rest of a burst already being fired still goes out, then the hunter stops aiming at the prey.

### 11. The threshold setting is applied

1. Set the threshold to its minimum (0.25 hours) and repeat test 1: the hunter keeps shooting much longer.
2. Set it to its maximum (12 hours) and repeat test 1: the hunter stops much earlier.
3. Restart the game: the setting is kept.

### 12. Loading a save during a hunt

1. Save while a hunter is shooting a prey that is close to being left, and load that save.

Expected: after loading, the hunter still stops as in test 1.

### 13. Out of ammunition (no change from the mod)

1. Let a hunter run out of ammunition during a hunt.

Expected: the hunt ends as it does without Patient Hunter.

### 14. Creatures that never lose consciousness (Anomaly or Odyssey)

If one of these DLCs is active and one of its creatures that never sleeps can be designated for hunting:

1. Hunt it until it bleeds.

Expected: it is left only once it is expected to die from blood loss within the threshold, not to collapse.
