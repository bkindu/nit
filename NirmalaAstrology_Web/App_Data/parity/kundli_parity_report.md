# Kundli parity report

| Case | Status | Notes |
|------|--------|-------|
| sample-patiala-1981-02-08 | PASS (web calc, 2026-12-05) | Root cause: BirthData passed tz=5.5 into KundliCalculator which applied FNDG → ~5.833h, Lagna shifted Capricorn→Aquarius. Fix: NormalizeTimeZoneToDecimal / NormalizeCoordinateToDecimal at calc boundary. Desktop untouched. Web Lagna RAKV 10:06:13:46 matches Text_Ganit; planets within ~10" of print. |
