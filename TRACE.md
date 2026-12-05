# TRACE.md — Nirmala VB6 Desktop → Web Port (Phase 0)

**Source of truth:** `D:\NirmlaV2 - Copy` (VB6 project `NirmlaV2.vbp`, startup form `aData_Entry` / `Data_Entry.frm`)  
**Web target (later phases):** `E:\NirmalaAstrology` (ASP.NET MVC)  
**Scope of this document:** Kundli / Horoscope generation, Match Making (Gun Milan), Lal Kitab only.  
**Rule:** Desktop behaviour and printed values are authoritative. Do not “fix” formulas when porting.

---

## 0. Architecture snapshot

```text
Data_Entry (Cmd_OK)
  → parse Name / Sex / DOB / TOB / Place / report option
  → set global sChoice
  → Control_Panel (a1Action_Plan.bas)
       → Basic_Astronomy_Calc (always)
       → branch on sChoice → print modules append to Tx
       → write .\Text_Ganit.Txt
       → Text_Ganit.Show (RICHTX32 viewer / print)
```

Planet index (fixed everywhere):

| Index | Body |
|------:|------|
| 0 | Ayanamsa (stored in `dPlt(0)` after astronomy) |
| 1 | Lagna (ASC) |
| 2–8 | Sun … Saturn |
| 9 | Rahu (Mean, then nirayana) |
| 10 | Ketu (= Rahu + 180°) |
| 11 | MC / Dasham |

---

## 1. Forms / screens in scope

| Form | Role |
|------|------|
| `Data_Entry.frm` (`aData_Entry`) | Single birth-data + report-choice UI for Kundli, Match, Lal Kitab |
| `Atlas.frm` | Add / edit / delete places in Access `Place` |
| `Text_Ganit.frm` | Report viewer (loads `Text_Ganit.Txt`); Print / Match print menus |
| `Text_Phalit.frm` | Prediction viewer (Detailed only path from Text_Ganit) |
| `Record.frm` | Search saved natives (`Record_F_Natives`) — fills primary fields; not the Match boy/girl dropdowns |

No separate Kundli / Match / Lal Kitab forms exist; all three are modes of `Data_Entry`.

---

## 2. Kundli / Horoscope generation

### 2.1 Report choices (`sChoice`)

| Option control | Caption | `sChoice` |
|----------------|---------|-----------|
| `Opt_Detailed` | Detailed Horoscope | `DETAILED` |
| `Opt_Medium` | Medium Horoscope | `MEDIUM` |
| `Opt_Kundli` | Kundli | `KUNDALI` (default on Activate/Load) |
| `Opt_Prashan_Kundli` | Prashan Kundli | `PRASHAN` |

Dispatch: `Data_Entry.frm` `Cmd_OK_Click` ≈ lines 1235–1256 → `Control_Panel`.

**Note for web Phase 2:** product brief asks for Medium + Detailed only. Desktop also has `KUNDALI` / `PRASHAN` (see Open questions).

### 2.2 Input fields (primary / male side)

Order is practical keyboard / visual order on Detailed (controls hide/show by option).

| # | Control | Type | Default | Validation / notes |
|--:|---------|------|---------|-------------------|
| 1 | `Txt_Name` | String | `"Native"` | Trim + `UCase` → `sNativeName`. No empty check. |
| 2 | `Opt_Male` / `Opt_Female` | Option | Male | Required **only** if Detailed. |
| 3 | `Txt_FatherName` | String | empty | Uppercased. Visible Detailed + Medium. |
| 4 | `Txt_Dt` | `dd.mm.yyyy` | `08.02.1981` | LostFocus normalizes `/` `-` → `.`; `Chk_Validity_Dt` year 1900–2050. OK uses `DateSerial` without re-check. |
| 5 | `Txt_Time_Hr` | packed `hh.mm` | `07.47` | AM/PM via `Opt_AM` (default) / `Opt_PM`. Helpers `Cmb_Hr` / `Cmb_Min`. `Time_Handler` → display, 24h text, decimal hours. |
| 6 | `Cmb_Place` | Combo text | Patiala row | **Required** format: `Place,Country,Latt,Long,TimeZone,SMTCorr` e.g. `PATIALA,INDIA,30.19,76.24,5.30,N`. Lat/Long/TZ decoded with `FNDG` (packed sexagesimal). |
| 7 | `Cmd_AddPlace` | Button | — | Opens `Atlas`. |
| 8 | `Txt_Reference` | String | empty | Detailed metadata. |
| 9 | `Txt_Remarks` | Multiline | empty | Detailed; also life-sphere lists. |
| 10 | `Opt_SaveY` / `Opt_SaveN` | Option | No | Detailed: save to `Record_F_Natives`. |
| 11 | `chkPrintCompanyNameOrNot` | Check | On | Suppresses company letterhead string. |
| 12 | `Opt_Font_H` / `_P` / `_E` | Option | → font Kundli / Asees / Courier New | Affects prediction language paths more than ganit layout. |
| 13 | `Chk_Prashan_Kundli` | Check | Off | Kundli mode: append current-time Prashan chart (hardcoded Patiala). |
| 14 | `Txt_NickName` | String | empty | Also reused as present date for Varshphal (out of scope). |

**Buttons:** `Cmd_OK` (generate), `Cmd_Refresh` (sample data + Kundli), `Cmd_Refill` (`Refill_Horo.Txt`), `Cmd_Cancel` (Exit).

### 2.3 Visibility by choice

- **Detailed:** full birth + father + reference/remarks/save/life spheres.
- **Medium:** name, gender, father, DOB, time, place (no save/remarks).
- **Kundli:** name, gender, DOB, time, place + optional Include Prashan; father/save hidden.
- **Prashan:** forces name `Prasan Lagan`, system date/time, place Patiala.

### 2.4 Call chain — astronomy (all report types)

```text
Control_Panel
  Basic_Astronomy_Calc
    DT2JDF(dtBirth, dBirthTime, dTimeZone, sCountry, sSummerTime)
    Uday_Astha(dJDF)                    ' Indu.mdb Uday_Astha
    PlanetsLongLattDeclRet(dJDF)        ' ayanamsa, graha, Rahu mean, etc.
    ST_Lagn_Dasam(dJDF, dLatt, dLong)   ' ST, Lagna, MC
    PlanetsLongLattDeclRet(dJDF+1)      ' for daily gati
    restore birth dPlt / dAyanamsa; dPltS = FNQ(dPlt)
```

### 2.5 Call chain — print modules by `sChoice`

**`KUNDALI` / `PRASHAN`** (`a1Action_Plan.bas` 37–39):

1. `PlanetsLongAndKundli_Printing_Janam_Patri` only  
   → Nirayana graha spashta + North-Indian Janam chart (no first-page Panchang).

**`MEDIUM`** (41–49):

1. `Panchang_Calc_and_Print` → **first page** (`Prn_HoroPanchang`)
2. `PlanetsLongAndKundli_Printing_Janam_Patri`
3. `BhavaSpastaAndChalitKundli`
4. `DashasCalcAndPrinting` (`Pages_Reqd = 5`) — Vimshottari (+ limited depth)
5. `Varg16KundaliesCalcAndPrinting`
6. `Astak_Varg`
7. `Graha_Bala_Calc_Printing`
8. `Astrology_Related_Grammar`

**`DETAILED`** — falls through final `Else` (50–68); no explicit `ElseIf "DETAILED"`:

1–5. Same as Medium through `Varg16KundaliesCalcAndPrinting`
6. `Special_Lagnas_Calc_Printing`
7. `Varg16_Table_Printing`
8. `Graha_Avasthas_Calc_Printing`
9. `Panchadha_Matri_Calc`
10. `KinshukAdi_Sangya`
11. `UpGrahas_Lagnas_Objects`
12. `Graha_Bala_Calc_Printing`
13. `Astak_Varg`
14. `Matching_for_27Nak` (Melapak Sarani — not the Match Making UI)
15. `Astrology_Related_Grammar`

Detailed also runs **extra dasha systems** inside `DashasCalcAndPrinting` after Vimshottari (Ashtottari, Yogini, Shodshottari, …).

### 2.6 First screen content (desktop “page 1”)

For **Medium / Detailed**, first content is `Prn_HoroPanchang` (`aPanchanga.bas`):

- Title HOROSCOPE + name  
- Gender / S/o|D/o father  
- Birth data: DOB, time, Eng day, place, long/lat  
- North-Indian calendrical: Samvatsar, Vikrami, Saka, Ayan, Gola, Ritu, Saur Maas, Paksha  
- Suryodaya Kaalik Panchang: Tithi, Nak, Yog, Karan + sunrise/set, Ishatkal, Dinman (+ ending times for India)  
- Taatkalik (birth-time) Panchang with Bhukat/Bhogya  
- Hora Chakram (Rashi, Varan, Vashya, Yoni, Gana, Nadi, …)  
- Ghat Chakram  
- Astronomical appendix (Ayanamsa, True Rahu display, etc.)

Then graha spashta + Janam Kundli, then remaining modules into one `Tx` buffer → one `Text_Ganit` view.

**Desktop UX note:** There is **no** separate “Screen 1 then Print opens full report” split. Everything is generated into one text file; Print prints that RTF/text. Web Phase 2 proposes splitting Screen 1 vs full Print — map Screen 1 ≈ `Prn_HoroPanchang` (+ optionally graha summary), Print ≈ remainder for Medium/Detailed.

---

## 3. Match Making (Gun Milan)

### 3.1 Entry

- `Opt_Match` → `sChoice = "MATCH_MAKING"`
- Before `Control_Panel`: `Data_Female_4Match_Making` writes/reads pair via `Refill_Match.Txt`
- `Control_Panel` → `Kundli_Milaan_Detailed` (`nMatchMaking.bas`)

### 3.2 Inputs (side by side)

**Boy (left / primary):** same as Kundli primary fields (`Txt_Name`, `Txt_Dt`, `Txt_Time_Hr`, AM/PM, `Cmb_Place`). Gender buttons exist but Match treats left as boy.

**Girl (right):** `Txt_Name_F`, `Txt_Dt_F`, `Txt_Time_Hr_F`, `Opt_AM_F`/`Opt_PM_F`, `cmb_Place_F`.

**Saved pairs:** `cmbMalesRec` / `cmbFemalesRec` from `MatchRecMale.Txt` / `MatchRecFemale.Txt`; optional save checkboxes; edit opens Notepad.

**Optional:** `cbMuhuratRsiwise` / `cbMuhuratNoRsi` → append marriage muhuratas (`m1Marriage_Muhurata.bas`).

**Report “types” on desktop:** one detailed Match report; Print menus for full paper vs 1-page summary. No separate “Medium Match” option.

### 3.3 Call chain

```text
Cmd_OK → parse male → Data_Female_4Match_Making → Control_Panel
  Basic_Astronomy_Calc          ' male
  Kundli_Milaan_Detailed
    copy male dPlt / houses / flags
    Hora_Sangya, Cal_Nak_N_Charan (male)
    reload female from Refill_Match.Txt + place
    Basic_Astronomy_Calc        ' female
    print comparative table + two Kundlis
    Milan_Calc
      FindGunaString_FrVb6(row,col) → Indu.mdb MatchDet
      Display_1stPage (Ashtakoot)
      Manglik_Grammar_N_Cancellation
      Rashi_Match, Vedha, Rajju, … secondary sections
      remedies + final GUN/MANGLIK summary
  Text_Ganit.Show
```

### 3.4 Ashtakoot scoring (as coded)

Matrix: Moon Rashi/Nakshatra → 36×36 `MatchDet` (`Field1`…`Field36`). Scores: digit; `A`=0.5, `9`=1.5.

| Koota | Max |
|-------|----:|
| Varan | 1 |
| Vasaya | 2 |
| Tara | 3 |
| Yoni | 4 |
| Rashis Maitri | 5 |
| Gana | 6 |
| Bhakoot | 7 |
| Nadi | 8 |
| **Total** | **36** |

Main verdict uses **raw** total (not cancellation-adjusted):

- ≤ 15.5 → Unsuitable  
- > 15.5 and < 18 → Marginal  
- ≥ 18 → Suitable  
- (`> 30` “Very Good” branch exists but is **unreachable** after `≥ 18`)

**Manglik:** Mars in houses 1/4/7/8/12 from Lagna. Both Y or both N → Suitable; one Y with bhang → Neutral; else Unsuitable. Bhang rules in `Manglik_Bhang_Vichar`.

**Melapak Sarani** (`Matching_for_27Nak` in `mMatching.bas`) is **not** Match UI; it is appended to **Detailed Horoscope**.

---

## 4. Lal Kitab

### 4.1 Entry / reuse of birth data

- `Opt_LalKitab` → shows `Fra_LalKitab`: `Opt_LalKitabJanam` (default) / `Opt_LalKitabVarsh`
- Same Data_Entry birth fields (no second form)
- `sChoice = "LALKITAB"` → `Control_Panel` → `Basic_Astronomy_Calc` → `Lal_Kitab` (`rLalKitab.bas`)

**Yes — reuses globals** already set by `Cmd_OK` (`dtBirth`, `dPlt`, place, name, etc.). No re-prompt.

### 4.2 Output order

1. Company / title **VARSH PHAL OF \<name\>** (age = `Year(Now) - Year(dtBirth)`)
2. Birth date, time, place  
3. **JANAM KUNDLI** (`Print_Kundli_Sng`) — whole-sign houses from lagna  
4. **VARSH KUNDLI** — houses remapped via `Lal_Kitab_Digits` for age year (ascendant sign kept)  
5. Heading: remedies for Janam **or** Varsh  
6. New page + `...` font separator  
7. DB readings `Plt9xHs12_Reading` for Sun→Ketu as `SUN-n` … `KET-n`  
   - English: column `Lal_Kitab_E`  
   - Punjabi: `Lal_Kitab_P` (+ intro ID 109)  
   - Hindi: message and **exit** (no readings)

**Not present as separate code stages:** explicit Rina/debt classifier; Tajik `VarshPhalTajik` is a **different** report (`sChoice = "VARSH"`).

---

## 5. Calculation settings (must match on web)

| Setting | Desktop behaviour | Where |
|---------|-------------------|-------|
| Ayanamsa | Fixed formula (not selectable): `22.462056 + JDF/26163.259 − 17.23″sin(mean Rahu) + 0.21″sin(2R) − 3.142″`; then nutation subtract for planets | `Ayanamsa_Calc` / `PlanetsLongLattDeclRet` |
| House system | **Neelkhanth** unequal: Asc + MC quadrants → madhya/sandhi → Chalit | `FnBhava_Calc` |
| Chart houses (Lal Kitab / Rashi charts) | Whole-sign from lagna for Kundli drawing / LK houses | `Print_Kundli_Sng`, `Lal_Kitab` |
| Nodes | **Mean Rahu** in `dPlt(9)`; Ketu +180°; True Rahu display-only | `PlanetsLongLattDeclRet` |
| Ephemeris | Embedded VSOP87 Sun (`00_Earth_Sun.bas`); Moon + Mars–Saturn internal; **no SwissEph DLL** | astronomy modules |
| JD epoch | Days since 1899-12-31 + `(local − TZ)/24` (not full JD) | `DT2JDF` |
| Lat/Long/TZ input | Packed `DD.MM` / `HH.MM` via `FNDG` | place parse |
| DST / summer | `SMTCorr` Y + country heuristics; India historical band | `DT2JDF` |
| Rounding / print | `FNDM`, `FNQ`, `FNTGR`, `Format_RAKV` / `Format_RAK` — display precision as printed | print helpers |
| Dasha | Vimshottari 120y; year length **365.242194** days; balance via 12 mo × 30 d +0.5 | `eDashasAll.bas` |
| Language fonts | Kundli / Asees / Courier New | Data_Entry |

**Parity rule:** match **printed** strings/numbers (after `FNDM`/`FNQ` formatting), not intermediate IEEE floats unless they affect display.

---

## 6. External dependencies

### 6.1 Runtime

- VB6, ADO 6.0, Jet OLEDB 4.0  
- `RICHTX32.OCX`  
- Fonts: Kundli, Asees (for non-English prediction text)

### 6.2 `Indu.mdb` (beside EXE / `App.Path`)

| Table | Used by |
|-------|---------|
| `Place` | Place combo, Atlas |
| `Uday_Astha` | Combustion / uday-astha every astronomy run |
| `Record_F_Natives` | Detailed save / Record search |
| `MatchDet` | Ashtakoot matrix + Melapak Sarani |
| `Lal_Kitab_Digits` | Age → 12 house remap |
| `Plt9xHs12_Reading` | Lal Kitab planet-house text |
| Vivah muhurata tables | Optional Match muhurat appendix |

### 6.3 Side files

| File | Role |
|------|------|
| `Text_Ganit.Txt` | Generated report buffer dump |
| `Refill_Horo.Txt` | Last primary birth refill |
| `Refill_Match.Txt` | Current match pair |
| `MatchRecMale.Txt` / `MatchRecFemale.Txt` | Saved match parties |

---

## 7. Module map (desktop → intended web service names)

| Desktop | Role | Suggested web comment tag |
|---------|------|---------------------------|
| `Basic_Astronomy_Calc` | JD + planets + lagna + gati | `// VB6: aBasic_Astronomy.Basic_Astronomy_Calc` |
| `DT2JDF`, `Ayanamsa_Calc`, `PlanetsLongLattDeclRet`, `ST_Lagn_Dasam` | Core math | `a2Functions_Antronomy` |
| `LBR_For_Earth_or_Sun` | VSOP Sun | `00_Earth_Sun` |
| `Panchang_Calc_and_Print` / `Prn_HoroPanchang` | Page 1 | `aPanchanga` |
| `PlanetsLongAndKundli_Printing_Janam_Patri` | Spashta + chart | `bPlanetsLong…` |
| `BhavaSpastaAndChalitKundli` | Houses | `cBhava…` |
| `DashasCalcAndPrinting` | Dashas | `eDashasAll` |
| `Varg16KundaliesCalcAndPrinting` | 16 vargas | `f16Vrg…` |
| `Kundli_Milaan_Detailed` / `Milan_Calc` | Match | `nMatchMaking` |
| `Lal_Kitab` | Lal Kitab | `rLalKitab` |
| `Control_Panel` | Orchestrator | `a1Action_Plan` |

*(Existing MVC services already mirror some of these; Phase 1 must prove line-level / print-level parity against golden charts, not assume current web is correct.)*

---

## 8. Open questions (need your confirmation before Phase 1)

1. **Web report types for Kundli:** Phase 2 text says Medium + Detailed only. Should web **omit** desktop `KUNDALI` and `PRASHAN`, or include them as extra cards?
2. **Screen 1 vs Print split:** Desktop generates one file. Confirm Screen 1 = only `Prn_HoroPanchang` (first page), and Print = full Medium/Detailed module list as in §2.5.
3. **Ayanamsa naming:** Formula is unnamed in code (Lahiri-like with nutation). Confirm we treat current formula + Asc/MC vs planet ayanamsa difference as **intentional** and must be reproduced.
4. **Known quirks to reproduce vs fix (default = reproduce desktop):**
   - VSOP Sun on next-day gati uses global `dJDF` (not `dJDFx`).
   - `dSunSyn` declination / chara-pal print as zero.
   - Match: several cancellation branches use female Rashi twice; Rashish-Maitri adjust unreachable; `>30` verdict unreachable; Vedha/Din/Gotra quirks (see Match trace).
   - Lal Kitab Janam restore: Ketu (`iHsOfPlt(10)`) may stay on Varsh house while Sun–Rahu restore to Janam.
5. **Lal Kitab age:** `Year(Now)-Year(dtBirth)` (not birthday-completed). Confirm.
6. **Lal Kitab Hindi:** Desktop exits with “not available”. Web: same, or only EN/PA until Hindi DB exists?
7. **Places:** Desktop `Place` in Access. Web uses MySQL (`tbl_place` / Admin_Place). Confirm place fields (lat, long, timezone, summer flag) must preserve packed→decimal semantics of `FNDG`.
8. **Golden charts:** Please provide N exported desktop cases (inputs + full `Text_Ganit` / key tables) for Phase 1 harness when ready.
9. **Stack:** Proceed with existing Admin Panel stack (ASP.NET MVC 5 / .NET 4.8 / MySQL / server-side C#) — confirm once.

Supporting traces folded into this file: [Trace VB Kundli flow](357f7856-fea7-4dbf-8d23-a4e8e4fa6a28), [Trace VB Match Making](08ecff8f-33b7-4b3f-aef0-7b65fce3a209), [Trace VB Lal Kitab](bc9e03d4-fbed-4810-a24f-72f021dc0c82).

---

## 9. Phase gate

**Phase 0 complete.** Implementation started on user request (“execute all plan”):

- Birth Data UI (Medium/Detailed cards) → `/BirthData/BasicInfo` → Print full report
- Match Making Boy|Girl + Full Report; Lal Kitab shared-session banner
- Docs: `NirmalaAstrology_Web/Docs/DESKTOP_PARITY_README.md`
- Parity harness stubs: `App_Data/parity/kundli_cases.json`

**Still required from you:** golden chart exports (§8.8) to turn PENDING parity cases into PASS/FAIL.
