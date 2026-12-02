using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    public sealed class SpecialMuhurat
    {
        public string TypeCode { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan? FromTime { get; set; }
        public TimeSpan? ToTime { get; set; }
        public string Mode { get; set; } = string.Empty;
        public string Remark { get; set; } = string.Empty;
    }

    public sealed class DoshaSpan
    {
        public string Code { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }

    public sealed class MuhuratHit
    {
        public DateTime Date { get; set; }
        public string Vaar { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public string Dosha { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
    }

    public sealed class MuhuratKind
    {
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int Days { get; set; }
        public bool UsesSpecial { get; set; }

        public static IReadOnlyList<MuhuratKind> All() => new[]
        {
            Make("PUSYA", "Pusya", 30, false),
            Make("ABHIJIT", "Abhijit", 1, false),
            Make("CHATUR", "Chatur-Ghatika", 1, false),
            Make("ALL_PURPOSE", "All Purpose", 30, false),
            Make("VIVAH", "Marriage", 30, false),
            Make("RAHU", "Rahu Kaal", 365, false),
            Make("GRIH_ARAMBH", "Grih Arambh", 30, true),
            Make("NEW_PARVESH", "New Griha Parvesh", 30, true),
            Make("OLD_PARVESH", "Old Griha Parvesh", 30, true),
            Make("SHOP", "Shop", 30, true)
        };

        private static MuhuratKind Make(string code, string title, int days, bool special)
            => new MuhuratKind { Code = code, Title = title, Days = days, UsesSpecial = special };
    }

    public sealed class VivahDateRow
    {
        public DateTime Date { get; set; }
        public int RashiNo { get; set; }
        public string Side { get; set; } = string.Empty;
    }

    public sealed class ImportLine
    {
        public int LineNumber { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool CanImport { get; set; }
        public Dictionary<string, string> Cells { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    }

    public sealed class ParsedSpan
    {
        public string Element { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int? Number { get; set; }
        public DateTime End { get; set; }
    }

    public sealed class ParsedPeriod
    {
        public string Kind { get; set; } = string.Empty;
        public DateTime FromAt { get; set; }
        public DateTime ToAt { get; set; }
        public int Seq { get; set; }
    }

    public sealed class ParsedPlanet
    {
        public string Planet { get; set; } = string.Empty;
        public int RashiNo { get; set; }
    }

    public sealed class ParsedPanchangDay
    {
        public DateTime Date { get; set; }
        public string Source { get; set; } = string.Empty;
        public string Status { get; set; } = "OK";
        public string Message { get; set; } = string.Empty;
        public bool CanImport { get; set; } = true;
        public int Vaar { get; set; }
        public DateTime Sunrise { get; set; }
        public DateTime Sunset { get; set; }
        public bool HasSun { get; set; }
        public string Paksha { get; set; } = string.Empty;
        public string ChandraMasa { get; set; } = string.Empty;
        public string SaurMasa { get; set; } = string.Empty;
        public string Ritu { get; set; } = string.Empty;
        public string Ayana { get; set; } = string.Empty;
        public string YearName { get; set; } = string.Empty;
        public int MoonRashi { get; set; }
        public DateTime MoonEnd { get; set; }
        public bool HasMoon { get; set; }
        public List<ParsedSpan> Tithis { get; } = new List<ParsedSpan>();
        public List<ParsedSpan> Nakshatras { get; } = new List<ParsedSpan>();
        public List<ParsedSpan> Yogas { get; } = new List<ParsedSpan>();
        public List<ParsedSpan> Karanas { get; } = new List<ParsedSpan>();
        public List<ParsedPeriod> Periods { get; set; } = new List<ParsedPeriod>();
        public List<ParsedPlanet> Planets { get; } = new List<ParsedPlanet>();
    }

    public sealed class ImportPreview
    {
        public string Kind { get; set; } = string.Empty;
        public bool Blocked { get; set; }
        public string BlockReason { get; set; } = string.Empty;
        public List<ImportLine> Lines { get; } = new List<ImportLine>();
        public List<ParsedPanchangDay> ParsedDays { get; set; }

        public int Importable()
        {
            int count = 0;
            foreach (var l in Lines) if (l.CanImport) count++;
            return count;
        }
    }

    public static class MuhuratPriority
    {
        public static string SourceOf(bool hasSpecial) => hasSpecial ? "Special" : "Rule";
    }

    public static class MuhuratDate
    {
        public static string NormalizeFormat(string format)
        {
            string text = (format ?? string.Empty).Trim();
            if (text.Length == 0) return "dd.MM.yyyy";
            text = text.Replace("YYYY", "yyyy").Replace("YY", "yy").Replace("DD", "dd");
            if (text.IndexOf("yyyy", StringComparison.OrdinalIgnoreCase) >= 0 && text.Contains("mm") && !text.Contains("MM"))
                text = text.Replace("mm", "MM");
            return text;
        }

        public static bool TryParse(string text, string format, out DateTime value)
        {
            value = DateTime.MinValue;
            string pattern = NormalizeFormat(format);
            if (DateTime.TryParseExact((text ?? string.Empty).Trim(), pattern, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
            {
                value = parsed.Date;
                return true;
            }
            return false;
        }
    }

    public static class MuhuratSearch
    {
        public static bool CountsAsSpecial(SpecialMuhurat row)
        {
            if (row == null) return false;
            if (string.Equals(row.Mode, "ALL_DAY", StringComparison.OrdinalIgnoreCase) && !row.FromTime.HasValue && !row.ToTime.HasValue)
                return false;
            return row.FromTime.HasValue || row.ToTime.HasValue;
        }

        public static string Clock(SpecialMuhurat row)
        {
            if (row == null) return string.Empty;
            if (string.Equals(row.Mode, "UPTO", StringComparison.OrdinalIgnoreCase) && row.FromTime.HasValue)
                return "Upto " + row.FromTime.Value.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
            if (string.Equals(row.Mode, "AFTER", StringComparison.OrdinalIgnoreCase) && row.FromTime.HasValue)
                return "After " + row.FromTime.Value.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
            if (row.FromTime.HasValue && row.ToTime.HasValue)
                return row.FromTime.Value.ToString(@"hh\:mm", CultureInfo.InvariantCulture) + " \u2013 " + row.ToTime.Value.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
            if (row.FromTime.HasValue)
                return row.FromTime.Value.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
            return string.Empty;
        }

        public static List<MuhuratHit> SpecialOrRule(
            MuhuratKind kind,
            DateTime start,
            IList<SpecialMuhurat> specials,
            Func<DateTime, string> vaarOf,
            Func<DateTime, string> doshaOf,
            Func<DateTime, bool, string> ruleOf)
        {
            var hits = new List<MuhuratHit>();
            int days = kind == null ? 1 : Math.Max(1, kind.Days);
            var covered = new HashSet<DateTime>();
            if (specials != null)
            {
                foreach (var row in specials)
                {
                    if (row == null || row.Date < start.Date || row.Date > start.Date.AddDays(days - 1)) continue;
                    if (!CountsAsSpecial(row)) continue;
                    covered.Add(row.Date);
                    hits.Add(Hit(row.Date, vaarOf, doshaOf, Clock(row), MuhuratPriority.SourceOf(true), row.Remark));
                }
            }
            if (ruleOf == null) return hits;
            for (int offset = 0; offset < days; offset++)
            {
                DateTime day = start.Date.AddDays(offset);
                if (covered.Contains(day)) continue;
                string text = ruleOf(day, offset == 0);
                if (string.IsNullOrWhiteSpace(text)) continue;
                hits.Add(Hit(day, vaarOf, doshaOf, string.Empty, MuhuratPriority.SourceOf(false), text.Trim()));
            }
            return hits;
        }

        public static List<MuhuratHit> Rahu(DateTime start, Func<DateTime, int> vaarNumber, Func<DateTime, string> doshaOf)
        {
            var hits = new List<MuhuratHit>();
            for (int offset = 0; offset < 365; offset++)
            {
                DateTime day = start.Date.AddDays(offset);
                int vaar = vaarNumber?.Invoke(day) ?? 0;
                string clock = RahuKaalTable.Clock(vaar);
                if (clock.Length == 0) continue;
                hits.Add(Hit(day, _ => HinduVaar.Name(vaar), doshaOf, clock, "Rule", string.Empty));
            }
            return hits;
        }

        public static List<MuhuratHit> Marriage(
            IList<VivahDateRow> rows,
            bool skipEarly,
            DateTime today,
            Func<DateTime, string> vaarOf,
            Func<DateTime, string> doshaOf,
            Func<DateTime, string> detailOf)
        {
            var hits = new List<MuhuratHit>();
            if (rows == null) return hits;
            DateTime earliest = today.Date.AddDays(15);
            foreach (var row in rows)
            {
                if (skipEarly && row.Date < earliest) continue;
                string detail = detailOf?.Invoke(row.Date) ?? string.Empty;
                hits.Add(Hit(row.Date, vaarOf, doshaOf, string.Empty, "Rule", detail));
            }
            return hits;
        }

        private static MuhuratHit Hit(DateTime day, Func<DateTime, string> vaarOf, Func<DateTime, string> doshaOf, string clock, string source, string details)
        {
            string dosha = doshaOf?.Invoke(day);
            if (string.IsNullOrEmpty(dosha)) dosha = "\u2014";
            string vaar = vaarOf?.Invoke(day) ?? string.Empty;
            return new MuhuratHit { Date = day, Vaar = vaar, Time = clock ?? string.Empty, Source = source, Dosha = dosha, Details = details ?? string.Empty };
        }
    }

    public static class PanchangFileParser
    {
        public const string DetailSource = "DETAIL_TXT";
        public const string SunriseSource = "SUNRISE_TSV";

        private static readonly Regex MonthHeader = new Regex(@"^(January|February|March|April|May|June|July|August|September|October|November|December)\s+(\d{1,2}),\s+(\d{4}):\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex TillItem = new Regex(@"^(.+?)\s+till\s+(\d{1,2}:\d{2})(\*)?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex WholeItem = new Regex(@"^(.+?)\s+\(whole day\)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex RangeItem = new Regex(@"^(\d{1,2}:\d{2})(\*)?\s*-\s*(\d{1,2}:\d{2})(\*)?$", RegexOptions.CultureInvariant);
        private static readonly Regex ClockItem = new Regex(@"^(\d{1,2}):(\d{2})(\*)?$", RegexOptions.CultureInvariant);

        private static readonly Dictionary<string, int> TithiNo = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            {"pratipat",1},{"dwitiya",2},{"tritiya",3},{"chaturthi",4},{"panchami",5},
            {"shashthi",6},{"shashti",6},{"sapthami",7},{"saptami",7},{"ashtami",8},
            {"navami",9},{"dasami",10},{"dashami",10},{"ekadasi",11},{"dwadasi",12},
            {"trayodasi",13},{"chaturdasi",14}
        };

        private static readonly Dictionary<string, int> NakshatraNo = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            {"aswi",1},{"aswini",1},{"ashwini",1},{"bhar",2},{"bharani",2},{"krit",3},{"krittika",3},
            {"rohi",4},{"rohini",4},{"mrig",5},{"mrigasira",5},{"mrigashira",5},{"ardr",6},{"aardra",6},{"ardra",6},
            {"puna",7},{"punarvasu",7},{"push",8},{"pushya",8},{"pushyami",8},{"asre",9},{"aasresha",9},{"ashlesha",9},
            {"magh",10},{"magha",10},{"ppha",11},{"poorva phalguni",11},{"purva phalguni",11},{"upha",12},{"uttara phalguni",12},
            {"hast",13},{"hastha",13},{"hasta",13},{"chit",14},{"chitra",14},{"swat",15},{"swaati",15},{"swati",15},
            {"visa",16},{"visakha",16},{"vishakha",16},{"anu",17},{"anuradha",17},{"jye",18},{"jyeshtha",18},
            {"mool",19},{"moola",19},{"psha",20},{"usha",21},{"srav",22},{"sravanam",22},{"shravana",22},
            {"dhan",23},{"dhanishta",23},{"sata",24},{"shatabhisha",24},{"pbha",25},{"ubha",26},{"uttarabhadra",26},{"uttara bhadrapada",26},
            {"reva",27},{"revati",27}
        };

        private static readonly Dictionary<string, int> YogaNo = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            {"vishkambha",1},{"priti",2},{"ayushman",3},{"saubhagya",4},{"sobhana",5},{"shobhana",5},
            {"atiganda",6},{"sukarman",7},{"sukarma",7},{"dhriti",8},{"soola",9},{"shoola",9},
            {"ganda",10},{"vriddhi",11},{"dhruva",12},{"vyaghata",13},{"harshana",14},{"vajra",15},
            {"siddhi",16},{"vyatipata",17},{"variyan",18},{"parigha",19},{"siva",20},{"shiva",20},
            {"siddha",21},{"sadhya",22},{"shubha",23},{"shukla",24},{"brahma",25},{"indra",26},{"vaidhriti",27}
        };

        private static readonly HashSet<string> KaranaNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "bava","balava","kaulava","taitula","garija","vanija","vishti","sakuna","chatushpada","naga","kimstughna" };

        private static readonly Dictionary<string, int> RashiNo = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            {"mesh",1},{"mesham",1},{"aries",1},{"vrish",2},{"vrushabham",2},{"taurus",2},
            {"mith",3},{"mithun",3},{"mithunam",3},{"gemini",3},{"kark",4},{"karka",4},{"karkatakam",4},{"cancer",4},
            {"simh",5},{"simham",5},{"leo",5},{"kanya",6},{"virgo",6},{"tula",7},{"libra",7},
            {"vrisch",8},{"vruschikam",8},{"scorpio",8},{"dhanu",9},{"dhanur",9},{"sagittarius",9},
            {"makar",10},{"makaram",10},{"capricorn",10},{"kumbh",11},{"kumbham",11},{"aquarius",11},{"meen",12},{"meenam",12},{"pisces",12}
        };

        public static string Detect(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            foreach (string raw in text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
            {
                string t = raw.Trim().Trim('\uFEFF');
                if (t.Length == 0) continue;
                if (t.StartsWith("Gregorian Date", StringComparison.OrdinalIgnoreCase) && t.Contains("\t")) return SunriseSource;
                if (MonthHeader.IsMatch(t)) return DetailSource;
                return string.Empty;
            }
            return string.Empty;
        }

        public static ImportPreview Read(string text)
        {
            string kind = Detect(text);
            var preview = new ImportPreview { Kind = kind };
            if (kind.Length == 0)
            {
                preview.Blocked = true;
                preview.BlockReason = "The date lines are not Month d, yyyy or d-mm-yyyy.";
                return preview;
            }
            var days = kind == SunriseSource ? ReadSunrise(text) : ReadDetail(text);
            preview.ParsedDays = days;
            int idx = 0;
            foreach (var d in days)
            {
                idx++;
                string prefix = d.Date == DateTime.MinValue ? string.Empty : d.Date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + "  ";
                var line = new ImportLine
                {
                    LineNumber = idx,
                    Status = d.Status,
                    Message = prefix + d.Message,
                    CanImport = d.CanImport
                };
                line.Cells["date"] = d.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                line.Cells["source"] = d.Source;
                preview.Lines.Add(line);
            }
            return preview;
        }

        public static string OverlapNote(DateTime winner, DateTime other)
        {
            double minutes = Math.Abs((winner - other).TotalMinutes);
            if (minutes == 0) return string.Empty;
            return minutes <= 2 ? "Info" : "Warning";
        }

        private static List<ParsedPanchangDay> ReadDetail(string text)
        {
            var days = new List<ParsedPanchangDay>();
            var body = new List<string>();
            DateTime header = DateTime.MinValue;
            bool open = false;
            foreach (string raw in text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
            {
                var m = MonthHeader.Match(raw.Trim());
                if (m.Success)
                {
                    if (open) days.Add(ParseDetailBlock(header, body));
                    header = new DateTime(
                        int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture),
                        DateTime.ParseExact(m.Groups[1].Value + " 1, 2000", "MMMM d, yyyy", CultureInfo.GetCultureInfo("en-US")).Month,
                        int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture));
                    body.Clear();
                    open = true;
                }
                else if (open) body.Add(raw);
            }
            if (open) days.Add(ParseDetailBlock(header, body));
            return days;
        }

        private static ParsedPanchangDay ParseDetailBlock(DateTime day, List<string> body)
        {
            var parsed = new ParsedPanchangDay { Date = day, Source = DetailSource, Message = "Detail" };
            string periodKind = string.Empty;
            int seq = 0;
            foreach (string item in string.Join(" ", body).Split(','))
            {
                string text = item.Trim();
                if (text.Length == 0) continue;
                string lower = text.ToLowerInvariant();
                if (lower.StartsWith("sunrise at", StringComparison.Ordinal))
                {
                    var ck = ClockOf(text.Substring(10).Trim(), false);
                    if (ck.HasValue) { parsed.Sunrise = day.Add(ck.Value); parsed.HasSun = true; }
                    continue;
                }
                if (lower.StartsWith("sunset at", StringComparison.Ordinal))
                {
                    var ck = ClockOf(text.Substring(9).Trim(), false);
                    if (ck.HasValue) parsed.Sunset = day.Add(ck.Value);
                    continue;
                }
                if (lower.StartsWith("rahuk", StringComparison.Ordinal)) periodKind = "RAHU";
                else if (lower.StartsWith("gulikak", StringComparison.Ordinal)) periodKind = "GULIKA";
                else if (lower.StartsWith("yamag", StringComparison.Ordinal)) periodKind = "YAMAGANDA";
                else if (lower.StartsWith("varjya", StringComparison.Ordinal)) periodKind = "VARJYA";
                else if (lower.StartsWith("durmuhurta", StringComparison.Ordinal)) periodKind = "DURMUHURTA";
                if (periodKind.Length > 0 && text.Contains(":")) text = text.Substring(text.IndexOf(':') + 1).Trim();
                var rm = RangeItem.Match(text);
                if (rm.Success && periodKind.Length > 0)
                {
                    seq++;
                    var f = ClockOf(rm.Groups[1].Value, rm.Groups[2].Value == "*");
                    var t = ClockOf(rm.Groups[3].Value, rm.Groups[4].Value == "*");
                    parsed.Periods.Add(new ParsedPeriod { Kind = periodKind, Seq = seq, FromAt = f.HasValue ? day.Add(f.Value) : day, ToAt = t.HasValue ? day.Add(t.Value) : day });
                    continue;
                }
                periodKind = string.Empty;
                if (TillItem.IsMatch(text) || WholeItem.IsMatch(text)) continue;
            }
            return parsed;
        }

        private static List<ParsedPanchangDay> ReadSunrise(string text)
        {
            var days = new List<ParsedPanchangDay>();
            string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            if (lines.Length == 0) return days;
            string[] header = lines[0].Split('\t');
            var cols = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int c = 0; c < header.Length; c++) cols[header[c].Trim()] = c;

            for (int r = 1; r < lines.Length; r++)
            {
                string[] cells = lines[r].Split('\t');
                if (cells.Length < 2 || string.Join("", cells).Trim().Length == 0) continue;
                var d = new ParsedPanchangDay { Source = SunriseSource, Message = "Sunrise table" };
                string dtTxt = cols.TryGetValue("Gregorian Date", out int gIdx) && gIdx < cells.Length ? cells[gIdx].Trim() : "";
                if (DateTime.TryParseExact(dtTxt, new[] { "d-MM-yyyy", "dd-MM-yyyy", "d-M-yyyy" }, CultureInfo.GetCultureInfo("en-US"), DateTimeStyles.None, out DateTime parsedDt))
                    d.Date = parsedDt.Date;
                else
                {
                    d.Status = "Error"; d.CanImport = false; d.Message = "Date '" + dtTxt + "' is not d-mm-yyyy.";
                }
                days.Add(d);
            }
            return days;
        }

        private static TimeSpan? ClockOf(string text, bool nextDay)
        {
            var m = ClockItem.Match((text ?? string.Empty).Trim());
            if (!m.Success) return null;
            var ts = new TimeSpan(int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture), 0);
            if (nextDay || m.Groups[3].Value == "*") ts = ts.Add(TimeSpan.FromDays(1));
            return ts;
        }
    }

    public static class ImportParsers
    {
        public const string SpecialKind = "muhurat_special";
        public const string DoshaKind = "dosha_period";
        public const string ChandraKind = "chandra_masa_start";
        public const string GuruKind = "guru_transit";
        public const string VivahDateKind = "vivah_muhurta_date";
        public const string VivahLagnaKind = "vivah_muhurta_lagna";
        public const string PanchangKind = "panchang_daily";
        public const string DetailKind = PanchangFileParser.DetailSource;
        public const string SunriseKind = PanchangFileParser.SunriseSource;

        private static readonly string[] SpecialTypes = { "GRIH_ARAMBH", "NEW_PARVESH", "OLD_PARVESH", "SHOP", "VIVAH" };
        private static readonly string[] DoshaCodes = { "HOLA_ASHTAK", "SHRADHA_PAKSHA", "BHISHMA_PANCHAK", "GURU_ASTA", "SHUKRA_ASTA", "GRAHAN", "SAMVATSAR", "GURU_VAKRI" };

        public static ImportPreview Parse(string kind, string text, string dateFormat, string delimiter)
        {
            string detected = PanchangFileParser.Detect(text);
            if (detected.Length > 0 || kind == DetailKind || kind == SunriseKind)
            {
                if (detected.Length == 0)
                    return new ImportPreview { Kind = kind, Blocked = true, BlockReason = "The date lines are not Month d, yyyy or d-mm-yyyy." };
                return PanchangFileParser.Read(text);
            }

            var preview = new ImportPreview { Kind = kind };
            var rows = SplitText(text, delimiter);
            if (rows.Count == 0)
            {
                preview.Blocked = true;
                preview.BlockReason = "The file has no rows.";
                return preview;
            }

            string[] header = HeaderOf(rows[0]);
            int start = header != null ? 1 : 0;
            for (int index = start; index < rows.Count; index++)
            {
                var line = new ImportLine { LineNumber = index + 1 };
                string[] cells = rows[index];
                if (header == null)
                    ApplyDefault(kind, cells, line);
                else
                    for (int col = 0; col < Math.Min(header.Length, cells.Length); col++)
                        line.Cells[header[col]] = cells[col].Trim();

                Validate(kind, line, dateFormat);
                preview.Lines.Add(line);
            }

            if (kind == SpecialKind) MarkConflicts(preview);
            if (kind == PanchangKind) CheckYearLength(preview);
            return preview;
        }

        public static string Cell(ImportLine line, string key)
            => (line != null && line.Cells != null && line.Cells.TryGetValue(key, out string v)) ? (v ?? string.Empty).Trim() : string.Empty;

        public static bool TryTime(string text, out TimeSpan value)
        {
            value = TimeSpan.Zero;
            string raw = (text ?? string.Empty).Trim().ToLowerInvariant().Replace(".", ":");
            if (raw.Length == 0) return false;
            int marker = 0;
            if (raw.EndsWith("am", StringComparison.Ordinal)) { marker = -1; raw = raw.Substring(0, raw.Length - 2).Trim(); }
            else if (raw.EndsWith("pm", StringComparison.Ordinal)) { marker = 1; raw = raw.Substring(0, raw.Length - 2).Trim(); }
            else if (raw.EndsWith("nn", StringComparison.Ordinal)) { raw = raw.Substring(0, raw.Length - 2).Trim(); }
            string[] parts = raw.Split(':');
            if (parts.Length < 2 || !int.TryParse(parts[0], out int hour) || !int.TryParse(parts[1], out int minute)) return false;
            if (minute < 0 || minute > 59) return false;
            if (marker != 0)
            {
                if (hour < 1 || hour > 12) return false;
                if (marker > 0 && hour < 12) hour += 12;
                if (marker < 0 && hour == 12) hour = 0;
            }
            else if (hour < 0 || hour > 23) return false;
            value = new TimeSpan(hour, minute, 0);
            return true;
        }

        private static void CheckYearLength(ImportPreview preview)
        {
            int count = 0;
            foreach (var line in preview.Lines) if (line.Status != "Error") count++;
            if (count != 365 && count != 366)
            {
                preview.Blocked = true;
                preview.BlockReason = "A yearly panchang needs 365 or 366 rows. This file has " + count + ".";
            }
        }

        private static void MarkConflicts(ImportPreview preview)
        {
            var groups = new Dictionary<string, List<ImportLine>>(StringComparer.OrdinalIgnoreCase);
            foreach (var line in preview.Lines)
            {
                if (line.Status == "Error") continue;
                string key = Cell(line, "type_code") + "|" + Cell(line, "muhurat_date");
                if (!groups.TryGetValue(key, out var list)) groups[key] = list = new List<ImportLine>();
                list.Add(line);
            }
            foreach (var pair in groups)
            {
                bool upto = false, after = false;
                foreach (var line in pair.Value)
                {
                    if (string.Equals(Cell(line, "mode"), "UPTO", StringComparison.OrdinalIgnoreCase)) upto = true;
                    if (string.Equals(Cell(line, "mode"), "AFTER", StringComparison.OrdinalIgnoreCase)) after = true;
                }
                if (upto && after)
                {
                    foreach (var line in pair.Value)
                    {
                        line.Status = "Conflict";
                        line.Message = "Upto and After are both present for this type and date.";
                        line.CanImport = false;
                    }
                }
            }
        }

        private static void Validate(string kind, ImportLine line, string dateFormat)
        {
            if (kind == SpecialKind) ValidateSpecial(line, dateFormat);
            else if (kind == DoshaKind) ValidateDosha(line, dateFormat);
            else if (kind == ChandraKind) { RequireDate(line, "masa_date", dateFormat); RequireText(line, "masa_name"); }
            else if (kind == GuruKind) { RequireDate(line, "from_date", dateFormat); RequireNumber(line, "rashi_no", 1, 12); }
            else if (kind == VivahDateKind) { RequireDate(line, "muhurat_date", dateFormat); RequireNumber(line, "rashi_no", 0, 12); RequireList(line, "side", new[] { "BOY", "GIRL", "ALL" }); }
            else if (kind == VivahLagnaKind) { RequireDate(line, "muhurat_date", dateFormat); RequireNumber(line, "slot_no", 1, 6); RequireNumber(line, "lagna_no", 1, 13); }
            else if (kind == PanchangKind) { RequireDate(line, "date", dateFormat); RequireText(line, "tithi_name"); RequireText(line, "nakshatra_name"); RequireText(line, "yoga_name"); RequireText(line, "karan_name"); }
            else { line.Status = "Error"; line.Message = "Unknown file type."; }

            if (line.Status.Length == 0) { line.Status = "OK"; line.CanImport = true; }
        }

        private static void ValidateSpecial(ImportLine line, string dateFormat)
        {
            RequireList(line, "type_code", SpecialTypes);
            RequireDate(line, "muhurat_date", dateFormat);
            string mode = Cell(line, "mode").ToUpperInvariant();
            if (mode.Length == 0)
            {
                if (Cell(line, "from_time").Length == 0 && Cell(line, "to_time").Length == 0) mode = "ALL_DAY";
                else if (Cell(line, "from_time").Length > 0 && Cell(line, "to_time").Length > 0) mode = "RANGE";
                line.Cells["mode"] = mode;
            }
            if (mode != "UPTO" && mode != "AFTER" && mode != "RANGE" && mode != "ALL_DAY")
            {
                Fail(line, "Mode must be UPTO, AFTER, RANGE, or ALL_DAY.");
                return;
            }
            string fTxt = Cell(line, "from_time");
            string tTxt = Cell(line, "to_time");
            if (fTxt.Length == 0 && tTxt.Length == 0)
            {
                line.Status = "Warning";
                line.Message = "Time is blank. This row has no special clock; the rule check is used when no other special row exists.";
                line.CanImport = true;
                return;
            }
            TimeSpan fTm = TimeSpan.Zero, tTm = TimeSpan.Zero;
            if (fTxt.Length > 0 && !TryTime(fTxt, out fTm)) { Fail(line, "From time is not a clock."); return; }
            if (tTxt.Length > 0 && !TryTime(tTxt, out tTm)) { Fail(line, "To time is not a clock."); return; }
            if (mode == "RANGE" && fTxt.Length > 0 && tTxt.Length > 0 && tTm <= fTm) { Fail(line, "To time is not after from time."); return; }
            if ((mode == "UPTO" || mode == "AFTER") && fTxt.Length == 0) Fail(line, "This mode needs a clock.");
        }

        private static void ValidateDosha(ImportLine line, string dateFormat)
        {
            RequireList(line, "dosha_code", DoshaCodes);
            if (!MuhuratDate.TryParse(Cell(line, "from_date"), dateFormat, out DateTime f))
            { Fail(line, "From date is not " + MuhuratDate.NormalizeFormat(dateFormat) + "."); return; }
            if (!MuhuratDate.TryParse(Cell(line, "to_date"), dateFormat, out DateTime t))
            { Fail(line, "To date is not " + MuhuratDate.NormalizeFormat(dateFormat) + "."); return; }
            if (t < f) Fail(line, "To date is before from date.");
        }

        private static void RequireDate(ImportLine line, string key, string format)
        {
            if (line.Status == "Error") return;
            if (!MuhuratDate.TryParse(Cell(line, key), format, out _))
                Fail(line, key + " is not " + MuhuratDate.NormalizeFormat(format) + ".");
        }

        private static void RequireText(ImportLine line, string key)
        {
            if (line.Status == "Error") return;
            if (Cell(line, key).Length == 0) Fail(line, key + " is empty.");
        }

        private static void RequireNumber(ImportLine line, string key, int min, int max)
        {
            if (line.Status == "Error") return;
            if (!int.TryParse(Cell(line, key), NumberStyles.Integer, CultureInfo.InvariantCulture, out int num) || num < min || num > max)
                Fail(line, key + " must be " + min + " to " + max + ".");
        }

        private static void RequireList(ImportLine line, string key, string[] allowed)
        {
            if (line.Status == "Error") return;
            string value = Cell(line, key).ToUpperInvariant();
            line.Cells[key] = value;
            foreach (string item in allowed) if (value == item) return;
            Fail(line, key + " is not a known code.");
        }

        private static void Fail(ImportLine line, string message)
        {
            if (line.Status == "Error") return;
            line.Status = "Error";
            line.Message = message;
            line.CanImport = false;
        }

        private static void ApplyDefault(string kind, string[] cells, ImportLine line)
        {
            string[] keys;
            switch (kind)
            {
                case SpecialKind: keys = new[] { "type_code", "muhurat_date", "from_time", "to_time", "mode", "remark" }; break;
                case DoshaKind: keys = new[] { "dosha_code", "from_date", "to_date", "note" }; break;
                case ChandraKind: keys = new[] { "masa_date", "masa_name" }; break;
                case GuruKind: keys = new[] { "from_date", "rashi_no" }; break;
                case VivahDateKind: keys = new[] { "muhurat_date", "rashi_no", "side" }; break;
                case VivahLagnaKind: keys = new[] { "muhurat_date", "slot_no", "lagna_no", "remark" }; break;
                default: keys = new[] { "date", "vaar", "sunrise", "sunset", "tithi_no", "tithi_name", "tithi_end", "nakshatra_no", "nakshatra_name", "nakshatra_end", "yoga_no", "yoga_name", "yoga_end", "karan_no", "karan_name", "karan_end", "paksha", "chandra_masa", "saur_masa", "samvat", "ayan", "gola", "ritu" }; break;
            }
            for (int i = 0; i < keys.Length; i++)
                line.Cells[keys[i]] = i < cells.Length ? cells[i].Trim() : string.Empty;
        }

        private static string[] HeaderOf(string[] cells)
        {
            if (cells.Length == 0) return null;
            string first = cells[0].Trim().Trim('\uFEFF').ToLowerInvariant();
            if (first == "type_code" || first == "dosha_code" || first == "masa_date" || first == "from_date" || first == "date" || first == "muhurat_date")
            {
                var names = new string[cells.Length];
                for (int i = 0; i < cells.Length; i++) names[i] = cells[i].Trim().Trim('\uFEFF').ToLowerInvariant();
                return names;
            }
            return null;
        }

        private static List<string[]> SplitText(string text, string delimiter)
        {
            var rows = new List<string[]>();
            if (text == null) return rows;
            foreach (string raw in text.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n'))
            {
                if (raw.Trim().Length == 0) continue;
                rows.Add(SplitRow(raw, delimiter));
            }
            return rows;
        }

        public static string[] SplitRow(string line, string delimiter)
        {
            string mark = (delimiter ?? string.Empty).Trim().ToLowerInvariant();
            char splitter;
            if (mark == "tab" || mark == "\t") splitter = '\t';
            else if (mark == ";" || mark == "semicolon") splitter = ';';
            else if (mark == "," || mark == "comma") splitter = ',';
            else if (line.Contains("\t")) splitter = '\t';
            else if (line.Contains(";")) splitter = ';';
            else splitter = ',';
            return line.Split(splitter);
        }
    }

    /// <summary>
    /// Port of Muhurat.vb + m1Marriage_Muhurata.vb + a5Fill_Yearly_Muhurat_Data.vb + a3Functions_Gen.Muhurat_Dosha_Manual_and_Auto + tTodayzKaalShudhi.vb.
    /// </summary>
    public static class MuhuratKaalEngine
    {
        public static string ChandraMasaDates(DateTime dt)
        {
            if (dt > new DateTime(2018, 3, 17)) return string.Empty;
            if (dt >= new DateTime(2018, 3, 17)) return "Chaitra";
            if (dt >= new DateTime(2018, 3, 1)) return "Phalguna";
            if (dt >= new DateTime(2018, 1, 31)) return "Magha";
            if (dt >= new DateTime(2018, 1, 2)) return "Pausa";
            if (dt >= new DateTime(2017, 12, 3)) return "Margsirsa";
            if (dt >= new DateTime(2017, 11, 4)) return "Kartika";
            if (dt >= new DateTime(2017, 10, 5)) return "Ashwina";
            if (dt >= new DateTime(2017, 9, 6)) return "Bhadrapada";
            if (dt >= new DateTime(2017, 8, 7)) return "Shravana";
            if (dt >= new DateTime(2017, 7, 9)) return "Ashada";
            if (dt >= new DateTime(2017, 6, 9)) return "Jyestha";
            if (dt >= new DateTime(2017, 5, 10)) return "Vaisakha";
            if (dt >= new DateTime(2017, 4, 11)) return "Chaitra";
            if (dt >= new DateTime(2017, 3, 28)) return "Chaitra";
            if (dt >= new DateTime(2017, 2, 12)) return "Phalguna";
            return string.Empty;
        }

        public static string MuhuratDoshaManual(DateTime dt)
        {
            var sb = new StringBuilder();
            if (dt >= new DateTime(2017, 3, 5) && dt <= new DateTime(2017, 3, 12))
                sb.Append("   *Hola-Astaka (mainly applicable for places around rivers Sutlej, Vyasa and Ravi, MC/Page 45)");
            if (dt >= new DateTime(2018, 2, 23) && dt <= new DateTime(2018, 3, 1))
                sb.Append("   *Hola-Astaka (mainly applicable for places around rivers Sutlej, Vyasa and Ravi, MC/Page 45)");
            if (dt >= new DateTime(2017, 9, 6) && dt <= new DateTime(2017, 9, 20))
                sb.Append("   *Shradha-Paksha ");
            if (dt >= new DateTime(2017, 10, 31) && dt <= new DateTime(2017, 11, 4))
                sb.Append("   *Bhishma-Panchaka ");
            if (dt >= new DateTime(2017, 10, 9) && dt <= new DateTime(2017, 11, 9))
                sb.Append("   *Tara-Astha(Guru) ");
            if (dt >= new DateTime(2017, 11, 13) && dt <= new DateTime(2018, 2, 4))
                sb.Append("   *Tara-Astha(Shukar) ");
            if (dt >= new DateTime(2017, 8, 6) && dt <= new DateTime(2017, 8, 10))
                sb.Append("   *Chandra-Grahana ");
            if (dt >= new DateTime(2018, 10, 12) && dt <= new DateTime(2022, 4, 14))
                sb.Append("   *Samvatsar Dosha ");

            if ((dt >= new DateTime(2018, 2, 6) && dt <= new DateTime(2018, 6, 9)) ||
                (dt >= new DateTime(2018, 3, 9) && dt <= new DateTime(2018, 7, 11)) ||
                (dt >= new DateTime(2019, 4, 10) && dt <= new DateTime(2019, 8, 11)) ||
                (dt >= new DateTime(2020, 5, 14) && dt <= new DateTime(2020, 9, 13)) ||
                (dt >= new DateTime(2021, 6, 20) && dt <= new DateTime(2021, 10, 18)))
            {
                sb.Append("   *Guru Vakri Dosha");
            }
            return sb.ToString();
        }

        public static string MuhuratDoshaManualAndAuto(AstroContext ctx, DateTime dt2Check, double sunNrn, int muhTmYogNum, string karanNam)
        {
            var sMuhDosha = new StringBuilder();
            int iRaviAnsh = (int)Math.Floor(FNR(sunNrn, 30.0) + 0.000000002) + 1;
            if (iRaviAnsh > 29) sMuhDosha.Append("Masant  ");
            if (iRaviAnsh < 2) sMuhDosha.Append("Sankranti  ");
            if (karanNam == "VISHTI") sMuhDosha.Append("KARAN  ");
            if (muhTmYogNum == 1 || muhTmYogNum == 6 || muhTmYogNum == 9 ||
                muhTmYogNum == 10 || muhTmYogNum == 13 || muhTmYogNum == 15 ||
                muhTmYogNum == 17 || muhTmYogNum == 19 || muhTmYogNum == 27)
            {
                string y = Choose(muhTmYogNum, "VISKAMBHA", "PREETI", "AYUSMAN", "SAUBHAGYA", "SHOBHANA",
                    "ATIGANDA", "SUKARMA", "DHRITI", "SHOOLA", "GANDA", "VRIDHI", "DHRUVA", "VYAGHATA",
                    "HARSHANA", "VAJRA", "SIDDHI", "VYATIPAT", "VARIYAN", "PARIGHA", "SHIVA", "SIDDHA",
                    "SADHYA", "SHUBHA", "SHUKLA", "BRAHMA", "INDRA", "VAIDHRITI");
                sMuhDosha.Append(y).Append(" Yog   ");
            }
            string auto = sMuhDosha.Length == 0
                ? "No Dosha of Bhadra, Ashubha Yoga, Sankranti or Masant."
                : sMuhDosha.ToString();

            string manual = ctx.Providers?.YearlyMuhurat?.GetManualDoshas(dt2Check);
            if (string.IsNullOrEmpty(manual)) manual = MuhuratDoshaManual(dt2Check);
            return auto + "\r" + (string.IsNullOrEmpty(manual) ? "There is no Dosha out of 21-Maha-Doshas." : manual);
        }

        public static string MuhurtaDataFallback(DateTime dt, string optMuh)
        {
            string sT = string.Empty;
            if (optMuh == "Grih Arambha Muhurata")
            {
                if (dt == new DateTime(2016, 7, 20)) sT = "After 16:04hr";
                else if (dt == new DateTime(2016, 7, 29)) sT = "After 10:40hr";
                else if (dt == new DateTime(2016, 8, 8)) sT = "After 9hr";
                else if (dt == new DateTime(2016, 11, 11)) sT = "After 9:10hr";
                else if (dt == new DateTime(2016, 11, 23)) sT = "Upto 16:30hr";
                else if (dt == new DateTime(2016, 12, 10)) sT = "Upto 8:30hr";
                else if (dt == new DateTime(2017, 1, 18)) sT = "Upto 12:50hr";
                else if (dt == new DateTime(2017, 1, 19)) sT = "Shukar daan";
                else if (dt == new DateTime(2017, 1, 23)) sT = "Upto 13:55hr";
            }
            else if (optMuh == "New Griha Parvesha Muhurata")
            {
                if (dt == new DateTime(2017, 1, 23)) sT = "Upto 13:55hr";
                else if (dt == new DateTime(2017, 2, 6)) sT = "Upto 14hr";
                else if (dt == new DateTime(2017, 2, 13)) sT = "9 to 17hr";
                else if (dt == new DateTime(2017, 2, 15)) sT = "11:30 to 18:45hr";
                else if (dt == new DateTime(2017, 2, 16)) sT = "Upto 13:40hr";
                else if (dt == new DateTime(2017, 2, 18)) sT = "After 19:10hr";
                else if (dt == new DateTime(2017, 2, 23)) sT = "After 22:05hr";
                else if (dt == new DateTime(2017, 3, 1)) sT = "Upto 15:15hr";
            }
            else if (optMuh == "Old Griha Parvesha Muhurata")
            {
                if (dt == new DateTime(2016, 4, 23)) sT = "Upto 10:15hr";
                else if (dt == new DateTime(2016, 4, 29)) sT = "After 9:05hr";
                else if (dt == new DateTime(2016, 5, 2)) sT = "Upto 8:30hr";
                else if (dt == new DateTime(2016, 5, 9)) sT = "Upto 14:50hr";
                else if (dt == new DateTime(2016, 5, 26)) sT = "After 7:20hr";
                else if (dt == new DateTime(2016, 5, 28)) sT = "18:45 to 21:25hr";
                else if (dt == new DateTime(2016, 6, 6)) sT = "Upto 10:30hr";
                else if (dt == new DateTime(2016, 6, 9)) sT = "Upto 7:20";
                else if (dt == new DateTime(2016, 6, 16)) sT = "Upto 23:15hr";
                else if (dt == new DateTime(2016, 6, 18)) sT = "Upto 14hr";
                else if (dt == new DateTime(2016, 7, 20)) sT = "Upto 16:5hr";
                else if (dt == new DateTime(2016, 7, 21)) sT = "After 15:55hr";
                else if (dt == new DateTime(2016, 7, 22)) sT = "Upto 13:55hr";
                else if (dt == new DateTime(2016, 7, 29)) sT = "After 10:45hr";
                else if (dt == new DateTime(2016, 7, 30)) sT = "Upto 10:50hr";
                else if (dt == new DateTime(2016, 8, 8)) sT = "After 9hr";
                else if (dt == new DateTime(2016, 8, 10)) sT = "Upto 10:40hr";
                else if (dt == new DateTime(2016, 8, 12)) sT = "15hr to 20:15hr";
                else if (dt == new DateTime(2016, 10, 19)) sT = "19:30 to 24hr";
                else if (dt == new DateTime(2016, 10, 20)) sT = "Upto 16:40hr";
                else if (dt == new DateTime(2016, 10, 27)) sT = "Upto 19:50hr";
                else if (dt == new DateTime(2016, 10, 31)) sT = "Upto 12hr";
                else if (dt == new DateTime(2016, 11, 2)) sT = "Upto 18hr";
                else if (dt == new DateTime(2016, 11, 9)) sT = "12:45 to 21:50hr";
                else if (dt == new DateTime(2016, 11, 11)) sT = "9:15 to 25hr";
                else if (dt == new DateTime(2016, 11, 16)) sT = "Upto 10:15hr";
                else if (dt == new DateTime(2016, 11, 23)) sT = "Upto 16:30hr";
                else if (dt == new DateTime(2016, 11, 25)) sT = "After 12:05hr";
                else if (dt == new DateTime(2016, 11, 26)) sT = "Upto 15:05hr";
                else if (dt == new DateTime(2016, 12, 5)) sT = "After 10:30hr";
                else if (dt == new DateTime(2016, 12, 10)) sT = "Upto 8:30hr";
                else if (dt == new DateTime(2017, 1, 20)) sT = "Upto 12:35hr";
                else if (dt == new DateTime(2017, 1, 23)) sT = "Upto 13:55hr";
                else if (dt == new DateTime(2017, 1, 30)) sT = "Upto 13:55hr";
                else if (dt == new DateTime(2017, 2, 6)) sT = "Upto 14:55hr";
                else if (dt == new DateTime(2017, 2, 13)) sT = "9hr to 16:50hr";
                else if (dt == new DateTime(2017, 2, 15)) sT = "11:30 to 18:55hr";
                else if (dt == new DateTime(2017, 2, 16)) sT = "Upto 13:40hr";
                else if (dt == new DateTime(2017, 2, 17)) sT = "Upto 9:25hr";
                else if (dt == new DateTime(2017, 2, 23)) sT = "After 23:2hr";
                else if (dt == new DateTime(2017, 3, 1)) sT = "Upto 15:15hr";
                else if (dt == new DateTime(2017, 3, 9)) sT = "9 to 11:25hr";
            }
            else if (optMuh == "Shop Muhurata")
            {
                if (dt == new DateTime(2016, 7, 20)) sT = "Upto 16:05hr";
                else if (dt == new DateTime(2016, 7, 24)) sT = "After 13:40hr";
                else if (dt == new DateTime(2016, 7, 25)) sT = "12:30 to 19:45hr";
                else if (dt == new DateTime(2016, 7, 27)) sT = "Upto 6:40hr";
                else if (dt == new DateTime(2016, 8, 22)) sT = "Upto 17hr";
                else if (dt == new DateTime(2016, 8, 25)) sT = "12:05 to 20:10hr";
                else if (dt == new DateTime(2016, 8, 29)) sT = "After 9:05hr";
                else if (dt == new DateTime(2016, 9, 2)) sT = "After 12:25hr";
                else if (dt == new DateTime(2016, 9, 4)) sT = "Upto 16:55hr";
                else if (dt == new DateTime(2016, 10, 20)) sT = "After 16:37hr";
                else if (dt == new DateTime(2016, 10, 23)) sT = "Upto 12:30hr";
                else if (dt == new DateTime(2016, 11, 2)) sT = "Upto 18hr";
                else if (dt == new DateTime(2016, 11, 11)) sT = "9:15 to 16:10hr";
                else if (dt == new DateTime(2016, 11, 23)) sT = "Upto 16:30hr";
                else if (dt == new DateTime(2016, 11, 27)) sT = "Upto 15hr";
                else if (dt == new DateTime(2016, 12, 4)) sT = "Upto 9:05hr";
                else if (dt == new DateTime(2016, 12, 10)) sT = "Upto 8:30hr";
                else if (dt == new DateTime(2017, 1, 18)) sT = "Upto 12:50hr";
                else if (dt == new DateTime(2017, 2, 6)) sT = "Upto 14:55hr";
                else if (dt == new DateTime(2017, 2, 13)) sT = "9 to 16:50hr";
                else if (dt == new DateTime(2017, 2, 15)) sT = "Upto 11:30hr";
                else if (dt == new DateTime(2017, 2, 16)) sT = "Upto 13:40hr";
                else if (dt == new DateTime(2017, 3, 2)) sT = "After 14:45hr";
            }
            return sT.Length > 0 ? sT + " hrs (Special Muhurta, in IST)" : string.Empty;
        }

        public static string RunDayRule(AstroContext ctx, string kind, DateTime day, string placeLine, bool useSunrise, double clockPacked = 8.0)
        {
            if (ctx == null) throw new ArgumentNullException(nameof(ctx));
            if (!string.IsNullOrWhiteSpace(placeLine)) ctx.InitializePlaceFromLine(placeLine);
            ctx.iLM = 7; ctx.iSp = 15; ctx.iLnl = 64;
            ctx.Tx = string.Empty;
            double dMuhurtaTime = useSunrise ? FNDG(ctx, 8.0) : FNDG(ctx, clockPacked);
            double dJdfStart = DT2JD(day.Date);
            double dJdf2Check = dJdfStart + (dMuhurtaTime - 5.5) / 24.0;
            ctx.dtBirth = day.Date;

            SunRiseSetTimeZST(ctx, dJdf2Check, ctx.dLatt, ctx.dLong, ctx.dTimeZone, ctx.sSummerTime);
            double sr = ctx.dSunRiseTime;
            double ss = ctx.dSunSetTime;
            PlanetsLongLattDeclRet(ctx, ctx.dJDFsr);
            double xJd = useSunrise ? ctx.dJDFsr : dJdf2Check;
            double beginTime = useSunrise ? sr : dMuhurtaTime;
            FnPanchang(ctx, xJd, beginTime, ctx.dLong, ctx.dLatt, ctx.dTimeZone, ctx.sSummerTime);

            int vaar = (int)VbVal(ctx.sData[19]);
            if (vaar == 0) vaar = 7;
            if (vaar < 1 || vaar > 7) vaar = VaarAnkHindu(ctx, ctx.dJDFsr, sr, ctx.dLong, ctx.dLatt, ctx.dTimeZone, ctx.sSummerTime);
            if (vaar == 0) vaar = 7;
            string sVaar = Choose(vaar, "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday");
            int titNum = (int)VbVal(ctx.sData[1]);
            string titNam = ctx.sData[0];
            string krnNam = ctx.sData[4];
            int yogNum = (int)VbVal(ctx.sData[9]);
            int nakNum = (int)VbVal(ctx.sData[13]);
            string nakNam = ctx.sData[12];
            double titEnd = VbVal(ctx.sData[3]) / 2.5 + sr;
            double nakEnd = VbVal(ctx.sData[15]) / 2.5 + sr;

            void PrintDosha()
            {
                double e = titEnd < nakEnd ? titEnd : nakEnd;
                ctx.tt(StrDup(ctx.iLnl, '-'));
                ctx.tt(day.ToString("dd-MMM-yy", CultureInfo.InvariantCulture) + ":" + sVaar + ", " + GenAndPrintFunctions.Kla(ctx, FNDM(ctx, beginTime)) + "Hr. to " + GenAndPrintFunctions.Kla(ctx, FNDM(ctx, e)) + "Hr.(" + titNam + ", " + nakNam + ")");
                ctx.tt("DOSHA PREVAILING IN THIS MUHURAT:");
                ctx.tt(MuhuratDoshaManualAndAuto(ctx, day, ctx.dPlt[2], yogNum, krnNam));
            }

            switch (kind.ToUpperInvariant())
            {
                case "ABHIJIT":
                    ctx.tt("ABHIJIT MUHURATA FOR " + day.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture));
                    if (vaar == 4) ctx.tt("ABHIJIT MUHURATA IS INAUSPICIOUS TODAY BEING WEDNESDAY.");
                    else
                    {
                        double mid = (ss - sr) / 2.0 + sr;
                        double part = mid / 15.0;
                        ctx.tt(Qr(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, mid - part / 2.0)), ctx.iLM) + " hours to " + Qr(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, mid + part / 2.0)), ctx.iLM) + " hours");
                    }
                    ctx.tt(MuhuratDoshaManualAndAuto(ctx, day, ctx.dPlt[2], yogNum, krnNam));
                    break;
                case "CHATUR":
                    var names = ChaturGhatika.DayNames(vaar);
                    for (int i = 1; i <= 8; i++)
                    {
                        double pStart = ChaturGhatika.PartStart(sr, ss, i);
                        double pEnd = ChaturGhatika.PartStart(sr, ss, i + 1);
                        ctx.tt(Ql(i + ". ", 4) + Ql(names[i - 1], 7) + " : " + Qr(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, pStart)), ctx.iLM) + " to " + Qr(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, pEnd)), ctx.iLM) + " " + ChaturGhatika.Effect(names[i - 1]));
                    }
                    break;
                case "PUSYA":
                    if (nakNum == 8)
                    {
                        int saurM = VbCInt(FNTGR(ctx.dPlt[2])) + 1;
                        if (vaar == 6) ctx.tt(day.ToString("dd-MMM-yy", CultureInfo.InvariantCulture) + ": PUSYA MUHURTA IS INAUSPICIOUS, BEING FRIDAY");
                        else if (vaar == 5 && titNum == 9) ctx.tt(day.ToString("dd-MMM-yy", CultureInfo.InvariantCulture) + ": PUSYA MUHURTA IS INAUSPICIOUS BEING THURSDAY & NAVAMI TITHI");
                        else if (saurM == 2 || saurM == 8) ctx.tt("PUSYA MUHURTA IS INAUSPICIOUS IN THIS SAUR-MASA (Solar Month)");
                        else PrintDosha();
                    }
                    break;
                case "ALL_PURPOSE":
                    bool ssY = (vaar == 1 && (nakNum == 13 || nakNum == 19 || nakNum == 8 || nakNum == 1 || nakNum == 12 || nakNum == 21 || nakNum == 26)) ||
                               (vaar == 2 && (nakNum == 22 || nakNum == 4 || nakNum == 5 || nakNum == 8 || nakNum == 17)) ||
                               (vaar == 3 && (nakNum == 1 || nakNum == 26 || nakNum == 3 || nakNum == 9)) ||
                               (vaar == 4 && (nakNum == 4 || nakNum == 17 || nakNum == 13 || nakNum == 3 || nakNum == 5)) ||
                               (vaar == 5 && (nakNum == 27 || nakNum == 17 || nakNum == 1 || nakNum == 7 || nakNum == 8)) ||
                               (vaar == 6 && (nakNum == 27 || nakNum == 17 || nakNum == 1 || nakNum == 7 || nakNum == 22)) ||
                               (vaar == 7 && (nakNum == 22 || nakNum == 4 || nakNum == 15));
                    if (ssY)
                        ctx.tt(day.ToString("dd-MMM-yy", CultureInfo.InvariantCulture) + " " + sVaar + "  " + GenAndPrintFunctions.Kla(ctx, FNDM(ctx, beginTime)) + "Hr. to " + GenAndPrintFunctions.Kla(ctx, FNDM(ctx, nakEnd)) + " (Sarvarth Sidhi Yoga)");
                    int sunNak = VbCInt(FNTGR(FNR(ctx.dPlt[2] * 3.0 / 40.0, 27.0))) + 1;
                    int raviDiff = iFNR(nakNum - sunNak, 27) + 1;
                    if (raviDiff == 4 || raviDiff == 6 || raviDiff == 9 || raviDiff == 10 || raviDiff == 13 || raviDiff == 20)
                        ctx.tt(day.ToString("dd-MMM-yy", CultureInfo.InvariantCulture) + " " + sVaar + "  " + GenAndPrintFunctions.Kla(ctx, FNDM(ctx, beginTime)) + "Hr.(before sunrise too) to " + GenAndPrintFunctions.Kla(ctx, FNDM(ctx, nakEnd)) + " (Ravi Yoga)");
                    if (ctx.Tx.Length > 0) ctx.tt(MuhuratDoshaManualAndAuto(ctx, day, ctx.dPlt[2], yogNum, krnNam));
                    break;
                case "GRIH_ARAMBH":
                {
                    string sp = ctx.Providers?.YearlyMuhurat?.GetSpecialMuhurta(day, "Grih Arambh Muhurata") ?? MuhurtaDataFallback(day, "Grih Arambh Muhurata");
                    if (!string.IsNullOrEmpty(sp)) { ctx.tt(day.ToString("dd-MMM-yy", CultureInfo.InvariantCulture) + ":" + sVaar + ", " + sp); break; }
                    if ((titNum == 2 || titNum == 3 || titNum == 5 || titNum == 6 || titNum == 7 || titNum == 10 || titNum == 11 || titNum == 12 || titNum == 13 || titNum == 15 || titNum == 16) &&
                        (vaar == 2 || vaar == 4 || vaar == 5 || vaar == 6 || vaar == 7) &&
                        (nakNum == 4 || nakNum == 5 || nakNum == 13 || nakNum == 14 || nakNum == 15 || nakNum == 17 || nakNum == 12 || nakNum == 21 || nakNum == 23 || nakNum == 24 || nakNum == 26 || nakNum == 27))
                        PrintDosha();
                    break;
                }
                case "NEW_PARVESH":
                {
                    string sp = ctx.Providers?.YearlyMuhurat?.GetSpecialMuhurta(day, "New Griha Parvesha Muhurata") ?? MuhurtaDataFallback(day, "New Griha Parvesha Muhurata");
                    if (!string.IsNullOrEmpty(sp)) { ctx.tt(day.ToString("dd-MMM-yy", CultureInfo.InvariantCulture) + ":" + sVaar + ", " + sp); break; }
                    if (!(titNum == 4 || titNum == 9 || titNum == 14 || titNum == 19 || titNum == 24 || titNum == 29 || titNum == 30) &&
                        (vaar == 2 || vaar == 5 || vaar == 7) &&
                        (nakNum == 4 || nakNum == 5 || nakNum == 12 || nakNum == 14 || nakNum == 17 || nakNum == 23 || nakNum == 26 || nakNum == 27))
                        PrintDosha();
                    break;
                }
                case "OLD_PARVESH":
                {
                    string sp = ctx.Providers?.YearlyMuhurat?.GetSpecialMuhurta(day, "Old Griha Parvesha Muhurata") ?? MuhurtaDataFallback(day, "Old Griha Parvesha Muhurata");
                    if (!string.IsNullOrEmpty(sp)) { ctx.tt(day.ToString("dd-MMM-yy", CultureInfo.InvariantCulture) + ":" + sVaar + ", " + sp); break; }
                    if (!(titNum == 4 || titNum == 9 || titNum == 14 || titNum == 19 || titNum == 24 || titNum == 29 || titNum == 30) &&
                        (((vaar == 2 || vaar == 5 || vaar == 7) && (nakNum == 4 || nakNum == 5 || nakNum == 12 || nakNum == 14 || nakNum == 17 || nakNum == 23 || nakNum == 26 || nakNum == 27)) ||
                         nakNum == 8 || nakNum == 15 || nakNum == 23 || nakNum == 24))
                        PrintDosha();
                    break;
                }
                case "SHOP":
                {
                    string sp = ctx.Providers?.YearlyMuhurat?.GetSpecialMuhurta(day, "Shop Muhurata") ?? MuhurtaDataFallback(day, "Shop Muhurata");
                    if (!string.IsNullOrEmpty(sp)) { ctx.tt(day.ToString("dd-MMM-yy", CultureInfo.InvariantCulture) + ":" + sVaar + ", " + sp); break; }
                    if (!(titNum == 4 || titNum == 9 || titNum == 14 || titNum == 19 || titNum == 24 || titNum == 29 || titNum == 30) &&
                        (vaar == 1 || vaar == 2 || vaar == 4 || vaar == 5 || vaar == 6 || vaar == 7) &&
                        (nakNum == 1 || nakNum == 4 || nakNum == 8 || nakNum == 12 || nakNum == 13 || nakNum == 14 || nakNum == 21 || nakNum == 26 || nakNum == 27))
                        PrintDosha();
                    break;
                }
            }
            return ctx.Tx ?? string.Empty;
        }

        public static void Marriage_Muhuratas(AstroContext ctx, int iRasiNum_M, int iRasiNum_F, int boyMoonRashi = -1, int girlMoonRashi = -1, bool rsiWise = false, bool noRashiFilter = false)
        {
            if (!rsiWise) { iRasiNum_M = 13; iRasiNum_F = 13; }
            ctx.tt(string.Empty);
            ctx.tt(StrDup(76, '='));
            ctx.tt("ALL THE MARRIAGE MUHURATS FOR PLACE: " + (ctx.sBirthPlace ?? string.Empty).ToUpperInvariant());
            if (rsiWise)
            {
                ctx.tt("(Considering Janam Rashi of Boy and Girl)");
                ctx.tt(" Janam Rashi of the Boy  : " + RsiNum2RsiName(iRasiNum_M));
                ctx.tt(" Janam Rashi of the Girl : " + RsiNum2RsiName(iRasiNum_F));
            }
            else
            {
                ctx.tt("(Observing all essential Muhurta-Precautions but without Considering Janam Rashi of the Boy and the Girl)");
            }

            var vivah = ctx.Providers?.VivahMuhurta;
            var rowM = vivah?.GetMuhurtaDatesById(iRasiNum_M);
            var rowF = vivah?.GetMuhurtaDatesById(iRasiNum_F + 12);
            var sb = new StringBuilder();

            if (rowM?.Dates != null && rowF?.Dates != null)
            {
                DateTime cutoff = ctx.Today.AddDays(15);
                int n = Math.Min(rowM.Dates.Count, rowF.Dates.Count);
                for (int i = 0; i < n; i++)
                {
                    if (!rowF.Dates[i].HasValue) continue;
                    DateTime dtH = rowF.Dates[i].Value.Date;
                    if (!rowM.Dates[i].HasValue && !noRashiFilter) continue;
                    if (dtH < cutoff) continue;

                    var puja = vivah.GetPujaByDate(dtH);
                    if (puja == null) continue;

                    double jdf = DT2JDF(ctx, dtH, 10.0, ctx.dTimeZone, ctx.sCountry, ctx.sSummerTime);
                    int vaar = (int)Math.Floor(jdf) % 7 + 1;
                    string sVaar = Choose(vaar, "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat");
                    var line = new StringBuilder("\r" + dtH.ToString("dd-MMM-yy", CultureInfo.InvariantCulture) + " " + sVaar + ":");

                    string shudhi = SUR_GUR_Shudhi(ctx, dtH, jdf, 2, boyMoonRashi, girlMoonRashi);
                    if (puja.Slots != null)
                    {
                        foreach (var slot in puja.Slots)
                        {
                            if (slot.LagnaNo == 13)
                            {
                                line.Append(' ').Append(Godhuli_LagnaTimeZST(ctx, dtH, ctx.dLong, ctx.dLatt, ctx.dTimeZone, ctx.sSummerTime)).Append(',');
                            }
                            else
                            {
                                int degStart = slot.LagnaNo * 30 - 30;
                                int degEnd = degStart + 30;
                                if (degEnd > 360) degEnd = 30;
                                double dJD = DT2JD(dtH);
                                double beg = Lagnodya_Kaal_ZST(ctx, dJD, ctx.dLong, ctx.dLatt, degStart, ctx.dTimeZone, ctx.sSummerTime);
                                double end = Lagnodya_Kaal_ZST(ctx, dJD, ctx.dLong, ctx.dLatt, degEnd, ctx.dTimeZone, ctx.sSummerTime);
                                line.Append(' ').Append(RsiNum2RsiName(slot.LagnaNo))
                                    .Append(" {").Append(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, beg)).Trim()).Append(" to ").Append(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, end)).Trim()).Append("hr} ");
                                if (!string.IsNullOrWhiteSpace(slot.Remark)) line.Append(' ').Append(slot.Remark).Append('.');
                                else line = new StringBuilder(line.ToString().TrimEnd() + ".");
                            }
                        }
                    }
                    sb.Append("\r\n").Append(line);
                    if (rsiWise && !string.IsNullOrEmpty(shudhi)) sb.Append(' ').Append(shudhi);
                }
            }

            if (sb.Length == 0)
            {
                sb.Append("\r\n\r\n     ----------There is no valid Marriage Muhurat available in  for the given date/time of the Boy & the Girl     ----------\r\n");
            }
            ctx.Tx += "\r" + sb;
        }

        public static string SUR_GUR_Shudhi(AstroContext ctx, DateTime dt2Check, double julianDay, int sunSlot, int boyRashi = -1, int girlRashi = -1)
        {
            PlanetsLongLattDeclRet(ctx, julianDay);
            int iSaahaSurajRasi = VbCInt(FNTGR(ctx.dPlt[sunSlot] / 30.0)) + 1;
            int diff = iFNR(iSaahaSurajRasi - Math.Max(0, boyRashi), 12) + 1;
            string sSurPuja = (diff == 4 || diff == 8 || diff == 12 || diff == 1 || diff == 7 || diff == 2 || diff == 5 || diff == 9)
                ? "Surya Pooja" : string.Empty;

            int guruRasi = 0;
            if (dt2Check > new DateTime(2021, 4, 5)) guruRasi = 0;
            else if (dt2Check >= new DateTime(2020, 11, 20)) guruRasi = 10;
            else if (dt2Check >= new DateTime(2020, 7, 1)) guruRasi = 9;
            else if (dt2Check >= new DateTime(2020, 3, 29)) guruRasi = 10;
            else if (dt2Check >= new DateTime(2019, 11, 4)) guruRasi = 9;
            else if (dt2Check >= new DateTime(2019, 4, 25)) guruRasi = 8;
            else if (dt2Check >= new DateTime(2019, 3, 27)) guruRasi = 9;
            else if (dt2Check >= new DateTime(2018, 10, 11)) guruRasi = 8;
            else if (dt2Check >= new DateTime(2017, 9, 12)) guruRasi = 7;
            else if (dt2Check >= new DateTime(2016, 8, 11)) guruRasi = 6;

            string sGurPuja = string.Empty;
            if (guruRasi == 0) sGurPuja = "Not checked";
            else
            {
                diff = iFNR(guruRasi - Math.Max(0, girlRashi), 12) + 1;
                if (diff == 4 || diff == 8 || diff == 12) sGurPuja = "Guru Pooja (very inauspicous)";
                else if (diff == 1 || diff == 3 || diff == 6 || diff == 10) sGurPuja = "Guru Pooja";
            }
            return (sSurPuja + "  " + sGurPuja).Trim();
        }

        public static double LgnRiseTime(AstroContext ctx, DateTime dt2Check, double longi, double latti, double lgnDeg, double tz)
        {
            double mnJd = MyJD(dt2Check.Year, dt2Check.Month, dt2Check.Day, 18, 30, 0) - 1;
            return LgnIshtKala(ctx, mnJd, longi, latti, lgnDeg, tz);
        }

        public static double MyJD(int yr, int mon, int day, int hr, int mt, double sec)
            => 36525.5 + Day2000(yr, mon, day, hr, mt, sec);

        public static double LgnIshtKala(AstroContext ctx, double xjd, double longi, double latit, double lagDeg, double tz)
        {
            double dY = lagDeg + Ayanansh(ctx, xjd - 36525.5);
            double d_AY = DegArctan(0.9174 * DegTan(dY)) + dY - DegArctan(DegTan(dY));
            double d_BY = DegArcsin(ctx, DegTan(latit) * DegSin(d_AY) * 0.4338);
            double d_OA = d_AY - d_BY - 90.0;
            double st1 = 16.6981583332 + 15.0 * ((xjd - Math.Floor(xjd)) * 24.0 + tz) + longi + xjd * 0.985647335386 + xjd * xjd / 3446481700000.0;
            double sT = FNR(st1, 360.0);
            return FNR(d_OA - sT, 360.0) / 15.0 / 1.0027379;
        }

        public static double Day2000(int year, int month, int day, int hour, int min, double sec)
        {
            if (month <= 2) { month += 12; year -= 1; }
            int b = VbCInt(FNTGR(Math.Truncate(year / 400.0) - Math.Truncate(year / 100.0) + Math.Truncate(year / 4.0)));
            double a = 365.0 * year - 730548.5;
            return a + b + Math.Truncate(30.6001 * (month + 1)) + day + (hour + min / 60.0 + sec / 3600.0) / 24.0;
        }

        public static double Ayanansh(AstroContext ctx, double x)
        {
            double dJDFx = x + 36525.5;
            double dRahMean = FNR(259.2097527 - 1934.138634 * dJDFx / 36525.0, 360.0) + 7.48 / 3600.0 * Math.Pow(dJDFx / 36525.0, 2);
            return 22.462056 + dJDFx / 26163.259 - 17.23 / 3600.0 * FNSN(dRahMean) + 0.21 / 3600.0 * FNSN(2.0 * dRahMean) - 3.142 / 3600.0;
        }

        public static string TodayzKaalShudhiMain(AstroContext ctx, DateTime muhurtaDate, string placeLine, string optionMain, string optionSub = "")
        {
            if (ctx == null) throw new ArgumentNullException(nameof(ctx));
            if (!string.IsNullOrWhiteSpace(placeLine)) ctx.InitializePlaceFromLine(placeLine);
            ctx.iSp = 7; ctx.iLM = 15; ctx.iLnl = 64; ctx.Tx = string.Empty;
            if (!string.Equals(ctx.sCountry, "INDIA", StringComparison.OrdinalIgnoreCase))
            {
                ctx.Tx = "Not valid for Places outside India, Calculate manually";
                return ctx.Tx;
            }

            ctx.dtBirth = muhurtaDate.Date;
            double jdf = DT2JDF(ctx, muhurtaDate.Date, 10.0, ctx.dTimeZone, ctx.sCountry, ctx.sSummerTime);
            SunRiseSetTimeZST(ctx, jdf + 1.0, ctx.dLatt, ctx.dLong, ctx.dTimeZone, ctx.sSummerTime);
            double srNext = ctx.dSunRiseTime;
            SunRiseSetTimeZST(ctx, jdf, ctx.dLatt, ctx.dLong, ctx.dTimeZone, ctx.sSummerTime);
            double sr = ctx.dSunRiseTime;
            double ss = ctx.dSunSetTime;
            double dinmaan = ss - sr;
            double ratrimaan = 24.0 - dinmaan;
            double day8 = dinmaan / 8.0;
            double ngt8 = ratrimaan / 8.0;

            FnPanchang(ctx, ctx.dJDFsr, 10.0, ctx.dLong, ctx.dLatt, ctx.dTimeZone, ctx.sSummerTime);
            int vaar = (int)VbVal(ctx.sData[19]);
            if (vaar < 1 || vaar > 7) vaar = (int)Math.Floor(ctx.dJDFsr) % 7 + 1;
            string sVaar = Choose(vaar, "Ravi", "Som", "Mangal", "Budh", "Guru", "Shukar", "Shani") + "vaar";

            ctx.tt("HINDU DRIK PANCHANG FOR " + muhurtaDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + " FOR " + ctx.sBirthPlace + " (" + ctx.sCountry + ")");
            ctx.tt(string.Empty);
            ctx.tt(Ql("Shaka    Samvat", ctx.iLM) + ctx.sData[38]);
            ctx.tt(Ql("Saur Vikram \" ", ctx.iLM) + ctx.sData[37]);
            ctx.tt(Ql("Saur Maas", ctx.iLM) + ctx.sData[31]);
            ctx.tt(Ql("Pakash", ctx.iLM) + ctx.sData[24]);
            ctx.tt(Ql("Drik Ayan", ctx.iLM) + ctx.sData[33]);
            ctx.tt(Ql("Drik Gola", ctx.iLM) + ctx.sData[32]);
            ctx.tt(Ql("Drik Ritu", ctx.iLM) + ctx.sData[34]);
            ctx.tt(Ql("Tithi", ctx.iLM) + ctx.sData[0]);
            ctx.tt(Ql("Hindu Vaar", ctx.iLM) + sVaar);
            ctx.tt(Ql("Hindu rise/set: ", ctx.iLM) + "Sun Rise: " + GenAndPrintFunctions.Kla(ctx, FNDM(ctx, sr)).Trim() + " Hr., Sun Set: " + GenAndPrintFunctions.Kla(ctx, FNDM(ctx, ss)).Trim() + " Hr.");
            ctx.tt(Ql("Nakshatar", ctx.iLM) + ctx.sData[12]);
            ctx.tt(Ql("Yoga", ctx.iLM) + ctx.sData[8]);
            ctx.tt(Ql("Karan", ctx.iLM) + ctx.sData[4]);

            // Core clock divisions from Vara_Vibhajan & Suksam5Ang
            if (optionMain == "Vara_Vibhajan" || optionMain == "Max_Report")
            {
                ctx.tt(StrDup(ctx.iLnl, '-'));
                ctx.tt("CHATUR-GHATIKA MUHURATA OF DATED " + muhurtaDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture));
                var dNames = ChaturGhatika.DayNames(vaar);
                for (int i = 1; i <= 8; i++)
                {
                    double p0 = ChaturGhatika.PartStart(sr, ss, i);
                    double p1 = ChaturGhatika.PartStart(sr, ss, i + 1);
                    ctx.tt(Ql(i + ". ", 3) + Ql(dNames[i - 1], ctx.iLM) + " : " + Qr(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, p0)), ctx.iSp) + " to " + Qr(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, p1)), ctx.iSp));
                }
                ctx.tt(StrDup(ctx.iLnl, '-'));
                ctx.tt("MORNING OR EVENING SANDHYA");
                ctx.tt("PRATAH-SANDHYA : " + Qr(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, sr - ratrimaan / 10.0)), ctx.iSp) + " to " + Qr(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, sr)), ctx.iSp));
                ctx.tt("SAYAM -SANDHYA : " + Qr(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, ss)), ctx.iSp) + " to " + Qr(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, ss + ratrimaan / 10.0)), ctx.iSp));
                ctx.tt(StrDup(ctx.iLnl, '-'));
                ctx.tt("EIGHT PRAHRAS OF AHORATRA");
                double prev = sr;
                for (int z = 1; z <= 8; z++)
                {
                    double cur = z <= 4 ? sr + (dinmaan / 4.0) * z : ss + (ratrimaan / 4.0) * (z - 4);
                    if (cur >= 24.0) cur -= 24.0;
                    ctx.tt(Ql("Prahara No." + z, ctx.iLM) + " : " + Qr(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, prev)), ctx.iSp) + " to " + Qr(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, cur)), ctx.iSp));
                    prev = cur;
                }
                ctx.tt(StrDup(ctx.iLnl, '-'));
                ctx.tt("RAHU KALA");
                int rkSeg = int.Parse(Choose(vaar, "8", "2", "7", "5", "6", "4", "3"), CultureInfo.InvariantCulture);
                ctx.tt(Ql("Rahu-Kala", ctx.iLM) + " : " + Qr(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, sr + day8 * (rkSeg - 1))) + " to " + GenAndPrintFunctions.Kla(ctx, FNDM(ctx, sr + day8 * rkSeg)), ctx.iSp + 10));
                _ = ngt8;
            }

            if (optionMain == "Suksam5Ang" || optionMain == "Max_Report")
            {
                ctx.tt(StrDup(ctx.iLnl, '-'));
                ctx.tt("MINUTE PANCHANGA (SOOKSAMA PANCHANGA)");
                ctx.tt("SOOKSAMA VARA:");
                double dZ = sr;
                int iX = vaar - 5;
                double span24 = (24.0 + srNext - sr) / 24.0;
                for (int z = 1; z <= 24; z++)
                {
                    iX = iFNR(iX + 5, 7); if (iX == 0) iX = 7;
                    string sVar = Choose(iX, "SURYA", "CHANDRA", "MANGLA", "BUDHA", "GURU", "SHUKRA", "SHANI");
                    double dY = sr + span24 * z;
                    if (dY > 24.0) dY -= 24.0;
                    ctx.tt(Ql(z + " " + sVar, ctx.iLM) + " : " + Qr(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, dZ)), ctx.iSp) + " to " + Qr(GenAndPrintFunctions.Kla(ctx, FNDM(ctx, dY)), ctx.iSp));
                    dZ = dY;
                }
            }

            if (optionMain != "Vara_Vibhajan" && optionMain != "Suksam5Ang" && optionMain != "Max_Report")
            {
                ctx.tt(StrDup(ctx.iLnl, '-'));
                ctx.tt(optionMain.ToUpperInvariant() + (string.IsNullOrEmpty(optionSub) ? "" : " : " + optionSub));
                ctx.tt(MuhuratDoshaManualAndAuto(ctx, muhurtaDate, ctx.dPlt[2], (int)VbVal(ctx.sData[9]), ctx.sData[4]));
            }

            return ctx.Tx;
        }

        private static double DegArctan(double x) => 57.2957795130823 * Math.Atan(x);
        private static double DegTan(double x) => Math.Tan(1.74532925199433E-02 * x);
        private static double DegArcsin(AstroContext ctx, double x) => 57.2957795130823 * FNASN(x);
        private static double DegSin(double x) => Math.Sin(1.74532925199433E-02 * x);
    }
}
