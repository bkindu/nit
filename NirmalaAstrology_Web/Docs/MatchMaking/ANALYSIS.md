# MatchMaking — Legacy flow analysis

## Source of truth

| Item | Path |
|------|------|
| VB6 module | `D:\NirmlaV2 - Copy` → copied to `Docs/legacy_vb6/nMatchMaking.bas`, `mMatching.bas` |
| Access DB | `D:\NirmlaV2 - Copy\Indu.mdb` → `MatchDet` table |
| MySQL target | `indu_astro.tbl_match_det` (`field_01`…`field_36`) |

## Entry / flow (VB6)

1. Birth data for male/female → astronomy → `dPltS_Male/Female`, houses, Hora Sangya (nakshatra, pada, varna, vasya, yoni, gana, nadi, yunja, hansak, varga).
2. `Kundli_Milaan_Detailed` → `Milan_Calc`.
3. `Milan_Calc`:
   - Tara numbers, Bhakoot name from moon-rashi distance
   - Matrix row/col from nak+rasi with `iX`/`iY` bands → `FindGunaString_FrVb6` (`MatchDet`)
   - Parse 8 koot chars → normal/modified scores
   - Parihar rules (Nadi, Bhakoot, Gana, Yoni, Tara, Vasya, Varna) — including known typo branches
   - `Display_1stPage` (koot table)
   - GUNA MATCHING essays
   - Total guna verdict
   - `Manglik_Grammar_N_Cancellation` → optional `Manglik_Bhang_Vichar`
   - OTHER MATCHING TERMS: Varaga, Yunja, Hansak, Rashi_Match, Din, Mahender, Istri_Deergha, Vedha, Vihag, Istri_Purush, Gotra, Rajju, Aaya_Vayaya

## Current web mapping

| Legacy | New |
|--------|-----|
| `Milan_Calc` | `Services/MatchMakingService.cs` |
| Guna / Manglik / Vichar narratives | `Services/MatchMakingNarrativeBuilder.cs` |
| `MatchDet` | `Repositories/MatchDetRepository.cs` → `tbl_match_det` |
| Hora Sangya | `Services/HoraSangyaCalculator.cs` |
| Route | `/MatchMaking` → `MatchMakingController` |
| Role visibility | `MatchMakingSectionCatalog` (Admin full; User/Guest limited) |
| Print/PDF | `MatchMaking/Print` + `ExportPdf` (Puppeteer or print-to-PDF) |

## Folder structure (add/modify)

```
Controllers/MatchMakingController.cs
Models/MatchMakingModels.cs
Services/MatchMakingService.cs
Services/MatchMakingNarrativeBuilder.cs
Services/MatchMakingSectionCatalog.cs
ViewModels/MatchMakingViewModel.cs
ViewModels/MatchMakingPrintViewModel.cs
Views/MatchMaking/Index.cshtml
Views/MatchMaking/Print.cshtml
Views/MatchMaking/_MatchPerson.cshtml
Views/MatchMaking/_MatchReport.cshtml
Content/css/matchmaking-print.css
Docs/MatchMaking/ANALYSIS.md
Docs/MatchMaking/OBSERVATIONS.md
App_Data/parity/matchmaking_cases.json
App_Data/parity/matchmaking_parity_report.md
Tools/MatchMakingParity/Run-Parity.ps1
Tools/MatchMakingParity/README.md
```

## Role visibility (server)

| Role | Sections |
|------|----------|
| Admin | All: birth, charts, planets, koot table, totals, manglik, guna/other narratives, dosha parihar, conclusion |
| User / Guest | Birth, charts, planets, koot table, totals, manglik summary, conclusion — **no** narrative essays / parihar list |

Enforced in `MatchMakingController.CloneForRole` + `MatchMakingSectionCatalog.ApplyRoleFilter` (session keeps full result; view models are stripped).

## PDF / print

- `GET /MatchMaking/Print` — A4 `@page { size: A4; margin: 10mm; }`, Noto Sans + Devanagari, `document.fonts.ready`, charts via `Kun.svg`
- `POST /MatchMaking/ExportPdf` — Puppeteer when configured, else print-HTML fallback
