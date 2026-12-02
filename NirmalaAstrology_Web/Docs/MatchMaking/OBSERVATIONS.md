# MatchMaking — Observations (legacy quirks left unchanged)

These look like bugs or dead code in VB6. Port preserves them; do not “fix” without an explicit request.

1. **Male charan in Milan_Calc** — `iNakshatarCharan_M` is never assigned in `Kundli_Milaan_Detailed`; Nadi parihar uses `0` for male pada while display uses real pada.
2. **Rashish_Matri call** — `sRashish_Maitri = Rashish_Matri(iRasiNum_F, iRasiNum_F)` (female, female), not boy/girl.
3. **Bhakoot SADASTAK parihar** — conditions compare `iRasiNum_F` to itself (`= 1 And = 8` etc.) → always false.
4. **Bhakoot NAVPANCHAK** — `iVarSeKanyaRasiSankhya = iRasiNum_F - iRasiNum_F` → 0, then `+12` → 12, never 4.
5. **Bhakoot DVIRDVADAS** — depends on that same unused `iVarSeKanyaRasiSankhya` (never 11 via NAVPANCHAK path).
6. **Case 5 Rashish boost** — written as `If Z = 7 Then` inside Case 5 → dead.
7. **Verdict `> 30`** — unreachable after `>= 18` Suitable branch.
8. **Varaga_Vichar** — computes `iVrg_Male`/`iVrg_Female` but friendship uses leftover matrix `iX - iY`.
9. **Girl-manglik Chandra check** — uses boy’s `iHsOfPltFrMoon_M` for `sChnManglik`.
10. **Gotra Abhijit** — if moon &lt; 276.6666°, `iX`/`iY` remain matrix band leftovers.
11. **Vedha suitable text** — when nakshatras *are* in the vedha list, legacy prints “not repellent / Suitable” (inverted naming vs common texts).
12. **Istri_Purush FEMALE+ENUCH text** — says boy’s gender is ‘MALE’ (copy-paste).
13. **Display max gun column** — shows koot index 1…8, not classical maxima 1,2,3,4,5,6,7,8 as “max points” labels that happen to match; total row shows 36.

Parity rule: if new code differs from legacy output, change the **new** code.
