using System;
using System.Globalization;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    /// <summary>
    /// Port of:
    /// - bPlanetsLongAndKundli_Printing.vb
    /// - cBhavaSpastaAndChalitKundli.vb
    /// - f16Vrg_Kundlies_CalcPrn.vb
    /// - gSpl_LgnKundlies_CalcPrn.vb
    /// </summary>
    public static class HoroscopeChartsModule
    {
        // =====================================================================
        // bPlanetsLongAndKundli_Printing.vb
        // =====================================================================

        public static void PlanetsLongAndKundli_Printing_Janam_Patri(AstroContext ctx)
        {
            ctx.iSp = 15;

            for (int z = 1; z <= 10; z++)
            {
                ctx.dNakshatarDecimal = 60.0 * ctx.dPlt[z] / 800.0;
                ctx.NakNumber[z] = (int)(FNTGR(ctx.dNakshatarDecimal) + 1);
                ctx.NakCharan[z] = (int)(FNTGR(FNFR(ctx.dNakshatarDecimal) * 4.0) + 1);
            }

            for (int z = 1; z <= 10; z++)
                ctx.iRasi[z] = (int)(FNTGR(ctx.dPlt[z] / 30.0) + 1);

            ctx.Lag = ctx.iRasi[1]; ctx.Sun = ctx.iRasi[2]; ctx.Mon = ctx.iRasi[3]; ctx.Mar = ctx.iRasi[4]; ctx.Mer = ctx.iRasi[5];
            ctx.Jup = ctx.iRasi[6]; ctx.Ven = ctx.iRasi[7]; ctx.Sat = ctx.iRasi[8]; ctx.Rah = ctx.iRasi[9]; ctx.Ket = ctx.iRasi[10];

            Uchadi_Avasthas(ctx);

            if (ctx.dPlt[2] > 120 && ctx.dPlt[2] < 140.0001) ctx.sUchhadi_Avstha[2] = "Mooltrikon";
            if (ctx.dPlt[3] > 30 && ctx.dPlt[3] < 33.0001) ctx.sUchhadi_Avstha[3] = "Mooltrikon";
            if (ctx.dPlt[4] > 0 && ctx.dPlt[4] < 12.0001) ctx.sUchhadi_Avstha[4] = "Mooltrikon";
            if (ctx.dPlt[5] > 150 && ctx.dPlt[5] < 165.0001) ctx.sUchhadi_Avstha[5] = "Mooltrikon";
            if (ctx.dPlt[6] > 240 && ctx.dPlt[6] < 250.0001) ctx.sUchhadi_Avstha[6] = "Mooltrikon";
            if (ctx.dPlt[7] > 180 && ctx.dPlt[7] < 195.0001) ctx.sUchhadi_Avstha[7] = "Mooltrikon";
            if (ctx.dPlt[8] > 300 && ctx.dPlt[8] < 320.0001) ctx.sUchhadi_Avstha[8] = "Mooltrikon";

            if (string.IsNullOrEmpty(ctx.sVakMar[2])) ctx.sVakMar[2] = "Sighar";
            if (string.IsNullOrEmpty(ctx.sVakMar[3])) ctx.sVakMar[3] = "Sighar";
            ctx.sVakMar[1] = "-";
            ctx.sVakMar[9] = "Vakri";
            ctx.sVakMar[10] = "Vakri";
            ctx.sUchhadi_Avstha[1] = "-"; ctx.sUchhadi_Avstha[9] = "-"; ctx.sUchhadi_Avstha[10] = "-";
            ctx.sUdayAsta[1] = "-"; ctx.sUdayAsta[2] = "Sadodya"; ctx.sUdayAsta[3] = "Sadodya";
            ctx.sUdayAsta[9] = "-"; ctx.sUdayAsta[10] = "-";

            ctx.bNow = ctx.PrashanKundli;

            if (!ctx.bNow)
            {
                PrintTopMargin6Rows(ctx);
                PrintTxtCentered50(ctx, ctx.sCompanyName);
                tt(ctx, "");
            }

            ctx.Txt = "";
            var today = ctx.Today;
            ctx.dY = DT2JD(today);
            ctx.dY = (ctx.dY - ctx.dJDF) / 365.25;
            ctx.iX = VbCInt(VbInt(ctx.dY));
            ctx.dX = FNFR(ctx.dY) * 12.0;
            ctx.iY = VbCInt(VbInt(FNFR(ctx.dX) * 30.0 + 0.5));
            ctx.iZ = VbCInt(VbInt(ctx.dX));
            string ageOn = today.ToString("dd-MMM-yy", CultureInfo.InvariantCulture);
            ctx.sAge = "(Age:" + VbCStr(ctx.iX) + "y" + VbCStr(ctx.iZ) + "m on " + ageOn + ")";

            if (ctx.sNativeName == "PRASAN LAGAN")
            {
                tt(ctx, Space(ctx.iSp) + Ql("PRASHAN KUNDALI", ctx.iSp + 30) + "Birth Place: " + ctx.sBirthPlace);
                tt(ctx, Space(ctx.iSp) + Ql("Date       : " + ctx.sBirthDt + " (" + ctx.sEngDayOfWeek + ")", 45) + "Time       : " + ctx.sBirthTime);
            }
            else
            {
                ctx.Txt = ctx.sGender == "" ? "" : " (" + ctx.sGender + ")";
                tt(ctx, Space(ctx.iSp) + "Name       : " + Ql(ctx.sNativeName + ctx.Txt, ctx.iSp + 18) + Space(5) + "Birth Place: " + ctx.sBirthPlace);
                ctx.Tx = Mid(ctx.Tx, 2);
                tt(ctx, Space(ctx.iSp) + "Dt of birth: " + Ql(ctx.sBirthDt + " " + ctx.sEngDayOfWeek + "," + ctx.sAge, 48) + "Time       : " + ctx.sBirthTime);
            }

            ctx.iSp = 7;
            if (!ctx.bNow)
            {
                tt(ctx, Space(ctx.iSp) + "NIRAYANA GRAHA SPASTA");
            }

            tt(ctx, Space(ctx.iSp) + StrDup(ctx.iLnl, "-"));
            tt(ctx, Space(ctx.iSp) + Ql("Name", 14) + Ql("Graha", 13) + Ql("Gati", ctx.iSp) + Ql("Margi/", ctx.iSp + 1) + Ql("Udya/", ctx.iSp + 1) + Ql("Nak/", ctx.iSp - 2) + Ql("NAK.-SWAMI", ctx.iSp + 9) + Ql("Ucha-", ctx.iSp));
            tt(ctx, Space(ctx.iSp) + Ql("", 14) + Ql(" s  " + Chr(186) + "  " + Chr(39) + "  " + Chr(34), 13) +
                Ql("", ctx.iSp) + Ql("Vakri", ctx.iSp + 1) + Ql("Astha", ctx.iSp + 1) + Ql("Pad", ctx.iSp - 2) + Ql("Grh Devta ", ctx.iSp + 9) + Ql("adi", ctx.iSp));
            tt(ctx, Space(ctx.iSp) + StrDup(ctx.iLnl, "-"));

            for (int z = 1; z <= 10; z++)
            {
                ctx.sX = NakDeity(ctx.NakNumber[z]);
                ctx.sY = NakLord(ctx.NakNumber[z]);
                ctx.sTxt = Kala(ctx, ctx.dGati[z]);
                if (z == 1) ctx.sTxt = " -";
                if (z == 9 || z == 10) ctx.sTxt = "  3:11";
                tt(ctx, Space(ctx.iSp) + Ql(ctx.sPltNamFulHin[z], 7) + " (" + ctx.sPltNam[z] + ") " +
                    Ql(Format_RAKV(ctx, FNQ(ctx.dPlt[z])), 12) +
                    Ql(ctx.sTxt, 8) +
                    Ql(ctx.sVakMar[z], 8) +
                    Ql(ctx.sUdayAsta[z], 8) +
                    Ql(Right(" " + VbCStr(ctx.NakNumber[z]), 2) + "/" + VbCStr(ctx.NakCharan[z]), 5) +
                    Ql(ctx.sY, 4) +
                    Ql(ctx.sX, 12) +
                    Ql(ctx.sUchhadi_Avstha[z], 8));
                if (!ctx.bNow) tt(ctx, "");
            }
            ctx.sX = "";

            tt(ctx, Space(ctx.iSp) + "JANAM LAGAN KUNDALI");
            tt(ctx, Print_Kundli_Sng(ctx));

            if (ctx.PrashanKundli)
            {
                var now = ctx.Now;
                DateTime dtPrashan = DateSerial(now.Year, now.Month, now.Day);
                string sPrashanDt = VbCStr(now.Day) + "." + VbCStr(now.Month) + "." + VbCStr(now.Year);
                ctx.sX = Right(" " + VbCStr(now.Hour), 2);
                ctx.sY = VbCStr(now.Minute);
                if (Len(ctx.sY) == 1) ctx.sY = "0" + ctx.sY;
                string sPrashanTime = ctx.sX + ":" + ctx.sY;
                double dPrashanTime = FNDG(ctx, VbVal(ctx.sX + "." + ctx.sY));

                ctx.dLatt = FNDG(ctx, 30.19);
                ctx.dLong = FNDG(ctx, 76.25);
                ctx.sBirthPlace = "PATIALA";
                ctx.dJDF = DT2JD(dtPrashan) + (dPrashanTime - 5.5) / 24.0;
                ST_Lagn_Dasam(ctx, ctx.dJDF, ctx.dLatt, ctx.dLong);
                ctx.dPltS[1] = FNQ(ctx.dPlt[1]);
                PlanetsLongLattDeclRet(ctx, ctx.dJDF);

                tt(ctx, Space(ctx.iSp) + "PRASHAN LAGAN KUNDALI : " + sPrashanDt + " : " + sPrashanTime + " Hrs." + " at " + ctx.sBirthPlace);

                for (int z = 1; z <= 10; z++)
                {
                    ctx.dNakshatarDecimal = 60.0 * ctx.dPlt[z] / 800.0;
                    ctx.NakNumber[z] = (int)(FNTGR(ctx.dNakshatarDecimal) + 1);
                    ctx.NakCharan[z] = (int)(FNTGR(FNFR(ctx.dNakshatarDecimal) * 4.0) + 1);
                }

                for (int z = 1; z <= 10; z++)
                    ctx.iRasi[z] = (int)(FNTGR(ctx.dPlt[z] / 30.0) + 1);

                ctx.Lag = ctx.iRasi[1]; ctx.Sun = ctx.iRasi[2]; ctx.Mon = ctx.iRasi[3]; ctx.Mar = ctx.iRasi[4]; ctx.Mer = ctx.iRasi[5];
                ctx.Jup = ctx.iRasi[6]; ctx.Ven = ctx.iRasi[7]; ctx.Sat = ctx.iRasi[8]; ctx.Rah = ctx.iRasi[9]; ctx.Ket = ctx.iRasi[10];

                Uchadi_Avasthas(ctx);

                if (ctx.dPlt[2] > 120 && ctx.dPlt[2] < 140.0001) ctx.sUchhadi_Avstha[2] = "Mooltrikon";
                if (ctx.dPlt[3] > 30 && ctx.dPlt[3] < 33.0001) ctx.sUchhadi_Avstha[3] = "Mooltrikon";
                if (ctx.dPlt[4] > 0 && ctx.dPlt[4] < 12.0001) ctx.sUchhadi_Avstha[4] = "Mooltrikon";
                if (ctx.dPlt[5] > 150 && ctx.dPlt[5] < 165.0001) ctx.sUchhadi_Avstha[5] = "Mooltrikon";
                if (ctx.dPlt[6] > 240 && ctx.dPlt[6] < 250.0001) ctx.sUchhadi_Avstha[6] = "Mooltrikon";
                if (ctx.dPlt[7] > 180 && ctx.dPlt[7] < 195.0001) ctx.sUchhadi_Avstha[7] = "Mooltrikon";
                if (ctx.dPlt[8] > 300 && ctx.dPlt[8] < 320.0001) ctx.sUchhadi_Avstha[8] = "Mooltrikon";

                ctx.sVakMar[1] = "-"; ctx.sVakMar[9] = "Vakri"; ctx.sVakMar[10] = "Vakri";
                if (string.IsNullOrEmpty(ctx.sVakMar[2])) ctx.sVakMar[2] = "Sighar";
                if (string.IsNullOrEmpty(ctx.sVakMar[3])) ctx.sVakMar[3] = "Sighar";
                ctx.sUchhadi_Avstha[1] = "-"; ctx.sUchhadi_Avstha[9] = "-"; ctx.sUchhadi_Avstha[10] = "-";
                ctx.sUdayAsta[1] = "-"; ctx.sUdayAsta[2] = "Sadodya"; ctx.sUdayAsta[3] = "Sadodya";
                ctx.sUdayAsta[9] = "-"; ctx.sUdayAsta[10] = "-";

                for (int z = 1; z <= 10; z++)
                {
                    ctx.sX = NakDeity(ctx.NakNumber[z]);
                    ctx.sY = NakLord(ctx.NakNumber[z]);
                    ctx.sTxt = Kala(ctx, ctx.dGati[z]);
                    if (z == 1) ctx.sTxt = " -";
                    if (z == 9 || z == 10) ctx.sTxt = "  3:11";
                    tt(ctx, Space(ctx.iSp) + Ql(ctx.sPltNamFulHin[z], 7) + " (" + ctx.sPltNam[z] + ") " +
                        Ql(Format_RAKV(ctx, FNQ(ctx.dPlt[z])), 12) +
                        Ql(ctx.sTxt, 8) +
                        Ql(ctx.sVakMar[z], 8) +
                        Ql(ctx.sUdayAsta[z], 8) +
                        Ql(Right(" " + VbCStr(ctx.NakNumber[z]), 2) + "/" + VbCStr(ctx.NakCharan[z]), 5) +
                        Ql(ctx.sY, 4) +
                        Ql(ctx.sX, 12) +
                        Ql(ctx.sUchhadi_Avstha[z], 8));
                    if (!ctx.bNow) tt(ctx, "");
                }
                ctx.sX = "";
                tt(ctx, Print_Kundli_Sng(ctx));
            }

            if (!ctx.bNow) Print_NewPage(ctx);
        }

        private static string NakDeity(int n) => Choose(n, "Aswini", "Yam", "Agani", "Brahma", "Chandra", "Shiv", "Aditi", "Guru", "Sarpa", "Pitar", "Bhag", "Aryama", "Surya", "Tvasta", "Vayu", "Indragni", "Mitar", "Inder", "Rakshas", "Jal", "Visvedev", "Vishnu", "Dasu", "Varun", "Ajpad", "Ahirbudhany", "Poosha");
        private static string NakLord(int n) => Choose(n, "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud", "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud", "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud");

        // =====================================================================
        // cBhavaSpastaAndChalitKundli.vb
        // =====================================================================

        public static void BhavaSpastaAndChalitKundli(AstroContext ctx)
        {
            var sHouseName = new string[26];
            var iHN = new int[11];

            ctx.iSp = 15;
            ctx.Txt = FnBhava_Calc(ctx);

            for (int z = 1; z <= 12; z++)
            {
                sHouseName[z * 2] = Choose(z, "LAGAN", "SECOND", "THIRD", "FOURTH",
                    "FIFTH", "SIXTH", "SEVENTH", "EIGHTH", "NINTH",
                    "TENTH", "ELEVENTH", "TWELFTH");
            }

            for (int plt = 2; plt <= 10; plt++)
            {
                int hs;
                for (hs = 1; hs <= 12; hs++)
                {
                    ctx.iX = 1 + hs * 2;
                    ctx.dBhavSpasta[27] = ctx.dBhavSpasta[3];
                    double dXDD = FNR(ctx.dPlt[plt] - ctx.dBhavSpasta[ctx.iX], 360.0);
                    double dXRR = FNR(ctx.dPlt[plt] - ctx.dBhavSpasta[ctx.iX + 2], 360.0);
                    if (dXRR > dXDD) break;
                }
                iHN[plt] = (int)(FNTGR(FNR(hs + FNTGR(ctx.dPlt[1] / 30.0), 12.0)) + 1);
            }

            ctx.Lag = (int)(FNTGR(ctx.dPlt[1] / 30.0) + 1);
            ctx.Sun = iHN[2];
            ctx.Mon = iHN[3];
            ctx.Mar = iHN[4];
            ctx.Mer = iHN[5];
            ctx.Jup = iHN[6];
            ctx.Ven = iHN[7];
            ctx.Sat = iHN[8];
            ctx.Rah = iHN[9];
            ctx.Ket = iHN[10];

            PrintTopMargin6Rows(ctx);
            PrintTxtCentered50(ctx, ctx.sCompanyName);
            tt(ctx, "");

            PrintTxtCentered50(ctx, "BHAVA SPASTA");
            PrintTxtCentered50(ctx, "============");
            tt(ctx, "");
            tt(ctx, "");
            tt(ctx, Space(ctx.iSp + 15) + "BHAVA MADHYA" + Space(15) + "BHAVA SANDHI");
            tt(ctx, Space(ctx.iSp + 15) + "============" + Space(15) + "============");
            tt(ctx, "");

            for (int z = 1; z <= 12; z++)
            {
                ctx.dX = FNQ(ctx.dBhavSpasta[z * 2]);
                ctx.Txt = Space(ctx.iSp + 10) + Ql(sHouseName[z * 2], 10) + Format_RAKV(ctx, ctx.dX);
                ctx.dX = FNQ(ctx.dBhavSpasta[z * 2 + 1]);
                ctx.Txt += Space(5) + Ql("SANDHI", 10) + Format_RAKV(ctx, ctx.dX);
                tt(ctx, ctx.Txt);
                ctx.Txt = "";
            }

            tt(ctx, "");
            tt(ctx, "");
            tt(ctx, "");
            PrintTxtCentered50(ctx, "CHALIT CHAKRA");
            PrintTxtCentered50(ctx, "=============");
            tt(ctx, Print_Kundli_Sng(ctx));

            ctx.iLM = 10;
            ctx.iDescM = 15;
            ctx.iSp = 10;
            ctx.iLnl = 82;
            string sLine = "", sLine1 = "";

            tt(ctx, "");
            Print_Title_and_Line_of_7plts(ctx, "KRANTI (DECLINATION) AND SHAR (LATITUDE)");

            for (int iCol = 2; iCol <= 8; iCol++)
            {
                sLine += Ql(Kla(ctx, FNDM(ctx, ctx.dDCL[iCol])), ctx.iSp);
                sLine1 += Ql(Kla(ctx, FNDM(ctx, ctx.dLTP[iCol])), ctx.iSp);
            }

            tt(ctx, Space(ctx.iLM) + Ql("KRANTI", ctx.iDescM) + sLine);
            tt(ctx, Space(ctx.iLM) + Ql("SHAR", ctx.iDescM) + sLine1);
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            Print_NewPage(ctx);
        }

        private static string FnBhava_Calc(AstroContext ctx)
        {
            double dSasthyans = FNR(ctx.dPlt[1] - ctx.dPlt[11], 360.0);
            dSasthyans = dSasthyans / 3.0;

            double dNhouse = 10;
            while (dNhouse < 13)
            {
                double dBhav = (dNhouse - 10) * dSasthyans + ctx.dPlt[11];
                dBhav = FNR(dBhav, 360.0);
                ctx.dBhavSpasta[(int)FNTGR(dNhouse * 2)] = dBhav;
                ctx.dBhavSpasta[(int)FNTGR((dNhouse - 6) * 2)] = dBhav + 180.0;
                if (ctx.dBhavSpasta[(int)FNTGR((dNhouse - 6) * 2)] > 360.0)
                    ctx.dBhavSpasta[(int)FNTGR((dNhouse - 6) * 2)] -= 360.0;
                dNhouse = (float)(dNhouse + 0.5);
            }

            dSasthyans = 60.0 - dSasthyans;
            dNhouse = 1;
            while (dNhouse < 4)
            {
                double dBhav = (dNhouse - 1) * dSasthyans + ctx.dPlt[1];
                ctx.dBhavSpasta[(int)FNTGR(dNhouse * 2)] = FNR(dBhav, 360.0);
                ctx.dBhavSpasta[(int)FNTGR((dNhouse + 6) * 2)] = ctx.dBhavSpasta[(int)FNTGR(dNhouse * 2)] + 180.0;
                if (ctx.dBhavSpasta[(int)FNTGR((dNhouse + 6) * 2)] > 360.0)
                    ctx.dBhavSpasta[(int)FNTGR((dNhouse + 6) * 2)] -= 360.0;
                dNhouse = dNhouse + 0.5;
            }

            return "Result stored in Array dBhavSpasta(25)";
        }

        // =====================================================================
        // f16Vrg_Kundlies_CalcPrn.vb
        // =====================================================================

        public static void Varg16KundaliesCalcAndPrinting(AstroContext ctx)
        {
            ctx.iSp = 3;
            ctx.Txt = FnShodashVargCalc(ctx);

            for (int z = 1; z <= 16; z++)
            {
                ctx.sSodsVrgNam[z] = Choose(z, "CHANDER", "HORA", "DRESHKANA", "CHATURTHAMSHA", "SAPTAMSHA", "NAVAMSHA",
                    "DASMAMSHA", "DWADSHAMSHA", "TRISHAMSA", "SODSMAMSHA", "VIMSAMSHA", "SIDHAMSA", "BHAMSHEMSA",
                    "KHAVEDAMSA", "AKSAVEDAMSA", "SHASTAYAMSHA");
            }

            PrintTopMargin6Rows(ctx);
            PrintTxtCentered50(ctx, "SHODASHA VARAGA KUNDALIES (16-Division Charts)");

            for (int iVarg = 1; iVarg <= 16; iVarg += 2)
            {
                ctx.Lag = ctx.iSodsVrg[iVarg, 1]; ctx.Sun = ctx.iSodsVrg[iVarg, 2]; ctx.Mon = ctx.iSodsVrg[iVarg, 3]; ctx.Mar = ctx.iSodsVrg[iVarg, 4];
                ctx.Mer = ctx.iSodsVrg[iVarg, 5]; ctx.Jup = ctx.iSodsVrg[iVarg, 6]; ctx.Ven = ctx.iSodsVrg[iVarg, 7]; ctx.Sat = ctx.iSodsVrg[iVarg, 8];
                ctx.Rah = ctx.iSodsVrg[iVarg, 9]; ctx.Ket = ctx.iSodsVrg[iVarg, 10];

                ctx.Lag1 = ctx.iSodsVrg[iVarg + 1, 1]; ctx.Sun1 = ctx.iSodsVrg[iVarg + 1, 2]; ctx.Mon1 = ctx.iSodsVrg[iVarg + 1, 3]; ctx.Mar1 = ctx.iSodsVrg[iVarg + 1, 4];
                ctx.Mer1 = ctx.iSodsVrg[iVarg + 1, 5]; ctx.Jup1 = ctx.iSodsVrg[iVarg + 1, 6]; ctx.Ven1 = ctx.iSodsVrg[iVarg + 1, 7]; ctx.Sat1 = ctx.iSodsVrg[iVarg + 1, 8];
                ctx.Rah1 = ctx.iSodsVrg[iVarg + 1, 9]; ctx.Ket1 = ctx.iSodsVrg[iVarg + 1, 10];

                if (iVarg == 1)
                {
                    ctx.Lag = ctx.iSodsVrg[1, 3];
                    ctx.sSodsVrgNam[1] = "CHANDER";
                }

                ctx.sX = "    (D-" + Choose(iVarg, "1 for Rashi/Chandra", "2 for Wealth", "3 for Co-Borns", "4 for Fortunes", "7 for Children/Grand", "9 for Spouse", "10 for Power/Position", "12 for Parents", "30 for Evil Effects", "16 for Conveyances", "20 for Science/Worship", "24 for Learning", "27 for Strength/Weakness", "40 for Auspicious/Inauspicious", "45 for All Indications", "60 for All Indications") + ")";
                ctx.sY = "    (D-" + Choose(iVarg + 1, "1 for Rashi/Chandra", "2 for Wealth", "3 for Co-Borns", "4 for Fortunes", "7 for Children/Grand", "9 for Spouse", "10 for Power/Position", "12 for Parents", "30 for Evil Effects", "16 for Conveyances", "20 for Science/Worship", "24 for Learning", "27 for Strength/Weakness", "40 for Auspicious/Inauspicious", "45 for All Indications", "60 for All Indications") + ")";

                tt(ctx, Space(0) + Ql(ctx.sSodsVrgNam[iVarg] + " KUNDALI" + ctx.sX, 63) + ctx.sSodsVrgNam[iVarg + 1] + " KUNDALI" + ctx.sY);
                tt(ctx, Print2Kundlies(ctx));

                if (iVarg == 7 || iVarg == 15)
                {
                    Print_NewPage(ctx);
                    PrintTopMargin6Rows(ctx);
                    if (iVarg == 7)
                        PrintTxtCentered50(ctx, "SHODASHA VARAGA KUNDALIES (Continued from pre-page)");
                }
            }

            ctx.sSodsVrgNam[1] = "RASHI";
        }

        private static string FnShodashVargCalc(AstroContext ctx)
        {
            var iRsi = new int[13];
            ctx.iSodasV = 0;
            ctx.Txt = ""; ctx.Txt1 = "";

            for (int z = 1; z <= 10; z++)
                ctx.iRasi[z] = (int)(FNTGR(ctx.dPlt[z] / 30.0) + 1);
            SodsVrgStor(ctx);

            for (int z = 1; z <= 10; z++)
            {
                ctx.iX = (int)FNTGR((ctx.dPlt[z] + 15.0) / 30.0);
                ctx.iRasi[z] = -iFNR(ctx.iX, 2) + 5;
            }
            SodsVrgStor(ctx);

            for (int z = 1; z <= 10; z++)
            {
                ctx.iX = (int)(iFNR((int)FNTGR(ctx.dPlt[z] / 10.0), 3) * 4 + FNTGR(ctx.dPlt[z] / 30.0) + 1);
                ctx.iRasi[z] = iFNR(ctx.iX, 12);
                if (ctx.iRasi[z] == 0) ctx.iRasi[z] = 12;
            }
            SodsVrgStor(ctx);

            for (int z = 1; z <= 10; z++)
            {
                ctx.iX = (int)(iFNR((int)FNTGR(ctx.dPlt[z] / 7.5), 4) * 3 + FNTGR(ctx.dPlt[z] / 30.0) + 1);
                ctx.iRasi[z] = iFNR(ctx.iX, 12);
                if (ctx.iRasi[z] == 0) ctx.iRasi[z] = 12;
            }
            SodsVrgStor(ctx);

            for (int z = 1; z <= 10; z++)
                ctx.iRasi[z] = (int)(FNTGR(FNR(7.0 * ctx.dPlt[z], 360.0) / 30.0) + 1);
            SodsVrgStor(ctx);

            for (int z = 1; z <= 10; z++)
            {
                ctx.iRasi[z] = (int)(FNTGR(FNR(9.0 * ctx.dPlt[z], 360.0) / 30.0) + 1);
                iRsi[z] = ctx.iRasi[z];
                ctx.Txt1 += "," + iRsi[z];
            }
            SodsVrgStor(ctx);

            for (int z = 1; z <= 10; z++)
            {
                ctx.iX = (int)FNTGR(FNC2(10.0, ctx.dPlt[z]) + FNTGR(FNQ(ctx.dPlt[z])) + 8.0 * FNC3(ctx.dPlt[z]) + 1.0);
                ctx.iRasi[z] = iFNR(ctx.iX, 12);
                if (ctx.iRasi[z] == 0) ctx.iRasi[z] = 12;
            }
            SodsVrgStor(ctx);

            for (int z = 1; z <= 10; z++)
            {
                ctx.iX = (int)(FNTGR(ctx.dPlt[z] / 30.0) + FNTGR(ctx.dPlt[z] / 2.5) + 1);
                ctx.iRasi[z] = iFNR(ctx.iX, 12);
                if (ctx.iRasi[z] == 0) ctx.iRasi[z] = 12;
            }
            SodsVrgStor(ctx);

            for (int z = 1; z <= 10; z++)
            {
                ctx.dX = FNR(ctx.dPlt[z], 60.0);
                if (ctx.dX <= 5) ctx.iRasi[z] = 1;
                else if (ctx.dX <= 10) ctx.iRasi[z] = 11;
                else if (ctx.dX <= 18) ctx.iRasi[z] = 9;
                else if (ctx.dX <= 25) ctx.iRasi[z] = 3;
                else if (ctx.dX <= 30) ctx.iRasi[z] = 7;
                else if (ctx.dX <= 35) ctx.iRasi[z] = 2;
                else if (ctx.dX <= 42) ctx.iRasi[z] = 6;
                else if (ctx.dX <= 50) ctx.iRasi[z] = 12;
                else if (ctx.dX <= 55) ctx.iRasi[z] = 10;
                else if (ctx.dX <= 60) ctx.iRasi[z] = 8;
            }
            SodsVrgStor(ctx);

            for (int z = 1; z <= 10; z++)
                ctx.iRasi[z] = (int)(FNTGR(FNR(16.0 * ctx.dPlt[z], 360.0) / 30.0) + 1);
            SodsVrgStor(ctx);

            for (int z = 1; z <= 10; z++)
                ctx.iRasi[z] = (int)(FNTGR(FNR(20.0 * ctx.dPlt[z], 360.0) / 30.0) + 1);
            SodsVrgStor(ctx);

            for (int z = 1; z <= 10; z++)
            {
                ctx.iX = (int)FNTGR(FNC2(24.0, ctx.dPlt[z]) - FNC3(ctx.dPlt[z]) + 5.0);
                ctx.iRasi[z] = iFNR(ctx.iX, 12);
                if (ctx.iRasi[z] == 0) ctx.iRasi[z] = 12;
            }
            SodsVrgStor(ctx);

            for (int z = 1; z <= 10; z++)
                ctx.iRasi[z] = (int)(FNTGR(FNR(27.0 * ctx.dPlt[z], 360.0) / 30.0) + 1);
            SodsVrgStor(ctx);

            for (int z = 1; z <= 10; z++)
            {
                ctx.iX = (int)FNTGR(FNC2(40.0, ctx.dPlt[z]) + FNC3(ctx.dPlt[z]) * 6.0 + 1.0);
                ctx.iRasi[z] = iFNR(ctx.iX, 12);
                if (ctx.iRasi[z] == 0) ctx.iRasi[z] = 12;
            }
            SodsVrgStor(ctx);

            for (int z = 1; z <= 10; z++)
            {
                ctx.iX = (int)FNTGR(FNC2(45.0, ctx.dPlt[z]) + 4.0 * VbInt(FNR(ctx.dPlt[z], 90.0) / 30.0));
                ctx.iRasi[z] = iFNR(ctx.iX, 12) + 1;
            }
            SodsVrgStor(ctx);

            for (int z = 1; z <= 10; z++)
            {
                ctx.iX = (int)(FNTGR(ctx.dPlt[z] / 30.0) + FNTGR(ctx.dPlt[z] / 0.5) + 1);
                ctx.iRasi[z] = iFNR(iFNR(ctx.iX, 60), 12);
                if (ctx.iRasi[z] == 0) ctx.iRasi[z] = 12;
            }
            SodsVrgStor(ctx);

            return "Value stored in array variable named 'iSodsVrg(iSodasV,iGrh)";
        }

        private static void SodsVrgStor(AstroContext ctx)
        {
            ctx.iSodasV += 1;
            for (int iGrh = 1; iGrh <= 10; iGrh++)
                ctx.iSodsVrg[ctx.iSodasV, iGrh] = ctx.iRasi[iGrh];
        }

        // =====================================================================
        // gSpl_LgnKundlies_CalcPrn.vb
        // =====================================================================

        public static void Special_Lagnas_Calc_Printing(AstroContext ctx)
        {
            double dHighestDeg;
            int iBhavLgn, iGhatiLgn, HoraLgn;
            int VrndLgn, PadLagan = 0, Pad_Lagan;
            int UpPadLgn, UpPad_Lgn, KarkanshLgn = 0;

            ctx.iTb = 3;

            for (int z = 1; z <= 10; z++)
                ctx.iRasi[z] = (int)(FNTGR(FNQ(ctx.dPlt[z])) + 1);

            ctx.Sun = ctx.iRasi[2]; ctx.Mon = ctx.iRasi[3]; ctx.Mar = ctx.iRasi[4]; ctx.Mer = ctx.iRasi[5];
            ctx.Jup = ctx.iRasi[6]; ctx.Ven = ctx.iRasi[7]; ctx.Sat = ctx.iRasi[8]; ctx.Rah = ctx.iRasi[9];
            ctx.Ket = ctx.iRasi[10];
            ctx.Sun1 = ctx.iRasi[2]; ctx.Mon1 = ctx.iRasi[3]; ctx.Mar1 = ctx.iRasi[4]; ctx.Mer1 = ctx.iRasi[5];
            ctx.Jup1 = ctx.iRasi[6]; ctx.Ven1 = ctx.iRasi[7]; ctx.Sat1 = ctx.iRasi[8]; ctx.Rah1 = ctx.iRasi[9];
            ctx.Ket1 = ctx.iRasi[10];

            ctx.dBhavLgn = FNQ(FNR(ctx.dPlt[2] + ctx.dBirthIstKalGp * 6.0, 360.0));
            iBhavLgn = (int)(FNTGR(ctx.dBhavLgn) + 1);

            ctx.dGhatiLgn = FNQ(FNR(ctx.dPlt[2] + ctx.dBirthIstKalGp * 30.0, 360.0));
            iGhatiLgn = (int)(FNTGR(ctx.dGhatiLgn) + 1);

            ctx.dHoraLgn = FNQ(FNR(ctx.dPlt[2] + ctx.dBirthIstKalGp * 12.0, 360.0));
            HoraLgn = (int)(FNTGR(ctx.dHoraLgn) + 1);

            ctx.dVrndLgn = FNR(ctx.dPlt[1] + ctx.dHoraLgn, 360.0);
            // Mod binds before + in VB6 (FNTGR(FNQ(dVrndLgn)) + (1 Mod 2) == 0).
            if (FNTGR(FNQ(ctx.dVrndLgn)) + (1 % 2) == 0)
                ctx.dVrndLgn = FNQ(FNR(360.0 - ctx.dVrndLgn, 360.0));
            else
                ctx.dVrndLgn = FNQ(ctx.dVrndLgn);
            VrndLgn = (int)(FNTGR(ctx.dVrndLgn) + 1);

            if (ctx.iRasi[1] == 1 || ctx.iRasi[1] == 8) PadLagan = ctx.iRasi[4];
            if (ctx.iRasi[1] == 2 || ctx.iRasi[1] == 7) PadLagan = ctx.iRasi[7];
            if (ctx.iRasi[1] == 3 || ctx.iRasi[1] == 6) PadLagan = ctx.iRasi[5];
            if (ctx.iRasi[1] == 4) PadLagan = ctx.iRasi[3];
            if (ctx.iRasi[1] == 5) PadLagan = ctx.iRasi[2];
            if (ctx.iRasi[1] == 9 || ctx.iRasi[1] == 12) PadLagan = ctx.iRasi[6];
            if (ctx.iRasi[1] == 10 || ctx.iRasi[1] == 11) PadLagan = ctx.iRasi[8];
            Pad_Lagan = (int)FNR((PadLagan - ctx.iRasi[1]) * 2 + ctx.iRasi[1], 12.0);
            if (Pad_Lagan == 0) Pad_Lagan = 12;

            if (ctx.iRasi[1] % 2 == 0)
                UpPadLgn = (int)FNR(ctx.iRasi[1] - 1, 12.0);
            else
                UpPadLgn = (int)FNR(ctx.iRasi[1] + 1, 12.0);
            if (UpPadLgn == 0) UpPadLgn = 12;
            if (UpPadLgn == 1 || UpPadLgn == 8) PadLagan = ctx.iRasi[4];
            if (UpPadLgn == 2 || UpPadLgn == 7) PadLagan = ctx.iRasi[7];
            if (UpPadLgn == 3 || UpPadLgn == 6) PadLagan = ctx.iRasi[5];
            if (UpPadLgn == 4) PadLagan = ctx.iRasi[3];
            if (UpPadLgn == 5) PadLagan = ctx.iRasi[2];
            if (UpPadLgn == 9 || UpPadLgn == 12) PadLagan = ctx.iRasi[6];
            if (UpPadLgn == 10 || UpPadLgn == 11) PadLagan = ctx.iRasi[8];
            UpPad_Lgn = (int)FNR((PadLagan - UpPadLgn) * 2 + UpPadLgn, 12.0);
            if (UpPad_Lgn == 0) UpPad_Lgn = 12;

            dHighestDeg = 0;
            for (int z = 2; z <= 8; z++)
            {
                ctx.dX = FNR(ctx.dPlt[z], 30.0);
                if (ctx.dX > dHighestDeg)
                {
                    dHighestDeg = ctx.dX;
                    KarkanshLgn = z;
                }
            }

            ctx.dPranPadIshat = ctx.dBirthIstKalGp * 120.0 + ctx.dPlt[2] - 20.0 * FNTGR(ctx.dPltS[2]);
            ctx.dPranPadLgn = FNR(ctx.dPranPadIshat - 30.0, 360.0);
            ctx.dPranPadIshat = (60.0 - FNR(ctx.dPranPadLgn - ctx.dPlt[1] - 60.0, 120.0)) / 120.0 + ctx.dBirthIstKalGp;

            tt(ctx, "");
            tt(ctx, Space(50) + "VARIOUS SPECIAL LAGANA KUNDALIES");

            ctx.Lag = iBhavLgn;
            ctx.Lag1 = iGhatiLgn;
            tt(ctx, Space(ctx.iSp) + Ql("BHAV LAGAN KUNDALI", 68) + "GHATI LAGAN KUNDALI");
            tt(ctx, Print2Kundlies(ctx));

            ctx.Lag = HoraLgn;
            ctx.Lag1 = VrndLgn;
            tt(ctx, Space(ctx.iSp) + Ql("HORA LAGAN KUNDALI", 68) + "VARNAD LAGAN KUNDALI");
            tt(ctx, Print2Kundlies(ctx));

            ctx.Lag = Pad_Lagan;
            ctx.Lag1 = UpPad_Lgn;
            tt(ctx, Space(ctx.iSp) + Ql("PAD LAGAN KUNDALI", 68) + "UPPAD LAGAN KUNDALI");
            tt(ctx, Print2Kundlies(ctx));

            ctx.Lag = KarkanshLgn; ctx.Sun = ctx.iSodsVrg[6, 2]; ctx.Mon = ctx.iSodsVrg[6, 3];
            ctx.Mar = ctx.iSodsVrg[6, 4]; ctx.Mer = ctx.iSodsVrg[6, 5]; ctx.Jup = ctx.iSodsVrg[6, 6];
            ctx.Ven = ctx.iSodsVrg[6, 7]; ctx.Sat = ctx.iSodsVrg[6, 8]; ctx.Rah = ctx.iSodsVrg[6, 9];
            ctx.Ket = ctx.iSodsVrg[6, 10];

            ctx.Lag1 = ctx.iRasi[1];
            ctx.Sun1 = ctx.iRasi[2]; ctx.Mon1 = ctx.iRasi[3]; ctx.Mar1 = ctx.iRasi[4]; ctx.Mer1 = ctx.iRasi[5];
            ctx.Jup1 = ctx.iRasi[6]; ctx.Ven1 = ctx.iRasi[7]; ctx.Sat1 = ctx.iRasi[8]; ctx.Rah1 = ctx.iRasi[9];
            ctx.Ket1 = ctx.iRasi[10];

            tt(ctx, Space(ctx.iSp) + Ql("KARKAMSHA LAGAN KUNDALI", 68) + "JANAM LAGAN KUNDALI  (D-1 for Physique)");
            tt(ctx, Print2Kundlies(ctx));
            tt(ctx, Space(ctx.iSp) + "End of Various Kundalies");
            Print_NewPage(ctx);
        }
    }
}
