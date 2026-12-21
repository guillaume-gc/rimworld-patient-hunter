# RimWorld Patient Hunter

RimWorld mod that saves ammunition when hunting. The hunter wounds the prey until its blood loss is expected to kill it, then stops hunting it and moves on, as if the prey were already dead.

It is only useful with a mod that adds ammunition (Combat Extended, Yayo's Combat 3), because ammunition is unlimited in the base game. It targets RimWorld 1.7.

## Behaviour

- During a hunt, estimate how long the prey has before it dies from blood loss (the base game provides `HealthUtility.TicksUntilDeathDueToBloodLoss`).
- If the estimated time to death is below a configurable threshold, the hunter stops the hunt, as if the prey were dead, and moves on to another prey or to other work. Otherwise, it keeps wounding the prey.
- A prey whose estimated time to death is below the threshold is not hunted again, by this hunter or any other. If its bleeding slows down and the estimate rises above the threshold, it can be hunted again.
- A downed prey is always hunted and killed, as in the base game, whatever its estimated time to death.
- A prey that attacks the hunter, such as an animal that turned on it after being wounded, is never left to bleed out: the hunter keeps shooting it, as in the base game, until the prey comes close enough for the hunter's hostility response to make it flee.
- The prey keeps its hunting designation until it dies, so its corpse is not forbidden and haulers bring it back.
- All animals are handled the same way.

## Ideas for later

- Hunt the prey again if it comes too close to the edge of the map, so it cannot escape.
- Exceptions per species or danger level.

## License

[MIT](LICENSE)
