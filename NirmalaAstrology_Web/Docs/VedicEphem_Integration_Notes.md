# VedicEphem integration notes (JHora parity)

## What changed
- Kundli / graha / lagna / ayanamsha now come from **VedicEphem** (`EphemerisService` → `VedicEngine`).
- Defaults: `Ayanamsha=LahiriJHora`, `NodeType=True`, `ApparentPositions=false` (`Web.config`).
- Startup: `EphemerisService.WarmUp()` in `Global.asax` loads `~/App_Data/de421.bsp` (fallback `App_Data/ephe/de421.bsp`).
- `KundliCalculator` and `PanchangCoreKundliMapper` delegate to `EphemerisService` (call signatures unchanged).

## Still on PanchangCore (Phase-2)
- Daily panchang sunrise/sunset, choghadiya, muhurat events (`PanchangCoreHost`).
- Those still use PanchangCore Lahiri (not LahiriJHora) — expect small ayanamsha deltas vs JHora on the panchang page until Sun/Moon are fed from VedicEphem.

## Not provided by VedicEphem
- Maandi / Gulika
- Bhava Lagna, Hora Lagna, Ghati Lagna, Vighati Lagna
- Uranus / Neptune / Pluto
- Placidus / Sripati house cusps (adapter maps **whole-sign** houses + equal `BhavaMadhya` + MC only)

Keep existing modules for those features where they already exist; they receive new sidereal longitudes from the adapter.

## Sidereal time
VedicEphem `LocalSiderealTime` is in **degrees**. `EphemerisService` stores `KundliResult.SiderealTime` as **hours** (`degrees / 15`) for `Format_RAK` / JHora-style `16:35:05`.

## Release / obfuscation
Deploy **`VedicEphem.dll`** + **`de421.bsp`** only — do not publish VedicEphem `.cs` sources.  
Optional Release post-build: ConfuserEx or Obfuscar on `VedicEphem.dll` only (do not check commercial tools into the repo).

## Acceptance test
`VedicEphem.Tests` — Patiala 08-Feb-1981 07:47 IST within 1″ of JHora expected values.
