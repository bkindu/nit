using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Core.Calculations
{
    /// <summary>
    /// Port of a3Functions_Gen.vb, a4Functions_Print_RTF.vb (formatting &amp; chart helpers),
    /// and a5Fill_Yearly_Muhurat_Data.vb.
    /// </summary>
    public static class GenAndPrintFunctions
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        // -----------------------------------------------------------------
        // String & Array Helpers (a3Functions_Gen)
        // -----------------------------------------------------------------

        public static void SortArray(string[] sData)
        {
            if (sData == null || sData.Length <= 2) return;
            int ub = sData.Length - 1;
            bool sorted = false;
            while (!sorted)
            {
                sorted = true;
                for (int x = 1; x <= ub - 1; x++)
                {
                    if (string.CompareOrdinal(sData[x], sData[x + 1]) > 0)
                    {
                        string temp = sData[x + 1];
                        sData[x + 1] = sData[x];
                        sData[x] = temp;
                        sorted = false;
                    }
                }
            }
        }

        public static void String_Builder(AstroContext ctx, string txt, string sDelimiter)
        {
            if (string.IsNullOrEmpty(txt) || VbCompat.Trim(txt) == sDelimiter) return;
            string[] parts = (txt ?? string.Empty).Split(new[] { sDelimiter }, StringSplitOptions.None);
            var arr = new string[parts.Length + 1];
            for (int ix = 1; ix <= parts.Length; ix++)
            {
                arr[ix] = VbCompat.Trim(parts[ix - 1]);
            }
            ctx.sData = arr;
        }

        public static DateTime Convert_DtStr10Char_to_DtType(AstroContext ctx, string txt)
        {
            if (!string.IsNullOrEmpty(AstronomyFunctions.Chk_Validity_Dt(ctx, txt)))
                return DateTime.FromOADate(0); // 1899-12-30
            int year = VbCompat.VbCInt(VbCompat.Right(txt, 4));
            int month = VbCompat.VbCInt(VbCompat.Mid(txt, 4, 2));
            int day = VbCompat.VbCInt(VbCompat.Left(txt, 2));
            return VbCompat.DateSerial(year, month, day);
        }

        // -----------------------------------------------------------------
        // Print Formatting Helpers (a4Functions_Print_RTF)
        // -----------------------------------------------------------------

        public static void tt(AstroContext ctx, string txt) => ctx.tt(txt);

        public static string Format_RA(AstroContext ctx, double dX)
        {
            string sText = string.Empty;
            if (dX < 0) sText = "-";
            dX = Math.Abs(dX);
            if (dX == 0) return " 0:00";

            string sTxt = "00" + VbCompat.Trim(VbCompat.VbStr(dX));
            if (VbCompat.InStr(sTxt, ".") == 0) sTxt += ".00";
            int iPos = VbCompat.InStr(sTxt, ".");
            return sText + VbCompat.Mid(sTxt, iPos - 2, 2) + ":" + VbCompat.Mid(sTxt, iPos + 1, 2);
        }

        public static string RAKV(AstroContext ctx, double dX)
        {
            if (dX == 0) return " 0:00:00:00";
            ctx.sTxt = "00" + VbCompat.Trim(dX.ToString("00.000000", Inv)) + "00.000000";
            ctx.iLen = VbCompat.InStr(ctx.sTxt, ".");
            return VbCompat.Mid(ctx.sTxt, ctx.iLen - 2, 2) + ":" +
                   VbCompat.Mid(ctx.sTxt, ctx.iLen + 1, 2) + ":" +
                   VbCompat.Mid(ctx.sTxt, ctx.iLen + 3, 2) + ":" +
                   VbCompat.Mid(ctx.sTxt, ctx.iLen + 5, 2);
        }

        public static string Format_RAKV(AstroContext ctx, double dX)
        {
            if (dX == 0) return " 0:00:00:00";
            string sTxt = "00" + VbCompat.Trim(dX.ToString("00.000000", Inv)) + "00.000000";
            int iPos = VbCompat.InStr(sTxt, ".");
            return VbCompat.Mid(sTxt, iPos - 2, 2) + ":" +
                   VbCompat.Mid(sTxt, iPos + 1, 2) + ":" +
                   VbCompat.Mid(sTxt, iPos + 3, 2) + ":" +
                   VbCompat.Mid(sTxt, iPos + 5, 2);
        }

        public static string RAK(AstroContext ctx, double dX)
        {
            if (dX == 0) return " 0:00:00";
            ctx.sTxt = "00" + VbCompat.Trim(VbCompat.VbStr(dX));
            if (VbCompat.InStr(ctx.sTxt, ".") == 0) ctx.sTxt += ".0000";
            ctx.iLen = VbCompat.InStr(ctx.sTxt, ".");
            return VbCompat.Mid(ctx.sTxt, ctx.iLen - 2, 2) + ":" +
                   VbCompat.Mid(ctx.sTxt, ctx.iLen + 1, 2) + ":" +
                   VbCompat.Mid(ctx.sTxt, ctx.iLen + 3, 2);
        }

        public static string Format_RAK(AstroContext ctx, double dX)
        {
            if (dX == 0) return " 0:00:00";
            string sTxt = "00" + VbCompat.Trim(VbCompat.VbStr(dX));
            if (VbCompat.InStr(sTxt, ".") == 0) sTxt += ".0000";
            int iPos = VbCompat.InStr(sTxt, ".");
            return VbCompat.Mid(sTxt, iPos - 2, 2) + ":" +
                   VbCompat.Mid(sTxt, iPos + 1, 2) + ":" +
                   VbCompat.Mid(sTxt, iPos + 3, 2);
        }

        public static string Kla(AstroContext ctx, double dX)
        {
            string sSign = " ";
            ctx.Txt = string.Empty;
            string res;
            if (dX == 0)
            {
                res = "  0.00";
            }
            else
            {
                int iSign = Math.Sign(dX);
                if (iSign == -1) sSign = "-";
                ctx.Txt = VbCompat.Trim(VbCompat.VbStr(VbCompat.VbRound(Math.Abs(dX), 2)));
                ctx.Txt = "   " + ctx.Txt;
                ctx.iLen = VbCompat.InStr(ctx.Txt, ".");
                if (ctx.iLen == 0)
                {
                    res = sSign + VbCompat.LTrim(ctx.Txt) + ".00";
                }
                else
                {
                    if (VbCompat.Mid(ctx.Txt, ctx.iLen + 2, 1) == string.Empty)
                        ctx.Txt += "0";
                    res = VbCompat.Mid(ctx.Txt, ctx.iLen - 3, 3) + "." +
                          VbCompat.Mid(ctx.Txt, ctx.iLen + 1, 2);
                    if (VbCompat.Mid(res, 3, 1) == " ")
                        res = "  0" + VbCompat.Trim(res);
                }
            }
            return VbCompat.Right("   " + res, 6) + sSign;
        }

        public static string Kala(AstroContext ctx, double dX)
        {
            if (dX == 0) return "  0:00";
            string raw = VbCompat.VbCStr(dX);
            if (VbCompat.InStr(raw, ".") == 0) return raw;

            int iSign = Math.Sign(dX);
            string sSign = iSign == -1 ? "-" : " ";
            ctx.sTxt = "     " + VbCompat.Trim(VbCompat.VbStr(AstronomyFunctions.FNDM(ctx, Math.Abs(dX))));
            int iPos = VbCompat.InStr(ctx.sTxt, ".");
            if (iPos == 0)
            {
                ctx.sTxt += ".00";
                iPos = VbCompat.InStr(ctx.sTxt, ".");
            }
            string kala = VbCompat.Mid(ctx.sTxt, iPos - 3, 3) + ":" +
                          VbCompat.Mid(ctx.sTxt, iPos + 1, 2) + sSign;
            if (VbCompat.Mid(kala, 3, 1) == " ")
                kala = "  0" + VbCompat.Trim(kala);
            return kala;
        }

        public static string Qr(string txt, int times)
        {
            txt = txt ?? string.Empty;
            if (VbCompat.Right(txt, 1) == "-")
                return VbCompat.Right(VbCompat.Space(times) + VbCompat.Trim(txt), times);
            return VbCompat.Right(VbCompat.Space(times) + VbCompat.Trim(txt) + " ", times);
        }

        public static string Ql(string txt, int times)
            => VbCompat.Left((txt ?? string.Empty) + VbCompat.Space(times), times);

        public static string Replicate(string sSym, int iTimes)
        {
            var sb = new StringBuilder();
            for (int ix = 1; ix <= iTimes; ix++) sb.Append(sSym);
            sb.Append('\r');
            return sb.ToString();
        }

        public static void Print_NewPage(AstroContext ctx)
        {
            ctx.ibkNewPage += 1;
            ctx.tt("Page No. :" + VbCompat.Trim(ctx.ibkNewPage.ToString(Inv)));
            if (ctx.ibkNewPage != 30)
                ctx.tt("\f");
        }

        public static void PrintTxtCentered50(AstroContext ctx, string txt)
        {
            int count = VbCompat.VbCInt(50.0 - VbCompat.Len(txt) / 2.0);
            ctx.tt(VbCompat.Space(count) + txt);
        }

        public static void PrintTxtCentered50_VbDotNet(AstroContext ctx, string txt)
        {
            int count = VbCompat.VbCInt(50.0 - (txt?.Length ?? 0) / 2.0);
            ctx.tt(VbCompat.Space(count) + txt);
        }

        public static void PrintTopMargin6Rows(AstroContext ctx)
        {
            for (int z = 1; z <= 6; z++) ctx.tt(string.Empty);
        }

        public static void Print_Title_and_Line_of_9plts(AstroContext ctx, string sTxt)
        {
            const int iSp1 = 4;
            ctx.tt(string.Empty);
            ctx.tt(VbCompat.Space(VbCompat.VbCInt(50.0 - VbCompat.Len(sTxt) / 2.0)) + sTxt);
            ctx.tt(VbCompat.Space(ctx.iLM) + VbCompat.StrDup(ctx.iLnl, '-'));
            ctx.tt(VbCompat.Space(ctx.iLM) + Ql("PLANETS->", 17) +
                   "SUR" + VbCompat.Space(iSp1) + "CHA" + VbCompat.Space(iSp1) +
                   "MAN" + VbCompat.Space(iSp1) + "BUD" + VbCompat.Space(iSp1) +
                   "GUR" + VbCompat.Space(iSp1) + "SUK" + VbCompat.Space(iSp1) +
                   "SAN" + VbCompat.Space(iSp1) + "RAH" + VbCompat.Space(iSp1) + "KET");
            ctx.tt(VbCompat.Space(ctx.iLM) + VbCompat.StrDup(ctx.iLnl, '-'));
        }

        public static void Print_Title_and_Line_of_7plts(AstroContext ctx, string sTxt)
        {
            const int iSp1 = 7;
            ctx.tt(string.Empty);
            ctx.tt(VbCompat.Space(VbCompat.VbCInt(50.0 - VbCompat.Len(sTxt) / 2.0)) + sTxt);
            ctx.tt(VbCompat.Space(ctx.iLM) + VbCompat.StrDup(ctx.iLnl, '-'));
            ctx.tt(VbCompat.Space(ctx.iLM) + Ql("DESCRIPTION", 18) +
                   "SUR" + VbCompat.Space(iSp1) + "CHA" + VbCompat.Space(iSp1) +
                   "MAN" + VbCompat.Space(iSp1) + "BUD" + VbCompat.Space(iSp1) +
                   "GUR" + VbCompat.Space(iSp1) + "SUK" + VbCompat.Space(iSp1) +
                   "SAN" + VbCompat.Space(iSp1));
            ctx.tt(VbCompat.Space(ctx.iLM) + VbCompat.StrDup(ctx.iLnl, '-'));
        }

        // -----------------------------------------------------------------
        // ASCII Kundli Renderers (a3Functions_Gen)
        // -----------------------------------------------------------------

        public static string Print_Kundli_Sng(AstroContext ctx)
        {
            int iRashiNum = 0;
            int[] dh = new int[13];
            var sRsiNum = new string[13];
            var sPltPos = new string[13, 13];

            ctx.iSp = ctx.iKundaliTabSetting != 0 ? ctx.iKundaliTabSetting : 10;

            for (int iHs = 1; iHs <= 12; iHs++)
            {
                dh[iHs] = ctx.Lag;
                if (ctx.Sun == ctx.Lag) { iRashiNum++; sPltPos[iHs, iRashiNum] = "SUR"; }
                if (ctx.Mon == ctx.Lag) { iRashiNum++; sPltPos[iHs, iRashiNum] = "CHA"; }
                if (ctx.Mar == ctx.Lag) { iRashiNum++; sPltPos[iHs, iRashiNum] = "MGL"; }
                if (ctx.Mer == ctx.Lag) { iRashiNum++; sPltPos[iHs, iRashiNum] = "BUD"; }
                if (ctx.Jup == ctx.Lag) { iRashiNum++; sPltPos[iHs, iRashiNum] = "GUR"; }
                if (ctx.Ven == ctx.Lag) { iRashiNum++; sPltPos[iHs, iRashiNum] = "SUK"; }
                if (ctx.Sat == ctx.Lag) { iRashiNum++; sPltPos[iHs, iRashiNum] = "SAN"; }
                if (ctx.Rah == ctx.Lag) { iRashiNum++; sPltPos[iHs, iRashiNum] = "RAH"; }
                if (ctx.Ket == ctx.Lag) { iRashiNum++; sPltPos[iHs, iRashiNum] = "KET"; }
                if (ctx.Lag == 12) ctx.Lag = 0;

                for (int iLup = iRashiNum + 1; iLup <= 9; iLup++)
                    sPltPos[iHs, iLup] = "   ";

                ctx.Lag += 1;
                iRashiNum = 0;
            }

            for (int iLup = 1; iLup <= 12; iLup++)
                sRsiNum[iLup] = VbCompat.Right("  " + VbCompat.VbStr(dh[iLup]), 2);

            string sp = VbCompat.Space(ctx.iSp) + VbCompat.Space(5);
            var sb = new StringBuilder(1600);

            // LINE 1
            sb.Append(sp).Append(VbCompat.StrDup(61, '#'));
            // LINE 2
            sb.Append('\r').Append(sp).Append("# ###   ").Append(sPltPos[2, 8]).Append(' ')
              .Append(sPltPos[2, 4]).Append(' ').Append(sPltPos[2, 5]).Append(' ').Append(sPltPos[2, 7])
              .Append("   ###   ###   ").Append(sPltPos[12, 8]).Append(' ')
              .Append(sPltPos[12, 4]).Append(' ').Append(sPltPos[12, 5]).Append(' ').Append(sPltPos[12, 7])
              .Append("   ### #");
            // LINE 3
            sb.Append('\r').Append(sp).Append("#    ###  ").Append(sPltPos[2, 2]).Append(' ')
              .Append(sPltPos[2, 1]).Append(' ').Append(sPltPos[2, 3]).Append("  ###         ###  ")
              .Append(sPltPos[12, 2]).Append(' ').Append(sPltPos[12, 1]).Append(' ').Append(sPltPos[12, 3])
              .Append("  ###    #");
            // LINE 4
            sb.Append('\r').Append(sp).Append("# ").Append(sPltPos[3, 8]).Append("   ### ")
              .Append(sPltPos[2, 6]).Append(' ').Append(sRsiNum[2]).Append("  ###               ###  ")
              .Append(sRsiNum[12]).Append(' ').Append(sPltPos[12, 6]).Append(" ###       #");
            // LINE 5
            sb.Append('\r').Append(sp).Append("# ").Append(sPltPos[3, 2]).Append(' ')
              .Append(sPltPos[3, 6]).Append("  ###   ###         LAG         ###   ###  ")
              .Append(sPltPos[11, 6]).Append(' ').Append(sPltPos[11, 2]).Append(" #");
            // LINE 6
            sb.Append('\r').Append(sp).Append("# ").Append(sPltPos[3, 3]).Append(' ')
              .Append(sPltPos[3, 1]).Append(' ').Append(sPltPos[3, 7]).Append(" ###      ")
              .Append(sPltPos[1, 5]).Append(' ').Append(sPltPos[1, 1]).Append(' ')
              .Append(sPltPos[1, 2]).Append(' ').Append(sPltPos[1, 6]).Append("      ### ")
              .Append(sPltPos[11, 5]).Append(' ').Append(sPltPos[11, 1]).Append(' ')
              .Append(sPltPos[11, 4]).Append(" #");
            // LINE 7
            sb.Append('\r').Append(sp).Append("# ").Append(sPltPos[3, 4]).Append(' ')
              .Append(sPltPos[3, 5]).Append("  ###   ###   ").Append(sPltPos[1, 7]).Append(' ')
              .Append(sPltPos[1, 3]).Append(' ').Append(sPltPos[1, 4]).Append(' ').Append(sPltPos[1, 8])
              .Append("   ###   ###  ").Append(sPltPos[11, 7]).Append(' ').Append(sPltPos[11, 3]).Append(" #");
            // LINE 8
            sb.Append('\r').Append(sp).Append("# ").Append(sRsiNum[3]).Append("    ###         ###      ")
              .Append(sRsiNum[1]).Append("       ###         ### ").Append(sPltPos[11, 8])
              .Append(sRsiNum[11]).Append(" #");
            // LINE 9
            sb.Append('\r').Append(sp).Append("#    ###   ").Append(sPltPos[4, 5]).Append("  ")
              .Append(sPltPos[4, 6]).Append("    ###         ###    ").Append(sPltPos[10, 7]).Append("  ")
              .Append(sPltPos[10, 8]).Append("   ###    #");
            // LINE 10
            sb.Append('\r').Append(sp).Append("# ###      ").Append(sPltPos[4, 2]).Append("  ")
              .Append(sPltPos[4, 3]).Append("       ###   ###       ").Append(sPltPos[10, 3]).Append("  ")
              .Append(sPltPos[10, 4]).Append("      ### #");
            // LINE 11
            sb.Append('\r').Append(sp).Append("##         ").Append(sPltPos[4, 1]).Append("  ")
              .Append(sPltPos[4, 4]).Append("   ").Append(sRsiNum[4]).Append("     ###    ")
              .Append(sRsiNum[10]).Append("    ").Append(sPltPos[10, 1]).Append("  ")
              .Append(sPltPos[10, 2]).Append("         ##");
            // LINE 12
            sb.Append('\r').Append(sp).Append("# ###      ").Append(sPltPos[4, 7]).Append("  ")
              .Append(sPltPos[4, 8]).Append("       ###   ###       ").Append(sPltPos[10, 5]).Append("  ")
              .Append(sPltPos[10, 6]).Append("      ### #");
            // LINE 13
            sb.Append('\r').Append(sp).Append("#    ###               ###   ").Append(sRsiNum[7])
              .Append("    ###               ###    #");
            // LINE 14
            sb.Append('\r').Append(sp).Append("# ").Append(sRsiNum[5])
              .Append("    ###         ###               ###         ###    ").Append(sRsiNum[9]).Append(" #");
            // LINE 15
            sb.Append('\r').Append(sp).Append("# ").Append(sPltPos[5, 3]).Append(' ')
              .Append(sPltPos[5, 2]).Append("  ###   ###       ").Append(sPltPos[7, 4]).Append(' ')
              .Append(sPltPos[7, 5]).Append("       ###   ###  ").Append(sPltPos[9, 3]).Append(' ')
              .Append(sPltPos[9, 2]).Append(" #");
            // LINE 16
            sb.Append('\r').Append(sp).Append("# ").Append(sPltPos[5, 4]).Append(' ')
              .Append(sPltPos[5, 1]).Append(' ').Append(sPltPos[5, 7]).Append(" ###      ")
              .Append(sPltPos[7, 2]).Append(' ').Append(sPltPos[7, 1]).Append(' ').Append(sPltPos[7, 3])
              .Append(' ').Append(sPltPos[7, 6]).Append("      ### ").Append(sPltPos[9, 4]).Append(' ')
              .Append(sPltPos[9, 1]).Append(' ').Append(sPltPos[9, 5]).Append(" #");
            // LINE 17
            sb.Append('\r').Append(sp).Append("# ").Append(sPltPos[5, 5]).Append(' ')
              .Append(sPltPos[5, 6]).Append("  ###   ###       ").Append(sPltPos[7, 7]).Append(' ')
              .Append(sPltPos[7, 8]).Append("       ###   ###  ").Append(sPltPos[9, 6]).Append(' ')
              .Append(sPltPos[9, 7]).Append(" #");
            // LINE 18
            sb.Append('\r').Append(sp).Append("# ").Append(sPltPos[5, 8]).Append("   ### ")
              .Append(sPltPos[6, 1]).Append(' ').Append(sRsiNum[6]).Append("  ###               ### ")
              .Append(sRsiNum[8]).Append(' ').Append(sPltPos[8, 1]).Append("  ###   ")
              .Append(sPltPos[9, 8]).Append(" #");
            // LINE 19
            sb.Append('\r').Append(sp).Append("#    ###  ").Append(sPltPos[6, 4]).Append(' ')
              .Append(sPltPos[6, 2]).Append(' ').Append(sPltPos[6, 3]).Append("  ###         ###  ")
              .Append(sPltPos[8, 4]).Append(' ').Append(sPltPos[8, 2]).Append(' ').Append(sPltPos[8, 3])
              .Append("  ###    #");
            // LINE 20
            sb.Append('\r').Append(sp).Append("# ###   ").Append(sPltPos[6, 5]).Append(' ')
              .Append(sPltPos[6, 6]).Append(' ').Append(sPltPos[6, 7]).Append(' ').Append(sPltPos[6, 8])
              .Append("   ###   ###   ").Append(sPltPos[8, 5]).Append(' ').Append(sPltPos[8, 6]).Append(' ')
              .Append(sPltPos[8, 7]).Append(' ').Append(sPltPos[8, 8]).Append("   ### #");
            // LINE 21
            sb.Append('\r').Append(sp).Append(VbCompat.StrDup(61, '#'));

            return sb.ToString();
        }

        public static string Print2Kundlies(AstroContext ctx)
        {
            int[] dh = new int[13], dh1 = new int[13];
            var sPltPos = new string[13, 13];
            var sPltPos1 = new string[13, 13];
            var sRsiNum = new string[13];
            var sRsiNum1 = new string[13];

            if (ctx.iKundaliTabSetting == 0) ctx.iKundaliTabSetting = 7;

            int iRsi = 0, iRsi1 = 0;
            for (int iHs = 1; iHs <= 12; iHs++)
            {
                dh[iHs] = ctx.Lag;
                dh1[iHs] = ctx.Lag1;
                if (ctx.Sun == ctx.Lag) { iRsi++; sPltPos[iHs, iRsi] = "SUR"; }
                if (ctx.Sun1 == ctx.Lag1) { iRsi1++; sPltPos1[iHs, iRsi1] = "SUR"; }
                if (ctx.Mon == ctx.Lag) { iRsi++; sPltPos[iHs, iRsi] = "CHA"; }
                if (ctx.Mon1 == ctx.Lag1) { iRsi1++; sPltPos1[iHs, iRsi1] = "CHA"; }
                if (ctx.Mar == ctx.Lag) { iRsi++; sPltPos[iHs, iRsi] = "MGL"; }
                if (ctx.Mar1 == ctx.Lag1) { iRsi1++; sPltPos1[iHs, iRsi1] = "MGL"; }
                if (ctx.Mer == ctx.Lag) { iRsi++; sPltPos[iHs, iRsi] = "BUD"; }
                if (ctx.Mer1 == ctx.Lag1) { iRsi1++; sPltPos1[iHs, iRsi1] = "BUD"; }
                if (ctx.Jup == ctx.Lag) { iRsi++; sPltPos[iHs, iRsi] = "GUR"; }
                if (ctx.Jup1 == ctx.Lag1) { iRsi1++; sPltPos1[iHs, iRsi1] = "GUR"; }
                if (ctx.Ven == ctx.Lag) { iRsi++; sPltPos[iHs, iRsi] = "SUK"; }
                if (ctx.Ven1 == ctx.Lag1) { iRsi1++; sPltPos1[iHs, iRsi1] = "SUK"; }
                if (ctx.Sat == ctx.Lag) { iRsi++; sPltPos[iHs, iRsi] = "SAN"; }
                if (ctx.Sat1 == ctx.Lag1) { iRsi1++; sPltPos1[iHs, iRsi1] = "SAN"; }
                if (ctx.Rah == ctx.Lag) { iRsi++; sPltPos[iHs, iRsi] = "RAH"; }
                if (ctx.Rah1 == ctx.Lag1) { iRsi1++; sPltPos1[iHs, iRsi1] = "RAH"; }
                if (ctx.Ket == ctx.Lag) { iRsi++; sPltPos[iHs, iRsi] = "KET"; }
                if (ctx.Ket1 == ctx.Lag1) { iRsi1++; sPltPos1[iHs, iRsi1] = "KET"; }
                if (ctx.Lag == 12) ctx.Lag = 0;
                if (ctx.Lag1 == 12) ctx.Lag1 = 0;

                for (int iLup = iRsi + 1; iLup <= 9; iLup++) sPltPos[iHs, iLup] = "   ";
                for (int iLup = iRsi1 + 1; iLup <= 9; iLup++) sPltPos1[iHs, iLup] = "   ";

                ctx.Lag += 1;
                ctx.Lag1 += 1;
                iRsi = 0;
                iRsi1 = 0;
            }

            for (int z = 1; z <= 12; z++)
            {
                sRsiNum[z] = VbCompat.Right("  " + VbCompat.VbCStr(dh[z]), 2);
                sRsiNum1[z] = VbCompat.Right("  " + VbCompat.VbCStr(dh1[z]), 2);
            }
            ctx.iSp = 0;

            var sb = new StringBuilder(3200);
            sb.Append(VbCompat.StrDup(61, '#')).Append("  ").Append(VbCompat.StrDup(61, '#'));

            sb.Append('\r')
              .Append("# ###   ").Append(sPltPos[2, 8]).Append(' ').Append(sPltPos[2, 4]).Append(' ').Append(sPltPos[2, 5]).Append(' ').Append(sPltPos[2, 7]).Append("   ###   ###   ").Append(sPltPos[12, 8]).Append(' ').Append(sPltPos[12, 4]).Append(' ').Append(sPltPos[12, 5]).Append(' ').Append(sPltPos[12, 7]).Append("   ### #")
              .Append("  ")
              .Append("# ###   ").Append(sPltPos1[2, 8]).Append(' ').Append(sPltPos1[2, 4]).Append(' ').Append(sPltPos1[2, 5]).Append(' ').Append(sPltPos1[2, 7]).Append("   ###   ###   ").Append(sPltPos1[12, 8]).Append(' ').Append(sPltPos1[12, 4]).Append(' ').Append(sPltPos1[12, 5]).Append(' ').Append(sPltPos1[12, 7]).Append("   ### #");

            sb.Append('\r')
              .Append("#    ###  ").Append(sPltPos[2, 2]).Append(' ').Append(sPltPos[2, 1]).Append(' ').Append(sPltPos[2, 3]).Append("  ###         ###  ").Append(sPltPos[12, 2]).Append(' ').Append(sPltPos[12, 1]).Append(' ').Append(sPltPos[12, 3]).Append("  ###    #")
              .Append("  ")
              .Append("#    ###  ").Append(sPltPos1[2, 2]).Append(' ').Append(sPltPos1[2, 1]).Append(' ').Append(sPltPos1[2, 3]).Append("  ###         ###  ").Append(sPltPos1[12, 2]).Append(' ').Append(sPltPos1[12, 1]).Append(' ').Append(sPltPos1[12, 3]).Append("  ###    #");

            sb.Append('\r')
              .Append("# ").Append(sPltPos[3, 8]).Append("   ### ").Append(sPltPos[2, 6]).Append(' ').Append(sRsiNum[2]).Append("  ###               ###  ").Append(sRsiNum[12]).Append(' ').Append(sPltPos[12, 6]).Append(" ###       #")
              .Append("  ")
              .Append("# ").Append(sPltPos1[3, 8]).Append("   ### ").Append(sPltPos1[2, 6]).Append(' ').Append(sRsiNum1[2]).Append("  ###               ###  ").Append(sRsiNum1[12]).Append(' ').Append(sPltPos1[12, 6]).Append(" ###       #");

            sb.Append('\r')
              .Append("# ").Append(sPltPos[3, 2]).Append(' ').Append(sPltPos[3, 6]).Append("  ###   ###         LAG         ###   ###  ").Append(sPltPos[11, 6]).Append(' ').Append(sPltPos[11, 2]).Append(" #")
              .Append("  ")
              .Append("# ").Append(sPltPos1[3, 2]).Append(' ').Append(sPltPos1[3, 6]).Append("  ###   ###         LAG         ###   ###  ").Append(sPltPos1[11, 6]).Append(' ').Append(sPltPos1[11, 2]).Append(" #");

            sb.Append('\r')
              .Append("# ").Append(sPltPos[3, 3]).Append(' ').Append(sPltPos[3, 1]).Append(' ').Append(sPltPos[3, 7]).Append(" ###      ").Append(sPltPos[1, 5]).Append(' ').Append(sPltPos[1, 1]).Append(' ').Append(sPltPos[1, 2]).Append(' ').Append(sPltPos[1, 6]).Append("      ### ").Append(sPltPos[11, 5]).Append(' ').Append(sPltPos[11, 1]).Append(' ').Append(sPltPos[11, 4]).Append(" #")
              .Append("  ")
              .Append("# ").Append(sPltPos1[3, 3]).Append(' ').Append(sPltPos1[3, 1]).Append(' ').Append(sPltPos1[3, 7]).Append(" ###      ").Append(sPltPos1[1, 5]).Append(' ').Append(sPltPos1[1, 1]).Append(' ').Append(sPltPos1[1, 2]).Append(' ').Append(sPltPos1[1, 6]).Append("      ### ").Append(sPltPos1[11, 5]).Append(' ').Append(sPltPos1[11, 1]).Append(' ').Append(sPltPos1[11, 4]).Append(" #");

            sb.Append('\r')
              .Append("# ").Append(sPltPos[3, 4]).Append(' ').Append(sPltPos[3, 5]).Append("  ###   ###   ").Append(sPltPos[1, 7]).Append(' ').Append(sPltPos[1, 3]).Append(' ').Append(sPltPos[1, 4]).Append(' ').Append(sPltPos[1, 8]).Append("   ###   ###  ").Append(sPltPos[11, 7]).Append(' ').Append(sPltPos[11, 3]).Append(" #")
              .Append("  ")
              .Append("# ").Append(sPltPos1[3, 4]).Append(' ').Append(sPltPos1[3, 5]).Append("  ###   ###   ").Append(sPltPos1[1, 7]).Append(' ').Append(sPltPos1[1, 3]).Append(' ').Append(sPltPos1[1, 4]).Append(' ').Append(sPltPos1[1, 8]).Append("   ###   ###  ").Append(sPltPos1[11, 7]).Append(' ').Append(sPltPos1[11, 3]).Append(" #");

            sb.Append('\r')
              .Append("# ").Append(sRsiNum[3]).Append("    ###         ###      ").Append(sRsiNum[1]).Append("       ###         ### ").Append(sPltPos[11, 8]).Append(sRsiNum[11]).Append(" #")
              .Append("  ")
              .Append("# ").Append(sRsiNum1[3]).Append("    ###         ###      ").Append(sRsiNum1[1]).Append("       ###         ### ").Append(sPltPos1[11, 8]).Append(sRsiNum1[11]).Append(" #");

            sb.Append('\r')
              .Append("#    ###   ").Append(sPltPos[4, 5]).Append("  ").Append(sPltPos[4, 6]).Append("    ###         ###    ").Append(sPltPos[10, 7]).Append("  ").Append(sPltPos[10, 8]).Append("   ###    #")
              .Append("  ")
              .Append("#    ###   ").Append(sPltPos1[4, 5]).Append("  ").Append(sPltPos1[4, 6]).Append("    ###         ###    ").Append(sPltPos1[10, 7]).Append("  ").Append(sPltPos1[10, 8]).Append("   ###    #");

            sb.Append('\r')
              .Append("# ###      ").Append(sPltPos[4, 2]).Append("  ").Append(sPltPos[4, 3]).Append("       ###   ###       ").Append(sPltPos[10, 3]).Append("  ").Append(sPltPos[10, 4]).Append("      ### #")
              .Append("  ")
              .Append("# ###      ").Append(sPltPos1[4, 2]).Append("  ").Append(sPltPos1[4, 3]).Append("       ###   ###       ").Append(sPltPos1[10, 3]).Append("  ").Append(sPltPos1[10, 4]).Append("      ### #");

            sb.Append('\r')
              .Append("##         ").Append(sPltPos[4, 1]).Append("  ").Append(sPltPos[4, 4]).Append("   ").Append(sRsiNum[4]).Append("     ###    ").Append(sRsiNum[10]).Append("    ").Append(sPltPos[10, 1]).Append("  ").Append(sPltPos[10, 2]).Append("         ##")
              .Append("  ")
              .Append("##         ").Append(sPltPos1[4, 1]).Append("  ").Append(sPltPos1[4, 4]).Append("   ").Append(sRsiNum1[4]).Append("     ###    ").Append(sRsiNum1[10]).Append("    ").Append(sPltPos1[10, 1]).Append("  ").Append(sPltPos1[10, 2]).Append("         ##");

            sb.Append('\r')
              .Append("# ###      ").Append(sPltPos[4, 7]).Append("  ").Append(sPltPos[4, 8]).Append("       ###   ###       ").Append(sPltPos[10, 5]).Append("  ").Append(sPltPos[10, 6]).Append("      ### #")
              .Append("  ")
              .Append("# ###      ").Append(sPltPos1[4, 7]).Append("  ").Append(sPltPos1[4, 8]).Append("       ###   ###       ").Append(sPltPos1[10, 5]).Append("  ").Append(sPltPos1[10, 6]).Append("      ### #");

            sb.Append('\r')
              .Append("#    ###               ###   ").Append(sRsiNum[7]).Append("    ###               ###    #")
              .Append("  ")
              .Append("#    ###               ###   ").Append(sRsiNum1[7]).Append("    ###               ###    #");

            sb.Append('\r')
              .Append("# ").Append(sRsiNum[5]).Append("    ###         ###               ###         ###    ").Append(sRsiNum[9]).Append(" #")
              .Append("  ")
              .Append("# ").Append(sRsiNum1[5]).Append("    ###         ###               ###         ###    ").Append(sRsiNum1[9]).Append(" #");

            sb.Append('\r')
              .Append("# ").Append(sPltPos[5, 3]).Append(' ').Append(sPltPos[5, 2]).Append("  ###   ###       ").Append(sPltPos[7, 4]).Append(' ').Append(sPltPos[7, 5]).Append("       ###   ###  ").Append(sPltPos[9, 3]).Append(' ').Append(sPltPos[9, 2]).Append(" #")
              .Append("  ")
              .Append("# ").Append(sPltPos1[5, 3]).Append(' ').Append(sPltPos1[5, 2]).Append("  ###   ###       ").Append(sPltPos1[7, 4]).Append(' ').Append(sPltPos1[7, 5]).Append("       ###   ###  ").Append(sPltPos1[9, 3]).Append(' ').Append(sPltPos1[9, 2]).Append(" #");

            sb.Append('\r')
              .Append("# ").Append(sPltPos[5, 4]).Append(' ').Append(sPltPos[5, 1]).Append(' ').Append(sPltPos[5, 7]).Append(" ###      ").Append(sPltPos[7, 2]).Append(' ').Append(sPltPos[7, 1]).Append(' ').Append(sPltPos[7, 3]).Append(' ').Append(sPltPos[7, 6]).Append("      ### ").Append(sPltPos[9, 4]).Append(' ').Append(sPltPos[9, 1]).Append(' ').Append(sPltPos[9, 5]).Append(" #")
              .Append("  ")
              .Append("# ").Append(sPltPos1[5, 4]).Append(' ').Append(sPltPos1[5, 1]).Append(' ').Append(sPltPos1[5, 7]).Append(" ###      ").Append(sPltPos1[7, 2]).Append(' ').Append(sPltPos1[7, 1]).Append(' ').Append(sPltPos1[7, 3]).Append(' ').Append(sPltPos1[7, 6]).Append("      ### ").Append(sPltPos1[9, 4]).Append(' ').Append(sPltPos1[9, 1]).Append(' ').Append(sPltPos1[9, 5]).Append(" #");

            sb.Append('\r')
              .Append("# ").Append(sPltPos[5, 5]).Append(' ').Append(sPltPos[5, 6]).Append("  ###   ###       ").Append(sPltPos[7, 7]).Append(' ').Append(sPltPos[7, 8]).Append("       ###   ###  ").Append(sPltPos[9, 6]).Append(' ').Append(sPltPos[9, 7]).Append(" #")
              .Append("  ")
              .Append("# ").Append(sPltPos1[5, 5]).Append(' ').Append(sPltPos1[5, 6]).Append("  ###   ###       ").Append(sPltPos1[7, 7]).Append(' ').Append(sPltPos1[7, 8]).Append("       ###   ###  ").Append(sPltPos1[9, 6]).Append(' ').Append(sPltPos1[9, 7]).Append(" #");

            sb.Append('\r')
              .Append("# ").Append(sPltPos[5, 8]).Append("   ### ").Append(sPltPos[6, 1]).Append(' ').Append(sRsiNum[6]).Append("  ###               ### ").Append(sRsiNum[8]).Append(' ').Append(sPltPos[8, 1]).Append("  ###   ").Append(sPltPos[9, 8]).Append(" #")
              .Append("  ")
              .Append("# ").Append(sPltPos1[5, 8]).Append("   ### ").Append(sPltPos1[6, 1]).Append(' ').Append(sRsiNum1[6]).Append("  ###               ### ").Append(sRsiNum1[8]).Append(' ').Append(sPltPos1[8, 1]).Append("  ###   ").Append(sPltPos1[9, 8]).Append(" #");

            sb.Append('\r')
              .Append("#    ### ").Append(sPltPos[6, 4]).Append(' ').Append(sPltPos[6, 2]).Append(' ').Append(sPltPos[6, 3]).Append("   ###         ###  ").Append(sPltPos[8, 4]).Append(' ').Append(sPltPos[8, 2]).Append(' ').Append(sPltPos[8, 3]).Append("  ###    #")
              .Append("  ")
              .Append("#    ### ").Append(sPltPos1[6, 4]).Append(' ').Append(sPltPos1[6, 2]).Append(' ').Append(sPltPos1[6, 3]).Append("   ###         ###  ").Append(sPltPos1[8, 4]).Append(' ').Append(sPltPos1[8, 2]).Append(' ').Append(sPltPos1[8, 3]).Append("  ###    #");

            sb.Append('\r')
              .Append("# ###   ").Append(sPltPos[6, 5]).Append(' ').Append(sPltPos[6, 6]).Append(' ').Append(sPltPos[6, 7]).Append(' ').Append(sPltPos[6, 8]).Append("   ###   ###   ").Append(sPltPos[8, 5]).Append(' ').Append(sPltPos[8, 6]).Append(' ').Append(sPltPos[8, 7]).Append(' ').Append(sPltPos[8, 8]).Append("   ### #")
              .Append("  ")
              .Append("# ###   ").Append(sPltPos1[6, 5]).Append(' ').Append(sPltPos1[6, 6]).Append(' ').Append(sPltPos1[6, 7]).Append(' ').Append(sPltPos1[6, 8]).Append("   ###   ###   ").Append(sPltPos1[8, 5]).Append(' ').Append(sPltPos1[8, 6]).Append(' ').Append(sPltPos1[8, 7]).Append(' ').Append(sPltPos1[8, 8]).Append("   ### #");

            sb.Append('\r')
              .Append(VbCompat.StrDup(61, '#')).Append("  ").Append(VbCompat.StrDup(61, '#'));

            ctx.iSp = 5;
            return sb.ToString();
        }

        // -----------------------------------------------------------------
        // Uday_Astha (a3Functions_Gen)
        // -----------------------------------------------------------------

        public static string Uday_Astha(AstroContext ctx, double dJDFx)
        {
            if (dJDFx < 18263 && dJDFx > 54787)
                return string.Empty;

            if (!string.IsNullOrEmpty(ctx.sBirthDt) && ctx.sBirthDt.Length >= 10)
                ctx.Txt = VbCompat.Mid(ctx.sBirthDt, 7, 4) + VbCompat.Mid(ctx.sBirthDt, 4, 2) + VbCompat.Mid(ctx.sBirthDt, 1, 2);

            for (int z = 0; z <= 10; z++) ctx.iUA[z] = 0;

            var rows = ctx.Providers?.UdayAstha?.GetAllOrdered();
            if (rows == null || rows.Count == 0)
            {
                for (int iTaraGrah = 4; iTaraGrah <= 8; iTaraGrah++)
                {
                    ctx.iUA[iTaraGrah] = 0;
                    ctx.sUdayAsta[iTaraGrah] = "Uday";
                }
                return "Result in iUA(4-8) and sUdayAstha(4-8)";
            }

            for (int iTaraGrah = 4; iTaraGrah <= 8; iTaraGrah++)
            {
                foreach (var row in rows)
                {
                    double dJdfUa;
                    string sRaw;
                    switch (iTaraGrah)
                    {
                        case 4: ctx.sCol = "JDF_Mar"; dJdfUa = row.JdfMar; sRaw = row.MarUa; break;
                        case 5: ctx.sCol = "JDF_Mer"; dJdfUa = row.JdfMer; sRaw = row.MerUa; break;
                        case 6: ctx.sCol = "JDF_Jup"; dJdfUa = row.JdfJup; sRaw = row.JupUa; break;
                        case 7: ctx.sCol = "JDF_Ven"; dJdfUa = row.JdfVen; sRaw = row.VenUa; break;
                        default: ctx.sCol = "JDF_Sat"; dJdfUa = row.JdfSat; sRaw = row.SatUa; break;
                    }

                    if (dJdfUa > dJDFx)
                    {
                        string sUdaiAsta = sRaw ?? string.Empty;
                        if (sUdaiAsta == "A")
                        {
                            ctx.iUA[iTaraGrah] = 0;
                            ctx.sUdayAsta[iTaraGrah] = "Uday";
                        }
                        else
                        {
                            ctx.iUA[iTaraGrah] = 1;
                            ctx.sUdayAsta[iTaraGrah] = "Astha";
                        }
                        break;
                    }
                }
            }

            return "Result in iUA(4-8) and sUdayAstha(4-8)";
        }

        // -----------------------------------------------------------------
        // Muhurat Dosha & Yearly Data (a3Functions_Gen + a5Fill_Yearly_Muhurat_Data)
        // -----------------------------------------------------------------

        public static string Chandra_Masa_Dates(AstroContext ctx, DateTime dt2Check)
        {
            if (ctx?.Providers?.YearlyMuhurat != null)
            {
                string custom = ctx.Providers.YearlyMuhurat.GetChandraMasa(dt2Check);
                if (custom != null) return custom;
            }

            if (dt2Check > new DateTime(2018, 3, 17)) return string.Empty;
            if (dt2Check >= new DateTime(2018, 3, 17)) return "Chaitra";
            if (dt2Check >= new DateTime(2018, 3, 1)) return "Phalguna";
            if (dt2Check >= new DateTime(2018, 1, 31)) return "Magha";
            if (dt2Check >= new DateTime(2018, 1, 2)) return "Pausa";
            if (dt2Check >= new DateTime(2017, 12, 3)) return "Margsirsa";
            if (dt2Check >= new DateTime(2017, 11, 4)) return "Kartika";
            if (dt2Check >= new DateTime(2017, 10, 5)) return "Ashwina";
            if (dt2Check >= new DateTime(2017, 9, 6)) return "Bhadrapada";
            if (dt2Check >= new DateTime(2017, 8, 7)) return "Shravana";
            if (dt2Check >= new DateTime(2017, 7, 9)) return "Ashada";
            if (dt2Check >= new DateTime(2017, 6, 9)) return "Jyestha";
            if (dt2Check >= new DateTime(2017, 5, 10)) return "Vaisakha";
            if (dt2Check >= new DateTime(2017, 4, 11)) return "Chaitra";
            if (dt2Check >= new DateTime(2017, 3, 28)) return "Chaitra";
            if (dt2Check >= new DateTime(2017, 2, 12)) return "Phalguna";
            return ctx?.Txt ?? string.Empty;
        }

        public static string Muhurat_Dosha_Manual(AstroContext ctx, DateTime dt2Check)
        {
            if (ctx?.Providers?.YearlyMuhurat != null)
            {
                string custom = ctx.Providers.YearlyMuhurat.GetManualDoshas(dt2Check);
                if (custom != null) return custom;
            }

            var sb = new StringBuilder();
            if (dt2Check >= new DateTime(2017, 3, 5) && dt2Check <= new DateTime(2017, 3, 12))
                sb.Append("   *Hola-Astaka (mainly applicable for places around rivers Sutlej, Vyasa and Ravi, MC/Page 45)");
            if (dt2Check >= new DateTime(2018, 2, 23) && dt2Check <= new DateTime(2018, 3, 1))
                sb.Append("   *Hola-Astaka (mainly applicable for places around rivers Sutlej, Vyasa and Ravi, MC/Page 45)");
            if (dt2Check >= new DateTime(2017, 9, 6) && dt2Check <= new DateTime(2017, 9, 20))
                sb.Append("   *Shradha-Paksha ");
            if (dt2Check >= new DateTime(2017, 10, 31) && dt2Check <= new DateTime(2017, 11, 4))
                sb.Append("   *Bhishma-Panchaka ");
            if (dt2Check >= new DateTime(2017, 10, 9) && dt2Check <= new DateTime(2017, 11, 9))
                sb.Append("   *Tara-Astha(Guru) ");
            if (dt2Check >= new DateTime(2017, 11, 13) && dt2Check <= new DateTime(2018, 2, 4))
                sb.Append("   *Tara-Astha(Shukar) ");
            if (dt2Check >= new DateTime(2017, 8, 6) && dt2Check <= new DateTime(2017, 8, 10))
                sb.Append("   *Chandra-Grahana ");
            if (dt2Check >= new DateTime(2018, 10, 12) && dt2Check <= new DateTime(2022, 4, 14))
                sb.Append("   *Samvatsar Dosha ");

            if (dt2Check >= new DateTime(2018, 2, 6) && dt2Check <= new DateTime(2018, 6, 9))
                sb.Append("   *Guru Vakri Dosha");
            else if (dt2Check >= new DateTime(2018, 3, 9) && dt2Check <= new DateTime(2018, 7, 11))
                sb.Append("   *Guru Vakri Dosha");
            else if (dt2Check >= new DateTime(2019, 4, 10) && dt2Check <= new DateTime(2019, 8, 11))
                sb.Append("   *Guru Vakri Dosha");
            else if (dt2Check >= new DateTime(2020, 5, 14) && dt2Check <= new DateTime(2020, 9, 13))
                sb.Append("   *Guru Vakri Dosha");
            else if (dt2Check >= new DateTime(2021, 6, 20) && dt2Check <= new DateTime(2021, 10, 18))
                sb.Append("   *Guru Vakri Dosha");

            return sb.ToString();
        }

        public static string Muhurta_Data(AstroContext ctx, DateTime dt2Check, string sOptMuh)
        {
            if (sOptMuh != "Grih Arambha Muhurata" && sOptMuh != "New Griha Parvesha Muhurata" &&
                sOptMuh != "Old Griha Parvesha Muhurata" && sOptMuh != "Shop Muhurata")
            {
                return string.Empty;
            }

            if (ctx?.Providers?.YearlyMuhurat != null)
            {
                string custom = ctx.Providers.YearlyMuhurat.GetSpecialMuhurta(dt2Check, sOptMuh);
                if (custom != null) return custom;
            }

            string sT = string.Empty;
            DateTime d = dt2Check.Date;
            switch (sOptMuh)
            {
                case "Grih Arambha Muhurata":
                    if (d == new DateTime(2016, 7, 20)) sT = "After 16:04hr";
                    else if (d == new DateTime(2016, 7, 29)) sT = "After 10:40hr";
                    else if (d == new DateTime(2016, 8, 8)) sT = "After 9hr";
                    else if (d == new DateTime(2016, 11, 11)) sT = "After 9:10hr";
                    else if (d == new DateTime(2016, 11, 23)) sT = "Upto 16:30hr";
                    else if (d == new DateTime(2016, 12, 10)) sT = "Upto 8:30hr";
                    else if (d == new DateTime(2017, 1, 18)) sT = "Upto 12:50hr";
                    else if (d == new DateTime(2017, 1, 19)) sT = "Shukar daan";
                    else if (d == new DateTime(2017, 1, 23)) sT = "Upto 13:55hr";
                    break;

                case "New Griha Parvesha Muhurata":
                    if (d == new DateTime(2017, 1, 23)) sT = "Upto 13:55hr";
                    else if (d == new DateTime(2017, 2, 6)) sT = "Upto 14hr";
                    else if (d == new DateTime(2017, 2, 13)) sT = "9 to 17hr";
                    else if (d == new DateTime(2017, 2, 15)) sT = "11:30 to 18:45hr";
                    else if (d == new DateTime(2017, 2, 16)) sT = "Upto 13:40hr";
                    else if (d == new DateTime(2017, 2, 18)) sT = "After 19:10hr";
                    else if (d == new DateTime(2017, 2, 23)) sT = "After 22:05hr";
                    else if (d == new DateTime(2017, 3, 1)) sT = "Upto 15:15hr";
                    break;

                case "Old Griha Parvesha Muhurata":
                    if (d == new DateTime(2016, 4, 23)) sT = "Upto 10:15hr";
                    else if (d == new DateTime(2016, 4, 29)) sT = "After 9:05hr";
                    else if (d == new DateTime(2016, 5, 2)) sT = "Upto 8:30hr";
                    else if (d == new DateTime(2016, 5, 9)) sT = "Upto 14:50hr";
                    else if (d == new DateTime(2016, 5, 26)) sT = "After 7:20hr";
                    else if (d == new DateTime(2016, 5, 28)) sT = "18:45 to 21:25hr";
                    else if (d == new DateTime(2016, 6, 6)) sT = "Upto 10:30hr";
                    else if (d == new DateTime(2016, 6, 9)) sT = "Upto 7:20";
                    else if (d == new DateTime(2016, 6, 16)) sT = "Upto 23:15hr";
                    else if (d == new DateTime(2016, 6, 18)) sT = "Upto 14hr";
                    else if (d == new DateTime(2016, 7, 20)) sT = "Upto 16:5hr";
                    else if (d == new DateTime(2016, 7, 21)) sT = "After 15:55hr";
                    else if (d == new DateTime(2016, 7, 22)) sT = "Upto 13:55hr";
                    else if (d == new DateTime(2016, 7, 29)) sT = "After 10:45hr";
                    else if (d == new DateTime(2016, 7, 30)) sT = "Upto 10:50hr";
                    else if (d == new DateTime(2016, 8, 8)) sT = "After 9hr";
                    else if (d == new DateTime(2016, 8, 10)) sT = "Upto 10:40hr";
                    else if (d == new DateTime(2016, 8, 12)) sT = "15hr to 20:15hr";
                    else if (d == new DateTime(2016, 10, 19)) sT = "19:30 to 24hr";
                    else if (d == new DateTime(2016, 10, 20)) sT = "Upto 16:40hr";
                    else if (d == new DateTime(2016, 10, 27)) sT = "Upto 19:50hr";
                    else if (d == new DateTime(2016, 10, 31)) sT = "Upto 12hr";
                    else if (d == new DateTime(2016, 11, 2)) sT = "Upto 18hr";
                    else if (d == new DateTime(2016, 11, 9)) sT = "12:45 to 21:50hr";
                    else if (d == new DateTime(2016, 11, 11)) sT = "9:15 to 25hr";
                    else if (d == new DateTime(2016, 11, 16)) sT = "Upto 10:15hr";
                    else if (d == new DateTime(2016, 11, 23)) sT = "Upto 16:30hr";
                    else if (d == new DateTime(2016, 11, 25)) sT = "After 12:05hr";
                    else if (d == new DateTime(2016, 11, 26)) sT = "Upto 15:05hr";
                    else if (d == new DateTime(2016, 12, 5)) sT = "After 10:30hr";
                    else if (d == new DateTime(2016, 12, 10)) sT = "Upto 8:30hr";
                    else if (d == new DateTime(2017, 1, 20)) sT = "Upto 12:35hr";
                    else if (d == new DateTime(2017, 1, 23)) sT = "Upto 13:55hr";
                    else if (d == new DateTime(2017, 1, 30)) sT = "Upto 13:55hr";
                    else if (d == new DateTime(2017, 2, 6)) sT = "Upto 14:55hr";
                    else if (d == new DateTime(2017, 2, 13)) sT = "9hr to 16:50hr";
                    else if (d == new DateTime(2017, 2, 15)) sT = "11:30 to 18:55hr";
                    else if (d == new DateTime(2017, 2, 16)) sT = "Upto 13:40hr";
                    else if (d == new DateTime(2017, 2, 17)) sT = "Upto 9:25hr";
                    else if (d == new DateTime(2017, 2, 23)) sT = "After 23:2hr";
                    else if (d == new DateTime(2017, 3, 1)) sT = "Upto 15:15hr";
                    else if (d == new DateTime(2017, 3, 9)) sT = "9 to 11:25hr";
                    break;

                case "Shop Muhurata":
                    if (d == new DateTime(2016, 7, 20)) sT = "Upto 16:05hr";
                    else if (d == new DateTime(2016, 7, 24)) sT = "After 13:40hr";
                    else if (d == new DateTime(2016, 7, 25)) sT = "12:30 to 19:45hr";
                    else if (d == new DateTime(2016, 7, 27)) sT = "Upto 6:40hr";
                    else if (d == new DateTime(2016, 8, 22)) sT = "Upto 17hr";
                    else if (d == new DateTime(2016, 8, 25)) sT = "12:05 to 20:10hr";
                    else if (d == new DateTime(2016, 8, 29)) sT = "After 9:05hr";
                    else if (d == new DateTime(2016, 9, 2)) sT = "After 12:25hr";
                    else if (d == new DateTime(2016, 9, 4)) sT = "Upto 16:55hr";
                    else if (d == new DateTime(2016, 10, 20)) sT = "After 16:37hr";
                    else if (d == new DateTime(2016, 10, 23)) sT = "Upto 12:30hr";
                    else if (d == new DateTime(2016, 11, 2)) sT = "Upto 18hr";
                    else if (d == new DateTime(2016, 11, 11)) sT = "9:15 to 16:10hr";
                    else if (d == new DateTime(2016, 11, 23)) sT = "Upto 16:30hr";
                    else if (d == new DateTime(2016, 11, 27)) sT = "Upto 15hr";
                    else if (d == new DateTime(2016, 12, 4)) sT = "Upto 9:05hr";
                    else if (d == new DateTime(2016, 12, 10)) sT = "Upto 8:30hr";
                    else if (d == new DateTime(2017, 1, 18)) sT = "Upto 12:50hr";
                    else if (d == new DateTime(2017, 2, 6)) sT = "Upto 14:55hr";
                    else if (d == new DateTime(2017, 2, 13)) sT = "9 to 16:50hr";
                    else if (d == new DateTime(2017, 2, 15)) sT = "Upto 11:30hr";
                    else if (d == new DateTime(2017, 2, 16)) sT = "Upto 13:40hr";
                    else if (d == new DateTime(2017, 3, 2)) sT = "After 14:45hr";
                    break;
            }

            if (!string.IsNullOrEmpty(sT))
                sT += " hrs (Special Muhurta, in IST)";
            return sT;
        }

        public static string Muhurat_Dosha_Manual_and_Auto(
            AstroContext ctx, DateTime dt2Check, double dSunNrn, int iMuhTmYogNum, string sKaranNam)
        {
            string sMuhDosha = string.Empty;
            int iRaviAnsh = VbCompat.VbCInt(VbCompat.VbInt(AstronomyFunctions.FNR(ctx.dPlt[2], 30) + 0.000000002) + 1);
            if (iRaviAnsh > 29) sMuhDosha += "Masant  ";
            if (iRaviAnsh < 2) sMuhDosha += "Sankranti  ";
            if (sKaranNam == "VISHTI") sMuhDosha += "KARAN  ";
            if (iMuhTmYogNum == 1 || iMuhTmYogNum == 6 || iMuhTmYogNum == 9 ||
                iMuhTmYogNum == 10 || iMuhTmYogNum == 13 || iMuhTmYogNum == 15 ||
                iMuhTmYogNum == 17 || iMuhTmYogNum == 19 || iMuhTmYogNum == 27)
            {
                ctx.sX = (VbCompat.Choose(iMuhTmYogNum,
                    "VISKAMBHA", "PREETI", "AYUSMAN", "SAUBHAGYA", "SHOBHANA",
                    "ATIGANDA", "SUKARMA", "DHRITI", "SHOOLA", "GANDA", "VRIDHI", "DHRUVA", "VYAGHATA",
                    "HARSHANA", "VAJRA", "SIDDHI", "VYATIPAT", "VARIYAN", "PARIGHA", "SHIVA", "SIDDHA",
                    "SADHYA", "SHUBHA", "SHUKLA", "BRAHMA", "INDRA", "VAIDHRITI") ?? string.Empty) + " Yog   ";
                sMuhDosha += ctx.sX;
            }

            if (string.IsNullOrEmpty(sMuhDosha))
                sMuhDosha = "No Dosha of Bhadra, Ashubha Yoga, Sankranti or Masant.";

            ctx.Txt = Muhurat_Dosha_Manual(ctx, dt2Check);
            if (!string.IsNullOrEmpty(ctx.Txt))
                sMuhDosha += "\r" + ctx.Txt;
            else
                sMuhDosha += "\rThere is no Dosha out of 21-Maha-Doshas.";

            return sMuhDosha;
        }

        public static string Marriage_Muhurata_10Dosh(
            AstroContext ctx, DateTime dtDate, double dTime, double dLatt, double dLong,
            string sCountry, double dTimeZone, string sSummerTime)
        {
            var iNakExcAbhijit = new int[11];
            var iNakIncAbhijit = new int[11];

            ctx.dJDF = AstronomyFunctions.DT2JDF(ctx, dtDate, dTime, dTimeZone, sCountry, sSummerTime);
            AstronomyFunctions.PlanetsLongLattDeclRet(ctx, ctx.dJDF);
            AstronomyFunctions.FnPanchang(ctx, ctx.dJDF, dTime, dLong, dLatt, dTimeZone, sSummerTime);

            int iTithiNum = VbCompat.VbCInt(ctx.sData[1]);
            int iYogNum = VbCompat.VbCInt(ctx.sData[9]);
            double dYogBogGP = VbCompat.VbCDbl(ctx.sData[11]);
            double dNakBogGP = VbCompat.VbCDbl(ctx.sData[15]);
            ctx.dSunRiseTime = VbCompat.VbCDbl(ctx.sData[20]);
            ctx.dSunSetTime = VbCompat.VbCDbl(ctx.sData[21]);
            ctx.dJDFsr = VbCompat.VbCDbl(ctx.sData[22]);
            ctx.dJDFss = VbCompat.VbCDbl(ctx.sData[23]);

            for (int z = 1; z <= 10; z++)
            {
                AstronomyFunctions.Cal_Nak_N_Charan(ctx, ctx.dPlt[z]);
                iNakExcAbhijit[z] = ctx.iAry[0];
                iNakIncAbhijit[z] = iNakExcAbhijit[z] >= 22 ? iNakExcAbhijit[z] + 1 : iNakExcAbhijit[z];
                if (ctx.dPlt[z] >= 276 && ctx.dPlt[z] <= 280.8888889)
                    iNakIncAbhijit[z] = 22;
            }

            ctx.Txt = string.Empty;
            string sResult = string.Empty;
            int iz = 0;
            // Note: local iY in VB6 starts at 0 and stays 0 through Cases 5, 7, 9
            int localIY = 0;
            for (int z = 2; z <= 10; z++)
            {
                int iNum = AstronomyFunctions.iFNR(iNakIncAbhijit[3] - iNakIncAbhijit[z], 27) + 1;
                switch (z)
                {
                    case 2: if (iNum == 12) iz++; break;
                    case 3: if (iTithiNum == 15 && iNum == 22) iz++; break;
                    case 4: if (iNum == 3) iz++; break;
                    case 5: if (localIY == 7) iz++; break;
                    case 6: if (iNum == 6) iz++; break;
                    case 7: if (localIY == 5) iz++; break;
                    case 8: if (iNum == 8) iz++; break;
                    case 9: if (localIY == 9) iz++; break;
                }
            }
            if (iz > 0) sResult += "Latta";

            if ((iYogNum == 14 || iYogNum == 27 || iYogNum == 22 || iYogNum == 17 || iYogNum == 10 || iYogNum == 9) &&
                dNakBogGP > dYogBogGP)
                sResult += " Paata";

            ctx.iX = 0;
            for (int z = 2; z <= 10; z++)
            {
                if (z != 3 && iNakExcAbhijit[z] == iNakExcAbhijit[3])
                {
                    ctx.Txt += " " + ctx.sPltNam[z];
                    ctx.iX++;
                }
            }
            if (ctx.iX > 0) sResult += " Yuti";

            ctx.iX = 0;
            ctx.Txt = string.Empty;
            for (int z = 2; z <= 10; z++)
            {
                if (z == 3) continue;
                switch (iNakIncAbhijit[3])
                {
                    case 1: if (iNakIncAbhijit[z] == 11) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 11: if (iNakIncAbhijit[z] == 1) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 2: if (iNakIncAbhijit[z] == 10) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 10: if (iNakIncAbhijit[z] == 2) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 3: if (iNakIncAbhijit[z] == 16) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 16: if (iNakIncAbhijit[z] == 3) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 4: if (iNakIncAbhijit[z] == 23) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 23: if (iNakIncAbhijit[z] == 4) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 5: if (iNakIncAbhijit[z] == 21) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 21: if (iNakIncAbhijit[z] == 5) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 6: if (iNakIncAbhijit[z] == 20) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 20: if (iNakIncAbhijit[z] == 6) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 7: if (iNakIncAbhijit[z] == 19) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 19: if (iNakIncAbhijit[z] == 7) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 8: if (iNakIncAbhijit[z] == 18) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 18: if (iNakIncAbhijit[z] == 8) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 9: if (iNakIncAbhijit[z] == 24) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 24: if (iNakIncAbhijit[z] == 9) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 12: if (iNakIncAbhijit[z] == 28) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 28: if (iNakIncAbhijit[z] == 12) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 13: if (iNakIncAbhijit[z] == 27) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 27: if (iNakIncAbhijit[z] == 13) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 14: if (iNakIncAbhijit[z] == 26) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 26: if (iNakIncAbhijit[z] == 14) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 15: if (iNakIncAbhijit[z] == 25) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                    case 25: if (iNakIncAbhijit[z] == 15) { ctx.Txt += " " + ctx.sPltNam[z]; ctx.iX++; } break;
                }
            }
            if (ctx.iX > 0) sResult += " Vedh";

            ctx.Txt = string.Empty;
            ctx.iX = 0;
            for (int z = 2; z <= 10; z++)
            {
                ctx.iX = iNakIncAbhijit[z] - iNakIncAbhijit[3] + 1;
                if (ctx.iX == 14)
                {
                    ctx.Txt += " " + ctx.sPltNam[z];
                    ctx.iX++;
                }
            }
            if (!string.IsNullOrEmpty(ctx.Txt)) sResult += " Jaamitra";

            ctx.Txt = string.Empty;
            ctx.dX = AstronomyFunctions.FNFR(ctx.dPlt[2] / 30.0) * 30.0;
            if (ctx.dX < 2 || (ctx.dX > 9 && ctx.dX < 11) || (ctx.dX > 18 && ctx.dX < 20) || (ctx.dX > 28 && ctx.dX < 29))
                ctx.Txt = "Baana";
            if (!string.IsNullOrEmpty(ctx.Txt)) sResult += " Baana";

            ctx.iX = AstronomyFunctions.iFNR(iNakIncAbhijit[3] - iNakIncAbhijit[2], 28) + 1;
            if (ctx.iX % 2 == 1 &&
                (iYogNum == 1 || iYogNum == 6 || iYogNum == 9 || iYogNum == 10 ||
                 iYogNum == 13 || iYogNum == 15 || iYogNum == 17 || iYogNum == 19 || iYogNum == 27))
                sResult += " Ekargal";

            ctx.iX = AstronomyFunctions.iFNR(iNakIncAbhijit[3] - iNakIncAbhijit[2], 28) + 1;
            if (ctx.iX == 5 || ctx.iX == 7 || ctx.iX == 8 || ctx.iX == 10 || ctx.iX == 14 || ctx.iX == 15 ||
                ctx.iX == 18 || ctx.iX == 19 || (ctx.iX >= 21 && ctx.iX <= 25))
                sResult += " Upgraha";

            ctx.iX = VbCompat.VbCInt(AstronomyFunctions.FNTGR(ctx.dPlt[2]) + 1);
            ctx.iY = VbCompat.VbCInt(AstronomyFunctions.FNTGR(ctx.dPlt[3]) + 1);
            if ((ctx.iX == 1 && ctx.iY == 5) || (ctx.iX == 5 && ctx.iY == 1) ||
                (ctx.iX == 2 && ctx.iY == 10) || (ctx.iX == 10 && ctx.iY == 2) ||
                (ctx.iX == 3 && ctx.iY == 9) || (ctx.iX == 9 && ctx.iY == 3) ||
                (ctx.iX == 4 && ctx.iY == 8) || (ctx.iX == 8 && ctx.iY == 4) ||
                (ctx.iX == 6 && ctx.iY == 12) || (ctx.iX == 12 && ctx.iY == 6) ||
                (ctx.iX == 7 && ctx.iY == 11) || (ctx.iX == 11 && ctx.iY == 7))
                sResult += " Kranti Samya";

            ctx.sX = string.IsNullOrEmpty(sResult) ? string.Empty : " dosha";
            return sResult + ctx.sX;
        }
    }
}
