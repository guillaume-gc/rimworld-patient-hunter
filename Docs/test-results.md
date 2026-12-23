# Test results

The results of the [manual tests](manual-tests.md), for each version, the newest first. Fill in the section of a version before its release.

| Result | Meaning |
|---|---|
| ✅ | Passed. |
| ❌ | Failed, followed by what went wrong. |
| not run | Not tested. |
| n/a | Does not apply to this column. |

The vanilla game shares a column with Yayo's Combat 3, and is not tested separately. Yayo's Combat 3 keeps the vanilla hunt driver, and only adds its ammunition on top, so a test passed with it also covers the code that the vanilla game runs. Combat Extended replaces the hunt driver with its own: it needs its own results. [game-internals.md](game-internals.md) describes both.

All maintained versions should be tested here, for now it is only the latest version of the mod.

## Latest

Tested with Patient Hunter 0.3.0, RimWorld 1.7.5041 and Yayo's Combat 3 1.7.1. Not tested with Combat Extended yet.

| Test | Vanilla and Yayo's Combat 3 | Combat Extended |
|---|---|---|
| 1. Left when bleeding out | ✅| not run |
| 2. Not hunted until downed | ✅| not run |
| 3. Hunted again when bleeding slows | ✅ | not run |
| 4. Hunted with minor bleeding | ✅ | not run |
| 5. Hunted when downed | not run | not run |
| 6. Hostile prey still shot | ✅| not run |
| 7. Melee hunting | n/a | not run |
| 8. Stop during a burst | not run | not run |
| 9. Threshold | ✅| not run |
| 10. Loading a save | ✅| not run |
| 11. Out of ammunition | ✅| not run |
| 12. Only death counts | ✅| not run |
