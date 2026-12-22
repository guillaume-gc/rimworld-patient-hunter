# RimWorld Patient Hunter

RimWorld mod that saves ammunition when hunting. The hunter wounds the prey until its blood loss is expected to bring it down, then stops hunting it and moves on, as if the prey were already dead. Once the prey collapses, a hunter comes back to finish it, as in the base game.

It is only useful with a mod that adds ammunition (Combat Extended, Yayo's Combat 3), because ammunition is unlimited in the base game. It targets RimWorld 1.7.

## Behaviour

- During a hunt, estimate how long the prey has before blood loss makes it collapse: from its current blood loss and bleed rate, until the blood loss severity at which the game makes a creature lose consciousness. A prey whose race never loses consciousness is estimated until it dies from blood loss instead. A prey whose bleeding is too slow for its blood loss to grow is never expected to collapse.
- If the estimated time is below a configurable threshold, 6 in-game hours by default, the hunter stops the hunt, as if the prey were dead, and moves on to another prey or to other work. Otherwise, it keeps wounding the prey.
- A prey whose estimated time is below the threshold is not hunted again, by this hunter or any other. If its bleeding slows down and the estimate rises above the threshold, it can be hunted again.
- A downed prey is always hunted and killed, as in the base game, whatever its estimated time. A prey can collapse earlier than estimated, from pain or other injuries: it is then hunted as any downed prey.
- A prey that attacks the hunter, such as an animal that turned on it after being wounded, is never left to bleed out: the hunter keeps shooting it, as in the base game, until the prey comes close enough for the hunter's hostility response to make it flee.
- A hunter without a ranged weapon, such as a melee hunter with Combat Extended, uses no ammunition: it hunts as in the base game.
- When the hunter stops, the aimed shot is cancelled, but the rest of a burst already being fired still goes out.
- The prey keeps its hunting designation until it dies, so its corpse is not forbidden and haulers bring it back.
- All animals are handled the same way.

## Ideas for later

- Hunt the prey again if it comes too close to the edge of the map, so it cannot escape.
- Exceptions per species or danger level.

## License

[MIT](LICENSE)
