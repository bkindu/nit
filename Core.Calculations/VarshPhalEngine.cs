using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    public sealed class VarshMuddaDashaRow
    {
        public string PlanetCode { get; set; } = string.Empty;
        public string FromDate { get; set; } = string.Empty;
        public string ToDate { get; set; } = string.Empty;
        public string Reading { get; set; } = string.Empty;
    }

    public sealed class VarshSahamItem
    {
        public string Name { get; set; } = string.Empty;
        public double Longitude { get; set; }
        public string Formatted { get; set; } = string.Empty;
    }

    public sealed class VarshPhalSummary
    {
        public string Subject { get; set; } = string.Empty;
        public string YearOfAge { get; set; } = string.Empty;
        public string BirthLine { get; set; } = string.Empty;
        public string PlaceLine { get; set; } = string.Empty;
        public string NakshatraLine { get; set; } = string.Empty;
    }

    public sealed class VarshPhalResult
    {
        public int TargetYear { get; set; }
        public int CompletedYears { get; set; }
        public int AgeYear => CompletedYears + 1;
        public double VarshParveshJdf { get; set; }
        public DateTime VarshParveshDate { get; set; }
        public double VarshParveshTimeHours { get; set; }
        public string BirthNakshatra { get; set; } = string.Empty;
        public string VarshNakshatra { get; set; } = string.Empty;
        public int MunthaRashi { get; set; }
        public bool IsNightBirthVarsh { get; set; }
        public bool IsNightBirthNatal { get; set; }
        public double[] VarshLongitudes { get; } = new double[11];
        public int[] VarshRashis { get; } = new int[11];
        public int[] VarshHouses { get; } = new int[11];
        public int[] BirthRashis { get; } = new int[11];
        public int[] HarshaBala { get; } = new int[9];
        public int[] SwochBala { get; } = new int[9];
        public int[] PurushIstriBala { get; } = new int[9];
        public int[] DiwaRatriBala { get; } = new int[9];
        public int[] TotalHarshAdiBala { get; } = new int[9];
        public int[] DristiOnLagna { get; } = new int[9];
        public int JanamLagnaPati { get; set; }
        public int VarshLagnaPati { get; set; }
        public int MunthaPati { get; set; }
        public int TriRashipati { get; set; }
        public int SamayPati { get; set; }
        public string TripatakaMoonVedha { get; set; } = string.Empty;
        public string TripatakaMoonConjunction { get; set; } = string.Empty;
        public List<VarshSahamItem> Sahams { get; } = new List<VarshSahamItem>();
        public List<VarshMuddaDashaRow> MuddaDashas { get; } = new List<VarshMuddaDashaRow>();
        public string ReportText { get; set; } = string.Empty;
        public VarshPhalSummary Summary { get; set; } = new VarshPhalSummary();
    }

    /// <summary>
    /// Port of qVarshPhal.vb + VarshPhalDashboardView.vb summary parser.
    /// </summary>
    public static class VarshPhalEngine
    {
        private static readonly int[] DashaYears =
            { 0, 7, 20, 6, 10, 7, 18, 16, 19, 17, 7, 20, 6, 10, 7, 18, 16, 19, 17, 7 };
        private static readonly string[] DashaLords =
            { "", "KET", "SUK", "SUR", "CHN", "MAN", "RAH", "GUR", "SAN", "BUD", "KET", "SUK", "SUR", "CHN", "MAN", "RAH", "GUR", "SAN", "BUD", "KET" };
        private static readonly int[] RashiLords =
            { 0, 4, 7, 5, 3, 2, 5, 7, 4, 6, 8, 8, 6 };

        public static VarshPhalResult Calculate(AstroContext ctx, string presentYearText = null, string lang = "E")
        {
            if (ctx == null) throw new ArgumentNullException(nameof(ctx));

            string yearText = string.IsNullOrWhiteSpace(presentYearText)
                ? (string.IsNullOrWhiteSpace(ctx.sPresentDate) ? ctx.Now.Year.ToString(CultureInfo.InvariantCulture) : ctx.sPresentDate)
                : presentYearText.Trim();
            if (!int.TryParse(yearText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int targetYear))
                targetYear = ctx.Now.Year;

            var result = new VarshPhalResult { TargetYear = targetYear };
            ctx.iLM = 5;
            ctx.iSp = 5;

            var dPlt_Birth = new double[13];
            var dPltS_Birth = new double[13];
            var iBirthRsi = new int[11];
            var dPlt_Vrs = new double[11];
            var dPltS_Vrs = new double[11];
            var iVarshRsi = new int[11];
            var iHsOfPltVrs = new int[13];

            for (int z = 1; z <= 10; z++)
            {
                dPlt_Birth[z] = ctx.dPlt[z];
                dPltS_Birth[z] = FNQ(ctx.dPlt[z]);
                iBirthRsi[z] = VbCInt(FNTGR(dPltS_Birth[z])) + 1;
                result.BirthRashis[z] = iBirthRsi[z];
            }

            double dJDF_Birth = ctx.dJDF;
            int iNakNum_Birth = VbCInt(FNTGR(FNR(dPlt_Birth[3] * 3.0 / 40.0, 27.0))) + 1;
            string sNakNam_Birth = NakName(iNakNum_Birth);
            result.BirthNakshatra = sNakNam_Birth;

            var dtJan1 = new DateTime(targetYear, 1, 1);
            double dJan1 = DT2JD(dtJan1);
            int iCompleted_Yrs = (int)Math.Floor((dJan1 - dJDF_Birth) / 365.2563628) + 1;
            result.CompletedYears = iCompleted_Yrs;

            double dJDF_Varsh = iCompleted_Yrs * 365.2563628 + dJDF_Birth;
            result.VarshParveshJdf = dJDF_Varsh;
            double dVrs_Parvesh_Time = FNR(24.0 * FNFR(dJDF_Varsh) + ctx.dTimeZone, 24.0);
            result.VarshParveshTimeHours = dVrs_Parvesh_Time;

            string txtDt = JD2DT(ctx, dJDF_Varsh);
            DateTime dtVrsParves = ParseDDMMYYYY(txtDt);
            result.VarshParveshDate = dtVrsParves;

            // Compute Varsh Parvesh longitudes & ascendant (leaves ctx.dPlt updated cleanly like VB6)
            PlanetsLongLattDeclRet(ctx, dJDF_Varsh);
            ST_Lagn_Dasam(ctx, dJDF_Varsh, ctx.dLatt, ctx.dLong);

            for (int z = 1; z <= 10; z++)
            {
                dPlt_Vrs[z] = ctx.dPlt[z];
                dPltS_Vrs[z] = FNQ(dPlt_Vrs[z]);
                iVarshRsi[z] = VbCInt(FNTGR(dPltS_Vrs[z])) + 1;
                iHsOfPltVrs[z] = iFNR(iVarshRsi[z] - iVarshRsi[1], 12) + 1;
                result.VarshLongitudes[z] = dPlt_Vrs[z];
                result.VarshRashis[z] = iVarshRsi[z];
                result.VarshHouses[z] = iHsOfPltVrs[z];
            }

            int iNakNam_Vrs = VbCInt(FNTGR(FNR(dPlt_Vrs[3] * 3.0 / 40.0, 27.0))) + 1;
            string sNakNam_Vrs = NakName(iNakNam_Vrs);
            result.VarshNakshatra = sNakNam_Vrs;

            // Mudda Dasha
            int iVrs_DasaLrd_Num = iFNR(iCompleted_Yrs + iNakNum_Birth - 2, 9);
            if (iVrs_DasaLrd_Num == 0) iVrs_DasaLrd_Num = 9;
            double dDASN = dJDF_Varsh / 365.242194;
            var sDasa_End = new string[20];
            for (int iMudDasa = 1; iMudDasa <= 9; iMudDasa++)
            {
                int q = iMudDasa + iVrs_DasaLrd_Num + 1;
                dDASN += (DashaYears[q] * (365.242194 / 120.0)) / 365.242194;
                string sDat = JD2DT(ctx, dDASN * 365.242194);
                sDasa_End[iMudDasa] = DashaLords[q] + " : " + sDat;
            }

            // Sahams
            string sNightBirth = FNR(dPlt_Vrs[2] - dPlt_Vrs[1], 360.0) < 180.0 ? "YES" : "NO";
            result.IsNightBirthVarsh = sNightBirth == "YES";
            var sSaham = new string[51];
            int qIdx = 0;

            double SahamCalc(string name, double p1, double p2, bool nightSwap = true)
            {
                qIdx++;
                if (nightSwap && sNightBirth == "YES")
                {
                    double tmp = p1; p1 = p2; p2 = tmp;
                }
                int iAA = FNR(p1 - p2, 360.0) < FNR(p1 - dPlt_Vrs[1], 360.0) ? 30 : 0;
                double val = FNR(p1 - p2 + dPlt_Vrs[1] + iAA, 360.0);
                string formatted = Ql(name, 8) + " " + RAKV(ctx, FNQ(val));
                sSaham[qIdx] = formatted;
                result.Sahams.Add(new VarshSahamItem { Name = name, Longitude = val, Formatted = formatted });
                return val;
            }

            // Mirrors qVarshPhal.vb lines 154-224 (Note VB6 VIDYA explicitly swaps dPlt1,dPlt2 before Saham_Help, AND Saham_Help swaps again at night)
            double dPNY = SahamCalc("PUNYA", ctx.dPlt[3], ctx.dPlt[2]);
            SahamCalc("VIDYA", ctx.dPlt[2], ctx.dPlt[3]);
            SahamCalc("YASH", ctx.dPlt[6], dPNY);
            SahamCalc("MAHATMYA", dPNY, ctx.dPlt[4]);
            SahamCalc("ASHA", ctx.dPlt[8], ctx.dPlt[7]);
            SahamCalc("BHRATRI", ctx.dPlt[6], ctx.dPlt[8], true); // swaps explicitly + inside Saham_Help? Wait: in VB6 lines 173-179, dPlt1/2 swapped on night AND Saham_Help swapped AGAIN! Let's replicate exact double-swap at night:
            // Fix BHRATRI & VYAPAR exact double-swap at night (swap cancels swap -> no net swap at night!):
            sSaham[6] = FormatSaham(ctx, "BHRATRI", ctx.dPlt[6], ctx.dPlt[8], dPlt_Vrs[1], false, out double bhrVal);
            result.Sahams[5].Longitude = bhrVal;
            result.Sahams[5].Formatted = sSaham[6];

            SahamCalc("PITRI", ctx.dPlt[8], ctx.dPlt[2]);
            SahamCalc("MATRI", ctx.dPlt[3], ctx.dPlt[7]);
            SahamCalc("PUTAR", ctx.dPlt[6], ctx.dPlt[3]);
            SahamCalc("JEEVA", ctx.dPlt[8], ctx.dPlt[6]);
            SahamCalc("KARMA", ctx.dPlt[4], ctx.dPlt[5]);
            SahamCalc("ROG", ctx.dPlt[1], ctx.dPlt[3]);
            SahamCalc("KALAH", ctx.dPlt[6], ctx.dPlt[4]);
            SahamCalc("BANDHU", ctx.dPlt[5], ctx.dPlt[3]);
            SahamCalc("VANIK", ctx.dPlt[3], ctx.dPlt[5]);
            SahamCalc("VIVAH", ctx.dPlt[7], ctx.dPlt[8]);
            SahamCalc("SHRADHA", ctx.dPlt[6], ctx.dPlt[4]);
            SahamCalc("VYAPAR", ctx.dPlt[4], ctx.dPlt[5]);
            sSaham[18] = FormatSaham(ctx, "VYAPAR", ctx.dPlt[4], ctx.dPlt[5], dPlt_Vrs[1], false, out double vprVal);
            result.Sahams[17].Longitude = vprVal;
            result.Sahams[17].Formatted = sSaham[18];

            SahamCalc("SHATRU", ctx.dPlt[4], ctx.dPlt[8]);

            // Header print
            ctx.Tx = Space(5) + (ctx.sCompanyName ?? string.Empty);
            string title = "VARSH PHAL OF " + ctx.sNativeName;
            ctx.tt(Space(Math.Max(0, 45 - title.Length / 2)) + title);
            string ageLine = "(For year of age = " + (iCompleted_Yrs + 1).ToString(CultureInfo.InvariantCulture) + ")";
            ctx.tt(Space(Math.Max(0, 45 - ageLine.Length / 2)) + ageLine);
            int iLen = Math.Max(0, 45 - ((ctx.sBirthPlace ?? string.Empty).Length + 25 + 11 + 8) / 2);
            ctx.tt(Space(iLen) + "Dt of birth : " + ctx.sBirthDt + " (" + (ctx.sBirthTime ?? string.Empty).Trim() + ")  Place : " + ctx.sBirthPlace);
            int nakLen = Math.Max(0, 40 - ("NAKSHATRA  (Janam/Varsh) = ".Length + sNakNam_Birth.Length + 3 + sNakNam_Vrs.Length) / 2);
            ctx.tt(Space(nakLen) + "NAKSHATRA  (Janam/Varsh) = " + sNakNam_Birth + " / " + sNakNam_Vrs);
            ctx.tt(Space(ctx.iSp) + "  GRAHA SPASTA       VARSHA DASA                    SAHAMS                    ");
            ctx.tt(Space(ctx.iSp) + "----------------  ----------------  ------------------------------------------");

            // Muntha
            int iMuntha = iFNR(iCompleted_Yrs + VbCInt(FNTGR(dPltS_Birth[1])) + 1, 12);
            if (iMuntha == 0) iMuntha = 12;
            iMuntha -= 1;
            result.MunthaRashi = iMuntha;
            string sMunth = RAKV(ctx, dPltS_Birth[1]);
            string twoDigitMun = "0" + iMuntha.ToString(CultureInfo.InvariantCulture);
            sMunth = twoDigitMun.Substring(twoDigitMun.Length - 2) + (sMunth.Length >= 9 ? sMunth.Substring(sMunth.Length - 9) : sMunth);

            for (int iPlt = 1; iPlt <= 9; iPlt++)
            {
                ctx.sPltNam[iPlt] = Choose(iPlt, "ASC", "SUN", "MON", "MAR", "MER", "JUP", "VEN", "SAT", "RAH", "KET");
                if (iPlt == 1) ctx.tt(Space(ctx.iLM) + "MUN" + Space(2) + sMunth + "\r\n");
                ctx.Tx += Space(ctx.iLM) + ctx.sPltNam[iPlt] + Space(2) + RAKV(ctx, dPltS_Vrs[iPlt]);
                ctx.Tx += Space(2) + sDasa_End[iPlt];
                ctx.Tx += Space(2) + (sSaham[iPlt * 2 - 1] ?? string.Empty) + Space(2) + (sSaham[iPlt * 2] ?? string.Empty) + "\r\n";
            }

            // Tripataka Vedha Chakra
            var iRsi_in3Pataka = new int[11];
            int addMoon = (iCompleted_Yrs + 1) % 9;
            if (addMoon != 0) addMoon -= 1;
            iRsi_in3Pataka[1] = VbCInt(FNTGR(dPltS_Birth[3] + 1 + addMoon)) % 12;
            if (iRsi_in3Pataka[1] == 0) iRsi_in3Pataka[1] = 12;

            int addPlts = (iCompleted_Yrs + 1) % 4;
            if (addPlts != 0) addPlts -= 1;
            for (int z = 2; z <= 10; z++)
            {
                iRsi_in3Pataka[z] = VbCInt(FNTGR(dPltS_Birth[z] + 1 + addPlts)) % 12;
                if (iRsi_in3Pataka[z] == 0) iRsi_in3Pataka[z] = 12;
            }
            ctx.Lag = VbCInt(FNTGR(dPltS_Birth[1])) + 1;
            iRsi_in3Pataka[3] = iRsi_in3Pataka[1];
            ctx.Mon = iRsi_in3Pataka[3];

            string vedhaMoon = TriPatakaVedh(ctx, iRsi_in3Pataka, ctx.Mon);
            string conjMoon = "NO PLANET."; // Matches qVarshPhal.vb line 538 local var shadow
            result.TripatakaMoonVedha = vedhaMoon;
            result.TripatakaMoonConjunction = conjMoon;

            string triTxt = Space(10) + "In TRIPTAKA CHAKAR, Chander is having VEDHA with " + vedhaMoon + "\r\n" +
                            "                              Chander is having conjunction with " + conjMoon + "\r\n";
            ctx.Tx += triTxt;

            ctx.tt("JANAM KUNDLI");
            ctx.Lag = iBirthRsi[1]; ctx.Sun = iBirthRsi[2]; ctx.Mon = iBirthRsi[3]; ctx.Mar = iBirthRsi[4]; ctx.Mer = iBirthRsi[5];
            ctx.Jup = iBirthRsi[6]; ctx.Ven = iBirthRsi[7]; ctx.Sat = iBirthRsi[8]; ctx.Rah = iBirthRsi[9]; ctx.Ket = iBirthRsi[10];
            ctx.tt(Print_Kundli_Sng(ctx));

            ctx.tt("VARSH KUNDLI");
            ctx.Lag = iVarshRsi[1]; ctx.Sun = iVarshRsi[2]; ctx.Mon = iVarshRsi[3]; ctx.Mar = iVarshRsi[4]; ctx.Mer = iVarshRsi[5];
            ctx.Jup = iVarshRsi[6]; ctx.Ven = iVarshRsi[7]; ctx.Sat = iVarshRsi[8]; ctx.Rah = iVarshRsi[9]; ctx.Ket = iVarshRsi[10];
            ctx.tt(Print_Kundli_Sng(ctx));

            // Harsh-Adi Bal
            var swb = result.SwochBala;
            if (iVarshRsi[2] == 1 || iVarshRsi[2] == 5) swb[2] = 5;
            if (iVarshRsi[3] == 2 || iVarshRsi[3] == 4) swb[3] = 5;
            if (iVarshRsi[4] == 1 || iVarshRsi[4] == 8 || iVarshRsi[4] == 10) swb[4] = 5;
            if (iVarshRsi[5] == 3 || iVarshRsi[5] == 6) swb[5] = 5;
            if (iVarshRsi[6] == 4 || iVarshRsi[6] == 9 || iVarshRsi[6] == 12) swb[6] = 5;
            if (iVarshRsi[7] == 2 || iVarshRsi[7] == 7 || iVarshRsi[7] == 12) swb[7] = 5;
            if (iVarshRsi[8] == 7 || iVarshRsi[8] == 10 || iVarshRsi[8] == 11) swb[8] = 5;

            var hb = result.HarshaBala;
            if (iHsOfPltVrs[2] == 9) hb[2] = 5;
            if (iHsOfPltVrs[3] == 3) hb[3] = 5;
            if (iHsOfPltVrs[4] == 6) hb[4] = 5;
            if (iHsOfPltVrs[5] == 1) hb[5] = 5;
            if (iHsOfPltVrs[6] == 11) hb[6] = 5;
            if (iHsOfPltVrs[7] == 5) hb[7] = 5;
            if (iHsOfPltVrs[8] == 12) hb[8] = 5;

            var pib = result.PurushIstriBala;
            for (int z = 2; z <= 8; z++)
            {
                int h = iHsOfPltVrs[z];
                if ((z == 2 || z == 4 || z == 6) && (h == 4 || h == 5 || h == 6 || h == 10 || h == 11 || h == 12)) pib[z] = 5;
                if ((z == 3 || z == 5 || z == 7 || z == 8) && (h == 1 || h == 2 || h == 3 || h == 7 || h == 8 || h == 9)) pib[z] = 5;
            }

            if (FNR(dPlt_Birth[2] - dPlt_Birth[1], 360.0) < 180.0) sNightBirth = "YES";
            result.IsNightBirthNatal = sNightBirth == "YES";
            var drb = result.DiwaRatriBala;
            for (int z = 2; z <= 8; z++)
            {
                if (sNightBirth == "NO" && (z == 2 || z == 4 || z == 6)) drb[z] = 5;
                if (sNightBirth == "YES" && (z == 3 || z == 5 || z == 7 || z == 8)) drb[z] = 5;
            }

            var b = result.TotalHarshAdiBala;
            for (int z = 2; z <= 8; z++) b[z] = hb[z] + swb[z] + pib[z] + drb[z];

            int iTriRsiPati = sNightBirth == "YES"
                ? int.Parse(Choose(iVarshRsi[1], "6", "3", "5", "4", "2", "7", "8", "7", "8", "4", "6", "3"), CultureInfo.InvariantCulture)
                : int.Parse(Choose(iVarshRsi[1], "2", "7", "8", "7", "6", "3", "5", "4", "8", "4", "6", "3"), CultureInfo.InvariantCulture);

            int iSamayPati = sNightBirth == "YES" ? 3 : 2;
            int jlIdx = VbCInt(FNTGR(iBirthRsi[1])) + 1;
            if (jlIdx == 13) jlIdx = 1;
            int iJanamLgnPati = RashiLords[jlIdx];
            int iVarshLgnPati = RashiLords[iVarshRsi[1]];
            int iMunthaPati = (iMuntha >= 1 && iMuntha <= 12) ? RashiLords[iMuntha] : 0;

            result.JanamLagnaPati = iJanamLgnPati;
            result.VarshLagnaPati = iVarshLgnPati;
            result.MunthaPati = iMunthaPati;
            result.TriRashipati = iTriRsiPati;
            result.SamayPati = iSamayPati;

            var d7 = result.DristiOnLagna;
            for (int z = 2; z <= 8; z++)
            {
                int h = iHsOfPltVrs[z];
                if (h == 1 || h == 7) d7[z] = 60;
                else if (h == 3) d7[z] = 40;
                else if (h == 11) d7[z] = 10;
                else if (h == 4 || h == 10) d7[z] = 15;
                else if (h == 5 || h == 9) d7[z] = 45;
                else d7[z] = 0;
            }

            ctx.iLM = 5;
            ctx.iSp = 5;
            const int I = 4;
            string PltNameSafe(int slot) => (slot >= 1 && slot < ctx.sPltNam.Length) ? (ctx.sPltNam[slot] ?? string.Empty) : string.Empty;

            ctx.tt(Space(ctx.iSp + 12) + "BAL SADHAN" + Space(33) + "PANCH-ADHIKARI");
            ctx.tt(Space(ctx.iSp + 8) + "SUR CHA MAN BUD GUR SHU SAN" + Space(8) + "Janam  Varash Muntha-  Trira-  Samyesh");
            ctx.tt(Space(ctx.iLM) + "Harash " + Qi(hb[2], I) + Qi(hb[3], I) + Qi(hb[4], I) + Qi(hb[5], I) + Qi(hb[6], I) + Qi(hb[7], I) + Qi(hb[8], I) + Space(8) + "L.Pati L.pati thesh    sipati         ");
            ctx.tt(Space(ctx.iLM) + "Sawoch " + Qi(swb[2], I) + Qi(swb[3], I) + Qi(swb[4], I) + Qi(swb[5], I) + Qi(swb[6], I) + Qi(swb[7], I) + Qi(swb[8], I));
            ctx.Tx += "     " + StrDup(43, '-') + "\r";
            ctx.Tx += Space(ctx.iLM) + "Pur.Ist" + Qi(pib[2], I) + Qi(pib[3], I) + Qi(pib[4], I) + Qi(pib[5], I) + Qi(pib[6], I) + Qi(pib[7], I) + Qi(pib[8], I);
            ctx.Tx += "    " + Qi(PltNameSafe(iJanamLgnPati), I + 4) + Qi(PltNameSafe(iVarshLgnPati), I + 4) + Qi(PltNameSafe(iMunthaPati), I + 4) + Qi(PltNameSafe(iTriRsiPati), I + 4) + Qi(PltNameSafe(iSamayPati), I + 4);
            ctx.tt(Space(ctx.iLM) + "Din-Rat" + Qi(drb[2], I) + Qi(drb[3], I) + Qi(drb[4], I) + Qi(drb[5], I) + Qi(drb[6], I) + Qi(drb[7], I) + Qi(drb[8], I));
            ctx.Tx += "    Bal " + Qi(b[iJanamLgnPati], I) + Qi(b[iVarshLgnPati], I + 4) + Qi(b[iMunthaPati], I + 4) + Qi(b[iTriRsiPati], I + 4) + Qi(b[ctx.iSp], I + 4);
            ctx.tt(Space(ctx.iLM + 9) + StrDup(27, '-') + "\r");
            ctx.Tx += Space(ctx.iLM) + "Bal Yog" + Qi(b[2], I) + Qi(b[3], I) + Qi(b[4], I) + Qi(b[5], I) + Qi(b[6], I) + Qi(b[7], I) + Qi(b[8], I);
            ctx.Tx += " Dristi " + Qi(d7[iJanamLgnPati], I) + Qi(d7[iVarshLgnPati], I + 4) + Qi(d7[iMunthaPati], I + 4) + Qi(d7[iTriRsiPati], I + 4) + Qi(d7[ctx.iSp], I + 4);

            Print_NewPage(ctx);
            ctx.tt("...");

            ctx.iLM = 10;
            string sDtFrom = dtVrsParves.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            ctx.tt(string.Empty);
            string lCode = string.IsNullOrWhiteSpace(lang) ? "E" : lang.Trim().ToUpperInvariant();
            string fontTag = lCode == "H" ? "Kundli" : (lCode == "P" ? "Asees" : "Courier New");

            const string map = "SUR1SUNCHN2MONMAN3MARBUD4MERGUR5JUPSUK6VENSAN7SATRAH8RAHKET9KET";
            for (int iMudDasa = 1; iMudDasa <= 9; iMudDasa++)
            {
                string fullEnd = sDasa_End[iMudDasa];
                string sTo = fullEnd.Substring(fullEnd.Length - 10);
                string sDasaPati = fullEnd.Substring(0, 3);
                string dispFrom = sDtFrom;
                string dispTo = sTo;
                string dispPlt = sDasaPati;

                if (fontTag == "Kundli")
                {
                    dispFrom = dispFrom.Replace(".", "-") + " ls ";
                    dispTo = dispTo.Replace(".", "-") + " rd % o\"kZ n'kk ";
                    dispPlt = English2Hindi(dispPlt);
                }
                else if (fontTag == "Asees")
                {
                    dispFrom = dispFrom.Replace(".", "^") + " s'A ";
                    dispTo = dispTo.Replace(".", "^") + " se L toP dPk ";
                    dispPlt = English2Punjabi(dispPlt);
                }

                ctx.tt(dispFrom + dispTo + dispPlt);
                sDtFrom = sTo;

                int pos = map.IndexOf(sDasaPati, StringComparison.Ordinal);
                int pltSlot = int.Parse(map.Substring(pos + 3, 1), CultureInfo.InvariantCulture) + 1;
                int hs = iHsOfPltVrs[pltSlot];
                string reading = ctx.Providers?.Phalit?.GetVarshGocharReading(pltSlot, hs, lCode) ?? string.Empty;
                ctx.tt(reading);
                ctx.tt(string.Empty);

                result.MuddaDashas.Add(new VarshMuddaDashaRow
                {
                    PlanetCode = sDasaPati,
                    FromDate = dispFrom,
                    ToDate = sTo,
                    Reading = reading
                });
            }

            result.ReportText = ctx.Tx;
            result.Summary = ParseSummary(ctx.Tx);
            return result;
        }

        public static VarshPhalSummary ParseSummary(string text)
        {
            text = text ?? string.Empty;
            string subject = After(text, "VARSH PHAL OF ");
            if (string.IsNullOrEmpty(subject)) subject = "Stored Varsh Phal report";
            string birthLine = After(text, "Dt of birth :");
            int placeAt = birthLine.IndexOf("Place :", StringComparison.OrdinalIgnoreCase);
            if (placeAt >= 0) birthLine = birthLine.Substring(0, placeAt);

            return new VarshPhalSummary
            {
                Subject = subject,
                YearOfAge = After(text, "year of age =").TrimEnd(')').Trim(),
                BirthLine = birthLine.Trim(),
                PlaceLine = After(text, "Place :"),
                NakshatraLine = After(text, "NAKSHATRA")
            };
        }

        private static string After(string text, string token)
        {
            int at = text.IndexOf(token, StringComparison.OrdinalIgnoreCase);
            if (at < 0) return string.Empty;
            string rest = text.Substring(at + token.Length).Trim();
            if (token.Equals("NAKSHATRA", StringComparison.OrdinalIgnoreCase))
            {
                int eq = rest.IndexOf('=');
                if (eq >= 0) rest = rest.Substring(eq + 1).Trim();
            }
            int lineEnd = rest.IndexOfAny(new[] { '\n', '\r' });
            if (lineEnd >= 0) rest = rest.Substring(0, lineEnd);
            return rest.Trim();
        }

        private static string FormatSaham(AstroContext ctx, string name, double p1, double p2, double vrsLag, bool swap, out double val)
        {
            if (swap) { double t = p1; p1 = p2; p2 = t; }
            int iAA = FNR(p1 - p2, 360.0) < FNR(p1 - vrsLag, 360.0) ? 30 : 0;
            val = FNR(p1 - p2 + vrsLag + iAA, 360.0);
            return Ql(name, 8) + " " + RAKV(ctx, FNQ(val));
        }

        private static string TriPatakaVedh(AstroContext ctx, int[] iRsi_in3Pataka, int iMonLgn_or_Lgn)
        {
            int iC = 0;
            string sTxt1 = string.Empty;
            for (int iPlt = 2; iPlt <= 10; iPlt++)
            {
                if (iPlt == 3) continue;
                int r = iRsi_in3Pataka[iPlt];
                bool match = false;
                switch (iMonLgn_or_Lgn)
                {
                    case 1: match = r == 4 || r == 7 || r == 10; break;
                    case 2: match = r == 3 || r == 6 || r == 9; break;
                    case 3: match = r == 2 || r == 8 || r == 11; break;
                    case 4: match = r == 1 || r == 7 || r == 10; break;
                    case 5: match = r == 6 || r == 9 || r == 12; break;
                    case 6: match = r == 2 || r == 5 || r == 11; break;
                    case 7: match = r == 1 || r == 4 || r == 10; break;
                    case 8: match = r == 3 || r == 9 || r == 12; break;
                    case 9: match = r == 2 || r == 5 || r == 8; break;
                    case 10: match = r == 1 || r == 4 || r == 7; break;
                    case 11: match = r == 3 || r == 6 || r == 12; break;
                    case 12: match = r == 5 || r == 8 || r == 11; break;
                }
                if (match) { iC++; sTxt1 = ctx.sPltNam[iPlt] + " "; }
            }
            return iC == 0 ? "NO PLANET." : sTxt1;
        }

        private static DateTime ParseDDMMYYYY(string text)
        {
            if (DateTime.TryParseExact(text.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                return dt;
            return DateTime.Today;
        }

        private static string NakName(int nak) => Choose(nak,
            "ASHWINI", "BHARANI", "KRITIKA", "ROHINI", "MRIGSHIRA", "ARDRA", "PUNARVASU", "PUSHYA", "ASHLESHA",
            "MAGHA", "P.PHALGUNI", "U.PHALGUNI", "HASTA", "CHITRA", "SWATI", "VISAKHA", "ANURADHA", "JYESTHA",
            "MOOLA", "P.SHADA", "U.SHADA", "SHARAWAN", "DHANISTHA", "SHATBHISHA", "P.BHADRAPAD", "U.BHADRAPAD", "REVATI");

        private static string Qi(int v, int width) => Qi(v.ToString(CultureInfo.InvariantCulture), width);

        private static string Qi(string txt, int width)
        {
            string s = Space(width) + (txt ?? string.Empty);
            return s.Substring(s.Length - width);
        }

        private static string English2Hindi(string s)
        {
            switch (s)
            {
                case "KET": return "dsrq";
                case "SUK": return "'kqØ";
                case "SUR": return "lw;Z";
                case "CHN": return "paæek";
                case "MAN": return "eaxy";
                case "RAH": return "jkgq";
                case "GUR": return "xq#";
                case "SAN": return "'kfu";
                case "BUD": return "cq/k";
                default: return s;
            }
        }

        private static string English2Punjabi(string s)
        {
            switch (s)
            {
                case "KET": return "e/s{";
                case "SUK": return "P[Zeo";
                case "SUR": return ";{oi";
                case "CHN": return "uzdowk";
                case "MAN": return "wzrb";
                case "RAH": return "okj{";
                case "GUR": return "fpqj;gsh";
                case "SAN": return "PBh";
                case "BUD": return "p[ZX";
                default: return s;
            }
        }
    }
}
