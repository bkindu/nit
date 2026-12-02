using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    /// <summary>
    /// Port of Text_Phalit.vb (16 prediction report modes + full combined Phalit) and
    /// YogResearch.vb (research math variant, 39 Case queries, 6 option filters, LifeSpheres search).
    /// </summary>
    public static class PhalitAndResearchEngine
    {
        private static readonly string[] RashiSanskrit =
            { "", "MESHA", "VRISH", "MITHUNA", "KARKA", "SIMHA", "KANYA", "TULA", "VRISCHIKA", "DHANU", "MAKARA", "KUMBHA", "MEENA" };
        private static readonly string[] RashiNames3 =
            { "", "Mes", "Vri", "Mit", "Kar", "Sim", "Kan", "Tul", "Vri", "Dha", "Mak", "Kum", "Mee" };
        private static readonly string[] GrahaShort =
            { "", "ASC", "SUN", "MON", "MAR", "MER", "JUP", "VEN", "SAT", "RAH", "KET" };
        private static readonly string[] DashaKeys =
            { "", "Ketu", "Shukar", "Surya", "Chander", "Mangal", "Rahu", "Guru", "Shani", "Budh", "Ketu", "Shukar", "Surya", "Chander", "Mangal", "Rahu", "Guru", "Shani", "Budh" };
        private static readonly double[] DashaYears =
            { 0, 7, 20, 6, 10, 7, 18, 16, 19, 17, 7, 20, 6, 10, 7, 18, 16, 19, 17 };
        private static readonly string[] PltFull9 =
            { "", "", "SUN", "MON", "MAR", "MER", "JUP", "VEN", "SAT", "RAH", "KET" };

        public static string GeneratePhalitReport(AstroContext ctx, string mode = "ALL", string lang = "E", DateTime? gocharFrom = null, DateTime? gocharTo = null)
        {
            if (ctx == null) throw new ArgumentNullException(nameof(ctx));
            string l = string.IsNullOrWhiteSpace(lang) ? "E" : lang.Trim().ToUpperInvariant();
            string m = string.IsNullOrWhiteSpace(mode) ? "ALL" : mode.Trim().ToUpperInvariant();

            if (ctx.dPlt[1] == 0 && ctx.dPlt[2] == 0)
            {
                AstronomyFunctions.Basic_Astronomy_Calc(ctx);
            }
            if (string.IsNullOrEmpty(ctx.sRashiName))
            {
                Hora_Sangya(ctx, ctx.dPlt[3]);
                ctx.sBirthNakNam = ctx.sAry[0];
                ctx.sRashiName = ctx.sAry[5];
                Cal_Nak_N_Charan(ctx, ctx.dPlt[3]);
                ctx.iBirthNakNum = ctx.iAry[0];
                ctx.iBirthNakCharan = ctx.iAry[1];
            }

            ctx.Tx = string.Empty;
            var phalit = ctx.Providers?.Phalit;

            // Populate rasi & house arrays from dPlt
            int lagRasi = VbCInt(FNTGR(FNQ(ctx.dPlt[1]))) + 1;
            var iRsi = new int[11];
            var iHs = new int[11];
            for (int z = 1; z <= 10; z++)
            {
                ctx.dPltS[z] = FNQ(ctx.dPlt[z]);
                iRsi[z] = VbCInt(FNTGR(ctx.dPltS[z])) + 1;
                ctx.iRasi[z] = iRsi[z];
                iHs[z] = iFNR(iRsi[z] - lagRasi, 12) + 1;
                ctx.iHsOfPlt[z] = iHs[z];
            }

            void EmitSection(string section)
            {
                switch (section)
                {
                    case "RASHI_NAME":
                        EmitRashiNameEtc(ctx, l, iRsi[3]);
                        break;
                    case "BHRIGU":
                        EmitBhriguOrRashiPhal(ctx, phalit, l, iRsi);
                        break;
                    case "BHAV":
                        EmitBhavAndBhaveshPhal(ctx, phalit, l, lagRasi, iRsi, iHs);
                        break;
                    case "DASHA":
                        EmitDashaPhal(ctx, phalit, l);
                        break;
                    case "NUMEROLOGY":
                        EmitNumerology1Page(ctx, phalit, l);
                        break;
                    case "SADESATI":
                        EmitSadeSati(ctx, phalit, l, iRsi[3]);
                        break;
                    case "YOG":
                        EmitYogPhal(ctx, phalit, l);
                        break;
                    case "REMEDY":
                        EmitRemedy(ctx, phalit, l, lagRasi, iHs);
                        break;
                    case "PAST_BIRTH":
                        EmitPastBirth(ctx, phalit, l);
                        break;
                    case "YUTI":
                        // Preserves Text_Phalit.vb YUTI_PHAL immediate Exit Sub no-op
                        break;
                    case "GRANTH_SOFT_WEB":
                        EmitGranthSoftWeb(ctx, phalit, l, lagRasi, iRsi, iHs);
                        break;
                    case "GOCHAR":
                        EmitGocharPhal(ctx, phalit, l, iRsi[3], gocharFrom ?? ctx.Now.Date, gocharTo ?? ctx.Now.Date.AddYears(1));
                        break;
                    case "GOCHAR_MOON":
                        EmitGocharMoon(ctx, phalit, l, iRsi[3]);
                        break;
                    case "GEMS":
                        EmitGemPrescription(ctx, phalit, l, lagRasi, iRsi);
                        break;
                    case "GOCHAR_KUNDLI":
                        EmitGocharKundli(ctx, iRsi[3]);
                        break;
                }
            }

            if (m == "ALL")
            {
                foreach (string s in new[] { "RASHI_NAME", "BHRIGU", "BHAV", "DASHA", "NUMEROLOGY", "SADESATI", "YOG", "REMEDY", "PAST_BIRTH", "YUTI", "GOCHAR_MOON", "GEMS" })
                    EmitSection(s);
            }
            else
            {
                EmitSection(m);
            }

            return ctx.Tx;
        }

        private static void EmitRashiNameEtc(AstroContext ctx, string lang, int moonRasi)
        {
            ctx.tt("RASHI, NAKSHATRA & NAMAKSHAR PHAL OF " + ctx.sNativeName);
            ctx.tt("Rashi       : " + RashiSanskrit[Math.Max(1, Math.Min(12, moonRasi))] + " (" + ctx.sRashiName + ")");
            ctx.tt("Nakshatra   : " + ctx.sBirthNakNam + " (Charan " + ctx.iBirthNakCharan + ")");
            ctx.tt("Name Letter : " + ctx.sNameLetter + " (" + ctx.sRashiNameFrom + ")");
        }

        private static void EmitBhriguOrRashiPhal(AstroContext ctx, IPhalitDataProvider phalit, string lang, int[] iRsi)
        {
            if (lang == "P")
            {
                ctx.tt("Not available in Punjabi");
                return;
            }
            string col = lang == "H" ? "Rsi_Reading_H" : "Rsi_Reading_E";
            string rashiTxt = phalit?.GetSignReadingByCol(iRsi[3], col) ?? phalit?.GetSignReading(iRsi[3], lang) ?? string.Empty;
            if (!string.IsNullOrEmpty(rashiTxt))
            {
                ctx.tt("RASHI PHAL (" + RashiSanskrit[iRsi[3]] + "):");
                ctx.tt(rashiTxt);
            }
            string brgKey = "L" + iRsi[1].ToString("00", CultureInfo.InvariantCulture) + "M" + iRsi[3].ToString("00", CultureInfo.InvariantCulture);
            string brgTxt = phalit?.GetBrgReadingByName(brgKey, lang, false) ?? string.Empty;
            if (!string.IsNullOrEmpty(brgTxt))
            {
                ctx.tt("BHRIGU PHAL (" + brgKey + "):");
                ctx.tt(brgTxt);
            }
        }

        private static void EmitBhavAndBhaveshPhal(AstroContext ctx, IPhalitDataProvider phalit, string lang, int lagRasi, int[] iRsi, int[] iHs)
        {
            if (lang == "P")
            {
                string rk = phalit?.GetSignReadingByCol(lagRasi, "Rasiwise_RajyogKarkaMarak_P") ?? string.Empty;
                if (!string.IsNullOrEmpty(rk)) ctx.tt(rk);
                for (int p = 2; p <= 10; p++)
                {
                    string key = PltFull9[p] + "-" + iHs[p].ToString(CultureInfo.InvariantCulture);
                    string r = phalit?.GetPlanetInHouseReadingByKey(key, "Birth", "P") ?? string.Empty;
                    if (!string.IsNullOrEmpty(r)) ctx.tt(r);
                }
                return;
            }

            // Houses 1..12
            for (int h = 1; h <= 12; h++)
            {
                string hRead = phalit?.GetHouseReadingByType("H" + h.ToString(CultureInfo.InvariantCulture), lang) ?? string.Empty;
                if (!string.IsNullOrEmpty(hRead)) ctx.tt(hRead);
            }
            // Planets 2..10 in houses
            for (int p = 2; p <= 10; p++)
            {
                string key = PltFull9[p] + "-" + iHs[p].ToString(CultureInfo.InvariantCulture);
                string pRead = phalit?.GetPlanetInHouseReadingByKey(key, "Birth", lang) ?? string.Empty;
                if (!string.IsNullOrEmpty(pRead)) ctx.tt(pRead);
            }
            // House Lords 1..12 in placed houses
            int[] lordOfRasi = { 0, 4, 7, 5, 3, 2, 5, 7, 4, 6, 8, 8, 6 };
            for (int h = 1; h <= 12; h++)
            {
                int signOfHouse = iFNR(lagRasi + h - 2, 12) + 1;
                int lordSlot = lordOfRasi[signOfHouse];
                int placedHs = iHs[lordSlot];
                string lKey = "L" + h.ToString("00", CultureInfo.InvariantCulture) + placedHs.ToString("00", CultureInfo.InvariantCulture);
                string lRead = phalit?.GetLordInHouseReadingByKey(lKey, lang, false) ?? string.Empty;
                if (!string.IsNullOrEmpty(lRead)) ctx.tt(lRead);
            }
        }

        private static void EmitDashaPhal(AstroContext ctx, IPhalitDataProvider phalit, string lang)
        {
            if (lang == "P")
            {
                ctx.tt("Not available in Punjabi");
                return;
            }
            string intro = phalit?.GetDashaReadingByIdOrKey(94, null, lang) ?? string.Empty;
            if (!string.IsNullOrEmpty(intro)) ctx.tt(intro);

            double dNak = 3.0 / 40.0 * FNR(ctx.dPlt[3], 120.0);
            int iMaha = VbCInt(FNTGR(dNak)) + 1;
            double dBhogya = -dNak + FNTGR(dNak);
            double dJdfEnd = ctx.dJDF + (DashaYears[iMaha] * dBhogya * 365.242194);
            double dJdfStart = dJdfEnd - (DashaYears[iMaha] * 365.242194);

            for (int step = 0; step < 9; step++)
            {
                int mIdx = ((iMaha - 1 + step) % 9) + 1;
                string mLord = DashaKeys[mIdx];
                double cur = dJdfStart;
                for (int a = 0; a < 9; a++)
                {
                    int aIdx = ((mIdx - 1 + a) % 9) + 1;
                    string aLord = DashaKeys[aIdx];
                    double spanDays = (DashaYears[mIdx] * DashaYears[aIdx] / 120.0) * 365.242194;
                    double end = cur + spanDays;
                    string key = "(" + mLord + "-" + aLord + ")";
                    if (end >= ctx.dJDF)
                    {
                        string text = phalit?.GetDashaReadingByIdOrKey(null, key, lang) ?? string.Empty;
                        ctx.tt(JD2DT(ctx, cur) + " to " + JD2DT(ctx, end) + " " + key);
                        if (!string.IsNullOrEmpty(text)) ctx.tt(text);
                    }
                    cur = end;
                }
                dJdfStart = cur;
            }
        }

        private static void EmitNumerology1Page(AstroContext ctx, IPhalitDataProvider phalit, string lang)
        {
            int birthRoot = NumerologyEngine.FnCalcRootNum(ctx.dtBirth.Day);
            string col = lang == "H" ? "Reading_H" : (lang == "P" ? "Reading_P" : "Reading_E");
            ctx.tt("BIRTH NUMBER (" + birthRoot + ") PHAL:");
            string main = phalit?.GetNumerologyReadingByCol(birthRoot, col) ?? string.Empty;
            if (!string.IsNullOrEmpty(main)) ctx.tt(main);
            if (lang == "E")
            {
                string adv = phalit?.GetNumerologyReadingByCol(birthRoot, "Spl_Advice") ?? string.Empty;
                if (!string.IsNullOrEmpty(adv)) ctx.tt(adv);
            }
        }

        private static void EmitSadeSati(AstroContext ctx, IPhalitDataProvider phalit, string lang, int moonRasi)
        {
            int[] targetSigns = { iFNR(moonRasi + 10, 12) + 1, moonRasi, iFNR(moonRasi, 12) + 1 };
            ctx.tt("SADE SATI ANALYSIS (MOON RASHI: " + RashiSanskrit[moonRasi] + ")");
            var satIngresses = ctx.Providers?.RasPrves?.GetIngresses(8, ctx.dtBirth, ctx.dtBirth.AddYears(100));
            if (satIngresses != null && satIngresses.Count > 0)
            {
                foreach (var ing in satIngresses)
                {
                    if (targetSigns.Contains(ing.SignNo))
                        ctx.tt("Saturn Ingress -> " + RashiSanskrit[ing.SignNo] + " on " + ing.DateText);
                }
            }
            string info = phalit?.GetSadeSatiReading("Sade_Sati", lang) ?? phalit?.GetMiscReading("SadeSati", lang) ?? string.Empty;
            if (!string.IsNullOrEmpty(info)) ctx.tt(info);
        }

        private static void EmitYogPhal(AstroContext ctx, IPhalitDataProvider phalit, string lang)
        {
            var st = YogasGrammarModule.Astrology_Math(ctx);
            for (int yId = 1; yId <= 20; yId++)
            {
                var (name, body) = phalit != null ? phalit.GetYogaById(yId, lang) : default;
                if (!string.IsNullOrEmpty(name))
                    ctx.tt(name + ": " + body);
            }
            _ = st;
        }

        private static void EmitRemedy(AstroContext ctx, IPhalitDataProvider phalit, string lang, int lagRasi, int[] iHs)
        {
            ctx.tt("REMEDIAL MEASURES (UPAY):");
            string upay = phalit?.GetUpayReading("L" + lagRasi.ToString("00", CultureInfo.InvariantCulture), lang) ?? string.Empty;
            if (!string.IsNullOrEmpty(upay)) ctx.tt(upay);
            _ = iHs;
        }

        private static void EmitPastBirth(AstroContext ctx, IPhalitDataProvider phalit, string lang)
        {
            int nak = ctx.iBirthNakNum > 0 ? ctx.iBirthNakNum : (VbCInt(FNTGR(FNR(ctx.dPlt[3] * 3.0 / 40.0, 27.0))) + 1);
            int pada = ctx.iBirthNakCharan > 0 ? ctx.iBirthNakCharan : 1;
            string intro = phalit?.GetNak27ByNameOrId(28, null, "NakPhal_H") ?? string.Empty;
            if (!string.IsNullOrEmpty(intro)) ctx.tt(intro);
            string qCol = "PastBirth_H_Q" + pada.ToString(CultureInfo.InvariantCulture);
            string qText = phalit?.GetNak27ByNameOrId(nak, ctx.sBirthNakNam, qCol) ?? string.Empty;
            if (string.IsNullOrEmpty(qText))
                qText = phalit?.GetPastBirthFileText(nak, pada) ?? string.Empty;
            if (!string.IsNullOrEmpty(qText)) ctx.tt(qText);
            _ = lang;
        }

        private static void EmitGranthSoftWeb(AstroContext ctx, IPhalitDataProvider phalit, string lang, int lagRasi, int[] iRsi, int[] iHs)
        {
            string sTxt = phalit?.GetSignReadingByCol(iRsi[3], lang == "H" ? "Rsi_Reading_Granth_Soft_Web_H" : "Rsi_Reading_Granth_Soft_Web_E") ?? string.Empty;
            if (!string.IsNullOrEmpty(sTxt)) ctx.tt(sTxt);
            string bTxt = phalit?.GetBrgReadingByName("L" + lagRasi.ToString("00", CultureInfo.InvariantCulture) + "M" + iRsi[3].ToString("00", CultureInfo.InvariantCulture), lang, true) ?? string.Empty;
            if (!string.IsNullOrEmpty(bTxt)) ctx.tt(bTxt);
            for (int p = 2; p <= 10; p++)
            {
                string phTxt = phalit?.GetPlanetInHouseReadingByKey(PltFull9[p] + "-" + iHs[p], "Granth", lang) ?? string.Empty;
                if (!string.IsNullOrEmpty(phTxt)) ctx.tt(phTxt);
            }
        }

        private static void EmitGocharPhal(AstroContext ctx, IPhalitDataProvider phalit, string lang, int moonRasi, DateTime from, DateTime to)
        {
            ctx.tt("GOCHAR PHAL (" + from.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + " to " + to.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + ")");
            var ingresses = ctx.Providers?.RasPrves?.GetIngresses(null, from, to);
            if (ingresses != null)
            {
                foreach (var ing in ingresses)
                {
                    int hsFromMoon = iFNR(ing.SignNo - moonRasi, 12) + 1;
                    string r = phalit?.GetGocharPhalReading(ing.PlanetIndex, hsFromMoon, lang) ?? string.Empty;
                    ctx.tt(ing.DateText + " " + ing.PlanetCode + " -> " + RashiNames3[ing.SignNo] + " (House " + hsFromMoon + " from Moon) " + r);
                }
            }
        }

        private static void EmitGocharMoon(AstroContext ctx, IPhalitDataProvider phalit, string lang, int moonRasi)
        {
            for (int p = 2; p <= 10; p++)
            {
                int hs = iFNR(ctx.iRasi[p] - moonRasi, 12) + 1;
                string r = phalit?.GetGocharMoonReading(hs, lang) ?? phalit?.GetVarshGocharReading(p, hs, lang) ?? string.Empty;
                if (!string.IsNullOrEmpty(r)) ctx.tt(GrahaShort[p] + " from Moon (" + hs + "): " + r);
            }
        }

        private static void EmitGemPrescription(AstroContext ctx, IPhalitDataProvider phalit, string lang, int lagRasi, int[] iRsi)
        {
            ctx.tt("GEM PRESCRIPTION (LAGNA: " + RashiSanskrit[lagRasi] + ")");
            string gem = phalit?.GetUpayReading("GEM_" + lagRasi.ToString(CultureInfo.InvariantCulture), lang) ?? string.Empty;
            if (!string.IsNullOrEmpty(gem)) ctx.tt(gem);
            _ = iRsi;
        }

        private static void EmitGocharKundli(AstroContext ctx, int moonRasi)
        {
            double nowJdf = DT2JDF(ctx, ctx.Now, ctx.dBirthTime, ctx.dTimeZone, ctx.sCountry, ctx.sSummerTime);
            PlanetsLongLattDeclRet(ctx, nowJdf);
            ST_Lagn_Dasam(ctx, nowJdf, ctx.dLatt, ctx.dLong);
            ctx.Lag = VbCInt(FNTGR(FNQ(ctx.dPlt[1]))) + 1;
            ctx.Sun = VbCInt(FNTGR(FNQ(ctx.dPlt[2]))) + 1;
            ctx.Mon = VbCInt(FNTGR(FNQ(ctx.dPlt[3]))) + 1;
            ctx.Mar = VbCInt(FNTGR(FNQ(ctx.dPlt[4]))) + 1;
            ctx.Mer = VbCInt(FNTGR(FNQ(ctx.dPlt[5]))) + 1;
            ctx.Jup = VbCInt(FNTGR(FNQ(ctx.dPlt[6]))) + 1;
            ctx.Ven = VbCInt(FNTGR(FNQ(ctx.dPlt[7]))) + 1;
            ctx.Sat = VbCInt(FNTGR(FNQ(ctx.dPlt[8]))) + 1;
            ctx.Rah = VbCInt(FNTGR(FNQ(ctx.dPlt[9]))) + 1;
            ctx.Ket = VbCInt(FNTGR(FNQ(ctx.dPlt[10]))) + 1;
            ctx.tt("GOCHAR KUNDLI (Moon Rashi: " + RashiSanskrit[moonRasi] + ")");
            ctx.tt(Print_Kundli_Sng(ctx));
        }

        // =========================================================================
        // YogResearch (Port of YogResearch.vb)
        // =========================================================================

        public sealed class ResearchQueryRequest
        {
            public int OptYogIndex { get; set; } // 0..5
            public int CaseNumber { get; set; } = 1; // 1..39
            public int PlanetA { get; set; } = 2; // 2..10
            public int PlanetB { get; set; } = 3; // 2..10
            public int HouseNo { get; set; } = 1; // 1..12
            public int HouseB { get; set; } = 7; // 1..12
            public int RashiNo { get; set; } = 1; // 1..12
            public int LordNo { get; set; } = 1; // 1..12
            public string SphereSearch { get; set; } = string.Empty;
            public bool DirectRemarksSearch { get; set; }
            public int PlanetStatusFilter { get; set; } // 0=All, 1=Uchha, 2=Neech, 3=Own, 4=Astha, 5=Vakri
        }

        public sealed class ResearchMatchItem
        {
            public int SerialNo { get; set; }
            public string NativeName { get; set; } = string.Empty;
            public string Details { get; set; } = string.Empty;
        }

        public static List<ResearchMatchItem> RunResearchQuery(IEnumerable<NativeResearchRecord> records, ResearchQueryRequest req)
        {
            var results = new List<ResearchMatchItem>();
            if (records == null || req == null) return results;

            foreach (var rec in records)
            {
                if (rec.TempRecord) continue;

                if (!string.IsNullOrWhiteSpace(req.SphereSearch))
                {
                    if (req.DirectRemarksSearch)
                    {
                        if ((rec.Remarks ?? string.Empty).IndexOf(req.SphereSearch, StringComparison.OrdinalIgnoreCase) < 0)
                            continue;
                    }
                    else
                    {
                        int pipe = (rec.LifeSpheres ?? string.Empty).IndexOf('|');
                        string target = pipe >= 0 ? rec.LifeSpheres.Substring(pipe + 1) : (rec.LifeSpheres ?? string.Empty);
                        if (target.IndexOf(req.SphereSearch, StringComparison.OrdinalIgnoreCase) < 0)
                            continue;
                    }
                }

                // ConvertData_GotFrom_DataFile: build asc & planet signs/houses from NativeResearchRecord
                var rasi = new int[11];
                var hs = new int[11];
                int asc = Math.Max(1, Math.Min(12, rec.Asc));
                rasi[1] = asc;
                hs[1] = 1;
                for (int p = 2; p <= 10; p++)
                {
                    int houseVal = rec.PlanetHouses[p];
                    hs[p] = (houseVal >= 1 && houseVal <= 12) ? houseVal : 1;
                    rasi[p] = iFNR(asc + hs[p] - 2, 12) + 1;
                }

                // Lord of house i -> planet slot
                int[] lordOfRasi = { 0, 4, 7, 5, 3, 2, 5, 7, 4, 6, 8, 8, 6 };
                var hl = new int[13];
                for (int h = 1; h <= 12; h++)
                {
                    int signInH = iFNR(asc + h - 2, 12) + 1;
                    hl[h] = lordOfRasi[signInH];
                }

                bool match = EvaluateResearchCase(req, rec, rasi, hs, hl);
                if (!match) continue;

                if (req.PlanetStatusFilter > 0 && !MatchesStatusFilter(req.PlanetStatusFilter, req.PlanetA, rasi, rec))
                    continue;

                results.Add(new ResearchMatchItem
                {
                    SerialNo = rec.SerialNo,
                    NativeName = rec.NativeName,
                    Details = rec.BirthDateText + " " + rec.BirthPlace + (string.IsNullOrEmpty(rec.Remarks) ? "" : " | " + rec.Remarks)
                });
            }

            return results;
        }

        private static bool EvaluateResearchCase(ResearchQueryRequest req, NativeResearchRecord rec, int[] rasi, int[] hs, int[] hl)
        {
            int pA = Math.Max(2, Math.Min(10, req.PlanetA));
            int pB = Math.Max(2, Math.Min(10, req.PlanetB));
            int hA = Math.Max(1, Math.Min(12, req.HouseNo));
            int hB = Math.Max(1, Math.Min(12, req.HouseB));
            int rA = Math.Max(1, Math.Min(12, req.RashiNo));
            int lA = Math.Max(1, Math.Min(12, req.LordNo));

            switch (req.CaseNumber)
            {
                case 1: return hs[pA] == hA;
                case 2: return rasi[pA] == rA;
                case 3: return hs[pA] == hs[pB];
                case 4: return hs[hl[lA]] == hA;
                case 5: return rasi[hl[lA]] == rA;
                case 6: return iFNR(hs[pB] - hs[pA], 12) + 1 == hA; // Aspect / relative house
                case 7: return hs[hl[lA]] == hs[pA];
                case 8: return hs[hl[lA]] == hs[hl[Math.Max(1, Math.Min(12, hB))]];
                case 9: return rasi[1] == rA;
                case 10: return rasi[3] == rA;
                case 11: return rasi[2] == rA;
                case 12: return hs[hl[1]] == hs[hl[hB]];
                case 13: return hs[hl[9]] == hs[hl[10]] || IsAspecting(hs[hl[9]], hs[hl[10]], hl[9]); // Dharmakarmadhipati
                case 14: return iFNR(hs[6] - hs[3], 12) + 1 == 1 || iFNR(hs[6] - hs[3], 12) + 1 == 4 || iFNR(hs[6] - hs[3], 12) + 1 == 7 || iFNR(hs[6] - hs[3], 12) + 1 == 10; // Gajakesari
                case 15: return hs[5] == hs[2] || hs[5] == hA; // Budh-Aditya when hA=0/same house
                case 16: return rasi[pA] == rasi[pB];
                case 17: return hs[4] == 1 || hs[4] == 4 || hs[4] == 7 || hs[4] == 8 || hs[4] == 12; // Manglik
                case 18: return pA >= 4 && pA <= 8 && rec.VM[pA] == 1; // Vakri
                case 19: return pA >= 4 && pA <= 8 && rec.UA[pA] == 1; // Astha
                case 20: return IsExalted(pA, rasi[pA]);
                case 21: return IsDebilitated(pA, rasi[pA]);
                case 22: return IsOwnSign(pA, rasi[pA]);
                case 23: return rasi[hl[hA]] == hB && rasi[hl[hB]] == hA; // Parivartana (by sign or house)
                case 24: return hs[hl[hA]] == hB && hs[hl[hB]] == hA; // House exchange
                case 25: return hs[pA] == hA && rasi[pA] == rA;
                case 26: return hs[pA] == hA && hs[pB] == hB;
                case 27: return IsAspecting(hs[pA], hs[pB], pA);
                case 28: return IsAspecting(hs[pA], hA, pA);
                case 29: return rasi[pA] == rA && IsExalted(pA, rasi[pA]);
                case 30: return hs[9] == 1 && hs[10] == 7; // Kaal Sarp check indicator
                case 31: return hs[2] == 1;
                case 32: return hs[3] == 1;
                case 33: return hs[6] == 1 || hs[6] == 4 || hs[6] == 7 || hs[6] == 10; // Hamsa/Kendra
                case 34: return hs[7] == 1 || hs[7] == 4 || hs[7] == 7 || hs[7] == 10; // Malavya/Kendra
                case 35: return hs[8] == 1 || hs[8] == 4 || hs[8] == 7 || hs[8] == 10; // Sasa/Kendra
                case 36: return hs[hl[6]] == 6 || hs[hl[6]] == 8 || hs[hl[6]] == 12; // Vipreet Harsha
                case 37: return hs[hl[8]] == 6 || hs[hl[8]] == 8 || hs[hl[8]] == 12; // Vipreet Sarala
                case 38:
                {
                    // Safe bounds guard preserving YogResearch.vb Case 38 intent
                    if (req.HouseNo < 1 || req.HouseNo > 12) return false;
                    return hs[hl[12]] == 6 || hs[hl[12]] == 8 || hs[hl[12]] == 12; // Vipreet Vimala
                }
                case 39: return true; // PRINT ALL KUNDALIES, WITHOUT ANY CONDITION
                default: return false;
            }
        }

        private static bool MatchesStatusFilter(int filter, int planetSlot, int[] rasi, NativeResearchRecord rec)
        {
            if (planetSlot < 2 || planetSlot > 10) return false;
            switch (filter)
            {
                case 1: return IsExalted(planetSlot, rasi[planetSlot]);
                case 2: return IsDebilitated(planetSlot, rasi[planetSlot]);
                case 3: return IsOwnSign(planetSlot, rasi[planetSlot]);
                case 4: return planetSlot >= 4 && planetSlot <= 8 && rec.UA[planetSlot] == 1;
                case 5: return planetSlot >= 4 && planetSlot <= 8 && rec.VM[planetSlot] == 1;
                default: return true;
            }
        }

        private static bool IsAspecting(int fromHouse, int toHouse, int planetSlot)
        {
            int dist = iFNR(toHouse - fromHouse, 12) + 1;
            if (dist == 7) return true;
            if (planetSlot == 4 && (dist == 4 || dist == 8)) return true;
            if (planetSlot == 6 && (dist == 5 || dist == 9)) return true;
            if (planetSlot == 8 && (dist == 3 || dist == 10)) return true;
            return false;
        }

        private static bool IsExalted(int p, int r) =>
            (p == 2 && r == 1) || (p == 3 && r == 2) || (p == 4 && r == 10) ||
            (p == 5 && r == 6) || (p == 6 && r == 4) || (p == 7 && r == 12) || (p == 8 && r == 7);

        private static bool IsDebilitated(int p, int r) =>
            (p == 2 && r == 7) || (p == 3 && r == 8) || (p == 4 && r == 4) ||
            (p == 5 && r == 12) || (p == 6 && r == 10) || (p == 7 && r == 6) || (p == 8 && r == 1);

        private static bool IsOwnSign(int p, int r) =>
            (p == 2 && r == 5) || (p == 3 && r == 4) ||
            (p == 4 && (r == 1 || r == 8)) || (p == 5 && (r == 3 || r == 6)) ||
            (p == 6 && (r == 9 || r == 12)) || (p == 7 && (r == 2 || r == 7)) || (p == 8 && (r == 10 || r == 11));
    }
}
