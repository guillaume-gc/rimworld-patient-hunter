# CLAUDE.md

Smart Hunter is a RimWorld mod that makes hunting smarter, with features that can each be turned off: leaving a prey that is bleeding out, and hauling corpses urgently. Its expected behaviour is described in `README.md`.

## Rules

- Only implement what the "Behaviour" section of `README.md` describes. Items under "Ideas for later" are not in scope until the user moves them.
- No game files, decompiled game code or other mods' assets are committed to this repository.
- Before changing or adding a Harmony patch, read `Docs/game-internals.md`. After an update of RimWorld, Combat Extended or Yayo's Combat 3, check the facts you rely on against the current code before using them, and update that file when something changed or when you learn something new.

## Performance and reliability

These two always come first. When another convention conflicts with them, they win, and a comment says why.

- Know how often the code runs. Conditions added to a job are checked every tick for every hunter, and `HasJobOnThing` runs for creatures with a hunting designation each time a hunter looks for work: treat both as hot paths.
- In a hot path, do not allocate memory: no LINQ, no boxing, no string building, no closure created on each call. Check the cheapest conditions first, and return as soon as the answer is known.
- Compute once, at startup, what does not change during a game, such as values read from defs.
- Read values from the game rather than copying them. When a value has to be copied, add it to `GameValueCheck`, which warns at startup if the game changes it.
- An error in a patch can break hunting for the whole colony. Handle what the game or another mod can leave missing (a despawned prey, a hunter without equipment, a def without stages), and fall back to the vanilla behaviour.
- Do not hide errors with an empty or catch-all `catch`: handle the case that causes them, so that real problems still reach the log. A `catch` that cleans up and rethrows is fine.
- Prefer a Harmony postfix to a prefix that skips the original method or to a transpiler, to stay compatible with other mods and with game updates.
- Cover each rule and edge case of `Logic/` with a unit test, and check changes to patches in game with `Docs/manual-tests.md`.
- Test that a feature works, and also that it does not break what already existed. For each setting, the unit tests or the manual tests also cover the same situation with the setting off, and the cases that the feature must leave unchanged. A new manual test also gets its button in the test tools.
- Only test what this mod decides, not the logic of another mod, even where this mod follows it. For example, test whose corpses the setting marks to be hauled urgently, but not which corpses Allow Tool accepts, such as one already stored, in a place not discovered yet, or forbidden.

## Conventions

- Code, comments, docs and commits are in English.
- Use the words defined in `Docs/glossary.md`, in code, comments, docs and UI text: one word per concept, and one concept per word. When a new concept needs a word, add it there.
- Apply every change to the texts of `Languages/` to both English and French, in the same commit: a text that is added, reworded or removed in one is also added, reworded or removed in the other.
- Keep `README.md` to what players need to know: what the mod does, its rules and special cases, and what each setting changes. Leave out minor details of any part of the mod, such as the version shown in the settings, or a button that is greyed out: when they need checking in game, they belong in `Docs/manual-tests.md`.
- Split calculations that combine several concepts into explaining variables: one step per line, each result named after what it means, with its unit when it has one (`bloodLossLeft`, then `daysLeft`).
- Commits follow [Conventional Commits](https://www.conventionalcommits.org/): `type(scope): message`, one intention per commit, no body.
- Versions follow [Semantic Versioning](https://semver.org/): major when an update breaks something for existing players, such as their saves or settings; minor for new features; patch for fixes only. While the version is 0.x, a breaking change only raises the minor version.
- Never add a `Co-Authored-By` trailer or any other Claude attribution to commit messages or pull request descriptions.
- Only commit when the user asks.

## Development

@CONTRIBUTING.md
