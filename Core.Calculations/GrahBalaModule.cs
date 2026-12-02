using System;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    /// <summary>Port of kGrahBalaCalcPrn.vb (Shadbala & Bhavabala).</summary>
    public static class GrahBalaModule
    {
        private sealed class State
        {
            public int iSp1;
            public int iPlt, iHs, iRow, iCol;
            public double[] dHsDrBlHsGrTot = new double[13];
            public double[] HsDyNgtSndBal = new double[13];
            public double[] dMaMeJpStBalInHs = new double[13];

            public int[] iRsiLrd = new int[13];
            public double dDiff;
            public int SptVrg, Drsta, Drist;

            public double dDrstiBlGr;
            public double[] dSthanBal = new double[9];
            public double[] KalaBal = new double[9];
            public string sMonBenMal = "", sMerBenMal = "";
            public string sLine = "", sLine1 = "";

            public int iSp;
            public int[] iSwa1 = new int[9];
            public int[] iSwa2 = new int[9];
            public int[] iUch = new int[13];
            public int[] iMulTkn = new int[13];
            public int[] H = new int[9];
            public string[] sSpVg = new string[17];
            public double[] dSptVrgBal = new double[9];
            public double[] dSptVrgTotBl = new double[9];
            public double[,] dSptVgBl = new double[10, 9];

            public int[] iNeechAns = new int[9];
            public double[] dUchaBal = new double[9];
            public double[] dNutUnatBal = new double[9];
            public double[] dPaksaBal = new double[9];
            public double dTriBhagRatri, dTriBhagDin;
            public double[] dChstaRsmi = new double[9];
            public double[] dCHB = new double[9];
            public double[] dDNB = new double[9];
            public double[] dYAB = new double[9];
            public double[] dKPA = new double[9];
            public double[] dISB_V = new double[9];
            public double[] dISB_M = new double[9];
            public double[] dISB_D = new double[9];
            public double[] dISB_H = new double[9];
            public double[] dISB = new double[9];
            public int iVarsPati, iMaspati, iHoraPati;

            public double[] dDRB = new double[9];
            public double[] dAyanBal = new double[9];
            public double[] dVijayiBal = new double[9];
            public double[] dDIB = new double[9];
            public double[] dNsrgikBal = new double[9];
            public double[] dSadBalTot = new double[16];

            public int[] iHL = new int[13];
            public int[] iRL = new int[25];
            public double[,] dDrsti = new double[13, 13];
            public double[,] dHsDrBlHsGr = new double[13, 9];
            public double[] dDrstiBalOnGr = new double[13];
            public double[] dDrstiBhavBal = new double[13];
            public double[] dDishaBhavBal = new double[13];
            public double[] dBhves_Bl = new double[13];
            public double[] dBhv_Bl_Tot = new double[13];

            public double[] dS_Rsmi = new double[9];
            public double[] dA_Rsmi = new double[9];
            public double[] dIstKst_I = new double[9];
            public double[] dIstKst_K = new double[9];
            public double[] dPerihelion = new double[9];
            public double[] dUchRsmi = new double[9];
            public double[] dChstaKndr = new double[9];
            public double[] dChstaBlPr = new double[9];
            public double[] dMadhmGati = new double[9];
            public double[] dVakriBal = new double[9];
            public double[] dGatiBal = new double[9];
            public double[] dVikalBal = new double[9];
            public double[] dSmagamBal = new double[9];
        }

        public static void Graha_Bala_Calc_Printing(AstroContext ctx)
        {
            var st = new State();
            int Z;
            double dDinmanHm, dRatriManHm, dArdhRatriHm;

            ctx.iRasi[1] = (int)(FNTGR(ctx.dPlt[0] / 30.0) + 1);
            for (Z = 1; Z <= 10; Z++)
            {
                ctx.iRasi[Z] = (int)(FNTGR(ctx.dPlt[Z] / 30.0) + 1);
                ctx.iHsOfPlt[Z] = iFNR(ctx.iRasi[Z] - ctx.iRasi[1], 12) + 1;
            }

            dDinmanHm = ctx.dSunSetTime - ctx.dSunRiseTime;
            dRatriManHm = 24.0 - dDinmanHm;

            st.sMonBenMal = "Shubha";
            st.sMerBenMal = "Shubha";
            ctx.dX = FNR(ctx.dPlt[3] - ctx.dPlt[2], 360.0) * 60.0 / 720.0;
            ctx.iX = (int)(FNTGR(ctx.dX) + 1);
            if (ctx.iX >= 20 && ctx.iX <= 30) st.sMonBenMal = "Papa";

            if ((ctx.iHsOfPlt[5] == ctx.iHsOfPlt[2] || ctx.iHsOfPlt[5] == ctx.iHsOfPlt[4] || ctx.iHsOfPlt[5] == ctx.iHsOfPlt[8]) ||
                (st.sMonBenMal == "Papa" && ctx.iHsOfPlt[5] == ctx.iHsOfPlt[3]))
            {
                st.sMerBenMal = "Papa";
            }

            // 1. Drig Bal
            for (st.Drsta = 2; st.Drsta <= 8; st.Drsta++)
            {
                for (st.Drist = 2; st.Drist <= 8; st.Drist++)
                {
                    if (st.Drist != st.Drsta)
                    {
                        st.dDiff = FNR(ctx.dPlt[st.Drist] - ctx.dPlt[st.Drsta], 360.0);

                        if (st.dDiff > 30 && st.dDiff < 300)
                        {
                            if (st.dDiff > 180)
                                st.dDrstiBlGr = (300.0 - st.dDiff) / 2.0;
                            else if (st.dDiff > 150)
                                st.dDrstiBlGr = (st.dDiff - 150.0) * 2.0;
                            else if (st.dDiff > 120)
                                st.dDrstiBlGr = 150.0 - st.dDiff;
                            else if (st.dDiff > 90)
                                st.dDrstiBlGr = (120.0 - st.dDiff) / 2.0 + 30.0;
                            else if (st.dDiff > 60)
                                st.dDrstiBlGr = (st.dDiff - 60.0) + 15.0;
                            else if (st.dDiff > 30)
                                st.dDrstiBlGr = (st.dDiff - 30.0) / 2.0;
                        }

                        if (st.dDiff < 150 || st.dDiff > 180)
                        {
                            if ((st.Drsta == 4) && ((st.dDiff > 90 && st.dDiff < 120) || (st.dDiff > 210 && st.dDiff < 240))) st.dDrstiBlGr += 15.0;
                            if ((st.Drsta == 6) && ((st.dDiff > 120 && st.dDiff < 250) || (st.dDiff > 240 && st.dDiff < 270))) st.dDrstiBlGr += 30.0;
                            if ((st.Drsta == 8) && ((st.dDiff > 60 && st.dDiff < 90) || (st.dDiff > 270 && st.dDiff < 300))) st.dDrstiBlGr += 45.0;
                        }

                        if (st.Drsta == 2 || st.Drsta == 4 || st.Drsta == 8) st.dDrstiBlGr *= -1.0;

                        // Preserved exact VB6 behavior (uses Drsta == 2 here)
                        if (st.Drsta == 2 && st.sMonBenMal == "Papa") st.dDrstiBlGr *= -1.0;
                        if (st.Drsta == 5 && st.sMerBenMal == "Papa") st.dDrstiBlGr *= -1.0;

                        if (st.Drsta == 5 || st.Drsta == 6)
                            st.dDrsti[st.Drist, st.Drsta] = st.dDrstiBlGr;
                        else
                            st.dDrsti[st.Drist, st.Drsta] = st.dDrstiBlGr / 4.0;

                        st.dDiff = 0; st.dDrstiBlGr = 0;
                    }
                }
            }

            for (st.Drsta = 2; st.Drsta <= 8; st.Drsta++)
            {
                for (st.Drist = 2; st.Drist <= 8; st.Drist++)
                    st.dDrstiBalOnGr[st.Drsta] += st.dDrsti[st.Drsta, st.Drist];
            }

            // 2. Uchha Bal
            for (Z = 2; Z <= 8; Z++)
                st.iNeechAns[Z] = VbCInt(Choose(Z, 0, 190, 213, 118, 345, 275, 177, 20));

            ctx.Txt = "";
            for (Z = 2; Z <= 8; Z++)
                st.dUchaBal[Z] = PksBalEtc(ctx.dPlt[Z], st.iNeechAns[Z]);

            // 3. Sapta Vargi Bal
            st.iSwa1[2] = 5; st.iSwa1[3] = 4; st.iSwa1[4] = 1; st.iSwa1[5] = 3; st.iSwa1[6] = 9; st.iSwa1[7] = 2; st.iSwa1[8] = 10;
            st.iSwa2[4] = 8; st.iSwa2[5] = 6; st.iSwa2[6] = 12; st.iSwa2[7] = 7; st.iSwa2[8] = 11;

            st.iMulTkn[2] = 5; st.iMulTkn[3] = 2; st.iMulTkn[4] = 1; st.iMulTkn[5] = 6;
            st.iMulTkn[6] = 9; st.iMulTkn[7] = 7; st.iMulTkn[8] = 11;

            st.iRsiLrd[1] = 4; st.iRsiLrd[2] = 7; st.iRsiLrd[3] = 5; st.iRsiLrd[4] = 3; st.iRsiLrd[5] = 2; st.iRsiLrd[6] = 5;
            st.iRsiLrd[7] = 7; st.iRsiLrd[8] = 4; st.iRsiLrd[9] = 6; st.iRsiLrd[10] = 8; st.iRsiLrd[11] = 8; st.iRsiLrd[12] = 6;

            for (st.SptVrg = 1; st.SptVrg <= 9; st.SptVrg++)
            {
                if (st.SptVrg == 4 || st.SptVrg == 7) continue;

                st.sSpVg[st.SptVrg] = VbCStr(Choose(st.SptVrg, "Rasi", "Hora", "Dreskana",
                    "xChaturthamsa", "Saptamsa", "Navamsa", "xDasmamsa",
                    "Dwadsamsa", "Trisamsa"));

                for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
                {
                    int iGrRsi = ctx.iSodsVrg[st.SptVrg, st.iPlt];
                    ctx.iX = st.iRsiLrd[iGrRsi];

                    if (iGrRsi == st.iMulTkn[st.iPlt])
                    {
                        st.dSptVrgBal[st.iPlt] = 45;
                    }
                    else if ((iGrRsi == st.iSwa1[st.iPlt] || iGrRsi == st.iSwa2[st.iPlt]) && iGrRsi != st.iMulTkn[st.iPlt])
                    {
                        st.dSptVrgBal[st.iPlt] = 30;
                    }
                    else
                    {
                        string rel = Trim(ctx.sPanchMatri[st.iPlt, ctx.iX]);
                        if (rel == "G.Friend") st.dSptVrgBal[st.iPlt] = 22.5;
                        if (rel == "Friend") st.dSptVrgBal[st.iPlt] = 15;
                        if (rel == "Neutral") st.dSptVrgBal[st.iPlt] = 7.5;
                        if (rel == "Enemy") st.dSptVrgBal[st.iPlt] = 3.75;
                        if (rel == "G.Enemy") st.dSptVrgBal[st.iPlt] = 1.8;
                    }
                    st.dSptVgBl[st.SptVrg, st.iPlt] = st.dSptVrgBal[st.iPlt];
                }
            }

            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
            {
                st.dSptVrgTotBl[st.iPlt] = st.dSptVgBl[1, st.iPlt] + st.dSptVgBl[2, st.iPlt] +
                    st.dSptVgBl[3, st.iPlt] + st.dSptVgBl[5, st.iPlt] +
                    st.dSptVgBl[6, st.iPlt] + st.dSptVgBl[8, st.iPlt] + st.dSptVgBl[9, st.iPlt];
            }

            // 4. Yugam-Ayugam Bal
            for (Z = 2; Z <= 8; Z++)
            {
                if (Z == 3 || Z == 7)
                {
                    if (ctx.iSodsVrg[1, Z] % 2 == 0) st.dYAB[Z] = 15;
                    if (ctx.iSodsVrg[6, Z] % 2 == 0) st.dYAB[Z] += 15;
                }
                else
                {
                    if (ctx.iSodsVrg[1, Z] % 2 == 1) st.dYAB[Z] = 15;
                    if (ctx.iSodsVrg[6, Z] % 2 == 1) st.dYAB[Z] += 15;
                }
            }

            // 5. Kender-Panfar-Apokalim Bal
            for (Z = 2; Z <= 8; Z++)
            {
                st.H[Z] = iFNR((int)(FNTGR(ctx.dPlt[Z] / 30.0) - FNTGR(ctx.dPlt[1] / 30.0)), 12) + 1;
                if (st.H[Z] == 1 || st.H[Z] == 4 || st.H[Z] == 7 || st.H[Z] == 10)
                    st.dKPA[Z] = 60;
                else if (st.H[Z] == 2 || st.H[Z] == 5 || st.H[Z] == 8 || st.H[Z] == 11)
                    st.dKPA[Z] = 30;
                else if (st.H[Z] == 3 || st.H[Z] == 6 || st.H[Z] == 9 || st.H[Z] == 12)
                    st.dKPA[Z] = 15;
            }

            // 6. Dreskan Bal
            for (Z = 2; Z <= 8; Z++)
            {
                ctx.dX = FNFR(ctx.dPltS[Z]) * 100.0;
                if (Z == 2 || Z == 4 || Z == 6)
                {
                    if (ctx.dX <= 10) st.dDRB[Z] = 15;
                }
                else if (Z == 5 || Z == 8)
                {
                    if (ctx.dX > 10 && ctx.dX <= 20) st.dDRB[Z] = 15;
                }
                else if (Z == 3 || Z == 7)
                {
                    if (ctx.dX > 20 && ctx.dX <= 30) st.dDRB[Z] = 15;
                }
            }

            // Sathan Bal
            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
            {
                st.dSthanBal[st.iPlt] = st.dUchaBal[st.iPlt] + st.dSptVrgTotBl[st.iPlt] +
                    st.dYAB[st.iPlt] + st.dKPA[st.iPlt] + st.dDRB[st.iPlt];
            }

            // 7. Dig Bal
            for (Z = 2; Z <= 8; Z++)
            {
                if (Z == 2 || Z == 4) ctx.dY = ctx.dBhavSpasta[4 * 2];
                else if (Z == 3 || Z == 7) ctx.dY = ctx.dBhavSpasta[10 * 2];
                else if (Z == 5 || Z == 6) ctx.dY = ctx.dBhavSpasta[7 * 2];
                else if (Z == 8) ctx.dY = ctx.dBhavSpasta[2];
                st.dDIB[Z] = PksBalEtc(ctx.dPlt[Z], ctx.dY);
            }

            // 8. Nut-Unnat Bal
            dArdhRatriHm = (dDinmanHm + dRatriManHm) / 2.0;
            for (Z = 2; Z <= 8; Z++)
            {
                st.dNutUnatBal[Z] = FNR(ctx.dBirthIstKalGp - (dArdhRatriHm * 2.5), 60.0);
                if (st.dNutUnatBal[Z] > 30.0)
                    st.dNutUnatBal[Z] = (60.0 - st.dNutUnatBal[Z]) * 2.0;
                else
                    st.dNutUnatBal[Z] = st.dNutUnatBal[Z] * 2.0;

                if (Z == 3 || Z == 4 || Z == 8)
                    st.dNutUnatBal[Z] = 60.0 - st.dNutUnatBal[Z];
            }
            st.dNutUnatBal[5] = 60.0;

            // 9. Paksha Bal
            ctx.dX = PksBalEtc(ctx.dPlt[3], ctx.dPlt[2]);
            st.dPaksaBal[2] = 60.0 - ctx.dX;
            st.dPaksaBal[3] = ctx.dX;
            st.dPaksaBal[4] = 60.0 - ctx.dX;
            st.dPaksaBal[5] = ctx.dX;
            st.dPaksaBal[6] = ctx.dX;
            st.dPaksaBal[7] = ctx.dX;
            st.dPaksaBal[8] = 60.0 - ctx.dX;

            // 10. TriBhag Bal
            st.dDNB[6] = 60.0;
            if (ctx.dBirthIstKalGp > (dDinmanHm * 2.5))
            {
                st.dTriBhagRatri = (ctx.dBirthIstKalGp - (dDinmanHm * 2.5)) / (dRatriManHm * 2.5) * 3.0;
                if (st.dTriBhagRatri < 1) st.dDNB[2] = 60.0;
                else if (st.dTriBhagRatri < 2) st.dDNB[7] = 60.0;
                else if (st.dTriBhagRatri < 3) st.dDNB[4] = 60.0;
            }
            else
            {
                st.dTriBhagDin = ctx.dBirthIstKalGp / (dDinmanHm * 2.5) * 3.0;
                if (st.dTriBhagDin < 1) st.dDNB[5] = 60.0;
                else if (st.dTriBhagDin < 2) st.dDNB[2] = 60.0;
                else if (st.dTriBhagDin < 3) st.dDNB[8] = 60.0;
            }

            // 11. Abda-bal
            st.iVarsPati = VbCInt(FNR(VbFix((ctx.dJDFsr - 818.0) / 360.0) * 3.0, 7.0) + 2.0);
            if (st.iVarsPati >= 1 && st.iVarsPati <= 7) st.dISB_V[st.iVarsPati + 1] = 15.0;

            // 12. Maas Bal
            st.iMaspati = (int)(FNTGR(FNR(VbFix((ctx.dJDFsr - 818.0) / 30.0) * 2.0, 7.0) + 2.0));
            if (st.iMaspati >= 1 && st.iMaspati <= 7) st.dISB_M[st.iMaspati + 1] = 30.0;

            // 13. Vaar Bal
            if (ctx.iVaarAnkHindu >= 1 && ctx.iVaarAnkHindu <= 7) st.dISB_D[ctx.iVaarAnkHindu + 1] = 45.0;

            // 14. Hora Swami Bal
            if (ctx.dBirthIstKalGp < (dDinmanHm * 2.5))
                ctx.iX = (int)FNTGR(ctx.dBirthIstKalGp / (dDinmanHm * 2.5) * 12.0);
            else
                ctx.iX = 12 + (int)FNTGR(ctx.dBirthIstKalGp / 60.0 - (dDinmanHm * 2.5)) * 12;

            st.iHoraPati = iFNR(ctx.iX * 5 + ctx.iVaarAnkHindu + 1, 7) - 1;
            if (st.iHoraPati < 1) st.iHoraPati += 7;
            if (st.iHoraPati >= 1 && st.iHoraPati <= 7) st.dISB_H[st.iHoraPati + 1] = 60.0;

            for (Z = 2; Z <= 8; Z++)
                st.dISB[Z] = st.dISB_V[Z] + st.dISB_M[Z] + st.dISB_D[Z] + st.dISB_H[Z];

            // 15. Ayan Bal
            ctx.dX = FNDG(ctx, 23.27);
            for (Z = 2; Z <= 8; Z++)
            {
                if (Z == 2 || Z == 7 || Z == 8)
                {
                    st.dAyanBal[Z] = 60.0 * (ctx.dX - ctx.dDCL[Z]) / (ctx.dX * 2.0);
                    st.dAyanBal[Z] = FNR(st.dAyanBal[Z], 60.0);
                }
                else
                {
                    st.dAyanBal[Z] = 60.0 * (ctx.dX + ctx.dDCL[Z]) / (ctx.dX * 2.0);
                    st.dAyanBal[Z] = FNR(st.dAyanBal[Z], 60.0);
                }
            }

            // Kaal Bal
            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
            {
                st.KalaBal[st.iPlt] = st.dDIB[st.iPlt] + st.dNutUnatBal[st.iPlt] +
                    st.dPaksaBal[st.iPlt] + st.dDNB[st.iPlt] +
                    st.dISB[st.iPlt] + st.dAyanBal[st.iPlt] + st.dVijayiBal[st.iPlt];
            }

            // 17. Chesta Bal
            double dAyanamsa1 = ctx.dAyanamsa;
            var dPlt1 = new double[11];
            for (Z = 1; Z <= 10; Z++) dPlt1[Z] = ctx.dPlt[Z];

            Mean_Planets(ctx, st, ctx.dJDF);

            ctx.dAyanamsa = dAyanamsa1;
            for (Z = 1; Z <= 10; Z++) ctx.dPlt[Z] = dPlt1[Z];

            st.dCHB[2] = st.dAyanBal[2];
            st.dCHB[3] = st.dPaksaBal[3];
            for (Z = 4; Z <= 8; Z++)
            {
                if (Z == 4 || Z == 6 || Z == 8)
                {
                    ctx.dX = (ctx.dMeanPlanet[Z] + ctx.dPlt[Z]) / 2.0;
                    ctx.dX -= ctx.dMeanPlanet[2];
                    ctx.dX = FNR(ctx.dX, 360.0);
                }
                else
                {
                    ctx.dX = (ctx.dMeanPlanet[2] + ctx.dPlt[Z]) / 2.0;
                    ctx.dX = FNR(ctx.dX - ctx.dMeanPlanet[Z], 360.0);
                }
                st.dCHB[Z] = PksBalEtc(ctx.dX, 180.0);
            }

            // 18. Naisargic Bal
            st.dNsrgikBal[2] = 60.0;
            st.dNsrgikBal[3] = 60.0 * 6.0 / 7.0;
            st.dNsrgikBal[4] = 60.0 * 2.0 / 7.0;
            st.dNsrgikBal[5] = 60.0 * 3.0 / 7.0;
            st.dNsrgikBal[6] = 60.0 * 4.0 / 7.0;
            st.dNsrgikBal[7] = 60.0 * 5.0 / 7.0;
            st.dNsrgikBal[8] = 60.0 / 7.0;

            for (Z = 2; Z <= 8; Z++)
            {
                st.dSadBalTot[Z] = st.dDrstiBalOnGr[Z] + st.dUchaBal[Z] + st.dDIB[Z] + st.dAyanBal[Z] +
                    st.dCHB[Z] + st.dPaksaBal[Z] + st.dDRB[Z] + st.dDNB[Z] +
                    st.dKPA[Z] + st.dYAB[Z] + st.dISB[Z] + st.dNsrgikBal[Z] +
                    st.dNutUnatBal[Z] + st.dSptVrgTotBl[Z];
            }

            // 19. Misc. Bala
            st.dMadhmGati[2] = 59.13666667;
            st.dMadhmGati[3] = 790.5833333;
            st.dMadhmGati[4] = 31.44166667;
            st.dMadhmGati[5] = 245.54;
            st.dMadhmGati[6] = 4.985;
            st.dMadhmGati[7] = 96.12833333;
            st.dMadhmGati[8] = 2.031666667;

            for (Z = 2; Z <= 8; Z++)
            {
                if (ctx.dGati[Z] < st.dMadhmGati[Z]) st.dGatiBal[Z] = 7.5;
                else if (ctx.dGati[Z] > st.dMadhmGati[Z]) st.dGatiBal[Z] = 60.0 * 0.75;
                else if (ctx.dGati[Z] == 0) st.dGatiBal[Z] = 0;
            }

            for (Z = 2; Z <= 8; Z++)
            {
                if (Z != 2 && Z != 3)
                    st.dVakriBal[Z] = ctx.iVM[Z] == 1 ? 60.0 : 60.0 * 0.5;
            }

            for (Z = 4; Z <= 8; Z++)
            {
                st.dVikalBal[Z] = ctx.iUA[Z] == 1 ? 60.0 * 0.25 : 60.0;
                ctx.dX = ctx.dPlt[Z] > ctx.dPlt[3] ? ctx.dPlt[Z] - ctx.dPlt[3] : ctx.dPlt[3] - ctx.dPlt[Z];
                st.dSmagamBal[Z] = ctx.dX < 0.25 ? 60.0 * 0.5 : 0;
            }

            // 20. Ucha Rashmi
            ctx.dX = 0; ctx.dY = 0;
            for (Z = 2; Z <= 8; Z++)
            {
                ctx.dX = FNR(ctx.dPlt[Z] - st.iNeechAns[Z], 360.0);
                if (ctx.dX > 180) ctx.dX = 360.0 - ctx.dX;
                double uchSign = Math.Floor(ctx.dX / 30.0);
                double uchDegInSign = ctx.dX - uchSign * 30.0;
                st.dUchRsmi[Z] = (uchSign + 2.0) + (uchDegInSign * 2.0) / 60.0;
            }

            // 21. Chesta Kendra
            for (Z = 2; Z <= 8; Z++)
            {
                if (Z == 2 || Z == 3)
                {
                    ctx.dX = (ctx.dMeanPlanet[Z] - ctx.dPlt[Z]) / 2.0 + ctx.dAyanamsa + 90.0;
                    st.dChstaKndr[Z] = FNR(360.0 - ctx.dX, 360.0);
                }
                else
                {
                    ctx.dX = FNR(ctx.dMeanPlanet[Z] - ctx.dPlt[Z], 360.0) / 2.0 + ctx.dMeanPlanet[Z];
                    st.dChstaKndr[Z] = FNR(ctx.dX - ctx.dShighroch[Z], 360.0);
                }
                st.dChstaBlPr[Z] = st.dChstaKndr[Z] / 3.0;
            }

            // 22. Chesta Rashmi
            ctx.dY = 0;
            for (Z = 2; Z <= 8; Z++)
            {
                ctx.dX = FNR(ctx.dPlt[Z] - st.dChstaKndr[Z], 360.0);
                if (ctx.dX > 180) ctx.dX = 360.0 - ctx.dX;
                double chSign = Math.Floor(ctx.dX / 30.0);
                double chDegInSign = ctx.dX - chSign * 30.0;
                st.dChstaRsmi[Z] = (chSign + 2.0) + (chDegInSign * 2.0) / 60.0;
            }

            // 23. Shubh-Ashubha Rashmi
            for (Z = 2; Z <= 8; Z++)
            {
                st.dS_Rsmi[Z] = (st.dUchRsmi[Z] + st.dChstaRsmi[Z]) / 2.0;
                st.dA_Rsmi[Z] = 480.0 - st.dS_Rsmi[Z];
            }

            // 24. Ishta-Kashta
            for (Z = 2; Z <= 8; Z++)
            {
                st.dIstKst_I[Z] = Math.Sqrt(st.dUchaBal[Z] * st.dCHB[Z]);
                st.dIstKst_K[Z] = Math.Sqrt((60.0 - st.dUchaBal[Z]) * (60.0 - st.dCHB[Z]));
            }

            // 25. Bhava-Bala
            double dBM1 = ctx.dPlt[1];
            double dBM4 = FNR(ctx.dPlt[11] + 180.0, 360.0);
            double dBM7 = FNR(ctx.dPlt[1] + 180.0, 360.0);
            double dBM10 = ctx.dPlt[11];

            for (Z = 1; Z <= 12; Z++)
            {
                double b = ctx.dBhavSpasta[Z * 2];
                if (b <= 60 || (b > 120 && b <= 150) || (b > 255 && b <= 285))
                    ctx.dX = FNR(b - dBM4, 360.0);
                else if ((b > 60 && b <= 90) || (b > 150 && b <= 210) || (b > 240 && b <= 255) || (b > 300 && b <= 330))
                    ctx.dX = FNR(b - dBM7, 360.0);
                else if (b > 210 && b <= 240)
                    ctx.dX = FNR(b - dBM1, 360.0);
                else if ((b > 90 && b <= 120) || (b > 285 && b <= 300) || (b > 330 && b <= 360))
                    ctx.dX = FNR(b - dBM10, 360.0);

                if (ctx.dX > 180) ctx.dX = 360.0 - ctx.dX;
                st.dDishaBhavBal[Z] = ctx.dX / 3.0;
            }

            ctx.iRasi[1] = (int)(FNTGR(ctx.dPltS[1]) + 1);
            st.iRL[1] = 4; st.iRL[2] = 7; st.iRL[3] = 5; st.iRL[4] = 3; st.iRL[5] = 2; st.iRL[6] = 5;
            st.iRL[7] = 7; st.iRL[8] = 4; st.iRL[9] = 6; st.iRL[10] = 8; st.iRL[11] = 8; st.iRL[12] = 6;
            st.iRL[13] = 4; st.iRL[14] = 7; st.iRL[15] = 5; st.iRL[16] = 3; st.iRL[17] = 2; st.iRL[18] = 5;
            st.iRL[19] = 7; st.iRL[20] = 4; st.iRL[21] = 6; st.iRL[22] = 8; st.iRL[23] = 8; st.iRL[24] = 6;

            for (Z = 1; Z <= 12; Z++)
            {
                st.iHL[Z] = st.iRL[ctx.iRasi[1] + Z - 1];
                st.dBhves_Bl[Z] = st.dSptVrgTotBl[st.iHL[Z]];
            }

            BhavDristi_Bal(ctx, st);

            double dDMx = dDinmanHm * 2.5;
            double dRMx = dRatriManHm * 2.5;
            string sDayNgtSdy;
            if (ctx.dBirthIstKalGp > 58)
            {
                sDayNgtSdy = "Sandhya";
                ctx.dX = 60.0 - (Math.Abs(ctx.dBirthIstKalGp - 59.0) * 60.0);
            }
            else if (ctx.dBirthIstKalGp > dDMx && ctx.dBirthIstKalGp < (dDMx + 2.0))
            {
                sDayNgtSdy = "Sandhya";
                ctx.dX = 60.0 - (Math.Abs(ctx.dBirthIstKalGp - (dDMx + 1.0)) * 60.0);
            }
            else if (ctx.dBirthIstKalGp > (dDMx + 2.0) && ctx.dBirthIstKalGp <= 58)
            {
                sDayNgtSdy = "Night";
                ctx.dY = dDMx + dRMx / 2.0;
                ctx.dX = 60.0 - ((Math.Abs(ctx.dBirthIstKalGp - ctx.dY) / ((dRMx - 4.0) / 2.0)) * 60.0);
            }
            else
            {
                sDayNgtSdy = "Day";
                ctx.dY = dDMx / 2.0;
                ctx.dX = 60.0 - ((Math.Abs(ctx.dBirthIstKalGp - ctx.dY) / ctx.dY) * 60.0);
            }

            st.HsDyNgtSndBal[0] = 60.0;
            for (int Hs24 = 1; Hs24 <= 23; Hs24 += 2)
            {
                int iHsNum = (int)(FNTGR(Hs24 / 2.0) + 1);
                ctx.iX = (int)(FNTGR(FNQ(ctx.dBhavSpasta[Hs24]) + 1));

                if (sDayNgtSdy == "Day" && (ctx.iX == 3 || ctx.iX == 5 || ctx.iX == 6 || ctx.iX == 7 || ctx.iX == 8 || ctx.iX == 11))
                    st.HsDyNgtSndBal[iHsNum] = st.HsDyNgtSndBal[0];
                else if (sDayNgtSdy == "Sandhya" && ctx.iX == 12)
                    st.HsDyNgtSndBal[iHsNum] = st.HsDyNgtSndBal[0];
                else if (sDayNgtSdy == "Night" && (ctx.iX == 1 || ctx.iX == 2 || ctx.iX == 4 || ctx.iX == 10 || ctx.iX == 9))
                    st.HsDyNgtSndBal[iHsNum] = st.HsDyNgtSndBal[0];
            }

            for (int Hs = 1; Hs <= 12; Hs++)
            {
                for (Z = 2; Z <= 8; Z++)
                {
                    if (ctx.iHsOfPlt[Z] == Hs)
                    {
                        switch (Z)
                        {
                            case 2: st.dMaMeJpStBalInHs[Hs] -= 60; break;
                            case 4: st.dMaMeJpStBalInHs[Hs] -= 60; break;
                            case 5: st.dMaMeJpStBalInHs[Hs] += 60; break;
                            case 6: st.dMaMeJpStBalInHs[Hs] += 60; break;
                            case 8: st.dMaMeJpStBalInHs[Hs] -= 60; break;
                        }
                    }
                }
            }

            for (int Hs = 1; Hs <= 12; Hs++)
            {
                st.dBhv_Bl_Tot[Hs] = st.dSadBalTot[st.iHL[Hs]] +
                    st.dDishaBhavBal[Hs] + st.dDrstiBhavBal[Hs] +
                    st.HsDyNgtSndBal[Hs] + st.dMaMeJpStBalInHs[Hs];
            }

            // Copy summary strengths back into AstroContext so HoroscopeBoard & Yogas can read them without changing behavior
            for (Z = 2; Z <= 8; Z++)
            {
                ctx.dShadbalaVirupas[Z] = st.dSadBalTot[Z];
                ctx.dShadbalaRupa[Z] = st.dSadBalTot[Z] / 60.0;
                double reqRupa = VbCDbl(Choose(Z - 1, 6.5, 6.0, 5.0, 7.0, 6.5, 5.5, 5.0));
                ctx.dShadbalaPercent[Z] = reqRupa > 0.0 ? (ctx.dShadbalaRupa[Z] / reqRupa) * 100.0 : 0.0;
                ctx.dIshtaBala[Z] = st.dIstKst_I[Z];
                ctx.dKashtaBala[Z] = st.dIstKst_K[Z];
            }
            for (int Hs = 1; Hs <= 12; Hs++)
                ctx.dBhavaBalaTotal[Hs] = st.dBhv_Bl_Tot[Hs];

            Printing_GrahBalasEtc(ctx, st);
        }

        private static void Printing_GrahBalasEtc(AstroContext ctx, State st)
        {
            string sDesc, sLine2, sLine3;

            ctx.iLM = 10;
            ctx.iDescM = 15;
            st.iSp = 3;
            st.iSp1 = 10;
            ctx.iLnl = 82;

            PrintTopMargin6Rows(ctx);
            PrintTxtCentered50(ctx, "VARIOUS BALA-RELATED FEATURES OF GRAHAS");

            Print_Title_and_Line_of_7plts(ctx, "DRIGA BALA OF GRAHAS");
            for (st.iRow = 2; st.iRow <= 11; st.iRow++)
            {
                st.sLine = "";
                sDesc = Left(Choose(st.iRow, "", "Surya", "Chandra", "Mangla", "Budha", "Guru",
                    "Shukra", "Shani", "Dristi Pind", "Bala (Parasar)", "Bala (Others)") + Space(ctx.iDescM), ctx.iDescM);

                if (st.iRow >= 2 && st.iRow <= 8)
                {
                    for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dDrsti[st.iPlt, st.iRow]);
                }
                else if (st.iRow == 9)
                {
                    tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
                    for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dDrstiBalOnGr[st.iPlt]);
                }
                else if (st.iRow == 10)
                {
                    for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dDrstiBalOnGr[st.iPlt] / 4.0);
                }
                else if (st.iRow == 11)
                {
                    for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
                    {
                        if (st.iPlt == 6 || st.iPlt == 7)
                            st.sLine += Space(st.iSp) + Kla(ctx, st.dDrstiBalOnGr[st.iPlt]);
                        else
                            st.sLine += Space(st.iSp) + Kla(ctx, st.dDrstiBalOnGr[st.iPlt] / 4.0);
                    }
                }
                tt(ctx, Space(ctx.iLM) + sDesc + Mid(st.sLine, 4));
            }
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));

            Print_Title_and_Line_of_7plts(ctx, "SAPTA VARGA BAL OF GRAHAS (in Vimshopaka or Viswas)");
            for (int i7Vrg = 1; i7Vrg <= 11; i7Vrg++)
            {
                if (i7Vrg == 4 || i7Vrg == 7) continue;
                st.sLine = "";
                sDesc = Left(Choose(i7Vrg, "Rasi", "Hora", "Dreskana", "xChaturthamsa", "Saptamsa", "Navamsa", "xDasmamsa", "Dwadsamsa", "Trisamsa", "Bal Yog", "Vimshopak Bala") + Space(ctx.iDescM), ctx.iDescM);

                if (i7Vrg >= 1 && i7Vrg <= 9)
                {
                    for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dSptVgBl[i7Vrg, st.iPlt]);
                }
                else if (i7Vrg == 10)
                {
                    tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
                    for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dSptVrgTotBl[st.iPlt]);
                }
                else if (i7Vrg == 11)
                {
                    for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dSptVrgTotBl[st.iPlt] / 60.0 * 20.0);
                }
                tt(ctx, Space(ctx.iLM) + sDesc + Mid(st.sLine, 4));
            }
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));

            Print_Title_and_Line_of_7plts(ctx, "DETAIL & OTHER FEATURES OF GRAHA BALA");
            for (st.iRow = 1; st.iRow <= 11; st.iRow++)
            {
                st.sLine = "";
                sDesc = Left(Choose(st.iRow, "Abda Bala", "Masa Bala", "Vara Bala", "Hora Bala", "Ucha Rashmi",
                    "Chesta Kender", "Chesta Rasmi", "Gati Bala", "Gati(Vkr)Bal", "Vikal(Ast)Bal", "Smagam Bala") + Space(ctx.iDescM), ctx.iDescM);
                switch (st.iRow)
                {
                    case 1: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dISB_V[st.iPlt]); break;
                    case 2: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dISB_M[st.iPlt]); break;
                    case 3: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dISB_D[st.iPlt]); break;
                    case 4: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dISB_H[st.iPlt]); break;
                    case 5: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dUchRsmi[st.iPlt]); break;
                    case 6: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dChstaKndr[st.iPlt]); break;
                    case 7: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dChstaRsmi[st.iPlt]); break;
                    case 8: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dGatiBal[st.iPlt]); break;
                    case 9: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dVakriBal[st.iPlt]); break;
                    case 10: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dVikalBal[st.iPlt]); break;
                    case 11: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dSmagamBal[st.iPlt]); break;
                }
                tt(ctx, Space(ctx.iLM) + sDesc + Mid(st.sLine, 4));
            }
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            tt(ctx, Space(ctx.iLM) + "NOTE:-Bala of Vakra Graha is 60 Virupas & Margi's 30.");
            tt(ctx, Space(ctx.iLM) + "Gati Bala of Stambha(stationery)'s 0, Mand 7.5 & Sheeghar 45.");
            tt(ctx, Space(ctx.iLM) + "Mandtar & Sheeghartar Gaties having negligible change are not taken into account.");
            Print_NewPage(ctx);

            PrintTopMargin6Rows(ctx);
            Print_Title_and_Line_of_7plts(ctx, "SHADA-BALA OF GRAHAS");
            for (int iBal = 1; iBal <= 17; iBal++)
            {
                st.sLine = "";
                sDesc = Left(Choose(iBal, "  UCHCHA", "  SAPTVARGA", "  OJAYUGMA", "  KENDRA", "  DREKKANA", "1.STHANA", "2.DIG",
                    "  NATONNATA", "  PAKSHA", "  DIVA3BHAGA", "  ISHA", "  AYANA", "  VIJAYEE", "3.KALA", "4.CHESTA", "5.NAISARGA",
                    "6.DRISTI") + Space(ctx.iDescM), ctx.iDescM);

                switch (iBal)
                {
                    case 1: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dUchaBal[st.iPlt]); break;
                    case 2: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dSptVrgBal[st.iPlt]); break;
                    case 3: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dYAB[st.iPlt]); break;
                    case 4: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dKPA[st.iPlt]); break;
                    case 5: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dDRB[st.iPlt]); break;
                    case 6: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dSthanBal[st.iPlt]); break;
                    case 7: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dDIB[st.iPlt]); break;
                    case 8: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dNutUnatBal[st.iPlt]); break;
                    case 9: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dPaksaBal[st.iPlt]); break;
                    case 10: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dDNB[st.iPlt]); break;
                    case 11: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dISB[st.iPlt]); break;
                    case 12: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dAyanBal[st.iPlt]); break;
                    case 13: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dVijayiBal[st.iPlt]); break;
                    case 14: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.KalaBal[st.iPlt]); break;
                    case 15: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dCHB[st.iPlt]); break;
                    case 16: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dNsrgikBal[st.iPlt]); break;
                    case 17: for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) st.sLine += Space(st.iSp) + Kla(ctx, st.dDrstiBalOnGr[st.iPlt]); break;
                }
                tt(ctx, Space(ctx.iLM) + sDesc + Mid(st.sLine, 4));
                tt(ctx, "");
            }

            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            st.sLine = ""; st.sLine1 = ""; sLine2 = ""; sLine3 = "";
            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
            {
                st.sLine += Space(st.iSp) + Kla(ctx, st.dSadBalTot[st.iPlt]);
                ctx.dX = st.dSadBalTot[st.iPlt] / 60.0;
                st.sLine1 += Space(st.iSp) + Kla(ctx, ctx.dX);
                ctx.dY = VbCDbl(Choose(st.iPlt - 1, 6.5, 6.0, 5.0, 7.0, 6.5, 5.5, 5.0));
                sLine2 += Space(st.iSp) + Kla(ctx, ctx.dY);
                double pct = ctx.dY > 0.0 ? (ctx.dX / ctx.dY) * 100.0 : 0.0;
                sLine3 += Space(st.iSp) + Kla(ctx, pct);
            }

            tt(ctx, Space(ctx.iLM - 1) + "ShadbalaPinda" + st.sLine); tt(ctx, "");
            tt(ctx, Space(ctx.iLM - 1) + "Shadbala Rupa" + st.sLine1); tt(ctx, "");
            tt(ctx, Space(ctx.iLM - 1) + "Min.Reqd.Rupa" + sLine2); tt(ctx, "");
            tt(ctx, Space(ctx.iLM - 1) + "%age Obtained" + sLine3);
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            Print_NewPage(ctx);

            PrintTopMargin6Rows(ctx);
            Print_Title_and_Line_of_7plts(ctx, "BHAVA DRIGA BALA (ASPECT STRENGTH ON HOUSES)");
            for (st.iHs = 1; st.iHs <= 12; st.iHs++)
            {
                st.sLine = "";
                sDesc = Left(Choose(st.iHs, "1st House", "2nd House", "3rd House", "4th House", "5th House", "6th House",
                    "7th House", "8th House", "9th House", "10th House", "11th House", "12th House") + Space(12), 12);
                for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
                {
                    st.sLine += Space(st.iSp) + Kla(ctx, st.dHsDrBlHsGr[st.iHs, st.iPlt]);
                    st.dHsDrBlHsGrTot[st.iHs] += st.dHsDrBlHsGr[st.iHs, st.iPlt];
                }
                tt(ctx, Space(ctx.iLM) + sDesc + st.sLine);
            }
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));

            PrintTxtCentered50(ctx, "TOTAL BHAVA BALA");
            st.sLine = "";
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            for (int z = 1; z <= 12; z++) st.sLine += Ql(Trim(VbCStr(z)), 7);
            tt(ctx, Space(ctx.iLM) + st.sLine);
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));

            for (int iHsBal = 1; iHsBal <= 5; iHsBal++)
            {
                st.sLine = "";
                sDesc = Left(Choose(iHsBal, "Bhavesh Bal", "Disha Bal", "Dristi Bal", "Diva-Ratri-Sandhya Bal", "Vishesh Bal") + Space(23), 23);
                switch (iHsBal)
                {
                    case 1: for (int z = 1; z <= 12; z++) st.sLine += Kla(ctx, st.dBhves_Bl[z]); break;
                    case 2: for (int z = 1; z <= 12; z++) st.sLine += Kla(ctx, st.dDishaBhavBal[z]); break;
                    case 3: for (int z = 1; z <= 12; z++) st.sLine += Kla(ctx, st.dDrstiBhavBal[z]); break;
                    case 4: for (int z = 1; z <= 12; z++) st.sLine += Kla(ctx, st.HsDyNgtSndBal[z]); break;
                    case 5: for (int z = 1; z <= 12; z++) st.sLine += Kla(ctx, st.dMaMeJpStBalInHs[z]); break;
                }
                tt(ctx, Space(ctx.iLM) + sDesc);
                tt(ctx, Space(ctx.iLM) + Mid(st.sLine, 2));
            }

            st.sLine = "";
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            for (int z = 1; z <= 12; z++) st.sLine += Kla(ctx, st.dBhv_Bl_Tot[z]);
            tt(ctx, Space(ctx.iLM - 1) + st.sLine);
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));

            ctx.iLM = 10;
            ctx.iDescM = 15;
            ctx.iSp = 10;
            ctx.iLnl = 82;

            tt(ctx, "");
            Print_Title_and_Line_of_7plts(ctx, "SHUBH-ASHUBHA RASHMI SADHAN");
            st.sLine = ""; st.sLine1 = "";
            for (st.iCol = 2; st.iCol <= 8; st.iCol++)
            {
                st.sLine += Ql(Kla(ctx, st.dS_Rsmi[st.iCol]), ctx.iSp);
                st.sLine1 += Ql(Kla(ctx, st.dA_Rsmi[st.iCol]), ctx.iSp);
            }
            tt(ctx, Space(ctx.iLM) + Ql("Shubh", ctx.iDescM) + st.sLine);
            tt(ctx, Space(ctx.iLM) + Ql("Ashubh", ctx.iDescM) + st.sLine1);
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));

            st.sLine = ""; st.sLine1 = "";
            tt(ctx, "");
            Print_Title_and_Line_of_7plts(ctx, "ISHAT-KASHAT SADHAN");
            for (st.iCol = 2; st.iCol <= 8; st.iCol++)
            {
                st.sLine += Ql(Kla(ctx, st.dIstKst_I[st.iCol]), ctx.iSp);
                st.sLine1 += Ql(Kla(ctx, st.dIstKst_K[st.iCol]), ctx.iSp);
            }
            tt(ctx, Space(ctx.iLM) + Ql("Ishat", ctx.iDescM) + st.sLine);
            tt(ctx, Space(ctx.iLM) + Ql("Kasta", ctx.iDescM) + st.sLine1);
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));

            ctx.Txt = ""; ctx.Txt1 = "";
            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
            {
                if (ctx.iRasi[st.iPlt] == ctx.iSodsVrg[6, st.iPlt])
                    ctx.Txt += " " + ctx.sPltNamFulHin[st.iPlt];

                ctx.dX = (ctx.dPlt[st.iPlt] / 30.0) * 30.0;
                int r = ctx.iRasi[st.iPlt];
                if ((ctx.dX <= 3.333333) && (r == 1 || r == 4 || r == 7 || r == 10))
                    ctx.Txt1 += " " + ctx.sPltNamFulHin[st.iPlt];
                else if ((ctx.dX >= 13.333333 && ctx.dX <= 16.6666667) && (r == 2 || r == 5 || r == 8 || r == 11))
                    ctx.Txt1 += " " + ctx.sPltNamFulHin[st.iPlt];
                else if ((ctx.dX >= 26.66666667) && (r == 3 || r == 6 || r == 9 || r == 12))
                    ctx.Txt1 += " " + ctx.sPltNamFulHin[st.iPlt];
            }

            tt(ctx, ""); tt(ctx, "");
            PrintTxtCentered50(ctx, "VARGOTTAMA GRAHAS");
            tt(ctx, "");
            tt(ctx, Space(ctx.iLM) + "A planet is Vargottama is considered in two ways:-");
            tt(ctx, Space(ctx.iLM) + "1. If in Navamsa kundli, a planet is placed in the same sign in which");
            tt(ctx, Space(ctx.iLM) + "   it is located in Janama Kundli");
            tt(ctx, Space(ctx.iLM) + "2. Longitude of a planet in moveable sign is below 3 Ansha-20 Kala, in");
            tt(ctx, Space(ctx.iLM) + "   immoveable sign >13-20 and <16-40, in mixed >26-40");

            if (ctx.Txt == "")
                tt(ctx, Space(ctx.iLM) + "Vargottama Planet (Method 1 above) : No planet");
            else
                tt(ctx, Space(ctx.iLM) + "Vargottama Planet (Method 1 above) :" + ctx.Txt);

            if (ctx.Txt1 == "")
                tt(ctx, Space(ctx.iLM) + "Vargottama Planet (Method 2 above) : No planet");
            else
                tt(ctx, Space(ctx.iLM) + "Vargottama Planet (Method 2 above) : " + ctx.Txt1);

            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            Print_NewPage(ctx);
        }

        private static void BhavDristi_Bal(AstroContext ctx, State st)
        {
            int iHsNum = 0;
            for (int Drsta = 2; Drsta <= 8; Drsta++)
            {
                for (int Hs24 = 2; Hs24 <= 24; Hs24 += 2)
                {
                    iHsNum += 1;
                    double dDiff = FNR(ctx.dBhavSpasta[Hs24] - ctx.dPlt[Drsta], 360.0);
                    double dDrstiBlHs = 0;

                    if (dDiff > 30 && dDiff < 300)
                    {
                        if (dDiff > 180) dDrstiBlHs = (300.0 - dDiff) / 2.0;
                        else if (dDiff > 150) dDrstiBlHs = (dDiff - 150.0) * 2.0;
                        else if (dDiff > 120) dDrstiBlHs = 150.0 - dDiff;
                        else if (dDiff > 90) dDrstiBlHs = (120.0 - dDiff) / 2.0 + 30.0;
                        else if (dDiff > 60) dDrstiBlHs = (dDiff - 60.0) + 15.0;
                        else if (dDiff > 30) dDrstiBlHs = (dDiff - 30.0) / 2.0;

                        if (dDiff < 150 || dDiff > 180)
                        {
                            if ((Drsta == 4) && ((dDiff > 90 && dDiff < 120) || (dDiff > 210 && dDiff < 240))) dDrstiBlHs += 15.0;
                            if ((Drsta == 6) && ((dDiff > 120 && dDiff < 250) || (dDiff > 240 && dDiff < 270))) dDrstiBlHs += 30.0;
                            if ((Drsta == 8) && ((dDiff > 60 && dDiff < 90) || (dDiff > 270 && dDiff < 300))) dDrstiBlHs += 45.0;
                        }

                        if (Drsta == 2 || Drsta == 4 || Drsta == 8) dDrstiBlHs *= -1.0;

                        if (Drsta == 5 || Drsta == 6)
                        {
                            st.dDrstiBhavBal[iHsNum] += dDrstiBlHs;
                            st.dHsDrBlHsGr[iHsNum, Drsta] = dDrstiBlHs;
                        }
                        else
                        {
                            st.dDrstiBhavBal[iHsNum] += dDrstiBlHs / 4.0;
                            st.dHsDrBlHsGr[iHsNum, Drsta] = dDrstiBlHs / 4.0;
                        }
                    }
                }
                iHsNum = 0;
            }
        }

        private static void Mean_Planets(AstroContext ctx, State st, double dJDFx)
        {
            for (int Z = 2; Z <= 9; Z++)
            {
                double dMeanP = 0, dP = 1;
                switch (Z)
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
                if (Z == 9)
                    ctx.dMeanPlanet[Z] = FNR(-1.0 * FNFR(dJDFx / dP) * 360.0 + dMeanP, 360.0);
                else
                    ctx.dMeanPlanet[Z] = FNR(FNFR(dJDFx / dP) * 360.0 + dMeanP, 360.0);
                ctx.Txt = ctx.sPltNamFulHin[Z] + "  " + RAKV(ctx, FNQ(ctx.dMeanPlanet[Z]));
            }

            Sheeghroch(ctx, dJDFx);
            Kepler(ctx, st, dJDFx);
        }

        private static void Sheeghroch(AstroContext ctx, double dJDFx)
        {
            double dW = 0, dY = 0, dZ = 0;

            ctx.dShighroch[4] = ctx.dMeanPlanet[2];
            ctx.dShighroch[6] = ctx.dMeanPlanet[2];
            ctx.dShighroch[8] = ctx.dMeanPlanet[2];

            ctx.dX = 0;
            ctx.Txt = VbCStr(Math.Round(dJDFx, 0));
            for (int Z = Len(ctx.Txt) - 1; Z >= 0; Z--)
            {
                ctx.iX = VbCInt(Mid(ctx.Txt, Len(ctx.Txt) - Z, 1));
                if (ctx.iX == 0) continue;
                switch (Z + 1)
                {
                    case 1:
                        dW = VbCDbl(Choose(ctx.iX, 4.09, 8.14, 12.28, 16.37, 20.46, 24.55, 28.65, 32.74, 36.83));
                        dY = VbCDbl(Choose(ctx.iX, 1.6, 3.2, 4.81, 6.41, 8.01, 9.61, 11.21, 12.82, 14.42));
                        break;
                    case 2:
                        dW = VbCDbl(Choose(ctx.iX, 40.92, 81.84, 122.77, 163.69, 204.62, 245.54, 286.46, 327.38, 8.31));
                        dY = VbCDbl(Choose(ctx.iX, 16.02, 32.04, 48.06, 64.09, 80.11, 96.13, 112.15, 128.17, 144.19));
                        break;
                    case 3:
                        dW = VbCDbl(Choose(ctx.iX, 49.23, 98.46, 147.69, 196.93, 246.16, 295.39, 344.62, 33.85, 83.09));
                        dY = VbCDbl(Choose(ctx.iX, 160.21, 320.43, 120.64, 280.86, 81.07, 241.29, 41.5, 210.72, 1.93));
                        break;
                    case 4:
                        dW = VbCDbl(Choose(ctx.iX, 132.32, 264.64, 36.95, 169.27, 301.59, 73.91, 206.34, 338.5, 110.86));
                        dY = VbCDbl(Choose(ctx.iX, 162.15, 324.29, 126.44, 288.59, 90.73, 252.88, 55.02, 217.17, 19.32));
                        break;
                    case 5:
                        dW = VbCDbl(Choose(ctx.iX, 243.18, 126.36, 9.54, 252.72, 135.9, 19.08, 262.26, 145.44, 28.63));
                        dY = VbCDbl(Choose(ctx.iX, 181.46, 2.93, 184.39, 5.86, 187.32, 8.78, 190.25, 11.71, 193.18));
                        break;
                }
                ctx.dX += dW;
                dZ += dY;
            }

            dW = FNFR(dJDFx);
            ctx.dX += dW * 4.09;
            dZ += dW * 1.6;

            ctx.dX += 164.0;
            ctx.iX = (int)FNTGR(VbInt(dJDFx / 365.25));
            ctx.dX += 6.67 - 0.00133 * ctx.iX;
            ctx.dX = FNR(ctx.dX, 360.0);

            dZ += 328.51;
            dZ += 5.0 - 0.001 * ctx.iX;
            dZ = FNR(dZ, 360.0);

            ctx.dShighroch[5] = ctx.dX;
            ctx.dShighroch[7] = dZ;
        }

        private static double[] Kepler(AstroContext ctx, State st, double dJDFx)
        {
            var MP = new double[9];
            var M1X_d = new double[9];
            var MAP = new double[9];
            var dAry = new double[9];
            double M_d = 0, M1_d = 0, M2_d = 0, M3_d = 0;
            double P_d = 0, P1_d = 0, P2_d = 0, P3_d = 0;
            double K_d = 0, K1_d = 0, K2_d = 0, K3_d = 0;
            double L_d = 0, L1_d = 0, L2_d = 0, L3_d = 0;
            double N_d = 0, N1_d = 0, N2_d = 0, N3_d = 0;
            double Q_d = 0;
            double DHL = 0, dR = 0;

            double dRahMean = FNR(259.2097527 - 1934.138634 * dJDFx / 36525.0, 360.0) + 7.48 / 3600.0 * Math.Pow(dJDFx / 36525.0, 2);
            ctx.dAyanamsa = 22.462056 + dJDFx / 26163.259 - 17.23 / 3600.0 * FNSN(dRahMean) + 0.21 / 3600.0 * FNSN(2.0 * dRahMean) - 3.142 / 3600.0;

            double dJuliYr = dJDFx / 36525.0;
            double MSNQQ_d = 279.2038555 + (129602768.13 / 3600.0) * dJuliYr + 1.089 / 3600.0 * dJuliYr * dJuliYr;
            double MSAQQ_d = 357.9830444 + (129596579.1 / 3600.0) * dJuliYr - (0.541 / 3600.0) * dJuliYr * dJuliYr - (0.012 / 3600.0) * dJuliYr * dJuliYr * dJuliYr;
            double RHUQQ_d = 259.2097527 - (6962911.23 / 3600.0) * dJuliYr + 7.48 / 3600.0 * dJuliYr * dJuliYr;
            double ABBQQ_d = (-20.5 - 0.34 * FNCS(MSAQQ_d)) / 3600.0;
            double NUTQQ_d = (-1.27 * FNSN(2.0 * MSNQQ_d) + 0.13 * FNSN(MSAQQ_d) - 0.05 * FNSN(3.0 * MSNQQ_d + 79.0) - 17.23 * FNSN(RHUQQ_d) + 0.21 * FNSN(2.0 * RHUQQ_d)) / 3600.0;

            double MQQ_d = FNR(MSAQQ_d, 360.0);
            double XQQ_d = 6910.057 * FNSN(MQQ_d) + 72.338 * FNSN(2.0 * MQQ_d) + 1.054 * FNSN(3.0 * MQQ_d) + 0.018 * FNSN(4.0 * MQQ_d);
            double XLQQ_d = -17.24 * (dJuliYr + 0.003 * dJuliYr * dJuliYr) * FNSN(MQQ_d) - 0.361 * dJuliYr * FNSN(2.0 * MQQ_d);
            double dNutationAyan = XLQQ_d;

            XQQ_d = (XQQ_d + XLQQ_d) / 3600.0;
            double YQQ_d = MSNQQ_d + XQQ_d;

            double PSLQQ_d = 6.4 * FNSN(231.19 + 20.2 * dJuliYr) + (1.882 - 0.016 * dJuliYr) * FNSN(57.24 + 150.27 * dJuliYr) + 0.266 * FNSN(31.8 + 119.0 * dJuliYr) + 0.202 * FNSN(315.6 + 893.0 * dJuliYr);
            double VQQ_d = FNDG(ctx, 62.4544361) + (81066394.75 / 3600.0) * dJuliYr + (0.02581 / 3600.0) * dJuliYr * dJuliYr;
            double QVQQ_d = VQQ_d + 180.0;
            double PSVQQ_d = 4.84 * FNSN(QVQQ_d) - 5.53 * FNSN(2.0 * QVQQ_d) - 0.67 * FNSN(3.0 * QVQQ_d) - 0.21 * FNSN(4.0 * QVQQ_d)
                - 0.12 * FNSN(2.0 * QVQQ_d + MSAQQ_d) - 2.5 * FNSN(MSAQQ_d + 12.0 - 2.0 * QVQQ_d) - 1.56 * FNSN(MSAQQ_d + 12.0 - 3.0 * QVQQ_d)
                + 0.14 * FNSN(MSAQQ_d + 12.0 - 4.0 * QVQQ_d) - 1.02 * FNSN(2.0 * MSAQQ_d + 40.0 - 3.0 * QVQQ_d)
                - 0.15 * FNSN(2.0 * MSAQQ_d + 40.0 - 4.0 * QVQQ_d) + 0.12 * FNSN(2.0 * MSAQQ_d + 40.0 - 5.0 * QVQQ_d) - 0.15 * FNSN(MSAQQ_d + 56.0 - 5.0 * QVQQ_d);

            double QJQQ_d = 180.0 - FNDG(ctx, 41.114619) - (118672080.98 / 3600.0) * dJuliYr + 0.11613 * dJuliYr * dJuliYr;
            double PSJQQ_d = 7.21 * FNSN(QJQQ_d - 1.083333) - 2.73 * FNSN(12.0 * QJQQ_d - 0.25) - 0.16 * FNSN(3.0 * QJQQ_d + 4.85)
                + 2.6 * FNSN(QJQQ_d + MSAQQ_d + 85.7667) - 1.67 * FNSN(2.0 * QJQQ_d + MSAQQ_d - 22.6)
                - 0.56 * FNSN(3.0 * QJQQ_d + MSAQQ_d + 87.2) - 0.16 * FNSN(MSAQQ_d - QJQQ_d + 20.1) - 0.21 * FNSN(3.0 * QJQQ_d + 2.0 * MSAQQ_d + 77.0);

            double QMQQ_d = 195.8056 + 191.4048157 * dJuliYr * 100.0 - MSAQQ_d + 5.29;
            double PSMQQ_d = 2.04 * FNSN(2.0 * QMQQ_d + 0.25) + 0.27 * FNSN(QMQQ_d - 0.6)
                - 1.77 * FNSN(2.0 * QMQQ_d + MSAQQ_d - 36.25167) - 0.58 * FNSN(4.0 * QMQQ_d + 2.0 * MSAQQ_d + 84.0)
                - 0.5 * FNSN(4.0 * QMQQ_d + MSAQQ_d - 47.0) - 0.43 * FNSN(3.0 * QMQQ_d + MSAQQ_d - 47.7);
            PSMQQ_d -= 0.43 * FNSN(3.0 * QMQQ_d + MSAQQ_d - 47.7);

            double QCQQ_d = FNDG(ctx, 344.38316) + (1602961611.18 / 3600.0) * dJuliYr - (5.169 / 3600.0) * dJuliYr * dJuliYr + (0.0068 / 3600.0) * dJuliYr * dJuliYr * dJuliYr;
            double PSCQQ_d = 6.44 * FNSN(QCQQ_d) - 0.42 * FNSN(QCQQ_d - MSAQQ_d);
            double DLQQ_d = (PSLQQ_d + PSMQQ_d + PSJQQ_d + PSVQQ_d + PSCQQ_d) / 3600.0;

            double DRVQQ_d = -1.12 * FNCS(QVQQ_d) + 3.25 * FNCS(2.0 * QVQQ_d + 0.1167) + 0.5 * FNCS(3.0 * QVQQ_d - 1.0833) + 0.18 * FNCS(4.0 * QVQQ_d - 0.24) + 0.08 * FNCS(5.0 * QVQQ_d - 3.0);
            double DRJQQ_d = 3.36 * FNCS(QJQQ_d - 1.1) - 1.91 * FNCS(2.0 * QJQQ_d - 0.2167) - 0.13 * FNCS(3.0 * QJQQ_d + 4.35);
            double DRCQQ_d = 6.35 * FNCS(QCQQ_d);
            double DRQQ_d = (DRVQQ_d + DRJQQ_d + DRCQQ_d) / (AstroContext.dRCN * 3600.0);

            YQQ_d = FNR(YQQ_d + NUTQQ_d + ABBQQ_d + DLQQ_d, 360.0);
            double Y_d = YQQ_d;

            M_d = FNFR(2.994397 + dJDFx / 365.25964) * 360.0;
            double MM_d = M_d;
            double X_d = 1.9142998 * FNSN(M_d) + FNSN(2.0 * M_d) / 50.0290666 + FNSN(3.0 * M_d) / 3455.396;
            double XX_d = X_d;
            ctx.dPlt[2] = FNR(Y_d, 360.0);

            double R_d = 0.99972091 / (1.0 + 0.016706 * FNCS(MM_d + XX_d)) + DRQQ_d;
            double H_d = Y_d;
            double J_d = R_d;

            double dJuliYrNum = (dJDFx - 0.5) / 36525.0;

            for (int Panchgrahi = 1; Panchgrahi <= 5; Panchgrahi++)
            {
                switch (Panchgrahi)
                {
                    case 1:
                        M_d = 293.737334; M1_d = 53.17137642; M2_d = 0.0003107; M3_d = 0;
                        P_d = 334.218203; P1_d = 1.8407584; P2_d = 0.0001299; P3_d = -0.00000119;
                        K_d = 0.0933129; K1_d = 0.000092064; K2_d = 0.000000077; K3_d = 0;
                        L_d = 1.850333; L1_d = -0.000675; L2_d = 0.0000126; L3_d = 0;
                        N_d = 48.786442; N1_d = 0.7709917; N2_d = -0.0000014; N3_d = -0.00000533;
                        Q_d = 1.5236883; ctx.sTxt = "Mars";
                        break;
                    case 2:
                        M_d = 178.179078; M1_d = 415.2057519; M2_d = 0.0003011; M3_d = 0;
                        P_d = 75.899697; P1_d = 1.5554889; P2_d = 0.0002947; P3_d = 0;
                        K_d = 0.20561421; K1_d = 0.00002046; K2_d = 0.00000003; K3_d = 0;
                        L_d = 7.002881; L1_d = 0.0018608; L2_d = -0.0000183; L3_d = 0;
                        N_d = 47.145944; N1_d = 1.1852083; N2_d = 0.0001739; N3_d = 0;
                        Q_d = 0.3870986; ctx.sTxt = "Mercury";
                        break;
                    case 3:
                        M_d = 238.049257; M1_d = 8.434172183; M2_d = 0.0003347; M3_d = -0.00000165;
                        P_d = 12.720972; P1_d = 1.6099617; P2_d = 0.00105627; P3_d = -0.00000343;
                        K_d = 0.04833475; K1_d = 0.00016418; K2_d = -0.0000004676; K3_d = -0.0000000017;
                        L_d = 1.308736; L1_d = -0.0056961; L2_d = 0.0000039; L3_d = 0;
                        N_d = 99.443414; N1_d = 1.01053; N2_d = 0.00035222; N3_d = -0.00000851;
                        Q_d = 5.202561; ctx.sTxt = "Jupiter";
                        break;
                    case 4:
                        M_d = 342.767053; M1_d = 162.5533664; M2_d = 0.0003097; M3_d = 0;
                        P_d = 130.163833; P1_d = 1.4080361; P2_d = -0.0009764; P3_d = 0;
                        K_d = 0.00682069; K1_d = -0.00004774; K2_d = 0.000000091; K3_d = 0;
                        L_d = 3.393631; L1_d = 0.0010058; L2_d = -0.000001; L3_d = 0;
                        N_d = 75.779647; N1_d = 0.89985; N2_d = 0.00041; N3_d = 0;
                        Q_d = 0.7233316; ctx.sTxt = "Venus";
                        break;
                    case 5:
                        M_d = 266.564377; M1_d = 3.398638567; M2_d = 0.0003245; M3_d = -0.0000058;
                        P_d = 91.098214; P1_d = 1.9584158; P2_d = 0.00082636; P3_d = 0.00000461;
                        K_d = 0.05589232; K1_d = -0.0003455; K2_d = -0.000000728; K3_d = 0.00000000074;
                        L_d = 2.492519; L1_d = -0.0039189; L2_d = -0.00001549; L3_d = 0.00000004;
                        N_d = 112.790414; N1_d = 0.8731951; N2_d = -0.00015218; N3_d = -0.00000531;
                        Q_d = 9.554747; ctx.sTxt = "Saturn";
                        break;
                }

                M_d = (M_d - P_d) + dJuliYrNum * (360.0 * M1_d - P1_d)
                    + dJuliYrNum * dJuliYrNum * (M2_d - P2_d)
                    + dJuliYrNum * dJuliYrNum * dJuliYrNum * (M3_d - P3_d);
                M1X_d[Panchgrahi] = M_d;

                ctx.dX = P_d + dJuliYrNum * P1_d + dJuliYrNum * dJuliYrNum * P2_d + dJuliYrNum * dJuliYrNum * dJuliYrNum * P3_d;
                st.dPerihelion[Panchgrahi] = FNQ(FNR(ctx.dX - ctx.dAyanamsa, 360.0));

                P_d = (P_d - N_d) + dJuliYrNum * (P1_d - N1_d) + dJuliYrNum * dJuliYrNum * (P2_d - N2_d) + dJuliYrNum * dJuliYrNum * dJuliYrNum * (P3_d - N3_d);
                N_d = N_d + N1_d * dJuliYrNum + N2_d * dJuliYrNum * dJuliYrNum + N3_d * dJuliYrNum * dJuliYrNum * dJuliYrNum;
                MP[Panchgrahi + 3] = FNQ(FNR(M_d + P_d + N_d - ctx.dAyanamsa, 360.0));

                K_d = K_d + K1_d * dJuliYrNum + K2_d * dJuliYrNum * dJuliYrNum + K3_d * dJuliYrNum * dJuliYrNum * dJuliYrNum;
                L_d = L_d + L1_d * dJuliYrNum + L2_d * dJuliYrNum * dJuliYrNum + L3_d * dJuliYrNum * dJuliYrNum * dJuliYrNum;

                MAP[1] = M1X_d[2];
                MAP[2] = M1X_d[4];
                MAP[3] = M1X_d[1];
                MAP[4] = M1X_d[3];
                MAP[5] = M1X_d[5];

                double O_d = 0;
                for (int Y = 1; Y <= 6; Y++)
                    O_d = M_d + K_d * FNSN(O_d) * AstroContext.dRCN;

                double V_d = 2.0 * FNAT(Math.Sqrt((1.0 + K_d) / (1.0 - K_d)) * FNTN(O_d / 2.0)) + P_d;
                double U_d = FNAT(FNTN(V_d) * FNCS(L_d));
                U_d = FNFR(U_d / 360.0 + 100.0) * 360.0;
                double YY_d = Math.Abs(FNFR((U_d - V_d) / 360.0) - 0.5);
                if (YY_d <= 0.25) U_d += 180.0;

                U_d += N_d;
                double WW_d = Q_d * (1.0 - K_d * FNCS(O_d));
                double W_d = Q_d * (1.0 - K_d * FNCS(O_d)) * FNCS(FNASN(FNSN(L_d) * FNSN(V_d) + DHL * AstroContext.dRCN)) + dR;
                X_d = H_d + FNAT(FNSN(U_d - H_d) * W_d / (J_d + W_d * FNCS(U_d - H_d)));
                X_d = FNR(X_d, 360.0);

                double TS_d = FNCS(U_d - H_d) + (WW_d * J_d + (WW_d + J_d) * Math.Sqrt(WW_d * J_d) * W_d / WW_d) / (WW_d * WW_d + J_d * J_d + WW_d * J_d);
                YY_d = Math.Abs(FNFR((X_d - U_d) / 360.0) - 0.5);
                if (YY_d <= 0.25) X_d += 180.0;

                if (W_d < J_d)
                {
                    YY_d = Math.Abs(FNFR((X_d - H_d) / 360.0) - 0.5);
                    if (YY_d <= 0.25) X_d += 180.0;

                    YY_d = FNCS(X_d - H_d);
                    if (YY_d <= 0) X_d += 180.0;
                }

                if (TS_d > 0)
                {
                    ctx.dPlt[Panchgrahi + 3] = FNR(FNQ(X_d), 12.0);
                    ctx.iVM[Panchgrahi + 3] = 0;
                }
                else
                {
                    ctx.dPlt[Panchgrahi + 3] = FNR(FNQ(X_d), 12.0);
                    ctx.iVM[Panchgrahi + 3] = 1;
                }
                ctx.dPlt[Panchgrahi + 3] = FNR(X_d, 360.0);
            }

            ctx.dAyanamsa -= dNutationAyan / 3600.0;
            ctx.dPlt[9] = dRahMean;
            ctx.dPlt[10] = FNR(ctx.dPlt[9] + 180.0, 360.0);

            for (int Z = 2; Z <= 10; Z++)
            {
                if (Z != 3)
                {
                    ctx.dPlt[Z] = FNR(ctx.dPlt[Z] - ctx.dAyanamsa, 360.0);
                    ctx.dPltS[Z] = FNQ(ctx.dPlt[Z]);
                }
            }
            return dAry;
        }
    }
}
