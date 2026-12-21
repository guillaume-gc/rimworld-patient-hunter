# Game internals

How the parts of RimWorld, Combat Extended and Yayo's Combat 3 that this mod relies on behave. Everything here is described in our own words; no game code is copied.

Each section says which version it was checked against. Check it again after an update of the game or of these mods, and fix this file if something changed.

## Vanilla hunting

Checked against RimWorld 1.7 (Steam build 27448281), December 2026.

### The hunt job

`RimWorld.JobDriver_Hunt` runs the `Hunt` job. Its steps, in order:

1. Record the start of the job in the private field `jobStartTick`.
2. Choose the weapon's attack verb.
3. Walk to a firing position, within 95 % of the weapon's range.
4. If the prey is downed, go to step 9.
5. If the prey cannot be hit from here, go back to step 3.
6. Fire (`Toils_Combat.CastVerb`).
7. If the prey is gone (dead), go to step 10.
8. Go back to step 4.
9. Walk up to the downed prey, wait 3 seconds, kill it in melee, then go to step 10. Prey whose death is dangerous in melee (such as boomalopes) are not handled this way: they keep being shot.
10. Pick up the corpse and carry it to storage.

The whole job fails if the prey disappears, becomes forbidden, or loses its hunting designation while alive.

### The time limit

Steps 3 and 6 fail the job once more than 5,000 ticks (2 in-game hours) have passed since `jobStartTick`. The other steps do not check it.

### Job steps

- Each step ("toil") is named after the method that built it. The firing step is named `CastVerb`.
- Toils are pooled and reused: do not attach state to a toil object.
- A "jump if the target is gone" condition attached to a step only runs on ticks, not when the step starts. A step that starts right after the prey died runs before that check.

### Setting up a job's steps

`JobDriver.SetupToils` (internal, not virtual) builds the step list by calling `MakeNewToils`. The job tracker calls it when a job starts, and `JobDriver.ExposeData` calls it again when a save is loaded. Conditions added there with `AddEndCondition` are checked every tick, whatever the current step is, and also just before each step starts.

The `Hunt` job definition has no completion tale, so ending it as succeeded has no side effect.

### Choosing what to hunt

`RimWorld.WorkGiver_HunterHunt` gives hunt jobs. `HasJobOnThing` accepts a creature when it is an animal or wild man, has the hunting designation, can be reserved, passes the ideology checks, and a firing position can be found.

### Hostility

`GenHostility.HostileTo(a, b)` is true between an animal and a colonist when the animal is in a mental state that forces hostility (such as the manhunter state an animal can enter after being hurt), when it is a predator hunting that colonist's faction, or when its kind is hostile to all. A wild animal that is only fleeing has no faction and is not hostile.

A colonist who is not drafted reacts to hostile creatures according to its hostility response, which is `Flee` by default (`Attack` and `Ignore` are the other choices). The response is part of the constant think tree, checked every 30 ticks, and interrupts whatever job the colonist is doing, a hunt included. With `Flee`, the colonist runs away once a hostile creature that can attack is within 8 cells and in line of sight.

### Death of a hunted animal

When an animal dies:

- if the killer is running the vanilla `JobDriver_Hunt` on it, the killer reserves the corpse. Combat Extended's driver is not a subclass of it, so this never happens with CE;
- otherwise, if it still has the hunting designation (or is marked for slaughter), the corpse is left allowed;
- otherwise, the corpse is forbidden when it lies outside the home area.

So an animal that bleeds out while still designated for hunting leaves a corpse that haulers can pick up.

### Bleeding

- The total bleed rate is cached by the creature's health and only recomputed when its injuries change, so reading it every tick is cheap.
- `HealthUtility.TicksUntilDeathDueToBloodLoss` divides the blood left (1 minus the blood loss severity) by the total bleed rate, times 60,000 ticks. It returns `int.MaxValue` when the creature is not bleeding.
- An injury's bleed rate grows with its severity. Tended, permanent and solid-part injuries do not bleed.
- An untended injury stops bleeding once it is between 1.5 and 3 in-game days old, depending on its severity.

## Combat Extended

Checked against Combat Extended 17.0 (branch `Development`), December 2026.

- An XML patch replaces the `Hunt` job's `driverClass` with `CombatExtended.JobDriver_Hunt`. It is a separate class, not a subclass of the vanilla driver.
- Its steps are close to vanilla. It also uses `Toils_Combat.CastVerb` and a private `jobStartTick` field with the same 5,000-tick limit. It walks closer to fire depending on the prey's size and the hunter's skill, and fails when the weapon is out of ammunition.
- It only kills downed prey in melee when the prey's execution range is 2 or less. Other downed prey keep being shot.
- `WorkGiver_HunterHuntCE` subclasses the vanilla work giver without changing `HasJobOnThing`.

## Yayo's Combat 3

Checked against Yayo's Combat 3 by Mlie (`Mlie.YayosCombat3`), version for RimWorld 1.7, December 2026.

- It keeps the vanilla hunt driver.
- A Harmony postfix on `JobDriver_Hunt.MakeNewToils` makes every step fail when the hunter's ranged weapon is out of ammunition.
- It also patches `WorkGiver_HunterHunt.HasHuntingWeapon`.
