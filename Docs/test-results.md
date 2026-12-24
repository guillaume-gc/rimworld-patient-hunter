# Test results

The results of the [manual tests](manual-tests.md), for each maintained version of the mod. For now, only the latest version is maintained.

Update the results before each release.

| Result | Meaning |
|---|---|
| ✅ | Passed. |
| ❌ | Failed, followed by what went wrong. |
| not run | Not tested. |
| n/a | Does not apply to this column. |

The vanilla game shares a column with Yayo's Combat 3, and is not tested separately. Yayo's Combat 3 keeps the vanilla hunt driver, and only adds its ammunition on top, so a test passed with it also covers the code that the vanilla game runs. Combat Extended replaces the hunt driver with its own: it needs its own results. [game-internals.md](game-internals.md) describes both.

## Latest major

Tested with RimWorld 1.7.5041, Yayo's Combat 3 1.7.1 and Combat Extended.

| Test | Vanilla and Yayo's Combat 3 | Combat Extended |
|---|---|---|
| 1. Left when bleeding out | ✅ | ✅ |
| 2. Not hunted until downed | ✅ | ✅ |
| 3. Hunted again when bleeding slows | ✅ | ✅ |
| 4. Hunted with minor bleeding | ✅ | ✅ |
| 5. Hunted when downed | ✅ | ✅ |
| 6. Hostile prey still shot | ✅ | ✅ |
| 7. Melee hunting | n/a | ✅ |
| 8. Threshold | ✅ | ✅ |
| 9. Loading a save | ✅ | ✅ |
| 10. Out of ammunition | ✅ | ✅ |
| 11. Only death counts | ✅ | ✅ |
| 12. Prey hauled urgently | not run | not run |
| 13. Bleeding prey not left | ✅ | ✅ |
| 14. Prey not hauled urgently | not run | not run |
| 15. Wild animal hauled urgently | not run | not run |
| 16. Colony animal hauled urgently | not run | not run |
| 17. No urgent hauling without Allow Tool | not run | not run |
| 18. Downed prey left to die | ✅ | ✅ |
| 19. Downed prey not bleeding | ✅ | ✅ |
| 20. Downed prey not left to die | ✅ | ✅ |
| 21. Prey downed during the hunt | ✅ | ✅ |
| 22. Force hunt | ✅ | ✅ |
| 23. Force hunt a downed prey | ✅ | ✅ |
| 24. Prey without blood loss | ✅ | ✅ |
| 25. Insectoid hauled urgently | not run | not run |
| 26. Other faction: hauled urgently | not run | not run |
| 27. Prioritized hunt stops | not run | not run |
| 28. Force hunt, then downed | not run | not run |
