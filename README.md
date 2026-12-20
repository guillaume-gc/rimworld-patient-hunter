# RimWorld Patient Hunter

RimWorld mod that saves ammunition when hunting. The hunter wounds the prey until its blood loss is expected to kill it, then follows it at a distance instead of firing again.

It is only useful with a mod that adds ammunition, because ammunition is unlimited in the base game. It targets RimWorld 1.7 and Combat Extended. Yayo's Combat 3 is not available for RimWorld 1.7 yet.

## Behaviour

- After each shot, estimate how long the prey has before it dies from blood loss (the base game provides `HealthUtility.TicksUntilDeathDueToBloodLoss`).
- If the estimated time to death is below a configurable threshold, stop firing and follow the prey at a configurable distance. Otherwise, keep wounding it.
- All animals are handled the same way.

## Ideas for later

- Fire again if the prey comes too close to the edge of the map, so it cannot escape.
- Exceptions per species or danger level.
- Wound one animal, then go and wound another while the first one bleeds out.
