# Contributing

## Requirements

- RimWorld 1.7, to test the mod and to read the game's code. Building does not need the game.
- The .NET 10 SDK. On macOS with Homebrew:

  ```sh
  brew install dotnet@10
  export DOTNET_ROOT=/opt/homebrew/opt/dotnet@10/libexec
  ```

## Build

```sh
dotnet build SmartHunter.slnx -c Release
```

The mod's assembly is written to `1.7/Assemblies/SmartHunter.dll`, which is not committed.

- Warnings fail the build of the mod: fix them rather than hiding them.
- The game's assemblies come from the `Krafs.Rimworld.Ref` package, which holds signatures only, so no game file is needed or committed.
- Harmony comes from the `Lib.Harmony` package with its runtime assets excluded: in game, the Harmony mod provides it.
- The version comes from `modVersion` in `About/About.xml`: the build stamps it as the assembly's file and product versions. The assembly version stays `1.0.0.0`, so that mods referencing this one keep loading after an update.
- Package versions are pinned, transitive ones included, in each project's `packages.lock.json`; CI fails if the lock file is out of date. Bump them on purpose, run `dotnet restore` to update the lock file, and commit it. Keep `Lib.Harmony` in line with the `0Harmony` version the Harmony mod ships for the targeted RimWorld version.

## Unit tests

```sh
dotnet test --solution SmartHunter.slnx
```

The hunting logic lives in `Source/SmartHunter/Logic/`, which uses no game type: it works on plain values and on the `IHuntSituation` interface. The test project, `Source/SmartHunter.Tests/`, compiles these files directly, so the tests never load the game's assemblies and run in CI. The rest of the mod connects this logic to the game (see `HuntingRules.cs`) and can only be tested in game.

`TranslationTests.cs` reads the mod's sources and `Languages/`: it checks that every text used by the code exists, and that every language has the same texts with the same parameters.

Keep any code that does not need the game in `Logic/`, with its tests. `global.json` makes `dotnet test` use Microsoft.Testing.Platform, which xUnit v3 relies on.

## Testing in game

Local mods go in the `Mods` folder of the game's install folder. On macOS with Steam, that is inside the app bundle: `~/Library/Application Support/Steam/steamapps/common/RimWorld/RimWorld.app/Mods`. Link the repository there, so each build is picked up on the next game start:

```sh
mkdir -p "$HOME/Library/Application Support/Steam/steamapps/common/RimWorld/RimWorld.app/Mods"
ln -s "$PWD" "$HOME/Library/Application Support/Steam/steamapps/common/RimWorld/RimWorld.app/Mods/SmartHunter"
```

Enable Harmony, Smart Hunter, and Combat Extended or Yayo's Combat 3 in the mod list. With Yayo's Combat 3, turn its ammunition setting on. Test with each of the two, since they hunt with different job drivers.

In development mode, the mod's settings window (Options > Mod options > Smart Hunter) has an "Open the test tools" button. It only works in a game with a map; elsewhere it is greyed out. The test tools change the current game, so a warning asks for confirmation the first time their window opens, and again after a save is loaded.

The window has a button for each test, which sets up its situation and shows the expected result. Other buttons reset everything, or spawn a peaceful or a hostile prey at the next clicked cell. The tests to run in game, before a release and after an update of the game or of these mods, are listed in [Docs/manual-tests.md](Docs/manual-tests.md).

## Reading the game's code

The game's code is needed to know what a patch changes. Decompile only the types you need, outside the repository, and never commit the result.

1. Install the decompiler: `dotnet tool install -g ilspycmd`. It needs `DOTNET_ROOT` set as above, and `~/.dotnet/tools` in your `PATH`.
2. Find `Assembly-CSharp.dll`. On macOS with Steam:
   `~/Library/Application Support/Steam/steamapps/common/RimWorld/RimWorld.app/Contents/MacOS/Assembly-CSharp.dll`.
   On other platforms, look for it in the game's folder.
3. Decompile one type: `ilspycmd -t RimWorld.JobDriver_Hunt <path to Assembly-CSharp.dll>`.

Combat Extended and Yayo's Combat 3 publish their sources:

- Combat Extended: https://github.com/CombatExtended-Continued/CombatExtended (branch `Development`).
- Yayo's Combat 3: https://github.com/emipa606/YayosCombat3.

What has been learnt from these sources is written in [Docs/game-internals.md](Docs/game-internals.md).

## Changelog

[CHANGELOG.md](CHANGELOG.md) tells players what changes in each version. The section of a version is also its release notes on GitHub.

- Only write what players can notice: new features, changes and fixes. Leave out documentation, tests, refactoring, the build and the test tools.
- Say what changes in the game, in simple words, without names from the code.
- Use one section per version, `## 1.2.3`, the newest first, with its entries under `### Added`, `### Changed`, `### Fixed` or `### Removed`.
- Say clearly when players have to do something, or lose something such as their settings.

## Release

Releases are built by GitHub Actions (`.github/workflows/release.yml`) when a version tag is pushed.

1. Run the tests of [Docs/manual-tests.md](Docs/manual-tests.md). Write their results in [Docs/test-results.md](Docs/test-results.md).
2. Check that `CHANGELOG.md` has a complete section for the new version, and that the description in `About/About.xml` matches the features in `README.md`.
3. Set the new version in `modVersion` in `About/About.xml`, and commit it.
4. Tag that commit with the same version, as an annotated tag, and push it with the branch:

   ```sh
   git tag -a v1.2.3 -m "v1.2.3"
   git push --follow-tags
   ```

`--follow-tags` only pushes annotated tags that point to the pushed commits, so local lightweight tags stay local. GitHub does not trigger workflows when more than three tags are pushed at once.

The workflow fails if the tag does not match `modVersion`, or if `CHANGELOG.md` has no section for that version. Otherwise it builds the mod, packages `About/`, `Languages/`, `LICENSE` and `1.7/Assemblies/SmartHunter.dll` into `SmartHunter-1.2.3.zip`, and creates the GitHub release with that section as its notes. Versions 0.x are published as pre-releases.

The Steam Workshop upload is manual:

1. Remove the development link from the game's `Mods` folder, so that the game does not see two mods with the same package id.
2. Unzip the release into the `Mods` folder, turn on development mode, and upload it from the mod list. Use the entry of this version in [Docs/workshop-changelog.txt](Docs/workshop-changelog.txt) as the change notes. Not every version is uploaded: write this entry first, with everything in `CHANGELOG.md` that players can notice since the last upload, and commit it.
3. If the features, compatibility or known issues in `README.md` changed, update [Docs/workshop-description.txt](Docs/workshop-description.txt), which uses Steam's formatting tags, and commit it. After the first upload, and whenever this file changes, paste it as the description of the Workshop page.
4. The first upload creates `About/PublishedFileId.txt` in the unzipped copy. Copy it into the repository and commit it, so later uploads update the same Workshop item.
5. Remove the unzipped copy and put the development link back.

## Commits

Commits follow [Conventional Commits](https://www.conventionalcommits.org/): `type(scope): message`, one intention per commit, no body.
