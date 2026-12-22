# RimWorld Patient Hunter

RimWorld mod that saves ammunition when hunting. The hunter wounds the prey until blood loss is expected to down it, then stops hunting it and moves on, as if the prey were already dead. Once the prey is downed, a hunter comes back to finish it, as in the vanilla game.

It is only useful with a mod that adds ammunition (Combat Extended, Yayo's Combat 3), because ammunition is unlimited in the vanilla game. It targets RimWorld 1.7.

## Installation

1. Install [Harmony](https://github.com/pardeike/HarmonyRimWorld).
2. Download the zip from the [releases](https://github.com/guillaume-gc/rimworld-patient-hunter/releases), and unzip it.
3. Copy the `PatientHunter` folder, the one that directly contains `About`, into the game's `Mods` folder. To update the mod, delete the old folder first.
4. Enable Harmony, then Patient Hunter, in the mod list.

If the game was running, restart it.

## Behaviour

- During a hunt, estimate how long the prey has before blood loss downs it: from its current blood loss and bleed rate, until the blood loss at which the game makes a creature lose consciousness. A prey whose race never loses consciousness is estimated until it dies from blood loss instead. A prey with minor bleeding, too weak for its blood loss to grow, is never expected to be downed.
- A setting, on by default, takes into account when the prey is downed. When it is off, every prey is estimated until it dies from blood loss instead, so hunters shoot longer.
- If the estimated time is below a configurable threshold, 6 in-game hours by default, the hunter stops the hunt, as if the prey were dead, and moves on to another prey or to other work. Otherwise, it keeps wounding the prey.
- A prey whose estimated time is below the threshold is not hunted again, by this hunter or any other. If its bleeding slows down and the estimate rises above the threshold, it can be hunted again.
- When the player right-clicks such a prey with a hunter selected, prioritizing its hunt is unavailable. The reason says in about how long the prey is expected to be downed, or to die when that is what is estimated.
- A downed prey is always hunted and killed, as in the vanilla game, whatever its estimated time. A prey can be downed earlier than estimated, from pain or other injuries: it is then hunted as any downed prey.
- A prey hostile to the hunter, such as an animal that turned on it after being wounded, is never left to bleed out: the hunter keeps shooting it, as in the vanilla game, until the prey comes close enough for the hunter's hostility response to make it flee.
- A hunter without a ranged weapon, such as a melee hunter with Combat Extended, uses no ammunition: it hunts as in the vanilla game.
- When the hunter stops, the aimed shot is cancelled, but the rest of a burst already being fired still goes out.
- The prey keeps its hunting designation until it dies, so its corpse is not forbidden and haulers bring it back.
- All animals are handled the same way.
- When the game starts, a warning is written in the log if a value of the game that the estimate relies on seems to have changed, after an update of RimWorld for example. The mod keeps working, but its estimates may be wrong.

## Development tools

In development mode, the mod's settings window (Options > Mod options > Patient Hunter) has an "Open the test tools" button, to set up the manual tests in game. It only works in a game with a map; elsewhere it is greyed out. The test tools change the current game, so a warning asks for confirmation the first time their window opens, and again after a save is loaded. The "Peaceful prey: elk instead of muffalos" checkbox, off by default and kept until RimWorld is closed, chooses the animal that the buttons spawn: a muffalo can turn manhunter when hurt, an elk never does. The window offers these buttons:

- "Set up the hunting test and save it": sets up the hunters, spawns a healthy prey, a prey bleeding out, a prey with minor bleeding and a downed prey near the colonists, and saves the game as `PatientHunter-Test`.
- "Set up the hunters": enables hunting for every colonist that can hunt, and gives a bolt-action rifle to those without a ranged weapon, who drop any other weapon they hold. It also fills their weapons with ammunition and, with Combat Extended, gives them three magazines in reserve. A message says what was changed, or why nothing was.
- "Spawn a healthy prey", "Spawn a prey bleeding out", "Spawn a prey with minor bleeding", "Spawn a downed prey" and "Spawn a hostile prey bleeding out": spawn a prey designated for hunting at the next clicked cell. A prey bleeding out is expected to be downed within half the configured threshold; a prey with minor bleeding loses too little blood to ever be downed by it. A hostile prey is manhunter.

Each spawned prey is described in the debug log, with its bleed rate and the times until it is expected to be downed and to die.

## Ideas for later

- Hunt the prey again if it comes too close to the edge of the map, so it cannot escape.
- Exceptions per species or danger level.

## License

[MIT](LICENSE)
