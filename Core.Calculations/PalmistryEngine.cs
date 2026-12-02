using System;
using System.Collections.Generic;
using System.Globalization;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    public sealed class PalmLine
    {
        public string Text { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public bool IsHeading { get; set; }
    }

    public sealed class PalmGroup
    {
        public string Title { get; set; } = string.Empty;
        public int Column { get; set; }
        public string Tab { get; set; } = "More";
        public List<PalmLine> Lines { get; } = new List<PalmLine>();
    }

    public sealed class PalmPiece
    {
        public string Line { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string Kind { get; set; } = "Feature";
    }

    public sealed class PalmDraft
    {
        public string Name { get; set; } = string.Empty;
        public int Language { get; set; }
        public string Mount { get; set; } = "Mount";
        public string Remedy { get; set; } = "Remedy";
        public string Lucky { get; set; } = "Lucky";
        public List<string> Lines { get; } = new List<string>();
        public List<PalmPiece> Pieces { get; } = new List<PalmPiece>();
        public string Report { get; set; } = string.Empty;
        public string FontName { get; set; } = string.Empty;
    }

    public static class PalmCatalog
    {
        public static string CodeOf(string line)
        {
            if (line == null) return string.Empty;
            int open = line.LastIndexOf('(');
            int close = line.LastIndexOf(')');
            if (open < 0 || close <= open || close != line.Length - 1) return string.Empty;
            return line.Substring(open + 1, close - open - 1).Trim();
        }

        public static IReadOnlyList<PalmGroup> Parse(string text)
        {
            var groups = new List<PalmGroup>();
            if (text == null) return groups;
            if (text.StartsWith("\uFEFF", StringComparison.Ordinal)) text = text.Substring(1);
            PalmGroup current = null;
            string raw = text.Replace("\r\n", "\n").Replace("\r", "\n");
            foreach (string row in raw.Split('\n'))
            {
                if (row.Length == 0) continue;
                string code = CodeOf(row);
                if (string.IsNullOrEmpty(code))
                {
                    current = new PalmGroup { Title = row, Column = ColumnOf(row), Tab = TabOf(row) };
                    current.Lines.Add(new PalmLine { Text = row, Label = row, IsHeading = true });
                    groups.Add(current);
                }
                else
                {
                    if (current == null)
                    {
                        current = new PalmGroup { Title = "Catalog", Column = 2, Tab = "More" };
                        groups.Add(current);
                    }
                    current.Lines.Add(Feature(row, code));
                }
            }
            return groups;
        }

        public static IReadOnlyList<string> Mounts() => new[]
        {
            "Mount", "SR", "CN", "MG", "BD", "GR", "SK", "SN", "RH", "KT",
            "SRCN", "SRMG", "SRBD", "SRGR", "SRSK", "SKSN", "SRRH", "SRKT",
            "CNMG", "CNBD", "CNGR", "CNSK", "CNSN", "CNRH", "CNKT",
            "MGBD", "MGGR", "MGSK", "MGSN", "MGRH", "MGKT",
            "BDGR", "BDSK", "BDSN", "BDRH", "BDKT",
            "GRSK", "GRSN", "GRRH", "GRKT", "SKSN", "SKRH", "SKKT", "SNRH", "SNKT",
            "R1", "R2", "R3", "R4", "R5", "R6", "R7", "R8", "R9", "R10", "R11", "R12"
        };

        public static IReadOnlyList<string> Remedies() => new[]
            { "Remedy", "SRU", "CNU", "MGU", "BDU", "GRU", "SKU", "SNU", "RHU", "KTU" };

        public static IReadOnlyList<string> Luckies() => new[]
            { "Lucky", "N1", "N2", "N3", "N4", "N5", "N6", "N7", "N8", "N9" };

        public static IReadOnlyList<string> Tabs() => new[]
            { "Palm & Hand", "Thumb", "Head", "Fate", "Heart", "Life", "Sun", "Health", "Marriage", "Children", "More" };

        private static PalmLine Feature(string line, string code)
        {
            int open = line.LastIndexOf('(');
            string body = line.Substring(0, open).Trim();
            string number = string.Empty;
            string label = body;
            int dot = body.IndexOf('.');
            if (dot > 0 && dot <= 3 && int.TryParse(body.Substring(0, dot), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
            {
                number = parsed.ToString(CultureInfo.InvariantCulture);
                label = body.Substring(dot + 1).Trim();
            }
            return new PalmLine { Text = line, Code = code, Number = number, Label = label };
        }

        private static int ColumnOf(string title)
        {
            switch (title)
            {
                case "TYPE OF PALM":
                case "TYPE OF HAND":
                case "TYPE OF THUMB":
                case "LINE OF HEAD":
                case "COMMENCEMENT OF LINE OF HEAD":
                case "TERMINATION OF LINE OF HEAD":
                    return 0;
                case "MISCELLANEOUS TYPE OF LINE OF HEAD":
                case "LINE OF FATE":
                case "RISING POINT OF LINE OF FATE":
                case "TERMINATION OF LINE OF FATE":
                case "LINE OF HEART":
                case "COMMENCEMENT OF LINE OF HEART":
                    return 1;
                default:
                    return 2;
            }
        }

        private static string TabOf(string title)
        {
            switch (title)
            {
                case "TYPE OF PALM":
                case "TYPE OF HAND":
                    return "Palm & Hand";
                case "TYPE OF THUMB":
                    return "Thumb";
                case "LINE OF HEAD":
                case "COMMENCEMENT OF LINE OF HEAD":
                case "TERMINATION OF LINE OF HEAD":
                case "MISCELLANEOUS TYPE OF LINE OF HEAD":
                    return "Head";
                case "LINE OF FATE":
                case "RISING POINT OF LINE OF FATE":
                case "TERMINATION OF LINE OF FATE":
                    return "Fate";
                case "LINE OF HEART":
                case "COMMENCEMENT OF LINE OF HEART":
                    return "Heart";
                case "LINE OF LIFE":
                case "Line of Life : General":
                    return "Life";
                case "LINE OF SUN":
                case "Commencement of Line of Sun":
                    return "Sun";
                case "LINE OF HEALTH":
                case "Commencement of Line of Health":
                    return "Health";
                case "LINE OF UNION (MARRIAGE)":
                case "GENERAL":
                    return "Marriage";
                case "LINES OF CHILDREN":
                    return "Children";
                default:
                    return "More";
            }
        }
    }

    /// <summary>
    /// Port of Palmistry.vb + PalmCatalog.vb.
    /// </summary>
    public static class PalmistryEngine
    {
        public static PalmDraft BuildReport(
            AstroContext ctx,
            IEnumerable<string> selectedItemsOrCodes,
            string mount = "Mount",
            string remedy = "Remedy",
            string lucky = "Lucky",
            string lang = "H")
        {
            if (ctx == null) throw new ArgumentNullException(nameof(ctx));
            string lCode = string.IsNullOrWhiteSpace(lang) ? "H" : lang.Trim().ToUpperInvariant();
            string fontName = lCode == "E" ? "Courier New" : (lCode == "P" ? "Asees" : "Kundli");
            string numCol = lCode == "E" ? "Reading_E" : (lCode == "P" ? "Reading_P" : "Reading_H");

            var draft = new PalmDraft
            {
                Name = ctx.sNativeName ?? string.Empty,
                Language = lCode == "E" ? 2 : (lCode == "P" ? 1 : 0),
                Mount = string.IsNullOrWhiteSpace(mount) ? "Mount" : mount.Trim(),
                Remedy = string.IsNullOrWhiteSpace(remedy) ? "Remedy" : remedy.Trim(),
                Lucky = string.IsNullOrWhiteSpace(lucky) ? "Lucky" : lucky.Trim(),
                FontName = fontName
            };

            const int iLM = 13;
            ctx.iLM = iLM;
            ctx.Tx = Space(iLM) + "******************************************************************";
            ctx.tt(Space(iLM) + "*              A TO Z OF ASTROLOGY  UNDER ONE ROOF               *");
            ctx.tt(Space(iLM) + "*  NIRMALA ASTROLOGY, 58A, ST-3, SIDHU COLONY, BHADSON ROAD      *");
            ctx.tt(Space(iLM) + "*          PATIALA (Ph. 0175-2361787, Cell: 98-55110123)         *");
            ctx.tt(Space(iLM) + "*(Get any type of hand-written or computerised horoscope cast. Or*");
            ctx.tt(Space(iLM) + "* learn Astrology, Development of Astro-Software.  If birth time *");
            ctx.tt(Space(iLM) + "*            unavailable, get life-reading from palm)            *");
            ctx.tt(Space(iLM) + "******************************************************************");

            string sTxt = "PALM READING OF " + draft.Name + "~";
            ctx.tt(Space(Math.Max(0, 40 - sTxt.Length / 2)) + sTxt);

            var phalit = ctx.Providers?.Phalit;
            string intro = phalit?.GetPalmReading("Intro_Palm", lCode) ?? string.Empty;
            ctx.tt(intro);

            if (selectedItemsOrCodes != null)
            {
                foreach (string raw in selectedItemsOrCodes)
                {
                    if (string.IsNullOrWhiteSpace(raw)) continue;
                    string code = PalmCatalog.CodeOf(raw);
                    if (string.IsNullOrEmpty(code)) code = raw.Trim();
                    draft.Lines.Add(raw);
                    string reading = phalit?.GetPalmReading(code, lCode) ?? string.Empty;
                    if (!string.IsNullOrEmpty(reading)) ctx.tt(reading);
                    draft.Pieces.Add(new PalmPiece { Line = raw, Code = code, Text = reading, Kind = "Feature" });
                }
            }

            if (!string.Equals(draft.Mount, "Mount", StringComparison.OrdinalIgnoreCase))
            {
                string key = draft.Mount.ToUpperInvariant();
                string reading = phalit?.GetBrgReadingByName(key, lCode) ?? string.Empty;
                ctx.tt(reading);
                draft.Pieces.Add(new PalmPiece { Line = key, Code = key, Text = reading, Kind = "Mount" });
            }

            if (!string.Equals(draft.Lucky, "Lucky", StringComparison.OrdinalIgnoreCase))
            {
                string key = draft.Lucky.ToUpperInvariant();
                string numStr = key.Length > 1 ? key.Substring(1) : key;
                int num = (int)VbVal(numStr);
                string reading = num > 0 ? (phalit?.GetNumerologyReadingByCol(num, numCol) ?? string.Empty) : string.Empty;
                ctx.tt(reading);
                draft.Pieces.Add(new PalmPiece { Line = key, Code = key, Text = reading, Kind = "Lucky" });
            }

            if (!string.Equals(draft.Remedy, "Remedy", StringComparison.OrdinalIgnoreCase))
            {
                string key = draft.Remedy.ToUpperInvariant();
                string reading = phalit?.GetUpayReading(key, lCode) ?? string.Empty;
                ctx.tt(reading);
                draft.Pieces.Add(new PalmPiece { Line = key, Code = key, Text = reading, Kind = "Remedy" });
            }

            draft.Report = ctx.Tx;
            return draft;
        }
    }
}
