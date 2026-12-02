using System;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    /// <summary>Port of lAstakVarg.vb.</summary>
    public static class AshtakavargaModule
    {
        private sealed class State
        {
            public int iQ, X, Y, iGr;
            public string[] sTkSdn = new string[13];
            public string[] sEkSdn = new string[10];
            public int[] iTkSdn = new int[13];
            public int[] iEkSdn = new int[13];
            public int[] RGY = new int[13];
            public int[] iRM_Lst = new int[13];
            public int[] iGrPndLst = new int[10];
        }

        public static void Astak_Varg(AstroContext ctx)
        {
            var st = new State();
            var sRekha = new string[10, 10];
            var sGrSeRekha = new string[10, 10];
            var sAVgen = new string[10];

            var iRsiPind = new int[9];
            var iGrhPind = new int[9];
            var iRsiPindTot = new int[9];
            var iTot8Vgen = new int[10, 13];
            var iTotSrvAV = new int[13];
            var iTotTkSdn = new int[10, 13];
            var iEkSdnTot = new int[10, 13];
            var sTotEachPltAV = new string[10];

            ctx.iRasi[9] = ctx.iRasi[1];
            ctx.sPltNamFulHin[9] = "Lagna";

            ctx.iLM = 10;
            ctx.iDescM = 15;
            ctx.iSp = 6;
            ctx.iLnl = 72;

            string sText = "Non_Parasar";

            sRekha[2, 2] = "110100111110";
            sRekha[2, 3] = "001001000110";
            sRekha[2, 4] = "110100111110";
            sRekha[2, 5] = "001011001111";
            sRekha[2, 6] = "000011001010";
            sRekha[2, 7] = "000001100001";
            sRekha[2, 8] = "110100111110";
            sRekha[2, 9] = "001101000111";
            sRekha[3, 2] = "001001110110";
            sRekha[3, 3] = "101001100110";
            sRekha[3, 4] = "011011001110";
            sRekha[3, 5] = "101110110110";
            sRekha[3, 6] = "100100110111";
            sRekha[3, 7] = "001110101110";
            sRekha[3, 8] = "001011000010";
            sRekha[3, 9] = "001001000110";
            sRekha[4, 2] = "001011000110";
            sRekha[4, 3] = "001001000010";
            sRekha[4, 4] = "110100110110";
            sRekha[4, 5] = "001011000010";
            sRekha[4, 6] = "000001000111";
            sRekha[4, 7] = "000001010011";
            sRekha[4, 8] = "100100111110";
            sRekha[4, 9] = "101001000110";
            sRekha[5, 2] = "000011001011";
            sRekha[5, 3] = "010101010110";
            sRekha[5, 4] = "110100111110";
            sRekha[5, 5] = "101011001111";
            sRekha[5, 6] = "000001010011";
            sRekha[5, 7] = "111110011010";
            sRekha[5, 8] = "110100111110";
            sRekha[5, 9] = "110101010110";
            sRekha[6, 2] = "111100111110";
            sRekha[6, 3] = "010010101010";
            sRekha[6, 4] = "110100110110";
            sRekha[6, 5] = "110111001110";
            sRekha[6, 6] = "111100110110";
            sRekha[6, 7] = "010011001110";
            sRekha[6, 8] = "001011000001";
            sRekha[6, 9] = "110111101110";
            sRekha[7, 2] = "000000010011";
            sRekha[7, 3] = "111110011011";
            sRekha[7, 4] = "001011001011";
            sRekha[7, 5] = "001011001010";
            sRekha[7, 6] = "000010011110";
            sRekha[7, 7] = "111110011110";
            sRekha[7, 8] = "001110011110";
            sRekha[7, 9] = "111110011010";
            sRekha[8, 2] = "110100110110";
            sRekha[8, 3] = "001001000010";
            sRekha[8, 4] = "001011000111";
            sRekha[8, 5] = "000001011111";
            sRekha[8, 6] = "000011000011";
            sRekha[8, 7] = "000001000011";
            sRekha[8, 8] = "001011000010";
            sRekha[8, 9] = "101101000110";
            sRekha[9, 2] = "001101000111";
            sRekha[9, 3] = "001001000110";
            sRekha[9, 4] = "101001000110";
            sRekha[9, 5] = "110101010110";
            sRekha[9, 6] = "110111101110";
            sRekha[9, 7] = "111110011010";
            sRekha[9, 8] = "101101000110";
            sRekha[9, 9] = "001001000110";

            if (sText == "Varahamihira")
            {
                sRekha[3, 6] = "110100110110";
            }
            else if (sText == "Parasara")
            {
                sRekha[2, 8] = "111100111010";
                sRekha[3, 3] = "101001101110";
                sRekha[3, 4] = "011011000110";
                sRekha[3, 6] = "110100110110";
                sRekha[3, 8] = "001011100010";
                sRekha[6, 8] = "101011000001";
                sRekha[7, 4] = "001101001011";
                sRekha[7, 5] = "001010000010";
            }

            PrintTopMargin6Rows(ctx);
            PrintTxtCentered50(ctx, ctx.sCompanyName);
            PrintTxtCentered50(ctx, "A S T A K    V A R G A    T A B L E");

            for (int iPlt = 2; iPlt <= 9; iPlt++)
            {
                PrintTxtCentered50(ctx, ctx.sPltNamFulHin[iPlt] + " ASTAK VARG");
                Print_MeshadiRow_Lined(ctx);

                for (int iPlt8Vrg = 2; iPlt8Vrg <= 9; iPlt8Vrg++)
                {
                    ctx.iX = ctx.iRasi[iPlt8Vrg] - 1;
                    sGrSeRekha[iPlt, iPlt8Vrg] = Right(sRekha[iPlt, iPlt8Vrg], ctx.iX) + Left(sRekha[iPlt, iPlt8Vrg], 12 - ctx.iX);
                    tt(ctx, Space(ctx.iLM) + Ql(ctx.sPltNamFulHin[iPlt8Vrg], ctx.iDescM) + sFormat(ctx, sGrSeRekha[iPlt, iPlt8Vrg]));
                }

                ctx.Txt = "";
                sAVgen[iPlt] = "";
                sTotEachPltAV[iPlt] = "";
                for (int iRs = 1; iRs <= 12; iRs++)
                {
                    iTot8Vgen[iPlt, iRs] = 0;
                    for (int iGr = 2; iGr <= 9; iGr++)
                    {
                        sGrSeRekha[iPlt, iGr] = Right(sRekha[iPlt, iGr], ctx.iRasi[iGr] - 1) + Left(sRekha[iPlt, iGr], 12 - ctx.iRasi[iGr] + 1);
                        iTot8Vgen[iPlt, iRs] += VbCInt(Mid(sGrSeRekha[iPlt, iGr], iRs, 1));
                    }
                    ctx.Txt += Right(Space(ctx.iSp - 2) + VbCStr(iTot8Vgen[iPlt, iRs]), 5);
                    sTotEachPltAV[iPlt] += VbCStr(iTot8Vgen[iPlt, iRs]) + Space(ctx.iSp - 2);
                }

                tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
                tt(ctx, Space(ctx.iLM) + Ql("TOTAL", ctx.iDescM - 4) + ctx.Txt);
                tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));

                if (iPlt == 5 || iPlt == 9)
                {
                    Print_NewPage(ctx);
                    PrintTopMargin6Rows(ctx);
                }
            }

            PrintTxtCentered50(ctx, "SARVASTAK VARG");
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            Print_MeshadiRow_Lined(ctx);

            ctx.Txt = "";
            for (int iRs = 2; iRs <= 9; iRs++)
                tt(ctx, Space(ctx.iLM) + Ql(ctx.sPltNamFulHin[iRs], ctx.iDescM) + sTotEachPltAV[iRs]);

            ctx.Txt = "";
            for (int iRs = 1; iRs <= 12; iRs++)
            {
                iTotSrvAV[iRs] = iTot8Vgen[2, iRs] + iTot8Vgen[3, iRs] + iTot8Vgen[4, iRs] + iTot8Vgen[5, iRs] + iTot8Vgen[6, iRs] + iTot8Vgen[7, iRs] + iTot8Vgen[8, iRs] + iTot8Vgen[9, iRs];
                ctx.Txt += Right(Space(ctx.iSp - 2) + VbStr(iTotSrvAV[iRs]), 5);
            }

            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            tt(ctx, Space(ctx.iLM) + Ql("TOTAL", ctx.iDescM - 4) + ctx.Txt);
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));

            ctx.Txt = "";
            ctx.sTxt = "";

            tt(ctx, "");
            PrintTxtCentered50(ctx, "TRIKONA SODHAN");
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            Print_MeshadiRow_Lined(ctx);

            for (int iGr = 2; iGr <= 9; iGr++)
            {
                st.sTkSdn[iGr] = TrikonSodhan_NorthIndian(ctx, st, sTotEachPltAV[iGr]);
                tt(ctx, Space(ctx.iLM) + Ql(ctx.sPltNamFulHin[iGr], ctx.iDescM - 4) + st.sTkSdn[iGr]);
            }
            ctx.AppendRaw(ctx.sTxt);

            ctx.Txt = "";
            ctx.sTxt = "";

            for (int iGr = 2; iGr <= 9; iGr++)
            {
                for (st.iQ = 1; st.iQ <= 12; st.iQ++)
                {
                    st.iTkSdn[st.iQ] = VbCInt(Mid(st.sTkSdn[iGr], st.iQ * 5, 1));
                    iTotTkSdn[iGr, st.iQ] = st.iTkSdn[st.iQ];
                }
            }

            for (int iRs = 1; iRs <= 12; iRs++)
            {
                iTotSrvAV[iRs] = iTotTkSdn[2, iRs] + iTotTkSdn[3, iRs] + iTotTkSdn[4, iRs] + iTotTkSdn[5, iRs] + iTotTkSdn[6, iRs] + iTotTkSdn[7, iRs] + iTotTkSdn[8, iRs] + iTotTkSdn[9, iRs];
                ctx.Txt += Right(Space(ctx.iSp) + VbStr(iTotSrvAV[iRs]), 5);
            }

            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            tt(ctx, Space(ctx.iLM) + Ql("TOTAL", ctx.iDescM - 4) + ctx.Txt);
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));

            ctx.Txt = "";
            ctx.sTxt = "";

            tt(ctx, "");
            PrintTxtCentered50(ctx, "EKADHIPATYA SODHAN");
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            Print_MeshadiRow_Lined(ctx);

            for (int z = 1; z <= 12; z++)
            {
                if (z == ctx.iRasi[2] || z == ctx.iRasi[3] || z == ctx.iRasi[4] || z == ctx.iRasi[5] || z == ctx.iRasi[6] || z == ctx.iRasi[7] || z == ctx.iRasi[8])
                    st.RGY[z] = 1;
            }

            for (int iGr = 2; iGr <= 9; iGr++)
            {
                if (sText == "Parasara")
                    ctx.Txt = EkdPtySodhan_Parasar(ctx, st, st.sTkSdn[iGr]);
                else
                    ctx.Txt = EkdPtySodhan_Non_Parasar(ctx, st, st.sTkSdn[iGr]);

                st.sEkSdn[iGr] = ctx.Txt;
                tt(ctx, Space(ctx.iLM) + Ql(ctx.sPltNamFulHin[iGr], ctx.iDescM) + Trim(ctx.Txt));
            }

            ctx.Txt = "";
            ctx.sTxt = "";

            for (int iGr = 2; iGr <= 9; iGr++)
            {
                for (st.iQ = 1; st.iQ <= 12; st.iQ++)
                {
                    st.iEkSdn[st.iQ] = VbCInt(Mid(st.sEkSdn[iGr], st.iQ * 5, 1));
                    iEkSdnTot[iGr, st.iQ] = st.iEkSdn[st.iQ];
                }
            }

            for (int iRs = 1; iRs <= 12; iRs++)
            {
                iTotSrvAV[iRs] = iEkSdnTot[2, iRs] + iEkSdnTot[3, iRs] + iEkSdnTot[4, iRs] + iEkSdnTot[5, iRs] + iEkSdnTot[6, iRs] + iEkSdnTot[7, iRs] + iEkSdnTot[8, iRs] + iEkSdnTot[9, iRs];
                ctx.Txt += Right(Space(ctx.iSp) + VbStr(iTotSrvAV[iRs]), 5);
            }

            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            tt(ctx, Space(ctx.iLM) + Ql("TOTAL", ctx.iDescM - 4) + ctx.Txt);
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));

            st.iGrPndLst[2] = 5; st.iGrPndLst[3] = 5; st.iGrPndLst[4] = 8;
            st.iGrPndLst[5] = 5; st.iGrPndLst[6] = 10; st.iGrPndLst[7] = 7;
            st.iGrPndLst[8] = 5;

            st.iRM_Lst[1] = 7; st.iRM_Lst[2] = 10; st.iRM_Lst[3] = 8;
            st.iRM_Lst[4] = 4; st.iRM_Lst[5] = 10; st.iRM_Lst[6] = 5;
            st.iRM_Lst[7] = 7; st.iRM_Lst[8] = 8; st.iRM_Lst[9] = 9;
            st.iRM_Lst[10] = 5; st.iRM_Lst[11] = 11; st.iRM_Lst[12] = 12;

            for (int iGr = 2; iGr <= 8; iGr++)
            {
                ctx.Txt = Pind_Sodhan(ctx, st, st.sEkSdn[iGr]);
                iRsiPind[iGr] = VbCInt(Mid(ctx.Txt, 1, InStr(ctx.Txt, ",") - 1));
                iGrhPind[iGr] = VbCInt(Mid(ctx.Txt, InStr(ctx.Txt, ",") + 1));
                iRsiPindTot[iGr] = iRsiPind[iGr] + iGrhPind[iGr];
            }

            ctx.iDescM = 12;
            ctx.iSp = 10;
            ctx.iLnl = 82;

            Print_Title_and_Line_of_7plts(ctx, "PIND SADHAN");

            ctx.Txt = "";
            ctx.sTxt = "";
            string sTxt1 = "";
            for (int iGr = 2; iGr <= 8; iGr++)
            {
                ctx.Txt += Qr(VbCStr(iRsiPind[iGr]), ctx.iSp);
                ctx.sTxt += Qr(VbCStr(iGrhPind[iGr]), ctx.iSp);
                sTxt1 += Qr(VbCStr(iRsiPindTot[iGr]), ctx.iSp);
            }

            tt(ctx, Space(ctx.iLM) + Ql("RASI PIND", ctx.iDescM - 1) + ctx.Txt);
            tt(ctx, Space(ctx.iLM) + Ql("GRAHA PIN", ctx.iDescM - 1) + ctx.sTxt);
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            tt(ctx, Space(ctx.iLM) + Ql("TOTAL PIND", ctx.iDescM - 1) + sTxt1);
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));

            Print_NewPage(ctx);
        }

        private static void Print_MeshadiRow_Lined(AstroContext ctx)
        {
            tt(ctx, Space(ctx.iLM) + "RASIs --->    Mes  Vrs  Mit  Krk  Sim  Kan  Tul  Vrk  Dhn  Mkr  Kum  Min");
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
        }

        private static string sFormat(AstroContext ctx, string sT)
        {
            ctx.Txt = "";
            for (int x = 1; x <= 12; x++)
            {
                int yy = VbCInt(Mid(sT, x, 1));
                ctx.Txt += "    " + VbCStr(yy);
            }
            return Trim(ctx.Txt);
        }

        private static string TrikonSodhan_NorthIndian(AstroContext ctx, State st, string sSarv8each)
        {
            var iTkSdnC = new int[13];
            ctx.iSp = 4;
            sSarv8each = Space(ctx.iSp) + sSarv8each;

            for (st.iQ = 1; st.iQ <= 12; st.iQ++)
                iTkSdnC[st.iQ] = VbCInt(Mid(sSarv8each, st.iQ * 5, 1));

            for (int iRsTikri = 1; iRsTikri <= 4; iRsTikri++)
            {
                int iLowest = iTkSdnC[iRsTikri] >= iTkSdnC[4 + iRsTikri] ? iTkSdnC[4 + iRsTikri] : iTkSdnC[iRsTikri];
                if (iLowest > iTkSdnC[8 + iRsTikri]) iLowest = iTkSdnC[8 + iRsTikri];

                st.iTkSdn[iRsTikri] = iTkSdnC[iRsTikri] - iLowest;
                st.iTkSdn[4 + iRsTikri] = iTkSdnC[4 + iRsTikri] - iLowest;
                st.iTkSdn[8 + iRsTikri] = iTkSdnC[8 + iRsTikri] - iLowest;
            }

            ctx.Txt = "";
            for (st.iQ = 1; st.iQ <= 12; st.iQ++)
                ctx.Txt += Space(ctx.iSp) + VbCStr(st.iTkSdn[st.iQ]);
            return ctx.Txt;
        }

        private static string EkdPtySodhan_Parasar(AstroContext ctx, State st, string sTkSdn)
        {
            ctx.Txt = "";
            for (st.iQ = 1; st.iQ <= 12; st.iQ++)
                st.iTkSdn[st.iQ] = VbCInt(Mid(sTkSdn, st.iQ * 5, 1));

            for (int z = 1; z <= 5; z++)
            {
                st.X = VbCInt(Choose(z, "1", "2", "3", "9", "10"));
                st.Y = VbCInt(Choose(z, "8", "7", "6", "12", "11"));

                if (st.iTkSdn[st.X] == 0 || st.iTkSdn[st.Y] == 0)
                {
                    st.iEkSdn[st.X] = 0; st.iEkSdn[st.Y] = 0;
                    continue;
                }

                if (st.RGY[st.X] == 0 && st.RGY[st.Y] == 0)
                {
                    if (st.iTkSdn[st.X] == st.iTkSdn[st.Y])
                    {
                        st.iEkSdn[st.X] = 0; st.iEkSdn[st.Y] = 0;
                    }
                    else if (st.iTkSdn[st.X] > st.iTkSdn[st.Y])
                    {
                        ctx.iX = st.iTkSdn[st.X] - st.iTkSdn[st.Y];
                        st.iEkSdn[st.X] = ctx.iX; st.iEkSdn[st.Y] = st.iTkSdn[st.Y];
                    }
                    else
                    {
                        ctx.iX = st.iTkSdn[st.Y] - st.iTkSdn[st.X];
                        st.iEkSdn[st.Y] = ctx.iX; st.iEkSdn[st.X] = st.iTkSdn[st.X];
                    }
                }
                else if (st.RGY[st.X] == 1 && st.RGY[st.Y] == 1)
                {
                    st.iEkSdn[st.X] = st.iTkSdn[st.X]; st.iEkSdn[st.Y] = st.iTkSdn[st.Y];
                }
                else if ((st.RGY[st.X] == 1 && st.RGY[st.Y] == 0) || (st.RGY[st.X] == 0 && st.RGY[st.Y] == 1))
                {
                    if (st.iTkSdn[st.X] == st.iTkSdn[st.Y])
                    {
                        if (st.RGY[st.X] == 0) { st.iEkSdn[st.X] = 0; st.iEkSdn[st.Y] = st.iTkSdn[st.Y]; }
                        else { st.iEkSdn[st.Y] = 0; st.iEkSdn[st.X] = st.iTkSdn[st.Y]; }
                    }
                    else if (st.iTkSdn[st.X] > st.iTkSdn[st.Y])
                    {
                        if (st.RGY[st.X] == 0) { ctx.iX = st.iTkSdn[st.X] - st.iTkSdn[st.Y]; st.iEkSdn[st.X] = ctx.iX; st.iEkSdn[st.Y] = st.iTkSdn[st.Y]; }
                        else { ctx.iX = st.iTkSdn[st.Y] - st.iTkSdn[st.X]; st.iEkSdn[st.Y] = ctx.iX; st.iEkSdn[st.X] = st.iTkSdn[st.X]; }
                    }
                    else
                    {
                        if (st.RGY[st.X] == 0) { ctx.iX = st.iTkSdn[st.X] - st.iTkSdn[st.Y]; st.iEkSdn[st.X] = ctx.iX; st.iEkSdn[st.Y] = st.iTkSdn[st.Y]; }
                        else { ctx.iX = st.iTkSdn[st.Y] - st.iTkSdn[st.X]; st.iEkSdn[st.Y] = ctx.iX; st.iEkSdn[st.X] = st.iTkSdn[st.X]; }
                    }
                }
                st.iEkSdn[4] = st.iTkSdn[4];
                st.iEkSdn[5] = st.iTkSdn[5];
            }

            for (st.iQ = 1; st.iQ <= 12; st.iQ++)
                ctx.Txt += Space(ctx.iSp) + VbCStr(st.iEkSdn[st.iQ]);
            return ctx.Txt;
        }

        private static string EkdPtySodhan_Non_Parasar(AstroContext ctx, State st, string sTkSdn)
        {
            ctx.Txt = "";
            for (st.iQ = 1; st.iQ <= 12; st.iQ++)
                st.iTkSdn[st.iQ] = VbCInt(Mid(sTkSdn, st.iQ * 5, 1));

            for (int z = 1; z <= 5; z++)
            {
                st.X = VbCInt(Choose(z, "1", "2", "3", "9", "10"));
                st.Y = VbCInt(Choose(z, "8", "7", "6", "12", "11"));

                if (st.iTkSdn[st.X] == 0 || st.iTkSdn[st.Y] == 0)
                {
                    st.iEkSdn[st.X] = st.iTkSdn[st.X];
                    st.iEkSdn[st.Y] = st.iTkSdn[st.Y];
                    continue;
                }

                if (st.RGY[st.X] == 0 && st.RGY[st.Y] == 0)
                {
                    if (st.iTkSdn[st.X] == st.iTkSdn[st.Y])
                    {
                        st.iEkSdn[st.X] = 0; st.iEkSdn[st.Y] = 0;
                    }
                    else if (st.iTkSdn[st.X] < st.iTkSdn[st.Y])
                    {
                        st.iEkSdn[st.X] = st.iTkSdn[st.X]; st.iEkSdn[st.Y] = st.iTkSdn[st.X];
                    }
                    else
                    {
                        st.iEkSdn[st.Y] = st.iTkSdn[st.Y]; st.iEkSdn[st.X] = st.iTkSdn[st.Y];
                    }
                }
                else if (st.RGY[st.X] == 1 && st.RGY[st.Y] == 1)
                {
                    st.iEkSdn[st.X] = st.iTkSdn[st.X]; st.iEkSdn[st.Y] = st.iTkSdn[st.Y];
                }
                else if ((st.RGY[st.X] == 1 && st.RGY[st.Y] == 0) || (st.RGY[st.X] == 0 && st.RGY[st.Y] == 1))
                {
                    if (st.RGY[st.X] == 1 && st.RGY[st.X] == st.RGY[st.Y])
                    {
                        st.iEkSdn[st.X] = st.iTkSdn[st.X]; st.iEkSdn[st.Y] = 0;
                    }
                    else if (st.RGY[st.Y] == 1 && st.iTkSdn[st.X] == st.iTkSdn[st.Y])
                    {
                        st.iEkSdn[st.X] = 0; st.iEkSdn[st.Y] = st.iTkSdn[st.Y];
                    }
                    else if (st.RGY[st.X] == 1 && st.iTkSdn[st.X] < st.iTkSdn[st.Y])
                    {
                        st.iEkSdn[st.X] = st.iTkSdn[st.X]; st.iEkSdn[st.Y] = st.iTkSdn[st.X];
                    }
                    else if (st.RGY[st.Y] == 1 && st.iTkSdn[st.Y] < st.iTkSdn[st.X])
                    {
                        st.iEkSdn[st.Y] = st.iTkSdn[st.Y]; st.iEkSdn[st.X] = st.iTkSdn[st.Y];
                    }
                    else if (st.RGY[st.X] == 0 && st.iTkSdn[st.X] < st.iTkSdn[st.Y])
                    {
                        st.iEkSdn[st.X] = 0; st.iEkSdn[st.Y] = st.iTkSdn[st.Y];
                    }
                    else if (st.RGY[st.Y] == 0 && st.iTkSdn[st.Y] < st.iTkSdn[st.X])
                    {
                        st.iEkSdn[st.Y] = 0; st.iEkSdn[st.X] = st.iTkSdn[st.X];
                    }
                }
                st.iEkSdn[4] = st.iTkSdn[4];
                st.iEkSdn[5] = st.iTkSdn[5];
            }

            for (st.iQ = 1; st.iQ <= 12; st.iQ++)
                ctx.Txt += Space(ctx.iSp) + VbCStr(st.iEkSdn[st.iQ]);
            return ctx.Txt;
        }

        private static string Pind_Sodhan(AstroContext ctx, State st, string sEkdSdn)
        {
            int ix = 0, iy = 0;
            var iEkdSdn = new int[13];
            ctx.Txt = "";
            for (st.iQ = 1; st.iQ <= 12; st.iQ++)
                iEkdSdn[st.iQ] = VbCInt(Mid(sEkdSdn, st.iQ * 5, 1));

            for (int iRs = 1; iRs <= 12; iRs++)
            {
                ix += iEkdSdn[iRs] * st.iRM_Lst[iRs];
                for (st.iGr = 2; st.iGr <= 8; st.iGr++)
                {
                    if (ctx.iRasi[st.iGr] == iRs)
                        iy += iEkdSdn[iRs] * st.iGrPndLst[st.iGr];
                }
            }
            return VbCStr(ix) + "," + VbCStr(iy);
        }

        public static string Q12(AstroContext ctx, string txt, string text)
        {
            var te = new string[13];
            string res = Ql(txt, ctx.iSp);
            for (int z = 1; z <= 12; z++)
                res += Qr(te[z], ctx.iDescM);
            return res;
        }
    }
}
