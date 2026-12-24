# Game internals

How the parts of RimWorld, Combat Extended and Yayo's Combat 3 that this mod relies on behave. Everything here is described in our own words; no game code is copied. `GameValueCheck` warns at startup when one of the values the mod copies from the game, such as the ticks per hour, seems to have changed. The words used here are defined in [glossary.md](glossary.md).

Each section says which version it was checked against. Check it again after an update of the game or of these mods, and fix this file if something changed.

## Vanilla hunting

Checked against RimWorld 1.7 (Steam build 27448281), December 2026.

### Time

The game counts time in ticks: 2,500 per in-game hour and 60,000 per in-game day (`GenDate.TicksPerHour` and `GenDate.TicksPerDay`).

The date and the hour come from `TickManager.TicksAbs`, which is `TicksGame + gameStartAbsTick`. Cooldowns, jobs and cached values use `TicksGame`. To change the hour, the test tools change `gameStartAbsTick`: lowering `TicksGame` would leave all of these in the future.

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

`RimWorld.WorkGiver_HunterHunt` gives hunt jobs. `HasJobOnThing` accepts a creature when it is an animal or wild man, has the hunting designation, can be reserved, passes the ideology checks, and a firing position can be found. The firing position is searched last, after the simpler checks.

The right-click menu calls `HasJobOnThing` with `forced` on when it opens, then again every 4 frames while it stays open, only to disable the options that are no longer valid: the text of an option never changes. It finds the same option again by its text (`FloatMenuMap.OptionsMatch`), so an option whose text would now be different is disabled. When the answer is no, it shows the option as unavailable, with the reason set by `JobFailReason.Is`, and hides it when no reason is set. `FloatMenuOptionProvider_WorkGivers.GetWorkGiverOption` (private) builds the option, whose job comes from `JobOnThing` with `forced` on.

`Job.killIncappedTarget` tells an attack to also kill a downed target. It is saved with the job, and the hunt driver does not use it.

When a hunter looks for work by themselves, `JobGiver_Work` calls `HasJobOnThing` and `JobOnThing` with `forced` off. An order therefore only lasts as long as its job: when a hunt ends early, because of the time limit, a flight or a mental break, the game does not give it again as an order. In the vanilla game, a hunter can still take the prey again as normal work. With this mod, the mark of a forced hunt is lost with its job, so the prey is left again while it is still bleeding out. This is intended: forcing a hunt is a one-time exception.

### Hostility

`GenHostility.HostileTo(a, b)` is true between an animal and a colonist when the animal is in a mental state that forces hostility (such as the manhunter state an animal can enter after being hurt), when it is a predator hunting that colonist's faction, or when its kind is hostile to all. A wild animal that is only fleeing has no faction and is not hostile.

A colonist who is not drafted reacts to hostile creatures according to its hostility response, which is `Flee` by default (`Attack` and `Ignore` are the other choices). The response is part of the constant think tree, checked every 30 ticks, and interrupts whatever job the colonist is doing, a hunt included. With `Flee`, the colonist runs away once a hostile creature that can attack is within 8 cells and in line of sight.

### Turning manhunter when hurt

Each time a wild animal is hurt by a colonist, it can turn manhunter. The base chance is `manhunterOnDamageChance` in its race: 0.1 for a muffalo, and 0, the default, for an elk. It is multiplied by the difficulty's factor and by 3, and lowered by the shooter's hunting stealth. The factor of 3 is meant to fall to 1 as the shooter gets farther, but the game does not give the distance when it rolls the chance, so it always applies. The hunting stealth grows with the shooting and animals skills multiplied together, up to 90%: it is 0 when either skill is 0. An animal whose base chance is 0 therefore never turns manhunter this way, unless it has scaria, which adds 0.5.

Half of the time, animals of the same herd nearby turn manhunter too. Every one of these mental states is started without being forced, so the game first asks `MentalStateHandler.MentalBreaksBlocked`, and does nothing when it returns true. The test tools patch it for neutralized prey.

Setting `Pawn_PathFollower.debugDisabled` keeps a creature on its cell: its jobs still start, but it never advances. It is what the game's own debug action to disable movement changes, and it is saved with the creature. The test tools set it for neutralized prey.

### Fleeing and leaving the map

Each time a wild animal is hurt without turning manhunter, it can flee from the shooter. When it flees away from the center of the map, it has one chance in two of choosing an exit instead, if there is one close enough: it then leaves the map when it reaches it. Some flying animals can also leave by flying away.

A prey that leaves the map is lost, even when it is bleeding out: it was shot, but there is nothing to collect. This is how the vanilla game works. Smart Hunter does nothing about it for now: hunting the prey again near the edge of the map is one of the "Ideas for later" of the README.

### Ending a job while firing

When a job ends, the job tracker cancels the pawn's aiming (warmup) stance, so a shot that has not started is not fired. A burst already being fired is driven by the verb itself (`Verb.VerbTick`), not by the job, and its remaining shots still go out.

### Death of a hunted animal

When an animal dies:

- if the killer is running the vanilla `JobDriver_Hunt` on it, the killer reserves the corpse. Combat Extended's driver is not a subclass of it, so this never happens with CE;
- otherwise, if it still has the hunting designation (or is marked for slaughter), the corpse is left allowed;
- otherwise, the corpse is forbidden when it lies outside the home area.

So an animal that dies from blood loss while still designated for hunting leaves a corpse that haulers can pick up.

`Pawn.Kill` removes the designations of the animal, so the hunting designation can only be read before it runs. When it returns, `Pawn.Corpse` is the corpse, if there is one.

### Kinds of animals

- `RaceProperties.Animal` is true for creatures of flesh that cannot use tools, except the entities of Anomaly. Insectoids are therefore animals; mechanoids, drones and wild men are not.
- `RaceProperties.Insect` is true when the flesh type is `Insectoid`. The insectoids of hives belong to the faction `Faction.OfInsects`; others can have no faction, or belong to the colony.
- The hunting order accepts an animal or wild man without a faction, or whose faction is not humanlike: an insectoid of a hive can be designated for hunting, but not an animal of the colony or of visitors.

### Meat and leather

The `MeatAmount` and `LeatherAmount` stats are multiplied by 0.66 when the creature has at least one wound that is not healed, however many there are (`StatPart_NotCarefullySlaughtered`). The cut that finishes off a downed prey does not count. They are also multiplied by the share of the body that is not missing (`StatPart_NaturalNotMissingBodyPartsCoverage`). This mod therefore does not avoid the first loss, and can only reduce the second one, by firing fewer shots.

### Bleeding

- The total bleed rate is cached by the creature's health and only recomputed when its injuries change, so reading it every tick is cheap.
- `HealthUtility.TicksUntilDeathDueToBloodLoss` divides the blood left (1 minus the blood loss) by the total bleed rate, times 60,000 ticks. It returns `int.MaxValue` when the creature is not bleeding.
- An injury's bleed rate grows with its severity. Tended, permanent and solid-part injuries do not bleed.
- An untended injury stops bleeding once it is between 1.5 and 3 in-game days old, depending on its severity.
- The bleed rate is the blood loss gained per in-game day: every 60 ticks (`Pawn_HealthTracker.HealthTickInterval`), the game adds 0.001 times the bleed rate to the blood loss. The blood loss grows only while the total bleed rate is at least 0.1 (`HediffGiver_Bleeding.OnIntervalPassed`); below that, it slowly recovers. `TicksUntilDeathDueToBloodLoss` ignores this and gives a finite time for any bleeding.
- Blood loss only grows for a race with a `HediffGiver_Bleeding` in its `hediffGiverSets`. Dryads have none, although they bleed: they never lose consciousness or die from it. A wild Gauranlen tree has wild dryads, which can be hunted.
- The total bleed rate is divided by the creature's health scale, so a larger creature loses blood more slowly from the same wound. The race and the body part also scale it. Creatures that cannot bleed, such as mechanoids, have no bleed rate.
- A hediff is only lethal when its `lethalSeverity` is above 0. It is -1 by default, which means never lethal.

### Being downed

A creature is downed when it is in pain shock, cannot stay awake, or cannot move (unless its race never moves).

- Staying awake needs a consciousness of at least 0.3 (`PawnCapacitiesHandler.CanBeAwake`), unless the race is `alwaysAwake` (some Anomaly entities and Odyssey drones). None of these can be hunted, because the game does not count them as animals: only a creature added by another mod could be.
- Pain shock happens when the total pain reaches the creature's pain shock threshold (the `PainShockThreshold` stat, 0.8 by default). Some kinds ignore pain shock, and creatures that are not flesh feel no pain.
- The `BloodLoss` hediff lowers consciousness by stages: from 0.15, 0.30 and 0.45 blood loss by offsets, and from 0.60 it caps consciousness at 0.1. Every creature that can lose consciousness is downed by blood loss at 0.60 at the latest; it dies at 1.0. Pain, damaged legs or a damaged brain can down it earlier.
- When a wild animal is downed by an attack, or by a hediff marked `canApplyDodChanceForCapacityChanges`, it has by default one chance in two of dying at once instead. `Pawn_HealthTracker.forceDowned` prevents this: the game sets it while it downs a creature on purpose, and the test tools do the same.

## Mod startup and settings

Checked against RimWorld 1.7 (Steam build 27448281), December 2026.

- The game runs the static constructor of each class marked `StaticConstructorOnStartup`. An error thrown by one of them is logged, and the game keeps loading.
- The settings file of a mod is named after the mod's folder and the name of its `Mod` class. Renaming either one makes the game look for another file, so the player's settings are lost.

## Combat Extended

Checked against Combat Extended 17.0 (branch `Development`), December 2026.

- An XML patch replaces the `Hunt` job's `driverClass` with `CombatExtended.JobDriver_Hunt`. It is a separate class, not a subclass of the vanilla driver.
- Its steps are close to the vanilla ones. It also uses `Toils_Combat.CastVerb` and a private `jobStartTick` field with the same 5,000-tick limit, and fails when the weapon is out of ammunition. Its steps are built with `new Toil()`, so they are not named after their method, and are not pooled.
- It walks closer to fire depending on the prey's size. It also takes the hunter's shooting skill into account, but only for prey that can turn manhunter when hurt.
- It allows melee hunting when the `AllowMeleeHunting` setting is on: its postfix on `WorkGiver_HunterHunt.HasHuntingWeapon` accepts a melee weapon, and the driver then attacks with `Toils_Combat.FollowAndMeleeAttack` instead of firing, which reads `Job.killIncappedTarget` to know whether to keep attacking a downed prey. The same postfix refuses a ranged weapon that has no ammunition.
- It only kills downed prey in melee when the prey's execution range is 2 or less. Other downed prey keep being shot.
- `CompAmmoUser` holds a weapon's ammunition: its magazine, empty when the weapon is made, and the selected ammunition. `ResetAmmoCount` fills the magazine for free. The reserve is the ammunition in the creature's inventory; a colonist with the default loadout keeps it, a custom loadout can make them drop it.
- `WorkGiver_HunterHuntCE` subclasses the vanilla work giver without changing `HasJobOnThing` or `JobOnThing`.

## Yayo's Combat 3

Checked against Yayo's Combat 3 by Mlie (`Mlie.YayosCombat3`), version for RimWorld 1.7, December 2026.

- It keeps the vanilla hunt driver.
- A Harmony postfix on `JobDriver_Hunt.MakeNewToils` makes every step fail when the hunter's ranged weapon is out of ammunition. It only does so when Yayo's ammunition setting is on.
- It also patches `WorkGiver_HunterHunt.HasHuntingWeapon`, to refuse a weapon that has no ammunition.
- At startup, it adds the game's own `CompApparelReloadable` to ranged weapons, whose charges are the ammunition in the weapon. In the vanilla game, this comp is for apparel.
- A weapon made during a game starts empty: a postfix on `CompApparelVerbOwner_Charged.PostPostMake` sets its charges to 0.
- A postfix makes `CompApparelVerbOwner.Wearer` return the creature holding the weapon. `CompApparelReloadable.ReloadFrom` needs it to play its sound.

## Allow Tool

Checked against Allow Tool 3.14.0 (`UnlimitedHugs.AllowTool`, its assembly for RimWorld 1.6: it does not declare support for 1.7), December 2026.

- Things to haul urgently have the designation `HaulUrgentlyDesignation`. A work giver of the `HaulingUrgent` work type hauls those that are also in the game's list of things to haul (`ListerHaulables`). It skips what another colonist has reserved, such as a corpse that its hunter is about to carry.
- Every 60 ticks, it removes the designation from what is not in that list. A living creature never is, even downed: only its corpse can be marked.
- It removes the designation when the thing is put down in storage.
- It shows an alert when a marked thing has no storage to go to.
- Two unofficial versions for RimWorld 1.7 use the same designation name: the port by ruarfff (`ruarfff.AllowTool`) and the remake by hiroaki-yamamoto (`hyamatan.AllowTool`). Keyz' Allow Utilities uses another one, `KAU_HaulUrgentlyDesignation`, which this mod does not look for.
