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
| minimum blood loss to collapse | The lowest blood loss that makes a creature collapse on its own. | collapse severity |
| bleed rate | How fast blood loss grows, in blood loss gained per in-game day. | |
| stage | A range of blood loss with its own effects, such as a consciousness cap. It is known by the blood loss it starts at. | |
| consciousness cap | The highest consciousness that a stage allows. | consciousness max |

"Severity" is only used for other hediffs, such as injuries.

## State of a creature

| Word | Meaning | Do not use |
|---|---|---|
| creature | Any living thing in the game, hunted or not. | |
| prey | The creature being hunted, or designated for hunting. | target |
| collapse | The event: the creature becomes downed. | go down, pass out |
| downed | The state after a collapse: alive, but unable to stand. | collapsed, for the state |
| lose consciousness | Fall below the consciousness needed to stay awake. It is one of the causes of a collapse. | |
| bleeding out | Expected to collapse from blood loss within the threshold. | dying |
| minor bleeding | Bleeding too weak for blood loss to grow, so the creature never collapses from it. | bleeding slowly |
| gone | Missing, despawned or dead: there is nothing left to hunt. | |
| hostile | Treated by the game as an enemy of the hunter. | aggressive |
| peaceful | Said of a prey that never turns manhunter when hurt. | |

## Hunting

| Word | Meaning | Do not use |
|---|---|---|
| hunter | The colonist who hunts. | |
| threshold | The setting: a prey expected to collapse in less time than this is left. | limit, for this setting |
| leave (to bleed out) | Stop hunting a prey that is bleeding out, or not start. | abandon, skip |
| hunting designation | The player's order to hunt a creature. | hunting mark |

## Time and versions

| Word | Meaning | Do not use |
|---|---|---|
| tick | The game's unit of time. Names of values in ticks contain `Ticks`. | |
| never | Said of an event that is not expected to happen, such as the collapse of a prey with minor bleeding. | |
| vanilla | RimWorld without mods: "the vanilla game", or "vanilla" before a noun, as in "the vanilla hunt driver". | base game |
