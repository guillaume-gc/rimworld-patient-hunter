# RimWorld Smart Hunter

Makes hunting in RimWorld smarter. Each feature can be turned off in the settings.

- **Leave a prey that is bleeding out.** In the vanilla game, a hunter keeps shooting a prey until it is downed or dead, even when its wounds are already enough to down it. With this mod, hunters stop shooting a prey once it is losing enough blood to be downed soon, and move on to another prey or to other work. This saves time, and ammunition with a mod such as Combat Extended or Yayo's Combat 3.
- **Let a downed prey die from blood loss.** Off by default. Hunters do not come back to kill a downed prey when its wounds are enough to kill it.
- **Haul corpses urgently.** With the [Allow Tool](https://steamcommunity.com/sharedfiles/filedetails/?id=761421485) mod, the corpses of animals are hauled before other work, so they are less likely to rot where they died. This is more useful with this mod, since more animals die from bleeding, without a hunter to pick them up.

## Compatibility

Smart Hunter targets RimWorld 1.7. It is designed to work with vanilla combat, Combat Extended and Yayo's Combat 3.

It has also been used with about a hundred other mods, without any problem found. No incompatible mod is known for now.

[Allow Tool](https://steamcommunity.com/sharedfiles/filedetails/?id=761421485) is optional but recommended: with it, the corpses of animals are hauled urgently. The original mod does not declare support for RimWorld 1.7 yet, but there are unofficial versions for 1.7, such as [Allow Tool (1.7 Unofficial)](https://steamcommunity.com/sharedfiles/filedetails/?id=3858930592). Use only one of them.

- Smart Hunter works the same way with the original and with this unofficial version. However, the original may have problems of its own on RimWorld 1.7, so the unofficial version is the safer choice.
- Allow Tool can be placed before or after Smart Hunter in the mod list.

These mods have not been tested with Smart Hunter, and could cause problems:

| Mod | Possible problem |
|---|---|
| [Automatic Hunting](https://steamcommunity.com/sharedfiles/filedetails/?id=3340648302) | It gives hunts to colonists by itself: a hunter could start hunting a prey that is left again and again. |
| [Hunting Squad](https://steamcommunity.com/sharedfiles/filedetails/?id=1771088625) | The same, since it also automates hunting. |
| [Just A Flesh Wound](https://steamcommunity.com/sharedfiles/filedetails/?id=2260055393) | It changes how wounds bleed over time: the estimated time could be less accurate. |
| [More Injuries](https://steamcommunity.com/sharedfiles/filedetails/?id=3348840185) | It adds a shock caused by blood loss: a prey could be downed earlier than estimated. |

## Installation

1. Install [Harmony](https://github.com/pardeike/HarmonyRimWorld), and optionally a version of Allow Tool (see [Compatibility](#compatibility)).
2. Download the zip from the [releases](https://github.com/guillaume-gc/rimworld-smart-hunter/releases), and unzip it.
3. Copy the `SmartHunter` folder into the game's `Mods` folder. To update the mod, delete the old folder first.
4. Enable Harmony, then Smart Hunter, in the mod list. If you use Allow Tool, enable it too, with the mods it requires.

If the game was running, restart it.

## Behaviour

### Leave a prey that is bleeding out

For example, with the default threshold of 6 in-game hours, a prey expected to be downed in 5 hours is left. A prey expected to be downed in 10 hours is still hunted.

#### How a hunt goes

1. During a hunt, the mod estimates how long the prey has before blood loss downs it, from its current blood loss and bleed rate.
2. Once this time is below the threshold, the hunter stops the hunt and moves on to another prey or to other work.
3. No hunter hunts this prey while its time stays below the threshold. If its bleeding slows down and the time rises above the threshold, it can be hunted again.
4. Once the prey is downed, a hunter comes back to kill it, as in the vanilla game, unless the setting to [let it die](#let-a-downed-prey-die-from-blood-loss) is on. This can happen earlier than estimated, because of pain or other injuries.

The prey keeps its hunting designation until it dies, so its corpse is not forbidden and haulers bring it back.

#### Force hunt

When the player right-clicks a prey that is left, with a hunter selected, the menu offers to force its hunt, and says in about how long it will be downed or die. This hunt does not stop because the prey is bleeding out: the hunter shoots the prey until it is downed, then kills it.

A hunt that the player prioritizes before the prey is left is a normal hunt: the hunter still stops once the prey is bleeding out.

#### Special cases

- **Downed prey**: hunted and killed, whatever its estimated time, unless the setting to [let it die](#let-a-downed-prey-die-from-blood-loss) is on.
- **Minor bleeding**: too weak for blood loss to grow, so the prey is never expected to be downed. It is hunted as in the vanilla game.
- **Prey that blood loss cannot kill**, such as a dryad: it bleeds, but its blood loss never grows. It is hunted as in the vanilla game.
- **Hostile prey**, such as an animal that turned on the hunter after being wounded: never left. The hunter keeps shooting it until it comes close enough for the hunter's hostility response to make them flee.
- **Hunter without a ranged weapon**, such as a melee hunter with Combat Extended: hunts as in the vanilla game, since no ammunition is used.
- **Burst**: when the hunter stops, the aimed shot is cancelled, but a burst already being fired is not interrupted. Some ammunition can therefore still be wasted.

### Let a downed prey die from blood loss

This feature is off by default. It works whether or not hunters leave a prey that is bleeding out.

When it is on, hunters do not kill a downed prey that blood loss is expected to kill, however long this takes: the threshold does not apply. A hunter whose prey is downed during the hunt stops, and moves on to another prey or to other work.

The prey keeps its hunting designation until it dies, so its corpse is not forbidden and haulers bring it back. Until then, the player can still choose to [force its hunt](#force-hunt): the hunter then comes to kill it.

#### Special cases

- **Prey that is not bleeding, only has minor bleeding, or that blood loss cannot kill**, such as a dryad: killed as in the vanilla game, since blood loss would never kill it. This also applies if its bleeding slows down while it is left.
- **Hunter without a ranged weapon**: leaves a downed prey too.

### Haul corpses urgently

This feature needs [Allow Tool](#compatibility). Without it, corpses are hauled as in the vanilla game.

When an animal dies on the map, its corpse is marked to be hauled urgently, so colonists haul it before other work. The corpse is also allowed, even where the game would forbid it, such as outside the home area.

By default, this applies to every animal except insectoids, whatever the cause of its death. In the settings, a checkbox turns this on or off for each of these groups:

- **Prey designated for hunting**, whatever the creature is.
- **Other wild animals**: those not designated for hunting.
- **Animals of the colony**.
- **Insectoids**, such as those of an infestation. Off by default, because colonists would go and get their corpses near the hives.
- **Animals of other factions**, such as visitors or raiders.

With every checkbox off, this feature is off.

#### Special cases

- **Wild man designated for hunting**: counts as a prey designated for hunting.
- **Insectoid of the colony**: counts as an animal of the colony. An insectoid designated for hunting counts as a prey.
- **Corpse already in its best storage, or in a place not discovered yet**: not marked.

### Settings

They are in Options > Mod options > Smart Hunter.

| Setting | Default | Effect |
|---|---|---|
| Leave a prey that is bleeding out | On | When off, hunters shoot every prey until it is downed or dead, as in the vanilla game. |
| Threshold | 6 in-game hours | A prey is left when its estimated time is below this value. A higher value makes hunters stop earlier. |
| Also take into account when the prey is downed | On | When off, the time is estimated until the prey dies from blood loss instead, so hunters shoot longer. |
| Let a downed prey die from blood loss | Off | When on, hunters do not kill a downed prey that blood loss is expected to kill. |
| Haul urgently, when they die | All on, except insectoids | One checkbox for each group of animals whose corpses are hauled urgently: prey designated for hunting, other wild animals, animals of the colony, insectoids, and animals of other factions. |

## Known issues

- A wounded prey can leave the map before it is downed, although this was rare in tests. It is then lost, as in the vanilla game when a wounded animal escapes. A lower threshold makes this less likely, because hunters shoot longer.
- With Allow Tool, a corpse to haul urgently is also allowed, even far from the colony: colonists can go and get it in a dangerous place, during a raid or an infestation for example. Keeping only prey designated for hunting avoids most of these trips. Insectoids are off by default to avoid those to an infestation.
- With Allow Tool, its alert about missing storage is shown when no storage accepts these corpses.

## Ideas for later

- Hunt the prey again if it comes too close to the edge of the map, so it cannot escape.
- Exceptions per species or danger level.

## Use of AI

This mod was written with the help of an AI assistant. The code has been reviewed by its author, and is checked by automated tests and by [tests in game](Docs/test-results.md). The mod contains no AI-generated art.

## License

[MIT](LICENSE)
