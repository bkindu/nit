using System;
using System.Collections.Generic;
using System.Globalization;

namespace Core.Calculations
{
    /// <summary>
    /// Port of aBasic_Astronomy.vb, a2Functions_Antronomy.vb, and a2Functions_Antronomy_Rest.vb.
    /// </summary>
    public static class AstronomyFunctions
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static readonly DateTime JdEpoch = new DateTime(1899, 12, 31);

        public const double dCorr = 0.00000001;
        public const double dCorr1 = 0.00000000000001;
        public const double dRCN = 57.2957795;

        // -----------------------------------------------------------------
        // Basic Math & Trig (a2Functions_Antronomy)
        // -----------------------------------------------------------------

        public static double FNTGR(double dX) => VbCompat.VbInt(dX + dCorr1);

        public static double FNFR(double dX) => dX - VbCompat.VbInt(dX);

        public static double FNR(double dX, double dCY) => FNFR(FNFR(dX / dCY) + 2) * dCY;

        public static int iFNR(int iX, int iY) => VbCompat.VbCInt(FNFR(FNFR((double)iX / iY) + 2) * iY);

        public static double FNQ(double dX)
            => (90 * (dX + dCorr1) + 17500 * VbCompat.VbInt((dX + dCorr1) / 30)
                + 100 * VbCompat.VbInt(dX + dCorr1) + VbCompat.VbInt((dX + dCorr1) * 60)) / 25000;

        public static string Cal_Nak_N_Charan(AstroContext ctx, double dX)
        {
            double dNakDecimal = 60 * dX / 800;
            int iNakNum = VbCompat.VbCInt(FNTGR(dNakDecimal) + 1);
            int iNakCharan = VbCompat.VbCInt(FNTGR(FNFR(dNakDecimal) * 4) + 1);
            ctx.iAry[0] = iNakNum;
            ctx.iAry[1] = iNakCharan;
            return VbCompat.VbCStr(iNakNum) + "," + VbCompat.VbCStr(iNakCharan);
        }

        public static double FNDG(AstroContext ctx, double dX)
        {
            ctx.iX = dX < 0 ? -1 : 1;
            dX = Math.Abs(dX);
            return ((250 * dX + 0.00000005 - 60 * FNTGR(dX + 0.00000005) - FNTGR(100 * dX + 0.00000005)) / 90) * ctx.iX;
        }

        public static double FNDM(AstroContext ctx, double dX)
        {
            ctx.iSign = Math.Sign(dX);
            dX = Math.Abs(dX) + dCorr;
            double res = (90 * dX + 100 * VbCompat.VbInt(dX) + VbCompat.VbInt(60 * dX)) / 250;
            return res * ctx.iSign;
        }

        public static string Chk_Validity_Dt(AstroContext ctx, string txt)
        {
            string fault = string.Empty;
            int dey = VbCompat.VbCInt(VbCompat.Mid(txt, 1, 2));
            int manth = VbCompat.VbCInt(VbCompat.Mid(txt, 4, 2));
            int yeer = VbCompat.VbCInt(VbCompat.Mid(txt, 9, 2));

            if (VbCompat.Len(txt) != 10)
                fault = "Enter date in 10 digits (for example '08.02.1981')";
            else if (manth == 2 && (dey == 30 || dey == 31))
                fault = "Never 30 or 31 days in Feb";
            else if (dey > 31)
                fault = "Days are never more than 31 in a month";
            else if (manth == 2 && dey == 29 && (yeer % 4 != 0))
                fault = "Feb does not have 29th date in this year";
            else if ((manth == 4 || manth == 6 || manth == 9 || manth == 11) && dey == 31)
                fault = "This month does not have 31st date";

            if (manth < 1 || manth > 12)
                fault += "Month is <1 or >12";

            ctx.iX = VbCompat.VbCInt(VbCompat.Mid(txt, 7, 4));
            if (ctx.iX < 1900 || ctx.iX > 2050)
                fault += "Yeer is <1900 or >2050";

            return fault;
        }

        public static double FNSN(double dX) => Math.Sin(dX / 57.2957795);
        public static double FNCS(double dX) => Math.Cos(dX / 57.2957795);
        public static double FNTN(double dX) => Math.Tan(dX / 57.2957795);
        public static double FNAT(double dX) => Math.Atan(dX) * 57.2957795;
        public static double FNASN(double dX) => 57.2957795 * Math.Atan(dX / Math.Sqrt(1 - dX * dX));
        public static double FNACS(double dX) => 57.2957795 * Math.Atan(dX / Math.Sqrt(1 - dX * dX) / dX);
        public static double FNRAD(double dX) => dX * 0.01745329252;

        public static double FNC(double dX)
            => (25000 * dX - 6300 * VbCompat.VbInt(dX) - 60 * VbCompat.VbInt(100 * dX) - VbCompat.VbInt(10000 * dX)) / 90;

        public static double FNC2(double dX, double dY) => dX * FNR(dY, 30) / 30;
        public static double FNC3(double dY) => VbCompat.VbInt(FNR(dY, 60) / 30);

        public static double PksBalEtc(double dX, double dY)
        {
            dX = Math.Abs(dX - dY);
            if (dX > 180) dX = 360 - dX;
            return dX / 3;
        }

        public static double FNUNW(double dX) => dX - VbCompat.VbInt(dX / 6.2831853072) * 6.2831853072;

        // -----------------------------------------------------------------
        // Calendar / Julian Day / Ayanamsa / Delta-T
        // -----------------------------------------------------------------

        public static double Ayanamsa_Calc(double dJDFx)
        {
            float fSpan = (float)36525.0;
            double dRahuMean = FNR(259.2097527 - 1934.138634 * dJDFx / fSpan, 360)
                             + 7.48 / 3600 * Math.Pow(dJDFx / fSpan, 2);
            return 22.462056 + dJDFx / 26163.259 - 17.23 / 3600 * FNSN(dRahuMean)
                 + 0.21 / 3600 * FNSN(2 * dRahuMean) - 3.142 / 3600;
        }

        public static long DT2JD(DateTime dtDate) => VbCompat.DateDiffDays(JdEpoch, dtDate);

        public static string JD2DT(AstroContext ctx, double dX)
        {
            long jdz = VbCompat.VbCLng(VbCompat.VbInt(dX) + 2415020);
            long g = 1;
            long q = VbCompat.VbCLng(g * VbCompat.VbInt((jdz / 36524.25) - 51.12264));
            long r = VbCompat.VbCLng(jdz + g + q - VbCompat.VbInt(q / 4.0));
            long s = r + 1524;
            long t = VbCompat.VbCLng(VbCompat.VbInt((s / 365.25) - 0.3343));
            long u = VbCompat.VbCLng(VbCompat.VbInt(t * 365.25));
            long v = VbCompat.VbCLng(VbCompat.VbInt((s - u) / 30.61));
            long d = VbCompat.VbCLng(s - u - VbCompat.VbInt(v * 30.61));
            long m = v > 13.5 ? v - 13 : v - 1;
            long y = m > 2.5 ? t - 4716 : t - 4715;

            ctx.sTxt = VbCompat.Right("00" + VbCompat.Trim(VbCompat.VbStr(d)), 2);
            ctx.sTxt1 = VbCompat.Right("00" + VbCompat.Trim(VbCompat.VbStr(m)), 2);
            ctx.sTxt2 = VbCompat.Right(VbCompat.Trim(VbCompat.VbStr(y)), 4);
            return VbCompat.Trim(ctx.sTxt + "." + ctx.sTxt1 + "." + ctx.sTxt2);
        }

        private static DateTime ParseDdMmYyyy(string s)
            => DateTime.ParseExact(s, "dd.MM.yyyy", Inv);

        public static double Correction_Delta_T(AstroContext ctx, double dJDFx)
        {
            int y = VbCompat.VbCInt(VbCompat.Right(JD2DT(ctx, dJDFx), 4));
            double dDeltaT = 0;

            if (y >= 2050)
                return 0;
            if (y >= 2005)
            {
                int t = y - 2000;
                dDeltaT = 62.92 + 0.32217 * t + 0.005589 * Math.Pow(t, 2);
            }
            else if (y >= 1986)
            {
                int t = y - 2000;
                dDeltaT = 63.86 + 0.3345 * t - 0.060374 * Math.Pow(t, 2)
                        + 0.0017275 * Math.Pow(t, 3) + 0.000651814 * Math.Pow(t, 4) + 0.00002373599 * Math.Pow(t, 5);
            }
            else if (y >= 1961)
            {
                int t = y - 1975;
                dDeltaT = 45.45 + 1.067 * t - Math.Pow(t, 2) / 260 - Math.Pow(t, 3) / 718;
            }
            else if (y >= 1941)
            {
                int t = y - 1950;
                dDeltaT = 29.07 + 0.407 * t - Math.Pow(t, 2) / 233 + Math.Pow(t, 3) / 2547;
            }
            else if (y >= 1920)
            {
                int t = y - 1920;
                dDeltaT = 21.2 + 0.84493 * t - 0.0761 * Math.Pow(t, 2) + 0.0020936 * Math.Pow(t, 3);
            }

            return dJDFx + dDeltaT / (3600.0 * 24.0) * -1.0;
        }

        public static double DT2JDF(
            AstroContext ctx, DateTime dtDate, double dTime, double dTimeZone, string sCountry, string sSummerTime)
        {
            ctx.dX = VbCompat.DateDiffDays(JdEpoch, dtDate);
            double res = ctx.dX + (dTime - dTimeZone) / 24.0;

            if (sCountry == "INDIA" && res > 15583 && res < 16724)
            {
                res -= 1.0 / 24.0;
            }
            else if (sSummerTime == "Y")
            {
                if (sCountry == "AUSTRALIA" || Math.Sign(ctx.dLong) == -1)
                {
                    if (dtDate.Month < 5 || dtDate.Month > 9)
                    {
                        DateTime dtBeg = FirstDayOfMonth("SUN", VbCompat.DateSerial(dtDate.Year, 10, 1));
                        DateTime dtEnd = FirstDayOfMonth("SUN", VbCompat.DateSerial(dtDate.Year, 4, 1));
                        if (dtDate > dtBeg && dtDate < dtEnd)
                            res -= 1.0 / 24.0;
                    }
                }
                else
                {
                    if (dtDate.Month > 2 && dtDate.Month < 11)
                    {
                        DateTime dtBeg = LastDayOfMonth("SUN", VbCompat.DateSerial(dtDate.Year, 3, 1));
                        DateTime dtEnd = LastDayOfMonth("SUN", VbCompat.DateSerial(dtDate.Year, 9, 1));
                        if (dtDate > dtBeg && dtDate < dtEnd)
                            res -= 1.0 / 24.0;
                    }
                }
            }

            return res;
        }

        public static DateTime LastDayOfMonth(string whichDay, DateTime whichDate)
        {
            int iDay = DayCode(whichDay);
            int iDaysInMonth = VbCompat.DateSerial(whichDate.Year, whichDate.Month + 1, 1).AddDays(-1).Day;
            DateTime fullDateNew = VbCompat.DateSerial(whichDate.Year, whichDate.Month, iDaysInMonth);
            for (int i = 0; i <= iDaysInMonth; i++)
            {
                if (VbCompat.Weekday(fullDateNew.AddDays(-i)) == iDay)
                    return fullDateNew.AddDays(-i);
            }
            return DateTime.FromOADate(0);
        }

        public static DateTime FirstDayOfMonth(string whichDay, DateTime whichDate)
        {
            int iDay = DayCode(whichDay);
            int iDaysInMonth = VbCompat.DateSerial(whichDate.Year, whichDate.Month + 1, 1).AddDays(-1).Day;
            DateTime dt1OfMonth = VbCompat.DateSerial(whichDate.Year, whichDate.Month, 1);
            for (int i = 0; i <= iDaysInMonth; i++)
            {
                if (VbCompat.Weekday(whichDate.AddDays(i)) == iDay)
                    return dt1OfMonth.AddDays(i);
            }
            return DateTime.FromOADate(0);
        }

        private static int DayCode(string whichDay)
        {
            switch (VbCompat.UCase(whichDay))
            {
                case "SUN": return 1;
                case "MON": return 2;
                case "TUE": return 3;
                case "WED": return 4;
                case "THU": return 5;
                case "FRI": return 6;
                case "SAT": return 7;
                default: return 0;
            }
        }

        // -----------------------------------------------------------------
        // Sun / Moon Brief, Sunrise/Set, IshatKaal, Lagnodya, Lagna/MC
        // -----------------------------------------------------------------

        public static double SunBriefSyn(AstroContext ctx, double dJDFx)
        {
            double dblM = FNFR(2.994397 + dJDFx / 365.25964) * 360;
            ctx.dX = 1.9142998 * FNSN(dblM) + FNSN(2 * dblM) / 50.0290666 + FNSN(3 * dblM) / 3455.396;
            ctx.dY = FNFR((279.205588 + dJDFx * 0.98564735 + ctx.dX) / 360 + 100) * 360;
            return FNR(ctx.dY, 360);
        }

        public static double MoonBriefSyn(AstroContext ctx, double dJD)
        {
            double dblTmoon = FNFR(0.957339194 + dJD / 29.5305888) * 360;
            double dblMmoon = FNFR(0.8043461 + dJD / 27.55455) * 360;
            double dblRmoon = FNFR(0.0128784 + dJD / 27.212221) * 360;
            double dblQmoon = FNFR(0.9943973 + dJD / 365.25964) * 360;
            double dblLmoon = FNFR(0.732905462 + dJD / 27.32158222) * 360;

            double x = dblLmoon * 60 + 377.3 * FNSN(dblMmoon) + 12.8 * FNSN(2 * dblMmoon) + 0.6 * FNSN(3 * dblMmoon)
                + 76.4 * FNSN(2 * dblTmoon - dblMmoon) + 0.5 * FNSN(4 * dblTmoon - 2 * dblMmoon) - 2.1 * FNSN(dblTmoon)
                + 39.5 * FNSN(2 * dblTmoon) + 0.2 * FNSN(4 * dblTmoon) - 11.1 * FNSN(dblQmoon) - 0.1 * FNSN(2 * dblQmoon) - 6.9 * FNSN(2 * dblRmoon);
            x += 3.5 * FNSN(2 * dblTmoon - 2 * dblMmoon) + 3.4 * FNSN(2 * dblTmoon - dblMmoon - dblQmoon)
                + 3.2 * FNSN(2 * dblTmoon + dblMmoon) + 2.8 * FNSN(2 * dblTmoon - dblQmoon) + 2.5 * FNSN(dblMmoon - dblQmoon)
                - 1.8 * FNSN(dblMmoon + dblQmoon);
            x += 59.0 / 60.0 * FNSN(2 * dblTmoon - 2 * dblRmoon) + 39.0 / 60.0 * FNSN(4 * dblTmoon - dblMmoon)
                - 85.0 / 60.0 * FNSN(2 * dblRmoon - dblMmoon);
            x /= 60.0;
            ctx.dX = FNR(x, 360);
            return ctx.dX;
        }

        /// <summary>Sun zenith distance at sunrise/sunset: 90°50' (34' refraction + 16' semidiameter), as used by almanacs.</summary>
        public const double SunriseZenithDeg = 90.8333333;

        /// <param name="zenithDeg">Sun zenith distance for rise/set. Default 90.0 keeps the VB6 golden
        /// output (Text_Ganit / Kundli). The web Panchang passes <see cref="SunriseZenithDeg"/>.</param>
        public static string SunRiseSetTimeZST(
            AstroContext ctx, double dJDFx, double dLatt, double dLong, double dTimeZone, string sSummerTime,
            double zenithDeg = 90.0, bool signedResidual = false)
        {
            double dJDT = 0, dIK = 0;
            ctx.dJDFsr = dJDFx;
            for (int z = 1; z <= 5; z++)
            {
                dJDT = ctx.dJDFsr - dIK / 360.98564735;
                ctx.dJDFsr = dJDT;
                double dSun = SunBriefSyn(ctx, ctx.dJDFsr);
                double d_AY = FNAT(0.9174 * FNTN(dSun)) + dSun - FNAT(FNTN(dSun));
                double d_BY = FNASN(FNTN(dLatt) * FNSN(d_AY) * 0.4338);
                double d_OA = d_AY - d_BY - zenithDeg; // 90 = VB6 geometric; 90°50' = refraction + semidiameter
                double dST = 16.6981583332 + 15 * (FNFR(ctx.dJDFsr) * 24 + 5.5) + dLong
                           + ctx.dJDFsr * 0.985647335386 + ctx.dJDFsr * ctx.dJDFsr / 3446481700000.0;
                dST = FNR(dST, 360);
                if (signedResidual)
                {
                    // Signed residual in (-180, 180]: an unsigned FNR result (0..360) turns a small
                    // negative error into ~+360deg and jumps the solver one full day back (wrong sunrise day).
                    dIK = FNR(dST - d_OA + 180.0, 360) - 180.0;
                }
                else
                {
                    dIK = FNR(dST - d_OA, 360); // VB6 original (keeps Text_Ganit / Kundli golden parity)
                    if (dIK == 360) dIK = 0;
                }
            }
            ctx.dSunRiseTime = FNFR(dJDT + dTimeZone / 24.0) * 24.0;
            ctx.sSunRiseTime = GenAndPrintFunctions.RAK(ctx, FNDM(ctx, ctx.dSunRiseTime));
            ctx.dJDFsr = dJDT;
            ctx.dJDFss = ctx.dJDFsr + 1;
            for (int z = 1; z <= 5; z++)
            {
                dJDT = ctx.dJDFss - dIK / 360.98564735;
                ctx.dJDFss = dJDT;
                double dSun = SunBriefSyn(ctx, ctx.dJDFss) + 180;
                double d_AY = FNAT(0.9174 * FNTN(dSun)) + dSun - FNAT(FNTN(dSun));
                double d_BY = FNASN(FNTN(dLatt) * FNSN(d_AY) * 0.4338);
                // Sunset uses the anti-solar point (Sun+180), so the zenith term enters with the opposite sign
                double d_OA = d_AY - d_BY - (180.0 - zenithDeg);
                double dST = 16.6981583332 + 15 * (FNFR(ctx.dJDFss) * 24 + 5.5) + dLong
                           + ctx.dJDFss * 0.985647335386 + ctx.dJDFss * ctx.dJDFss / 3446481700000.0;
                dST = FNR(dST, 360);
                if (signedResidual)
                {
                    // Signed residual in (-180, 180]: an unsigned FNR result (0..360) turns a small
                    // negative error into ~+360deg and jumps the solver one full day back (wrong sunrise day).
                    dIK = FNR(dST - d_OA + 180.0, 360) - 180.0;
                }
                else
                {
                    dIK = FNR(dST - d_OA, 360); // VB6 original (keeps Text_Ganit / Kundli golden parity)
                    if (dIK == 360) dIK = 0;
                }
            }
            ctx.dSunSetTime = FNFR(dJDT + dTimeZone / 24.0) * 24.0;
            ctx.dData[0] = ctx.dSunRiseTime;
            ctx.dData[1] = ctx.dSunSetTime;
            ctx.dData[2] = ctx.dJDFsr;
            ctx.dData[3] = ctx.dJDFss;
            return VbCompat.VbCStr(ctx.dSunRiseTime) + "," + VbCompat.VbCStr(ctx.dSunSetTime) + ","
                 + VbCompat.VbCStr(ctx.dJDFsr) + "," + VbCompat.VbCStr(ctx.dJDFss);
        }

        public static string ST_Lagn_Dasam(AstroContext ctx, double dJDFx, double dLatt, double dLong)
        {
            double ayan = Ayanamsa_Calc(dJDFx);

            ctx.dSiderealTime = FNR(99.195 + 360 * FNFR(dJDFx) + dLong + dJDFx * 0.98564735, 360);
            ctx.dSiderealTime += ctx.dNutationObliquity / 3600;
            double dSiderealTimHMS = FNDM(ctx, ctx.dSiderealTime / 15);
            _ = dSiderealTimHMS;

            double dCentury = (dJDFx - 36525) / 36525;
            double dOblqty = 23.439291111 - 46.815 / 3600 * dCentury
                           - 0.00059 / 3600 * dCentury * dCentury
                           + 0.001813 / 3600 * dCentury * dCentury * dCentury;
            dOblqty += ctx.dNutationObliquity / 3600;

            ctx.dPlt[1] = FNAT(FNCS(dOblqty) * FNTN(ctx.dSiderealTime)
                        + FNSN(dOblqty) * FNTN(dLatt) / FNCS(ctx.dSiderealTime))
                        + 90 + ctx.dSiderealTime - FNAT(FNTN(ctx.dSiderealTime));
            ctx.dPlt[1] = FNR(ctx.dPlt[1] - ayan, 360);

            ctx.dPlt[11] = FNAT(1.09 * FNTN(ctx.dSiderealTime)) + ctx.dSiderealTime - FNAT(FNTN(ctx.dSiderealTime));
            ctx.dPlt[11] = FNR(ctx.dPlt[11] - ayan, 360);

            ctx.dPltS[1] = FNQ(ctx.dPlt[1]);
            ctx.dPltS[11] = FNQ(ctx.dPlt[11]);

            ctx.dData[0] = ctx.dSiderealTime;
            ctx.dData[1] = ctx.dPlt[1];
            ctx.dData[2] = ctx.dPlt[11];

            return VbCompat.VbStr(ctx.dSiderealTime) + "," + VbCompat.VbStr(ctx.dPlt[1]) + "," + VbCompat.VbStr(ctx.dPlt[11]);
        }

        public static double IshatKaalGPdec(AstroContext ctx, double dJD, double dLatt, double dLong)
        {
            ctx.dY = SunBriefSyn(ctx, dJD);
            double dAYx = FNAT(0.9174 * FNTN(ctx.dY)) + ctx.dY - FNAT(FNTN(ctx.dY));
            double dBY = FNASN(FNTN(dLatt) * FNSN(dAYx) * 0.4338);
            double dOA = dAYx - dBY - 90;
            double dST1 = 16.6981583332 + 15 * (FNFR(dJD) * 24 + 5.5) + dLong
                        + dJD * 0.985647335386 + dJD * dJD / 3446481700000.0;
            dST1 = FNR(dST1, 360);
            double dblIshatKalDeg = FNR(dST1 - dOA, 360);
            if (dblIshatKalDeg == 360) dblIshatKalDeg = 0;
            return dblIshatKalDeg / 6.0;
        }

        public static double Lagnodya_Kaal_ZST(
            AstroContext ctx, double dJD, double dLong, double dLatt, double lagDeg, double dTimeZone, string sSummerTime)
        {
            ctx.dY = lagDeg + Ayanamsa_Calc(dJD);
            double dAYx = FNAT(0.9174 * FNTN(ctx.dY)) + ctx.dY - FNAT(FNTN(ctx.dY));
            double dBY = FNASN(FNTN(dLatt) * FNSN(dAYx) * 0.4338);
            double dOA = FNR(dAYx - dBY - 90, 360);
            ctx.dX = FNR(36000 + dOA - dLong - 0.98564735 * VbCompat.VbInt(dJD) - 99.195, 360) / 360.98564735 * 24;

            if (sSummerTime == "Y")
            {
                DateTime dtDate = ParseDdMmYyyy(JD2DT(ctx, dJD));
                ctx.dtDate = dtDate;
                ctx.dSummerTime = (dtDate.Month > 4 && dtDate.Month < 11) ? -1 : 0;
            }
            return FNR(ctx.dX + dTimeZone + ctx.dSummerTime, 24);
        }

        public static string Godhuli_LagnaTimeZST(
            AstroContext ctx, DateTime dt2Check, double dLong, double dLatt, double dTimeZone, string sSummerTime)
        {
            ctx.dJD = DT2JDF(ctx, dt2Check, 10, dTimeZone, ctx.sCountry, sSummerTime);
            SunRiseSetTimeZST(ctx, ctx.dJD, dLatt, dLong, dTimeZone, sSummerTime);

            ctx.dX = ctx.dSunSetTime - (ctx.dSunSetTime - ctx.dSunRiseTime) / 30 / 2;
            ctx.dY = ctx.dSunSetTime + (ctx.dSunSetTime - ctx.dSunRiseTime) / 30 * 2;

            if (sSummerTime == "Y")
                ctx.dSummerTime = (dt2Check.Month > 4 && dt2Check.Month < 11) ? -1 : 0;

            return "Godhuli " + VbCompat.Trim(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, ctx.dX)))
                 + " to " + VbCompat.Trim(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, ctx.dY)));
        }

        public static string RsiNum2RsiName(int rsiNum)
            => VbCompat.Choose(rsiNum, "Mesha", "Vrisha", "Mithuna", "Karka", "Simha", "Kanya",
                               "Tula", "Vrischika", "Dhanu", "Makra", "Kumbha", "Meena") ?? string.Empty;

        public static int VaarAnkHindu(
            AstroContext ctx, double dJDFx, double dZSTime, double dLong, double dLatt, double dTimeZone, string sSummerTime)
        {
            ctx.iVaarAnkHindu = (int)VbCompat.IntMod(VbCompat.VbCLng(VbCompat.VbInt(dJDFx + dTimeZone / 24.0)), 7) + 1;

            ctx.bCalcSunMonOnly = true;
            PlanetsLongLattDeclRet(ctx, dJDFx);
            ctx.bCalcSunMonOnly = false;

            ST_Lagn_Dasam(ctx, dJDFx, dLatt, dLong);

            if (dZSTime < 12 && FNR(ctx.dPlt[2] - ctx.dPlt[1], 360) < 180)
                ctx.iVaarAnkHindu = iFNR(ctx.iVaarAnkHindu - 1, 7);

            return ctx.iVaarAnkHindu;
        }

        // -----------------------------------------------------------------
        // Full Planetary Longitudes / Latitudes / Declinations / Retrograde
        // -----------------------------------------------------------------

        public static double[] PlanetsLongLattDeclRet(AstroContext ctx, double dJDFx)
        {
            var dAry = new double[37];
            var dPerihelion = new double[9];
            var dHelioPlt = new double[9];
            double MAS = 0, DHL = 0, dR = 0;

            var M1X_d = new double[9];
            var MAP = new double[9];

            for (int z = 1; z <= 10; z++)
                ctx.sPltNam[z] = VbCompat.Choose(z, "ASC", "SUN", "MON", "MAR", "MER", "JUP", "VEN", "SAT", "RAH", "KET");

            dJDFx = Correction_Delta_T(ctx, dJDFx);

            float fSpan = (float)36525.0;
            double dRahuMean = FNR(259.2097527 - 1934.138634 * dJDFx / fSpan, 360) + 7.48 / 3600 * Math.Pow(dJDFx / 36525.0, 2);
            ctx.dAyanamsa = 22.462056 + dJDFx / 26163.259 - 17.23 / 3600 * FNSN(dRahuMean) + 0.21 / 3600 * FNSN(2 * dRahuMean) - 3.142 / 3600;

            // Sun
            double dJuliYr = dJDFx / 36525.0;
            double MSNQQ_d = 279.2038555 + (129602768.13 / 3600) * dJuliYr + 1.089 / 3600 * dJuliYr * dJuliYr;
            double MSAQQ_d = 357.9830444 + (129596579.1 / 3600) * dJuliYr - (0.541 / 3600) * dJuliYr * dJuliYr - (0.012 / 3600) * dJuliYr * dJuliYr * dJuliYr;
            double RHUQQ_d = 259.2097527 - (6962911.23 / 3600) * dJuliYr + 7.48 / 3600 * dJuliYr * dJuliYr;
            double ABBQQ_d = 1 * (-20.5 - 0.34 * FNCS(MSAQQ_d)) / 3600;
            double NUTQQ_d = -1.27 * FNSN(2 * MSNQQ_d) + 0.13 * FNSN(MSAQQ_d) - 0.05 * FNSN(3 * MSNQQ_d + 79) - 17.23 * FNSN(RHUQQ_d) + 0.21 * FNSN(2 * RHUQQ_d);
            NUTQQ_d = 1 * NUTQQ_d / 3600;

            double MQQ_d = FNR(MSAQQ_d, 360);
            MAS = MQQ_d;
            double XQQ_d = 6910.057 * FNSN(MQQ_d) + 72.338 * FNSN(2 * MQQ_d) + 1.054 * FNSN(3 * MQQ_d) + 0.018 * FNSN(4 * MQQ_d);
            double XLQQ_d = -17.24 * (dJuliYr + 0.003 * dJuliYr * dJuliYr) * FNSN(MQQ_d) - 0.361 * dJuliYr * FNSN(2 * MQQ_d);
            double dNutationAyan = XLQQ_d;
            XQQ_d = (XQQ_d + XLQQ_d) / 3600;
            double MMQQ_d = MQQ_d;
            double XXQQ_d = XQQ_d;
            double YQQ_d = MSNQQ_d + XQQ_d;
            _ = MMQQ_d; _ = XXQQ_d;

            double PSLQQ_d = 6.4 * FNSN(231.19 + 20.2 * dJuliYr) + (1.882 - 0.016 * dJuliYr) * FNSN(57.24 + 150.27 * dJuliYr) + 0.266 * FNSN(31.8 + 119 * dJuliYr) + 0.202 * FNSN(315.6 + 893 * dJuliYr);
            double VQQ_d = FNDG(ctx, 62.4544361) + (81066394.75 / 3600) * dJuliYr + (0.02581 / 3600) * dJuliYr * dJuliYr;
            double QVQQ_d = VQQ_d + 180;
            double PSVQQ_d = 4.84 * FNSN(QVQQ_d) - 5.53 * FNSN(2 * QVQQ_d) - 0.67 * FNSN(3 * QVQQ_d) - 0.21 * FNSN(4 * QVQQ_d) - 0.12 * FNSN(2 * QVQQ_d + MSAQQ_d)
                           - 2.5 * FNSN(MSAQQ_d + 12 - 2 * QVQQ_d) - 1.56 * FNSN(MSAQQ_d + 12 - 3 * QVQQ_d)
                           + 0.14 * FNSN(MSAQQ_d + 12 - 4 * QVQQ_d) - 1.02 * FNSN(2 * MSAQQ_d + 40 - 3 * QVQQ_d);
            PSVQQ_d = PSVQQ_d - 0.15 * FNSN(2 * MSAQQ_d + 40 - 4 * QVQQ_d) + 0.12 * FNSN(2 * MSAQQ_d + 40 - 5 * QVQQ_d) - 0.15 * FNSN(MSAQQ_d + 56 - 5 * QVQQ_d);

            double QJQQ_d = 180 - FNDG(ctx, 41.114619) - (118672080.98 / 3600) * dJuliYr + 0.11613 * dJuliYr * dJuliYr;
            double PSJQQ_d = 7.21 * FNSN(QJQQ_d - 1.083333) - 2.73 * FNSN(12 * QJQQ_d - 0.25) - 0.16 * FNSN(3 * QJQQ_d + 4.85) + 2.6 * FNSN(QJQQ_d + MSAQQ_d + 85.7667) - 1.67 * FNSN(2 * QJQQ_d + MSAQQ_d - 22.6);
            PSJQQ_d = PSJQQ_d - 0.56 * FNSN(3 * QJQQ_d + MSAQQ_d + 87.2) - 0.16 * FNSN(MSAQQ_d - QJQQ_d + 20.1) - 0.21 * FNSN(3 * QJQQ_d + 2 * MSAQQ_d + 77);

            double QMQQ_d = 195.8056 + 191.4048157 * dJuliYr * 100 - MSAQQ_d + 5.29;
            double PSMQQ_d = 2.04 * FNSN(2 * QMQQ_d + 0.25) + 0.27 * FNSN(QMQQ_d - 0.6) - 1.77 * FNSN(2 * QMQQ_d + MSAQQ_d - 36.25167) - 0.58 * FNSN(4 * QMQQ_d + 2 * MSAQQ_d + 84) - 0.5 * FNSN(4 * QMQQ_d + MSAQQ_d - 47) - 0.43 * FNSN(3 * QMQQ_d + MSAQQ_d - 47.7);
            PSMQQ_d -= 0.43 * FNSN(3 * QMQQ_d + MSAQQ_d - 47.7);

            double QCQQ_d = FNDG(ctx, 344.38316) + (1602961611.18 / 3600) * dJuliYr - (5.169 / 3600) * dJuliYr * dJuliYr + (0.0068 / 3600) * dJuliYr * dJuliYr * dJuliYr;
            double PSCQQ_d = 6.44 * FNSN(QCQQ_d) - 0.42 * FNSN(QCQQ_d - MSAQQ_d);
            double DLQQ_d = (PSLQQ_d + PSMQQ_d + PSJQQ_d + PSVQQ_d + PSCQQ_d) / 3600;

            double DRVQQ_d = -1.12 * FNCS(QVQQ_d) + 3.25 * FNCS(2 * QVQQ_d + 0.1167) + 0.5 * FNCS(3 * QVQQ_d - 1.0833) + 0.18 * FNCS(4 * QVQQ_d - 0.24) + 0.08 * FNCS(5 * QVQQ_d - 3);
            double DRJQQ_d = 3.36 * FNCS(QJQQ_d - 1.1) - 1.91 * FNCS(2 * QJQQ_d - 0.2167) - 0.13 * FNCS(3 * QJQQ_d + 4.35);
            double DRCQQ_d = 6.35 * FNCS(QCQQ_d);
            double DRQQ_d = (DRVQQ_d + DRJQQ_d + DRCQQ_d) / (dRCN * 3600);

            YQQ_d = FNR(YQQ_d + NUTQQ_d + ABBQQ_d + DLQQ_d, 360);
            double Y_d = YQQ_d;

            double M_d = FNFR(2.994397 + dJDFx / 365.25964) * 360;
            double MM_d = M_d;
            double X_d = 1.9142998 * FNSN(M_d) + FNSN(2 * M_d) / 50.0290666 + FNSN(3 * M_d) / 3455.396;
            double XX_d = X_d;
            ctx.dPlt[2] = FNR(Y_d, 360);

            ctx.sX = EarthSun.LBR_For_Earth_or_Sun(dJDFx + 2415019.5, "S");
            ctx.dPlt[2] = VbCompat.VbCDbl(VbCompat.Mid(ctx.sX, 1, VbCompat.InStr(ctx.sX, "|") - 1));

            // Moon
            double T_mn = (dJDFx - 0.5) / 36525.0;
            double DJD_mn = dJDFx - 0.5;
            double T2_mn = T_mn * T_mn;

            double M1_mn = DJD_mn / 27.32158213;
            double M2_mn = DJD_mn / 365.2596407;
            double M3_mn = DJD_mn / 27.55455094;
            double M4_mn = DJD_mn / 29.53058868;
            double M5_mn = DJD_mn / 27.21222039;
            double M6_mn = DJD_mn / 6798.363307;

            M1_mn = 360 * (M1_mn - VbCompat.VbInt(M1_mn));
            M2_mn = 360 * (M2_mn - VbCompat.VbInt(M2_mn));
            M3_mn = 360 * (M3_mn - VbCompat.VbInt(M3_mn));
            M4_mn = 360 * (M4_mn - VbCompat.VbInt(M4_mn));
            M5_mn = 360 * (M5_mn - VbCompat.VbInt(M5_mn));
            M6_mn = 360 * (M6_mn - VbCompat.VbInt(M6_mn));

            double LD_mn = 270.434164 + M1_mn - (0.001133 - 0.0000019 * T_mn) * T2_mn;
            double MS_mn = 358.475833 + M2_mn - (0.00015 + 0.0000033 * T_mn) * T2_mn;
            double MD_mn = 296.104608 + M3_mn + (0.009192 + 0.0000144 * T_mn) * T2_mn;
            double DE_mn = 350.737486 + M4_mn - (0.001436 - 0.0000019 * T_mn) * T2_mn;
            double F_mn = 11.250889 + M5_mn - (0.003211 + 0.0000003 * T_mn) * T2_mn;
            double N_mn = 259.183275 - M6_mn + (0.002078 + 0.000022 * T_mn) * T2_mn;
            double A_mn = FNRAD(51.2 + 20.2 * T_mn);
            double SA_mn = Math.Sin(A_mn);
            double SN_mn = Math.Sin(FNRAD(N_mn));

            double B_mn = 346.56 + (132.87 - 0.0091731 * T_mn) * T_mn;
            double SB_mn = 0.003964 * Math.Sin(FNRAD(B_mn));
            double C_mn = FNRAD(N_mn + 275.05 - 2.3 * T_mn);
            double SC_mn = Math.Sin(C_mn);
            LD_mn += 0.000233 * SA_mn + SB_mn + 0.001964 * SN_mn;
            MS_mn -= 0.001778 * SA_mn;
            MD_mn += 0.000817 * SA_mn + SB_mn + 0.002541 * SN_mn;
            F_mn += SB_mn - 0.024691 * SN_mn - 0.004328 * SC_mn;
            DE_mn += 0.002011 * SA_mn + SB_mn + 0.001964 * SN_mn;
            double E_mn = 1 - (0.002495 + 0.00000752 * T_mn) * T_mn;
            double E2_mn = E_mn * E_mn;
            LD_mn = FNRAD(LD_mn); MS_mn = FNRAD(MS_mn); N_mn = FNRAD(N_mn);
            DE_mn = FNRAD(DE_mn); F_mn = FNRAD(F_mn); MD_mn = FNRAD(MD_mn);
            _ = N_mn;

            double L_mn = 6.28875 * Math.Sin(MD_mn);
            L_mn += 1.274018 * Math.Sin(2 * DE_mn - MD_mn);
            L_mn += 0.658309 * Math.Sin(2 * DE_mn);
            L_mn += 0.213616 * Math.Sin(2 * MD_mn) - E_mn * 0.185596 * Math.Sin(MS_mn);
            L_mn -= 0.114336 * Math.Sin(2 * F_mn);
            L_mn += 0.058793 * Math.Sin(2 * (DE_mn - MD_mn));
            L_mn += 0.057212 * E_mn * Math.Sin(2 * DE_mn - MS_mn - MD_mn);
            L_mn += 0.05332 * Math.Sin(2 * DE_mn + MD_mn);
            L_mn += 0.045874 * E_mn * Math.Sin(2 * DE_mn - MS_mn);
            L_mn += 0.041024 * E_mn * Math.Sin(MD_mn - MS_mn);
            L_mn -= 0.034718 * Math.Sin(DE_mn);
            L_mn -= E_mn * 0.030465 * Math.Sin(MS_mn + MD_mn);
            L_mn += 0.015326 * Math.Sin(2 * (DE_mn - F_mn));
            L_mn -= 0.012528 * Math.Sin(2 * F_mn + MD_mn);
            L_mn -= 0.01098 * Math.Sin(F_mn - MD_mn);
            L_mn += 0.010674 * Math.Sin(4 * DE_mn - MD_mn);
            L_mn += 0.010034 * Math.Sin(3 * MD_mn);
            L_mn += 0.008548 * Math.Sin(4 * DE_mn - 2 * MD_mn);
            L_mn -= E_mn * 0.00791 * Math.Sin(MS_mn - MD_mn + 2 * DE_mn);
            L_mn -= E_mn * 0.006783 * Math.Sin(2 * DE_mn + MS_mn);
            L_mn += 0.005162 * Math.Sin(MD_mn - DE_mn) + E_mn * 0.005 * Math.Sin(MS_mn + DE_mn);
            L_mn += 0.003862 * Math.Sin(4 * DE_mn);
            L_mn += E_mn * 0.004049 * Math.Sin(MD_mn - MS_mn + 2 * DE_mn);
            L_mn += 0.003996 * Math.Sin(2 * (MD_mn + DE_mn));
            L_mn += 0.003665 * Math.Sin(2 * DE_mn - 3 * MD_mn);
            L_mn += E_mn * 0.002695 * Math.Sin(2 * MD_mn - MS_mn);
            L_mn += 0.002602 * Math.Sin(MD_mn - 2 * (F_mn + DE_mn));
            L_mn += E_mn * 0.002396 * Math.Sin(2 * (DE_mn - MD_mn) - MS_mn);
            L_mn -= 0.002349 * Math.Sin(MD_mn + DE_mn);
            L_mn += E2_mn * 0.002249 * Math.Sin(2 * (DE_mn - MS_mn));
            L_mn -= E_mn * 0.002125 * Math.Sin(2 * MD_mn + MS_mn);
            L_mn -= E2_mn * 0.002079 * Math.Sin(2 * MS_mn) - E2_mn * 0.002059 * Math.Sin(2 * (DE_mn - MS_mn) - MD_mn);
            L_mn -= 0.001773 * Math.Sin(MD_mn + 2 * (DE_mn - F_mn));
            L_mn -= 0.001595 * Math.Sin(2 * (F_mn + DE_mn));
            L_mn += E_mn * 0.00122 * Math.Sin(4 * DE_mn - MS_mn - MD_mn);
            L_mn -= 0.00111 * Math.Sin(2 * (MD_mn + F_mn));
            L_mn += 0.000892 * Math.Sin(MD_mn - 3 * DE_mn);
            L_mn -= E_mn * 0.000811 * Math.Sin(MS_mn + MD_mn + 2 * DE_mn);
            L_mn += E_mn * 0.000761 * Math.Sin(4 * DE_mn - MS_mn - 2 * MD_mn);
            L_mn += E2_mn * 0.000704 * Math.Sin(MD_mn - 2 * (MS_mn + DE_mn));
            L_mn += E_mn * 0.000693 * Math.Sin(MS_mn - 2 * (MD_mn - DE_mn));
            L_mn += E_mn * 0.000598 * Math.Sin(2 * (DE_mn - F_mn) - MS_mn);
            L_mn += 0.00055 * Math.Sin(MD_mn + 4 * DE_mn);
            L_mn += 0.000538 * Math.Sin(4 * MD_mn);
            L_mn += E_mn * 0.000521 * Math.Sin(4 * DE_mn - MS_mn);
            L_mn += 0.000486 * Math.Sin(2 * MD_mn - DE_mn);
            L_mn += E2_mn * 0.000717 * Math.Sin(MD_mn - 2 * MS_mn);

            double LAM_mn = LD_mn + FNRAD(L_mn);
            const double TPI_mn = 6.283185308;
            while (LAM_mn < 0) LAM_mn += TPI_mn;
            while (LAM_mn > TPI_mn) LAM_mn -= TPI_mn;

            ctx.dPlt[3] = FNR(LAM_mn * 360 / TPI_mn + ABBQQ_d + NUTQQ_d, 360);
            ctx.dPlt[3] = FNR(ctx.dPlt[3], 360);

            if (ctx.bCalcSunMonOnly)
            {
                ctx.dPlt[2] = FNR(ctx.dPlt[2] - ctx.dAyanamsa, 360);
                ctx.dPlt[3] = FNR(ctx.dPlt[3] - ctx.dAyanamsa, 360);
                return dAry;
            }

            double R_d = 0.99972091 / (1 + 0.016706 * FNCS(MM_d + XX_d)) + DRQQ_d;
            double H_d = Y_d;
            double J_d = R_d;
            double dJuliYrNum = (dJDFx - 0.5) / 36525.0;

            for (int panchgrahi = 1; panchgrahi <= 5; panchgrahi++)
            {
                double m1_d = 0, m2_d = 0, m3_d = 0;
                double p_d = 0, p1_d = 0, p2_d = 0, p3_d = 0;
                double k_d = 0, k1_d = 0, k2_d = 0, k3_d = 0;
                double l_d = 0, l1_d = 0, l2_d = 0, l3_d = 0;
                double n_d = 0, n1_d = 0, n2_d = 0, n3_d = 0;
                double q_d = 0;

                switch (panchgrahi)
                {
                    case 1:
                        M_d = 293.737334; m1_d = 53.17137642; m2_d = 0.0003107; m3_d = 0;
                        p_d = 334.218203; p1_d = 1.8407584; p2_d = 0.0001299; p3_d = -0.00000119;
                        k_d = 0.0933129; k1_d = 0.000092064; k2_d = 0.000000077; k3_d = 0;
                        l_d = 1.850333; l1_d = -0.000675; l2_d = 0.0000126; l3_d = 0;
                        n_d = 48.786442; n1_d = 0.7709917; n2_d = -0.0000014; n3_d = -0.00000533;
                        q_d = 1.5236883; ctx.sTxt = "Mars";
                        break;
                    case 2:
                        M_d = 178.179078; m1_d = 415.2057519; m2_d = 0.0003011; m3_d = 0;
                        p_d = 75.899697; p1_d = 1.5554889; p2_d = 0.0002947; p3_d = 0;
                        k_d = 0.20561421; k1_d = 0.00002046; k2_d = 0.00000003; k3_d = 0;
                        l_d = 7.002881; l1_d = 0.0018608; l2_d = -0.0000183; l3_d = 0;
                        n_d = 47.145944; n1_d = 1.1852083; n2_d = 0.0001739; n3_d = 0;
                        q_d = 0.3870986; ctx.sTxt = "Mercury";
                        break;
                    case 3:
                        M_d = 238.049257; m1_d = 8.434172183; m2_d = 0.0003347; m3_d = -0.00000165;
                        p_d = 12.720972; p1_d = 1.6099617; p2_d = 0.00105627; p3_d = -0.00000343;
                        k_d = 0.04833475; k1_d = 0.00016418; k2_d = -0.0000004676; k3_d = -0.0000000017;
                        l_d = 1.308736; l1_d = -0.0056961; l2_d = 0.0000039; l3_d = 0;
                        n_d = 99.443414; n1_d = 1.01053; n2_d = 0.00035222; n3_d = -0.00000851;
                        q_d = 5.202561; ctx.sTxt = "Jupiter";
                        break;
                    case 4:
                        M_d = 342.767053; m1_d = 162.5533664; m2_d = 0.0003097; m3_d = 0;
                        p_d = 130.163833; p1_d = 1.4080361; p2_d = -0.0009764; p3_d = 0;
                        k_d = 0.00682069; k1_d = -0.00004774; k2_d = 0.000000091; k3_d = 0;
                        l_d = 3.393631; l1_d = 0.0010058; l2_d = -0.000001; l3_d = 0;
                        n_d = 75.779647; n1_d = 0.89985; n2_d = 0.00041; n3_d = 0;
                        q_d = 0.7233316; ctx.sTxt = "Venus";
                        break;
                    case 5:
                        M_d = 266.564377; m1_d = 3.398638567; m2_d = 0.0003245; m3_d = -0.0000058;
                        p_d = 91.098214; p1_d = 1.9584158; p2_d = 0.00082636; p3_d = 0.00000461;
                        k_d = 0.05589232; k1_d = -0.0003455; k2_d = -0.000000728; k3_d = 0.00000000074;
                        l_d = 2.4938056; l1_d = -0.0039189; l2_d = -0.00001549; l3_d = 0.00000004;
                        n_d = 112.790414; n1_d = 0.8731951; n2_d = -0.00015218; n3_d = -0.00000531;
                        q_d = 9.554747; ctx.sTxt = "Saturn";
                        break;
                }

                M_d = (M_d - p_d) + dJuliYrNum * (360 * m1_d - p1_d)
                    + dJuliYrNum * dJuliYrNum * (m2_d - p2_d)
                    + dJuliYrNum * dJuliYrNum * dJuliYrNum * (m3_d - p3_d);
                M1X_d[panchgrahi] = M_d;

                p_d = (p_d - n_d) + dJuliYrNum * (p1_d - n1_d)
                    + dJuliYrNum * dJuliYrNum * (p2_d - n2_d)
                    + dJuliYrNum * dJuliYrNum * dJuliYrNum * (p3_d - n3_d);

                n_d = n_d + n1_d * dJuliYrNum + n2_d * dJuliYrNum * dJuliYrNum + n3_d * dJuliYrNum * dJuliYrNum * dJuliYrNum;

                dHelioPlt[panchgrahi + 3] = FNQ(FNR(p_d + n_d - ctx.dAyanamsa, 360));
                dPerihelion[panchgrahi + 3] = FNQ(FNR(p_d + n_d - M_d - ctx.dAyanamsa, 360));
                ctx.dMeanPlanet[panchgrahi + 3] = FNQ(FNR(M_d + p_d + n_d - ctx.dAyanamsa, 360));

                k_d = k_d + k1_d * dJuliYrNum + k2_d * dJuliYrNum * dJuliYrNum + k3_d * dJuliYrNum * dJuliYrNum * dJuliYrNum;
                l_d = l_d + l1_d * dJuliYrNum + l2_d * dJuliYrNum * dJuliYrNum + l3_d * dJuliYrNum * dJuliYrNum * dJuliYrNum;

                MAP[1] = M1X_d[2];
                MAP[2] = M1X_d[4];
                MAP[3] = M1X_d[1];
                MAP[4] = M1X_d[3];
                MAP[5] = M1X_d[5];

                double DL_per = 0, DML_per = 0, DM_per = 0, DHL_per = 0, DA_per = 0, DR_per = 0, DS_per = 0, DP_per = 0;

                switch (panchgrahi)
                {
                    case 1:
                    {
                        double A = 3 * MAP[4] - 8 * MAP[3] + 4 * MAS;
                        double SA = Math.Sin(A), CA = Math.Cos(A);
                        DML_per = FNRAD(-1 * (0.01133 * SA + 0.00933 * CA));
                        DM_per = DML_per;

                        DL_per = 0.00705 * Math.Cos(MAP[4] - MAP[3] - 0.85448);
                        DL_per += 0.00607 * Math.Cos(2 * MAP[4] - MAP[3] - 3.2873);
                        DL_per += 0.00445 * Math.Cos(2 * MAP[4] - 2 * MAP[3] - 3.3492);
                        DL_per += 0.00388 * Math.Cos(MAS - 2 * MAP[3] + 0.35771);
                        DL_per += 0.00238 * Math.Cos(MAS - MAP[3] + 0.61256);
                        DL_per += 0.00204 * Math.Cos(2 * MAS - 3 * MAP[3] + 2.7688);
                        DL_per += 0.00177 * Math.Cos(3 * MAP[3] - MAP[2] - 1.0053);
                        DL_per += 0.00136 * Math.Cos(2 * MAS - 4 * MAP[3] + 2.6894);
                        DL_per += 0.00104 * Math.Cos(MAP[4] + 0.30749);

                        DR_per = 0.000053227 * Math.Cos(MAP[4] - MAP[3] + 0.771864);
                        DR_per += 0.000050989 * Math.Cos(2 * MAP[4] - 2 * MAP[3] - 1.77997);
                        DR_per += 0.000038278 * Math.Cos(2 * MAP[4] - MAP[3] - 1.71617);
                        DR_per += 0.000015996 * Math.Cos(MAS - MAP[3] - 0.969618);
                        DR_per += 0.000014764 * Math.Cos(2 * MAS - 3 * MAP[3] + 1.16768);
                        DR_per += 0.000008966 * Math.Cos(MAP[4] - 2 * MAP[3] + 0.761225);
                        DR_per += 0.000007914 * Math.Cos(3 * MAP[4] - 2 * MAP[3] - 2.43887);
                        DR_per += 0.000007004 * Math.Cos(2 * MAP[4] - 3 * MAP[3] - 1.79573);
                        DR_per += 0.00000662 * Math.Cos(MAS - 2 * MAP[3] + 1.97575);
                        DR_per += 0.00000493 * Math.Cos(3 * MAP[4] - 3 * MAP[3] - 1.33069);
                        DR_per += 0.000004693 * Math.Cos(3 * MAS - 5 * MAP[3] + 3.32665);
                        DR_per += 0.000004571 * Math.Cos(2 * MAS - 4 * MAP[3] + 4.27086);
                        DR_per += 0.000004409 * Math.Cos(3 * MAP[4] - MAP[3] - 2.02158);
                        break;
                    }
                    case 2:
                    {
                        DL_per = 0.00204 * Math.Cos(5 * MAP[2] - 2 * MAP[1] + 0.21328);
                        DL_per += 0.00103 * Math.Cos(2 * MAP[2] - MAP[1] - 2.8046);
                        DL_per += 0.00091 * Math.Cos(2 * MAP[4] - MAP[1] - 0.64582);
                        DL_per += 0.00078 * Math.Cos(5 * MAP[2] - 3 * MAP[1] + 0.17692);

                        DR_per = 0.000007525 * Math.Cos(2 * MAP[4] - MAP[1] + 0.925251);
                        DR_per += 0.000006802 * Math.Cos(5 * MAP[2] - 3 * MAP[1] - 4.53642);
                        DR_per += 0.000005457 * Math.Cos(2 * MAP[2] - 2 * MAP[1] - 1.24246);
                        DR_per += 0.000003569 * Math.Cos(5 * MAP[2] - MAP[1] - 1.35699);
                        break;
                    }
                    case 3:
                    {
                        double T = dJDFx / 36525.0;
                        double PLAN = ((-0.0000000017 * T - 0.0000004676) * T + 0.00016418) * T + 0.04833475;
                        double J1 = T / 5 + 0.1;
                        double J2 = FNUNW(4.14473 + 52.9691 * T);
                        double J3 = FNUNW(4.641118 + 21.32991 * T);
                        double J4 = FNUNW(4.250177 + 7.478172 * T);
                        double J5 = 5 * J3 - 2 * J2;
                        double J6 = 2 * J2 - 6 * J3 + 3 * J4;
                        double J7 = J3 - J2;

                        double SJ3 = Math.Sin(J3), CJ3 = Math.Cos(J3), S2J3 = Math.Sin(2 * J3), C2J3 = Math.Cos(2 * J3);
                        double SJ5 = Math.Sin(J5), CJ5 = Math.Cos(J5), S2J5 = Math.Sin(2 * J5);
                        double SJ6 = Math.Sin(J6), SJ7 = Math.Sin(J7), CJ7 = Math.Cos(J7);
                        double S2J7 = Math.Sin(2 * J7), C2J7 = Math.Cos(2 * J7);
                        double S3J7 = Math.Sin(3 * J7), C3J7 = Math.Cos(3 * J7);
                        double S4J7 = Math.Sin(4 * J7), C4J7 = Math.Cos(4 * J7), C5J7 = Math.Cos(5 * J7);

                        DML_per = (0.331364 - (0.010281 + 0.004692 * J1) * J1) * SJ5;
                        DML_per += (0.003228 - (0.064436 - 0.002075 * J1) * J1) * CJ5;
                        DML_per -= (0.003083 + (0.000275 - 0.000489 * J1) * J1) * S2J5;
                        DML_per += 0.002472 * SJ6 + 0.013619 * SJ7;
                        DML_per += 0.018472 * S2J7 + 0.006717 * S3J7;
                        DML_per += 0.002775 * S4J7 + 0.006417 * S2J7 * SJ3;
                        DML_per += (0.007275 - 0.001253 * J1) * SJ7 * SJ3;
                        DML_per += 0.002439 * S3J7 * SJ3;
                        DML_per -= (0.035681 + 0.001208 * J1) * SJ7 * CJ3;
                        DML_per -= 0.003767 * C2J7 * SJ3;
                        DML_per -= (0.033839 + 0.001125 * J1) * CJ7 * SJ3;
                        DML_per -= 0.004261 * S2J7 * CJ3;
                        DML_per += (0.001161 * J1 - 0.006333) * CJ7 * CJ3;
                        DML_per += 0.002178 * CJ3 - 0.006675 * C2J7 * CJ3;
                        DML_per += -0.002664 * C3J7 * CJ3 - 0.002572 * SJ7 * S2J3;
                        DML_per += -0.003567 * S2J7 * S2J3 + 0.002094 * CJ7 * C2J3;
                        DML_per += 0.003342 * C2J7 * C2J3;
                        DML_per = FNRAD(DML_per);

                        DS_per = (3606 + (130 - 43 * J1) * J1) * SJ5;
                        DS_per += (1289 - 580 * J1) * CJ5 - 6764 * SJ7 * SJ3;
                        DS_per += -1110 * S2J7 * SJ3 - 224 * S3J7 - SJ3 - 204 * SJ3;
                        DS_per += (1284 + 116 * J1) * CJ7 * SJ3 + 188 * C2J7 * SJ3;
                        DS_per += (1460 + 130 * J1) * SJ7 * CJ3 + 224 * S2J7 * CJ3;
                        DS_per += -817 * CJ3 + 6074 * CJ3 * CJ7 + 992 * C2J7 * CJ3;
                        DS_per += 508 * C3J7 * CJ3 + 230 * C4J7 * CJ3 + 108 * C5J7 * CJ3;
                        DS_per += -(956 + 73 * J1) * SJ7 * S2J3 + 448 * S2J7 * S2J3;
                        DS_per += 137 * S3J7 * S2J3 + (108 * J1 - 997) * CJ7 * S2J3;
                        DS_per += 480 * C2J7 * S2J3 + 148 * C3J7 * S2J3;
                        DS_per += (99 * J1 - 956) * SJ7 * C2J3 + 490 * S2J7 * C2J3;
                        DS_per += 158 * S3J7 * C2J3 + 179 * C2J3;
                        DS_per += (1024 + 75 * J1) * CJ7 * C2J3 - 437 * C2J7 * C2J3;
                        DS_per -= 132 * C3J7 * C2J3;
                        DS_per *= 0.0000001;

                        DP_per = (0.007192 - 0.003147 * J1) * SJ5;
                        DP_per -= 0.004344 * SJ3;
                        DP_per += (J1 * (0.000197 * J1 - 0.000675) - 0.020428) * CJ5;
                        DP_per += 0.034036 * CJ7 * SJ3;
                        DP_per += (0.007269 + 0.000672 * J1) * SJ7 * SJ3;
                        DP_per += 0.005614 * C2J7 * SJ3 + 0.002964 * C3J7 * SJ3;
                        DP_per += 0.037761 * SJ7 * CJ3 + 0.006158 * S2J7 * CJ3;
                        DP_per += -0.006603 * CJ7 * CJ3 - 0.005356 * SJ7 * S2J3;
                        DP_per += 0.002722 * S2J7 * S2J3 + 0.004483 * CJ7 * S2J3;
                        DP_per += -0.002642 * C2J7 * S2J3 + 0.004403 * SJ7 * C2J3;
                        DP_per += -0.002536 * S2J7 * C2J3 + 0.005547 * CJ7 * C2J3;
                        DP_per -= 0.002689 * C2J7 * C2J3;

                        DM_per = DML_per - FNRAD(DP_per) / PLAN;
                        DA_per = 205 * CJ7 - 263 * CJ5 + 693 * C2J7 + 312 * C3J7;
                        DA_per += 147 * C4J7 + 299 * SJ7 * SJ3 + 181 * C2J7 * SJ3;
                        DA_per += 204 * S2J7 * CJ3 + 111 * S3J7 * CJ3 - 337 * CJ7 * CJ3;
                        DA_per -= 111 * C2J7 * CJ3;
                        DA_per *= 0.000001;
                        break;
                    }
                    case 4:
                    {
                        double T = dJDFx / 36525.0;
                        DML_per = FNRAD(0.00077 * Math.Sin(4.1406 + T * 2.6227));
                        DM_per = DML_per;

                        DL_per = 0.00313 * Math.Cos(2 * MAS - 2 * MAP[2] - 2.587);
                        DL_per += 0.00198 * Math.Cos(3 * MAS - 3 * MAP[2] + 0.044768);
                        DL_per += 0.00136 * Math.Cos(MAS - MAP[2] - 2.0788);
                        DL_per += 0.00096 * Math.Cos(3 * MAS - 2 * MAP[2] - 2.3721);
                        DL_per += 0.00082 * Math.Cos(MAP[4] - MAP[2] - 3.6318);

                        DR_per = 0.000022501 * Math.Cos(2 * MAS - 2 * MAP[2] - 1.01592);
                        DR_per += 0.000019045 * Math.Cos(3 * MAS - 3 * MAP[2] + 1.61577);
                        DR_per += 0.000006887 * Math.Cos(MAP[4] - MAP[2] - 2.06106);
                        DR_per += 0.000005172 * Math.Cos(MAS - MAP[2] - 0.508065);
                        DR_per += 0.00000362 * Math.Cos(5 * MAS - 4 * MAP[2] - 1.81877);
                        DR_per += 0.000003283 * Math.Cos(4 * MAS - 4 * MAP[2] + 1.10851);
                        DR_per += 0.000003074 * Math.Cos(2 * MAP[4] - 2 * MAP[2] - 0.962846);
                        break;
                    }
                    case 5:
                    {
                        double T = dJDFx / 36525.0;
                        double J1 = T / 5 + 0.1;
                        double J2 = FNUNW(4.14473 + 52.9691 * T);
                        double J3 = FNUNW(4.641118 + 21.32991 * T);
                        double J4 = FNUNW(4.250177 + 7.478172 * T);
                        double J5 = 5 * J3 - 2 * J2;
                        double J6 = 2 * J2 - 6 * J3 + 3 * J4;
                        double J7 = J3 - J2;

                        double SJ3 = Math.Sin(J3), CJ3 = Math.Cos(J3), S2J3 = Math.Sin(2 * J3), C2J3 = Math.Cos(2 * J3);
                        double SJ5 = Math.Sin(J5), CJ5 = Math.Cos(J5), S2J5 = Math.Sin(2 * J5);
                        double SJ6 = Math.Sin(J6), SJ7 = Math.Sin(J7), CJ7 = Math.Cos(J7);
                        double S2J7 = Math.Sin(2 * J7), C2J7 = Math.Cos(2 * J7);
                        double S3J7 = Math.Sin(3 * J7), C3J7 = Math.Cos(3 * J7);
                        double S4J7 = Math.Sin(4 * J7), C4J7 = Math.Cos(4 * J7), C5J7 = Math.Cos(5 * J7);

                        double PLAN = ((0.00000000074 * T - 0.000000728) * T - 0.0003455) * T + 0.05589232;

                        double S3J3 = Math.Sin(3 * J3), C3J3 = Math.Cos(3 * J3);
                        double S4J3 = Math.Sin(4 * J3), C4J3 = Math.Cos(4 * J3);
                        double C2J5 = Math.Cos(2 * J5), S5J7 = Math.Sin(5 * J7);
                        double J8 = J4 - J3;
                        double S2J8 = Math.Sin(2 * J8), C2J8 = Math.Cos(2 * J8);
                        double S3J8 = Math.Sin(3 * J8), C3J8 = Math.Cos(3 * J8);

                        DML_per = 0.007581 * S2J5 - 0.007986 * SJ6;
                        DML_per += -0.148811 * SJ7 - 0.040786 * S2J7;
                        DML_per -= (0.814181 - (0.01815 - 0.016714 * J1) * J1) * SJ5;
                        DML_per += -(0.010497 - (0.160906 - 0.0041 * J1) * J1) * CJ5 - 0.015208 * S3J7 - 0.006339 * S4J7;
                        DML_per += -0.006244 * SJ3 - 0.0165 * S2J7 * SJ3;
                        DML_per += (0.008931 + 0.002728 * J1) * SJ7 * SJ3;
                        DML_per -= 0.005775 * S3J7 * SJ3;
                        DML_per += (0.081344 + 0.003206 * J1) * CJ7 * SJ3;
                        DML_per += 0.015019 * C2J7 * SJ3;
                        DML_per += (0.085581 + 0.002494 * J1) * SJ7 * CJ3;
                        DML_per += 0.014394 * C2J7 * CJ3;
                        DML_per += (0.025328 - 0.003117 * J1) * CJ7 * CJ3;
                        DML_per += 0.006319 * C3J7 * CJ3 + 0.006369 * SJ7 * S2J3;
                        DML_per += 0.009156 * S2J7 * S2J3 + 0.007525 * S3J8 * S2J3;
                        DML_per += -0.005236 * CJ7 * C2J3 - 0.007736 * C2J7 * C2J3;
                        DML_per -= 0.007528 * C3J8 * C2J3;
                        DML_per = FNRAD(DML_per);

                        DS_per = (-7927 + (2548 + 91 * J1) * J1) * SJ5;
                        DS_per += (13381 + (1226 - 253 * J1) * J1) * CJ5;
                        DS_per += (248 - 121 * J1) * S2J5;
                        DS_per += -(305 + 91 * J1) * C2J5 + 412 * S2J7;
                        DS_per += 12415 * SJ3 + (390 - 617 * J1) * SJ7 * SJ3;
                        DS_per += (165 - 204 * J1) * S2J7 * SJ3;
                        DS_per += 26599 * CJ7 * SJ3 - 4687 * C2J7 * SJ3;
                        DS_per += -1870 * C3J7 * SJ3 - 821 * C4J7 * SJ3;
                        DS_per += -377 * C5J7 * SJ3 + 497 * C2J8 * SJ3;
                        DS_per += (163 - 611 * J1) * CJ3 - 12696 * SJ7 * CJ3;
                        DS_per += -4200 * S2J7 * CJ3 - 1503 * S3J7 * CJ3;
                        DS_per += -619 * S4J7 * CJ3 - 268 * S5J7 * CJ3;
                        DS_per -= (282 + 1306 * J1) * CJ7 * CJ3;
                        DS_per += (-86 + 230 * J1) * C2J7 * CJ3;
                        DS_per += 461 * S2J8 + CJ3 - 350 * S2J3;
                        DS_per += (2211 - 286 * J1) * SJ7 * S2J3;
                        DS_per += -2208 * S2J7 * S2J3 - 568 * S3J7 * S2J3;
                        DS_per += -346 * S4J7 * S2J3 - (2780 + 222 * J1) * CJ7 * S2J3;
                        DS_per += (2022 + 263 * J1) * C2J7 * S2J3 + 248 * C3J7 * S2J3;
                        DS_per += 242 * S3J8 * S2J3 + 467 * C3J8 * S2J3 - 490 * C2J3;
                        DS_per -= (2842 - 279 * J1) * SJ7 * C2J3;
                        DS_per += (128 + 226 * J1) * S2J7 * C2J3 + 224 * S3J7 * C2J3;
                        DS_per += (-1594 + 282 * J1) * CJ7 * C2J3;
                        DS_per += (2162 - 207 * J1) * C2J7 * C2J3;
                        DS_per += 561 * C3J7 * C2J3 + 343 * C4J7 * C2J3;
                        DS_per += 469 * S3J8 * C2J3 - 242 * C3J8 * C2J3;
                        DS_per += -205 * SJ7 * S3J3 + 262 * S3J7 * S3J3 + 208 * CJ7 * C3J3;
                        DS_per += -271 * C3J7 * C3J3 - 382 * C3J7 * S4J3 - 376 * S3J7 * C4J3;
                        DS_per *= 0.0000001;

                        DA_per = 572 * SJ5 - 1590 * S2J7 * CJ3 + 2933 * CJ5;
                        DA_per += -647 * S3J7 * CJ3 + 33629 * CJ7 - 344 * S4J7 * CJ3;
                        DA_per += -3081 * C2J7 + 2885 * CJ7 * CJ3 - 1423 * C3J7;
                        DA_per += (2172 + 102 * J1) * C2J7 * CJ3 - 671 * C4J7;
                        DA_per += 296 * C3J7 * CJ3 - 320 * C5J7 - 267 * S2J7 * S2J3;
                        DA_per += 1098 * SJ3 - 778 * CJ7 * S2J3 - 2812 * SJ7 * SJ3;
                        DA_per += 495 * C2J7 * S2J3 + 688 * S2J7 * SJ3;
                        DA_per += 250 * C3J7 * S2J3 - 393 * S3J7 * SJ3;
                        DA_per += -856 * SJ7 * C2J3 - 228 * S4J7 * SJ3 + 441 * S2J7 * C2J3;
                        DA_per += 2138 * CJ7 * SJ3 + 296 * C2J7 * C2J3 - 999 * C2J7 * SJ3;
                        DA_per += 211 * C3J7 * C2J3 - 642 * C3J7 * SJ3 - 427 * SJ7 * S3J3;
                        DA_per += -325 * C4J7 * SJ3 + 398 * S3J7 * S3J3 - 890 * CJ3;
                        DA_per += 344 * CJ7 * C3J3 + 2206 * SJ7 * CJ3 - 427 * C3J7 * C3J3;
                        DA_per *= 0.000001;

                        DP_per = (0.07710801 + (0.007186 - 0.001533 * J1) * J1);
                        DP_per = DP_per * SJ5 - 0.007075 * SJ7;
                        DP_per += (0.045803 - (0.014766 + 0.000536 * J1) * J1);
                        DP_per = DP_per * CJ5 - 0.072586 * CJ3;
                        DP_per += -0.075825 * SJ7 * SJ3 - 0.024839 * S2J7 * SJ3;
                        DP_per += -0.008631 * S3J7 * SJ3 - 0.150383 * CJ7 * CJ3;
                        DP_per += 0.026897 * C2J7 * CJ3 + 0.010053 * C3J7 * CJ3;
                        DP_per -= (0.013597 + 0.001719 * J1) * SJ7 * S2J3;
                        DP_per += 0.011981 * S2J7 * C2J3;
                        DP_per -= (0.007742 - 0.001517 * J1) * CJ7 * S2J3;
                        DP_per += (0.013586 - 0.001375 * J1) * C2J7 * C2J3;
                        DP_per -= (0.013667 - 0.001239 * J1) * SJ7 * C2J3;
                        DP_per += (0.014861 + 0.001136 * J1) * CJ7 * C2J3;
                        DP_per -= (0.013064 + 0.001628 * J1) * C2J7 * C2J3;

                        DM_per = DML_per - FNRAD(DP_per) / PLAN;
                        DHL_per = 0.000747 * CJ7 * SJ3 + 0.001069 * CJ7 * CJ3;
                        DHL_per += 0.002108 * S2J7 * S2J3 + 0.001261 * C2J7 * S2J3;
                        DHL_per += 0.001236 * S2J7 * C2J3 - 0.002075 * C2J7 * C2J3;
                        DHL_per = FNRAD(DHL_per);
                        _ = DHL_per;
                        break;
                    }
                }

                M_d += DM_per * dRCN;
                p_d += (DML_per - DM_per) * dRCN;
                k_d += DS_per;
                q_d += DA_per;
                double O_d = 0;

                for (int y = 1; y <= 6; y++)
                    O_d = M_d + k_d * FNSN(O_d) * dRCN;

                double V_d = 2 * FNAT(Math.Sqrt((1 + k_d) / (1 - k_d)) * FNTN(O_d / 2)) + p_d;
                double U_d = FNAT(FNTN(V_d) * FNCS(l_d)) + DL_per;
                U_d = FNFR(U_d / 360 + 100) * 360;
                double YY_d = Math.Abs(FNFR((U_d - V_d) / 360) - 0.5);
                if (YY_d <= 0.25) U_d += 180;

                U_d += n_d;
                double WW_d = q_d * (1 - k_d * FNCS(O_d));
                double W_d = q_d * (1 - k_d * FNCS(O_d)) * FNCS(FNASN(FNSN(l_d) * FNSN(V_d) + DHL * dRCN)) + dR;
                X_d = H_d + FNAT(FNSN(U_d - H_d) * W_d / (J_d + W_d * FNCS(U_d - H_d)));
                X_d = FNR(X_d, 360);

                double TS_d = FNCS(U_d - H_d) + (WW_d * J_d + (WW_d + J_d) * Math.Sqrt(WW_d * J_d) * W_d / WW_d)
                            / (WW_d * WW_d + J_d * J_d + WW_d * J_d);
                YY_d = Math.Abs(FNFR((X_d - U_d) / 360) - 0.5);
                if (YY_d <= 0.25) X_d += 180;

                if (W_d < J_d)
                {
                    YY_d = Math.Abs(FNFR((X_d - H_d) / 360) - 0.5);
                    if (YY_d <= 0.25) X_d += 180;
                    YY_d = FNCS(X_d - H_d);
                    if (YY_d <= 0) X_d += 180;
                }

                if (TS_d > 0)
                {
                    ctx.dPlt[panchgrahi + 3] = FNR(FNQ(X_d), 12);
                    ctx.iVM[panchgrahi + 3] = 0;
                    ctx.sVakMar[panchgrahi + 3] = "Margi";
                }
                else
                {
                    ctx.dPlt[panchgrahi + 3] = FNR(FNQ(X_d), 12);
                    ctx.iVM[panchgrahi + 3] = 1;
                    ctx.sVakMar[panchgrahi + 3] = "Vakri";
                }

                ctx.dPlt[panchgrahi + 3] = FNR(X_d, 360);
                ctx.dLTP[panchgrahi + 3] = FNAT(FNSN(U_d - n_d) * FNTN(l_d) * FNSN(X_d - H_d) / FNSN(U_d - H_d));
            }

            ctx.dAyanamsa -= dNutationAyan / 3600;

            ctx.dPlt[9] = dRahuMean;
            ctx.dPlt[10] = FNR(ctx.dPlt[9] + 180, 360);

            ctx.dRahuTrue = 1.63 * FNSN(2 * (Y_d - dRahuMean)) - 0.15 * FNSN(MM_d) + dRahuMean;
            ctx.dRahuTrue = FNR(ctx.dRahuTrue - ctx.dAyanamsa, 360);
            ctx.dNutationObliquity = 9.203 * FNCS(ctx.dRahuTrue);

            ctx.dLTP[3] = FNAT(FNTN(5.15) * FNSN(ctx.dPlt[3] - ctx.dPlt[9]));

            for (int z = 2; z <= 8; z++)
                ctx.dDCL[z] = FNASN(0.398 * FNSN(ctx.dPlt[z]) * FNCS(ctx.dLTP[z]) + 0.9174 * FNSN(ctx.dLTP[z]));

            for (int z = 2; z <= 10; z++)
            {
                ctx.dPlt[z] = FNR(ctx.dPlt[z] - ctx.dAyanamsa, 360);
                ctx.dPltS[z] = FNQ(ctx.dPlt[z] + 0.0000005);
            }

            ctx.Txt = ",";
            ctx.sTxt = ",";
            dAry[1] = ctx.dAyanamsa;
            for (int z = 2; z <= 10; z++)
            {
                if (VbCompat.VbInt(ctx.dPlt[z]) >= 360) ctx.dPlt[z] -= 360;
                dAry[z] = ctx.dPlt[z];
                if (z >= 4 && z <= 8) dAry[z + 7] = ctx.iVM[z];
                dAry[z + 16] = ctx.dLTP[z];
                dAry[z + 26] = ctx.dDCL[z];
            }
            dAry[36] = ctx.dRahuTrue;
            return dAry;
        }

        // -----------------------------------------------------------------
        // Panchang & Hora Sangya
        // -----------------------------------------------------------------

        public static string FnPanchang(
            AstroContext ctx, double dJDFx, double dTime, double dLong, double dLatt, double dTimeZone, string sSummerTime)
        {
            double[] dGati = new double[11];
            double[] dPlt2 = new double[4], dPlt1 = new double[4];

            ctx.iVaarAnkHindu = VaarAnkHindu(ctx, dJDFx, dTime, dLong, dLatt, dTimeZone, sSummerTime);

            double dSunNrn = ctx.dPlt[2];
            double dMonNrn = ctx.dPlt[3];

            ctx.bCalcSunMonOnly = true;
            PlanetsLongLattDeclRet(ctx, dJDFx);
            dPlt2[2] = ctx.dPlt[2];
            dPlt2[3] = ctx.dPlt[3];

            PlanetsLongLattDeclRet(ctx, dJDFx + 1);
            dPlt1[2] = ctx.dPlt[2];
            dPlt1[3] = ctx.dPlt[3];
            ctx.bCalcSunMonOnly = false;

            for (int z = 2; z <= 3; z++)
            {
                dGati[z] = dPlt1[z] - dPlt2[z];
                if (dGati[z] > 30) dPlt1[z] += 360;
                if (dGati[z] < -30) ctx.dPlt[z] += 360;
                if ((dPlt2[z] - dPlt1[z]) > 30) dPlt1[z] += 360;
                dGati[z] = FNR(Math.Abs(dPlt2[z] - dPlt1[z]) * 60, 360);
                if (z == 3) dGati[z] = Math.Abs(dPlt2[z] - dPlt1[z]) * 60;
            }

            ctx.dPlt[2] = dSunNrn;
            ctx.dPlt[3] = dMonNrn;

            dSunNrn = dPlt2[2];
            dMonNrn = dPlt2[3];

            // Tithi
            double dGatyantarKala = dGati[3] - dGati[2];
            double dTit = FNR(dMonNrn - dSunNrn, 360) * 60 / 720;
            int iTitCurNum = VbCompat.VbCInt(FNTGR(dTit) + 1);
            double dTitBukKla = FNFR(dTit) * 720 * 60;
            double dTitKulGP = 720 / dGatyantarKala * 60;
            double dTitBukGP = dTitBukKla / dGatyantarKala;
            double dTitBogGP = dTitKulGP - dTitBukGP;

            string sTitNam = VbCompat.Choose(iTitCurNum,
                "PRATIPADA", "DVITIYA", "TRITIYA", "CHATURTHI", "PANCHAMI",
                "SASTHI", "SAPTAMI", "ASTAMI", "NAVAMI", "DASAMI", "EKADASI", "DVADASI", "TRAYODASI",
                "CHATURDASI", "PURNIMA", "PRATIPADA", "DVITIYA", "TRITIYA", "CHATURTHI", "PANCHAMI",
                "SASTHI", "SAPTAMI", "ASTAMI", "NAVAMI", "DASAMI", "EKADASI", "DVADASI", "TRAYODASI",
                "CHATURDASI", "AMAVASYA");

            int iTitNum = (iTitCurNum - 1) % 15 + 1;
            int iPksNum = VbCompat.VbCInt(FNTGR(iTitCurNum / 15.0) + 1);
            if (iPksNum == 3) iPksNum = 2;
            string sPakshName = VbCompat.Choose(iPksNum, "SHUKLA", "KRISHAN");

            // Karan
            int iKrnNum = VbCompat.VbCInt(FNTGR(dTit * 2) + 1);
            string sKrnNam = VbCompat.Choose(iKrnNum,
                "KINTUGHAN",
                "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI",
                "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI",
                "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI",
                "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI",
                "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI",
                "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI",
                "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI",
                "BAVA", "BALAVA", "KAULAVA", "TAITALA", "GARA", "VANIJ", "VISHTI",
                "SHAKUNI", "CHATUSPAD", "NAG");

            double dKrnBukGP = dTitBukGP > dTitKulGP / 2 ? dTitBukGP - dTitKulGP / 2 : dTitBukGP;
            double dKrnKulGP = dTitKulGP / 2;
            double dKrnBogGP = dKrnKulGP - dKrnBukGP;

            // Rashi
            ctx.dX = FNQ(dMonNrn);
            int iRsiNum = VbCompat.VbCInt(FNTGR(ctx.dX) + 1);
            string sRashiName = VbCompat.Choose(iRsiNum,
                "Mesha", "Vrisha", "Mithuna", "Kark", "Simha",
                "Kanya", "Tula", "Vrischik", "Dhan", "Makar", "Kumbha", "Meen");

            // Nakshatra
            double dNak = 60 * dMonNrn / 800;
            int iNakNum = VbCompat.VbCInt(FNTGR(dNak) + 1);
            double dNakBukKla = FNFR(dNak) * 48000.0;
            double dNakBogKla = 48000.0 - dNakBukKla;
            int iNakCharan = VbCompat.VbCInt(FNTGR(dNakBukKla / 12000) + 1);

            dNak = dMonNrn * 60 / 800;
            ctx.dX = FNFR(dNak) * 800;
            double dNakBukGP = ctx.dX * 60 / dGati[3];
            double dNakBogGP = (800 - ctx.dX) * 60 / dGati[3];

            string sNakNam = VbCompat.Choose(iNakNum,
                "ASHWINI", "BHARANI", "KRITIKA",
                "ROHINI", "MRIGSHIRA", "ARDRA", "PUNARVASU", "PUSHYA", "ASHLESHA",
                "MAGHA", "P.PHALGUNI", "U.PHALGUNI", "HASTA", "CHITRA", "SWATI", "VISAKHA",
                "ANURADHA", "JYESTHA", "MOOLA", "P.SHADA", "U.SHADA", "SHARAWAN",
                "DHANISTHA", "SHATBHISHA", "P.BHADRAPAD", "U.BHADRAPAD", "REVATI");

            // Yoga
            double dGatiYog = (dGati[2] + dGati[3]) * 60;
            double dYog = FNR(dMonNrn + dSunNrn, 360) * 60 / 800;
            int iYogNum = VbCompat.VbCInt(FNTGR(dYog) + 1);
            double dYogBukKla = FNFR(dYog) * 800;
            double dYogBogGP = (800 - dYogBukKla) * 60 / (dGatiYog / 60);
            double dYogBukGP = dYogBukKla * 60 / (dGatiYog / 60);

            string sYogNam = VbCompat.Choose(iYogNum,
                "VISKAMBHA", "PREETI", "AYUSMAN", "SAUBHAGYA", "SHOBHANA",
                "ATIGANDA", "SUKARMA", "DHRITI", "SHOOLA", "GANDA", "VRIDHI", "DHRUVA", "VYAGHATA",
                "HARSHANA", "VAJRA", "SIDDHI", "VYATIPAT", "VARIYAN", "PARIGHA", "SHIVA", "SIDDHA",
                "SADHYA", "SHUBHA", "SHUKLA", "BRAHMA", "INDRA", "VAIDHRITI");

            // Saur Maas
            int iSaurMonthNum = VbCompat.VbCInt(FNTGR(FNQ(dSunNrn)) + 1);
            ctx.sSaurMonthName = VbCompat.Choose(iSaurMonthNum,
                "VAISAKHA", "JYAISTHA", "ASADHA", "SRAVANA", "BHADRAPAD", "ASVINA",
                "KARTIKA", "MARGSHIRSA", "PAUSA", "MAGHA", "PHALGUNA", "CHAITRA");

            double dSunSyn = FNR(dSunNrn + ctx.dAyanamsa, 360);
            int iSunSynNum = VbCompat.VbCInt(FNTGR(dSunSyn / 30) + 1);

            ctx.sX = JD2DT(ctx, dJDFx);
            int iEngYear = VbCompat.VbCInt(VbCompat.Right(ctx.sX, 4));
            int iVikramSamvat = iSaurMonthNum < 10 ? iEngYear + 57 : iEngYear + 56;
            int iEngMonthNum = ctx.dtBirth.Month;
            if (iSaurMonthNum == 9 && iEngMonthNum == 1) iVikramSamvat--;

            int iSakaSamvat = iSunSynNum < 11 ? iEngYear - 78 : iEngYear - 79;
            if (iSunSynNum == 10 && iEngMonthNum == 1) iSakaSamvat--;

            string sGolaName = (iSunSynNum > 0 && iSunSynNum < 7) ? "UTTAR" : "DAKSHIN";
            string sAyanNam = (iSunSynNum > 3 && iSunSynNum < 10) ? "DAKSHIN" : "UTTAR";

            string sRituName = string.Empty;
            if (iSunSynNum == 12 || iSunSynNum == 1) sRituName = "VASANT";
            else if (iSunSynNum == 2 || iSunSynNum == 3) sRituName = "GRISHAM";
            else if (iSunSynNum == 4 || iSunSynNum == 5) sRituName = "VARSHA";
            else if (iSunSynNum == 6 || iSunSynNum == 7) sRituName = "SHARAD";
            else if (iSunSynNum == 8 || iSunSynNum == 9) sRituName = "HEMANT";
            else if (iSunSynNum == 10 || iSunSynNum == 11) sRituName = "SHISHIR";

            ctx.dX = (225.28676 + 3034.692024 * dJDFx / 36525.0) / 30 + 39;
            ctx.dY = FNTGR(FNR(ctx.dX, 60));
            if (ctx.dY == 0) ctx.dY = 60;
            ctx.iPrabhavadiSamvatsarNum = VbCompat.VbCInt(FNTGR(ctx.dY));
            ctx.sPrabhavadiSamvatsarNam = VbCompat.Choose(ctx.iPrabhavadiSamvatsarNum,
                "PRABHAVA", "VIBHAVA", "SUKLA", "PRAMODA", "PRAJAPATI", "ANGIRAS", "SRIMUKHA", "BHAVA",
                "YUVAN", "DHATRI", "ISVARA", "BAHUDHANYA", "PRAMATHIN", "VIKRAMA", "VRISHA",
                "CHITRABHANU", "SUBHANU", "TARANA", "PARTHIVA", "VYAYA", "SARVAJIT",
                "SARVADHARIN", "VIRODHIN", "VIKRITA", "KHARA", "NANDANA", "VIJAYA", "JAYA",
                "MANMATHA", "DURMUKHA", "HEMALAMBA", "VILAMBA", "VIKARIN", "SARVARI", "PLAVA",
                "SUBHAKRIT", "SOBHANA", "KRODHIN", "VISVAVASU", "PARABHAVA", "PLAVANGA",
                "KEELAKA", "SAUMYA", "SADHARANA", "VIRODHAKRIT", "PARIDHAVIN", "PRAMADIN", "ANANDA",
                "RAKSHASA", "ANALA", "PINGALA", "KALAYUKTA", "SIDHHARTHIN", "RAUDRA", "DURMATI",
                "DUNDUBHI", "RUDIRODGARI", "RAKTAKSHA", "KRODHANA", "KSHAYA");

            var sData = new string[41];
            sData[0] = sTitNam; sData[1] = VbCompat.VbCStr(iTitNum); sData[2] = VbCompat.VbCStr(dTitBukGP); sData[3] = VbCompat.VbCStr(dTitBogGP);
            sData[4] = sKrnNam; sData[5] = VbCompat.VbCStr(iKrnNum); sData[6] = VbCompat.VbCStr(dKrnBukGP); sData[7] = VbCompat.VbCStr(dKrnBogGP);
            sData[8] = sYogNam; sData[9] = VbCompat.VbCStr(iYogNum); sData[10] = VbCompat.VbCStr(dYogBukGP); sData[11] = VbCompat.VbCStr(dYogBogGP);
            sData[12] = sNakNam; sData[13] = VbCompat.VbCStr(iNakNum); sData[14] = VbCompat.VbCStr(dNakBukGP); sData[15] = VbCompat.VbCStr(dNakBogGP);
            sData[16] = VbCompat.VbCStr(dNakBukKla); sData[17] = VbCompat.VbCStr(dNakBogKla); sData[18] = VbCompat.VbCStr(iNakCharan); sData[19] = VbCompat.VbCStr(ctx.iVaarAnkHindu);
            sData[20] = VbCompat.VbCStr(ctx.dSunRiseTime); sData[21] = VbCompat.VbCStr(ctx.dSunSetTime); sData[22] = VbCompat.VbCStr(ctx.dJDFsr); sData[23] = VbCompat.VbCStr(ctx.dJDFss);
            sData[24] = sPakshName; sData[25] = sRashiName;
            sData[26] = VbCompat.VbCStr(dTit); sData[27] = VbCompat.VbCStr(dNak); sData[28] = VbCompat.VbCStr(dYog);
            sData[29] = VbCompat.VbCStr(iSaurMonthNum);
            sData[30] = VbCompat.VbCStr(iSunSynNum);
            sData[31] = ctx.sSaurMonthName;
            sData[32] = sGolaName;
            sData[33] = sAyanNam;
            sData[34] = sRituName;
            sData[35] = VbCompat.VbCStr(ctx.iPrabhavadiSamvatsarNum);
            sData[36] = ctx.sPrabhavadiSamvatsarNam;
            sData[37] = VbCompat.VbCStr(iVikramSamvat);
            sData[38] = VbCompat.VbCStr(iSakaSamvat);
            ctx.sData = sData;

            return sTitNam + "," + sData[1] + "," + sData[2] + "," + sData[3] + "," +
                   sKrnNam + "," + sData[5] + "," + sData[6] + "," + sData[7] + "," +
                   sYogNam + "," + sData[9] + "," + sData[10] + "," + sData[11] + "," +
                   sNakNam + "," + sData[13] + "," + sData[14] + "," + sData[15] + "," +
                   sData[16] + "," + sData[17] + "," + sData[18] + "," + sData[19] + "," +
                   sData[20] + "," + sData[21] + "," + sData[22] + "," + sData[23] + "," +
                   sPakshName + "," + sRashiName + "," + sData[26] + "," + sData[27] + "," + sData[28] + "," +
                   sData[29] + "," + ctx.sSaurMonthName + "," + sGolaName + "," + sAyanNam + "," + sRituName + "," +
                   sData[35] + "," + ctx.sPrabhavadiSamvatsarNam + "," + sData[37] + "," + sData[38];
        }

        public static string Hora_Sangya(AstroContext ctx, double dMonNrn)
        {
            ctx.Txt = Cal_Nak_N_Charan(ctx, dMonNrn);
            int iNakNum = ctx.iAry[0];
            int iNakCharan = ctx.iAry[1];
            int iNak108Num = (iNakNum - 1) * 4 + iNakCharan;
            int iRsiNum = VbCompat.VbCInt(FNTGR(FNQ(dMonNrn)) + 1);

            string sNakNam = "", sYoni = "", sGana = "", sNadi = "", sYunja = "";
            switch (iNakNum)
            {
                case 1: sNakNam = "ASHWINI"; sYoni = "ASHAV"; sGana = "DEV"; sNadi = "ADI"; sYunja = "POORVA"; break;
                case 2: sNakNam = "BHARANI"; sYoni = "GAJ"; sGana = "NAR"; sNadi = "MADHYA"; sYunja = "POORVA"; break;
                case 3: sNakNam = "KRITIKA"; sYoni = "MESH"; sGana = "RAKSHAS"; sNadi = "ANTYA"; sYunja = "POORVA"; break;
                case 4: sNakNam = "ROHINI"; sYoni = "SARAP"; sGana = "NAR"; sNadi = "ANTYA"; sYunja = "POORVA"; break;
                case 5: sNakNam = "MRIGSHIRA"; sYoni = "SARAP"; sGana = "DEV"; sNadi = "MADHYA"; sYunja = "POORVA"; break;
                case 6: sNakNam = "ARDRA"; sYoni = "SHWAN"; sGana = "NAR"; sNadi = "ADI"; sYunja = "MADHYA"; break;
                case 7: sNakNam = "PUNARVASU"; sYoni = "MARJAR"; sGana = "DEV"; sNadi = "ADI"; sYunja = "MADHYA"; break;
                case 8: sNakNam = "PUSHYA"; sYoni = "MESH"; sGana = "DEV"; sNadi = "MADHYA"; sYunja = "MADHYA"; break;
                case 9: sNakNam = "ASHLESHA"; sYoni = "MARJAR"; sGana = "RAKSHAS"; sNadi = "ANTYA"; sYunja = "MADHYA"; break;
                case 10: sNakNam = "MAGHA"; sYoni = "MUSHAK"; sGana = "RAKSHAS"; sNadi = "ANTYA"; sYunja = "MADHYA"; break;
                case 11: sNakNam = "P.PHALGUNI"; sYoni = "MUSHAK"; sGana = "NAR"; sNadi = "MADHYA"; sYunja = "MADHYA"; break;
                case 12: sNakNam = "U.PHALGUNI"; sYoni = "GAU"; sGana = "DEV"; sNadi = "ADI"; sYunja = "MADHYA"; break;
                case 13: sNakNam = "HAST"; sYoni = "MAHIS"; sGana = "RAKSHAS"; sNadi = "ADI"; sYunja = "MADHYA"; break;
                case 14: sNakNam = "CHITRA"; sYoni = "VYAGHAR"; sGana = "DEV"; sNadi = "MADHYA"; sYunja = "MADHYA"; break;
                case 15: sNakNam = "SWATI"; sYoni = "MAHIS"; sGana = "RAKSHAS"; sNadi = "ANTYA"; sYunja = "MADHYA"; break;
                case 16: sNakNam = "VISHAKHA"; sYoni = "VYAGHAR"; sGana = "DEV"; sNadi = "ANTYA"; sYunja = "MADHYA"; break;
                case 17: sNakNam = "ANURADHA"; sYoni = "MRIG"; sGana = "RAKSHAS"; sNadi = "ANTYA"; sYunja = "ANTYA"; break;
                case 18: sNakNam = "JYESTHA"; sYoni = "MRIG"; sGana = "DEV"; sNadi = "ADI"; sYunja = "ANTYA"; break;
                case 19: sNakNam = "MOOLA"; sYoni = "SHWAN"; sGana = "RAKSHAS"; sNadi = "ADI"; sYunja = "ANTYA"; break;
                case 20: sNakNam = "P.SHADA"; sYoni = "VANAR"; sGana = "RAKSHAS"; sNadi = "MADHYA"; sYunja = "ANTYA"; break;
                case 21: sNakNam = "U.SHADA"; sYoni = "NAKUL"; sGana = "NAR"; sNadi = "ANTYA"; sYunja = "ANTYA"; break;
                case 22: sNakNam = "SHRAWAN"; sYoni = "VANAR"; sGana = "DEV"; sNadi = "ANTYA"; sYunja = "ANTYA"; break;
                case 23: sNakNam = "DHANISTHA"; sYoni = "SIMHA"; sGana = "RAKSHAS"; sNadi = "MADHYA"; sYunja = "ANTYA"; break;
                case 24: sNakNam = "SHATBHISHA"; sYoni = "ASHAV"; sGana = "RAKSHAS"; sNadi = "ADI"; sYunja = "ANTYA"; break;
                case 25: sNakNam = "P.BHADRAPAD"; sYoni = "SIMHA"; sGana = "NAR"; sNadi = "ADI"; sYunja = "ANTYA"; break;
                case 26: sNakNam = "U.BHADRAPAD"; sYoni = "GAU"; sGana = "NAR"; sNadi = "MADHYA"; sYunja = "ANTYA"; break;
                case 27: sNakNam = "REVATI"; sYoni = "GAJ"; sGana = "RAKSHAS"; sNadi = "ANTYA"; sYunja = "POORVA"; break;
            }

            string sRashiName = "", sRashiPati = "", sVrn = "", sVsy = "", sHnsk = "", sRashiNameFrom = "";
            string sGhatMas = "", sGhatTit = "", sGhatVar = "", sGhatNak = "", sGhatYog = "", sGhatKrn = "", sGhatPrhr = "", sGhatLgn = "";

            switch (iRsiNum)
            {
                case 1:
                    sRashiName = "MESHA"; sRashiPati = "MANGAL"; sVrn = "KSATRIYA"; sVsy = "CHATUSPAD"; sHnsk = "AGANI"; sRashiNameFrom = "L, A";
                    sGhatMas = "KARTIKA"; sGhatTit = "1,6,11"; sGhatVar = "RAVI"; sGhatNak = "MAGHA"; sGhatYog = "VISHKAMBHA"; sGhatKrn = "BAVA"; sGhatPrhr = "FIRST"; sGhatLgn = "MESHA";
                    break;
                case 2:
                    sRashiName = "VRISHABHA"; sRashiPati = "SUKRA"; sVrn = "VAISHYA"; sVsy = "CHATUSPAD"; sHnsk = "PRITHAVI"; sRashiNameFrom = "V,O,I,U";
                    sGhatMas = "MARGSIRSA"; sGhatTit = "5,10,15"; sGhatVar = "SANI"; sGhatNak = "HASTA"; sGhatYog = "SUKLA"; sGhatKrn = "SAKUNI"; sGhatPrhr = "FOURTH"; sGhatLgn = "MITHUNA";
                    break;
                case 3:
                    sRashiName = "MITHUNA"; sRashiPati = "BUDHA"; sVrn = "SOODRA"; sVsy = "DVIPADA"; sHnsk = "VAYU"; sRashiNameFrom = "K, HA";
                    sGhatMas = "ASAD"; sGhatTit = "2,7,12"; sGhatVar = "SOM"; sGhatNak = "SVATI"; sGhatYog = "PARIGHA"; sGhatKrn = "KAULVA"; sGhatPrhr = "THIRD"; sGhatLgn = "KANYA";
                    break;
                case 4:
                    sRashiName = "KARKA"; sRashiPati = "CHANDRA"; sVrn = "VIPRA"; sVsy = "JALACHARA"; sHnsk = "JALA"; sRashiNameFrom = "D,HI,HE";
                    sGhatMas = "PAUSA"; sGhatTit = "2,7,12"; sGhatVar = "BUDHA"; sGhatNak = "ANURADHA"; sGhatYog = "VYAGHAT"; sGhatKrn = "NAAG"; sGhatPrhr = "FIRST"; sGhatLgn = "MAKAR";
                    break;
                case 5:
                    sRashiName = "SIMHA"; sRashiPati = "SURYA"; sVrn = "KSHATRIYA"; sVsy = "CHATUSPAD"; sHnsk = "AGANI"; sRashiNameFrom = "M, T";
                    sGhatMas = "JYESTHA"; sGhatTit = "3,8,13"; sGhatVar = "SANI"; sGhatNak = "MULA"; sGhatYog = "DHARITI"; sGhatKrn = "BAVA"; sGhatPrhr = "FIRST"; sGhatLgn = "MESHA";
                    break;
                case 6:
                    sRashiName = "KANYA"; sRashiPati = "BUDHA"; sVrn = "VAISHYA"; sVsy = "DVIPADA"; sHnsk = "PRITHAVI"; sRashiNameFrom = "P, TE";
                    sGhatMas = "BHADRAPAD"; sGhatTit = "5,10,15"; sGhatVar = "SHANI"; sGhatNak = "SHRAWAN"; sGhatYog = "SUKLA"; sGhatKrn = "KAULAV"; sGhatPrhr = "FIRST"; sGhatLgn = "SIMHA";
                    break;
                case 7:
                    sRashiName = "TULA"; sRashiPati = "SUKRA"; sVrn = "SOODRA"; sVsy = "DVIPADA"; sHnsk = "VAYU"; sRashiNameFrom = "R, TTA";
                    sGhatMas = "MAGHA"; sGhatTit = "4,9,14"; sGhatVar = "GURU"; sGhatNak = "SATBHISA"; sGhatYog = "SUKLA"; sGhatKrn = "TAITILA"; sGhatPrhr = "FOURTH"; sGhatLgn = "MEENA";
                    break;
                case 8:
                    sRashiName = "VRISCHIKA"; sRashiPati = "MANGALA"; sVrn = "VIPRA"; sVsy = "KEETA"; sHnsk = "JALA"; sRashiNameFrom = "N, Y";
                    sGhatMas = "ASVINA"; sGhatTit = "1,6,11"; sGhatVar = "SUKRA"; sGhatNak = "REVATI"; sGhatYog = "VYATIPAT"; sGhatKrn = "GARA"; sGhatPrhr = "FIRST"; sGhatLgn = "MITHUNA";
                    break;
                case 9:
                    sRashiName = "DHANU"; sRashiPati = "GURU"; sVrn = "KSHATRIYA"; sVsy = "DVIPADA"; sHnsk = "AGANI"; sRashiNameFrom = "BH,DH,YO,F";
                    sGhatMas = "SRAVANA"; sGhatTit = "3,8,13"; sGhatVar = "SUKRA"; sGhatNak = "BHARANI"; sGhatYog = "VAJRA"; sGhatKrn = "TAITILA"; sGhatPrhr = "FIRST"; sGhatLgn = "SIMHA";
                    break;
                case 10:
                    sRashiName = "MAKAR"; sRashiPati = "SANI"; sVrn = "VAISHYA"; sVsy = "JALCHARA"; sHnsk = "PRITHAVI"; sRashiNameFrom = "J,GA,GI,,BHO";
                    sGhatMas = "VAISAKHA"; sGhatTit = "4,9,14"; sGhatVar = "MANGALA"; sGhatNak = "ROHINI"; sGhatYog = "VAIDHARITI"; sGhatKrn = "SAKUNI"; sGhatPrhr = "FOURTH"; sGhatLgn = "VRISCHIK";
                    break;
                case 11:
                    sRashiName = "KUMBHA"; sRashiPati = "SANI"; sVrn = "SOODRA"; sVsy = "MANAVA"; sHnsk = "VAYU"; sRashiNameFrom = "S,GU,GE,GO";
                    sGhatMas = "CHAITRA"; sGhatTit = "3,8,13"; sGhatVar = "GURU"; sGhatNak = "GURU"; sGhatYog = "GANDA"; sGhatKrn = "KINSTUGHAN"; sGhatPrhr = "THIRD"; sGhatLgn = "MESHA";
                    break;
                case 12:
                    sRashiName = "MEENA"; sRashiPati = "GURU"; sVrn = "VIPRA"; sVsy = "JALACHARA"; sHnsk = "JALA"; sRashiNameFrom = "CHA,CHI,D";
                    sGhatMas = "PHALGUNA"; sGhatTit = "5,10,15"; sGhatVar = "SUKRA"; sGhatNak = "ASHLESA"; sGhatYog = "VAJRA"; sGhatKrn = "CHATUSPAD"; sGhatPrhr = "FOURTH"; sGhatLgn = "SIMHA";
                    break;
            }

            string sNameLetter = VbCompat.Choose(iNak108Num,
                "CHU", "CHE", "CHO", "LA", "LEE", "LU", "LE", "LO", "AA", "EE", "OO", "AEY", "O", "VA", "VEE", "VU",
                "VEY", "VO", "KAA", "KEE", "KOO", "GHA", "ANJAY", "CHH", "KEY", "KO", "HAA",
                "HEE", "HOO", "HEY", "HO", "DAA", "DEE", "DOO", "DEY", "DO", "MAA", "MEE",
                "MOO", "MEY", "MO", "TAA", "TEE", "TOO", "TEY", "TO", "PAA", "PEE", "PU",
                "SHA", "ANA", "THH", "PEY", "PO", "RA", "REE", "ROO", "REY", "RO", "TA(TA)",
                "TEE(T)", "TOO", "TEY", "TO", "NAA", "NEE", "NU", "NEY", "NO", "YAA", "YEE",
                "YOO", "YEY", "YO", "BHA", "BHEE", "BHOO", "DHA", "FA", "DHH", "BHEY", "BHO",
                "JAA", "JEE", "KHEE", "KHOO", "KHEY", "KHOY", "GAA", "GEE", "GOO", "GEY",
                "GO", "SAA", "SEE", "SOO", "SEY", "SO", "DAA(DA)", "DEE(D)", "DOO", "THA",
                "JHAA", "ANJA", "DEY(D)", "DO(D)", "CHAA", "CHEE");

            ctx.sVrgNam = VbCompat.Choose(iNak108Num,
                "SIMHA", "SIMHA", "SIMHA", "MRIG", "MRIG", "MRIG", "MRIG", "MRIG",
                "GARUDA", "GARUDA", "GARUDA", "GARUDA", "GARUDA", "MRIG", "MRIG", "MRIG", "MRIG", "MRIG", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "SIMHA", "MARJAR", "MARJAR", "MENDHA", "MENDHA", "MENDHA", "MENDHA", "MENDHA", "SWAN", "SWAN", "SWAN", "SWAN", "SWAN",
                "MUSAK", "MUSAK", "MUSAK", "MUSAK", "MUSAK", "SWAN", "SWAN", "SWAN", "SWAN", "SWAN", "MUSAK", "MUSAK", "MUSAK", "MENDHA", "SWAN", "SWAN", "MUSAK", "MUSAK", "MRIG", "MRIG", "MRIG", "MRIG", "MRIG", "SARPA", "SARPA", "SARPA", "SARPA", "SARPA", "SARPA", "SARPA", "SARPA", "SARPA", "SARPA", "MRIG", "MRIG", "MRIG",
                "MRIG", "MRIG", "MUSAK", "MUSAK", "MUSAK", "SARPA", "MUSAK", "SWAN", "MUSAK", "MUSAK", "SIMHA", "SIMHA", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "MARJAR", "MENDHA", "MENDHA", "MENDHA", "MENDHA", "MENDHA", "SARPA", "SARPA", "SARPA", "SARPA", "SIMHA", "SIMHA", "SARPA", "SARPA", "SIMHA", "SIMHA");

            ctx.sAry[0] = sNakNam; ctx.sAry[1] = sYoni; ctx.sAry[2] = sGana; ctx.sAry[3] = sNadi;
            ctx.sAry[4] = sYunja; ctx.sAry[5] = sRashiName; ctx.sAry[6] = sRashiPati; ctx.sAry[7] = sVrn;
            ctx.sAry[8] = sVsy; ctx.sAry[9] = sHnsk; ctx.sAry[10] = sRashiNameFrom; ctx.sAry[11] = sNameLetter;
            ctx.sAry[12] = ctx.sVrgNam; ctx.sAry[13] = sGhatMas; ctx.sAry[14] = sGhatTit; ctx.sAry[15] = sGhatVar;
            ctx.sAry[16] = sGhatNak; ctx.sAry[17] = sGhatYog; ctx.sAry[18] = sGhatKrn; ctx.sAry[19] = sGhatPrhr;
            ctx.sAry[20] = sGhatLgn;

            return sNakNam + "," + sYoni + "," + sGana + "," + sNadi + "," +
                   sYunja + "," + sRashiName + "," + sRashiPati + "," + sVrn + "," +
                   sVsy + "," + sHnsk + "," + sRashiNameFrom + "," + sNameLetter + "," +
                   ctx.sVrgNam + "," + sGhatMas + "," + sGhatTit + "," + sGhatVar + "," +
                   sGhatNak + "," + sGhatYog + "," + sGhatKrn + "," + sGhatPrhr + "," +
                   sGhatLgn;
        }

        public static string Uchadi_Avasthas(AstroContext ctx)
        {
            var iUch = new int[11];
            var iNeech = new int[11];
            var iMitra = new int[11];
            var iMitra1 = new int[11];
            var iMitra2 = new int[11];
            var iMitra3 = new int[11];
            var iMitra4 = new int[11];
            var iSatru = new int[11];
            var iSatru1 = new int[11];
            var iSatru2 = new int[11];
            var iSatru3 = new int[11];
            var iSwa = new int[11];
            var iSwa1 = new int[11];

            iUch[2] = 1; iUch[3] = 2; iUch[4] = 10; iUch[5] = 6; iUch[6] = 4; iUch[7] = 12; iUch[8] = 7;
            iNeech[2] = 7; iNeech[3] = 8; iNeech[4] = 4; iNeech[5] = 12; iNeech[6] = 10; iNeech[7] = 6; iNeech[8] = 1;

            iSwa[2] = 5; iSwa[3] = 4; iSwa[4] = 1; iSwa1[4] = 8; iSwa[5] = 3; iSwa1[5] = 6; iSwa[6] = 9;
            iSwa1[6] = 12; iSwa[7] = 2; iSwa1[7] = 7; iSwa[8] = 10; iSwa1[8] = 11;

            iMitra[2] = 1; iMitra1[2] = 4; iMitra2[2] = 8; iMitra3[2] = 9; iMitra4[2] = 12;
            iMitra[3] = 3; iMitra1[3] = 5; iMitra2[3] = 6;
            iMitra[4] = 4; iMitra1[4] = 5; iMitra2[4] = 9; iMitra3[4] = 12;
            iMitra[5] = 2; iMitra1[5] = 5; iMitra2[5] = 7;
            iMitra[6] = 1; iMitra1[6] = 4; iMitra2[6] = 5; iMitra3[6] = 8;
            iMitra[7] = 3; iMitra1[7] = 6; iMitra2[7] = 10; iMitra3[7] = 11;
            iMitra[8] = 2; iMitra1[8] = 3; iMitra2[8] = 6; iMitra3[8] = 7;

            iSatru[2] = 2; iSatru1[2] = 7; iSatru2[2] = 10; iSatru3[2] = 11;
            iSatru[4] = 3; iSatru1[4] = 6;
            iSatru[5] = 4;
            iSatru[6] = 2; iSatru1[6] = 3; iSatru2[6] = 6; iSatru3[6] = 7;
            iSatru[7] = 4; iSatru1[7] = 5;
            iSatru[8] = 1; iSatru1[8] = 4; iSatru2[8] = 5; iSatru3[8] = 8;

            for (int z = 2; z <= 9; z++)
            {
                int r = ctx.iRasi[z];
                if (r == iUch[z]) ctx.sUchhadi_Avstha[z] = "Ucha";
                else if (r == iNeech[z]) ctx.sUchhadi_Avstha[z] = "Neecha";
                else if (r == iSwa[z] || r == iSwa1[z]) ctx.sUchhadi_Avstha[z] = "Swa";
                else if (r == iMitra[z] || r == iMitra1[z] || r == iMitra2[z] || r == iMitra3[z] || r == iMitra4[z]) ctx.sUchhadi_Avstha[z] = "Mitra";
                else if (r == iSatru[z] || r == iSatru1[z] || r == iSatru2[z] || r == iSatru3[z]) ctx.sUchhadi_Avstha[z] = "Satru";
                else ctx.sUchhadi_Avstha[z] = "Sama";
            }

            return "Result stored in array variable sUchhadi_Avastha(10)";
        }

        public static void Mean_Planets(AstroContext ctx, double dJDFx)
        {
            for (int z = 2; z <= 9; z++)
            {
                double dMeanP = 0, dP = 1;
                switch (z)
                {
                    case 2: dMeanP = 256.7433333; dP = 365.25636; break;
                    case 3: dMeanP = 241.3855556; dP = 27.321661; break;
                    case 4: dMeanP = 271.0275; dP = 686.97982; break;
                    case 5: dMeanP = 153.6722222; dP = 87.969256; break;
                    case 6: dMeanP = 215.5472222; dP = 4332.589; break;
                    case 7: dMeanP = 319.5055556; dP = 224.7008; break;
                    case 8: dMeanP = 244.0875; dP = 10759.23; break;
                    case 9: dMeanP = 236.747696777777; dP = 6793.47; break;
                }
                ctx.dMeanPlanet[z] = z == 9
                    ? FNR(-1 * FNFR(dJDFx / dP) * 360 + dMeanP, 360)
                    : FNR(FNFR(dJDFx / dP) * 360 + dMeanP, 360);
                ctx.Txt = ctx.sPltNam[z] + "  " + GenAndPrintFunctions.RAKV(ctx, FNQ(ctx.dMeanPlanet[z]));
            }
            Sheeghroch(ctx, dJDFx);
        }

        public static void Sheeghroch(AstroContext ctx, double dJDFx)
        {
            ctx.dShighroch[4] = ctx.dMeanPlanet[2];
            ctx.dShighroch[6] = ctx.dMeanPlanet[2];
            ctx.dShighroch[8] = ctx.dMeanPlanet[2];

            double dx = 0, dz = 0;
            ctx.Txt = VbCompat.VbCStr(VbCompat.VbRound(dJDFx, 0));
            if (VbCompat.Len(ctx.Txt) < 5) return;

            for (int z = 4; z >= 0; z--)
            {
                int ix = VbCompat.VbCInt(VbCompat.Mid(ctx.Txt, VbCompat.Len(ctx.Txt) - z, 1));
                if (ix == 0) continue;
                double dw = 0, dy = 0;
                switch (z + 1)
                {
                    case 1:
                        dw = VbCompat.Choose(ix, 4.09, 8.14, 12.28, 16.37, 20.46, 24.55, 28.65, 32.74, 36.83);
                        dy = VbCompat.Choose(ix, 1.6, 3.2, 4.81, 6.41, 8.01, 9.61, 11.21, 12.82, 14.42);
                        break;
                    case 2:
                        dw = VbCompat.Choose(ix, 40.92, 81.84, 122.77, 163.69, 204.62, 245.54, 286.46, 327.38, 8.31);
                        dy = VbCompat.Choose(ix, 16.02, 32.04, 48.06, 64.09, 80.11, 96.13, 112.15, 128.17, 144.19);
                        break;
                    case 3:
                        dw = VbCompat.Choose(ix, 49.23, 98.46, 147.69, 196.93, 246.16, 295.39, 344.62, 33.85, 83.09);
                        dy = VbCompat.Choose(ix, 160.21, 320.43, 120.64, 280.86, 81.07, 241.29, 41.5, 210.72, 1.93);
                        break;
                    case 4:
                        dw = VbCompat.Choose(ix, 132.32, 264.64, 36.95, 169.27, 301.59, 73.91, 206.34, 338.5, 110.86);
                        dy = VbCompat.Choose(ix, 162.15, 324.29, 126.44, 288.59, 90.73, 252.88, 55.02, 217.17, 19.32);
                        break;
                    case 5:
                        dw = VbCompat.Choose(ix, 243.18, 126.36, 9.54, 252.72, 135.9, 19.08, 262.26, 145.44, 28.63);
                        dy = VbCompat.Choose(ix, 181.46, 2.93, 184.39, 5.86, 187.32, 8.78, 190.25, 11.71, 193.18);
                        break;
                }
                dx += dw;
                dz += dy;
            }

            double dwFrac = FNFR(dJDFx);
            dx += dwFrac * 4.09;
            dz += dwFrac * 1.6;

            dx += 164;
            int iy = VbCompat.VbCInt(FNTGR(VbCompat.VbInt(dJDFx / 365.25)));
            dx = FNR(dx + 6.67 - 0.00133 * iy, 360);

            dz = FNR(dz + 328.51 + 5 - 0.001 * iy, 360);
            ctx.dX = dx;
            ctx.iX = iy;
            ctx.dShighroch[5] = dx;
            ctx.dShighroch[7] = dz;
        }

        // -----------------------------------------------------------------
        // Basic_Astronomy_Calc (aBasic_Astronomy)
        // -----------------------------------------------------------------

        public static void Basic_Astronomy_Calc(AstroContext ctx)
        {
            var birthLon = new double[11];
            var nextLon = new double[11];
            var birthDcl = new double[11];
            var birthLtp = new double[11];
            var birthVak = new string[11];
            var birthUday = new string[11];

            ctx.dJDF = DT2JDF(ctx, ctx.dtBirth, ctx.dBirthTime, ctx.dTimeZone, ctx.sCountry, ctx.sSummerTime);
            GenAndPrintFunctions.Uday_Astha(ctx, ctx.dJDF);

            PlanetsLongLattDeclRet(ctx, ctx.dJDF);
            ST_Lagn_Dasam(ctx, ctx.dJDF, ctx.dLatt, ctx.dLong);

            double ayanBirth = ctx.dAyanamsa;
            for (int z = 1; z <= 10; z++)
            {
                birthLon[z] = ctx.dPlt[z];
                birthDcl[z] = ctx.dDCL[z];
                birthLtp[z] = ctx.dLTP[z];
                birthVak[z] = ctx.sVakMar[z];
                birthUday[z] = ctx.sUdayAsta[z];
            }

            PlanetsLongLattDeclRet(ctx, ctx.dJDF + 1.0);
            for (int z = 1; z <= 10; z++)
                nextLon[z] = ctx.dPlt[z];

            ctx.dAyanamsa = ayanBirth;
            ctx.dPlt[0] = ctx.dAyanamsa;
            for (int z = 1; z <= 10; z++)
            {
                ctx.dPlt[z] = birthLon[z];
                ctx.dPltS[z] = FNQ(ctx.dPlt[z]);
                ctx.dDCL[z] = birthDcl[z];
                ctx.dLTP[z] = birthLtp[z];
                ctx.sVakMar[z] = birthVak[z];
                ctx.sUdayAsta[z] = birthUday[z];
            }

            for (int z = 2; z <= 8; z++)
            {
                double delta = Norm180(nextLon[z] - birthLon[z]);
                double arcMin = Math.Abs(delta) * 60.0;
                ctx.dGati[z] = z == 3 ? FNDM(ctx, arcMin) : FNDM(ctx, FNR(arcMin, 360.0));
                ApplyMotionLabel(ctx, z, delta, arcMin);
            }

            ctx.sVakMar[1] = "-";
            ctx.sVakMar[9] = "Vakri";
            ctx.sVakMar[10] = "Vakri";
            ctx.sUdayAsta[1] = "-";
            ctx.sUdayAsta[9] = "-";
            ctx.sUdayAsta[10] = "-";
            ctx.dGati[9] = 0;
            ctx.dGati[10] = 0;

            int ix = VbCompat.Weekday(ctx.dtBirth);
            ctx.sEngDayOfWeek = VbCompat.Choose(ix, "SUN", "MON", "TUES", "WEDNES", "THURS", "FRI", "SATUR") + "DAY";
        }

        private static double Norm180(double value)
        {
            double x = value % 360.0;
            if (x > 180.0) x -= 360.0;
            if (x <= -180.0) x += 360.0;
            return x;
        }

        private static void ApplyMotionLabel(AstroContext ctx, int planet, double deltaDeg, double arcMin)
        {
            if (deltaDeg < 0)
            {
                ctx.sVakMar[planet] = "Vakri";
                return;
            }
            if (planet == 2 || planet == 3)
            {
                double mean = planet == 2 ? 59.13666667 : 790.5833333;
                ctx.sVakMar[planet] = arcMin >= mean ? "Sighar" : "Mand";
            }
        }

        // -----------------------------------------------------------------
        // Ephemeris Tables (Grah9_Rasi_Pravesh / Create_YearlyDataFile)
        // -----------------------------------------------------------------

        public static List<RasPrvesEntry> GenerateGrah9RasiPravesh(AstroContext ctx, DateTime startDate, DateTime endDate)
        {
            var list = new List<RasPrvesEntry>();
            var pltNames = new[] { "", "Lagna", "Surya", "Chandra", "Mangla", "Budha", "Guru", "Sukra", "Sani", "Rahu", "Ketu" };
            double jdStart = DT2JD(startDate);
            double jdEnd = DT2JD(endDate);
            var dGX = new double[11];
            bool prev = false;
            string sGrahDt = string.Empty;

            while (jdStart < jdEnd)
            {
                PlanetsLongLattDeclRet(ctx, jdStart);
                if (prev)
                {
                    for (int z = 2; z <= 9; z++)
                    {
                        if (FNTGR(ctx.dPlt[z] / 30) != FNTGR(FNTGR(dGX[z] / 30)))
                        {
                            int signNo = VbCompat.VbCInt(FNTGR(ctx.dPlt[z] / 30)) + 1;
                            if (signNo == 0) signNo = 12;
                            DateTime dt = ParseDdMmYyyy(sGrahDt);
                            list.Add(new RasPrvesEntry
                            {
                                PlanetIndex = z,
                                PlanetCode = pltNames[z],
                                SignNo = signNo,
                                Date = dt,
                                DateText = sGrahDt
                            });
                        }
                    }
                }
                for (int z = 2; z <= 10; z++) dGX[z] = FNQ(ctx.dPlt[z]);
                jdStart += 1;
                sGrahDt = JD2DT(ctx, jdStart);
                if (jdStart > jdEnd) break;
                prev = true;
            }

            return list;
        }
    }
}
