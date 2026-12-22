# CLAUDE.md

Patient Hunter is a RimWorld mod that saves ammunition when hunting. Its expected behaviour is described in `README.md`.

## Rules

- Only implement what the "Behaviour" section of `README.md` describes. Items under "Ideas for later" are not in scope until the user moves them.
- No game files, decompiled game code or other mods' assets are committed to this repository.
- Before changing or adding a Harmony patch, read `docs/game-internals.md`. After an update of RimWorld, Combat Extended or Yayo's Combat 3, check the facts you rely on against the current code before using them, and update that file when something changed or when you learn something new.

## Conventions

- Code, comments, docs and commits are in English.
- Use the words defined in `docs/glossary.md`, in code, comments, docs and UI text: one word per concept, and one concept per word. When a new concept needs a word, add it there.
- Split calculations that combine several concepts into explaining variables: one step per line, each result named after what it means, with its unit when it has one (`bloodLossLeft`, then `daysLeft`).
- Commits follow [Conventional Commits](https://www.conventionalcommits.org/): `type(scope): message`, one intention per commit, no body.
- Never add a `Co-Authored-By` trailer or any other Claude attribution to commit messages or pull request descriptions.
- Only commit when the user asks.

## Development

@CONTRIBUTING.md
