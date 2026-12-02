using System;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    /// <summary>Port of eDashasAll.vb.</summary>
    public static class DashasModule
    {
        private sealed class State
        {
            public int Q, T, Z, iMDasa, iADasa, iLoopPD;
            public string sX = "", sY = "", sZ = "";
            public string sDashaName = "";
            public string sDasaDt = "";
            public string[,] saDasaDt = new string[10, 10];
            public string sDasaDt_Prev = "", sDasaString = "", sDases_AntrDases = "";
            public double dRDASN;
            public int iBirthDashaLord;
            public int[] iDasaYear = new int[19];
            public double dBirthDashaFraction, dBirthDasaBhogya, dDASN;
            public string[] sDashaLord = new string[19];
            public string[] sDashaLordBrf = new string[19];
            public double dJDinYrsWithFrac, dBhogyaDasaFraction, dJD;
            public int iYear, iMonth, iDay;
            public int DNA, iTotalDashas, iDashaTotalYrs, iDasa_Lord;
        }

        public static void DashasCalcAndPrinting(AstroContext ctx)
        {
            var st = new State();
            var sAgeDsa = new string[10];

            ctx.dNakshatarDecimal = 3.0 / 40.0 * FNR(ctx.dPlt[3], 120.0);
            st.iBirthDashaLord = (int)FNTGR(ctx.dNakshatarDecimal);
            st.dBhogyaDasaFraction = -ctx.dNakshatarDecimal + FNTGR(ctx.dNakshatarDecimal);

            ctx.iSp = 10;
            for (int z = 1; z <= 18; z++)
            {
                st.iDasaYear[z] = VbCInt(Choose(z, "7", "20", "6", "10", "7", "18", "16", "19", "17", "7", "20", "6", "10", "7", "18", "16", "19", "17"));
                st.sDashaLord[z] = Left(Choose(z, "Ketu", "Sukra", "Surya", "Chandra",
                    "Mangla", "Rahu", "Guru", "Sani", "Budha", "Ketu", "Sukra",
                    "Surya", "Chandra", "Mangla", "Rahu", "Guru", "Sani", "Budha") + "       ", 7);
                st.sDashaLordBrf[z] = Choose(z, "Ket", "Suk", "Sur", "Chn",
                    "Mng", "Rah", "Gur", "San", "Bud", "Ket", "Suk",
                    "Sur", "Chn", "Mng", "Rah", "Gur", "San", "Bud");
            }

            st.dJDinYrsWithFrac = ctx.dJDF / 365.242194;
            st.dDASN = st.dJDinYrsWithFrac + st.dBhogyaDasaFraction * st.iDasaYear[st.iBirthDashaLord + 1];
            st.dRDASN = st.dDASN;

            int iDasaVarsh = 0;
            switch (st.iBirthDashaLord)
            {
                case 0: iDasaVarsh = 7; break;
                case 1: iDasaVarsh = 20; break;
                case 2: iDasaVarsh = 6; break;
                case 3: iDasaVarsh = 10; break;
                case 4: iDasaVarsh = 7; break;
                case 5: iDasaVarsh = 18; break;
                case 6: iDasaVarsh = 16; break;
                case 7: iDasaVarsh = 19; break;
                case 8: iDasaVarsh = 17; break;
                case 9: iDasaVarsh = 7; break;
            }

            st.dBirthDasaBhogya = (1.0 - FNFR(ctx.dNakshatarDecimal)) * iDasaVarsh;
            st.iYear = (int)VbInt(st.dBirthDasaBhogya);
            ctx.dX = FNFR(st.dBirthDasaBhogya) * 12.0;
            st.iDay = (int)VbInt(FNFR(ctx.dX) * 30.0 + 0.5);
            st.iMonth = (int)VbInt(ctx.dX);

            st.sDasaDt_Prev = "";
            for (int iEr = 0; iEr <= 9; iEr++)
            {
                for (int iEc = 0; iEc <= 9; iEc++)
                {
                    st.saDasaDt[iEr, iEc] = "";
                    ctx.sDashaString[iEr, iEc] = "";
                }
            }

            for (st.iMDasa = 1; st.iMDasa <= 9; st.iMDasa++)
            {
                for (st.iADasa = 1; st.iADasa <= 9; st.iADasa++)
                {
                    st.Q = st.iMDasa + st.iBirthDashaLord;
                    st.T = st.iADasa + st.Q - 1;
                    if (st.T > 9) st.T -= 9;
                    st.dDASN += st.iDasaYear[st.Q] * st.iDasaYear[st.T] / 120.0;
                    st.sDasaDt = JD2DT(ctx, st.dDASN * 365.242194);
                    if (st.dDASN >= st.dJDinYrsWithFrac)
                    {
                        ctx.sDashaString[st.iMDasa, st.iADasa] = st.sDashaLord[st.T] + " " + st.sDasaDt;
                        st.saDasaDt[st.iMDasa, st.iADasa] = st.sDashaLord[st.T] + " " + st.sDasaDt;
                        ctx.sDashaString[st.iMDasa, st.iADasa] = st.sDasaDt_Prev + " to " + st.sDasaDt +
                            " (" + Trim(st.sDashaLord[st.Q]) + " - " + Trim(st.sDashaLord[st.T]) + ")";
                        st.sDasaDt_Prev = st.sDasaDt;
                    }
                }
            }

            if (st.Q > 9) st.Q -= 9;

            ctx.iSp = 3;
            PrintTopMargin6Rows(ctx);
            PrintTxtCentered50(ctx, ctx.sCompanyName);
            tt(ctx, "");
            PrintTxtCentered50(ctx, "VIMSHOTTARI DASHA TABLE");
            PrintTxtCentered50(ctx, "----------------------");
            tt(ctx, "");
            tt(ctx, Space(ctx.iSp) + "Mahadasa balance at birth : " + st.sDashaLord[st.iBirthDashaLord + 1] + ":- " + st.iYear + " year " + st.iMonth + " month " + st.iDay + " days");
            tt(ctx, "");
            tt(ctx, Space(ctx.iSp) + "Dates given below show ending moments of Dasa in AD Era.");
            tt(ctx, "");

            st.sX = "y" + VbCStr(st.iMonth) + "m" + VbCStr(st.iDay) + "d)";
            sAgeDsa[1] = "(Upto age " + VbCStr(st.iYear) + st.sX;
            for (int ix = 2; ix <= 9; ix++)
            {
                st.iYear += st.iDasaYear[st.Q + ix];
                sAgeDsa[ix] = "(Upto age " + VbCStr(st.iYear) + st.sX;
            }

            for (int i3DsaGrp = 1; i3DsaGrp <= 9; i3DsaGrp += 3)
            {
                tt(ctx, Space(ctx.iSp) + Ql(StrDup(28, "-"), 31) + Ql(StrDup(28, "-"), 31) + Ql(StrDup(28, "-"), 31));
                ctx.iX = st.Q + i3DsaGrp;
                tt(ctx, Space(ctx.iSp) + Ql("Maha Dasa of " + Trim(st.sDashaLord[ctx.iX]) + " (" + st.iDasaYear[ctx.iX] + "y)", 31) +
                    Ql("Maha Dasa of " + Trim(st.sDashaLord[ctx.iX + 1]) + " (" + st.iDasaYear[ctx.iX + 1] + "y)", 31) +
                    Ql("Maha Dasa of " + Trim(st.sDashaLord[ctx.iX + 2]) + " (" + st.iDasaYear[ctx.iX + 2] + "y)", 31));
                st.sX = Mid(ctx.sDashaString[i3DsaGrp - 1, 9], 15, 10);
                if (st.sX == "") st.sX = ctx.sBirthDt;
                tt(ctx, Space(ctx.iSp) + Ql(st.sX + " to " + Mid(ctx.sDashaString[i3DsaGrp, 9], 15, 10), 31) +
                    Ql(Mid(ctx.sDashaString[i3DsaGrp, 9], 15, 10) + " to " + Mid(ctx.sDashaString[i3DsaGrp + 1, 9], 15, 10), 31) +
                    Ql(Mid(ctx.sDashaString[i3DsaGrp + 1, 9], 15, 10) + " to " + Mid(ctx.sDashaString[i3DsaGrp + 2, 9], 15, 10), 31));
                tt(ctx, Space(ctx.iSp) + Ql(sAgeDsa[i3DsaGrp], 31) + Ql(sAgeDsa[i3DsaGrp + 1], 31) + Ql(sAgeDsa[i3DsaGrp + 2], 31));
                tt(ctx, "");
                tt(ctx, Space(ctx.iSp) + Ql("Antar   Beginning  Enging", 31) + Ql("Antar   Beginning  Enging", 31) + Ql("Antar   Beginning  Enging", 31));
                tt(ctx, Space(ctx.iSp) + Ql(StrDup(29, "-"), 30) + Ql(StrDup(29, "-"), 30) + Ql(StrDup(29, "-"), 30));

                for (int y = 1; y <= 9; y++)
                {
                    ctx.Txt = ctx.sDashaString[i3DsaGrp, y];
                    ctx.Txt1 = ctx.sDashaString[i3DsaGrp + 1, y];
                    ctx.Txt2 = ctx.sDashaString[i3DsaGrp + 2, y];
                    if (ctx.Txt == "")
                        ctx.Txt = Space(10) + "***********" + Space(10);
                    else if (Left(ctx.Txt, 4) == " to ")
                        ctx.Txt = ctx.sBirthDt + ctx.Txt;
                    ctx.Txt = VbReplace(ctx.Txt, " to ", "-");
                    ctx.Txt1 = VbReplace(ctx.Txt1, " to ", "-");
                    ctx.Txt2 = VbReplace(ctx.Txt2, " to ", "-");
                    st.sX = Left(Mid(ctx.Txt, 24), 3) + "-" + Left(Mid(ctx.Txt, InStr(ctx.Txt, " - ") + 3), 3) + " " + Left(ctx.Txt, 21);
                    st.sY = Left(Mid(ctx.Txt1, 24), 3) + "-" + Left(Mid(ctx.Txt1, InStr(ctx.Txt1, " - ") + 3), 3) + " " + Left(ctx.Txt1, 21);
                    st.sZ = Left(Mid(ctx.Txt2, 24), 3) + "-" + Left(Mid(ctx.Txt2, InStr(ctx.Txt2, " - ") + 3), 3) + " " + Left(ctx.Txt2, 21);
                    tt(ctx, Space(ctx.iSp) + st.sX + "| " + st.sY + "| " + st.sZ);
                }
                tt(ctx, "");
                tt(ctx, "");
            }

            tt(ctx, Space(ctx.iSp) + Ql(StrDup(28, "-"), 31) + Ql(StrDup(28, "-"), 31) + Ql(StrDup(28, "-"), 31));
            Print_NewPage(ctx);
            ctx.iSp = 10;
            PartyantarDasha(ctx, st);
        }

        private static void PartyantarDasha(AstroContext ctx, State st)
        {
            int iAntrDasaCount = 0, page = 0;

            st.dJD = DT2JD(ctx.Now);
            st.dJDinYrsWithFrac = st.dJD / 365.242194;
            PrintTopMargin6Rows(ctx);
            PrintTxtCentered50(ctx, "ENDING DATES OF VARIOUS PARTYANTAR  DASAs  OF  VIMSHOTARI");
            PrintTxtCentered50(ctx, "---------------------------------------------------------");
            tt(ctx, "");

            st.dDASN = st.dRDASN;
            ctx.bNow = false;
            bool exitLoops = false;
            for (st.iMDasa = 1; st.iMDasa <= 9 && !exitLoops; st.iMDasa++)
            {
                for (st.iADasa = 1; st.iADasa <= 9 && !exitLoops; st.iADasa++)
                {
                    for (st.iLoopPD = 1; st.iLoopPD <= 9; st.iLoopPD++)
                    {
                        st.Q = st.iMDasa + st.iBirthDashaLord;
                        st.T = st.iADasa + st.Q - 1;
                        st.Z = st.iLoopPD + st.T - 1;
                        if (st.Q > 9) st.Q -= 9;
                        if (st.T > 9) st.T -= 9;
                        while (st.Z > 9) st.Z -= 9;

                        st.dDASN += st.iDasaYear[st.Q] * st.iDasaYear[st.T] * st.iDasaYear[st.Z] / 14400.0;
                        st.sDasaDt = JD2DT(ctx, st.dDASN * 365.242194);
                        if (st.dDASN <= st.dJDinYrsWithFrac) continue;
                        if (st.iLoopPD == 1)
                        {
                            tt(ctx, "");
                            tt(ctx, Space(10) + "Partyantars in " + Trim(st.sDashaLord[st.Q]) + " Mahadasa " + Trim(st.sDashaLordBrf[st.T]) + " Antardasa");
                        }
                        ctx.Txt += st.sDashaLord[st.Z] + Space(3) + st.sDasaDt + Space(7);
                    }
                    if (st.dDASN <= st.dJDinYrsWithFrac) ctx.Txt = "";
                    if (ctx.Txt != "")
                    {
                        tt(ctx, Space(11) + Trim(Left(ctx.Txt, 78)));
                        tt(ctx, Space(11) + Trim(Mid(ctx.Txt, 79, 78)));
                        tt(ctx, Space(11) + Trim(Mid(ctx.Txt, 158, 80)));
                        tt(ctx, "");
                        iAntrDasaCount += 1;
                        if (iAntrDasaCount % 11 == 0)
                        {
                            page += 1;
                            if (page == ctx.Pages_Reqd)
                            {
                                Print_NewPage(ctx);
                                ctx.bNow = true;
                                exitLoops = true;
                                break;
                            }
                            Print_NewPage(ctx);
                            PrintTopMargin6Rows(ctx);
                        }
                    }
                    ctx.Txt = "";
                }
                if (exitLoops) break;
                if (st.iMDasa >= 9)
                {
                    st.iMDasa -= 9;
                    if (st.iMDasa == 0) st.iMDasa = 1;
                }
            }

            if (!ctx.bNow) Print_NewPage(ctx);
            if (ctx.sChoice == "DETAILED")
            {
                Ashtottari78DashasKritikaadiAardraadiDasha(ctx, st);
                YoginiDasha(ctx, st);
                Shodshottari106Dasha(ctx, st);
                Panchottari105Dasha(ctx, st);
                Shatabadika100Dasha(ctx, st);
                Chaturshityabadika84Dasha(ctx, st);
                Davisapatika72Dasha(ctx, st);
                Sashathihayani36Dasha(ctx, st);
                SandhyaDasha(ctx, st);
                PachakDasha(ctx, st);
            }
        }

        private static void Ashtottari78DashasKritikaadiAardraadiDasha(AstroContext ctx, State st)
        {
            st.sDashaName = "KRITTIKADI_ASHTOTTARI";
            double dNak = 3.0 / 40.0 * ctx.dPlt[3] + 1.0;
            dNak = 27.0 * FNFR((dNak - 3.0) / 27.0 + 100.0);
            if (dNak <= 3) { st.iBirthDashaLord = 1; st.dBhogyaDasaFraction = dNak / 3.0; }
            else if (dNak <= 7) { st.iBirthDashaLord = 2; st.dBhogyaDasaFraction = (dNak - 3.0) / 4.0; }
            else if (dNak <= 10) { st.iBirthDashaLord = 3; st.dBhogyaDasaFraction = (dNak - 7.0) / 3.0; }
            else if (dNak <= 14) { st.iBirthDashaLord = 4; st.dBhogyaDasaFraction = (dNak - 10.0) / 4.0; }
            else if (dNak <= 17) { st.iBirthDashaLord = 5; st.dBhogyaDasaFraction = (dNak - 14.0) / 3.0; }
            else if (dNak <= 20) { st.iBirthDashaLord = 6; st.dBhogyaDasaFraction = (dNak - 17.0) / 3.0; }
            else if (dNak <= 23) { st.iBirthDashaLord = 7; st.dBhogyaDasaFraction = (dNak - 20.0) / 3.0; }
            else if (dNak <= 27) { st.iBirthDashaLord = 8; st.dBhogyaDasaFraction = (dNak - 23.0) / 4.0; }
            DashaCommon78(ctx, st);
            DashaCommon78_2ndProcedure(ctx, st);

            st.sDashaName = "ARDRADI_ASHTOTTARI";
            dNak = 27.0 * FNFR((dNak - 6.0) / 27.0 + 100.0);
            if (dNak <= 4) { st.iBirthDashaLord = 1; st.dBhogyaDasaFraction = dNak / 4.0; }
            else if (dNak <= 7) { st.iBirthDashaLord = 2; st.dBhogyaDasaFraction = (dNak - 4.0) / 3.0; }
            else if (dNak <= 11) { st.iBirthDashaLord = 3; st.dBhogyaDasaFraction = (dNak - 7.0) / 4.0; }
            else if (dNak <= 14) { st.iBirthDashaLord = 4; st.dBhogyaDasaFraction = (dNak - 11.0) / 3.0; }
            else if (dNak <= 17) { st.iBirthDashaLord = 5; st.dBhogyaDasaFraction = (dNak - 14.0) / 3.0; }
            else if (dNak <= 20) { st.iBirthDashaLord = 6; st.dBhogyaDasaFraction = (dNak - 17.0) / 3.0; }
            else if (dNak <= 23) { st.iBirthDashaLord = 7; st.dBhogyaDasaFraction = (dNak - 20.0) / 4.0; }
            else if (dNak <= 27) { st.iBirthDashaLord = 8; st.dBhogyaDasaFraction = (dNak - 23.0) / 3.0; }
            DashaCommon78(ctx, st);
            DashaCommon78_2ndProcedure(ctx, st);
            Print_NewPage(ctx);
        }

        private static void DashaCommon78_2ndProcedure(AstroContext ctx, State st)
        {
            if (st.sDashaName == "KRITTIKADI_ASHTOTTARI")
            {
                PrintTopMargin6Rows(ctx);
                PrintTxtCentered50(ctx, "ASTOTTARI (KRITIKADI) DASHA OF PLANETS");
            }
            else
            {
                PrintTxtCentered50(ctx, "ASTOTTARI (ARDRADI) DASHA OF PLANETS");
            }
            PrintTxtCentered50(ctx, "DASHA BALANCE AT BIRTH " + st.sDashaLord[st.iBirthDashaLord] + ":- " + st.iYear + "-" + st.iMonth + "-" + st.iDay);
            ctx.Txt = "";
            st.dDASN = st.dRDASN;
            for (st.iMDasa = 1; st.iMDasa <= 8; st.iMDasa++)
            {
                for (st.iADasa = 1; st.iADasa <= 8; st.iADasa++)
                {
                    if (st.iMDasa == 1 && st.iADasa == 1) st.sDasaString = ctx.sBirthDt;
                    st.Q = st.iMDasa + st.iBirthDashaLord - 1;
                    st.T = st.iADasa + st.Q - 1;
                    if (st.T > 8) st.T -= 8;
                    st.dDASN += st.iDasaYear[st.Q] * st.iDasaYear[st.T] / 108.0;
                    st.sDasaDt = JD2DT(ctx, st.dDASN * 365.242194);
                    st.sDases_AntrDases = st.sDashaLord[st.Q] + "-" + st.sDashaLord[st.T];
                    if (st.dDASN >= st.dJDinYrsWithFrac)
                        ctx.Txt += st.sDases_AntrDases + ":" + st.sDasaDt + ",";
                }
                if (ctx.Txt != "")
                {
                    tt(ctx, Space(7) + Trim(Left(ctx.Txt, 76)));
                    tt(ctx, Space(7) + Trim(Mid(ctx.Txt, 77)));
                    tt(ctx, "");
                }
                ctx.Txt = "";
                if (st.iMDasa == 8) break;
                tt(ctx, Space(4) + "Antardasas in Mahadasa of " + NextMahadasaName(st, st.Q + 1, 8));
            }
            if (st.sDashaName == "KRITTIKADI_ASHTOTTARI")
                tt(ctx, StrDup(80, "-"));
        }

        private static void DashaCommon78(AstroContext ctx, State st)
        {
            st.dJDinYrsWithFrac = ctx.dJDF / 365.242194;
            st.iTotalDashas = 8;
            st.iDashaTotalYrs = 108;
            for (int z = 1; z <= 16; z++)
            {
                st.iDasaYear[z] = VbCInt(Choose(z, "6", "15", "8", "17", "10", "19", "12", "21", "6", "15", "8", "17", "10", "19", "12", "21"));
                st.sDashaLord[z] = Choose(z, "Sur", "Chn", "Mgl", "Bud",
                    "San", "Gur", "Rah", "Suk", "Sur", "Chn", "Mgl", "Bud",
                    "San", "Gur", "Rah", "Suk");
                st.sDashaLordBrf[z] = st.sDashaLord[z];
            }
            st.dDASN = st.dJDinYrsWithFrac - st.dBhogyaDasaFraction * st.iDasaYear[st.iBirthDashaLord];
            st.dRDASN = st.dDASN;
            st.dBirthDasaBhogya = st.iDasaYear[st.iBirthDashaLord] - st.dBhogyaDasaFraction * st.iDasaYear[st.iBirthDashaLord];
            st.iYear = (int)VbInt(st.dBirthDasaBhogya);
            st.iMonth = VbCInt(FNFR(st.dBirthDasaBhogya) * 12.0);
            st.iDay = (int)VbInt(FNFR(st.iMonth) * 30.0 + 0.5);
            st.iMonth = (int)VbInt(st.iMonth);
            if (st.iDay == 30) { st.iDay = 0; st.iMonth += 1; }
            if (st.iMonth == 12) { st.iMonth = 0; st.iYear += 1; }
            if (st.iDay == 30) { st.iDay = 0; st.iMonth += 1; }
        }

        private static void YoginiDasha(AstroContext ctx, State st)
        {
            st.DNA = -5;
            st.iTotalDashas = 8;
            st.iDashaTotalYrs = 36;
            st.sDashaName = "YOGINI";
            st.dBirthDashaFraction = st.iTotalDashas * FNFR((3.0 / 40.0 * ctx.dPlt[3] + st.DNA) / st.iTotalDashas + 100.0);
            st.iBirthDashaLord = (int)(FNTGR(st.dBirthDashaFraction) + 1);
            for (int z = 1; z <= 16; z++)
            {
                st.iDasaYear[z] = VbCInt(Choose(z, "1", "2", "3", "4", "5", "6", "7", "8", "1", "2", "3", "4", "5", "6", "7", "8"));
                st.sDashaLord[z] = Choose(z, "Mgl", "Png", "Dny", "Brm",
                    "Bdr", "Ulk", "Sid", "Snk", "Mgl", "Png", "Dny", "Brm",
                    "Bdr", "Ulk", "Sid", "Snk");
                st.sDashaLordBrf[z] = st.sDashaLord[z];
            }
            PrintingOfDashas(ctx, st);
        }

        private static void Shodshottari106Dasha(AstroContext ctx, State st)
        {
            st.DNA = -7;
            st.iTotalDashas = 8;
            st.iDashaTotalYrs = 106;
            st.sDashaName = "SODSHOTTARI";
            st.dBirthDashaFraction = st.iTotalDashas * FNFR((3.0 / 40.0 * ctx.dPlt[3] + st.DNA) / st.iTotalDashas + 100.0);
            st.iBirthDashaLord = (int)(FNTGR(st.dBirthDashaFraction) + 1);
            for (int z = 1; z <= 16; z++)
            {
                st.iDasaYear[z] = VbCInt(Choose(z, "11", "12", "13", "14", "15", "16", "17", "18", "11", "12", "13", "14", "15", "16", "17", "18"));
                st.sDashaLord[z] = Choose(z, "Sur", "Mng", "Gur", "San",
                    "Ket", "Cnd", "Bud", "Suk", "Sur", "Mng", "Gur", "San",
                    "Ket", "Cnd", "Bud", "Suk");
                st.sDashaLordBrf[z] = st.sDashaLord[z];
            }
            PrintingOfDashas(ctx, st);
        }

        private static void Panchottari105Dasha(AstroContext ctx, State st)
        {
            st.DNA = -15;
            st.iTotalDashas = 7;
            st.iDashaTotalYrs = 105;
            st.sDashaName = "PANCHOTTARI";
            st.dBirthDashaFraction = st.iTotalDashas * FNFR((3.0 / 40.0 * ctx.dPlt[3] + st.DNA) / st.iTotalDashas + 100.0);
            st.iBirthDashaLord = (int)(FNTGR(st.dBirthDashaFraction) + 1);
            for (int z = 1; z <= 14; z++)
            {
                st.iDasaYear[z] = VbCInt(Choose(z, "12", "13", "14", "15", "16", "17", "18", "12", "13", "14", "15", "16", "17", "18"));
                st.sDashaLordBrf[z] = Choose(z, "Sur", "Bud", "San", "Mgl", "Suk",
                    "Cnd", "Gur", "Sur", "Bud", "San", "Mgl", "Suk", "Cnd", "Gur");
                st.sDashaLord[z] = st.sDashaLordBrf[z];
            }
            PrintingOfDashas(ctx, st);
        }

        private static void Shatabadika100Dasha(AstroContext ctx, State st)
        {
            st.DNA = 1;
            st.iTotalDashas = 7;
            st.iDashaTotalYrs = 100;
            st.sDashaName = "SHATABADIKA";
            st.dBirthDashaFraction = st.iTotalDashas * FNFR((3.0 / 40.0 * ctx.dPlt[3] + st.DNA) / st.iTotalDashas + 100.0);
            st.iBirthDashaLord = (int)(FNTGR(st.dBirthDashaFraction) + 1);
            for (int z = 1; z <= 14; z++)
            {
                st.iDasaYear[z] = VbCInt(Choose(z, "5", "5", "10", "10", "20", "20", "30", "5", "5", "10", "10", "20", "20", "30"));
                st.sDashaLord[z] = Choose(z, "Sur", "Chn", "Suk", "Bud", "Gur",
                    "Mgl", "San", "Sur", "Chn", "Suk", "Bud", "Gur", "Mgl", "San");
                st.sDashaLordBrf[z] = st.sDashaLord[z];
            }
            PrintingOfDashas(ctx, st);
        }

        private static void Chaturshityabadika84Dasha(AstroContext ctx, State st)
        {
            st.DNA = -14;
            st.iTotalDashas = 7;
            st.iDashaTotalYrs = 84;
            st.sDashaName = "CHATURSHITYABDIKA";
            st.dBirthDashaFraction = st.iTotalDashas * FNFR((3.0 / 40.0 * ctx.dPlt[3] + st.DNA) / st.iTotalDashas + 100.0);
            st.iBirthDashaLord = (int)(FNTGR(st.dBirthDashaFraction) + 1);
            for (int z = 1; z <= 14; z++)
            {
                st.iDasaYear[z] = 12;
                st.sDashaLordBrf[z] = Choose(z, "Sur", "Chn", "Mgl", "Bud", "Gur",
                    "Suk", "San", "Sur", "Chn", "Mgl", "Bud", "Gur",
                    "Suk", "San");
                st.sDashaLord[z] = st.sDashaLordBrf[z];
            }
            PrintingOfDashas(ctx, st);
        }

        private static void Davisapatika72Dasha(AstroContext ctx, State st)
        {
            st.DNA = -18;
            st.iTotalDashas = 8;
            st.iDashaTotalYrs = 72;
            st.sDashaName = "DAVISAPATIKA";
            st.dBirthDashaFraction = st.iTotalDashas * FNFR((3.0 / 40.0 * ctx.dPlt[3] + st.DNA) / st.iTotalDashas + 100.0);
            st.iBirthDashaLord = (int)(FNTGR(st.dBirthDashaFraction) + 1);
            for (int z = 1; z <= 16; z++)
            {
                st.iDasaYear[z] = 9;
                st.sDashaLordBrf[z] = Choose(z, "Sur", "Chn", "Suk", "Bud", "Gur",
                    "Mgl", "San", "Rah", "Sur", "Chn", "Suk", "Bud", "Gur",
                    "Mgl", "San", "Rah");
                st.sDashaLord[z] = st.sDashaLordBrf[z];
            }
            PrintingOfDashas(ctx, st);
        }

        private static void Sashathihayani36Dasha(AstroContext ctx, State st)
        {
            st.DNA = -26;
            st.iTotalDashas = 8;
            st.iDashaTotalYrs = 36;
            st.sDashaName = "SASHATHIHAYANI";
            st.dBirthDashaFraction = st.iTotalDashas * FNFR((3.0 / 40.0 * ctx.dPlt[3] + st.DNA) / st.iTotalDashas + 100.0);
            st.iBirthDashaLord = (int)(FNTGR(st.dBirthDashaFraction) + 1);
            for (int z = 1; z <= 16; z++)
            {
                st.iDasaYear[z] = VbCInt(Choose(z, "10", "10", "10", "6", "6", "6", "6", "6", "10", "10", "10", "6", "6", "6", "6", "6"));
                st.sDashaLordBrf[z] = Choose(z, "Sur", "Chn", "Mgl", "Bud", "Gur",
                    "Suk", "San", "Rah", "Sur", "Chn", "Mgl", "Bud", "Gur",
                    "Suk", "San", "Rah");
                st.sDashaLord[z] = st.sDashaLordBrf[z];
            }
            PrintingOfDashas(ctx, st);
        }

        private static void SandhyaDasha(AstroContext ctx, State st)
        {
            int iLord = 0;
            st.iDasa_Lord = (int)(FNTGR(ctx.dPltS[1]) + 1);
            st.dDASN = ctx.dJDF / 365.242194;
            st.iYear = ctx.dtBirth.Year;
            if (st.iDasa_Lord == 1 || st.iDasa_Lord == 8) iLord = 3;
            else if (st.iDasa_Lord == 2 || st.iDasa_Lord == 7) iLord = 6;
            else if (st.iDasa_Lord == 3 || st.iDasa_Lord == 6) iLord = 4;
            else if (st.iDasa_Lord == 4) iLord = 2;
            else if (st.iDasa_Lord == 5) iLord = 1;
            else if (st.iDasa_Lord == 10 || st.iDasa_Lord == 11) iLord = 7;
            else if (st.iDasa_Lord == 9 || st.iDasa_Lord == 12) iLord = 5;

            for (int z = 1; z <= 18; z++)
            {
                st.sDashaLord[z] = Left(Choose(z, "Surya", "Chandra", "Mangla", "Budha", "Guru",
                    "Shukra", "Shani", "Rahu", "Ketu", "Surya", "Chandra", "Mangla", "Budha", "Guru",
                    "Shukra", "Shani", "Rahu", "Ketu") + "'s" + Space(10), 10);
            }
            tt(ctx, ""); tt(ctx, "");
            PrintTxtCentered50(ctx, "SANDHYA DASHA");
            tt(ctx, "");
            iLord -= 1;
            ctx.iX = 0;
            for (int z = 1; z <= 9; z++)
            {
                iLord += 1;
                if (iLord > 9) iLord -= 9;
                st.iYear += 10;
                ctx.Txt = st.sDashaLord[z] + " Sandhya Dasha  " + Left(ctx.sBirthDt, 2) + "-" + Mid(ctx.sBirthDt, 4, 2) + "-" + Trim(VbStr(st.iYear));
                PrintTxtCentered50(ctx, ctx.Txt);
                ctx.Txt = "";
            }
            tt(ctx, ""); tt(ctx, "");
        }

        private static void PachakDasha(AstroContext ctx, State st)
        {
            st.sDashaName = "PACHAK";
            for (int z = 1; z <= 12; z++)
            {
                st.iDasaYear[z] = VbCInt(Choose(z, "697", "348", "348", "349", "232", "232",
                    "232", "232", "232", "232", "232", "233"));
                st.sDashaLord[z] = Left(Choose(z, "First", "Second", "Third", "Fourth", "Fifth",
                    "Sixth", "Seventh", "Eighth", "Ninth", "Tenth", "Eleventh", "Twelfth") + Space(10), 10);
            }
            PrintTxtCentered50(ctx, "PACHAK DASHA");
            ctx.dX = 0;
            for (int z = 1; z <= 12; z++)
            {
                ctx.dX += st.iDasaYear[z];
                st.dDASN = ctx.dX / 365.242194;
                st.sDasaDt = JD2DT(ctx, st.dDASN * 365.242194);
                ctx.Txt = st.sDashaLord[z] + " House " + Space(5) + st.sDasaDt;
                PrintTxtCentered50(ctx, ctx.Txt);
                ctx.Txt = "";
            }
            Print_NewPage(ctx);
        }

        private static void PrintingOfDashas(AstroContext ctx, State st)
        {
            st.dBirthDasaBhogya = (1.0 - FNFR(st.dBirthDashaFraction)) * st.iDasaYear[st.iBirthDashaLord];
            st.iYear = (int)VbInt(st.dBirthDasaBhogya);
            st.iMonth = VbCInt(FNFR(st.dBirthDasaBhogya) * 12.0);
            st.iDay = (int)VbInt(FNFR(st.iMonth) * 30.0 + 0.5);
            st.iMonth = (int)VbInt(st.iMonth);
            if (st.iDay == 30) { st.iDay = 0; st.iMonth += 1; }
            if (st.iMonth == 12) { st.iMonth = 0; st.iYear += 1; }
            PrintTopMargin6Rows(ctx);
            PrintTxtCentered50(ctx, st.sDashaName + " DASHA OF PLANETS");
            PrintTxtCentered50(ctx, "DASHA BALANCE AT BIRTH " + st.sDashaLord[st.iBirthDashaLord] + ":- " + st.iYear + "-" + st.iMonth + "-" + st.iDay);
            tt(ctx, "");
            ctx.Txt = "";
            st.dJDinYrsWithFrac = ctx.dJDF / 365.242194;
            st.dDASN = st.dJDinYrsWithFrac - FNFR(st.dBirthDashaFraction) * st.iDasaYear[st.iBirthDashaLord];
            for (st.iMDasa = 1; st.iMDasa <= st.iTotalDashas; st.iMDasa++)
            {
                for (st.iADasa = 1; st.iADasa <= st.iTotalDashas; st.iADasa++)
                {
                    if (st.iMDasa == 1 && st.iADasa == 1) st.sDasaString = ctx.sBirthDt;
                    st.Q = st.iMDasa + st.iBirthDashaLord - 1;
                    st.T = st.iADasa + st.Q - 1;
                    if (st.T > st.iTotalDashas) st.T -= st.iTotalDashas;
                    st.dDASN += st.iDasaYear[st.Q] * st.iDasaYear[st.T] / (double)st.iDashaTotalYrs;
                    st.sDasaDt = JD2DT(ctx, st.dDASN * 365.242194);
                    st.sDases_AntrDases = st.sDashaLord[st.Q] + "-" + st.sDashaLord[st.T];
                    if (st.dDASN >= st.dJDinYrsWithFrac)
                        ctx.Txt += st.sDases_AntrDases + ":" + st.sDasaDt + ",";
                }
                if (ctx.Txt != "")
                {
                    tt(ctx, Space(7) + Trim(Left(ctx.Txt, 76)));
                    tt(ctx, Space(7) + Trim(Mid(ctx.Txt, 77)));
                }
                ctx.Txt = "";
                if (st.iMDasa == st.iTotalDashas) break;
                tt(ctx, Space(4) + "Antardasas in Mahadasa of " + NextMahadasaName(st, st.Q + 1, st.iTotalDashas));
            }
            if (st.sDashaName == "SODSHOTTARI" || st.sDashaName == "SHATABADIKA" || st.sDashaName == "DAVISAPATIKA")
                Print_NewPage(ctx);
        }

        private static string NextMahadasaName(State st, int index, int cycle)
        {
            int i = index;
            if (cycle < 1) cycle = 8;
            while (i > cycle) i -= cycle;
            if (i < 1) i = 1;
            string name = Trim(st.sDashaLord[i]);
            if (name == "") name = Trim(st.sDashaLordBrf[i]);
            return name;
        }
    }
}
