# VedicEphem swap — changed files

| File | Change |
|------|--------|
| `VedicEphem/*` | Vendored netstandard2.0 library (AstroMath, DeltaT, Models, SpkKernel, VedicEngine) |
| `VedicEphem.Tests/*` | JHora Patiala 1981 acceptance tests (1″) + smoke table |
| `NirmalaAstrology.sln` | Added VedicEphem + VedicEphem.Tests |
| `.gitignore` | Ignore `*.bsp` / App_Data ephemeris kernels |
| `NirmalaAstrology_Web/Services/EphemerisService.cs` | **New** sole VedicEphem adapter → `KundliResult` |
| `NirmalaAstrology_Web/Services/KundliCalculator.cs` | Delegates to EphemerisService |
| `NirmalaAstrology_Web/Services/PanchangCoreKundliMapper.cs` | Compatibility shim → EphemerisService |
| `NirmalaAstrology_Web/Global.asax.cs` | WarmUp VedicEphem (+ keep PanchangCore for sunrise) |
| `NirmalaAstrology_Web/Web.config` | `Ayanamsha=LahiriJHora`, `NodeType=True`, `ApparentPositions=false`, `EphePath` |
| `NirmalaAstrology_Web/ViewModels/BirthDataViewModel.cs` | Patiala defaults 30.3255 / 76.41667 |
| `NirmalaAstrology_Web/Controllers/PanchangController.cs` | EngineStatus reports both engines |
| `NirmalaAstrology_Web/NirmalaAstrology_Web.csproj` | ProjectReference VedicEphem; de421 content paths |
| `NirmalaAstrology_Web/Docs/VedicEphem_Integration_Notes.md` | Gaps, Phase-2, obfuscation note |
| `NirmalaAstrology_Web/App_Data/de421.bsp` | Local copy (gitignored); untracked from `ephe/` |

## Tests
`dotnet test VedicEphem.Tests` — 3 passed (JHora 1″, out-of-range, print table).
