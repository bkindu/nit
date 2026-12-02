# MatchMaking parity suite

## Goal

For each case in `App_Data/parity/matchmaking_cases.json`, run **legacy VB6** and **new** `MatchMakingService`, then compare koot-by-koot, totals, manglik flags, and narrative text. Expected: **0 differences**.

## Steps

1. Ensure MySQL `indu_astro.tbl_match_det` is loaded (36 rows).
2. From Visual Studio, run MatchMaking for each pair **or** run the parity console (below) to fill `newActual`.
3. In VB6 NirmlaV2, enter the same birth data and record:
   - 8 koot Normal / Modified
   - TotalNormal / TotalModified
   - Verdict, ManglikMaitri, ManglikBhang
   - Optional: first 20 narrative lines
4. Paste into each case’s `legacyExpected` object:
   ```json
   "legacyExpected": {
     "koots": [ {"n":1,"normal":1,"modified":1}, ... ],
     "totalNormal": 22.5,
     "totalModified": 24,
     "verdict": "Suitable",
     "manglikMaitri": "Suitable",
     "manglikBhang": false,
     "maleManglik": false,
     "femaleManglik": true
   }
   ```
5. Re-run comparison; fix **new** code only until diff count is 0.

## Console runner

```powershell
cd E:\NirmalaAstrology\NirmalaAstrology_Web
# After building the web project, run:
powershell -ExecutionPolicy Bypass -File .\Tools\MatchMakingParity\Run-Parity.ps1
```

Output: `App_Data/parity/matchmaking_parity_report.md` (side-by-side diff table).
