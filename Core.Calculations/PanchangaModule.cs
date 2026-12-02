using System;
using System.Collections.Generic;
using System.Globalization;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    public static class RahuKaalTable
    {
        public static string Clock(int vaar)
        {
            switch (vaar)
            {
                case 1: return "04.30 pm to 06.00 pm";
                case 2: return "07.30 am to 09.00 am";
                case 3: return "03.00 pm to 04.30 pm";
                case 4: return "12.00 Nn to 01.30 pm";
                case 5: return "01.30 pm to 03.00 pm";
                case 6: return "10.30 am to 12.00 Nn";
                case 7: return "09.00 am to 10.30 am";
                default: return string.Empty;
            }
        }
    }

    public static class HinduVaar
    {
        public static string Name(int vaar)
        {
            switch (vaar)
            {
                case 1: return "Ravivaar Sunday";
                case 2: return "Somvaar Monday";
                case 3: return "Mangalvaar Tuesday";
                case 4: return "Budhvaar Wednesday";
                case 5: return "Guruvaar Thursday";
                case 6: return "Shukravaar Friday";
                case 7: return "Shanivaar Saturday";
                default: return string.Empty;
            }
        }
    }

    public static class ChaturGhatika
    {
        public static IReadOnlyList<string> DayNames(int vaar)
        {
            switch (vaar)
            {
                case 1: return new[] { "UDVEGA", "CHARA", "LABHA", "AMRITA", "KAAL", "SHUBHA", "ROGA", "UDVEGA" };
                case 2: return new[] { "AMRITA", "KAAL", "SHUBHA", "ROGA", "UDVEGA", "CHARA", "LABHA", "AMRITA" };
                case 3: return new[] { "ROGA", "UDVEGA", "CHARA", "LABHA", "AMRITA", "KAAL", "SHUBHA", "ROGA" };
                case 4: return new[] { "LABHA", "AMRITA", "KAAL", "SHUBHA", "ROGA", "UDVEGA", "CHARA", "LABHA" };
                case 5: return new[] { "SHUBHA", "ROGA", "UDVEGA", "CHARA", "LABHA", "AMRITA", "KAAL", "SHUBHA" };
                case 6: return new[] { "CHARA", "LABHA", "AMRITA", "KAAL", "SHUBHA", "ROGA", "UDVEGA", "CHARA" };
                case 7: return new[] { "KAAL", "SHUBHA", "ROGA", "UDVEGA", "CHARA", "LABHA", "AMRITA", "KAAL" };
                default: return Array.Empty<string>();
            }
        }

        public static double PartStart(double sunrise, double sunset, int index)
        {
            double dinman = sunset - sunrise;
            return sunrise + dinman / 8.0 * (index - 1);
        }

        public static string Effect(string name)
        {
            switch ((name ?? string.Empty).ToUpperInvariant())
            {
                case "UDVEGA": return "Source of worry";
                case "CHARA": return "Good for travel";
                case "LABHA": return "Gains and profit";
                case "AMRITA": return "Good for health";
                case "KAAL": return "Problems likely";
                case "SHUBHA": return "Auspicious";
                case "ROGA": return "Disease risk";
                default: return string.Empty;
            }
        }
    }

    /// <summary>Port of aPanchanga.vb and PanchangBridge.vb.</summary>
    public static class PanchangaModule
    {
        private sealed class State
        {
            public int T, T1, T2;
            public string sSrTithiName = "", sSrKrnNam = "", sSrYogNam = "", sSrNakNam = "";
            public double dSrTitBukGP, dSrTitBogGP, dSrTitKulGP;
            public double dSrKrnBukGP, dSrKrnBogGP, dSrKrnKulGP;
            public double dSrYogBukGP, dSrYogBogGP, dSrYogKulGP;
            public double dSrNakBukGP, dSrNakBogGP, dSrNakKulGP;
            public double dBirthTitBukGP, dBirthTitBogGP, dBirthTitKulGP;
            public double dBirthKrnBukGP, dBirthKrnBogGP, dBirthKrnKulGP;
            public double dBirthYogBukGP, dBirthYogBogGP, dBirthYogKulGP;
            public double dBirthNakBukGP, dBirthNakBogGP, dBirthNakKulGP;
            public double dBirthNakBukKla, dBirthNakBogKla;
#pragma warning disable CS0649
            public double dSunSyn;
#pragma warning restore CS0649
            public double dMeanSun, dEarthInclination, dDecOfSun;
            public double dMeanAnomalySun, dEquationOfTime, dChar_Pal;
            public double dLMTC, dLMT, dGMT, dRatriMaan, dArdhRatri;
            public double dApparentNoon, dPalbha;
            public int iSrTitNum, iSrKrnNum, iSrYogNum, iSrNakNum, iBirthKrnNum;
            public int iSunSynNum, iSaurMonthNum;
            public int iVikramSamvat, iSakaSamvat;
            public int iNak108Num, iRsiNum, iPayaNum;
            public string sTitEndingTm = "", sKrnEndingTm = "", sYogEndingTm = "", sNakEndingTm = "";
            public string sDecOfSunNS = "", sEquationOfTimePN = "", sChar_Pal_PN = "";
            public string sNakNam = "", sRashiName = "", sRashiPati = "", sRashiNameFrom = "", sNameLetter = "";
            public string sGhatMas = "", sGhatTit = "", sGhatVar = "", sGhatNak = "";
            public string sGhatYog = "", sGhatKrn = "", sGhatPrhr = "", sGhatLgn = "";
            public string sDate = "";
        }

        public static void Panchang_Calc_and_Print(AstroContext ctx)
        {
            var st = new State();

            SunRiseSetTimeZST(ctx, ctx.dJDF, ctx.dLatt, ctx.dLong, ctx.dTimeZone, ctx.sSummerTime);
            ctx.sSunRiseTime = Format_RAK(ctx, FNDM(ctx, ctx.dSunRiseTime));
            ctx.sSunSetTime = Format_RAK(ctx, FNDM(ctx, ctx.dSunSetTime));

            ctx.iVaarAnkHindu = VaarAnkHindu(ctx, ctx.dJDF, ctx.dBirthTime, ctx.dLong, ctx.dLatt, ctx.dTimeZone, ctx.sSummerTime);
            if (ctx.iVaarAnkHindu == 0) ctx.iVaarAnkHindu = 7;
            ctx.iX = Weekday(ctx.dtBirth);
            ctx.sEngDayOfWeek = Choose(ctx.iX, "SUN", "MON", "TUES", "WEDNES", "THURS", "FRI", "SATUR") + "DAY";

            ctx.dBirthIstKalGp = IshatKaalGPdec(ctx, ctx.dJDF, ctx.dLatt, ctx.dLong);

            FnPanchang(ctx, ctx.dJDFsr, 10, ctx.dLong, ctx.dLatt, ctx.dTimeZone, ctx.sSummerTime);
            ctx.dJDFsr = VbCDbl(ctx.sData[22]);

            st.sSrTithiName = ctx.sData[0];
            st.iSrTitNum = VbCInt(ctx.sData[1]);
            st.dSrTitBukGP = VbCDbl(ctx.sData[2]);
            ctx.dX = (ctx.dJDFsr + 5.5 / 24.0) - st.dSrTitBukGP / (2.5 * 24.0);
            st.sTitEndingTm = JD2DT(ctx, ctx.dX) + " " + Kla(ctx, FNDM(ctx, FNFR(ctx.dX) * 24.0));
            st.dSrTitBogGP = VbCDbl(ctx.sData[3]);
            ctx.dX = st.dSrTitBogGP / (2.5 * 24.0) + ctx.dJDFsr + 5.5 / 24.0;
            st.sTitEndingTm += " to " + JD2DT(ctx, ctx.dX) + " " + Kla(ctx, FNDM(ctx, FNFR(ctx.dX) * 24.0)) + " hours.";
            st.dSrTitKulGP = st.dSrTitBukGP + st.dSrTitBogGP;

            st.sSrKrnNam = ctx.sData[4];
            st.iSrKrnNum = VbCInt(ctx.sData[5]);
            st.dSrKrnBukGP = VbCDbl(ctx.sData[6]);
            ctx.dX = (ctx.dJDFsr + 5.5 / 24.0) - st.dSrKrnBukGP / (2.5 * 24.0);
            st.sKrnEndingTm = JD2DT(ctx, ctx.dX) + " " + Kla(ctx, FNDM(ctx, FNFR(ctx.dX) * 24.0));
            st.dSrKrnBogGP = VbCDbl(ctx.sData[7]);
            ctx.dX = st.dSrKrnBogGP / (2.5 * 24.0) + ctx.dJDFsr + 5.5 / 24.0;
            st.sKrnEndingTm += " to " + JD2DT(ctx, ctx.dX) + " " + Kla(ctx, FNDM(ctx, FNFR(ctx.dX) * 24.0)) + " hours.";
            st.dSrKrnKulGP = st.dSrKrnBukGP + st.dSrKrnBogGP;

            st.sSrYogNam = ctx.sData[8];
            st.iSrYogNum = VbCInt(ctx.sData[9]);
            st.dSrYogBukGP = VbCDbl(ctx.sData[10]);
            ctx.dX = st.dSrYogBukGP / (2.5 * 24.0) + ctx.dJDFsr + 5.5 / 24.0;
            st.sYogEndingTm = JD2DT(ctx, ctx.dX) + " " + Kla(ctx, FNDM(ctx, FNFR(ctx.dX) * 24.0)) + " hours.";
            ctx.dX = (ctx.dJDFsr + 5.5 / 24.0) - st.dSrYogBukGP / (2.5 * 24.0);
            st.sYogEndingTm = JD2DT(ctx, ctx.dX) + " " + Kla(ctx, FNDM(ctx, FNFR(ctx.dX) * 24.0));
            st.dSrYogBogGP = VbCDbl(ctx.sData[11]);
            ctx.dX = st.dSrYogBogGP / (2.5 * 24.0) + ctx.dJDFsr + 5.5 / 24.0;
            st.sYogEndingTm += " to " + JD2DT(ctx, ctx.dX) + " " + Kla(ctx, FNDM(ctx, FNFR(ctx.dX) * 24.0)) + " hours.";
            st.dSrYogKulGP = st.dSrYogBukGP + st.dSrYogBogGP;

            st.sSrNakNam = ctx.sData[12];
            st.iSrNakNum = VbCInt(ctx.sData[13]);
            st.dSrNakBukGP = VbCDbl(ctx.sData[14]);
            ctx.dX = (ctx.dJDFsr + 5.5 / 24.0) - st.dSrNakBukGP / (2.5 * 24.0);
            st.sNakEndingTm = JD2DT(ctx, ctx.dX) + " " + Kla(ctx, FNDM(ctx, FNFR(ctx.dX) * 24.0));
            st.dSrNakBogGP = VbCDbl(ctx.sData[15]);
            ctx.dX = st.dSrNakBogGP / (2.5 * 24.0) + ctx.dJDFsr + 5.5 / 24.0;
            st.sNakEndingTm += " to " + JD2DT(ctx, ctx.dX) + " " + Kla(ctx, FNDM(ctx, FNFR(ctx.dX) * 24.0)) + " hours.";
            st.dSrNakKulGP = st.dSrNakBukGP + st.dSrNakBogGP;

            FnPanchang(ctx, ctx.dJDF, ctx.dBirthTime, ctx.dLong, ctx.dLatt, ctx.dTimeZone, ctx.sSummerTime);

            ctx.sBirthTitNam = ctx.sData[0];
            ctx.iBirthTitNum = VbCInt(ctx.sData[1]);
            st.dBirthTitBukGP = VbCDbl(ctx.sData[2]);
            st.dBirthTitBogGP = VbCDbl(ctx.sData[3]);
            st.dBirthTitKulGP = st.dBirthTitBukGP + st.dBirthTitBogGP;

            ctx.sBirthKrnNam = ctx.sData[4];
            st.iBirthKrnNum = VbCInt(ctx.sData[5]);
            st.dBirthKrnBukGP = VbCDbl(ctx.sData[6]);
            st.dBirthKrnBogGP = VbCDbl(ctx.sData[7]);
            st.dBirthKrnKulGP = st.dBirthKrnBukGP + st.dBirthKrnBogGP;

            ctx.sBirthYogNam = ctx.sData[8];
            ctx.iBirthYogNum = VbCInt(ctx.sData[9]);
            st.dBirthYogBukGP = VbCDbl(ctx.sData[10]);
            st.dBirthYogBogGP = VbCDbl(ctx.sData[11]);
            st.dBirthYogKulGP = st.dBirthYogBukGP + st.dBirthYogBogGP;

            ctx.sBirthNakNam = ctx.sData[12];
            ctx.iBirthNakNum = VbCInt(ctx.sData[13]);
            st.dBirthNakBukGP = VbCDbl(ctx.sData[14]);
            st.dBirthNakBogGP = VbCDbl(ctx.sData[15]);
            ctx.dX = st.dBirthNakBogGP / (2.5 * 24.0) + ctx.dJDFsr + 5.5 / 24.0;
            ctx.Txt = JD2DT(ctx, ctx.dX) + " upto " + Kla(ctx, FNDM(ctx, FNFR(ctx.dX) * 24.0)) + " hours.";
            st.dBirthNakKulGP = st.dBirthNakBukGP + st.dBirthNakBogGP;
            st.dBirthNakBukKla = VbCDbl(ctx.sData[16]);
            st.dBirthNakBogKla = VbCDbl(ctx.sData[17]);
            ctx.iBirthNakCharan = VbCInt(ctx.sData[18]);

            ctx.iVaarAnkHindu = VbCInt(ctx.sData[19]);
            ctx.dSunRiseTime = VbCDbl(ctx.sData[20]);
            ctx.dSunSetTime = VbCDbl(ctx.sData[21]);
            ctx.dJDFsr = VbCDbl(ctx.sData[22]);
            ctx.dJDFss = VbCDbl(ctx.sData[23]);
            ctx.sPakshName = ctx.sData[24];
            st.sRashiName = ctx.sData[25];
            st.iSaurMonthNum = VbCInt(ctx.sData[29]);
            st.iSunSynNum = VbCInt(ctx.sData[30]);
            ctx.sSaurMonthName = ctx.sData[31];
            ctx.sGolaName = ctx.sData[32];
            ctx.sAyanNam = ctx.sData[33];
            ctx.sRituName = ctx.sData[34];
            ctx.iPrabhavadiSamvatsarNum = VbCInt(ctx.sData[35]);
            ctx.sPrabhavadiSamvatsarNam = ctx.sData[36];
            st.iVikramSamvat = VbCInt(ctx.sData[37]);
            st.iSakaSamvat = VbCInt(ctx.sData[38]);

            ctx.dBirthIstKalGp = IshatKaalGPdec(ctx, ctx.dJDF, ctx.dLatt, ctx.dLong);

            ctx.iX = Weekday(ctx.dtBirth);
            ctx.sEngDayOfWeek = Choose(ctx.iX, "SUN", "MON", "TUES", "WEDNES", "THURS", "FRI", "SATUR") + "DAY";
            if (ctx.iVaarAnkHindu == 0) ctx.iVaarAnkHindu = 7;
            ctx.sVaarHindu = Choose(ctx.iVaarAnkHindu, "RAVI", "SOM", "MANGAL", "BUDH", "GURU", "SHUKAR", "SHANI") + "VAAR";

            st.iNak108Num = (ctx.iBirthNakNum - 1) * 4 + ctx.iBirthNakCharan;
            st.iRsiNum = VbCInt(FNTGR(ctx.dPltS[3]) + 1);
            ctx.iX = VbCInt(FNTGR(ctx.dPltS[1]) + 1);
            st.iPayaNum = iFNR(st.iRsiNum - ctx.iX, 12) + 1;
            ctx.sPayaNam = Choose(st.iPayaNum, "SVARN", "RAJAT", "TAMAR", "LAUH", "RAJAT",
                "SVARN", "TAMAR", "LAUH", "RAJAT", "TAMAR", "SVARN", "LAUH");
            ctx.sSunSignName = Choose(st.iSunSynNum, "ARIES", "TAURUS",
                "GEMINI", "CANCER", "LEO", "VIRGO", "LIBRA", "SCORPIO", "SAGITTARIUS",
                "CAPRICORN", "AQUARIUS", "PISCES");

            st.dMeanSun = FNFR((279.205588 + ctx.dJDF * 0.98564735) / 360.0 + 100.0) * 360.0;
            st.dEarthInclination = 23.4523 - 0.46845 / 3600.0 * ctx.dJDF / (float)36525.0 + 9.21 / 3600.0 *
                FNCS(FNR((259.211362 - 1934.138634 * ctx.dJDF), 360.0));
            // Note: st.dSunSyn stays uninitialized (0.0) exactly as in VB6 aPanchanga.vb
            st.dDecOfSun = FNASN(FNSN(st.dSunSyn) * FNSN(st.dEarthInclination));
            if (st.dDecOfSun < 0)
                st.sDecOfSunNS = Format_RA(ctx, FNDM(ctx, Math.Abs(st.dDecOfSun))) + " SOUTH";
            else
                st.sDecOfSunNS = Format_RA(ctx, FNDM(ctx, Math.Abs(st.dDecOfSun))) + " NORTH";

            st.dMeanAnomalySun = FNFR(2.994397 + ctx.dJDF / 365.25964) * 360.0;
            st.dEquationOfTime = FNDG(ctx, 9.520001) * FNSN(2.0 * st.dMeanSun) - FNDG(ctx, 7.4) * FNSN(st.dMeanAnomalySun)
                - FNDG(ctx, 0.05) * FNSN(2.0 * st.dMeanAnomalySun) - FNDG(ctx, 0.13) * FNSN(4.0 * st.dMeanSun);
            if (st.dEquationOfTime < 0)
                st.sEquationOfTimePN = Format_RA(ctx, FNDM(ctx, Math.Abs(st.dEquationOfTime))) + "(-)";
            else
                st.sEquationOfTimePN = Format_RA(ctx, FNDM(ctx, Math.Abs(st.dEquationOfTime))) + "(+)";

            st.dChar_Pal = FNASN(FNTN(ctx.dLatt) * FNTN(st.dDecOfSun)) * 4.0;
            if (st.dChar_Pal < 0)
                st.sChar_Pal_PN = Format_RA(ctx, Math.Abs(st.dChar_Pal)) + "(-)m";
            else
                st.sChar_Pal_PN = Format_RA(ctx, Math.Abs(st.dChar_Pal)) + "(+)m";

            st.dLMTC = (82.5 - ctx.dLong) * 4.0;
            st.dLMT = FNDM(ctx, FNR(ctx.dBirthTime - st.dLMTC / 60.0, 24.0) + 0.00005);
            st.dGMT = FNR(ctx.dBirthTime - ctx.dTimeZone, 24.0);

            ctx.dDinmaan = (ctx.dSunSetTime - ctx.dSunRiseTime) * 2.5;
            st.dRatriMaan = 60.0 - ctx.dDinmaan;
            st.dArdhRatri = ctx.dDinmaan + st.dRatriMaan / 2.0;
            st.dApparentNoon = (ctx.dSunSetTime - ctx.dSunRiseTime) / 2.0 + ctx.dSunRiseTime;
            st.dPalbha = 12.0 * FNTN(ctx.dLatt);

            ctx.Txt = Hora_Sangya(ctx, ctx.dPlt[3]);
            st.sNakNam = ctx.sAry[0];
            ctx.sYoni = ctx.sAry[1];
            ctx.sGana = ctx.sAry[2];
            ctx.sNadi = ctx.sAry[3];
            ctx.sYunja = ctx.sAry[4];
            st.sRashiName = ctx.sAry[5];
            st.sRashiPati = ctx.sAry[6];
            ctx.sVrn = ctx.sAry[7];
            ctx.sVsy = ctx.sAry[8];
            ctx.sHnsk = ctx.sAry[9];
            ctx.sRashiNameFrom = ctx.sAry[10];
            ctx.sNameLetter = ctx.sAry[11];
            ctx.sVrgNam = ctx.sAry[12];
            st.sGhatMas = ctx.sAry[13];
            st.sGhatTit = ctx.sAry[14];
            st.sGhatVar = ctx.sAry[15];
            st.sGhatNak = ctx.sAry[16];
            st.sGhatYog = ctx.sAry[17];
            st.sGhatKrn = ctx.sAry[18];
            st.sGhatPrhr = ctx.sAry[19];
            st.sGhatLgn = ctx.sAry[20];

            Prn_HoroPanchang(ctx, st);
            ctx.LastHoroscopeBoard = BuildBoardPairs(ctx, st);
        }

        private static void Prn_HoroPanchang(AstroContext ctx, State st)
        {
            st.T = 7;
            st.T1 = 15;
            st.T2 = 20;
            ctx.iLnl = 80;
            ctx.Txt = "";

            tt(ctx, "");
            tt(ctx, "");
            tt(ctx, "");
            tt(ctx, "");
            tt(ctx, Space(50 - Len("HOROSCOPE") / 2) + "HOROSCOPE");
            tt(ctx, Space(50 - Len(ctx.sNativeName) / 2) + ctx.sNativeName);
            tt(ctx, "");

            ctx.sX = ctx.sGender == "Male" ? "S/o " : "D/o ";
            tt(ctx, Space(st.T1) + Ql("Gender", st.T2) + Ql(ctx.sGender, st.T2) + ctx.sX + ctx.sFatherName);
            tt(ctx, "");
            tt(ctx, Space(st.T) + "BIRTH DATA");
            tt(ctx, Space(st.T) + "----------");
            tt(ctx, Space(st.T1) + Ql("DATE OF BIRTH", st.T2) + Ql(ctx.sBirthDt, st.T2) + Ql("BIRTH TIME", st.T2) + Ql(ctx.sBirthTime, st.T2));

            LinePrnInCol(ctx, st, "DAY (Eng)", ctx.sEngDayOfWeek, "BIRTH PLACE", ctx.sBirthPlace);
            ctx.Txt = ctx.dLong < 0 ? " WEST" : " EAST";
            ctx.Txt1 = ctx.dLatt < 0 ? " SOUTH" : " NORTH";
            LinePrnInCol(ctx, st, "LONGITUDE", Format(FNDM(ctx, ctx.dLong), "##0.00") + ctx.Txt, "LATITUDE", Format(FNDM(ctx, ctx.dLatt), "##0.00") + ctx.Txt1);
            tt(ctx, "");

            tt(ctx, Space(st.T) + "CALENDARICAL TERMS (NORTH INDIAN)");
            tt(ctx, Space(st.T) + StrDup(35, "-"));
            LinePrnInCol(ctx, st, "SAMVATSAR", ctx.sPrabhavadiSamvatsarNam, "VIKRAMI SAMVAT", Trim(VbStr(st.iVikramSamvat)));
            LinePrnInCol(ctx, st, "SAKA SAMVAT", Trim(VbStr(st.iSakaSamvat)), "AYAN", ctx.sAyanNam);
            LinePrnInCol(ctx, st, "GOLA", ctx.sGolaName, "RITU", ctx.sRituName);
            LinePrnInCol(ctx, st, "SAUR MAAS", ctx.sSaurMonthName, "PAKSHA", ctx.sPakshName);
            tt(ctx, "");

            tt(ctx, Space(st.T) + "SURYODYA KAALIK PANCHANG");
            if (ctx.sCountry == "INDIA")
            {
                ctx.Txt = " AM";
                ctx.Txt1 = " PM";
            }
            else
            {
                ctx.Txt = " AM (LMT)";
                ctx.Txt1 = " PM (LMT)";
            }

            LinePrnInCol(ctx, st, "TITHI", st.sSrTithiName, "SUN RISE", Format_RAK(ctx, FNDM(ctx, ctx.dSunRiseTime)));
            LinePrnInCol(ctx, st, "NAKSHATRA", st.sSrNakNam, "SUN SET", Format_RAK(ctx, FNDM(ctx, ctx.dSunSetTime - 12.0)));
            LinePrnInCol(ctx, st, "YOGA", st.sSrYogNam, "ISHATKAL", Format_RAK(ctx, FNDM(ctx, ctx.dBirthIstKalGp)) + " Ghatyadi");
            LinePrnInCol(ctx, st, "KARAN", st.sSrKrnNam, "DINMAN", Format_RAK(ctx, FNDM(ctx, ctx.dDinmaan)) + " Ghatyadi");

            if (ctx.sCountry == "INDIA")
            {
                tt(ctx, Space(st.T) + "Tit:" + VbReplace(st.sTitEndingTm, "  ", " ") + " Var:" + Format_RAK(ctx, FNDM(ctx, ctx.dSunRiseTime)) + " to next sunrise");
                tt(ctx, Space(st.T) + "Krn:" + VbReplace(st.sKrnEndingTm, "  ", " ") + "Yog:" + VbReplace(st.sYogEndingTm, "  ", " "));
                tt(ctx, Space(st.T) + "Nak:" + st.sNakEndingTm);
            }

            tt(ctx, Space(st.T) + "TAATKALIK PANCHANG (CURRENT)");
            tt(ctx, Space(st.T) + StrDup(28, "-") + Space(20) + "Ghati-Platamak Bhukat/Bhogya");
            LinePrnInCol(ctx, st, "", "", "Bhukat", "Bhogya");
            LinePrnInCol(ctx, st, "TITHI", ctx.sBirthTitNam, Format_RA(ctx, FNDM(ctx, st.dBirthTitBukGP)), Format_RA(ctx, FNDM(ctx, st.dBirthTitBogGP)));
            LinePrnInCol(ctx, st, "VAAR (Hindu)", ctx.sVaarHindu, Format_RA(ctx, FNDM(ctx, st.dBirthTitBukGP)), Format_RA(ctx, FNDM(ctx, st.dBirthTitBogGP)));
            LinePrnInCol(ctx, st, "YOGA", ctx.sBirthYogNam, Format_RA(ctx, FNDM(ctx, st.dBirthYogBukGP)), Format_RA(ctx, FNDM(ctx, st.dBirthYogBogGP)));
            LinePrnInCol(ctx, st, "KARAN", ctx.sBirthKrnNam, Format_RA(ctx, FNDM(ctx, st.dBirthKrnBukGP)), Format_RA(ctx, FNDM(ctx, st.dBirthKrnBogGP)));
            LinePrnInCol(ctx, st, "NAKSHATRA", ctx.sBirthNakNam, Format_RA(ctx, FNDM(ctx, st.dBirthNakBukGP)), Format_RA(ctx, FNDM(ctx, st.dBirthNakBogGP)));
            LinePrnInCol(ctx, st, "CHARAN", Trim(VbStr(ctx.iBirthNakCharan)), "BHUKAT", Format(st.dBirthNakBukKla + 0.000000005, "00000") + " Vikala");
            LinePrnInCol(ctx, st, "BHABHOG", "48000 Vikalas", "BHOGYA", Format(st.dBirthNakBogKla + 0.000000005, "00000") + " Vikala");
            tt(ctx, "");
            tt(ctx, Space(st.T) + "HORA CHAKRAM");

            LinePrnInCol(ctx, st, "RASHI", st.sRashiName, "RASHIPATI", st.sRashiPati);
            LinePrnInCol(ctx, st, "VARAN", ctx.sVrn, "VASHYA", ctx.sVsy);
            LinePrnInCol(ctx, st, "HANSAK", ctx.sHnsk, "RASHI NAME", ctx.sRashiNameFrom);
            LinePrnInCol(ctx, st, "YONI", ctx.sYoni, "GANA", ctx.sGana);
            LinePrnInCol(ctx, st, "NADI", ctx.sNadi, "YUNJA", ctx.sYunja);
            LinePrnInCol(ctx, st, "NAME LETTER", ctx.sNameLetter, "VARAG", ctx.sVrgNam);
            LinePrnInCol(ctx, st, "PAYA", ctx.sPayaNam, "SUN SIGN", ctx.sSunSignName);

            tt(ctx, Space(st.T) + "GHAT CHAKRAM");
            LinePrnInCol(ctx, st, "MAAS", st.sGhatMas, "TITHIES", st.sGhatTit);
            LinePrnInCol(ctx, st, "VAAR", st.sGhatVar, "NAKSHATAR", st.sGhatNak);
            LinePrnInCol(ctx, st, "YOG", st.sGhatYog, "KARAN", st.sGhatKrn);
            LinePrnInCol(ctx, st, "PRAHAR", st.sGhatPrhr, "LAGAN", st.sGhatLgn);

            switch (st.iRsiNum)
            {
                case 1: ctx.sAry[2] = "04"; ctx.sAry[3] = "01"; ctx.sAry[4] = "05"; ctx.sAry[5] = "02"; ctx.sAry[6] = "06"; ctx.sAry[7] = "07"; ctx.sAry[8] = "03"; ctx.sAry[9] = "08"; ctx.sAry[10] = "08"; ctx.sAry[11] = "MANGAL "; ctx.sAry[12] = "PI."; ctx.sAry[13] = "KSHATRIYA"; ctx.sAry[14] = "NAR  "; ctx.sAry[15] = "KARUR "; ctx.sAry[16] = "CHAR      "; ctx.sAry[17] = "RAKAT    "; break;
                case 2: ctx.sAry[2] = "08"; ctx.sAry[3] = "05"; ctx.sAry[4] = "09"; ctx.sAry[5] = "06"; ctx.sAry[6] = "10"; ctx.sAry[7] = "10"; ctx.sAry[8] = "07"; ctx.sAry[9] = "07"; ctx.sAry[10] = "07"; ctx.sAry[11] = "SHUKAR "; ctx.sAry[12] = "VA."; ctx.sAry[13] = "VAISYA   "; ctx.sAry[14] = "ISTRI"; ctx.sAry[15] = "SAUMYA"; ctx.sAry[16] = "SATHIR    "; ctx.sAry[17] = "SHWET    "; break;
                case 3: ctx.sAry[2] = "12"; ctx.sAry[3] = "09"; ctx.sAry[4] = "01"; ctx.sAry[5] = "10"; ctx.sAry[6] = "02"; ctx.sAry[7] = "03"; ctx.sAry[8] = "11"; ctx.sAry[9] = "06"; ctx.sAry[10] = "10"; ctx.sAry[11] = "BUDH   "; ctx.sAry[12] = "SA."; ctx.sAry[13] = "SHOODRA  "; ctx.sAry[14] = "NAR  "; ctx.sAry[15] = "KARUR "; ctx.sAry[16] = "DVISWABHAV"; ctx.sAry[17] = "HARIT    "; break;
                case 4: ctx.sAry[2] = "07"; ctx.sAry[3] = "02"; ctx.sAry[4] = "06"; ctx.sAry[5] = "03"; ctx.sAry[6] = "07"; ctx.sAry[7] = "08"; ctx.sAry[8] = "04"; ctx.sAry[9] = "04"; ctx.sAry[10] = "01"; ctx.sAry[11] = "CHANDRA"; ctx.sAry[12] = "KA."; ctx.sAry[13] = "VIPRA    "; ctx.sAry[14] = "ISTRI"; ctx.sAry[15] = "SAUMYA"; ctx.sAry[16] = "CHAR      "; ctx.sAry[17] = "PANDU    "; break;
                case 5: ctx.sAry[2] = "09"; ctx.sAry[3] = "06"; ctx.sAry[4] = "10"; ctx.sAry[5] = "07"; ctx.sAry[6] = "11"; ctx.sAry[7] = "12"; ctx.sAry[8] = "08"; ctx.sAry[9] = "05"; ctx.sAry[10] = "11"; ctx.sAry[11] = "SURYA  "; ctx.sAry[12] = "PI."; ctx.sAry[13] = "KSHATRIYA"; ctx.sAry[14] = "NAR  "; ctx.sAry[15] = "KARUR "; ctx.sAry[16] = "SATHIR    "; ctx.sAry[17] = "DHOOMRA  "; break;
                case 6: ctx.sAry[2] = "01"; ctx.sAry[3] = "10"; ctx.sAry[4] = "02"; ctx.sAry[5] = "11"; ctx.sAry[6] = "03"; ctx.sAry[7] = "04"; ctx.sAry[8] = "12"; ctx.sAry[9] = "10"; ctx.sAry[10] = "05"; ctx.sAry[11] = "BUDH   "; ctx.sAry[12] = "VA."; ctx.sAry[13] = "VAISYA   "; ctx.sAry[14] = "ISTRI"; ctx.sAry[15] = "SAUMYA"; ctx.sAry[16] = "DVISWABHAV"; ctx.sAry[17] = "CHITKABRA"; break;
                case 7: ctx.sAry[2] = "06"; ctx.sAry[3] = "03"; ctx.sAry[4] = "07"; ctx.sAry[5] = "04"; ctx.sAry[6] = "08"; ctx.sAry[7] = "09"; ctx.sAry[8] = "05"; ctx.sAry[9] = "12"; ctx.sAry[10] = "06"; ctx.sAry[11] = "SHUKAR "; ctx.sAry[12] = "SA."; ctx.sAry[13] = "SHOODRA  "; ctx.sAry[14] = "NAR  "; ctx.sAry[15] = "KARUR "; ctx.sAry[16] = "CHAR      "; ctx.sAry[17] = "KRISHNA  "; break;
                case 8: ctx.sAry[2] = "10"; ctx.sAry[3] = "07"; ctx.sAry[4] = "01"; ctx.sAry[5] = "08"; ctx.sAry[6] = "12"; ctx.sAry[7] = "01"; ctx.sAry[8] = "09"; ctx.sAry[9] = "01"; ctx.sAry[10] = "04"; ctx.sAry[11] = "MANGAL "; ctx.sAry[12] = "KA."; ctx.sAry[13] = "VIPRA    "; ctx.sAry[14] = "ISTRI"; ctx.sAry[15] = "SAUMYA"; ctx.sAry[16] = "SATHIR    "; ctx.sAry[17] = "LAK.     "; break;
                case 9: ctx.sAry[2] = "07"; ctx.sAry[3] = "04"; ctx.sAry[4] = "08"; ctx.sAry[5] = "05"; ctx.sAry[6] = "09"; ctx.sAry[7] = "10"; ctx.sAry[8] = "06"; ctx.sAry[9] = "02"; ctx.sAry[10] = "02"; ctx.sAry[11] = "GURU   "; ctx.sAry[12] = "PI."; ctx.sAry[13] = "KSHATRIYA"; ctx.sAry[14] = "NAR  "; ctx.sAry[15] = "KARUR "; ctx.sAry[16] = "DVISWABHAV"; ctx.sAry[17] = "PEET     "; break;
                case 10: ctx.sAry[2] = "11"; ctx.sAry[3] = "08"; ctx.sAry[4] = "12"; ctx.sAry[5] = "09"; ctx.sAry[6] = "01"; ctx.sAry[7] = "02"; ctx.sAry[8] = "10"; ctx.sAry[9] = "09"; ctx.sAry[10] = "03"; ctx.sAry[11] = "SHANI  "; ctx.sAry[12] = "VA."; ctx.sAry[13] = "VAISYA   "; ctx.sAry[14] = "ISTRI"; ctx.sAry[15] = "SAUMYA"; ctx.sAry[16] = "CHAR      "; ctx.sAry[17] = "KRISHNA  "; break;
                case 11: ctx.sAry[2] = "02"; ctx.sAry[3] = "11"; ctx.sAry[4] = "03"; ctx.sAry[5] = "12"; ctx.sAry[6] = "04"; ctx.sAry[7] = "05"; ctx.sAry[8] = "01"; ctx.sAry[9] = "11"; ctx.sAry[10] = "12"; ctx.sAry[11] = "SHANI  "; ctx.sAry[12] = "SA."; ctx.sAry[13] = "SHOODRA  "; ctx.sAry[14] = "NAR  "; ctx.sAry[15] = "KARUR "; ctx.sAry[16] = "SATHIR    "; ctx.sAry[17] = "DHOOMRA  "; break;
                case 12: ctx.sAry[2] = "03"; ctx.sAry[3] = "12"; ctx.sAry[4] = "04"; ctx.sAry[5] = "01"; ctx.sAry[6] = "05"; ctx.sAry[7] = "06"; ctx.sAry[8] = "02"; ctx.sAry[9] = "03"; ctx.sAry[10] = "09"; ctx.sAry[11] = "GURU   "; ctx.sAry[12] = "KA."; ctx.sAry[13] = "VIPRA    "; ctx.sAry[14] = "ISTRI"; ctx.sAry[15] = "SAUMYA"; ctx.sAry[16] = "DVISWABHAV"; ctx.sAry[17] = "SHAWET   "; break;
            }

            if (ctx.sGender == "Female")
            {
                ctx.sAry[1] = Choose(st.iRsiNum, "1", "8", "7", "9", "4", "3", "6", "2", "10", "11", "5", "12");
            }

            tt(ctx, Space(st.T) + "Surya=" + VbCStr(VbCInt(ctx.sAry[2])) + " Chander=" + VbCStr(VbCInt(ctx.sAry[3])) + " Mangal=" + VbCStr(VbCInt(ctx.sAry[4])) + " Budha=" + VbCStr(VbCInt(ctx.sAry[5])) + " Guru=" + VbCStr(VbCInt(ctx.sAry[6])) + " Sukar=" + VbCStr(VbCInt(ctx.sAry[7])) + " Shani=" + VbCStr(VbCInt(ctx.sAry[8])) + " Rahu=" + VbCStr(VbCInt(ctx.sAry[9])) + " Ketu=" + VbCStr(VbCInt(ctx.sAry[10])) + " Grah=" + ctx.sAry[11]);
            tt(ctx, Space(st.T) + "Dhanya=" + Trim(ctx.sAry[12]) + " Jati=" + Trim(ctx.sAry[13]) + " Gender=" + Trim(ctx.sAry[14]) + " Karuradi=" + Trim(ctx.sAry[15]) + " Charadi=" + Trim(ctx.sAry[16]) + " Varna=" + Trim(ctx.sAry[17]));

            tt(ctx, Space(st.T) + "MISCELLANEOUS DATA");
            LinePrnInCol(ctx, st, "APPARENT NOON", Format_RAK(ctx, VbCDbl(VbStr(FNDM(ctx, st.dApparentNoon)))), "G.M.T.", Format_RAK(ctx, VbCDbl(VbStr(FNDM(ctx, st.dGMT)))));
            LinePrnInCol(ctx, st, "LOCAL MEAN TIME", Format_RAK(ctx, VbCDbl(VbStr(FNDM(ctx, st.dLMT)))), "DECLINATION OF SUN", st.sDecOfSunNS);
            LinePrnInCol(ctx, st, "SIDEREAL TIME", Format_RAK(ctx, VbCDbl(VbStr(FNDM(ctx, ctx.dSiderealTime / 15.0)))), "AYANAMSA", Format_RAK(ctx, VbCDbl(VbStr(FNDM(ctx, ctx.dAyanamsa)))));
            LinePrnInCol(ctx, st, "VELANTAR", st.sEquationOfTimePN, "CHARA PAL", st.sChar_Pal_PN);
            LinePrnInCol(ctx, st, "PALBHA", Format_RAK(ctx, VbCDbl(VbStr(FNDM(ctx, st.dPalbha)))) + " Anguladi", "MEAN SUN", Format_RAKV(ctx, FNQ(FNR(st.dMeanSun - ctx.dAyanamsa, 360.0))));
            LinePrnInCol(ctx, st, "WAR TIME CORR.", ctx.sWarTimeCorr, "TRUE RAHU", Format_RAKV(ctx, VbCDbl(VbStr(FNQ(ctx.dRahuTrue)))));
            tt(ctx, "");

            var now = ctx.Now;
            st.sDate = now.Day + "." + now.Month + "." + now.Year;
            tt(ctx, Space(st.T) + "Ref: " + ctx.sRef + " (Dt of Printing : " + st.sDate + ")");
            tt(ctx, Space(st.T) + StrDup(ctx.iLnl, "-"));
            tt(ctx, Space(st.T) + ctx.sCompanyName);
            Print_NewPage(ctx);
        }

        private static HoroscopeBoardData BuildBoardPairs(AstroContext ctx, State st)
        {
            var board = new HoroscopeBoardData();
            string child = ctx.sGender == "Male" ? "S/o" : "D/o";
            string east = ctx.dLong < 0 ? " WEST" : " EAST";
            string north = ctx.dLatt < 0 ? " SOUTH" : " NORTH";
            board.Birth.Add(Pair("Gender", ctx.sGender));
            board.Birth.Add(Pair(child, ctx.sFatherName));
            board.Birth.Add(Pair("Date of Birth", ctx.sBirthDt));
            board.Birth.Add(Pair("Birth Time", ctx.sBirthTime));
            board.Birth.Add(Pair("Day (Eng)", ctx.sEngDayOfWeek));
            board.Birth.Add(Pair("Birth Place", ctx.sBirthPlace));
            board.Birth.Add(Pair("Longitude", Format(FNDM(ctx, ctx.dLong), "##0.00") + east));
            board.Birth.Add(Pair("Latitude", Format(FNDM(ctx, ctx.dLatt), "##0.00") + north));

            board.Calendar.Add(Pair("Samvatsar", ctx.sPrabhavadiSamvatsarNam));
            board.Calendar.Add(Pair("Vikrami Samvat", Trim(VbStr(st.iVikramSamvat))));
            board.Calendar.Add(Pair("Saka Samvat", Trim(VbStr(st.iSakaSamvat))));
            board.Calendar.Add(Pair("Ayan", ctx.sAyanNam));
            board.Calendar.Add(Pair("Gola", ctx.sGolaName));
            board.Calendar.Add(Pair("Ritu", ctx.sRituName));
            board.Calendar.Add(Pair("Saur Maas", ctx.sSaurMonthName));
            board.Calendar.Add(Pair("Paksha", ctx.sPakshName));

            board.Sunrise.Add(Pair("Tithi", st.sSrTithiName));
            board.Sunrise.Add(Pair("Nakshatra", st.sSrNakNam));
            board.Sunrise.Add(Pair("Yoga", st.sSrYogNam));
            board.Sunrise.Add(Pair("Karan", st.sSrKrnNam));
            board.Sunrise.Add(Pair("Sun Rise", Format_RAK(ctx, FNDM(ctx, ctx.dSunRiseTime))));
            board.Sunrise.Add(Pair("Sun Set", Format_RAK(ctx, FNDM(ctx, ctx.dSunSetTime - 12.0))));
            board.Sunrise.Add(Pair("Ishatkal", Format_RAK(ctx, FNDM(ctx, ctx.dBirthIstKalGp)) + " Ghatyadi"));
            board.Sunrise.Add(Pair("Dinman", Format_RAK(ctx, FNDM(ctx, ctx.dDinmaan)) + " Ghatyadi"));
            board.Sunrise.Add(Pair("Tit", VbReplace(st.sTitEndingTm, "  ", " ")));
            board.Sunrise.Add(Pair("Var", Format_RAK(ctx, FNDM(ctx, ctx.dSunRiseTime)) + " to next sunrise"));
            board.Sunrise.Add(Pair("Krn", VbReplace(st.sKrnEndingTm, "  ", " ")));
            board.Sunrise.Add(Pair("Yog", VbReplace(st.sYogEndingTm, "  ", " ")));
            board.Sunrise.Add(Pair("Nak", st.sNakEndingTm));

            board.Current.Add(Pair("Tithi", ctx.sBirthTitNam + "  —  " + Format_RA(ctx, FNDM(ctx, st.dBirthTitBukGP)) + " / " + Format_RA(ctx, FNDM(ctx, st.dBirthTitBogGP))));
            board.Current.Add(Pair("Vaar (Hindu)", ctx.sVaarHindu + "  —  " + Format_RA(ctx, FNDM(ctx, st.dBirthTitBukGP)) + " / " + Format_RA(ctx, FNDM(ctx, st.dBirthTitBogGP))));
            board.Current.Add(Pair("Yoga", ctx.sBirthYogNam + "  —  " + Format_RA(ctx, FNDM(ctx, st.dBirthYogBukGP)) + " / " + Format_RA(ctx, FNDM(ctx, st.dBirthYogBogGP))));
            board.Current.Add(Pair("Karan", ctx.sBirthKrnNam + "  —  " + Format_RA(ctx, FNDM(ctx, st.dBirthKrnBukGP)) + " / " + Format_RA(ctx, FNDM(ctx, st.dBirthKrnBogGP))));
            board.Current.Add(Pair("Nakshatra", ctx.sBirthNakNam + "  —  " + Format_RA(ctx, FNDM(ctx, st.dBirthNakBukGP)) + " / " + Format_RA(ctx, FNDM(ctx, st.dBirthNakBogGP))));
            board.Current.Add(Pair("Charan / Bhukat", Trim(VbStr(ctx.iBirthNakCharan)) + " / " + Format(st.dBirthNakBukKla + 0.000000005, "00000") + " Vikala"));
            board.Current.Add(Pair("Bhabhog / Bhogya", "48000 Vikalas / " + Format(st.dBirthNakBogKla + 0.000000005, "00000") + " Vikala"));

            board.Hora.Add(Pair("Rashi", st.sRashiName));
            board.Hora.Add(Pair("Rashipati", st.sRashiPati));
            board.Hora.Add(Pair("Varan", ctx.sVrn));
            board.Hora.Add(Pair("Vashya", ctx.sVsy));
            board.Hora.Add(Pair("Hansak", ctx.sHnsk));
            board.Hora.Add(Pair("Rashi Name", ctx.sRashiNameFrom));
            board.Hora.Add(Pair("Yoni", ctx.sYoni));
            board.Hora.Add(Pair("Gana", ctx.sGana));
            board.Hora.Add(Pair("Nadi", ctx.sNadi));
            board.Hora.Add(Pair("Yunja", ctx.sYunja));
            board.Hora.Add(Pair("Name Letter", ctx.sNameLetter));
            board.Hora.Add(Pair("Varag", ctx.sVrgNam));
            board.Hora.Add(Pair("Paya", ctx.sPayaNam));
            board.Hora.Add(Pair("Sun Sign", ctx.sSunSignName));

            board.Ghat.Add(Pair("Maas", st.sGhatMas));
            board.Ghat.Add(Pair("Tithies", st.sGhatTit));
            board.Ghat.Add(Pair("Vaar", st.sGhatVar));
            board.Ghat.Add(Pair("Nakshatar", st.sGhatNak));
            board.Ghat.Add(Pair("Yog", st.sGhatYog));
            board.Ghat.Add(Pair("Karan", st.sGhatKrn));
            board.Ghat.Add(Pair("Prahar", st.sGhatPrhr));
            board.Ghat.Add(Pair("Lagan", st.sGhatLgn));

            board.Mapping.Add(Pair("Surya", NumStr(ctx.sAry[2])));
            board.Mapping.Add(Pair("Chander", NumStr(ctx.sAry[3])));
            board.Mapping.Add(Pair("Mangal", NumStr(ctx.sAry[4])));
            board.Mapping.Add(Pair("Budha", NumStr(ctx.sAry[5])));
            board.Mapping.Add(Pair("Guru", NumStr(ctx.sAry[6])));
            board.Mapping.Add(Pair("Sukar", NumStr(ctx.sAry[7])));
            board.Mapping.Add(Pair("Shani", NumStr(ctx.sAry[8])));
            board.Mapping.Add(Pair("Rahu", NumStr(ctx.sAry[9])));
            board.Mapping.Add(Pair("Ketu", NumStr(ctx.sAry[10])));
            board.Mapping.Add(Pair("Grah", Trim(ctx.sAry[11])));
            board.Mapping.Add(Pair("Dhanya / Jati", Trim(ctx.sAry[12]) + " / " + Trim(ctx.sAry[13])));
            board.Mapping.Add(Pair("Gender / Karuradi", Trim(ctx.sAry[14]) + " / " + Trim(ctx.sAry[15])));
            board.Mapping.Add(Pair("Charadi / Varna", Trim(ctx.sAry[16]) + " / " + Trim(ctx.sAry[17])));

            board.Misc.Add(Pair("Apparent Noon", Format_RAK(ctx, VbCDbl(VbStr(FNDM(ctx, st.dApparentNoon))))));
            board.Misc.Add(Pair("G.M.T.", Format_RAK(ctx, VbCDbl(VbStr(FNDM(ctx, st.dGMT))))));
            board.Misc.Add(Pair("Local Mean Time", Format_RAK(ctx, VbCDbl(VbStr(FNDM(ctx, st.dLMT))))));
            board.Misc.Add(Pair("Declination of Sun", st.sDecOfSunNS));
            board.Misc.Add(Pair("Sidereal Time", Format_RAK(ctx, VbCDbl(VbStr(FNDM(ctx, ctx.dSiderealTime / 15.0))))));
            board.Misc.Add(Pair("Ayanamsa", Format_RAK(ctx, VbCDbl(VbStr(FNDM(ctx, ctx.dAyanamsa))))));
            board.Misc.Add(Pair("Velantar", st.sEquationOfTimePN));
            board.Misc.Add(Pair("Chara Pal", st.sChar_Pal_PN));
            board.Misc.Add(Pair("Palbha", Format_RAK(ctx, VbCDbl(VbStr(FNDM(ctx, st.dPalbha)))) + " Anguladi"));
            board.Misc.Add(Pair("Mean Sun", Format_RAKV(ctx, FNQ(FNR(st.dMeanSun - ctx.dAyanamsa, 360.0)))));
            board.Misc.Add(Pair("War Time Corr.", ctx.sWarTimeCorr));
            board.Misc.Add(Pair("True Rahu", Format_RAKV(ctx, VbCDbl(VbStr(FNQ(ctx.dRahuTrue))))));

            var now = ctx.Now;
            board.Footer = "Dt of Printing " + now.Day + "." + now.Month + "." + now.Year + "  ·  " + (ctx.sCompanyName ?? string.Empty).Trim();
            return board;
        }

        private static BoardPair Pair(string label, string value) =>
            new BoardPair { Label = label, Value = (value ?? string.Empty).Trim() };

        private static string NumStr(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            return VbCStr(VbCInt(VbVal(value)));
        }

        private static void LinePrnInCol(AstroContext ctx, State st, string txt1, string txt2, string txt3, string txt4)
        {
            st.T2 = 20;
            tt(ctx, Space(st.T1) + Ql(txt1, st.T2) + Ql(txt2, st.T2) + Ql(txt3, st.T2) + Ql(txt4, st.T2));
        }

        // =====================================================================
        // PanchangBridge parity (Reads one day for Panchang Dashboard / Calendar)
        // =====================================================================

        public static PanchangSnapshot ReadPanchangSnapshot(DateTime day, string placeLine, AstroProviders providers = null)
        {
            var snap = new PanchangSnapshot { Date = day.Date, PlaceLine = placeLine ?? string.Empty };
            var ctx = new AstroContext { Providers = providers ?? new AstroProviders() };
            if (string.IsNullOrEmpty(placeLine) || InStr(placeLine, ",") == 0)
            {
                snap.Error = "Please click 'Place' from drop down List";
                return snap;
            }
            ctx.InitializePlaceFromLine(placeLine);
            ctx.dtBirth = day.Date;
            if (ctx.sData != null && ctx.sData.Length > 3)
                snap.PlaceKey = (ctx.sData[1] ?? "") + "|" + (ctx.sData[2] ?? "");

            double jd = DT2JDF(ctx, day.Date, 6.0, ctx.dTimeZone, ctx.sCountry, ctx.sSummerTime);
            SunRiseSetTimeZST(ctx, jd, ctx.dLatt, ctx.dLong, ctx.dTimeZone, ctx.sSummerTime);
            FnPanchang(ctx, ctx.dJDFsr, ctx.dSunRiseTime, ctx.dLong, ctx.dLatt, ctx.dTimeZone, ctx.sSummerTime);

            int vaar = VbCInt(VbVal(ctx.sData[19]));
            snap.Vaar = vaar;
            snap.Tithi = ctx.sData[0];
            snap.Nakshatra = ctx.sData[12];
            snap.Yoga = ctx.sData[8];
            snap.Karan = ctx.sData[4];
            snap.Paksha = ctx.sData[24];
            snap.Rashi = ctx.sData[25];
            snap.SaurMaas = ctx.sData[31];
            snap.Gola = ctx.sData[32];
            snap.Ayan = ctx.sData[33];
            snap.Ritu = ctx.sData[34];
            snap.Samvat = ctx.sData[37];
            snap.Saka = ctx.sData[38];
            snap.SunriseValue = ctx.dSunRiseTime;
            snap.SunsetValue = ctx.dSunSetTime;
            snap.Sunrise = Format_RAK(ctx, FNDM(ctx, ctx.dSunRiseTime));
            snap.Sunset = Format_RAK(ctx, FNDM(ctx, ctx.dSunSetTime - 12.0));
            snap.TithiEnd = EndLabel(ctx, day.Date, VbVal(ctx.sData[3]) / 2.5 + ctx.dSunRiseTime);
            snap.KaranEnd = EndLabel(ctx, day.Date, VbVal(ctx.sData[7]) / 2.5 + ctx.dSunRiseTime);
            snap.YogaEnd = EndLabel(ctx, day.Date, VbVal(ctx.sData[11]) / 2.5 + ctx.dSunRiseTime);
            snap.NakshatraEnd = EndLabel(ctx, day.Date, VbVal(ctx.sData[15]) / 2.5 + ctx.dSunRiseTime);
            double dinman = (ctx.dSunSetTime - ctx.dSunRiseTime) * 2.5;
            snap.Dinman = Format_RAK(ctx, FNDM(ctx, dinman)) + " Ghatyadi";
            snap.Ishatkal = Format_RAK(ctx, FNDM(ctx, IshatKaalGPdec(ctx, ctx.dJDFsr, ctx.dLatt, ctx.dLong))) + " Ghatyadi";
            if (vaar == 4)
            {
                snap.Abhijit = "Inauspicious (Wednesday)";
            }
            else
            {
                double mid = (ctx.dSunSetTime - ctx.dSunRiseTime) / 2.0 + ctx.dSunRiseTime;
                double part = mid / 15.0;
                snap.Abhijit = Trim(Kla(ctx, FNDM(ctx, mid - part / 2.0))) + " to " + Trim(Kla(ctx, FNDM(ctx, mid + part / 2.0)));
            }
            snap.RahuKaal = RahuKaalTable.Clock(vaar);
            var names = ChaturGhatika.DayNames(vaar);
            double eighth = (ctx.dSunSetTime - ctx.dSunRiseTime) / 8.0;
            for (int index = 1; index <= names.Count; index++)
            {
                snap.Parts.Add(new PanchangPart
                {
                    Name = names[index - 1],
                    Effect = ChaturGhatika.Effect(names[index - 1]),
                    Clock = Trim(Kla(ctx, FNDM(ctx, ctx.dSunRiseTime + eighth * (index - 1)))) + " to " +
                            Trim(Kla(ctx, FNDM(ctx, ctx.dSunRiseTime + eighth * index)))
                });
            }
            return snap;
        }

        public static int HinduVaarForDay(DateTime day, string placeLine)
        {
            var ctx = new AstroContext();
            if (string.IsNullOrEmpty(placeLine) || InStr(placeLine, ",") == 0) return 0;
            ctx.InitializePlaceFromLine(placeLine);
            ctx.dtBirth = day.Date;
            double jd = DT2JDF(ctx, day.Date, 6.0, ctx.dTimeZone, ctx.sCountry, ctx.sSummerTime);
            SunRiseSetTimeZST(ctx, jd, ctx.dLatt, ctx.dLong, ctx.dTimeZone, ctx.sSummerTime);
            return VaarAnkHindu(ctx, ctx.dJDFsr, ctx.dSunRiseTime, ctx.dLong, ctx.dLatt, ctx.dTimeZone, ctx.sSummerTime);
        }

        public static string LagnaTextForDay(DateTime day, string placeLine, int lagnaNo)
        {
            var ctx = new AstroContext();
            if (string.IsNullOrEmpty(placeLine) || InStr(placeLine, ",") == 0)
                return "Please click 'Place' from drop down List";
            ctx.InitializePlaceFromLine(placeLine);
            if (lagnaNo == 13)
                return Godhuli_LagnaTimeZST(ctx, day.Date, ctx.dLong, ctx.dLatt, ctx.dTimeZone, ctx.sSummerTime);
            int startDegree = lagnaNo * 30 - 30;
            int endDegree = startDegree + 30;
            if (endDegree > 360) endDegree = 30;
            long jd = DT2JD(day.Date);
            double begins = Lagnodya_Kaal_ZST(ctx, jd, ctx.dLong, ctx.dLatt, startDegree, ctx.dTimeZone, ctx.sSummerTime);
            double ends = Lagnodya_Kaal_ZST(ctx, jd, ctx.dLong, ctx.dLatt, endDegree, ctx.dTimeZone, ctx.sSummerTime);
            return Trim(Kla(ctx, FNDM(ctx, begins))) + " to " + Trim(Kla(ctx, FNDM(ctx, ends)));
        }

        private static string EndLabel(AstroContext ctx, DateTime day, double ending)
        {
            DateTime shown = day;
            double clock = ending;
            if (clock >= 24.0)
            {
                shown = shown.AddDays((int)VbInt(clock / 24.0));
                clock = clock % 24.0;
            }
            return shown.ToString("dd.MM", CultureInfo.InvariantCulture) + " " + Trim(Kla(ctx, FNDM(ctx, clock)));
        }

        // =====================================================================
        // Extended Full Daily Panchang (Web Portal Home & Panchang Module)
        // =====================================================================

        private static readonly string[] VaarNamesEn = { "", "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
        private static readonly string[] VaarNamesHi = { "", "रविवार", "सोमवार", "मंगलवार", "बुधवार", "गुरुवार", "शुक्रवार", "शनिवार" };
        private static readonly string[] VaarLordsEn = { "", "Sun (Surya)", "Moon (Chandra)", "Mars (Mangal)", "Mercury (Budh)", "Jupiter (Guru)", "Venus (Shukra)", "Saturn (Shani)" };
        private static readonly string[] VaarLordsHi = { "", "सूर्य", "चन्द्र", "मंगल", "बुध", "गुरु", "शुक्र", "शनि" };
        private static readonly string[] RashiNamesEn12 = { "", "Aries (Mesha)", "Taurus (Vrishabha)", "Gemini (Mithuna)", "Cancer (Karka)", "Leo (Simha)", "Virgo (Kanya)", "Libra (Tula)", "Scorpio (Vrishchika)", "Sagittarius (Dhanu)", "Capricorn (Makara)", "Aquarius (Kumbha)", "Pisces (Meena)" };
        private static readonly string[] RashiNamesHi12 = { "", "मेष", "वृषभ", "मिथुन", "कर्क", "सिंह", "कन्या", "तुला", "वृश्चिक", "धनु", "मकर", "कुंभ", "मीन" };
        private static readonly string[] LunarMonths12 = { "", "Chaitra", "Vaishakha", "Jyeshtha", "Ashadha", "Shravana", "Bhadrapada", "Ashwin", "Kartika", "Margashirsha", "Pausha", "Magha", "Phalguna" };
        private static readonly string[] NakLords9 = { "Ketu", "Venus", "Sun", "Moon", "Mars", "Rahu", "Jupiter", "Saturn", "Mercury" };

        // Standard 8-part daytime slot (1-based) for Rahu, Gulika, Yamaganda by Vaar (1=Sun..7=Sat)
        private static readonly int[] RahuSlotByVaar = { 0, 8, 2, 7, 5, 6, 4, 3 };
        private static readonly int[] GulikaSlotByVaar = { 0, 7, 6, 5, 4, 3, 2, 1 };
        private static readonly int[] YamaSlotByVaar = { 0, 5, 4, 3, 2, 1, 7, 6 };

        private static string[] GetNightChoghadiya(int vaar)
        {
            switch (vaar)
            {
                case 1: return new[] { "SHUBHA", "AMRITA", "CHARA", "ROGA", "KAAL", "LABHA", "UDVEGA", "SHUBHA" };
                case 2: return new[] { "CHARA", "ROGA", "KAAL", "LABHA", "UDVEGA", "SHUBHA", "AMRITA", "CHARA" };
                case 3: return new[] { "KAAL", "LABHA", "UDVEGA", "SHUBHA", "AMRITA", "CHARA", "ROGA", "KAAL" };
                case 4: return new[] { "UDVEGA", "SHUBHA", "AMRITA", "CHARA", "ROGA", "KAAL", "LABHA", "UDVEGA" };
                case 5: return new[] { "AMRITA", "CHARA", "ROGA", "KAAL", "LABHA", "UDVEGA", "SHUBHA", "AMRITA" };
                case 6: return new[] { "ROGA", "KAAL", "LABHA", "UDVEGA", "SHUBHA", "AMRITA", "CHARA", "ROGA" };
                case 7: return new[] { "LABHA", "UDVEGA", "SHUBHA", "AMRITA", "CHARA", "ROGA", "KAAL", "LABHA" };
                default: return new[] { "SHUBHA", "AMRITA", "CHARA", "ROGA", "KAAL", "LABHA", "UDVEGA", "SHUBHA" };
            }
        }

        private static string ChoghadiyaHindi(string name)
        {
            switch ((name ?? "").ToUpperInvariant())
            {
                case "AMRITA": return "अमृत";
                case "SHUBHA": return "शुभ";
                case "LABHA": return "लाभ";
                case "CHARA": return "चर";
                case "UDVEGA": return "उद्वेग";
                case "KAAL": return "काल";
                case "ROGA": return "रोग";
                default: return name ?? "";
            }
        }

        private static string ChoghadiyaQuality(string name)
        {
            switch ((name ?? "").ToUpperInvariant())
            {
                case "AMRITA":
                case "SHUBHA":
                case "LABHA": return "Good";
                case "CHARA": return "Neutral";
                default: return "Inauspicious";
            }
        }

        private static string Format12Hr(double hours)
        {
            double h = hours;
            string dayPrefix = "";
            if (h < 0) { h += 24.0; dayPrefix = "Prev "; }
            else if (h >= 24.0) { h -= 24.0; dayPrefix = "Next "; }
            int hh = (int)Math.Floor(h);
            int mm = (int)Math.Round((h - hh) * 60.0);
            if (mm >= 60) { hh++; mm -= 60; }
            if (hh >= 24) { hh -= 24; dayPrefix = "Next "; }
            string ampm = hh >= 12 ? "PM" : "AM";
            int h12 = hh % 12;
            if (h12 == 0) h12 = 12;
            return string.Format(CultureInfo.InvariantCulture, "{0}{1:00}:{2:00} {3}", dayPrefix, h12, mm, ampm);
        }

        public static FullDailyPanchang ComputeFullDailyPanchang(
            DateTime day,
            string placeName,
            string country,
            double latitude,
            double longitude,
            double timeZone,
            string summerTime = "N",
            bool coordinatesAreDecimal = false,
            bool timeZoneIsDecimal = false,
            AstroProviders providers = null)
        {
            var ctx = new AstroContext { Providers = providers ?? new AstroProviders() };
            ctx.dtBirth = day.Date;
            ctx.sBirthPlace = string.IsNullOrWhiteSpace(placeName) ? "PATIALA" : placeName.Trim();
            ctx.sCountry = string.IsNullOrWhiteSpace(country) ? "INDIA" : country.Trim();
            ctx.sSummerTime = string.IsNullOrWhiteSpace(summerTime) ? "N" : summerTime.Trim();
            ctx.dLatt = coordinatesAreDecimal ? latitude : FNDG(ctx, latitude);
            ctx.dLong = coordinatesAreDecimal ? longitude : FNDG(ctx, longitude);
            ctx.dTimeZone = timeZoneIsDecimal ? timeZone : FNDG(ctx, timeZone);

            double jdMorning = DT2JDF(ctx, day.Date, 6.0, ctx.dTimeZone, ctx.sCountry, ctx.sSummerTime);
            SunRiseSetTimeZST(ctx, jdMorning, ctx.dLatt, ctx.dLong, ctx.dTimeZone, ctx.sSummerTime, AstronomyFunctions.SunriseZenithDeg, signedResidual: true);
            double sr = ctx.dSunRiseTime;
            double ss = ctx.dSunSetTime;
            double jdfSr = ctx.dJDFsr;

            // Next day sunrise for night Choghadiya
            SunRiseSetTimeZST(ctx, jdMorning + 1.0, ctx.dLatt, ctx.dLong, ctx.dTimeZone, ctx.sSummerTime, AstronomyFunctions.SunriseZenithDeg, signedResidual: true);
            double nextSr = ctx.dSunRiseTime + 24.0;

            // Restore current day sunrise & run FnPanchang
            SunRiseSetTimeZST(ctx, jdMorning, ctx.dLatt, ctx.dLong, ctx.dTimeZone, ctx.sSummerTime, AstronomyFunctions.SunriseZenithDeg, signedResidual: true);
            FnPanchang(ctx, jdfSr, sr, ctx.dLong, ctx.dLatt, ctx.dTimeZone, ctx.sSummerTime);

            // Vaar = civil weekday of the requested date (Sun=1..Sat=7). The legacy sData[19] VaarAnk is one day
            // behind because of the 1899-12-31 day-count epoch, so it must not be used for the weekday.
            int vaar = ((int)day.DayOfWeek) + 1;

            int tithiNum = VbCInt(VbVal(ctx.sData[1]));
            double tithiElapsedHr = VbVal(ctx.sData[2]) / 2.5;
            double tithiRemHr = VbVal(ctx.sData[3]) / 2.5;
            double tithiStart = sr - tithiElapsedHr;
            double tithiEnd = sr + tithiRemHr;

            double karanElapsedHr = VbVal(ctx.sData[6]) / 2.5;
            double karanRemHr = VbVal(ctx.sData[7]) / 2.5;
            double karanStart = sr - karanElapsedHr;
            double karanEnd = sr + karanRemHr;

            int yogaNum = VbCInt(VbVal(ctx.sData[9]));
            double yogaElapsedHr = VbVal(ctx.sData[10]) / 2.5;
            double yogaRemHr = VbVal(ctx.sData[11]) / 2.5;
            double yogaStart = sr - yogaElapsedHr;
            double yogaEnd = sr + yogaRemHr;

            int nakNum = VbCInt(VbVal(ctx.sData[13]));
            double nakElapsedHr = VbVal(ctx.sData[14]) / 2.5;
            double nakRemHr = VbVal(ctx.sData[15]) / 2.5;
            double nakStart = sr - nakElapsedHr;
            double nakEnd = sr + nakRemHr;
            int nakPada = Math.Max(1, Math.Min(4, VbCInt(VbVal(ctx.sData[18]))));
            string nakLord = nakNum >= 1 ? NakLords9[(nakNum - 1) % 9] : "";

            // Planetary signs at sunrise
            PlanetsLongLattDeclRet(ctx, jdfSr);
            int sunRasi = Math.Max(1, Math.Min(12, VbCInt(FNTGR(ctx.dPlt[2] / 30.0)) + 1));
            int moonRasi = Math.Max(1, Math.Min(12, VbCInt(FNTGR(ctx.dPlt[3] / 30.0)) + 1));

            // Amanta & Purnimanta lunar month from Sun rashi & Paksha (Shukla = 1..15, Krishna = 16..30)
            bool isKrishna = tithiNum > 15;
            int amantaIdx = ((sunRasi) % 12) + 1; // Mesha sun -> Vaishakha/Chaitra alignment
            // Conventional Vedic mapping: Meena(12)->Chaitra(1), Mesha(1)->Vaishakha(2), ..., Kumbha(11)->Phalguna(12)
            amantaIdx = (sunRasi % 12) + 1;
            int purnimantaIdx = isKrishna ? ((amantaIdx % 12) + 1) : amantaIdx;

            var res = new FullDailyPanchang
            {
                Date = day.Date,
                DateText = day.ToString("dd MMM yyyy", CultureInfo.InvariantCulture),
                PlaceName = ctx.sBirthPlace,
                Country = ctx.sCountry,
                LatitudeDecimal = Math.Round(ctx.dLatt, 4),
                LongitudeDecimal = Math.Round(ctx.dLong, 4),
                TimeZoneDecimal = Math.Round(ctx.dTimeZone, 2),
                VaarNumber = vaar,
                VaarName = VaarNamesEn[vaar],
                VaarNameHi = VaarNamesHi[vaar],
                VaarLord = VaarLordsEn[vaar],
                VaarLordHi = VaarLordsHi[vaar],
                Paksha = string.IsNullOrWhiteSpace(ctx.sData[24]) ? (isKrishna ? "Krishna" : "Shukla") : ctx.sData[24].Trim(),
                PakshaHi = isKrishna ? "कृष्ण पक्ष" : "शुक्ल पक्ष",
                TithiNumber = tithiNum,
                Tithi = new PanchangWindow
                {
                    Name = (ctx.sData[0] ?? "").Trim(),
                    Extra = isKrishna ? "Krishna Paksha" : "Shukla Paksha",
                    StartHour = tithiStart,
                    EndHour = tithiEnd,
                    StartText = Format12Hr(tithiStart),
                    EndText = Format12Hr(tithiEnd),
                    IsAuspicious = true
                },
                NakshatraNumber = nakNum,
                NakshatraPada = nakPada,
                NakshatraLord = nakLord,
                Nakshatra = new PanchangWindow
                {
                    Name = (ctx.sData[12] ?? "").Trim(),
                    Extra = "Pada " + nakPada + " | Lord: " + nakLord,
                    StartHour = nakStart,
                    EndHour = nakEnd,
                    StartText = Format12Hr(nakStart),
                    EndText = Format12Hr(nakEnd),
                    IsAuspicious = true
                },
                YogaNumber = yogaNum,
                Yoga = new PanchangWindow
                {
                    Name = (ctx.sData[8] ?? "").Trim(),
                    StartHour = yogaStart,
                    EndHour = yogaEnd,
                    StartText = Format12Hr(yogaStart),
                    EndText = Format12Hr(yogaEnd),
                    IsAuspicious = true
                },
                SunriseHour = sr,
                SunsetHour = ss,
                Sunrise = Format12Hr(sr),
                Sunset = Format12Hr(ss),
                AmantaMaas = LunarMonths12[amantaIdx],
                PurnimantaMaas = LunarMonths12[purnimantaIdx],
                SaurMaas = (ctx.sData[31] ?? "").Trim(),
                VikramSamvat = (ctx.sData[37] ?? "").Trim(),
                ShakaSamvat = (ctx.sData[38] ?? "").Trim(),
                MoonSign = RashiNamesEn12[moonRasi],
                MoonSignHi = RashiNamesHi12[moonRasi],
                SunSign = RashiNamesEn12[sunRasi],
                SunSignHi = RashiNamesHi12[sunRasi],
                Ayan = (ctx.sData[33] ?? "").Trim(),
                Gola = (ctx.sData[32] ?? "").Trim(),
                Ritu = (ctx.sData[34] ?? "").Trim(),
                Dinman = Format_RAK(ctx, FNDM(ctx, (ss - sr) * 2.5)) + " Ghatyadi",
                Ishatkal = Format_RAK(ctx, FNDM(ctx, IshatKaalGPdec(ctx, jdfSr, ctx.dLatt, ctx.dLong))) + " Ghatyadi"
            };

            // Primary Karana + second Karana if transition occurs before next sunrise
            res.Karanas.Add(new PanchangWindow
            {
                Name = (ctx.sData[4] ?? "").Trim(),
                StartHour = karanStart,
                EndHour = karanEnd,
                StartText = Format12Hr(karanStart),
                EndText = Format12Hr(karanEnd),
                IsAuspicious = true
            });
            if (karanEnd < nextSr && karanEnd > sr)
            {
                double probeHr = Math.Min(karanEnd + 0.5, nextSr - 0.1);
                double jdfProbe = jdfSr + (probeHr - sr) / 24.0;
                var ctx2 = new AstroContext { Providers = ctx.Providers, dtBirth = day.Date };
                FnPanchang(ctx2, jdfProbe, probeHr % 24.0, ctx.dLong, ctx.dLatt, ctx.dTimeZone, ctx.sSummerTime);
                string k2Name = (ctx2.sData[4] ?? "").Trim();
                double k2Rem = VbVal(ctx2.sData[7]) / 2.5;
                double k2End = probeHr + k2Rem;
                if (!string.IsNullOrEmpty(k2Name) && !string.Equals(k2Name, res.Karanas[0].Name, StringComparison.OrdinalIgnoreCase))
                {
                    res.Karanas.Add(new PanchangWindow
                    {
                        Name = k2Name,
                        StartHour = karanEnd,
                        EndHour = k2End,
                        StartText = Format12Hr(karanEnd),
                        EndText = Format12Hr(k2End),
                        IsAuspicious = true
                    });
                }
            }

            // Next Tithi / Nakshatra / Yoga if transitioning during the day
            if (tithiEnd < nextSr && tithiEnd > sr)
            {
                double probeHr = Math.Min(tithiEnd + 0.3, nextSr - 0.05);
                var ctxT = new AstroContext { Providers = ctx.Providers, dtBirth = day.Date };
                FnPanchang(ctxT, jdfSr + (probeHr - sr) / 24.0, probeHr % 24.0, ctx.dLong, ctx.dLatt, ctx.dTimeZone, ctx.sSummerTime);
                string nextTName = (ctxT.sData[0] ?? "").Trim();
                if (!string.IsNullOrEmpty(nextTName) && nextTName != res.Tithi.Name)
                {
                    double nextEnd = probeHr + VbVal(ctxT.sData[3]) / 2.5;
                    res.NextTithi = new PanchangWindow { Name = nextTName, StartHour = tithiEnd, EndHour = nextEnd, StartText = Format12Hr(tithiEnd), EndText = Format12Hr(nextEnd), IsAuspicious = true };
                }
            }
            if (nakEnd < nextSr && nakEnd > sr)
            {
                double probeHr = Math.Min(nakEnd + 0.3, nextSr - 0.05);
                var ctxN = new AstroContext { Providers = ctx.Providers, dtBirth = day.Date };
                FnPanchang(ctxN, jdfSr + (probeHr - sr) / 24.0, probeHr % 24.0, ctx.dLong, ctx.dLatt, ctx.dTimeZone, ctx.sSummerTime);
                string nextNName = (ctxN.sData[12] ?? "").Trim();
                if (!string.IsNullOrEmpty(nextNName) && nextNName != res.Nakshatra.Name)
                {
                    double nextEnd = probeHr + VbVal(ctxN.sData[15]) / 2.5;
                    res.NextNakshatra = new PanchangWindow { Name = nextNName, StartHour = nakEnd, EndHour = nextEnd, StartText = Format12Hr(nakEnd), EndText = Format12Hr(nextEnd), IsAuspicious = true };
                }
            }
            if (yogaEnd < nextSr && yogaEnd > sr)
            {
                double probeHr = Math.Min(yogaEnd + 0.3, nextSr - 0.05);
                var ctxY = new AstroContext { Providers = ctx.Providers, dtBirth = day.Date };
                FnPanchang(ctxY, jdfSr + (probeHr - sr) / 24.0, probeHr % 24.0, ctx.dLong, ctx.dLatt, ctx.dTimeZone, ctx.sSummerTime);
                string nextYName = (ctxY.sData[8] ?? "").Trim();
                if (!string.IsNullOrEmpty(nextYName) && nextYName != res.Yoga.Name)
                {
                    double nextEnd = probeHr + VbVal(ctxY.sData[11]) / 2.5;
                    res.NextYoga = new PanchangWindow { Name = nextYName, StartHour = yogaEnd, EndHour = nextEnd, StartText = Format12Hr(yogaEnd), EndText = Format12Hr(nextEnd), IsAuspicious = true };
                }
            }

            // Muhurat / Kaal windows (exact daytime 8-part calculation)
            double dinHr = ss - sr;
            double eighth = dinHr / 8.0;
            double rahuS = sr + (RahuSlotByVaar[vaar] - 1) * eighth;
            double gulikaS = sr + (GulikaSlotByVaar[vaar] - 1) * eighth;
            double yamaS = sr + (YamaSlotByVaar[vaar] - 1) * eighth;
            res.RahuKaal = new PanchangWindow { Name = "Rahu Kaal", NameHi = "राहु काल", StartHour = rahuS, EndHour = rahuS + eighth, StartText = Format12Hr(rahuS), EndText = Format12Hr(rahuS + eighth), IsAuspicious = false };
            res.GulikaKaal = new PanchangWindow { Name = "Gulika Kaal", NameHi = "गुलिक काल", StartHour = gulikaS, EndHour = gulikaS + eighth, StartText = Format12Hr(gulikaS), EndText = Format12Hr(gulikaS + eighth), IsAuspicious = false };
            res.Yamaganda = new PanchangWindow { Name = "Yamaganda", NameHi = "यमगण्ड", StartHour = yamaS, EndHour = yamaS + eighth, StartText = Format12Hr(yamaS), EndText = Format12Hr(yamaS + eighth), IsAuspicious = false };

            double midDay = sr + dinHr / 2.0;
            double abhijitHalf = dinHr / 30.0; // 1/15th of Dinman centered at solar noon
            res.AbhijitMuhurta = new PanchangWindow
            {
                Name = "Abhijit Muhurta",
                NameHi = "अभिजीत मुहूर्त",
                Extra = vaar == 4 ? "Avoid on Wednesday" : "Auspicious",
                StartHour = midDay - abhijitHalf,
                EndHour = midDay + abhijitHalf,
                StartText = vaar == 4 ? "Inauspicious (Wed)" : Format12Hr(midDay - abhijitHalf),
                EndText = vaar == 4 ? "-" : Format12Hr(midDay + abhijitHalf),
                IsAuspicious = vaar != 4
            };

            // Day & Night Choghadiya (8 + 8 slots)
            var dayChog = ChaturGhatika.DayNames(vaar);
            for (int i = 0; i < dayChog.Count; i++)
            {
                double s = sr + eighth * i;
                double e = sr + eighth * (i + 1);
                res.DayChoghadiya.Add(new ChoghadiyaSlot
                {
                    Index = i + 1,
                    IsDay = true,
                    Name = dayChog[i],
                    NameHi = ChoghadiyaHindi(dayChog[i]),
                    Effect = ChaturGhatika.Effect(dayChog[i]),
                    Quality = ChoghadiyaQuality(dayChog[i]),
                    StartHour = s,
                    EndHour = e,
                    StartText = Format12Hr(s),
                    EndText = Format12Hr(e)
                });
            }

            double nightEighth = (nextSr - ss) / 8.0;
            var nightChog = GetNightChoghadiya(vaar);
            for (int i = 0; i < nightChog.Length; i++)
            {
                double s = ss + nightEighth * i;
                double e = ss + nightEighth * (i + 1);
                res.NightChoghadiya.Add(new ChoghadiyaSlot
                {
                    Index = i + 1,
                    IsDay = false,
                    Name = nightChog[i],
                    NameHi = ChoghadiyaHindi(nightChog[i]),
                    Effect = ChaturGhatika.Effect(nightChog[i]),
                    Quality = ChoghadiyaQuality(nightChog[i]),
                    StartHour = s,
                    EndHour = e,
                    StartText = Format12Hr(s),
                    EndText = Format12Hr(e)
                });
            }

            // Moonrise & Moonset via lunar topocentric altitude zero-crossing scan (0..24 local hours)
            ComputeMoonRiseSet(ctx, day.Date, out double? mr, out double? ms);
            res.MoonriseHour = mr;
            res.MoonsetHour = ms;
            res.Moonrise = mr.HasValue ? Format12Hr(mr.Value) : "No Moonrise";
            res.Moonset = ms.HasValue ? Format12Hr(ms.Value) : "No Moonset";

            return res;
        }

        private static void ComputeMoonRiseSet(AstroContext baseCtx, DateTime day, out double? moonrise, out double? moonset)
        {
            moonrise = null;
            moonset = null;
            const double horizonDeg = 0.125; // Moon geometric/parallax/refraction standard threshold
            double prevAlt = MoonAltitudeDeg(baseCtx, day, 0.0) - horizonDeg;
            // Scan 0..26 local hours: moonrise after midnight (e.g. 00:42 of the next day) falls after hour 24.
            const int steps = 52; // 30-min steps over 26h + bisection to < 1 min
            for (int i = 1; i <= steps; i++)
            {
                double h0 = (i - 1) * 0.5;
                double h1 = i * 0.5;
                double alt = MoonAltitudeDeg(baseCtx, day, h1) - horizonDeg;
                if (prevAlt < 0 && alt >= 0 && !moonrise.HasValue)
                {
                    moonrise = BisectMoonCrossing(baseCtx, day, h0, h1, horizonDeg, true);
                }
                else if (prevAlt >= 0 && alt < 0 && !moonset.HasValue)
                {
                    moonset = BisectMoonCrossing(baseCtx, day, h0, h1, horizonDeg, false);
                }
                prevAlt = alt;
            }
        }

        private static double BisectMoonCrossing(AstroContext baseCtx, DateTime day, double lo, double hi, double horizonDeg, bool rising)
        {
            for (int iter = 0; iter < 8; iter++)
            {
                double mid = 0.5 * (lo + hi);
                double alt = MoonAltitudeDeg(baseCtx, day, mid) - horizonDeg;
                if (rising)
                {
                    if (alt < 0) lo = mid; else hi = mid;
                }
                else
                {
                    if (alt >= 0) lo = mid; else hi = mid;
                }
            }
            return 0.5 * (lo + hi);
        }

        private static double MoonAltitudeDeg(AstroContext baseCtx, DateTime day, double localHour)
        {
            var ctx = new AstroContext { dtBirth = day.Date };
            double jdf = DT2JDF(ctx, day.Date, localHour, baseCtx.dTimeZone, baseCtx.sCountry, baseCtx.sSummerTime);
            ctx.bCalcSunMonOnly = true;
            PlanetsLongLattDeclRet(ctx, jdf);
            ctx.bCalcSunMonOnly = false;
            double ayan = Ayanamsa_Calc(jdf);
            double sayanaMoon = FNR(ctx.dPlt[3] + ayan, 360.0);
            double nodeArgRad = (ctx.dPlt[3] - ctx.dPlt[9]) * (Math.PI / 180.0);
            double beta = 5.145 * Math.Sin(nodeArgRad);
            double eps = 23.4392911 - 0.0130042 * ((jdf - 36525.5) / 36525.0);

            double rad = Math.PI / 180.0;
            double lamR = sayanaMoon * rad;
            double betR = beta * rad;
            double epsR = eps * rad;

            double sinDec = Math.Sin(betR) * Math.Cos(epsR) + Math.Cos(betR) * Math.Sin(epsR) * Math.Sin(lamR);
            double dec = Math.Asin(Math.Max(-1.0, Math.Min(1.0, sinDec)));
            double y = Math.Sin(lamR) * Math.Cos(epsR) - Math.Tan(betR) * Math.Sin(epsR);
            double x = Math.Cos(lamR);
            double raDeg = FNR(Math.Atan2(y, x) / rad, 360.0);

            // GMST from 1900-epoch jdf (J2000 = 36525.5)
            double d = jdf - 36525.5;
            double gmst = FNR(280.46061837 + 360.98564736629 * d, 360.0);
            double lst = FNR(gmst + baseCtx.dLong, 360.0);
            double ha = (lst - raDeg) * rad;
            double latR = baseCtx.dLatt * rad;

            double sinAlt = Math.Sin(latR) * Math.Sin(dec) + Math.Cos(latR) * Math.Cos(dec) * Math.Cos(ha);
            return Math.Asin(Math.Max(-1.0, Math.Min(1.0, sinAlt))) / rad;
        }
    }
}
