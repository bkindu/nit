using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    public sealed class LalKitabSheet
    {
        public string YearOfAge { get; set; } = string.Empty;
        public string BirthDate { get; set; } = string.Empty;
        public string BirthTime { get; set; } = string.Empty;
        public string Place { get; set; } = string.Empty;
        public string SystemName { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public string JanamChart { get; set; } = string.Empty;
        public string VarshChart { get; set; } = string.Empty;
        public string RemedyNote { get; set; } = string.Empty;
        public string Remainder { get; set; } = string.Empty;
        public string PageLabel { get; set; } = string.Empty;
        public bool SplitOk { get; set; }
    }

    public sealed class LalKitabResult
    {
        public int YearOfAge { get; set; }
        public int LagnaRashi { get; set; }
        public int[] JanamRashis { get; } = new int[11];
        public int[] VarshRashis { get; } = new int[11];
        public int[] JanamHouses { get; } = new int[11];
        public int[] VarshHouses { get; } = new int[11];
        public int[] DigitRow { get; } = new int[13];
        public bool UsedJanamRemedies { get; set; }
        public string Language { get; set; } = "E";
        public string ErrorMessage { get; set; } = string.Empty;
        public string ReportText { get; set; } = string.Empty;
        public LalKitabSheet Sheet { get; set; } = new LalKitabSheet();
    }

    /// <summary>
    /// Port of rLalKitab.vb + LalKitabReport.vb.
    /// </summary>
    public static class LalKitabEngine
    {
        private static readonly string[] PlanetPrefixes = { "", "", "SUN", "MON", "MAR", "MER", "JUP", "VEN", "SAT", "RAH", "KET" };

        public static LalKitabResult Calculate(AstroContext ctx, bool janamRemedies = true, string lang = "E", int? asOfYear = null)
        {
            if (ctx == null) throw new ArgumentNullException(nameof(ctx));
            var result = new LalKitabResult
            {
                UsedJanamRemedies = janamRemedies,
                Language = string.IsNullOrWhiteSpace(lang) ? "E" : lang.Trim().ToUpperInvariant()
            };

            ctx.iLM = 10;
            ctx.iSp = 7;
            ctx.iLnl = 80;
            ctx.Tx = string.Empty;
            ctx.sTxt = string.Empty;

            var iBirthRsi = new int[11];
            var iHsOfPltJnm = new int[13];
            var iHsOfPltVP = new int[13];
            var iVarshRsi = new int[11];

            int iLagan = VbCInt(FNTGR(FNQ(ctx.dPlt[1]))) + 1;
            result.LagnaRashi = iLagan;
            for (int z = 1; z <= 10; z++)
            {
                ctx.dPltS[z] = FNQ(ctx.dPlt[z]);
                iBirthRsi[z] = VbCInt(FNTGR(ctx.dPlt[z] / 30.0)) + 1;
                ctx.iHsOfPlt[z] = iFNR(iBirthRsi[z] - iLagan, 12) + 1;
                iHsOfPltJnm[z] = ctx.iHsOfPlt[z];
                result.JanamRashis[z] = iBirthRsi[z];
                result.JanamHouses[z] = iHsOfPltJnm[z];
            }
            iVarshRsi[1] = iLagan;
            result.VarshRashis[1] = iLagan;

            int yr = asOfYear ?? ctx.Now.Year;
            int ageYr = yr - ctx.dtBirth.Year;
            result.YearOfAge = ageYr;

            int[] digits = ctx.Providers?.LalKitabDigits?.GetHousesForAgeYear(ageYr);
            if (digits == null || digits.Length < 13)
            {
                string msg = "Lal Kitab has no digit row for year of age " + ageYr.ToString(CultureInfo.InvariantCulture) + ". The table covers years 1 to 110.";
                ctx.Tx = msg;
                result.ErrorMessage = msg;
                result.ReportText = msg;
                return result;
            }

            Array.Copy(digits, result.DigitRow, 13);

            for (int z = 2; z <= 10; z++)
            {
                int mapped = digits[ctx.iHsOfPlt[z]];
                ctx.iHsOfPlt[z] = mapped;
                iHsOfPltVP[z] = mapped;
                result.VarshHouses[z] = mapped;
            }

            for (int z = 2; z <= 10; z++)
            {
                iVarshRsi[z] = iFNR(ctx.iHsOfPlt[z] + iLagan - 1, 12);
                if (iVarshRsi[z] == 0) iVarshRsi[z] = 12;
                result.VarshRashis[z] = iVarshRsi[z];
            }

            ctx.Tx = Space(5) + (ctx.sCompanyName ?? string.Empty);
            ctx.tt(string.Empty);
            string txt = "VARSH PHAL OF " + ctx.sNativeName;
            ctx.tt(Space(Math.Max(0, 45 - txt.Length / 2)) + txt);
            txt = "(For year of age = " + ageYr.ToString(CultureInfo.InvariantCulture) + ") AS PER 'JYOTISH KI LAL-KITAB'";
            ctx.tt(Space(Math.Max(0, 45 - txt.Length / 2)) + txt);
            int iLen = Math.Max(0, 45 - ((ctx.sBirthPlace ?? string.Empty).Length + 25 + 11 + 8) / 2);
            ctx.tt(Space(iLen) + "Dt of birth : " + ctx.sBirthDt + " (" + (ctx.sBirthTime ?? string.Empty).Trim() + ")  Place : " + ctx.sBirthPlace);
            ctx.tt(string.Empty);

            txt = "JANAM KUNDLI";
            ctx.tt(Space(47 - txt.Length / 2) + txt);
            ctx.Lag = iBirthRsi[1]; ctx.Sun = iBirthRsi[2]; ctx.Mon = iBirthRsi[3]; ctx.Mar = iBirthRsi[4]; ctx.Mer = iBirthRsi[5];
            ctx.Jup = iBirthRsi[6]; ctx.Ven = iBirthRsi[7]; ctx.Sat = iBirthRsi[8]; ctx.Rah = iBirthRsi[9]; ctx.Ket = iBirthRsi[10];
            ctx.tt(Print_Kundli_Sng(ctx));

            ctx.tt(string.Empty);
            txt = "VARSH KUNDLI";
            ctx.tt(Space(47 - txt.Length / 2) + txt);
            ctx.Sun = iVarshRsi[2]; ctx.Mon = iVarshRsi[3]; ctx.Mar = iVarshRsi[4]; ctx.Mer = iVarshRsi[5];
            ctx.Jup = iVarshRsi[6]; ctx.Ven = iVarshRsi[7]; ctx.Sat = iVarshRsi[8]; ctx.Rah = iVarshRsi[9]; ctx.Ket = iVarshRsi[10];
            ctx.tt(Print_Kundli_Sng(ctx));

            if (janamRemedies)
            {
                ctx.tt(string.Empty);
                ctx.tt(Space(ctx.iLM) + StrDup(ctx.iLnl, '-'));
                txt = "REMEDIES ARE GIVEN FOR JANAM KUNDALI (VARSH-KUNDALI REMEDIES ARE GIVEN SEPARATELY)";
                ctx.tt(Space(Math.Max(0, 50 - txt.Length / 2)) + txt);
                for (int y = 2; y <= 9; y++) ctx.iHsOfPlt[y] = iHsOfPltJnm[y];
            }
            else
            {
                ctx.tt(string.Empty);
                ctx.tt(Space(ctx.iLM) + StrDup(ctx.iLnl, '-'));
                txt = "REMEDIES ARE GIVEN FOR VARSH KUNDALI (JANAM-KUNDALI REMEDIES ARE GIVEN SEPARATELY)";
                ctx.tt(Space(Math.Max(0, 50 - txt.Length / 2)) + txt);
                for (int z = 2; z <= 10; z++) ctx.iHsOfPlt[z] = iHsOfPltVP[z];
            }

            Print_NewPage(ctx);
            ctx.tt("...");

            if (result.Language == "H")
            {
                result.ErrorMessage = "Phaladesh in Hindi not available";
                result.ReportText = ctx.Tx;
                result.Sheet = LalKitabReportReader.Read(ctx.Tx);
                return result;
            }

            if (result.Language == "P")
            {
                string intro = ctx.Providers?.Phalit?.GetLalKitabReading("109", "P");
                if (!string.IsNullOrEmpty(intro)) ctx.tt(intro);
            }

            string lCode = result.Language == "P" ? "P" : "E";
            for (int y = 1; y <= 9; y++)
            {
                int slot = y + 1;
                int h = ctx.iHsOfPlt[slot];
                if (h >= 1 && h <= 12)
                {
                    string key = PlanetPrefixes[slot] + "-" + h.ToString(CultureInfo.InvariantCulture);
                    string reading = ctx.Providers?.Phalit?.GetLalKitabReading(key, lCode);
                    if (!string.IsNullOrEmpty(reading)) ctx.tt(reading);
                }
            }

            result.ReportText = ctx.Tx;
            result.Sheet = LalKitabReportReader.Read(ctx.Tx);
            return result;
        }
    }

    public static class LalKitabReportReader
    {
        public static LalKitabSheet Read(string text)
        {
            var sheet = new LalKitabSheet();
            text = text ?? string.Empty;
            var lines = SplitLines(text);
            sheet.YearOfAge = After(text, "year of age =");
            sheet.SystemName = text.IndexOf("JYOTISH KI LAL-KITAB", StringComparison.Ordinal) >= 0 ? "JYOTISH KI LAL-KITAB" : string.Empty;
            ReadBirth(text, sheet);

            int janam = IndexOfTitle(lines, "JANAM KUNDLI");
            int varsh = IndexOfTitle(lines, "VARSH KUNDLI");
            int remedy = IndexOfContains(lines, "REMEDIES ARE GIVEN");
            sheet.Publisher = PublisherLine(lines, janam >= 0 ? janam : lines.Count);
            sheet.PageLabel = ReadPageLabel(text);

            if (janam >= 0 && varsh > janam)
            {
                int janamEnd = varsh;
                int varshEnd = remedy > varsh ? remedy : lines.Count;
                sheet.JanamChart = Join(lines, janam + 1, janamEnd);
                sheet.VarshChart = Join(lines, varsh + 1, varshEnd);
                sheet.SplitOk = true;
            }

            if (remedy >= 0)
            {
                sheet.RemedyNote = lines[remedy].Trim();
                sheet.Remainder = Join(lines, remedy + 1, lines.Count);
            }
            else if (!sheet.SplitOk)
            {
                sheet.Remainder = text;
            }
            return sheet;
        }

        private static List<string> SplitLines(string text)
        {
            var rows = new List<string>();
            string raw = text.Replace("\r\n", "\n").Replace("\r", "\n");
            foreach (string r in raw.Split('\n')) rows.Add(r);
            return rows;
        }

        private static int IndexOfTitle(IReadOnlyList<string> lines, string title)
        {
            for (int i = 0; i < lines.Count; i++)
                if (lines[i].Trim() == title) return i;
            return -1;
        }

        private static int IndexOfContains(IReadOnlyList<string> lines, string token)
        {
            for (int i = 0; i < lines.Count; i++)
                if (lines[i].IndexOf(token, StringComparison.Ordinal) >= 0) return i;
            return -1;
        }

        private static string Join(IReadOnlyList<string> lines, int from, int until)
        {
            var sb = new StringBuilder();
            for (int i = from; i < until; i++)
            {
                if (sb.Length > 0) sb.Append('\n');
                sb.Append(lines[i]);
            }
            return sb.ToString();
        }

        private static string After(string text, string token)
        {
            int at = text.IndexOf(token, StringComparison.OrdinalIgnoreCase);
            if (at < 0) return string.Empty;
            string rest = text.Substring(at + token.Length).Trim();
            var digits = new StringBuilder();
            foreach (char ch in rest)
            {
                if (char.IsDigit(ch)) digits.Append(ch);
                else if (digits.Length > 0) break;
            }
            return digits.ToString();
        }

        private static void ReadBirth(string text, LalKitabSheet sheet)
        {
            const string marker = "Dt of birth :";
            int at = text.IndexOf(marker, StringComparison.Ordinal);
            if (at < 0) return;
            int lineEnd = text.IndexOf('\n', at);
            if (lineEnd < 0) lineEnd = text.IndexOf('\r', at);
            string line = lineEnd < 0 ? text.Substring(at) : text.Substring(at, lineEnd - at);
            string rest = line.Substring(marker.Length).Trim();
            int open = rest.IndexOf('(');
            int close = rest.IndexOf(')');
            int placeAt = rest.IndexOf("Place :", StringComparison.Ordinal);
            if (open > 0 && close > open && placeAt > close)
            {
                sheet.BirthDate = rest.Substring(0, open).Trim();
                sheet.BirthTime = rest.Substring(open + 1, close - open - 1).Trim();
                sheet.Place = rest.Substring(placeAt + "Place :".Length).Trim();
            }
            else
            {
                sheet.BirthDate = rest;
            }
        }

        private static string PublisherLine(IReadOnlyList<string> lines, int before)
        {
            string found = string.Empty;
            int limit = Math.Min(before, lines.Count);
            for (int i = 0; i < limit; i++)
                if (lines[i].IndexOf("NIRMALA ASTROLOGY", StringComparison.Ordinal) >= 0)
                    found = lines[i].Trim();
            return found;
        }

        private static string ReadPageLabel(string text)
        {
            int count = 0;
            int from = 0;
            string first = string.Empty;
            while (true)
            {
                int at = text.IndexOf("Page No. :", from, StringComparison.Ordinal);
                if (at < 0) break;
                count++;
                if (first.Length == 0)
                {
                    string rest = text.Substring(at + "Page No. :".Length).Trim();
                    var digits = new StringBuilder();
                    foreach (char ch in rest)
                    {
                        if (char.IsDigit(ch)) digits.Append(ch);
                        else break;
                    }
                    first = digits.ToString();
                }
                from = at + 10;
            }
            if (count == 0) return string.Empty;
            if (first.Length == 0) first = "1";
            if (count == 1) return "Page " + first;
            return "Page " + first + " \u00b7 " + count.ToString(CultureInfo.InvariantCulture) + " pages";
        }
    }
}
