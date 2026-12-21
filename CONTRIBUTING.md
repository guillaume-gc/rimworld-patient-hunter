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
dotnet build PatientHunter.slnx -c Release
```

The mod's assembly is written to `1.7/Assemblies/PatientHunter.dll`, which is not committed.

- The game's assemblies come from the `Krafs.Rimworld.Ref` package, which holds signatures only, so no game file is needed or committed.
- Harmony comes from the `Lib.Harmony` package with its runtime assets excluded: in game, the Harmony mod provides it.
- The version comes from `modVersion` in `About/About.xml`: the build stamps it as the assembly's file and product versions. The assembly version stays `1.0.0.0`, so that mods referencing this one keep loading after an update.
- Package versions are pinned. Bump them on purpose, and keep `Lib.Harmony` in line with the `0Harmony` version the Harmony mod ships for the targeted RimWorld version.

## Testing in game

Local mods go in the `Mods` folder of the game's install folder. On macOS with Steam, that is inside the app bundle: `~/Library/Application Support/Steam/steamapps/common/RimWorld/RimWorld.app/Mods`. Link the repository there, so each build is picked up on the next game start:

```sh
mkdir -p "$HOME/Library/Application Support/Steam/steamapps/common/RimWorld/RimWorld.app/Mods"
ln -s "$PWD" "$HOME/Library/Application Support/Steam/steamapps/common/RimWorld/RimWorld.app/Mods/PatientHunter"
```

Enable Harmony, Patient Hunter, and Combat Extended or Yayo's Combat 3 in the mod list. Test with each of the two, since they hunt with different job drivers.

## Reading the game's code

The game's code is needed to know what a patch changes. Decompile only the types you need, outside the repository, and never commit the result.

1. Install the decompiler: `dotnet tool install -g ilspycmd`.
2. Find `Assembly-CSharp.dll`. On macOS with Steam:
   `~/Library/Application Support/Steam/steamapps/common/RimWorld/RimWorld.app/Contents/MacOS/Assembly-CSharp.dll`.
   On other platforms, look for it in the game's folder.
3. Decompile one type: `ilspycmd -t RimWorld.JobDriver_Hunt <path to Assembly-CSharp.dll>`.

Combat Extended and Yayo's Combat 3 publish their sources:

- Combat Extended: https://github.com/CombatExtended-Continued/CombatExtended (branch `Development`).
- Yayo's Combat 3: https://github.com/emipa606/YayosCombat3.

What has been learnt from these sources is written in [docs/game-internals.md](docs/game-internals.md).

## Release

Releases are built by GitHub Actions (`.github/workflows/release.yml`) when a version tag is pushed.

1. Set the new version in `modVersion` in `About/About.xml`, and commit it.
2. Tag that commit with the same version, as an annotated tag, and push it with the branch:

   ```sh
   git tag -a v1.2.3 -m "v1.2.3"
   git push --follow-tags
   ```

`--follow-tags` only pushes annotated tags that point to the pushed commits, so local lightweight tags stay local. GitHub does not trigger workflows when more than three tags are pushed at once.

The workflow fails if the tag does not match `modVersion`. Otherwise it builds the mod, packages `About/`, `Languages/`, `LICENSE` and `1.7/Assemblies/PatientHunter.dll` into `PatientHunter-1.2.3.zip`, and creates the GitHub release with notes generated from the commits.

The Steam Workshop upload is manual: unzip the release into the game's `Mods` folder, turn on development mode, and upload it from the mod list. The first upload creates `About/PublishedFileId.txt`: commit it, so later uploads update the same Workshop item.

## Commits

Commits follow [Conventional Commits](https://www.conventionalcommits.org/): `type(scope): message`, one intention per commit, no body.
