# RimWorld Smart Hunter

Makes hunting in RimWorld smarter. Each feature can be turned off in the settings.

- **Leave a prey that is bleeding out.** In the vanilla game, a hunter keeps shooting a prey until it is downed or dead, even when its wounds are already enough to down it. With this mod, hunters stop shooting a prey once it is losing enough blood to be downed soon, and move on to another prey or to other work. Once the prey is downed, a hunter comes back to kill it and bring it home.
- **Haul corpses urgently.** With the [Allow Tool](https://steamcommunity.com/sharedfiles/filedetails/?id=761421485) mod, the corpses of animals are hauled before other work, so they are less likely to rot where they died.

Hunters are free sooner and use less ammunition, which is useful with a mod such as Combat Extended or Yayo's Combat 3. Fewer shots also destroy fewer body parts, which sometimes leaves a little more meat and leather.

An ammunition mod is not required.

This mod was called Patient Hunter before version 0.4.0.

## Compatibility

Smart Hunter targets RimWorld 1.7. It is designed to work with vanilla combat, Combat Extended and with Yayo's Combat 3, and has been tested in game with both: see the [test results](Docs/test-results.md).

It has also been used with about a hundred other mods, without any problem found. No incompatible mod is known for now.

These mods have not been tested with Smart Hunter, and could cause problems:

| Mod | Possible problem |
|---|---|
| [Automatic Hunting](https://steamcommunity.com/sharedfiles/filedetails/?id=3340648302) | It gives hunts to colonists by itself: a hunter could start hunting a prey that is left again and again. |
| [Hunting Squad](https://steamcommunity.com/sharedfiles/filedetails/?id=1771088625) | The same, since it also automates hunting. |
| [Just A Flesh Wound](https://steamcommunity.com/sharedfiles/filedetails/?id=2260055393) | It changes how wounds bleed over time: the estimated time could be less accurate. |
| [More Injuries](https://steamcommunity.com/sharedfiles/filedetails/?id=3348840185) | It adds a shock caused by blood loss: a prey could be downed earlier than estimated. |

[Allow Tool](https://steamcommunity.com/sharedfiles/filedetails/?id=761421485) is optional: with it, the corpses of animals are hauled urgently. This has not been tested in game yet.

## Installation

1. Install [Harmony](https://github.com/pardeike/HarmonyRimWorld).
2. Download the zip from the [releases](https://github.com/guillaume-gc/rimworld-smart-hunter/releases), and unzip it.
3. Copy the `SmartHunter` folder, the one that directly contains `About`, into the game's `Mods` folder. To update the mod, delete the old folder first.
4. Enable Harmony, then Smart Hunter, in the mod list.

If the game was running, restart it.

## Behaviour

For example, with the default threshold of 6 in-game hours, a prey expected to be downed in 5 hours is left. A prey expected to be downed in 10 hours is still hunted.

### How a hunt goes

1. During a hunt, the mod estimates how long the prey has before blood loss downs it, from its current blood loss and bleed rate.
2. Once this time is below the threshold, the hunter stops the hunt and moves on to another prey or to other work.
3. No hunter hunts this prey while its time stays below the threshold. If its bleeding slows down and the time rises above the threshold, it can be hunted again.
4. Once the prey is downed, a hunter comes back to kill it, as in the vanilla game. This can happen earlier than estimated, because of pain or other injuries.

The prey keeps its hunting designation until it dies, so its corpse is not forbidden and haulers bring it back.

With [Allow Tool](https://steamcommunity.com/sharedfiles/filedetails/?id=761421485), the corpses of animals are also marked to be hauled urgently, so they are less likely to rot where they died. By default, this applies to every animal that dies on the map, whatever the cause. A setting can exclude the animals of the colony, keep only the prey designated for hunting, or turn this off. A downed animal is not hauled until it dies.

When the player right-clicks a prey that is left, with a hunter selected, prioritizing its hunt is unavailable. The reason says in about how long the prey is expected to be downed, or to die if the settings only count death.

### Settings

They are in Options > Mod options > Smart Hunter.

| Setting | Default | Effect |
|---|---|---|
| Leave a prey that is bleeding out | On | When off, hunters hunt every prey as in the vanilla game, and the next two settings are hidden. |
| Threshold | 6 in-game hours | A prey is left when its estimated time is below this value. A higher value makes hunters stop earlier. |
| Take into account when the prey is downed | On | When off, the time is estimated until the prey dies from blood loss instead, so hunters shoot longer. |
| Haul urgently, when they die | All animals | Only shown with Allow Tool. The other choices are all animals except those of the colony, only prey designated for hunting, and none, which turns this feature off. |

A button restores the default settings.

### Special cases

- **Downed prey**: always hunted and killed, whatever its estimated time.
- **Minor bleeding**: too weak for blood loss to grow, so the prey is never expected to be downed. It is hunted as in the vanilla game.
- **Hostile prey**, such as an animal that turned on the hunter after being wounded: never left. The hunter keeps shooting it until it comes close enough for the hunter's hostility response to make them flee.
- **Hunter without a ranged weapon**, such as a melee hunter with Combat Extended: hunts as in the vanilla game, since no ammunition is used.
- **Burst**: when the hunter stops, the aimed shot is cancelled, but a burst already being fired is not interrupted. Some ammunition can therefore still be wasted.
- **Creature that never loses consciousness**: blood loss never downs it, so it is hunted until it dies, as in the vanilla game. This has not been tested in game: only another mod could add such a creature that can be hunted.
- **Game update**: when the game starts, a warning is written in the log if a value of the game that the estimate relies on seems to have changed. The mod keeps working, but its estimates may be wrong.

## Known issues

- A prey that is left can leave the map before it is downed. It is then lost, as in the vanilla game when a wounded animal escapes. A lower threshold makes this less likely, because hunters shoot longer.
- With Allow Tool, a corpse to haul urgently is also allowed, even far from the colony: colonists can go and get it in a dangerous place, during a raid or an infestation for example. Choosing only prey designated for hunting avoids most of these trips.
- With Allow Tool, its alert about missing storage is shown when no storage accepts these corpses.

## Ideas for later

- Hunt the prey again if it comes too close to the edge of the map, so it cannot escape.
- Exceptions per species or danger level.

## Use of AI

This mod was written with the help of an AI assistant. The code has been reviewed by its author, and is checked by automated tests and by [tests in game](Docs/test-results.md). The mod contains no AI-generated art.

## License

[MIT](LICENSE)
