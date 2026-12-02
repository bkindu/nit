using System;
using System.Globalization;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.HoroscopeChartsModule;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    /// <summary>
    /// Port of oYogasWithGrammar.vb (Part 1): grammar arrays, Astrology_Math, Grah_and_Bhav_Bal_Percent,
    /// Yogas_General, and Astrology_Related_Grammar entry point.
    /// </summary>
    public static class YogasGrammarModule
    {
        public sealed class GrammarState
        {
            public int A, B, C, D, iA, iB, iTb, iQ, iTithi_Num;
            public int[] U = new int[11];
            public int[] N = new int[11];
            public int[] O = new int[11];
            public int[] M = new int[11];
            public int[] S = new int[11];
            public int[] O1 = new int[11];
            public int[] M1 = new int[11];
            public int[] S1 = new int[11];
            public int[] M2 = new int[11];
            public int[] S2 = new int[11];
            public int[] M3 = new int[11];
            public int[] M4 = new int[11];
            public int[] S3 = new int[11];
            public int[] S4 = new int[11];
            public int[] RU = new int[11];
            public int[] RN = new int[11];
            public int[] RA = new int[11];
            public int[] RSM = new int[11];
            public int[] RM = new int[11];
            public int[] RS = new int[11];

            public double GrhBal;
            public double[] GB_T = new double[13];
            public double[] GB = new double[9];
            public int iPlt, iH;
            public int[] RL = new int[25];
            public int[] PGRAH = new int[11];
            public int LG;
            public int[] R = new int[11];
            public int[,] GrTkGrSeGhr = new int[11, 11];
            public int[,] DH = new int[13, 13];
            public int[] BSD = new int[13];
            public int[,] DG = new int[11, 11];
            public int[] SDH = new int[13];
            public int[] PDH = new int[13];
            public int[,] PV = new int[13, 13];
            public int[] SDG = new int[11];
            public int[] PDG = new int[11];
            public int[] SK = new int[11];
            public int[] sT = new int[11];
            public int[] SP = new int[11];
            public int[] SU = new int[11];
            public int[] GrhInBhav = new int[13];
            public int HO;
            public int[] GrhRKYInBhav = new int[13];
            public int HOR;

            public double HsBal;
            public double[] HB_T = new double[13];
            public int Hs;
            public int[] BP = new int[14];
            public int[] BP_7 = new int[14];
            public int[] BS = new int[14];
            public int[] DISP = new int[13];
            public int iDrist, iDrsta;
        }

        public static GrammarState Astrology_Related_Grammar(AstroContext ctx)
        {
            var st = Astrology_Math(ctx);
            Yogas_General(ctx, st);
            Print_NewPage(ctx);
            YogasParticularModule.Yogas_Particular(ctx, st);
            Print_NewPage(ctx);
            Grah_and_Bhav_Bal_Percent(ctx, st);
            Print_NewPage(ctx);
            return st;
        }

        public static GrammarState Astrology_Math(AstroContext ctx)
        {
            var st = new GrammarState();

            st.U[2] = 1; st.U[3] = 2; st.U[4] = 10; st.U[5] = 6; st.U[6] = 4; st.U[7] = 12; st.U[8] = 7;
            st.N[2] = 7; st.N[3] = 8; st.N[4] = 4; st.N[5] = 12; st.N[6] = 10; st.N[7] = 6; st.N[8] = 1;
            st.O[2] = 5; st.O[3] = 4; st.O[4] = 1; st.O1[4] = 8; st.O[5] = 3; st.O1[5] = 6;
            st.O[6] = 9; st.O1[6] = 12; st.O[7] = 2; st.O1[7] = 7; st.O[8] = 10; st.O1[8] = 11;

            st.M[2] = 1; st.M1[2] = 4; st.M2[2] = 8; st.M3[2] = 9; st.M4[2] = 12;
            st.M[3] = 3; st.M1[3] = 5; st.M2[3] = 6;
            st.M[4] = 4; st.M1[4] = 5; st.M2[4] = 9; st.M2[4] = 12;
            st.M[5] = 2; st.M1[5] = 5; st.M2[5] = 7;
            st.M[6] = 1; st.M1[6] = 4; st.M2[6] = 5; st.M3[6] = 8;
            st.M[7] = 3; st.M1[7] = 6; st.M2[7] = 10; st.M3[7] = 11;
            st.M[8] = 2; st.M1[8] = 3; st.M2[8] = 6; st.M4[8] = 7;

            st.S[2] = 2; st.S1[2] = 7; st.S2[2] = 10; st.S3[2] = 11;
            st.S[4] = 3; st.S1[4] = 6;
            st.S[5] = 4;
            st.S[6] = 2; st.S1[3] = 4; st.S2[6] = 6; st.S3[6] = 7;
            st.S[7] = 4; st.S1[7] = 5;
            st.S[8] = 1; st.S1[8] = 4; st.S2[8] = 5; st.S4[8] = 8;

            st.RL[1] = 4; st.RL[2] = 7; st.RL[3] = 5; st.RL[4] = 3; st.RL[5] = 2; st.RL[6] = 5;
            st.RL[7] = 7; st.RL[8] = 4; st.RL[9] = 6; st.RL[10] = 8; st.RL[11] = 8; st.RL[12] = 6;
            st.RL[13] = 4; st.RL[14] = 7; st.RL[15] = 5; st.RL[16] = 3; st.RL[17] = 2; st.RL[18] = 5;
            st.RL[19] = 7; st.RL[20] = 4; st.RL[21] = 6; st.RL[22] = 8; st.RL[23] = 8; st.RL[24] = 6;

            for (int Z = 2; Z <= 10; Z++)
            {
                if (Z == 2 || Z == 4 || Z == 8 || Z == 9 || Z == 10) st.PGRAH[Z] = 1;
            }

            Array.Clear(ctx.iHsOfPlt, 0, ctx.iHsOfPlt.Length);
            st.LG = (int)(FNTGR(ctx.dPlt[1] / 30.0) + 1);
            for (int Z = 1; Z <= 10; Z++)
            {
                st.R[Z] = (int)(FNTGR(ctx.dPlt[Z] / 30.0) + 1);
                ctx.iHsOfPlt[Z] = iFNR(st.R[Z] - st.LG, 12) + 1;
            }

            for (int Z = 2; Z <= 9; Z++)
            {
                if (st.R[Z] == st.U[Z]) st.RU[Z] = 1;
                else if (st.R[Z] == st.N[Z]) st.RN[Z] = 1;
                else if (st.R[Z] == st.O[Z] || st.R[Z] == st.O1[Z]) st.RA[Z] = 1;
                else if (st.R[Z] == st.M[Z] || st.R[Z] == st.M1[Z] || st.R[Z] == st.M2[Z] || st.R[Z] == st.M3[Z] || st.R[Z] == st.M4[Z]) st.RM[Z] = 1;
                else if (st.R[Z] == st.S[Z] || st.R[Z] == st.S1[Z] || st.R[Z] == st.S2[Z] || st.R[Z] == st.S3[Z]) st.RS[Z] = 1;
                else st.RSM[Z] = 1;
            }

            ctx.iUA[3] = 0;
            st.iTithi_Num = (int)FNTGR(FNR(ctx.dPlt[3] - ctx.dPlt[2], 360.0) / 12.0 + 1.0);
            if (st.iTithi_Num > 29 && st.iTithi_Num < 2)
                ctx.iUA[3] = 1;
            else if (st.iTithi_Num > 14 && st.iTithi_Num < 16)
                ctx.sUdayAsta[3] = "Poornima";

            Array.Clear(ctx.HL, 0, ctx.HL.Length);
            for (int Z = 1; Z <= 12; Z++)
                ctx.HL[Z] = st.RL[st.LG + Z - 1];

            for (int Z = 2; Z <= 10; Z++)
            {
                for (int Y = 2; Y <= 10; Y++)
                {
                    st.GrTkGrSeGhr[Z, Y] = 0;
                    if (Y != Z) st.GrTkGrSeGhr[Z, Y] = iFNR(st.R[Z] - st.R[Y] + 12, 12) + 1;
                }
            }

            for (st.Hs = 1; st.Hs <= 12; st.Hs++)
            {
                for (st.iPlt = 2; st.iPlt <= 10; st.iPlt++)
                {
                    st.DH[st.iPlt, st.Hs] = 0;
                    if ((iFNR(st.Hs + 13 - ctx.iHsOfPlt[st.iPlt], 12) == 7) && (st.iPlt != 9 || st.iPlt != 10))
                        st.DH[st.iPlt, st.Hs] = 1;

                    if (st.iPlt == 4)
                    {
                        if (iFNR(st.Hs + 13 - ctx.iHsOfPlt[st.iPlt], 12) == 4 || iFNR(st.Hs + 13 - ctx.iHsOfPlt[st.iPlt], 12) == 8)
                            st.DH[st.iPlt, st.Hs] = 1;
                    }
                    else if (st.iPlt == 6 || st.iPlt == 9 || st.iPlt == 10)
                    {
                        if (iFNR(st.Hs + 13 - ctx.iHsOfPlt[st.iPlt], 12) == 5 || iFNR(st.Hs + 13 - ctx.iHsOfPlt[st.iPlt], 12) == 9)
                            st.DH[st.iPlt, st.Hs] = 1;
                    }
                    else if (st.iPlt == 8)
                    {
                        if (iFNR(st.Hs + 13 - ctx.iHsOfPlt[st.iPlt], 12) == 3 || iFNR(st.Hs + 13 - ctx.iHsOfPlt[st.iPlt], 12) == 10)
                            st.DH[st.iPlt, st.Hs] = 1;
                    }
                    if (st.DH[st.iPlt, st.Hs] > 0 && ctx.HL[st.Hs] == st.iPlt) st.BSD[st.Hs] = 1;
                }
            }

            for (st.iDrist = 2; st.iDrist <= 10; st.iDrist++)
            {
                for (st.iDrsta = 2; st.iDrsta <= 10; st.iDrsta++)
                {
                    st.DG[st.iDrist, st.iDrsta] = 0;
                    if (st.GrTkGrSeGhr[st.iDrsta, st.iDrist] == 7) st.DG[st.iDrist, st.iDrsta] = 1;
                    if (st.GrTkGrSeGhr[st.iDrist, 4] == 4 || st.GrTkGrSeGhr[st.iDrist, 4] == 8) st.DG[st.iDrist, 4] = 1;
                    if (st.GrTkGrSeGhr[st.iDrist, 6] == 5 || st.GrTkGrSeGhr[st.iDrist, 6] == 9) st.DG[st.iDrist, 6] = 1;
                    if (st.GrTkGrSeGhr[st.iDrist, 8] == 3 || st.GrTkGrSeGhr[st.iDrist, 8] == 10) st.DG[st.iDrist, 8] = 1;
                    if (st.GrTkGrSeGhr[st.iDrist, 9] == 5 || st.GrTkGrSeGhr[st.iDrist, 9] == 9) st.DG[st.iDrist, 9] = 1;
                    if (st.GrTkGrSeGhr[st.iDrist, 10] == 5 || st.GrTkGrSeGhr[st.iDrist, 10] == 9) st.DG[st.iDrist, 10] = 1;
                }
            }

            for (st.Hs = 1; st.Hs <= 12; st.Hs++)
            {
                for (st.iPlt = 2; st.iPlt <= 10; st.iPlt++)
                {
                    if (st.iPlt == 3 || st.iPlt == 5 || st.iPlt == 6 || st.iPlt == 7)
                    {
                        if (st.DH[st.iPlt, st.Hs] == 1) st.SDH[st.Hs] += 1;
                    }
                    else
                    {
                        if (st.DH[st.iPlt, st.Hs] == 1) st.PDH[st.Hs] += 1;
                    }
                }
            }

            for (int X = 1; X <= 12; X++)
            {
                for (int Y = 1; Y <= 12; Y++)
                {
                    if (Y > X && Y == ctx.iHsOfPlt[ctx.HL[X]] && X == ctx.iHsOfPlt[ctx.HL[Y]])
                        st.PV[X, Y] = 1;
                }
            }

            for (st.iDrist = 2; st.iDrist <= 10; st.iDrist++)
            {
                for (st.iDrsta = 2; st.iDrsta <= 10; st.iDrsta++)
                {
                    if (st.iDrist != st.iDrsta)
                    {
                        if (st.iDrsta == 3 || st.iDrsta == 5 || st.iDrsta == 6 || st.iDrsta == 7)
                        {
                            if (st.DG[st.iDrist, st.iDrsta] == 1) st.SDG[st.iDrist] += 1;
                        }
                        else
                        {
                            if (st.DG[st.iDrist, st.iDrsta] == 1) st.PDG[st.iDrist] += 1;
                        }
                    }
                }
            }

            for (st.iPlt = 2; st.iPlt <= 10; st.iPlt++)
            {
                int h = ctx.iHsOfPlt[st.iPlt];
                if (h == 1 || h == 4 || h == 7 || h == 10) st.SK[st.iPlt] = 1;
                if (h == 1 || h == 5 || h == 9) st.sT[st.iPlt] = 1;
                if (h == 6 || h == 8 || h == 12) st.SP[st.iPlt] = 1;
                if (h == 3 || h == 6 || h == 10 || h == 11) st.SU[st.iPlt] = 1;
            }

            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
            {
                for (st.Hs = 1; st.Hs <= 12; st.Hs++)
                {
                    if (ctx.iHsOfPlt[st.iPlt] == st.Hs)
                    {
                        st.GrhInBhav[st.Hs] += 1;
                        break;
                    }
                }
            }
            st.HO = 0;
            for (st.iH = 1; st.iH <= 12; st.iH++)
                if (st.GrhInBhav[st.iH] > 0) st.HO += 1;

            for (st.iPlt = 2; st.iPlt <= 10; st.iPlt++)
            {
                for (st.Hs = 1; st.Hs <= 12; st.Hs++)
                {
                    if (ctx.iHsOfPlt[st.iPlt] == st.Hs)
                    {
                        st.GrhRKYInBhav[st.Hs] += 1;
                        break;
                    }
                }
            }
            st.HOR = 0;
            for (st.iH = 1; st.iH <= 12; st.iH++)
                if (st.GrhRKYInBhav[st.iH] > 0) st.HOR += 1;

            st.iA = st.GrhRKYInBhav[1] + st.GrhRKYInBhav[5] + st.GrhRKYInBhav[9];
            ctx.Txt = ">>>SRCNMGBDGRSKSNRHKT";
            if (st.iA == 1)
            {
                for (int Z = 2; Z <= 10; Z++)
                {
                    if (st.sT[Z] == 1)
                    {
                        ctx.sBrg = Mid(ctx.Txt, Z * 2, 2);
                        break;
                    }
                }
            }
            else if (st.iA == 2)
            {
                bool found = false;
                for (int Z = 2; Z <= 9 && !found; Z++)
                {
                    for (int Y = Z + 1; Y <= 10; Y++)
                    {
                        if (st.sT[Z] == 1 && st.sT[Y] == 1)
                        {
                            ctx.sBrg = Mid(ctx.Txt, Z * 2, 2) + Mid(ctx.Txt, Y * 2, 2);
                            found = true;
                            break;
                        }
                    }
                }
            }

            for (st.iPlt = 2; st.iPlt <= 10; st.iPlt++)
            {
                for (st.iH = 1; st.iH <= 12; st.iH++)
                {
                    if (st.iPlt == 3 || st.iPlt == 5 || st.iPlt == 6 || st.iPlt == 7)
                    {
                        if (ctx.iHsOfPlt[st.iPlt] == st.iH) st.BS[st.iH] += 1;
                    }
                    else
                    {
                        if (ctx.iHsOfPlt[st.iPlt] == st.iH)
                        {
                            if (st.iPlt <= 8) st.BP_7[st.iH] += 1;
                            st.BP[st.iH] += 1;
                        }
                    }
                }
            }

            for (st.Hs = 1; st.Hs <= 12; st.Hs++)
                st.DISP[st.Hs] = ctx.iHsOfPlt[ctx.HL[ctx.iHsOfPlt[ctx.HL[st.Hs]]]];

            for (int Z = 2; Z <= 8; Z++)
            {
                st.GrhBal = 0;
                st.GB_T[Z] = 0;
                if (st.RU[Z] == 1) st.GrhBal += 3;
                else if (st.RN[Z] == 1) st.GrhBal -= 3;
                else if (st.RA[Z] == 1) st.GrhBal += 2;
                else if (st.RM[Z] == 1) st.GrhBal += 1;
                else if (st.RS[Z] == 1) st.GrhBal -= 1;

                ctx.dX = FNR(ctx.dPlt[Z], 30.0);
                if (ctx.dX > 29 && ctx.dX < 1) st.GrhBal -= 1;

                if (st.SP[Z] == 1) st.GrhBal -= 1;
                else if (st.sT[Z] == 1) st.GrhBal += 1;
                else if (st.SK[Z] == 1) st.GrhBal += 1;

                if (Z >= 4 && Z <= 8)
                {
                    st.GrhBal += ctx.iUA[Z] == 1 ? -1 : 1;
                    st.GrhBal += ctx.iVM[Z] == 1 ? -1 : 1;
                }

                if (Z != 2 && (st.DG[Z, 2] == 1 || st.GrTkGrSeGhr[Z, 2] == 1)) st.GrhBal -= 1;
                if (Z != 3 && (st.DG[Z, 3] == 1 || st.GrTkGrSeGhr[Z, 3] == 1)) st.GrhBal += 1;
                if (Z != 4 && (st.DG[Z, 4] == 1 || st.GrTkGrSeGhr[Z, 4] == 1)) st.GrhBal -= 2;
                if (Z != 5 && (st.DG[Z, 5] == 1 || st.GrTkGrSeGhr[Z, 5] == 1)) st.GrhBal += 1;
                if (Z != 6 && (st.DG[Z, 6] == 1 || st.GrTkGrSeGhr[Z, 6] == 1)) st.GrhBal += 3;
                if (Z != 7 && (st.DG[Z, 7] == 1 || st.GrTkGrSeGhr[Z, 7] == 1)) st.GrhBal += 2;
                if (Z != 8 && (st.DG[Z, 8] == 1 || st.GrTkGrSeGhr[Z, 8] == 1)) st.GrhBal -= 3;
                if (Z != 9 && (st.DG[Z, 9] == 1 || st.GrTkGrSeGhr[Z, 9] == 1)) st.GrhBal -= 1;
                if (Z != 10 && (st.DG[Z, 10] == 1 || st.GrTkGrSeGhr[Z, 10] == 1)) st.GrhBal -= 1;

                ctx.dX = (st.GrhBal + 10.0) * 100.0 / 20.0;
                if (ctx.dX > 95) ctx.dX = 95;
                else if (ctx.dX < 5) ctx.dX = 5;
                ctx.iGBPerc[Z] = (int)FNTGR(ctx.dX);
                st.GB_T[Z] = st.GrhBal;
            }

            for (st.Hs = 1; st.Hs <= 12; st.Hs++)
            {
                st.HsBal = 0;
                if (st.GrhRKYInBhav[st.Hs] > 0)
                {
                    for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
                    {
                        if (ctx.iHsOfPlt[st.iPlt] == st.Hs)
                        {
                            if (st.RU[st.iPlt] == 1) st.HsBal += 3;
                            else if (st.RN[st.iPlt] == 1) st.HsBal -= 3;
                            else if (st.RA[st.iPlt] == 1) st.HsBal += 2;
                            else if (st.RM[st.iPlt] == 1) st.HsBal += 1;
                            else if (st.RS[st.iPlt] == 1) st.HsBal -= 1;
                        }
                    }

                    for (st.iPlt = 2; st.iPlt <= 10; st.iPlt++)
                    {
                        if (ctx.iHsOfPlt[st.iPlt] == st.Hs)
                            st.HsBal += VbCDbl(Choose(st.iPlt, 0, -1, 1, -2, 1, 3, 2, -3, -1, -1));
                    }
                }

                for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
                {
                    if (ctx.HL[st.Hs] != st.iPlt && ctx.iHsOfPlt[st.iPlt] == st.Hs)
                    {
                        st.iA = 0; st.iB = 0;
                        if (st.iPlt == ctx.HL[6] || st.iPlt == ctx.HL[8] || st.iPlt == ctx.HL[12]) st.iA = 1;
                        if (st.iPlt == ctx.HL[1] || st.iPlt == ctx.HL[4] || st.iPlt == ctx.HL[7] || st.iPlt == ctx.HL[10] || st.iPlt == ctx.HL[5] || st.iPlt == ctx.HL[9]) st.iB = 1;
                        if (st.iA == 1 && st.iB == 0) st.HsBal -= 1;
                        if (st.iA == 0 && st.iB == 1) st.HsBal += 1;
                    }
                }

                for (st.iPlt = 2; st.iPlt <= 10; st.iPlt++)
                {
                    if (st.DH[st.iPlt, st.Hs] == 1)
                    {
                        switch (st.iPlt)
                        {
                            case 2: st.HsBal -= 1; break;
                            case 3: st.HsBal += 1; break;
                            case 4: st.HsBal -= 2; break;
                            case 5: st.HsBal += 1; break;
                            case 6: st.HsBal += 3; break;
                            case 7: st.HsBal += 2; break;
                            case 8: st.HsBal -= 3; break;
                            case 9: st.HsBal -= 1; break;
                            case 10: st.HsBal -= 1; break;
                        }
                    }
                }

                if (ctx.iHsOfPlt[ctx.HL[st.Hs]] == st.Hs)
                {
                    st.HsBal += 1;
                }
                else
                {
                    for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
                        if (st.DH[st.iPlt, st.Hs] > 0 && ctx.HL[st.Hs] == st.iPlt) st.HsBal += 1;
                }

                st.BS[0] = st.BS[12]; st.BS[13] = st.BS[1];
                st.BP_7[0] = st.BP_7[12]; st.BP_7[13] = st.BP_7[1];
                if (st.BS[st.Hs - 1] > 0 && st.BS[st.Hs + 1] > 0 && st.BP_7[st.Hs - 1] == 0 && st.BP_7[st.Hs + 1] == 0) st.HsBal += 1;
                if (st.BP_7[st.Hs - 1] > 0 && st.BP_7[st.Hs + 1] > 0 && st.BS[st.Hs - 1] == 0 && st.BS[st.Hs + 1] == 0) st.HsBal -= 1;

                st.HsBal += st.GB_T[ctx.HL[st.Hs]];
                st.HB_T[st.Hs] = st.HsBal;
                ctx.dX = (st.HB_T[st.Hs] + 10.0) * 100.0 / 20.0;
                if (ctx.dX > 95) ctx.dX = 95;
                else if (ctx.dX < 5) ctx.dX = 5;
                ctx.iHsBalPerc[st.Hs] = VbCInt(ctx.dX);
            }

            return st;
        }

        public static void Grah_and_Bhav_Bal_Percent(AstroContext ctx, GrammarState st)
        {
            var sHsBalPerc = new string[13];
            var sGBPerc = new string[9];

            for (st.Hs = 1; st.Hs <= 12; st.Hs++)
            {
                sHsBalPerc[st.Hs] = Right(" " + Trim(VbCStr(ctx.iHsBalPerc[st.Hs])), 2);
                if (st.Hs <= 8) sGBPerc[st.Hs] = Right(" " + Trim(VbCStr(ctx.iGBPerc[st.Hs])), 2);
            }

            ctx.iSp = 15;

            for (int Z = 1; Z <= 10; Z++)
            {
                double dNakDecimal = 60.0 * ctx.dPlt[Z] / 800.0;
                ctx.NakNumber[Z] = (int)(FNTGR(dNakDecimal) + 1);
                ctx.NakCharan[Z] = (int)(FNTGR(FNFR(dNakDecimal) * 4.0) + 1);
            }

            for (int Z = 1; Z <= 10; Z++)
                ctx.iRasi[Z] = (int)(FNTGR(ctx.dPlt[Z] / 30.0) + 1);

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

            ctx.sVakMar[1] = "-"; ctx.sVakMar[2] = "Sighar"; ctx.sVakMar[3] = "Sighar";
            ctx.sVakMar[9] = "Vakri"; ctx.sVakMar[10] = "Vakri";
            ctx.sUchhadi_Avstha[1] = "-"; ctx.sUchhadi_Avstha[9] = "-"; ctx.sUchhadi_Avstha[10] = "-";
            ctx.sUdayAsta[1] = "-"; ctx.sUdayAsta[2] = "Sadodya"; ctx.sUdayAsta[3] = "Sadodya";
            ctx.sUdayAsta[9] = "-"; ctx.sUdayAsta[10] = "-";

            ctx.Txt = "";
            ctx.dY = DT2JD(ctx.Today);
            ctx.dY = (ctx.dY - ctx.dJDF) / 365.25;
            ctx.iX = (int)VbInt(ctx.dY);
            ctx.dX = FNFR(ctx.dY) * 12.0;
            ctx.iY = (int)VbInt(FNFR(ctx.dX) * 30.0 + 0.5);
            ctx.iZ = (int)VbInt(ctx.dX);
            ctx.sAge = "Age:" + Trim(VbCStr(ctx.iX)) + "y" + VbCStr(ctx.iZ) + "m";

            ctx.iSp = 7;
            tt(ctx, "\r\n");
            tt(ctx, "");
            tt(ctx, Space(ctx.iSp) + "NAME       : " + Ql(ctx.sNativeName + ctx.Txt, ctx.iSp + 36) + Space(2) + Ql("BIRTH PLACE  : " + ctx.sBirthPlace, 32));
            ctx.sX = ctx.sBirthDt + " " + ctx.sEngDayOfWeek + ",(" + ctx.sAge + " on " + ctx.Today.ToString("dd-MMM-yy", CultureInfo.InvariantCulture) + ")";
            tt(ctx, Space(ctx.iSp) + "DT OF BIRTH: " + Ql(ctx.sX + ctx.Txt, ctx.iSp + 38) + "TIME OF BIRTH: " + ctx.sBirthTime);

            ctx.iLM = 5;
            ctx.iSp = 7;
            tt(ctx, "");
            tt(ctx, Space(ctx.iSp + ctx.iLM + 3) + "NIRAYANA GRAHA SPASTA");
            tt(ctx, Space(ctx.iSp + ctx.iLM) + StrDup(ctx.iLnl, "-"));
            tt(ctx, Space(ctx.iSp + ctx.iLM) + Ql("Name", 14) + Ql("Graha", 13) + Ql("Gati", ctx.iSp) + Ql("Margi/", ctx.iSp + 1) + Ql("Uday/", ctx.iSp + 1) + Ql("Nak/", ctx.iSp - 2) + Ql("NAK.-SWAMI", ctx.iSp + 9) + Ql("Ucha-", ctx.iSp));
            tt(ctx, Space(ctx.iSp + ctx.iLM) + Ql("", 14) + Ql(" s  " + Chr(186) + "  " + Chr(39) + "  " + Chr(34), 13) + Ql("", ctx.iSp) + Ql("Vakar", ctx.iSp + 1) + Ql("Asta ", ctx.iSp + 1) + Ql("Pad", ctx.iSp - 2) + Ql("Grh Devta ", ctx.iSp + 9) + Ql("adi", ctx.iSp));
            tt(ctx, Space(ctx.iSp + ctx.iLM) + StrDup(ctx.iLnl, "-"));
            ctx.sPltNamFulHin[9] = "Rahu";

            for (int Z = 1; Z <= 10; Z++)
            {
                ctx.sX = Choose(ctx.NakNumber[Z], "Aswini", "Yam", "Agani", "Brahma", "Chandra", "Shiv", "Aditi", "Guru", "Sarpa", "Pitar", "Bhag", "Aryama", "Surya", "Tvasta", "Vayu", "Indragni", "Mitar", "Inder", "Rakshas", "Jal", "Visvedev", "Vishnu", "Dasu", "Varun", "Ajpad", "Ahirbudhany", "Poosha");
                ctx.sY = Choose(ctx.NakNumber[Z], "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud", "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud", "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud");
                ctx.sTxt = Kla(ctx, ctx.dGati[Z]);
                if (Z == 1) ctx.sTxt = " -";
                if (Z == 9 || Z == 10) ctx.sTxt = "  3:11";

                ctx.Txt = Space(ctx.iSp + ctx.iLM) + Ql(ctx.sPltNamFulHin[Z], 7) + " (" + ctx.sPltNam[Z] + ") " +
                    Ql(Format_RAKV(ctx, FNQ(ctx.dPlt[Z])), 12) + Ql(ctx.sTxt, 8) + Ql(ctx.sVakMar[Z], 8) + Ql(ctx.sUdayAsta[Z], 8) +
                    Ql(Right(" " + VbCStr(ctx.NakNumber[Z]), 2) + "/" + VbCStr(ctx.NakCharan[Z]), 5) + Ql(ctx.sY, 4) + Ql(ctx.sX, 12) + Ql(ctx.sUchhadi_Avstha[Z], 8);
                tt(ctx, ctx.Txt);
            }

            ctx.sX = "";
            tt(ctx, "");
            ctx.iKundaliTabSetting = 15;
            tt(ctx, Print_Kundli_Sng(ctx));
            ctx.iLM = 7;
            ctx.iLnl = 87;
            ctx.iSp = 3;

            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            tt(ctx, Space(ctx.iLM) + "Above figure represents 12 divisions of the sky at birth moment & place. Below lines");
            tt(ctx, Space(ctx.iLM) + "represent 12 divisions of human life. Their effect on this person's life is as under:-");
            tt(ctx, "");
            tt(ctx, Space(ctx.iLM) + "1. Self,          Health, Body, Nature, Personality...            " + Space(ctx.iSp) + "1. = " + sHsBalPerc[1] + "%" + Percent2Word(ctx, ctx.iHsBalPerc[1]));
            tt(ctx, Space(ctx.iLM) + "2. Money,         Family(KUTUMB), Speech(VANI), Food(KHAN-PAN)    " + Space(ctx.iSp) + "2. = " + sHsBalPerc[2] + "%" + Percent2Word(ctx, ctx.iHsBalPerc[2]));
            tt(ctx, Space(ctx.iLM) + "3. Brother-sister,Courage, Communication, Throat/Lungs/Ear...     " + Space(ctx.iSp) + "3. = " + sHsBalPerc[3] + "%" + Percent2Word(ctx, ctx.iHsBalPerc[3]));
            tt(ctx, Space(ctx.iLM) + "4. Home,Property, Mother, Comfort, Vehicle, Education,Heart/Chest " + Space(ctx.iSp) + "4. = " + sHsBalPerc[4] + "%" + Percent2Word(ctx, ctx.iHsBalPerc[4]));
            tt(ctx, Space(ctx.iLM) + "5. Children,      Intelligence, hobby/Creativity, Love, Stomach   " + Space(ctx.iSp) + "5. = " + sHsBalPerc[5] + "%" + Percent2Word(ctx, ctx.iHsBalPerc[5]));
            tt(ctx, Space(ctx.iLM) + "6. Enemy, Debt,   Disease, NANAKE, NAUKAR, GULAMI, Court-case     " + Space(ctx.iSp) + "6. = " + sHsBalPerc[6] + "%" + Percent2Word(ctx, ctx.iHsBalPerc[6]));
            tt(ctx, Space(ctx.iLM) + "7. Married life,  Partners, Kidney...                             " + Space(ctx.iSp) + "7. = " + sHsBalPerc[7] + "%" + Percent2Word(ctx, ctx.iHsBalPerc[7]));
            tt(ctx, Space(ctx.iLM) + "8. Legacy,Pension,Insurance,KLANK/KHOON-KHARABA/MRITYU-TULYA KASHT" + Space(ctx.iSp) + "8. = " + sHsBalPerc[8] + "%" + Percent2Word(ctx, ctx.iHsBalPerc[8]));
            tt(ctx, Space(ctx.iLM) + "9. Luck,          Beliefs/Religion/GURU-KRIPA, VIDESH-YATRA...    " + Space(ctx.iSp) + "9. = " + sHsBalPerc[9] + "%" + Percent2Word(ctx, ctx.iHsBalPerc[9]));
            tt(ctx, Space(ctx.iLM) + "10.Career,        Father, Social-Status, Fame...                  " + Space(ctx.iSp) + "10.= " + sHsBalPerc[10] + "%" + Percent2Word(ctx, ctx.iHsBalPerc[10]));
            tt(ctx, Space(ctx.iLM) + "11.Gains(LABH),   Friends, Desires/Ambitions...                   " + Space(ctx.iSp) + "11.= " + sHsBalPerc[11] + "%" + Percent2Word(ctx, ctx.iHsBalPerc[11]));
            tt(ctx, Space(ctx.iLM) + "12.Expenditure,   Losses, DADAKE, GUPT-SHATRU/CHINTA, Jail, Eye..." + Space(ctx.iSp) + "12.= " + sHsBalPerc[12] + "%" + Percent2Word(ctx, ctx.iHsBalPerc[12]));
            ctx.iSp = 3;
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            tt(ctx, Space(ctx.iLM) + "Strength of each planet is given below for deeper judgement and its remedy:-");
            tt(ctx, Space(ctx.iLM) + "Suraj   : Father, king, power, vitality, heart                   " + Space(ctx.iSp) + "SUR = " + sGBPerc[2] + "%" + Percent2Word(ctx, ctx.iGBPerc[2]));
            tt(ctx, Space(ctx.iLM) + "Chandrma: Mother, mind/inner-self, chest, travels, liquids       " + Space(ctx.iSp) + "CHA = " + sGBPerc[3] + "%" + Percent2Word(ctx, ctx.iGBPerc[3]));
            tt(ctx, Space(ctx.iLM) + "Mangal  : Brother, energy, enemy, land, surgery(RAKT-PAAT)       " + Space(ctx.iSp) + "MGL = " + sGBPerc[4] + "%" + Percent2Word(ctx, ctx.iGBPerc[4]));
            tt(ctx, Space(ctx.iLM) + "Budh    : Mama,VIDYA-VANI-PADHAI-LIKHAI-CHHAPAI,business,nerves  " + Space(ctx.iSp) + "BUD = " + sGBPerc[5] + "%" + Percent2Word(ctx, ctx.iGBPerc[5]));
            tt(ctx, Space(ctx.iLM) + "Guru    : Children, finance, Guru, wisdom, luck, cough           " + Space(ctx.iSp) + "GUR = " + sGBPerc[6] + "%" + Percent2Word(ctx, ctx.iGBPerc[6]));
            tt(ctx, Space(ctx.iLM) + "Shukar  : Wife/husband,luxury, art/music/beauty, kidney          " + Space(ctx.iSp) + "SUK = " + sGBPerc[7] + "%" + Percent2Word(ctx, ctx.iGBPerc[7]));
            tt(ctx, Space(ctx.iLM) + "Shani   : Aged persons, GULAMI, sorrows, joints/bones/chronic    " + Space(ctx.iSp) + "SAN = " + sGBPerc[8] + "%" + Percent2Word(ctx, ctx.iGBPerc[8]));
            ctx.iSp = 10;
            ctx.iLM = 10;
            ctx.iLnl = 80;
        }

        public static string Percent2Word(AstroContext ctx, double dX)
        {
            if (dX < 33) ctx.sX = "Not Good";
            else if (dX < 50) ctx.sX = "Average";
            else if (dX >= 50) ctx.sX = "Good";
            else if (dX >= 75) ctx.sX = "V.Good";
            return " " + ctx.sX;
        }

        public static void Yogas_General(AstroContext ctx, GrammarState st)
        {
            int X, Y, Z, P;
            ctx.iLM = 10;
            PrintTopMargin6Rows(ctx);
            PrintTxtCentered50(ctx, "MAJOR GENERAL YOGAS FOUND IN THE HOROSCOPE");
            tt(ctx, "");

            if ((st.LG == 2 || st.LG == 7) && st.SK[6] == 1 && st.SK[7] == 1)
            {
                tt(ctx, Space(ctx.iLM) + "GANDHARV YOG");
                tt(ctx, Space(ctx.iLM) + "     Lagan is Vrish or Tula.  Guru and Shukar are placed in kender");
                tt(ctx, Space(ctx.iLM) + "houses.");
                tt(ctx, "");
                ctx.sYog_Forms[1] = "Y";
            }

            if (st.LG == 2 && ctx.iHsOfPlt[3] == 1 && st.SK[2] == 1 && st.SK[6] == 1 && st.SK[8] == 1)
            {
                tt(ctx, Space(ctx.iLM) + "DEV YOG");
                tt(ctx, Space(ctx.iLM) + "     Chander is placed in Vrish  lagan.  Planets  Suraj,  Guru and");
                tt(ctx, Space(ctx.iLM) + "Shani are placed in kender houses.");
                tt(ctx, "");
                ctx.sYog_Forms[2] = "Y";
            }

            if (st.LG == 7 && ctx.iHsOfPlt[2] == 7 && ctx.iHsOfPlt[3] == 7 && st.SDH[7] == 1)
            {
                tt(ctx, Space(ctx.iLM) + "DEV YOG");
                tt(ctx, Space(ctx.iLM) + "     In Tula lagan KUNDLI, conjunction of Suraj and  Chander, seen");
                tt(ctx, Space(ctx.iLM) + "by the benefics, is occupying 7th house.");
                tt(ctx, "");
                ctx.sYog_Forms[3] = "Y";
            }

            if ((st.LG == 1 || st.LG == 5 || st.LG == 9) && ctx.iHsOfPlt[4] == 1 && (st.DG[4, 2] == 1 || st.DG[4, 3] == 1 || st.DG[4, 6] == 1))
            {
                tt(ctx, Space(ctx.iLM) + "DEV YOG");
                tt(ctx, Space(ctx.iLM) + "     Mangal is placed in 1st house in Mesh/Simha/Dhan lagan KUNDLI.");
                tt(ctx, Space(ctx.iLM) + "Mangal is also aspected by Mitar Grahas.");
                tt(ctx, "");
                ctx.sYog_Forms[4] = "Y";
            }

            if (st.LG == 9 && ctx.iHsOfPlt[3] == 4 && ctx.iHsOfPlt[6] == 8)
            {
                tt(ctx, Space(ctx.iLM) + "SARASWATI YOG");
                tt(ctx, Space(ctx.iLM) + "     In  Dhan lagan KUNDLI, Chander and Guru are placed in 4th and");
                tt(ctx, Space(ctx.iLM) + "8th houses respectively.");
                tt(ctx, "");
                ctx.sYog_Forms[5] = "Y";
            }

            if (st.PV[1, 11] == 1 && (st.LG == 2 || st.LG == 5 || st.LG == 8 || st.LG == 11) && (ctx.iHsOfPlt[ctx.HL[2]] == 10 || ctx.iHsOfPlt[ctx.HL[10]] == ctx.iHsOfPlt[ctx.HL[2]]))
            {
                tt(ctx, Space(ctx.iLM) + "DEVENDER YOG");
                tt(ctx, Space(ctx.iLM) + "     In Vrish/Simha/Vrischik/Kumbha lagan KUNDLI, there is Privar-");
                tt(ctx, Space(ctx.iLM) + "tan yog between the lords of 1st house & 11th house.  Lord  of  2nd");
                tt(ctx, Space(ctx.iLM) + "house,in conjunction with lord of 10th house,is placed in 10 house.");
                tt(ctx, "");
                ctx.sYog_Forms[6] = "Y";
            }

            if ((st.LG == 2 || st.LG == 11) && ((iFNR(ctx.iHsOfPlt[6] - ctx.iHsOfPlt[3], 3) == 0) || (iFNR(ctx.iHsOfPlt[ctx.HL[2]] - ctx.iHsOfPlt[3], 3) == 0) || (iFNR(ctx.iHsOfPlt[ctx.HL[9]] - ctx.iHsOfPlt[3], 3) == 0)))
            {
                tt(ctx, Space(ctx.iLM) + "AKHAND SAMARAJYA-PATI YOG");
                tt(ctx, Space(ctx.iLM) + "     Lagan is either Vrish or Kumbha.  Guru and lords or 2nd & 9th");
                tt(ctx, Space(ctx.iLM) + "houses are placed in kender to Chander.");
                tt(ctx, "");
                ctx.sYog_Forms[7] = "Y";
            }

            if (st.LG == 4 && ctx.iHsOfPlt[3] == 1 && ctx.iHsOfPlt[2] == 9)
            {
                tt(ctx, Space(ctx.iLM) + "RAJ-RAJESWAR YOG");
                tt(ctx, Space(ctx.iLM) + "     RAJ-RAJESWAR yog is formed as Som is placed in Karak lagan and");
                tt(ctx, Space(ctx.iLM) + "Ravi is in 9th house.");
                tt(ctx, "");
                ctx.sYog_Forms[8] = "Y";
            }

            if ((st.LG == 8 || st.LG == 9) && ctx.iHsOfPlt[6] == 12 && (ctx.iHsOfPlt[8] == 11 || ctx.iHsOfPlt[2] == 11))
            {
                tt(ctx, Space(ctx.iLM) + "RUDAR YOG");
                tt(ctx, Space(ctx.iLM) + "    RUDAR yog forms when Guru is placed in 12th house (in Dhan/Meen");
                tt(ctx, Space(ctx.iLM) + "lagan KUNDLI) and Sani/Ravi is in 11th house.");
                tt(ctx, "");
                ctx.sYog_Forms[9] = "Y";
            }

            if (st.LG == 1 && ctx.iHsOfPlt[7] == 1 && st.DH[4, 1] == 1 && st.DH[8, 1] == 1 && st.DH[6, 1] == 1 && ctx.iHsOfPlt[2] == 7 && ctx.iHsOfPlt[3] == 7 && ctx.iHsOfPlt[5] == 7)
            {
                tt(ctx, Space(ctx.iLM) + "GAJPATI YOG");
                tt(ctx, Space(ctx.iLM) + "    GAJPATI YOG is formed as Shukar is placed in Mesh lagan and is");
                tt(ctx, Space(ctx.iLM) + "aspected by all planets.");
                tt(ctx, "");
                ctx.sYog_Forms[10] = "Y";
            }

            if ((st.LG == 1 || st.LG == 2 || st.LG == 4) && (ctx.iHsOfPlt[9] != 2 || ctx.iHsOfPlt[9] != 9 || ctx.iHsOfPlt[9] != 10))
            {
                tt(ctx, Space(ctx.iLM) + "RAHU KRITO ARIST BHANG YOG");
                tt(ctx, Space(ctx.iLM) + "     RAHU KRITO ARIST BHANG yog is formed as Rahu is placed in house");
                tt(ctx, Space(ctx.iLM) + "other than 2nd/9th/10th, in a KUNDLI of Mesh/Vrishabha/Karka lagan.");
                tt(ctx, "");
                ctx.sYog_Forms[11] = "Y";
            }

            // 101. VIPREET RAAJYOG
            ctx.iX = ctx.HL[6]; ctx.iY = ctx.HL[8]; ctx.iZ = ctx.HL[12];
            if (st.SP[ctx.iX] == 1 && st.SP[ctx.iY] == 1 && st.SP[ctx.iZ] == 1)
            {
                tt(ctx, Space(ctx.iLM) + "VIPREET RAAJYOG");
                tt(ctx, Space(ctx.iLM) + "     All the 3 lords of Trik houses are placed in Trik houses.");
                tt(ctx, "");
                ctx.sYog_Forms[101] = "Y";
            }

            // 102..104
            if (ctx.iHsOfPlt[ctx.HL[6]] == 6)
            {
                tt(ctx, Space(ctx.iLM) + "HARSH YOG");
                tt(ctx, Space(ctx.iLM) + "     Lord of 6th house is placed in 6th house.");
                tt(ctx, "");
                ctx.sYog_Forms[102] = "Y";
            }
            if (ctx.iHsOfPlt[ctx.HL[8]] == 8)
            {
                tt(ctx, Space(ctx.iLM) + "SARAL YOG");
                tt(ctx, Space(ctx.iLM) + "     Lord of eithth house is placed in 8th house.");
                tt(ctx, "");
                ctx.sYog_Forms[103] = "Y";
            }
            if (ctx.iHsOfPlt[ctx.HL[12]] == 12)
            {
                tt(ctx, Space(ctx.iLM) + "VIMAL YOG");
                tt(ctx, Space(ctx.iLM) + "     Lord of 12th house is placed in 12th house.");
                tt(ctx, "");
                ctx.sYog_Forms[104] = "Y";
            }

            // 105. BRAHMAND
            if (st.BP[3] + st.BP[6] + st.BP[11] == 3 && st.SDG[ctx.HL[1]] == 1)
            {
                tt(ctx, Space(ctx.iLM) + "BRAHAMAND YOG");
                tt(ctx, Space(ctx.iLM) + "     All the malefic planets are placed in 3rd, 6th and 11th houses");
                tt(ctx, Space(ctx.iLM) + "while lagnesh is aspected by the benefics.");
                tt(ctx, "");
                ctx.sYog_Forms[105] = "Y";
            }

            // 106. BHERI
            if ((st.GrhInBhav[1] + st.GrhInBhav[2] + st.GrhInBhav[7] + st.GrhInBhav[12] == 7) && (st.GB[ctx.HL[10]] == 1))
            {
                tt(ctx, Space(ctx.iLM) + "BHERI YOG");
                tt(ctx, Space(ctx.iLM) + "     All the 7  planets  are  occupying 1st, 2nd, 7th or 12th house");
                tt(ctx, Space(ctx.iLM) + "while lord of 10th house is strong.                       (VP,P193/new188)");
                tt(ctx, "");
                ctx.sYog_Forms[106] = "Y";
            }

            // 107. MATASYA
            if (st.BP[9] > 0 && (st.BP[4] > 0 || st.BP[8] > 0) && st.BP[5] > 0 && st.BS[5] > 0)
            {
                tt(ctx, Space(ctx.iLM) + "MATSAYA YOG");
                tt(ctx, Space(ctx.iLM) + "     A paapi is present in  9th  house,  4th  or  8th house is also");
                tt(ctx, Space(ctx.iLM) + "having a paapi therein while 5th house is occupying papi and  Shubh");
                tt(ctx, Space(ctx.iLM) + "planet.");
                tt(ctx, "");
                ctx.sYog_Forms[107] = "Y";
            }

            // 109. KAAHAL YOG
            if (ctx.HL[4] != ctx.HL[9])
            {
                ctx.iX = st.GrTkGrSeGhr[ctx.HL[4], ctx.HL[9]];
                if (st.GB[ctx.HL[1]] == 1 && (ctx.iX == 1 || ctx.iX == 4 || ctx.iX == 7 || ctx.iX == 10))
                {
                    tt(ctx, Space(ctx.iLM) + "KAHAL YOG");
                    tt(ctx, Space(ctx.iLM) + "     Lagnesh is strong whereas lords of 4th & 9th  houses  are  in");
                    tt(ctx, Space(ctx.iLM) + "kender to each other.");
                    tt(ctx, "");
                    ctx.sYog_Forms[109] = "Y";
                }
            }

            // 110. CHHAP
            if (ctx.iHsOfPlt[ctx.HL[1]] == 1 && st.PV[4, 10] == 1)
            {
                tt(ctx, Space(ctx.iLM) + "CHHAP YOG");
                tt(ctx, Space(ctx.iLM) + "     Lagnesh is placed in lagan while there is Privartan yog between");
                tt(ctx, Space(ctx.iLM) + "the lords of 4th & 10th houses.");
                tt(ctx, "");
                ctx.sYog_Forms[110] = "Y";
            }

            // 111. PARVAT
            ctx.iX = ctx.HL[1]; ctx.iY = ctx.HL[12]; ctx.iZ = st.GrTkGrSeGhr[ctx.iX, ctx.iY];
            if (ctx.HL[1] != ctx.HL[12])
            {
                if ((ctx.iZ == 1 || ctx.iZ == 4 || ctx.iZ == 7 || ctx.iZ == 10) && st.SDG[ctx.iX] == 1 && st.SDG[ctx.iY] == 1)
                {
                    tt(ctx, Space(ctx.iLM) + "PARVAT YOG");
                    tt(ctx, Space(ctx.iLM) + "     Lagnesh is in kender to lord of 10th house & both are aspected");
                    tt(ctx, Space(ctx.iLM) + "by the benefics.");
                    tt(ctx, "");
                    ctx.sYog_Forms[111] = "Y";
                }
            }

            // 112. LAGNADHI
            if (st.BP[4] > 0 || (st.BS[6] > 0 && st.PDH[6] == 0 && st.SDH[6] > 0) || (st.BS[7] > 0 && st.PDH[7] == 0 && st.SDH[7] > 0) || (st.BS[8] > 0 && st.PDH[8] == 0 && st.SDH[8] > 0))
            {
                tt(ctx, Space(ctx.iLM) + "LAGNADHI YOG");
                tt(ctx, Space(ctx.iLM) + "     Benefic planets are occupying the 6th, the  7th  and  the  8th");
                tt(ctx, Space(ctx.iLM) + "bhava from the Lagna and are not Paap  drishat  rather  are  Shubh");
                tt(ctx, Space(ctx.iLM) + "drishat.  Paap grahas are not placed in 4th house.");
                tt(ctx, "");
                ctx.sYog_Forms[112] = "Y";
            }

            // 113. LAGNESH KRITO ARISHAT BHANG
            if (st.GB[ctx.HL[1]] == 1 && st.SK[ctx.HL[1]] == 1 && st.SDG[ctx.HL[1]] == 1)
            {
                tt(ctx, Space(ctx.iLM) + "LAGNESH-KRITO-ARITHAT-BHANG YOG");
                tt(ctx, Space(ctx.iLM) + "     Lagnesh is strong, aspected by Shubh Grahas or  joining  Shubh");
                tt(ctx, Space(ctx.iLM) + "Grahas and is placed in kender houses.");
                tt(ctx, "");
                ctx.sYog_Forms[113] = "Y";
            }

            // 114. KHADAG
            ctx.iX = ctx.HL[1];
            if (st.PV[2, 9] == 1 && (st.SK[ctx.iX] == 1 || st.sT[ctx.iX] == 1))
            {
                tt(ctx, Space(ctx.iLM) + "KHADAG YOG");
                tt(ctx, Space(ctx.iLM) + "     There is exchange yog between the lords of 2nd and 9th houses");
                tt(ctx, Space(ctx.iLM) + "Lagnesh is placed in kender/trine house.");
                tt(ctx, "");
                ctx.sYog_Forms[114] = "Y";
            }

            // 115. SHANKH
            ctx.iX = st.GrTkGrSeGhr[ctx.HL[5], ctx.HL[6]];
            if ((ctx.iX == 1 || ctx.iX == 4 || ctx.iX == 7 || ctx.iX == 10) && st.GB[ctx.HL[1]] == 1)
            {
                tt(ctx, Space(ctx.iLM) + "SHANKH YOG");
                tt(ctx, Space(ctx.iLM) + "     Lords of fifth & sixth  houses are placed in kender housxe with");
                tt(ctx, Space(ctx.iLM) + "respect to each other.  Lagnesh is strong.");
                tt(ctx, "");
                ctx.sYog_Forms[115] = "Y";
            }

            // 116. SHANKH
            ctx.iX = st.R[ctx.HL[1]]; ctx.iY = st.R[ctx.HL[10]];
            if ((ctx.iX == 1 || ctx.iX == 4 || ctx.iX == 7 || ctx.iX == 10) && (ctx.iY == 1 || ctx.iY == 4 || ctx.iY == 7 || ctx.iY == 10) && st.GB[ctx.HL[9]] == 1)
            {
                tt(ctx, Space(ctx.iLM) + "SHANKH YOG");
                tt(ctx, Space(ctx.iLM) + "     Lagnesh  and lord of 10th house are placed in Char Rasis. Lord");
                tt(ctx, Space(ctx.iLM) + "of 9th house is strong.");
                tt(ctx, "");
                ctx.sYog_Forms[116] = "Y";
            }

            // 117. LAKSHAMI
            X = ctx.HL[9];
            if (st.SK[X] == 1 && (st.RU[X] == 1 || st.RA[X] == 1) && st.GB[ctx.HL[1]] == 1)
            {
                tt(ctx, Space(ctx.iLM) + "LAKSHAMI YOG");
                tt(ctx, Space(ctx.iLM) + "     Lord of 9th house (in its Own/Uchha rasi) is placed in  Kender");
                tt(ctx, Space(ctx.iLM) + "house.  Lagnesh is strong.");
                tt(ctx, "");
                ctx.sYog_Forms[117] = "Y";
            }

            // 118. SRINATH
            X = ctx.HL[10];
            if (st.RU[X] == 1 && ctx.iHsOfPlt[X] == ctx.iHsOfPlt[ctx.HL[9]] && ctx.iHsOfPlt[ctx.HL[7]] == 10)
            {
                tt(ctx, Space(ctx.iLM) + "SHRI NATH YOG");
                tt(ctx, Space(ctx.iLM) + "     Lord  of 10th house is in its Uchha rasi and is in conjunction");
                tt(ctx, Space(ctx.iLM) + "with lord of 9th house.");
                tt(ctx, "");
                ctx.sYog_Forms[118] = "Y";
            }

            // 119. NABHAS
            st.iA = 0;
            if ((ctx.iHsOfPlt[3] == 10 && st.RA[3] == 1) || (ctx.iHsOfPlt[5] == 10 && st.RA[5] == 1) || (ctx.iHsOfPlt[6] == 10 && st.RA[6] == 1) || (ctx.iHsOfPlt[7] == 10 && st.RA[7] == 1)) st.iA = 1;
            if (st.iA == 1 && ctx.iHsOfPlt[ctx.HL[1]] == 10 && ctx.iHsOfPlt[ctx.HL[9]] == 9)
            {
                tt(ctx, Space(ctx.iLM) + "NABHAS YOG");
                tt(ctx, Space(ctx.iLM) + "     iA benefic planet of its own rasi is placed in 10th house which");
                tt(ctx, Space(ctx.iLM) + "is  also  conjoined  with  lagnesh.  Lord of 9th house is placed in");
                tt(ctx, Space(ctx.iLM) + "9th house.");
                tt(ctx, "");
                ctx.sYog_Forms[119] = "Y";
            }

            // 120. JAYA
            if (st.RN[ctx.HL[6]] == 1 && st.RU[ctx.HL[10]] == 1)
            {
                tt(ctx, Space(ctx.iLM) + "JAYA YOG");
                tt(ctx, Space(ctx.iLM) + "     Lords of 6th house  & 10th houses are placed  in  their  Neech");
                tt(ctx, Space(ctx.iLM) + "rasi and Uchha rasi respectively.");
                tt(ctx, "");
                ctx.sYog_Forms[120] = "Y";
            }

            // 121. SHIV
            if (ctx.iHsOfPlt[ctx.HL[5]] == 9 && ctx.iHsOfPlt[ctx.HL[9]] == 10 && ctx.iHsOfPlt[ctx.HL[10]] == 5)
            {
                tt(ctx, Space(ctx.iLM) + "SHIV YOG");
                tt(ctx, Space(ctx.iLM) + "     Lords of house No.5, 9 and 10 are placed in house No.9, 10 and");
                tt(ctx, Space(ctx.iLM) + "5 respectively.");
                tt(ctx, "");
                ctx.sYog_Forms[121] = "Y";
            }

            // 122. NIRMAAN
            if (st.LG != 6)
            {
                if (ctx.iHsOfPlt[ctx.HL[2]] == ctx.iHsOfPlt[ctx.HL[9]] && st.SDG[ctx.HL[2]] == 1)
                {
                    tt(ctx, Space(ctx.iLM) + "NIRMAAN YOG");
                    tt(ctx, Space(ctx.iLM) + "     There is conjunction of lord of 2nd house & lord of 9th house,");
                    tt(ctx, Space(ctx.iLM) + "aspected by Shubh Grahas.");
                    tt(ctx, "");
                    ctx.sYog_Forms[122] = "Y";
                }
            }

            // 123. BHHAGYAVAAN (exact VB6 `<> 5 Or <> 7 Or <> 11` always true)
            if (st.LG != 5 || st.LG != 7 || st.LG != 11)
            {
                X = ctx.HL[4]; Y = ctx.HL[5]; Z = ctx.HL[9];
                if (ctx.iHsOfPlt[X] == ctx.iHsOfPlt[Y] && ctx.iHsOfPlt[X] == ctx.iHsOfPlt[Z] && st.SK[X] == 1)
                {
                    tt(ctx, Space(ctx.iLM) + "BHAGYAVAN YOG");
                    tt(ctx, Space(ctx.iLM) + "     There is conjunction of lords of 4th house, 5th house and  9th");
                    tt(ctx, Space(ctx.iLM) + "house in any Kender Bhava.");
                    tt(ctx, "");
                    ctx.sYog_Forms[123] = "Y";
                }
            }

            ctx.sYog_Forms[124] = "Y";
            ctx.sYog_Forms[125] = "Y";

            // 126. SHATRU VRIDHI
            X = ctx.iHsOfPlt[ctx.HL[6]]; Y = ctx.iHsOfPlt[ctx.HL[8]]; st.iA = 0;
            if (X == Y && (ctx.iHsOfPlt[3] == X || ctx.iHsOfPlt[5] == X || ctx.iHsOfPlt[6] == X || ctx.iHsOfPlt[7] == X))
                ctx.sYog_Forms[126] = "Y";
            else if (X == Y && X == 4)
                ctx.sYog_Forms[126] = "Y";

            if (ctx.sYog_Forms[126] == "Y")
            {
                tt(ctx, Space(ctx.iLM) + "SHATRU VRIDHI YOG");
                tt(ctx, Space(ctx.iLM) + "     There is a conjunction of lords of sixth house and 8th house.");
                tt(ctx, Space(ctx.iLM) + "Benefic planet is joining this conjuntion or this  Yuti is in 4th");
                tt(ctx, Space(ctx.iLM) + "house.");
                tt(ctx, "");
            }

            // 127. KOORAM
            st.iA = 0; st.iB = 0;
            for (Z = 2; Z <= 8; Z++)
            {
                if (st.PGRAH[Z] == 1)
                {
                    if ((st.RU[Z] == 1 || st.RA[Z] == 1 || st.RM[Z] == 1) && (ctx.iHsOfPlt[Z] == 1 || ctx.iHsOfPlt[Z] == 3 || ctx.iHsOfPlt[Z] == 11)) st.iB += 1;
                }
                else
                {
                    if ((st.RU[Z] == 1 || st.RA[Z] == 1 || st.RM[Z] == 1) && (ctx.iHsOfPlt[Z] > 4 && ctx.iHsOfPlt[Z] < 8)) st.iA += 1;
                }
            }
            if (st.iA > 0 && st.iB > 0)
            {
                tt(ctx, Space(ctx.iLM) + "KOORAM YOG");
                tt(ctx, Space(ctx.iLM) + "     A Shubh Graha of its Own/Uchha/Mitar rasi, is placed  in  5th/");
                tt(ctx, Space(ctx.iLM) + "6th/7th house whereas a Paap  Graha of its Own/Uchha/Mitar rasi, is");
                tt(ctx, Space(ctx.iLM) + "located in 1st/3rd/11th house.");
                tt(ctx, "");
                ctx.sYog_Forms[127] = "Y";
            }

            // 128. PADAM
            X = iFNR(ctx.iHsOfPlt[3] + 7, 12) + 1;
            if (ctx.iHsOfPlt[ctx.HL[9]] == 9 && ctx.iHsOfPlt[ctx.HL[X]] == 9)
            {
                tt(ctx, Space(ctx.iLM) + "PADAM YOG");
                tt(ctx, Space(ctx.iLM) + "     Lord of 9th house is placed in 9th house in  conjunction  with");
                tt(ctx, Space(ctx.iLM) + "lord of 9th house when counted from Chander Rasi.");
                tt(ctx, "");
                ctx.sYog_Forms[128] = "Y";
            }

            // 129. HARIHARBRAHAM YOG
            Z = ctx.iHsOfPlt[ctx.HL[2]];
            X = iFNR(Z + 6, 12) + 1;
            Y = iFNR(Z + 10, 12) + 1;
            if (st.BS[X] + st.BS[Y] == 3)
            {
                tt(ctx, Space(ctx.iLM) + "HARI-HAR-BRAHAM YOG");
                tt(ctx, Space(ctx.iLM) + "     The benefic planets are placed in 8th/12th house from the lord");
                tt(ctx, Space(ctx.iLM) + "of 2nd house.");
                tt(ctx, "");
                ctx.sYog_Forms[129] = "Y";
            }

            P = ctx.iHsOfPlt[ctx.HL[1]];
            X = iFNR(P + 2, 12) + 1;
            Y = iFNR(P + 8, 12) + 1;
            Z = iFNR(P + 9, 12) + 1;
            st.iA = 0;

            // RISHI
            st.iA = 0; st.iB = 0;
            for (Z = 2; Z <= 8; Z++) if (st.DH[Z, 1] == 1) st.iB += 1;
            for (Z = 2; Z <= 8; Z++) if (st.RA[Z] == 1 && st.SK[Z] == 1) st.iA += 1;
            if (st.iA > 0 && st.iB > 0)
            {
                tt(ctx, Space(ctx.iLM) + "RISHI YOG");
                tt(ctx, Space(ctx.iLM) + "     A planet of its own rasi, is placed in kender house.  Lagan is");
                tt(ctx, Space(ctx.iLM) + "aspected by 2 planets.");
                tt(ctx, "");
                ctx.sYog_Forms[131] = "Y";
            }

            // PARIVARTAN
            for (X = 1; X <= 12; X++)
            {
                for (Y = 1; Y <= 12; Y++)
                {
                    if (st.PV[X, Y] == 1)
                    {
                        st.iA = 1;
                        if (X != Y)
                        {
                            tt(ctx, Space(ctx.iLM) + "PARIVARTAN YOG (EXCHANGE YOG)");
                            tt(ctx, Space(ctx.iLM) + "     Lord of house No. " + VbCStr(X) + "  is  placed   in  house  number " + VbCStr(Y));
                            tt(ctx, Space(ctx.iLM) + "whereas lord of house No. " + VbCStr(Y) + " is placed in house number " + VbCStr(X) + ".");
                            tt(ctx, "");
                            ctx.sYog_Forms[132] = "Y";
                        }
                    }
                }
            }

            // MAHA LAKSHAMI
            X = ctx.HL[1]; Y = ctx.HL[2];
            if (st.sT[X] == 1 && ctx.iHsOfPlt[Y] == 11 && (st.SDH[2] == 1 || st.BSD[2] == 1))
            {
                tt(ctx, Space(ctx.iLM) + "MAHA-LAKSHAMI YOG");
                tt(ctx, Space(ctx.iLM) + "     Lagnesh is placed in trikon house and lord of 2nd house (Shubh");
                tt(ctx, Space(ctx.iLM) + "yukat/drishat) is in 11th house.");
                tt(ctx, "");
                ctx.sYog_Forms[133] = "Y";
            }

            // LAKSHAMI PRAPATI
            X = ctx.HL[5]; Y = ctx.HL[9];
            if (ctx.iHsOfPlt[X] == 5 && ctx.iHsOfPlt[Y] == 9)
            {
                // Do nothing
            }
            else if (st.DG[X, Y] == 1 && st.DG[Y, X] == 1)
            {
                tt(ctx, Space(ctx.iLM) + "LAKSHAMI PRAPATI YOG");
                tt(ctx, Space(ctx.iLM) + "     Lord of 5th house is placed in its own house whereas  lord of");
                tt(ctx, Space(ctx.iLM) + "9th house is placed in 9th house (or are aspecting each other).");
                tt(ctx, "");
                ctx.sYog_Forms[134] = "Y";
            }

            // MAHABHAGYA
            st.iA = 0; st.iB = 0; ctx.iX = 0;
            for (Z = 1; Z <= 3; Z++)
            {
                if (st.R[Z] % 2 == 0) st.iA += 1;
                if (st.R[Z] % 2 == 1) st.iB += 1;
            }
            if (FNR(ctx.dPlt[2] - ctx.dPlt[1], 360.0) < 180.0) ctx.iX = 1;
            if (st.iA == 3 && ctx.iX == 1 && UCase(ctx.sGender) == "FEMALE")
            {
                tt(ctx, "MAHABHAGYA YOG");
                tt(ctx, "     Lagan, Surya  and  Chander,  all  the three are placed in even");
                tt(ctx, "rashis, birth is during night time & being the female  native, this");
                tt(ctx, "is Mahabhagya yog.");
                tt(ctx, "");
            }
            else if (st.iB == 3 && ctx.iX == 0 && UCase(ctx.sGender) == "MALE")
            {
                tt(ctx, "MAHABHAGYA YOG");
                tt(ctx, "     Lagan, Surya  and  Chander, all  the  three  are placed in odd");
                tt(ctx, "rashis, birth is during day time and being the male native, this is");
                tt(ctx, "Mahabhagya yog.");
                tt(ctx, "");
                ctx.sYog_Forms[135] = "Y";
            }

            // MRIGENDER YOG (NEECH BHANG RAJYOG)
            for (Z = 2; Z <= 8; Z++)
            {
                if (st.RN[Z] == 1 && st.SK[st.RL[st.U[ctx.HL[ctx.iHsOfPlt[Z]]]]] == 1)
                {
                    tt(ctx, Space(ctx.iLM) + "NEECH-BHANG RAJYOG (from Uchh Rashish)");
                    tt(ctx, Space(ctx.iLM) + "     The planet " + ctx.sPltNamFulHin[Z] + " occupying its Neech-Rasi is forming Neech");
                    tt(ctx, Space(ctx.iLM) + "Bhang Rajyog in the KUNDLI  because  lord  of UCHHA-RASI,  of  the");
                    tt(ctx, Space(ctx.iLM) + "planet which is dispositor of Neech Graha,i.e. " + ctx.sPltNamFulHin[st.RL[st.U[ctx.HL[ctx.iHsOfPlt[Z]]]]]);
                    tt(ctx, Space(ctx.iLM) + "is placed in Kender house to Lagan.");
                    tt(ctx, "");
                    ctx.sYog_Forms[136] = "Y";
                }
                else if (st.RN[Z] == 1 && st.SK[ctx.HL[ctx.iHsOfPlt[Z]]] == 1)
                {
                    tt(ctx, Space(ctx.iLM) + "NEECH-BHANG RAJYOG (Dispositor from Lagan)");
                    tt(ctx, Space(ctx.iLM) + "     The planet " + ctx.sPltNamFulHin[Z] + " occupying its Neech-Rasi is forming Neech");
                    tt(ctx, Space(ctx.iLM) + "Bhang Raajyog in the  KUNDLI  because  dispositor  of Neech Graha");
                    tt(ctx, Space(ctx.iLM) + "i.e. " + ctx.sPltNamFulHin[ctx.HL[ctx.iHsOfPlt[Z]]] + " placed in Kender house from Lagna.");
                    tt(ctx, "");
                    ctx.sYog_Forms[136] = "Y";
                }
            }

            // NRIP (DIGBAL)
            st.iA = 0;
            if (ctx.iHsOfPlt[2] == 10) st.iA += 1;
            if (ctx.iHsOfPlt[3] == 4) st.iA += 1;
            if (ctx.iHsOfPlt[4] == 10) st.iA += 1;
            if (ctx.iHsOfPlt[5] == 1) st.iA += 1;
            if (ctx.iHsOfPlt[6] == 1) st.iA += 1;
            if (ctx.iHsOfPlt[7] == 4) st.iA += 1;
            if (st.iA > 1)
            {
                tt(ctx, Space(ctx.iLM) + "DIK BAL YOG");
                tt(ctx, Space(ctx.iLM) + "     Because more than one  planet  is  gaining  Dik-Bal, therefore");
                tt(ctx, Space(ctx.iLM) + "Dikbal yog forms.");
                tt(ctx, "");
                ctx.sYog_Forms[137] = "Y";
            }

            // NRIP YOG (UCHHA)
            st.iA = 0;
            for (Z = 2; Z <= 8; Z++) if (st.RU[Z] == 1) st.iA += 1;
            if (st.iA > 1)
            {
                tt(ctx, Space(ctx.iLM) + "NRIP YOG");
                tt(ctx, Space(ctx.iLM) + "     Because  more  than  one  planet is placed in respective Uchha");
                tt(ctx, Space(ctx.iLM) + "rashis, Nrip yog forms.");
                tt(ctx, "");
                ctx.sYog_Forms[138] = "Y";
            }

            // KULWARDHAN YOG
            st.iA = 0;
            for (Z = 4; Z <= 8; Z++)
            {
                if (FNR(st.R[Z] - st.LG, 12.0) == 4 || FNR(st.R[Z] - st.R[2], 12.0) == 4 || FNR(st.R[Z] - st.R[3], 12.0) == 4) st.iA += 1;
            }
            if (st.iA == 5)
            {
                tt(ctx, Space(ctx.iLM) + "KULWARDHAN YOG");
                tt(ctx, Space(ctx.iLM) + "     All the planets are  placed  in  5th house  with  respect  to");
                tt(ctx, Space(ctx.iLM) + "Sudarshan Chakar.");
                tt(ctx, "");
                ctx.sYog_Forms[139] = "Y";
            }

            // VANCHANA CHOR BHETI
            X = ctx.HL[1];
            if (st.BP[1] > 0 && (ctx.iHsOfPlt[8] == X || ctx.iHsOfPlt[9] == X || ctx.iHsOfPlt[10] == X))
            {
                tt(ctx, Space(ctx.iLM) + "VANCHANA CHOR BHETI YOG");
                tt(ctx, Space(ctx.iLM) + "     A paap planet is present in  Lagna  bhava  and  lagnesh is in");
                tt(ctx, Space(ctx.iLM) + "conjunction with Rahu/Shani/Ketu.");
                tt(ctx, "");
                ctx.sYog_Forms[140] = "Y";
            }

            // CHAMAR YOG (With Guru)
            X = ctx.HL[1];
            if (st.RU[X] == 1 && st.SK[X] == 1 && st.DG[X, 6] == 1)
            {
                tt(ctx, Space(ctx.iLM) + "CHAMAR YOG (With Guru)");
                tt(ctx, Space(ctx.iLM) + "     Lagnesh of Uchha rasi, is placed in Kender and is aspected  by");
                tt(ctx, Space(ctx.iLM) + "Guru.");
                tt(ctx, "");
                ctx.sYog_Forms[141] = "Y";
            }

            // 142. VIDESH YATRA YOG
            if ((ctx.iHsOfPlt[ctx.HL[1]] == 1 && ctx.iHsOfPlt[ctx.HL[9]] == 9) || (ctx.iHsOfPlt[ctx.HL[1]] == 9 && ctx.iHsOfPlt[ctx.HL[9]] == 1))
            {
                tt(ctx, Space(ctx.iLM) + "VIDESH YATRA YOG");
                tt(ctx, Space(ctx.iLM) + "     Either Lagnesh and Navmesh are in their own houses or are having");
                tt(ctx, Space(ctx.iLM) + "Parivartan Yoga.");
                tt(ctx, "");
                ctx.sYog_Forms[142] = "Y";
            }
        }
    }
}
