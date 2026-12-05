# Desktop ↔ Web parity (Nirmala)

Desktop VB6 (`D:\NirmlaV2 - Copy`) is the **single source of truth**. See root [`TRACE.md`](../../TRACE.md) for Phase 0 call chains.

## Stack

- ASP.NET MVC 5 / .NET Framework 4.8 / MySQL / server-side C# only for astrology
- Entry UI: `/BirthData` (Admin) — Medium / Detailed / Prashan
- Screen 1: `/BirthData/BasicInfo`
- Full report PDF: `/Report/KundliPreview`
- Match: `/MatchMaking`
- Lal Kitab: `/LalKitab` (reuses `BirthDataSessionStore`)

## Flow (Phase 2–4)

1. **Admin Dashboard** — KPIs + **New Appointments** (PendingApproval queue)
2. **Birth Data** — left form + right report cards → Generate (enabled when valid)
3. **Basic Information** (`/BirthData/BasicInfo`) — desktop suite panels: Lagna Kundli, 12 Divisions of Life, Planet Strength, Nirayana Graha Spasta
4. **Print** — official Medium/Detailed PDF (`KundliWorkflowService` + `KundliOfficialReportBuilder`)
5. **Match Making** — Boy | Girl charts + dual 36 bars + koot table + essentials → Print full report
6. **Lal Kitab** — shared session banner + Change → Janam/Varsh

## Mapping table (desktop → web)

| Desktop | Web |
|---------|-----|
| `Data_Entry.Cmd_OK` | `BirthDataController.Index` POST |
| `sChoice` DETAILED/MEDIUM | `BirthDataSessionModel.ReportChoice` |
| `Control_Panel` | `KundliWorkflowService.Generate` |
| `Basic_Astronomy_Calc` | `KundliCalculator` |
| `Prn_HoroPanchang` (page 1) | `BirthData/BasicInfo` + details/panchang |
| `Text_Ganit` + print | `Report/KundliPreview` + PDF |
| `Kundli_Milaan_Detailed` | `MatchMakingService.Compare` |
| `Lal_Kitab` | `LalKitabService.Calculate` |
| `Indu.mdb` Place / MatchDet / Lal digits | MySQL `tbl_place`, `tbl_match_det`, `App_Data/lal_kitab_digits.json` |

## Parity tests

1. Export golden charts from desktop (`Text_Ganit.Txt` + inputs).
2. Add cases under `App_Data/parity/kundli_cases.json` and `matchmaking_cases.json`.
3. Diff printed values (RAKV, nakshatra/pada, lagna, gunas, Manglik, LK houses) at **display precision** — tolerance **zero**.
4. Update `App_Data/parity/kundli_parity_report.md` / `matchmaking_parity_report.md` with pass/fail.

Do **not** change formulas to “look better”. If web ≠ desktop, fix web.

## Run locally

1. VS 2022 → `NirmalaAstrology.sln` → IIS Express `https://localhost:44341/`
2. Admin login → **Birth Data** or Jyotish Software Suite menu
3. MySQL: places + `tbl_match_det` seeded; copy `Indu.mdb` readings as needed for text enrichment
