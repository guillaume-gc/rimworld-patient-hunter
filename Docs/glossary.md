# Glossary

The words this project uses, in code, comments, docs and UI text. Each concept has one word, and each word has one meaning. Add a word here when a new concept needs one.

This file only says what the words mean. Values and logic around those words are described in [game-internals.md](game-internals.md).

Names that belong to the game, such as `Severity`, `lethalSeverity` or `setMax`, stay as they are where the code reads them. Convert them to the words below as soon as they enter the mod's own code.

## Blood loss

| Word | Meaning | Do not use |
|---|---|---|
| blood loss | How much blood a creature has lost so far, from 0 (none) to the lethal blood loss. It is the severity of the game's `BloodLoss` hediff. | severity |
| current blood loss | The blood loss of a creature now. | |
| target blood loss | The blood loss whose time of arrival is being estimated. | |
| lethal blood loss | The blood loss at which a creature dies. | lethal severity |
| minimum blood loss to down | The lowest blood loss that downs a creature on its own. | down severity |
| bleed rate | How fast blood loss grows, in blood loss gained per in-game day. | |
| stage | A range of blood loss with its own effects, such as a consciousness cap. It is known by the blood loss it starts at. | |
| consciousness cap | The highest consciousness that a stage allows. | consciousness max |

"Severity" is only used for other hediffs, such as injuries.

## State of a creature

| Word | Meaning | Do not use |
|---|---|---|
| creature | Any living thing in the game, hunted or not. | |
| prey | The creature being hunted, or designated for hunting. | target |
| downed | Alive, but unable to stand. This is the game's word. A creature "is downed" when it enters this state, and something "downs" it. | collapse, go down, pass out |
| lose consciousness | Fall below the consciousness needed to stay awake. It is one of the ways to be downed. | |
| time left | The time until blood loss is expected to down a prey, or to kill it if the setting only counts death. | |
| bleeding out | Said of a prey whose time left is under the threshold. | dying |
| minor bleeding | Bleeding too weak for blood loss to grow, so the creature is never downed by it. | bleeding slowly |
| gone | Missing, despawned or dead: there is nothing left to hunt. | |
| hostile | Treated by the game as an enemy of the hunter. | aggressive |
| peaceful | Said of a prey that never turns manhunter when hurt. | |
| dangerous | Said of a prey that can turn manhunter when hurt, but is not hostile yet. | |
| neutralized | Said of a prey of a dangerous kind that the test tools keep from moving and from ever turning manhunter. | |

## Hunting

| Word | Meaning | Do not use |
|---|---|---|
| hunter | The colonist who hunts. | |
| threshold | The setting: a prey whose time left is under it is left. | limit, for this setting |
| leave (to bleed out) | Stop hunting a prey that is bleeding out, or not start. | abandon, skip |
| force a hunt | Order the hunt of a prey that is left. This forced hunt goes on until the prey is dead. | hunt anyway |
| prioritize a hunt | Order the hunt of a prey that is not left, with the game's own option. The hunter still stops once the prey is left. | |
| leave a downed prey | Not kill a downed prey, because blood loss is expected to kill it. In UI text: "let a downed prey die". The threshold does not apply. | |
| hunting designation | The player's order to hunt a creature. | hunting mark |
| haul urgently | Haul before other work. This is Allow Tool's word: a corpse is "marked to be hauled urgently" when it has Allow Tool's designation. | priority hauling |

## Groups of animals

The groups of the setting for hauling urgently. A creature belongs to the first one that matches, in this order.

| Word | Meaning | Do not use |
|---|---|---|
| prey designated for hunting | A creature with a hunting designation, even an insectoid or a wild man. | |
| animal of the colony | An animal that belongs to the player's faction, even an insectoid. | base animal, tame animal |
| insectoid | An animal whose flesh is that of the game's insectoids, from a hive or wild. | insect, bug |
| animal of another faction | An animal that belongs to a faction other than the player's, such as visitors or raiders. | |
| wild animal | An animal without a faction. In the settings, "other wild animals" are those in none of the groups above. | |

## Time and versions

| Word | Meaning | Do not use |
|---|---|---|
| tick | The game's unit of time. Names of values in ticks contain `Ticks`. | |
| never | Said of an event that is not expected to happen, such as blood loss downing a prey with minor bleeding. | |
| vanilla | RimWorld without mods: "the vanilla game", or "vanilla" before a noun, as in "the vanilla hunt driver". | base game |
