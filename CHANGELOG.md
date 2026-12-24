# Changelog

What changes for players in each version. [CONTRIBUTING.md](CONTRIBUTING.md) says how to write it.

## 1.3.1

### Changed

- Nothing changes in the game: this version only improves the tools used to test the mod.

## 1.3.0

### Changed

- With Allow Tool, you now choose the animals whose corpses are hauled urgently with a checkbox for each group: prey designated for hunting, other wild animals, animals of the colony, insectoids, and animals of other factions. If you had changed this setting, your choice is kept.
- The corpses of insectoids are no longer hauled urgently by default, so that colonists do not go and get them in an infestation. If you had kept the default setting, this changes for you too: check "Insectoids" in the settings to haul them urgently again. An insectoid designated for hunting still counts as a prey.

## 1.2.1

### Changed

- In the right-click menu, "Hunt anyway" is now called "Force hunt". When you hover over it, a tooltip explains why hunters leave this prey.

## 1.2.0

### Added

- You can now order the hunt of a prey that hunters leave: right-click it with a hunter selected, and choose "Hunt anyway". The hunter then hunts it until it is dead, even if it is bleeding out. The menu still says in about how long the prey will be downed or die.

### Fixed

- Creatures that bleed but never die from it, such as dryads, are now hunted as in the vanilla game. Before, hunters could leave them for days, waiting for a death that never came.
- The right-click menu no longer says that a prey will be downed or die "in about 0 hours": under one hour, it says "in less than 1 hour".

## 1.1.2

### Fixed

- The description of the mod, in the mod list, now mentions the setting "Let a downed prey die from blood loss".
- The explanations of the two settings about leaving a prey that is bleeding out now say that hunters do not come back to kill it if you let it die.

## 1.1.1

### Changed

- Nothing changes in the game: this version only improves the tools used to test the mod.

## 1.1.0

### Added

- A new setting, "Let a downed prey die from blood loss", off by default. When it is on, hunters no longer come to kill a downed prey that is bleeding enough to die by itself.

## 1.0.1

### Changed

- The link of the mod, in the mod list, now opens its Steam Workshop page instead of GitHub. Nothing changes in the game.

## 1.0.0

First stable version. Hunting and hauling work as in 0.4.5, and your saves and settings are kept.

### Changed

- The mod has a new preview image in the mod list.

## 0.4.5

### Changed

- Nothing changes in the game: this version only improves the tools used to test the mod.

## 0.4.4

### Added

- The mod's settings now show its version, under its name.

## 0.4.3

### Changed

- Nothing changes in the game: this version only improves the tools used to test the mod.

## 0.4.2

### Changed

- Nothing changes in the game: this version only improves the tools used to test the mod.

## 0.4.1

### Changed

- Nothing changes in the game: this version only improves the tools used to test the mod.

## 0.4.0

### Changed

- The mod is now called Smart Hunter instead of Patient Hunter, because it no longer only deals with bleeding prey. The game sees it as a new mod: delete the `PatientHunter` folder, then enable Smart Hunter in the mod list. Your settings go back to their default values. When you load a save made with Patient Hunter, the game warns that this mod is missing: you can load the save anyway.

### Added

- A setting to turn off leaving a prey that is bleeding out: hunters then hunt as in the vanilla game. It is on by default, so hunting does not change unless you turn it off.
- With the Allow Tool mod, the corpses of animals are marked to be hauled urgently, so they are less likely to rot where they died. This also allows the corpses that the game forbids, outside the home area for example.
- With Allow Tool, a setting to choose which animals: all of them (the default), all except those of the colony, only prey designated for hunting, or none. Without Allow Tool, this setting is greyed out, and a message says why.

## 0.3.2

### Changed

- Nothing changes in the game: this version only improves the tools used to test the mod.

## 0.3.1

### Added

- A button to restore the default settings.

### Changed

- Creatures that never lose consciousness, which only other mods can add, are now hunted until they die, as in the vanilla game.

## 0.3.0

### Added

- A setting to choose whether hunters take into account when the prey is downed, or only when it dies. It is on by default, so hunting does not change unless you turn it off.

### Changed

- When you right-click a prey that is bleeding out, the game now says in about how long it will be downed, instead of only "bleeding out". The Health tab shows the time until death, which is much longer.
- The texts now say "downed", as the game does, instead of "collapse".

## 0.2.2

### Changed

- Nothing changes in the game: this version only improves the tools used to test the mod.

## 0.2.1

### Changed

- Nothing changes in the game: this version only improves the tools used to test the mod.

## 0.2.0

### Added

- French translation.
- A warning in the log if an update of RimWorld may have made the mod's estimates wrong.

### Changed

- The setting now says that its hours are in-game hours.

### Fixed

- If a part of the mod cannot start, after an update of RimWorld for example, hunting now works as in the vanilla game. Before, hunters could stop and restart the same hunt again and again.

## 0.1.0

First version, for testing.

- Hunters stop shooting a prey once it is expected to collapse from blood loss, and come back to finish it when it is downed.
- A setting chooses how long before the expected collapse hunters stop, 6 in-game hours by default.
- Works with Combat Extended and Yayo's Combat 3.
