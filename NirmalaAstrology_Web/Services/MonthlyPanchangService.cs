using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Web;
using System.Web.Caching;
using Core.Calculations.Swiss;
using NirmalaAstrology_Web.Models;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>Date-range panchang ki ek row (ek din).</summary>
    public sealed class MonthlyPanchangRow
    {
        public DateTime Date { get; set; }
        public PanchangResult R { get; set; }
        /// <summary>Is din ki grah ghatnayein (Sankranti, ingress, Vakri/Margi, Uday/Asta).</summary>
        public List<string> Events { get; } = new List<string>();
    }

    public sealed class MonthlyPanchangResult
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public string PlaceName { get; set; } = string.Empty;
        public double TimeZone { get; set; }
        public List<MonthlyPanchangRow> Rows { get; } = new List<MonthlyPanchangRow>();
        public List<PanchangEvent> Events { get; } = new List<PanchangEvent>();
        public int Failed { get; set; }
    }

    /// <summary>
    /// Date range ka Panchang (max 366 din), grah ghatnayein aur CSV / Excel (.xlsx) export.
    /// Roz ka calc PanchangCacheService se, isliye daily page ke saath cache share hota hai.
    /// </summary>
    public sealed class MonthlyPanchangService
    {
        public const int MaxDays = 366;
        private static readonly TimeSpan EventCacheDuration = TimeSpan.FromHours(6);
        private readonly PanchangCacheService _cache = new PanchangCacheService();

        public static readonly string[] Headers =
        {
            "Date", "Weekday", "Sunrise", "Sunset", "Moonrise", "Moonset",
            "Tithi", "Tithi End", "Paksha", "Nakshatra", "Nakshatra End", "Yoga", "Yoga End", "Karana",
            "Moon Sign", "Sun Sign", "Amanta Month", "Purnimanta Month",
            "Rahu Kaal", "Yamaganda", "Gulika", "Abhijit", "Brahma Muhurta", "Durmuhurta", "Varjyam", "Amrit Kalam",
            "Dinman", "Ratrimaan", "Events"
        };

        public MonthlyPanchangResult Build(DateTime from, DateTime to, PlaceModel place)
        {
            from = from.Date;
            to = to.Date;
            if (to < from) { var t = from; from = to; to = t; }
            if ((to - from).TotalDays + 1 > MaxDays) to = from.AddDays(MaxDays - 1);

            var res = new MonthlyPanchangResult { From = from, To = to };
            double tz = CoreCalcAdapter.ParseTimeZoneToDecimal(place == null ? null : place.TimeZone, PanchangService.DefaultTimeZone);
            res.TimeZone = tz;
            res.PlaceName = place == null ? string.Empty : place.PlaceName;

            for (DateTime d = from; d <= to; d = d.AddDays(1))
            {
                var r = _cache.GetSwissResult(d, place);
                if (r == null) { res.Failed++; continue; }
                res.Rows.Add(new MonthlyPanchangRow { Date = d, R = r });
            }

            res.Events.AddRange(GetEvents(from, to.AddDays(1), tz));
            var byDate = new Dictionary<DateTime, MonthlyPanchangRow>();
            foreach (var row in res.Rows) byDate[row.Date] = row;
            foreach (var ev in res.Events)
            {
                MonthlyPanchangRow row;
                if (byDate.TryGetValue(ev.Local.AddSeconds(30).Date, out row))
                    row.Events.Add(ev.Title + " " + ev.Local.AddSeconds(30).ToString("hh:mm tt", CultureInfo.InvariantCulture));
            }
            return res;
        }

        /// <summary>Grah ghatnayein [from, toExclusive), 6 ghante cache (place se alag, sirf time zone).</summary>
        public List<PanchangEvent> GetEvents(DateTime from, DateTime toExclusive, double tz)
        {
            string key = string.Format(CultureInfo.InvariantCulture, "nirmala:panchang:events:{0:yyyyMMdd}:{1:yyyyMMdd}:{2:F2}", from, toExclusive, tz);
            var cache = HttpRuntime.Cache;
            if (cache != null)
            {
                var hit = cache[key] as List<PanchangEvent>;
                if (hit != null) return hit;
            }
            List<PanchangEvent> list;
            try
            {
                if (PanchangCoreHost.IsAvailable)
                {
                    var raw = PanchangCoreHost.Planets.Events(from, toExclusive, tz);
                    list = PanchangCoreToSwissAdapter.ToEvents(raw);
                }
                else
                {
                    list = PanchangEvents.Between(from, toExclusive, tz);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[PanchangEvents] " + ex.Message);
                try
                {
                    list = PanchangEvents.Between(from, toExclusive, tz);
                }
                catch
                {
                    return new List<PanchangEvent>();
                }
            }
            if (cache != null)
                cache.Insert(key, list, null, DateTime.UtcNow.Add(EventCacheDuration), Cache.NoSlidingExpiration);
            return list;
        }

        // ------------------------------------------------------------ export table
        public static List<string[]> ToTable(MonthlyPanchangResult m)
        {
            var rows = new List<string[]>();
            foreach (var row in m.Rows)
            {
                var r = row.R;
                bool krishna = r.Tithi != null && r.Tithi.Number > 15;
                rows.Add(new[]
                {
                    row.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    r.VaarName,
                    r.Sunrise.Display, r.Sunset.Display,
                    r.Moonrise != null ? r.Moonrise.Display : "-",
                    r.Moonset != null ? r.Moonset.Display : "-",
                    r.Tithi.Name, r.Tithi.End.Display, krishna ? "Krishna" : "Shukla",
                    r.Nakshatra.Name + " (Pada " + r.Nakshatra.Pada + ")", r.Nakshatra.End.Display,
                    r.Yoga.Name, r.Yoga.End.Display,
                    JoinKaranas(r),
                    r.MoonRashi.Name, r.SunRashi.Name,
                    r.AmantaMaas + (r.IsAdhikMaas ? " (Adhika)" : string.Empty), r.PurnimantaMaas,
                    Win(r.RahuKaal), Win(r.Yamaganda), Win(r.Gulika), Win(r.Abhijit), Win(r.BrahmaMuhurta),
                    Wins(r.Durmuhurta), Wins(r.Varjyam), Wins(r.AmritKalam),
                    r.DinmaanText, r.RatrimaanText,
                    string.Join("; ", row.Events.ToArray())
                });
            }
            return rows;
        }

        private static string Win(TimeWindow w)
        {
            return w == null ? "-" : w.Start.Display + " - " + w.End.Display;
        }

        private static string Wins(List<TimeWindow> list)
        {
            if (list == null || list.Count == 0) return "-";
            var parts = new List<string>();
            foreach (var w in list) parts.Add(Win(w));
            return string.Join("; ", parts.ToArray());
        }

        private static string JoinKaranas(PanchangResult r)
        {
            var parts = new List<string>();
            foreach (var k in r.Karanas) parts.Add(k.Name + " till " + k.End.Display);
            return string.Join("; ", parts.ToArray());
        }

        // ------------------------------------------------------------------- CSV
        /// <summary>UTF-8 with BOM taaki Excel mein sahi khule. Comma, quote, newline escape.</summary>
        public static byte[] ToCsv(MonthlyPanchangResult m)
        {
            var sb = new StringBuilder();
            sb.Append(CsvLine(Headers));
            foreach (var row in ToTable(m)) sb.Append(CsvLine(row));
            var enc = new UTF8Encoding(true);
            var body = enc.GetBytes(sb.ToString());
            var bom = enc.GetPreamble();
            var all = new byte[bom.Length + body.Length];
            Buffer.BlockCopy(bom, 0, all, 0, bom.Length);
            Buffer.BlockCopy(body, 0, all, bom.Length, body.Length);
            return all;
        }

        private static string CsvLine(string[] cells)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < cells.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(CsvCell(cells[i]));
            }
            sb.Append("\r\n");
            return sb.ToString();
        }

        private static string CsvCell(string v)
        {
            if (v == null) return string.Empty;
            // Formula injection: = + - @ se shuru hone wale text ko text hi rakho
            if (v.Length > 0 && (v[0] == '=' || v[0] == '+' || v[0] == '@' || (v[0] == '-' && v.Length > 1 && !char.IsDigit(v[1]))))
                v = "'" + v;
            if (v.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0)
                return "\"" + v.Replace("\"", "\"\"") + "\"";
            return v;
        }

        // ------------------------------------------------------------------ XLSX
        /// <summary>Bina kisi library ke minimal .xlsx (inline strings, bold header, freeze row, column widths).</summary>
        public static byte[] ToXlsx(MonthlyPanchangResult m)
        {
            var rows = ToTable(m);
            using (var ms = new MemoryStream())
            {
                using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
                {
                    Add(zip, "[Content_Types].xml",
                        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                        "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                        "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                        "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                        "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
                        "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                        "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>" +
                        "</Types>");
                    Add(zip, "_rels/.rels",
                        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                        "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                        "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
                        "</Relationships>");
                    Add(zip, "xl/workbook.xml",
                        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                        "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">" +
                        "<sheets><sheet name=\"Panchang\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
                    Add(zip, "xl/_rels/workbook.xml.rels",
                        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                        "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                        "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
                        "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>" +
                        "</Relationships>");
                    Add(zip, "xl/styles.xml",
                        "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                        "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
                        "<fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font><font><b/><sz val=\"11\"/><color rgb=\"FFFFFFFF\"/><name val=\"Calibri\"/></font></fonts>" +
                        "<fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill>" +
                        "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFC62828\"/><bgColor indexed=\"64\"/></patternFill></fill></fills>" +
                        "<borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders>" +
                        "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
                        "<cellXfs count=\"2\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
                        "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"2\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\"/></cellXfs>" +
                        "<cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles>" +
                        "</styleSheet>");

                    var sb = new StringBuilder();
                    sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                    sb.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
                    sb.Append("<sheetViews><sheetView workbookViewId=\"0\"><pane ySplit=\"1\" topLeftCell=\"A2\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews>");
                    sb.Append("<cols>");
                    for (int c = 0; c < Headers.Length; c++)
                    {
                        int w = ColWidth(c);
                        sb.Append("<col min=\"").Append(c + 1).Append("\" max=\"").Append(c + 1).Append("\" width=\"").Append(w).Append("\" customWidth=\"1\"/>");
                    }
                    sb.Append("</cols><sheetData>");
                    AppendRow(sb, 1, Headers, 1);
                    for (int i = 0; i < rows.Count; i++) AppendRow(sb, i + 2, rows[i], 0);
                    sb.Append("</sheetData></worksheet>");
                    Add(zip, "xl/worksheets/sheet1.xml", sb.ToString());
                }
                return ms.ToArray();
            }
        }

        private static int ColWidth(int c)
        {
            string h = Headers[c];
            if (h == "Events") return 60;
            if (h == "Durmuhurta" || h == "Varjyam" || h == "Amrit Kalam" || h == "Karana") return 34;
            if (h == "Date") return 12;
            if (h == "Weekday") return 14;
            if (h.EndsWith("Kaal") || h == "Yamaganda" || h == "Gulika" || h == "Abhijit" || h == "Brahma Muhurta") return 26;
            return 18;
        }

        private static void AppendRow(StringBuilder sb, int rowNum, string[] cells, int style)
        {
            sb.Append("<row r=\"").Append(rowNum).Append("\">");
            for (int c = 0; c < cells.Length; c++)
            {
                sb.Append("<c r=\"").Append(ColName(c)).Append(rowNum).Append("\" t=\"inlineStr\"");
                if (style != 0) sb.Append(" s=\"").Append(style).Append("\"");
                sb.Append("><is><t xml:space=\"preserve\">").Append(XmlEscape(cells[c])).Append("</t></is></c>");
            }
            sb.Append("</row>");
        }

        private static string ColName(int index)
        {
            string s = string.Empty;
            index++;
            while (index > 0)
            {
                int rem = (index - 1) % 26;
                s = (char)('A' + rem) + s;
                index = (index - 1) / 26;
            }
            return s;
        }

        private static string XmlEscape(string v)
        {
            if (string.IsNullOrEmpty(v)) return string.Empty;
            var sb = new StringBuilder(v.Length + 8);
            foreach (char ch in v)
            {
                switch (ch)
                {
                    case '&': sb.Append("&amp;"); break;
                    case '<': sb.Append("&lt;"); break;
                    case '>': sb.Append("&gt;"); break;
                    case '"': sb.Append("&quot;"); break;
                    default:
                        if (ch >= 0x20 || ch == '\t' || ch == '\n' || ch == '\r') sb.Append(ch);
                        break;
                }
            }
            return sb.ToString();
        }

        private static void Add(ZipArchive zip, string name, string content)
        {
            var entry = zip.CreateEntry(name);
            using (var s = entry.Open())
            {
                var bytes = new UTF8Encoding(false).GetBytes(content);
                s.Write(bytes, 0, bytes.Length);
            }
        }
    }
}
