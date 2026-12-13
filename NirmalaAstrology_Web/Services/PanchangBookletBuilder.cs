using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using Newtonsoft.Json.Linq;
using NirmalaAstrology_Web.Models;
using PanchangCore;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// C# port of App_Data/PanchangKit (build.py + engine.py).
    /// Builds the 9 booklet sheets in-process. Shared hosting cannot run python.exe.
    /// Positions use the site JPL ephemeris and mean Lahiri ayanamsha. Rahu is the mean node.
    /// </summary>
    public static class PanchangBookletBuilder
    {
        public const string EngineLabel = "JPL DE421, Lahiri (Chitrapaksha), mean Rahu";

        public static PanchangBooklet Build(DateTime from, DateTime to, PlaceModel place, int? samvat)
        {
            if (!PanchangCoreHost.IsAvailable)
                throw new InvalidOperationException("Panchang ephemeris is not available on the server.");
            var eng = new Engine(PanchangCoreHost.Ephemeris, PanchangCoreHost.Daily, place);
            return eng.Build(from.Date, to.Date, samvat ?? (from.Year + 57));
        }

        public static byte[] ToXlsx(PanchangBooklet book)
        {
            return Xlsx.Write(book);
        }

        public static JObject ToJson(PanchangBooklet book)
        {
            var sheets = new JArray();
            for (int i = 0; i < book.Sheets.Count; i++)
            {
                Sheet s = book.Sheets[i];
                var rows = new JArray();
                for (int r = 0; r < s.Rows.Count; r++)
                {
                    Row row = s.Rows[r];
                    var cells = new JArray();
                    for (int c = 0; c < row.Cells.Count; c++)
                        cells.Add(CellJson(row.Cells[c]));
                    rows.Add(new JObject
                    {
                        ["cells"] = cells,
                        ["fill"] = row.Fill == null ? JValue.CreateNull() : new JValue(row.Fill),
                        ["merge"] = row.Merge
                    });
                }
                var headers = new JArray();
                for (int h = 0; h < s.Headers.Length; h++) headers.Add(s.Headers[h]);
                sheets.Add(new JObject
                {
                    ["id"] = s.Title,
                    ["title"] = string.IsNullOrEmpty(s.TitleText) ? s.Title : s.TitleText,
                    ["headers"] = headers,
                    ["rows"] = rows
                });
            }
            return new JObject
            {
                ["success"] = true,
                ["engine"] = EngineLabel,
                ["place"] = new JObject
                {
                    ["name"] = book.PlaceName,
                    ["lat"] = Math.Round(book.Latitude, 4),
                    ["lon"] = Math.Round(book.Longitude, 4)
                },
                ["samvat"] = book.Samvat,
                ["from"] = book.From.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["to"] = book.To.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["sheets"] = sheets
            };
        }

        private static JToken CellJson(object v)
        {
            if (v == null) return "";
            When w = v as When;
            if (w != null)
            {
                if (w.DateOnly) return w.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                return w.Value.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            }
            if (v is double) return Math.Round((double)v, 4);
            if (v is int || v is bool || v is string) return JToken.FromObject(v);
            return v.ToString();
        }

        public sealed class PanchangBooklet
        {
            public string PlaceName;
            public double Latitude;
            public double Longitude;
            public int Samvat;
            public DateTime From;
            public DateTime To;
            public List<Sheet> Sheets = new List<Sheet>();
        }

        public sealed class Sheet
        {
            public string Title;
            public string TitleText;
            public string[] Headers;
            public int[] Widths;
            public int HeaderHeight;
            public List<Row> Rows = new List<Row>();
        }

        public sealed class Row
        {
            public List<object> Cells = new List<object>();
            public string Fill;
            public bool Merge;
        }

        private sealed class When
        {
            public DateTime Value;
            public bool DateOnly;
        }

        private enum GrahaId { Sun, Moon, Mars, Mercury, Jupiter, Venus, Saturn, Rahu, Ketu }

        private sealed class Seg
        {
            public int Idx;
            public double Start;
            public double End;
        }

        private sealed class Segs
        {
            public List<Seg> List = new List<Seg>();
            private List<double> _ends = new List<double>();

            public void Add(Seg s)
            {
                List.Add(s);
                _ends.Add(s.End);
            }

            public Seg At(double jd)
            {
                if (List.Count == 0) return null;
                int lo = 0, hi = _ends.Count;
                while (lo < hi)
                {
                    int mid = (lo + hi) / 2;
                    if (_ends[mid] <= jd) lo = mid + 1;
                    else hi = mid;
                }
                if (lo >= List.Count) lo = List.Count - 1;
                return List[lo];
            }

            public Seg After(Seg seg)
            {
                int k = List.IndexOf(seg);
                if (k < 0 || k + 1 >= List.Count) return null;
                return List[k + 1];
            }
        }

        private sealed class LMonth
        {
            public double Start;
            public double End;
            public int Idx;
            public bool Adhika;
            public double Fm;
        }

        private sealed class DayInfo
        {
            public DateTime Date;
            public double Rise;
            public double Set;
            public double NextRise;
            public double Noon;
            public double Apar0;
            public double Apar1;
            public double Prad0;
            public double Prad1;
        }

        private sealed class Engine
        {
            private const double TzDefault = 5.5;
            private readonly Ephemeris _eph;
            private readonly PanchangCalculator _daily;
            private readonly PanchangOptions _opt;
            private readonly double _lat;
            private readonly double _lon;
            private readonly double _tz;
            private readonly string _name;
            private readonly Dictionary<DateTime, DayInfo> _days = new Dictionary<DateTime, DayInfo>();
            private readonly Dictionary<DateTime, List<string>> _notes = new Dictionary<DateTime, List<string>>();

            private static readonly string[] Months = { "चैत्र", "वैशाख", "ज्येष्ठ", "आषाढ़", "श्रावण", "भाद्रपद", "आश्विन", "कार्तिक", "मार्गशीर्ष", "पौष", "माघ", "फाल्गुन" };
            private static readonly string[] MonEn = { "", "जन.", "फर.", "मार्च", "अप्रै.", "मई", "जून", "जुला.", "अग.", "सित.", "अक्टू.", "नव.", "दिस." };
            private static readonly string[] Mn = { "", "जनवरी", "फरवरी", "मार्च", "अप्रैल", "मई", "जून", "जुलाई", "अगस्त", "सितंबर", "अक्टूबर", "नवंबर", "दिसंबर" };
            private static readonly string[] Wd1 = { "सो", "मं", "बु", "गु", "शु", "श", "र" };
            private static readonly string[] Week = { "सोम", "मंगल", "बुध", "गुरु", "शुक्र", "शनि", "रवि" };
            private static readonly string[] Tithi = { "प्रतिपदा", "द्वितीया", "तृतीया", "चतुर्थी", "पंचमी", "षष्ठी", "सप्तमी", "अष्टमी", "नवमी", "दशमी", "एकादशी", "द्वादशी", "त्रयोदशी", "चतुर्दशी", "पूर्णिमा" };
            private static readonly string[] Nak = { "अश्विनी", "भरणी", "कृत्तिका", "रोहिणी", "मृगशिरा", "आर्द्रा", "पुनर्वसु", "पुष्य", "आश्लेषा", "मघा", "पू.फा.", "उ.फा.", "हस्त", "चित्रा", "स्वाती", "विशाखा", "अनुराधा", "ज्येष्ठा", "मूल", "पू.षा.", "उ.षा.", "श्रवण", "धनिष्ठा", "शतभिषा", "पू.भा.", "उ.भा.", "रेवती" };
            private static readonly string[] Yoga = { "विष्कुम्भ", "प्रीति", "आयुष्मान", "सौभाग्य", "शोभन", "अतिगंड", "सुकर्मा", "धृति", "शूल", "गंड", "वृद्धि", "ध्रुव", "व्याघात", "हर्षण", "वज्र", "सिद्धि", "व्यतिपात", "वरीयान्", "परिघ", "शिव", "सिद्ध", "साध्य", "शुभ", "शुक्ल", "ब्रह्म", "इन्द्र", "वैधृति" };
            private static readonly string[] Karana7 = { "बव", "बालव", "कौलव", "तैतिल", "गर", "वणिज", "विष्टि" };
            private static readonly string[] Rashi = { "मेष", "वृष", "मिथुन", "कर्क", "सिंह", "कन्या", "तुला", "वृश्चिक", "धनु", "मकर", "कुम्भ", "मीन" };
            private static readonly string[] NavDay = { "पहला", "दूसरा", "तीसरा", "चौथा", "पांचवां", "छठा", "सातवां", "आठवां", "नौवां" };
            private static readonly string[] ShraddhNames = { "पूर्णिमा/प्रोष्ठपदी", "पहला", "दूसरा", "तीसरा", "चौथा", "पांचवां", "छठा", "सातवां", "आठवां", "नौवां", "दसवां", "ग्यारहवां", "बारहवां", "तेरहवां", "चौदहवां", "अमावस (सर्वपितृ)" };

            private static readonly Dictionary<string, string> Eka = new Dictionary<string, string>
            {
                { "चैत्र|शु.", "कामदा" }, { "वैशाख|कृ.", "वरुथिनी" }, { "वैशाख|शु.", "मोहिनी" },
                { "ज्येष्ठ|कृ.", "अपरा" }, { "ज्येष्ठ|शु.", "निर्जला" }, { "आषाढ़|कृ.", "योगिनी" },
                { "आषाढ़|शु.", "हरिशयनी" }, { "श्रावण|कृ.", "कामिका" }, { "श्रावण|शु.", "पवित्रा" },
                { "भाद्रपद|कृ.", "अजा" }, { "भाद्रपद|शु.", "पद्मा" }, { "आश्विन|कृ.", "इन्दिरा" },
                { "आश्विन|शु.", "पापांकुशा" }, { "कार्तिक|कृ.", "रमा" }, { "कार्तिक|शु.", "हरिप्रबोधिनी" },
                { "मार्गशीर्ष|कृ.", "उत्पन्ना" }, { "मार्गशीर्ष|शु.", "मोक्षदा" }, { "पौष|कृ.", "सफला" },
                { "पौष|शु.", "पुत्रदा" }, { "माघ|कृ.", "षट्तिला" }, { "माघ|शु.", "जया" },
                { "फाल्गुन|कृ.", "विजया" }, { "फाल्गुन|शु.", "आमलकी" }, { "चैत्र|कृ.", "पापमोचनी" }
            };

            private static readonly GrahaId[] Grahas = { GrahaId.Sun, GrahaId.Mars, GrahaId.Mercury, GrahaId.Jupiter, GrahaId.Venus, GrahaId.Saturn, GrahaId.Rahu, GrahaId.Ketu };
            private static readonly string[] GrahaNames = { "सूर्य", "मंगल", "बुध", "गुरु", "शुक्र", "शनि", "राहु", "केतु" };

            public Engine(Ephemeris eph, PanchangCalculator daily, PlaceModel place)
            {
                _eph = eph;
                _daily = daily;
                _opt = PanchangCoreHost.CreatePanchangOptions();
                if (place == null)
                {
                    _lat = Core.Calculations.Swiss.PanchangService.MuktsarLatitude;
                    _lon = Core.Calculations.Swiss.PanchangService.MuktsarLongitude;
                    _tz = Core.Calculations.Swiss.PanchangService.DefaultTimeZone;
                    _name = "Muktsar";
                }
                else
                {
                    _lat = (double)place.Latitude;
                    _lon = (double)place.Longitude;
                    _tz = CoreCalcAdapter.ParseTimeZoneToDecimal(place.TimeZone, Core.Calculations.Swiss.PanchangService.DefaultTimeZone);
                    _name = string.IsNullOrWhiteSpace(place.PlaceName) ? "Place" : place.PlaceName.Trim();
                }
            }

            public PanchangBooklet Build(DateTime start, DateTime end, int samvat)
            {
                double jS = JdOf(start);
                double jE = JdOf(end) + 1.0;
                List<LMonth> lunar = LunarMonths(start.Year - 1, end.Year + 2);
                Segs tithi = BuildSegs(TithiAngle, 12.0, jS - 45, jE + 45, 1.6);
                Segs nak = BuildSegs(NakAngle, 360.0 / 27.0, jS - 45, jE + 45, 1.4);
                Segs yoga = BuildSegs(YogaAngle, 360.0 / 27.0, jS - 45, jE + 45, 1.6);
                Segs karana = BuildSegs(TithiAngle, 6.0, jS - 45, jE + 45, 0.8);

                var book = new PanchangBooklet
                {
                    PlaceName = _name,
                    Latitude = _lat,
                    Longitude = _lon,
                    Samvat = samvat,
                    From = start,
                    To = end
                };

                AddGrahaSheets(book, jS, jE, samvat);
                AddSankranti(book, start, end, jS, jE, lunar, tithi, nak, samvat);
                AddEkadashi(book, start, end, lunar, tithi, samvat);
                AddShraddha(book, start, end, lunar, tithi, samvat);
                AddNavratri(book, start, end, lunar, tithi, samvat);
                NoteVrats(start, end, lunar, tithi, nak);
                AddDaily(book, start, end, jS, jE, lunar, tithi, nak, yoga, karana, samvat);
                AddInfo(book, start, end, samvat);
                return book;
            }

            private void AddGrahaSheets(PanchangBooklet book, double jS, double jE, int samvat)
            {
                var gRows = new List<Row>();
                var vRows = new List<Row>();
                var aRows = new List<Row>();
                var order = new Dictionary<string, int>();
                for (int gi = 0; gi < Grahas.Length; gi++)
                {
                    GrahaId body = Grahas[gi];
                    string name = GrahaNames[gi];
                    order[name] = gi;
                    double step = body == GrahaId.Sun ? 0.5 : 0.25;
                    List<JdRashi> ingress = RashiEvents(body, jS, jE, step);
                    for (int i = 0; i < ingress.Count; i++)
                    {
                        DateTime d = CivilOf(ingress[i].Jd);
                        string hm = HmCivil(ingress[i].Jd, d);
                        if (body == GrahaId.Sun)
                            Note(d, "सूर्य संक्रान्ति: " + Rashi[ingress[i].Rashi] + " " + hm);
                        else
                            Note(d, name + " " + Rashi[ingress[i].Rashi] + " में " + hm);
                        gRows.Add(Cells(name, Rashi[ingress[i].Rashi], DateOnly(d), Week[WeekIndex(d)], hm, DmTime(ingress[i].Jd)));
                    }

                    if (body == GrahaId.Sun || body == GrahaId.Rahu || body == GrahaId.Ketu)
                        continue;

                    List<JdKind> retro = RetroEvents(body, jS - 300, jE + 300);
                    for (int i = 0; i < retro.Count; i++)
                    {
                        if (retro[i].Kind != "वक्री") continue;
                        double t0 = retro[i].Jd;
                        double? t1 = (i + 1 < retro.Count) ? (double?)retro[i + 1].Jd : null;
                        if ((t1 == null || t1.Value >= jS) && t0 <= jE)
                        {
                            object endCell = t1.HasValue ? (object)DateTimeOf(ToLocal(t1.Value)) : "";
                            object days = t1.HasValue ? (object)Math.Round(t1.Value - t0, 1) : "";
                            vRows.Add(Cells(name, DateTimeOf(ToLocal(t0)), endCell, days));
                            if (jS <= t0 && t0 <= jE) Note(CivilOf(t0), name + " वक्री " + HmCivil(t0, CivilOf(t0)));
                            if (t1.HasValue && jS <= t1.Value && t1.Value <= jE)
                                Note(CivilOf(t1.Value), name + " मार्गी " + HmCivil(t1.Value, CivilOf(t1.Value)));
                        }
                    }

                    if (!HasOrb(body)) continue;
                    List<JdKind> asta = AstaEvents(body, jS - 300, jE + 300);
                    for (int i = 0; i < asta.Count; i++)
                    {
                        if (asta[i].Kind != "अस्त") continue;
                        double t0 = asta[i].Jd;
                        double? t1 = (i + 1 < asta.Count) ? (double?)asta[i + 1].Jd : null;
                        if ((t1 == null || t1.Value >= jS) && t0 <= jE)
                        {
                            object endCell = t1.HasValue ? (object)DateTimeOf(ToLocal(t1.Value)) : "";
                            object days = t1.HasValue ? (object)Math.Round(t1.Value - t0, 1) : "";
                            aRows.Add(Cells(name, DateTimeOf(ToLocal(t0)), endCell, days));
                            if (jS <= t0 && t0 <= jE) Note(CivilOf(t0), name + " अस्त " + HmCivil(t0, CivilOf(t0)));
                            if (t1.HasValue && jS <= t1.Value && t1.Value <= jE)
                                Note(CivilOf(t1.Value), name + " उदय " + HmCivil(t1.Value, CivilOf(t1.Value)));
                        }
                    }
                }

                gRows.Sort(delegate (Row a, Row b)
                {
                    int c = order[a.Cells[0].ToString()].CompareTo(order[b.Cells[0].ToString()]);
                    if (c != 0) return c;
                    DateTime da = ((When)a.Cells[2]).Value;
                    DateTime db = ((When)b.Cells[2]).Value;
                    c = da.CompareTo(db);
                    if (c != 0) return c;
                    return string.CompareOrdinal(a.Cells[4].ToString(), b.Cells[4].ToString());
                });

                AddSheet(book, "ग्रह राशि प्रवेश",
                    new[] { "ग्रह", "राशि", "दिनांक", "वार", "समय (24+)", "दिनांक-समय" },
                    gRows, new[] { 10, 12, 14, 8, 12, 22 },
                    "ग्रहों का राशि प्रवेश काल – संवत् " + samvat.ToString(CultureInfo.InvariantCulture) + "  (राहु-केतु: मध्यम गति, सदैव वक्री)");
                AddSheet(book, "वक्री-मार्गी",
                    new[] { "ग्रह", "वक्री आरंभ", "मार्गी (वक्री समाप्त)", "अवधि (दिन)" },
                    vRows, new[] { 12, 22, 22, 12 },
                    "ग्रहों के वक्री होने की अवधि – राहु-केतु सदैव वक्री");
                AddSheet(book, "अस्त-उदय",
                    new[] { "ग्रह", "अस्त आरंभ", "उदय (अस्त समाप्त)", "अवधि (दिन)" },
                    aRows, new[] { 12, 22, 22, 12 },
                    "ग्रहों के अस्त होने की अवधि – राहु-केतु सदैव अस्त (छाया ग्रह)");
            }

            private void AddSankranti(PanchangBooklet book, DateTime start, DateTime end, double jS, double jE, List<LMonth> lunar, Segs tithi, Segs nak, int samvat)
            {
                Dictionary<string, List<DateTime>> v = VratDays(start, end, tithi, nak);
                List<JdRashi> sayan = SayanIngress(jS, jE);
                List<JdRashi> sun = RashiEvents(GrahaId.Sun, jS - 2, jE + 2, 0.5);
                var rows = new List<Row>();
                int i = 0;
                for (DateTime m0 = new DateTime(start.Year, start.Month, 1); m0 <= end; m0 = m0.AddMonths(1), i++)
                {
                    string sk = JoinMonth(sun, m0, true);
                    string sy = JoinMonth(sayan, m0, false);
                    var row = Cells(
                        Mn[m0.Month] + " " + m0.Year.ToString(CultureInfo.InvariantCulture),
                        sk, Pick(v, "purnima", m0), Pick(v, "amavasya", m0), Pick(v, "satya", m0),
                        Pick(v, "shivratri", m0), Pick(v, "sankashti", m0), Pick(v, "ganesh", m0),
                        Pick(v, "durga", m0), Pick(v, "kala", m0), Pick(v, "rohini", m0), sy);
                    if (i % 2 == 1) row.Fill = "E8EFB0";
                    rows.Add(row);
                }
                AddSheet(book, "संक्रान्ति-पूर्णिमा-व्रत",
                    new[] { "माह", "सूर्य संक्रान्ति (निरयण)", "पूर्णिमा", "अमावस", "श्री सत्यनारायण व्रत", "शिवरात्रि व्रत (मासिक)", "संकष्टी चौथ", "श्री गणेश चतुर्थी", "दुर्गाष्टमी", "कालाष्टमी", "रोहिणी व्रत", "सूर्य संक्रान्ति (सायन)" },
                    rows, new[] { 14, 22, 14, 14, 16, 16, 14, 14, 14, 14, 14, 16 },
                    "विक्रमी संवत् " + samvat.ToString(CultureInfo.InvariantCulture) + " के संक्रान्ति, पूर्णिमा, अमावस व व्रत एकदृष्ट्या");
            }

            private void AddEkadashi(PanchangBooklet book, DateTime start, DateTime end, List<LMonth> lunar, Segs tithi, int samvat)
            {
                var ekRows = new List<object[]>();
                var ekDates = new List<KeyValuePair<DateTime, string>>();
                List<Seg> ekSegs = SegsOf(tithi, 11);
                ekSegs.AddRange(SegsOf(tithi, 26));
                ekSegs.Sort(delegate (Seg a, Seg b) { return a.Start.CompareTo(b.Start); });
                for (int i = 0; i < ekSegs.Count; i++)
                {
                    DateTime? d = EkadashiVratDay(ekSegs[i]);
                    if (!InRange(d, start, end)) continue;
                    string n, p;
                    bool a;
                    PakshaLabel(ekSegs[i].Start + 0.3, lunar, out n, out a, out p);
                    string nm = a ? "पुरुषोत्तम" : Lookup(Eka, n + "|" + p);
                    ekDates.Add(new KeyValuePair<DateTime, string>(d.Value, nm));
                    ekRows.Add(new object[] { d.Value, n + (a ? "(अ)" : "") + " " + p, nm });
                }

                var prDates = new List<DateTime>();
                List<Seg> prSegs = SegsOf(tithi, 13);
                prSegs.AddRange(SegsOf(tithi, 28));
                prSegs.Sort(delegate (Seg a, Seg b) { return a.Start.CompareTo(b.Start); });
                for (int i = 0; i < prSegs.Count; i++)
                {
                    DateTime? d = DayFor(prSegs[i], "pradosh");
                    if (InRange(d, start, end)) prDates.Add(d.Value);
                }

                var rows = new List<Row>();
                int nRows = Math.Max(ekRows.Count, prDates.Count);
                for (int i = 0; i < nRows; i++)
                {
                    string ekM = "", ekD = "", ekN = "", prD = "", prN = "";
                    if (i < ekRows.Count)
                    {
                        ekM = (string)ekRows[i][1];
                        ekD = Fdate((DateTime)ekRows[i][0]);
                        ekN = (string)ekRows[i][2];
                    }
                    if (i < prDates.Count)
                    {
                        DateTime d = prDates[i];
                        prD = Fdate(d);
                        int w = WeekIndex(d);
                        if (w == 0) prN = "सोम प्रदोष";
                        else if (w == 1) prN = "भौम प्रदोष";
                        else if (w == 5) prN = "शनि प्रदोष";
                    }
                    var row = Cells(ekM, ekD, ekN, prD, prN);
                    if (i % 2 == 1) row.Fill = "DDEBF7";
                    rows.Add(row);
                }
                for (int i = 0; i < ekDates.Count; i++)
                    Note(ekDates[i].Key, "एकादशी व्रत – " + ekDates[i].Value);
                for (int i = 0; i < prDates.Count; i++)
                {
                    DateTime d = prDates[i];
                    int w = WeekIndex(d);
                    string nn = w == 0 ? "सोम प्रदोष" : (w == 1 ? "भौम प्रदोष" : (w == 5 ? "शनि प्रदोष" : ""));
                    Note(d, "प्रदोष व्रत" + (nn.Length > 0 ? " (" + nn + ")" : ""));
                }
                AddSheet(book, "एकादशी-प्रदोष",
                    new[] { "मास-पक्ष (एकादशी)", "एकादशी व्रत दिनांक", "एकादशी संज्ञा", "प्रदोष व्रत दिनांक", "प्रदोष संज्ञा" },
                    rows, new[] { 22, 16, 18, 16, 16 },
                    "विक्रमी संवत् " + samvat.ToString(CultureInfo.InvariantCulture) + " के एकादशी व प्रदोष व्रत");
            }

            private void AddShraddha(PanchangBooklet book, DateTime start, DateTime end, List<LMonth> lunar, Segs tithi, int samvat)
            {
                var rows = new List<Row>();
                for (int i = 0; i < lunar.Count; i++)
                {
                    LMonth pf = lunar[i];
                    if (pf.Idx != 5 || pf.Adhika) continue;
                    DateTime anchor = CivilOf(pf.Start);
                    if (anchor < start.AddDays(-20) || anchor > end) continue;
                    var block = new List<Row>();
                    for (int k = 0; k < ShraddhNames.Length; k++)
                    {
                        int num = k == 0 ? 15 : (k < 15 ? 15 + k : 30);
                        Seg cand = null;
                        for (int s = 0; s < tithi.List.Count; s++)
                        {
                            Seg sg = tithi.List[s];
                            if (sg.Idx + 1 == num && sg.Start > pf.Fm - 1.5 && sg.Start < pf.Fm + 17)
                            {
                                cand = sg;
                                break;
                            }
                        }
                        if (cand == null) continue;
                        DateTime? d = DayFor(cand, "aparahna") ?? UdayaDayFirst(cand);
                        if (!InRange(d, start, end)) continue;
                        string tip = k == 0 ? "पूर्णिमा श्राद्ध" : "श्राद्ध तिथि";
                        block.Add(Cells(ShraddhNames[k], Fdate(d.Value), DateOnly(d.Value), tip));
                    }
                    if (block.Count >= 16)
                    {
                        block[block.Count - 1].Cells[3] = "सर्वपितृ अमावस्या";
                        block[14].Cells[3] = "चतुर्दशी – शस्त्र/विष/दुर्घटना मृत्यु का श्राद्ध";
                    }
                    for (int b = 0; b < block.Count; b++)
                    {
                        rows.Add(block[b]);
                        When w = block[b].Cells[2] as When;
                        if (w != null) Note(w.Value, "श्राद्ध – " + block[b].Cells[0]);
                    }
                }
                AddSheet(book, "श्राद्ध",
                    new[] { "श्राद्ध संख्या", "आश्विन कृष्ण पक्ष के श्राद्ध (दिनांक-वार)", "दिनांक", "टिप्पणी" },
                    rows, new[] { 26, 30, 14, 48 },
                    "श्राद्ध (पितृ पक्ष) – अपराह्न काल नियम");
            }

            private void AddNavratri(PanchangBooklet book, DateTime start, DateTime end, List<LMonth> lunar, Segs tithi, int samvat)
            {
                var rows = new List<Row>();
                AddNav(rows, lunar, tithi, start, end, 0, "चैत्र के नवरात्र (वासंतिक)");
                AddNav(rows, lunar, tithi, start, end, 6, "आश्विन के नवरात्र (शारदीय)");
                AddNav(rows, lunar, tithi, start, end, 3, "गुप्त नवरात्र (आषाढ़)");
                AddNav(rows, lunar, tithi, start, end, 10, "गुप्त नवरात्र (माघ)");
                rows.Sort(delegate (Row a, Row b)
                {
                    return ((When)a.Cells[3]).Value.CompareTo(((When)b.Cells[3]).Value);
                });
                for (int i = 0; i < rows.Count; i++)
                {
                    string title = rows[i].Cells[0].ToString();
                    int cut = title.IndexOf(" (", StringComparison.Ordinal);
                    if (cut > 0) title = title.Substring(0, cut);
                    When w = (When)rows[i].Cells[3];
                    Note(w.Value, title + " – " + rows[i].Cells[1]);
                }
                AddSheet(book, "नवरात्र",
                    new[] { "नवरात्र", "दिन", "दिनांक-वार", "दिनांक", "तिथि" },
                    rows, new[] { 28, 14, 16, 14, 14 },
                    "नवरात्र (शुक्ल प्रतिपदा से नवमी) – उदया तिथि के अनुसार");
            }

            private void AddNav(List<Row> rows, List<LMonth> lunar, Segs tithi, DateTime start, DateTime end, int monthIdx, string title)
            {
                for (int i = 0; i < lunar.Count; i++)
                {
                    LMonth m = lunar[i];
                    if (m.Idx != monthIdx || m.Adhika) continue;
                    DateTime ms = CivilOf(m.Start);
                    if (ms < start.AddDays(-10) || ms > end.AddDays(1)) continue;
                    Seg p1 = null, n9 = null;
                    for (int s = 0; s < tithi.List.Count; s++)
                    {
                        Seg sg = tithi.List[s];
                        if (p1 == null && sg.Idx == 0 && Math.Abs(sg.Start - m.Start) < 0.5) p1 = sg;
                        if (sg.Idx == 8 && sg.Start > m.Start && sg.Start < m.Start + 10) { n9 = sg; break; }
                    }
                    if (p1 == null || n9 == null) continue;
                    List<DateTime> ud = UdayaDays(p1);
                    DateTime? startD = ud.Count > 0 ? (DateTime?)ud[0] : DayFor(p1, "madhyahna");
                    if (startD == null) continue;
                    if (ud.Count == 0 && CivilOf(p1.Start) < startD.Value) startD = CivilOf(p1.Start);
                    List<DateTime> endList = UdayaDays(n9);
                    DateTime? endD = endList.Count > 0 ? (DateTime?)endList[0] : DayFor(n9, "madhyahna");
                    if (endD == null) continue;
                    foreach (DateTime d in Days(startD.Value, endD.Value))
                    {
                        if (d < start || d > end) continue;
                        DayInfo di = Day(d);
                        int t = d == startD.Value ? 1 : TithiAt(di.Rise);
                        string dayNm = (t >= 1 && t <= 9) ? NavDay[t - 1] : t.ToString(CultureInfo.InvariantCulture);
                        string tn = (t >= 1 && t <= 15) ? Tithi[t - 1] : "";
                        rows.Add(Cells(title, dayNm, Fdate(d), DateOnly(d), tn));
                    }
                    DateTime parana = endD.Value.AddDays(1);
                    if (parana >= start && parana <= end)
                        rows.Add(Cells(title, "व्रत पारणा", Fdate(parana), DateOnly(parana), ""));
                }
            }

            private void NoteVrats(DateTime start, DateTime end, List<LMonth> lunar, Segs tithi, Segs nak)
            {
                Dictionary<string, List<DateTime>> v = VratDays(start, end, tithi, nak);
                NoteList(v, "purnima", "पूर्णिमा", start, end);
                NoteList(v, "amavasya", "अमावस्या", start, end);
                NoteList(v, "satya", "सत्यनारायण व्रत", start, end);
                NoteList(v, "shivratri", "मासिक शिवरात्रि", start, end);
                NoteList(v, "sankashti", "संकष्टी चतुर्थी", start, end);
                NoteList(v, "ganesh", "गणेश चतुर्थी", start, end);
                NoteList(v, "durga", "दुर्गाष्टमी", start, end);
                NoteList(v, "kala", "कालाष्टमी", start, end);
                NoteList(v, "rohini", "रोहिणी व्रत", start, end);
            }

            private void AddDaily(PanchangBooklet book, DateTime start, DateTime end, double jS, double jE, List<LMonth> lunar, Segs tithi, Segs nak, Segs yoga, Segs karana, int samvat)
            {
                List<JdRashi> sunIn = RashiEvents(GrahaId.Sun, jS - 40, jE + 2, 0.5);
                var sunCivil = new List<KeyValuePair<DateTime, int>>();
                for (int i = 0; i < sunIn.Count; i++)
                    sunCivil.Add(new KeyValuePair<DateTime, int>(CivilOf(sunIn[i].Jd), sunIn[i].Rashi));

                var rows = new List<Row>();
                string curLabel = null;
                foreach (DateTime d in Days(start, end))
                {
                    DayInfo di = Day(d);
                    double rise = di.Rise, nxt = di.NextRise;
                    Seg ts = tithi.At(rise);
                    if (ts == null) continue;
                    string lab = PakshaFull((ts.Idx == 29 && tithi.At(di.Set - 0.01) != null && tithi.At(di.Set - 0.01).Idx == 0) ? di.Set - 0.01 : rise, lunar);
                    if (lab != curLabel)
                    {
                        curLabel = lab;
                        var banner = Cells(lab + " (" + FdateS(d) + " से)");
                        banner.Merge = true;
                        rows.Add(banner);
                    }

                    List<string> nkN, nkE, ygN, ygE;
                    Chain(nak, Nak, rise, nxt, d, out nkN, out nkE);
                    Chain(yoga, Yoga, rise, nxt, d, out ygN, out ygE);
                    Seg ks = karana.At(rise);
                    int r0 = (int)(Lon(GrahaId.Moon, rise) / 30.0);
                    int r1 = (int)(Lon(GrahaId.Moon, nxt) / 30.0);
                    string mr = Rashi[Mod(r0, 12)];
                    string mt = "";
                    if (r1 != r0)
                    {
                        double cross = Cross(GrahaId.Moon, (r1 * 30.0) % 360.0, rise, nxt);
                        mr = Rashi[Mod(r1, 12)];
                        mt = HmCivil(cross, d);
                    }
                    object pv = Pravishta(d, sunCivil);
                    string bh = Bhadra(karana, rise, nxt, d);
                    List<string> nts = NotesOf(d);
                    if (bh.Length > 0) nts.Add(bh);

                    var ksh = new List<Seg>();
                    Seg sg = ts;
                    while (sg != null && sg.End < nxt)
                    {
                        sg = tithi.After(sg);
                        if (sg != null && sg.End < nxt) ksh.Add(sg);
                    }

                    string special = string.Join("; ", nts.ToArray());
                    for (int k = 0; k < ksh.Count; k++)
                    {
                        string bit = TithiName(ksh[k].Idx) + " तिथि क्षय";
                        special = special.Length > 0 ? special + "; " + bit : bit;
                    }
                    var row = Cells(
                        Tdisp(ts.Idx + 1), Week[WeekIndex(d)], EndTxt(ts.End, nxt, d),
                        string.Join("\n", nkN.ToArray()), string.Join("\n", nkE.ToArray()),
                        string.Join("\n", ygN.ToArray()), string.Join("\n", ygE.ToArray()),
                        ks == null ? "" : KaranaName(ks.Idx),
                        ks == null ? "" : EndTxt(ks.End, nxt, d),
                        pv, DateOnly(d), mr, mt,
                        HmCivil(di.Rise, d), HmCivil(di.Set, d), special);
                    rows.Add(row);
                    for (int k = 0; k < ksh.Count; k++)
                    {
                        var extra = Cells(Tdisp(ksh[k].Idx + 1), Week[WeekIndex(d)], HmCivil(ksh[k].End, d),
                            "-", "-", "-", "-", "-", "-", "", "", "", "", "", "",
                            TithiName(ksh[k].Idx) + " तिथि क्षय");
                        extra.Fill = "F4B183";
                        rows.Add(extra);
                    }
                }

                Sheet sheet = AddSheet(book, "दैनिक पंचांग",
                    new[] { "तिथि", "वार", "समाप्ति काल", "नक्षत्र", "समाप्ति काल", "योग", "समाप्ति काल", "करण", "समाप्ति काल", "प्रविष्टा (सौर दिन)", "दिनांक", "चंद्र राशि", "प्रवेश काल", "सूर्योदय", "सूर्यास्त", "विशेष / व्रत / ग्रह" },
                    rows, new[] { 7, 8, 11, 14, 11, 14, 11, 10, 11, 10, 13, 10, 10, 9, 9, 60 },
                    "दैनिक पंचांग – विक्रमी संवत् " + samvat.ToString(CultureInfo.InvariantCulture)
                    + "  (स्थान: " + _name + "  अक्षांश " + _lat.ToString("F4", CultureInfo.InvariantCulture)
                    + "  देशांतर " + _lon.ToString("F4", CultureInfo.InvariantCulture)
                    + "; लाहिरी अयनांश; समय स्थानीय 24+ घंटे)");
                sheet.HeaderHeight = 30;
            }

            private void AddInfo(PanchangBooklet book, DateTime start, DateTime end, int samvat)
            {
                var rows = new List<Row>();
                rows.Add(Cells("स्थान", _name + " (lat " + _lat.ToString("F4", CultureInfo.InvariantCulture) + ", lon " + _lon.ToString("F4", CultureInfo.InvariantCulture) + ")"));
                rows.Add(Cells("अयनांश", "लाहिरी (चित्रपक्ष)"));
                rows.Add(Cells("गणना", EngineLabel));
                rows.Add(Cells("राहु", "मध्यम (Mean) नोड"));
                rows.Add(Cells("अस्त परिधि (अंश)", "मंगल 17, बुध 13.2 (वक्री 12.2), गुरु 9, शुक्र 10 (वक्री 8), शनि 15"));
                rows.Add(Cells("नियम – एकादशी", "उदया तिथि; दशमी-विद्ध (अरुणोदय) हो तो अगला दिन; वृद्धि हो तो दूसरा दिन"));
                rows.Add(Cells("नियम – प्रदोष", "सूर्यास्त से 2 घं 24 मि में त्रयोदशी"));
                rows.Add(Cells("नियम – श्राद्ध", "अपराह्न काल (दिनमान का 3/5 से 4/5)"));
                rows.Add(Cells("नियम – नवरात्र", "प्रतिपदा से नवमी, उदया तिथि"));
                rows.Add(Cells("अवधि", start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + " से " + end.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
                AddSheet(book, "जानकारी", new[] { "विवरण", "मान" }, rows, new[] { 28, 90 }, "गणना सेटिंग");
            }

            private Dictionary<string, List<DateTime>> VratDays(DateTime start, DateTime end, Segs tithi, Segs nak)
            {
                var v = new Dictionary<string, List<DateTime>>();
                v["purnima"] = UdayaFirstOf(tithi, 15);
                v["amavasya"] = UdayaFirstOf(tithi, 30);
                v["satya"] = DayForOf(tithi, 15, "pradosh");
                v["shivratri"] = DayForOf(tithi, 29, "nishita");
                v["sankashti"] = MoonDays(tithi, 19);
                v["ganesh"] = DayForOf(tithi, 4, "madhyahna");
                v["durga"] = UdayaFirstOf(tithi, 8);
                v["kala"] = DayForOf(tithi, 23, "nishita");
                v["rohini"] = new List<DateTime>();
                foreach (DateTime d in Days(start, end))
                {
                    Seg n = nak.At(Day(d).Rise);
                    if (n != null && n.Idx == 3)
                    {
                        List<DateTime> list = v["rohini"];
                        if (list.Count == 0 || (d - list[list.Count - 1]).TotalDays > 2)
                            list.Add(d);
                    }
                }
                return v;
            }

            private List<DateTime> UdayaFirstOf(Segs segs, int num)
            {
                var list = new List<DateTime>();
                List<Seg> found = SegsOf(segs, num);
                for (int i = 0; i < found.Count; i++)
                {
                    DateTime? d = UdayaDayFirst(found[i]);
                    if (d.HasValue) list.Add(d.Value);
                }
                return list;
            }

            private List<DateTime> DayForOf(Segs segs, int num, string kind)
            {
                var list = new List<DateTime>();
                List<Seg> found = SegsOf(segs, num);
                for (int i = 0; i < found.Count; i++)
                {
                    DateTime? d = DayFor(found[i], kind);
                    if (d.HasValue) list.Add(d.Value);
                }
                return list;
            }

            private List<DateTime> MoonDays(Segs segs, int num)
            {
                var list = new List<DateTime>();
                List<Seg> found = SegsOf(segs, num);
                for (int i = 0; i < found.Count; i++)
                {
                    Seg s = found[i];
                    DateTime? hit = null;
                    foreach (DateTime d in Days(CivilOf(s.Start - 1), CivilOf(s.End + 1)))
                    {
                        double mr = MoonriseJd(d);
                        if (s.Start <= mr && mr < s.End) { hit = d; break; }
                    }
                    list.Add(hit ?? UdayaDayFirst(s) ?? CivilOf(s.Start));
                }
                return list;
            }

            private static List<Seg> SegsOf(Segs segs, int num)
            {
                var list = new List<Seg>();
                for (int i = 0; i < segs.List.Count; i++)
                    if (segs.List[i].Idx + 1 == num) list.Add(segs.List[i]);
                return list;
            }

            private void NoteList(Dictionary<string, List<DateTime>> v, string key, string label, DateTime start, DateTime end)
            {
                List<DateTime> list = v[key];
                for (int i = 0; i < list.Count; i++)
                    if (list[i] >= start && list[i] <= end) Note(list[i], label);
            }

            private string Pick(Dictionary<string, List<DateTime>> v, string key, DateTime month)
            {
                var sb = new StringBuilder();
                List<DateTime> list = v[key];
                for (int i = 0; i < list.Count; i++)
                {
                    DateTime x = list[i];
                    if (x.Year == month.Year && x.Month == month.Month)
                    {
                        if (sb.Length > 0) sb.Append('\n');
                        sb.Append(Fdate(x));
                    }
                }
                return sb.ToString();
            }

            private string JoinMonth(List<JdRashi> ev, DateTime month, bool withTime)
            {
                var sb = new StringBuilder();
                for (int i = 0; i < ev.Count; i++)
                {
                    DateTime t = ToLocal(ev[i].Jd);
                    if (t.Year != month.Year || t.Month != month.Month) continue;
                    if (sb.Length > 0) sb.Append('\n');
                    DateTime d = t.Date;
                    if (withTime)
                        sb.Append(Fdate(d)).Append(' ').Append(Rashi[Mod(ev[i].Rashi, 12)]).Append(' ').Append(HmCivil(ev[i].Jd, d));
                    else
                        sb.Append(Fdate(d)).Append(' ').Append(Rashi[Mod(ev[i].Rashi, 12)]);
                }
                return sb.ToString();
            }

            private void Chain(Segs segs, string[] names, double rise, double nxt, DateTime d, out List<string> labels, out List<string> ends)
            {
                labels = new List<string>();
                ends = new List<string>();
                Seg sg = segs.At(rise);
                int guard = 0;
                while (sg != null && guard++ < 8)
                {
                    int idx = sg.Idx;
                    if (idx < 0) idx = 0;
                    if (idx >= names.Length) idx = idx % names.Length;
                    labels.Add(names[idx]);
                    ends.Add(EndTxt(sg.End, nxt, d));
                    if (sg.End >= nxt) break;
                    sg = segs.After(sg);
                }
            }

            private string Bhadra(Segs karana, double rise, double nxt, DateTime d)
            {
                for (int i = 0; i < karana.List.Count; i++)
                {
                    Seg sg = karana.List[i];
                    if (KaranaName(sg.Idx) != "विष्टि") continue;
                    if (!(sg.End > rise && sg.Start < nxt)) continue;
                    bool a = sg.Start >= rise;
                    bool b = sg.End <= nxt;
                    if (a && b) return "भद्रा " + HmCivil(sg.Start, d) + " से " + HmCivil(sg.End, d) + " तक";
                    if (a) return "भद्रा " + HmCivil(sg.Start, d) + " से";
                    if (b) return "भद्रा " + HmCivil(sg.End, d) + " तक";
                }
                return "";
            }

            private static object Pravishta(DateTime d, List<KeyValuePair<DateTime, int>> sunCivil)
            {
                DateTime? last = null;
                for (int i = 0; i < sunCivil.Count; i++)
                    if (sunCivil[i].Key <= d) last = sunCivil[i].Key;
                if (last == null) return "";
                return (d - last.Value).Days + 1;
            }

            private string EndTxt(double end, double nxt, DateTime d)
            {
                if (end >= nxt) return "अहोरात्र";
                return HmCivil(end, d);
            }

            private DateTime? DayFor(Seg seg, string kind)
            {
                DateTime d0 = CivilOf(seg.Start - 1);
                DateTime d1 = CivilOf(seg.End + 1);
                double best = -1;
                DateTime? hit = null;
                foreach (DateTime d in Days(d0, d1))
                {
                    DayInfo di = Day(d);
                    double w0, w1;
                    if (kind == "udaya") { w0 = di.Rise; w1 = di.Rise + 1.0 / 1440.0; }
                    else if (kind == "pradosh") { w0 = di.Prad0; w1 = di.Prad1; }
                    else if (kind == "aparahna") { w0 = di.Apar0; w1 = di.Apar1; }
                    else if (kind == "madhyahna") { w0 = di.Noon - 1.0 / 48.0; w1 = di.Noon + 1.0 / 48.0; }
                    else
                    {
                        double m = (di.Set + Day(d.AddDays(1)).Rise) / 2.0;
                        w0 = m - 1.0 / 48.0;
                        w1 = m + 1.0 / 48.0;
                    }
                    double o = Overlap(seg.Start, seg.End, w0, w1);
                    if (o > 0 && (hit == null || o > best + 1e-9))
                    {
                        best = o;
                        hit = d;
                    }
                }
                return hit;
            }

            private List<DateTime> UdayaDays(Seg seg)
            {
                var list = new List<DateTime>();
                foreach (DateTime d in Days(CivilOf(seg.Start - 1), CivilOf(seg.End + 1)))
                {
                    DayInfo di = Day(d);
                    if (seg.Start <= di.Rise && di.Rise < seg.End) list.Add(d);
                }
                return list;
            }

            private DateTime? UdayaDayFirst(Seg seg)
            {
                List<DateTime> u = UdayaDays(seg);
                if (u.Count > 0) return u[0];
                return EkadashiDay(seg);
            }

            private DateTime? EkadashiDay(Seg seg)
            {
                List<DateTime> u = UdayaDays(seg);
                if (u.Count > 0) return u[u.Count - 1];
                foreach (DateTime d in Days(CivilOf(seg.Start - 1), CivilOf(seg.End + 1)))
                    if (Day(d).Rise >= seg.End) return d;
                return CivilOf(seg.End);
            }

            private bool Viddha(DateTime d)
            {
                int t = TithiAt(Day(d).Rise - 96.0 / 1440.0);
                return t == 10 || t == 25;
            }

            private DateTime? EkadashiVratDay(Seg seg)
            {
                DateTime? d = EkadashiDay(seg);
                if (!d.HasValue) return null;
                List<DateTime> u = UdayaDays(seg);
                if (u.Contains(d.Value) && Viddha(d.Value)) return d.Value.AddDays(1);
                return d;
            }

            private void PakshaLabel(double jd, List<LMonth> lunar, out string name, out bool adhika, out string paksha)
            {
                int k = lunar.Count - 1;
                LMonth m = lunar[lunar.Count - 1];
                for (int i = 0; i < lunar.Count; i++)
                {
                    if (lunar[i].Start <= jd && jd < lunar[i].End) { k = i; m = lunar[i]; break; }
                }
                bool shukla = jd < m.Fm;
                if (shukla)
                {
                    name = Months[Mod(m.Idx, 12)];
                    adhika = m.Adhika;
                    paksha = "शु.";
                    return;
                }
                if (m.Adhika)
                {
                    name = Months[Mod(m.Idx, 12)];
                    adhika = true;
                    paksha = "कृ.";
                    return;
                }
                LMonth nxt = lunar[Math.Min(k + 1, lunar.Count - 1)];
                name = Months[Mod(nxt.Idx, 12)];
                adhika = false;
                paksha = "कृ.";
            }

            private string PakshaFull(double jd, List<LMonth> lunar)
            {
                string n, p;
                bool a;
                PakshaLabel(jd, lunar, out n, out a, out p);
                return (a ? "(अधिक) " : "") + n + (p == "शु." ? " शुक्ल पक्ष" : " कृष्ण पक्ष");
            }

            private List<LMonth> LunarMonths(int y0, int y1)
            {
                List<double> nm = NewMoons(y0, y1);
                var res = new List<LMonth>();
                for (int i = 0; i + 1 < nm.Count; i++)
                {
                    var m = new LMonth();
                    m.Start = nm[i];
                    m.End = nm[i + 1];
                    int r0 = (int)(Lon(GrahaId.Sun, nm[i]) / 30.0);
                    int r1 = (int)(Lon(GrahaId.Sun, nm[i + 1]) / 30.0);
                    m.Idx = (r0 + 1) % 12;
                    m.Adhika = r0 == r1;
                    m.Fm = CrossAng(TithiAngle, 180, nm[i] + 10, nm[i] + 20);
                    res.Add(m);
                }
                return res;
            }

            private List<double> NewMoons(int y0, int y1)
            {
                var list = new List<double>();
                double j = JdOf(new DateTime(y0, 1, 1));
                double end = JdOf(new DateTime(y1, 1, 1));
                double prev = TithiAngle(j);
                while (j < end)
                {
                    double n = j + 0.5;
                    double a = TithiAngle(n);
                    if (prev > 300 && a < 60)
                        list.Add(CrossAng(TithiAngle, 0, j, n));
                    prev = a;
                    j = n;
                }
                return list;
            }

            private List<JdRashi> SayanIngress(double jS, double jE)
            {
                var list = new List<JdRashi>();
                double j = jS - 2;
                int prev = (int)(TropicalSun(j) / 30.0);
                while (j < jE + 2)
                {
                    double n = j + 1;
                    int r = (int)(TropicalSun(n) / 30.0);
                    if (r != prev)
                        list.Add(new JdRashi(CrossAng(TropicalSun, (r * 30.0) % 360.0, j, n), r));
                    prev = r;
                    j = n;
                }
                return list;
            }

            private Segs BuildSegs(Func<double, double> ang, double size, double j0, double j1, double maxDur)
            {
                var segs = new Segs();
                double j = j0;
                int guard = 0;
                while (j < j1 && guard++ < 20000)
                {
                    int idx;
                    double e;
                    SegInfo(ang, size, j, maxDur, out idx, out e);
                    if (e <= j) e = j + 0.05;
                    segs.Add(new Seg { Idx = idx, Start = 0, End = e });
                    j = e + 1e-5;
                }
                if (segs.List.Count > 0)
                {
                    Seg first = segs.List[0];
                    double tgt = (first.Idx * size) % 360.0;
                    first.Start = CrossAng(ang, tgt, j0 - 2, j0 + 0.0001);
                }
                for (int i = 1; i < segs.List.Count; i++)
                    segs.List[i].Start = segs.List[i - 1].End;
                return segs;
            }

            private void SegInfo(Func<double, double> ang, double size, double jd, double maxDur, out int idx, out double end)
            {
                double a = ang(jd);
                idx = (int)(a / size);
                if (idx < 0) idx = 0;
                double tgt = ((idx + 1) * size) % 360.0;
                double target = tgt;
                end = Solve(delegate (double x) { return Wrap(ang(x) - target); }, jd, jd + maxDur, 26);
            }

            private List<JdRashi> RashiEvents(GrahaId body, double j0, double j1, double step)
            {
                var ev = new List<JdRashi>();
                double j = j0;
                int prev = (int)(Lon(body, j) / 30.0);
                int guard = 0;
                while (j < j1 && guard++ < 20000)
                {
                    double n = j + step;
                    int r = (int)(Lon(body, n) / 30.0);
                    if (r != prev)
                    {
                        int mod = r - prev;
                        mod %= 12;
                        if (mod < 0) mod += 12;
                        double deg = (mod == 1 ? r * 30.0 : prev * 30.0) % 360.0;
                        double t = Cross(body, deg, j, n);
                        ev.Add(new JdRashi(t, r));
                    }
                    prev = r;
                    j = n;
                }
                return ev;
            }

            private List<JdKind> RetroEvents(GrahaId body, double j0, double j1)
            {
                var ev = new List<JdKind>();
                double j = j0;
                bool prev = Speed(body, j) < 0;
                int guard = 0;
                while (j < j1 && guard++ < 20000)
                {
                    double n = j + 0.5;
                    bool cur = Speed(body, n) < 0;
                    if (cur != prev)
                    {
                        double lo = j, hi = n;
                        bool was = prev;
                        for (int k = 0; k < 26; k++)
                        {
                            double m = (lo + hi) / 2.0;
                            if ((Speed(body, m) < 0) == was) lo = m;
                            else hi = m;
                        }
                        ev.Add(new JdKind((lo + hi) / 2.0, cur ? "वक्री" : "मार्गी"));
                    }
                    prev = cur;
                    j = n;
                }
                return ev;
            }

            private List<JdKind> AstaEvents(GrahaId body, double j0, double j1)
            {
                var ev = new List<JdKind>();
                double j = j0;
                bool prev = AstaFlag(body, j);
                int guard = 0;
                while (j < j1 && guard++ < 20000)
                {
                    double n = j + 0.25;
                    bool cur = AstaFlag(body, n);
                    if (cur != prev)
                    {
                        double lo = j, hi = n;
                        bool was = prev;
                        for (int k = 0; k < 26; k++)
                        {
                            double m = (lo + hi) / 2.0;
                            if (AstaFlag(body, m) == was) lo = m;
                            else hi = m;
                        }
                        ev.Add(new JdKind((lo + hi) / 2.0, cur ? "अस्त" : "उदय"));
                    }
                    prev = cur;
                    j = n;
                }
                return ev;
            }

            private bool AstaFlag(GrahaId body, double jd)
            {
                double sep = Math.Abs(Wrap(Lon(body, jd) - Lon(GrahaId.Sun, jd)));
                return sep - Orb(body, Speed(body, jd) < 0) < 0;
            }

            private static bool HasOrb(GrahaId body)
            {
                return body == GrahaId.Mars || body == GrahaId.Mercury || body == GrahaId.Venus || body == GrahaId.Jupiter || body == GrahaId.Saturn;
            }

            private static double Orb(GrahaId body, bool retro)
            {
                if (body == GrahaId.Mars) return 17;
                if (body == GrahaId.Mercury) return retro ? 12.2 : 13.2;
                if (body == GrahaId.Venus) return retro ? 8 : 10;
                if (body == GrahaId.Jupiter) return 9;
                if (body == GrahaId.Saturn) return 15;
                return 0;
            }

            private double Cross(GrahaId body, double deg, double a, double b)
            {
                return Solve(delegate (double j) { return Wrap(Lon(body, j) - deg); }, a, b, 28);
            }

            private static double CrossAng(Func<double, double> fn, double deg, double a, double b)
            {
                return Solve(delegate (double j) { return Wrap(fn(j) - deg); }, a, b, 28);
            }

            private static double Solve(Func<double, double> f, double a, double b, int it)
            {
                double fa = f(a);
                for (int i = 0; i < it; i++)
                {
                    double m = (a + b) / 2.0;
                    if ((f(m) < 0) == (fa < 0)) a = m;
                    else b = m;
                }
                return (a + b) / 2.0;
            }

            private double TithiAngle(double jd) { return Norm(Lon(GrahaId.Moon, jd) - Lon(GrahaId.Sun, jd)); }
            private double NakAngle(double jd) { return Lon(GrahaId.Moon, jd); }
            private double YogaAngle(double jd) { return Norm(Lon(GrahaId.Sun, jd) + Lon(GrahaId.Moon, jd)); }
            private int TithiAt(double jd) { return (int)(TithiAngle(jd) / 12.0) + 1; }

            private double TropicalSun(double jd)
            {
                double jdTt = jd + TimeScale.DeltaT(jd) / 86400.0;
                return Norm(Lon(GrahaId.Sun, jd) + Ephemeris.LahiriAyanamsa(jdTt));
            }

            private double Lon(GrahaId body, double jd)
            {
                if (body == GrahaId.Rahu) return Ephemeris.MeanRahu(jd);
                if (body == GrahaId.Ketu) return Norm(Ephemeris.MeanRahu(jd) + 180.0);
                return _eph.SiderealLongitude(ToBody(body), jd, true);
            }

            private double Speed(GrahaId body, double jd)
            {
                if (body == GrahaId.Rahu || body == GrahaId.Ketu) return -0.05295377;
                const double h = 1.0 / 48.0;
                return Wrap(Lon(body, jd + h) - Lon(body, jd - h)) / (2.0 * h);
            }

            private static Body ToBody(GrahaId id)
            {
                if (id == GrahaId.Moon) return Body.Moon;
                if (id == GrahaId.Mars) return Body.Mars;
                if (id == GrahaId.Mercury) return Body.Mercury;
                if (id == GrahaId.Jupiter) return Body.Jupiter;
                if (id == GrahaId.Venus) return Body.Venus;
                if (id == GrahaId.Saturn) return Body.Saturn;
                return Body.Sun;
            }

            private DayInfo Day(DateTime date)
            {
                date = date.Date;
                DayInfo cached;
                if (_days.TryGetValue(date, out cached)) return cached;
                var di = new DayInfo();
                di.Date = date;
                try
                {
                    PanchangResult r = _daily.Calculate(date, _lat, _lon, _tz, _opt);
                    di.Rise = JdOfClock(r.Sunrise);
                    di.Set = JdOfClock(r.Sunset);
                    di.NextRise = JdOfClock(r.NextSunrise);
                }
                catch
                {
                    di.Rise = JdOf(date.AddHours(6));
                    di.Set = JdOf(date.AddHours(18));
                    di.NextRise = JdOf(date.AddDays(1).AddHours(6));
                }
                di.Noon = (di.Rise + di.Set) / 2.0;
                double dl = di.Set - di.Rise;
                di.Apar0 = di.Rise + dl * 3.0 / 5.0;
                di.Apar1 = di.Rise + dl * 4.0 / 5.0;
                di.Prad0 = di.Set;
                di.Prad1 = di.Set + 144.0 / 1440.0;
                _days[date] = di;
                return di;
            }

            private double MoonriseJd(DateTime d)
            {
                try
                {
                    PanchangResult r = _daily.Calculate(d, _lat, _lon, _tz, _opt);
                    if (r.Moonrise.HasValue) return JdOfClock(r.Moonrise.Value);
                }
                catch { /* fall through */ }
                return JdOf(d) + 1.5;
            }

            private double JdOf(DateTime local)
            {
                return TimeScale.ToJd(local) - _tz / 24.0;
            }

            private double JdOfClock(DateTime localClock)
            {
                return TimeScale.ToJd(localClock) - _tz / 24.0;
            }

            private DateTime ToLocal(double jd)
            {
                return TimeScale.FromJd(jd + _tz / 24.0).AddSeconds(30);
            }

            private DateTime CivilOf(double jd)
            {
                return ToLocal(jd).Date;
            }

            private string HmCivil(double jd, DateTime civil)
            {
                DateTime t = ToLocal(jd);
                double h = (t - civil.Date).TotalHours;
                if (h < 0) h += 24;
                int hh = (int)h;
                int mm = (int)(h * 60.0) % 60;
                if (mm < 0) mm = 0;
                return hh.ToString("00", CultureInfo.InvariantCulture) + ":" + mm.ToString("00", CultureInfo.InvariantCulture);
            }

            private string DmTime(double jd)
            {
                DateTime t = ToLocal(jd);
                return t.Day.ToString("00", CultureInfo.InvariantCulture) + " " + MonEn[t.Month] + " "
                    + t.Hour.ToString("00", CultureInfo.InvariantCulture) + ":" + t.Minute.ToString("00", CultureInfo.InvariantCulture);
            }

            private string Fdate(DateTime d)
            {
                return d.Day.ToString("00", CultureInfo.InvariantCulture) + " " + MonEn[d.Month] + " " + Wd1[WeekIndex(d)];
            }

            private string FdateS(DateTime d)
            {
                return d.Day.ToString("00", CultureInfo.InvariantCulture) + " " + MonEn[d.Month];
            }

            private static int WeekIndex(DateTime d)
            {
                int dow = (int)d.DayOfWeek;
                return dow == 0 ? 6 : dow - 1;
            }

            private static string TithiName(int idx)
            {
                if (idx == 29) return "अमावस्या";
                if (idx >= 0 && idx < 15) return Tithi[idx];
                if (idx >= 15 && idx < 30) return Tithi[idx - 15];
                return "";
            }

            private static int Tdisp(int n)
            {
                return n <= 15 ? n : n - 15;
            }

            private static string KaranaName(int k)
            {
                if (k == 0) return "किंस्तु.";
                if (k >= 57) return (new[] { "शकुनि", "चतुष्पाद", "नाग" })[Math.Min(k - 57, 2)];
                return Karana7[(k - 1) % 7];
            }

            private void Note(DateTime d, string text)
            {
                d = d.Date;
                List<string> list;
                if (!_notes.TryGetValue(d, out list))
                {
                    list = new List<string>();
                    _notes[d] = list;
                }
                list.Add(text);
            }

            private List<string> NotesOf(DateTime d)
            {
                List<string> list;
                if (_notes.TryGetValue(d.Date, out list)) return new List<string>(list);
                return new List<string>();
            }

            private static bool InRange(DateTime? d, DateTime start, DateTime end)
            {
                return d.HasValue && d.Value >= start && d.Value <= end;
            }

            private static IEnumerable<DateTime> Days(DateTime d0, DateTime d1)
            {
                for (DateTime d = d0.Date; d <= d1.Date; d = d.AddDays(1))
                    yield return d;
            }

            private static double Overlap(double a0, double a1, double b0, double b1)
            {
                return Math.Max(0.0, Math.Min(a1, b1) - Math.Max(a0, b0));
            }

            private static double Wrap(double x) { return TimeScale.Wrap180(x); }
            private static double Norm(double x) { return TimeScale.Norm360(x); }
            private static int Mod(int v, int m) { int r = v % m; return r < 0 ? r + m : r; }

            private static string Lookup(Dictionary<string, string> map, string key)
            {
                string v;
                return map.TryGetValue(key, out v) ? v : "";
            }

            private static When DateOnly(DateTime d) { return new When { Value = d.Date, DateOnly = true }; }
            private static When DateTimeOf(DateTime d) { return new When { Value = d, DateOnly = false }; }

            private static Row Cells(params object[] values)
            {
                var row = new Row();
                for (int i = 0; i < values.Length; i++) row.Cells.Add(values[i]);
                return row;
            }

            private static Sheet AddSheet(PanchangBooklet book, string title, string[] headers, List<Row> rows, int[] widths, string titleText)
            {
                var sheet = new Sheet
                {
                    Title = title.Length > 31 ? title.Substring(0, 31) : title,
                    TitleText = titleText,
                    Headers = headers,
                    Widths = widths,
                    Rows = rows
                };
                book.Sheets.Add(sheet);
                return sheet;
            }

            private struct JdRashi
            {
                public double Jd;
                public int Rashi;
                public JdRashi(double jd, int rashi) { Jd = jd; Rashi = rashi; }
            }

            private struct JdKind
            {
                public double Jd;
                public string Kind;
                public JdKind(double jd, string kind) { Jd = jd; Kind = kind; }
            }
        }

        private static class Xlsx
        {
            public static byte[] Write(PanchangBooklet book)
            {
                using (var ms = new MemoryStream())
                {
                    using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
                    {
                        int n = book.Sheets.Count;
                        var types = new StringBuilder();
                        types.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                        types.Append("<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">");
                        types.Append("<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>");
                        types.Append("<Default Extension=\"xml\" ContentType=\"application/xml\"/>");
                        types.Append("<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>");
                        types.Append("<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>");
                        for (int i = 1; i <= n; i++)
                            types.Append("<Override PartName=\"/xl/worksheets/sheet").Append(i).Append(".xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>");
                        types.Append("</Types>");
                        Add(zip, "[Content_Types].xml", types.ToString());
                        Add(zip, "_rels/.rels",
                            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                            "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                            "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
                            "</Relationships>");

                        var wb = new StringBuilder();
                        wb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                        wb.Append("<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets>");
                        for (int i = 0; i < n; i++)
                        {
                            wb.Append("<sheet name=\"").Append(Xml(book.Sheets[i].Title)).Append("\" sheetId=\"").Append(i + 1)
                                .Append("\" r:id=\"rId").Append(i + 1).Append("\"/>");
                        }
                        wb.Append("</sheets></workbook>");
                        Add(zip, "xl/workbook.xml", wb.ToString());

                        var rels = new StringBuilder();
                        rels.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                        rels.Append("<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">");
                        for (int i = 0; i < n; i++)
                        {
                            rels.Append("<Relationship Id=\"rId").Append(i + 1)
                                .Append("\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet")
                                .Append(i + 1).Append(".xml\"/>");
                        }
                        rels.Append("<Relationship Id=\"rId").Append(n + 1)
                            .Append("\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>");
                        rels.Append("</Relationships>");
                        Add(zip, "xl/_rels/workbook.xml.rels", rels.ToString());
                        Add(zip, "xl/styles.xml", Styles());
                        for (int i = 0; i < n; i++)
                            Add(zip, "xl/worksheets/sheet" + (i + 1).ToString(CultureInfo.InvariantCulture) + ".xml", SheetXml(book.Sheets[i]));
                    }
                    return ms.ToArray();
                }
            }

            private static string Styles()
            {
                return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                    "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
                    "<fonts count=\"4\">" +
                    "<font><sz val=\"11\"/><name val=\"Nirmala UI\"/></font>" +
                    "<font><b/><sz val=\"11\"/><color rgb=\"FFFFFFFF\"/><name val=\"Nirmala UI\"/></font>" +
                    "<font><b/><sz val=\"11\"/><color rgb=\"FFFFFFFF\"/><name val=\"Nirmala UI\"/></font>" +
                    "<font><b/><sz val=\"13\"/><color rgb=\"FF5B2A86\"/><name val=\"Nirmala UI\"/></font>" +
                    "</fonts>" +
                    "<fills count=\"7\">" +
                    "<fill><patternFill patternType=\"none\"/></fill>" +
                    "<fill><patternFill patternType=\"gray125\"/></fill>" +
                    "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF5B2A86\"/></patternFill></fill>" +
                    "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFE8EFB0\"/></patternFill></fill>" +
                    "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFDDEBF7\"/></patternFill></fill>" +
                    "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFF4B183\"/></patternFill></fill>" +
                    "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFC0392B\"/></patternFill></fill>" +
                    "</fills>" +
                    "<borders count=\"2\"><border><left/><right/><top/><bottom/><diagonal/></border>" +
                    "<border><left style=\"thin\"><color rgb=\"FFC9B27A\"/></left><right style=\"thin\"><color rgb=\"FFC9B27A\"/></right>" +
                    "<top style=\"thin\"><color rgb=\"FFC9B27A\"/></top><bottom style=\"thin\"><color rgb=\"FFC9B27A\"/></bottom><diagonal/></border></borders>" +
                    "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
                    "<cellXfs count=\"8\">" +
                    "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
                    "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"2\" borderId=\"1\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"center\" vertical=\"center\" wrapText=\"1\"/></xf>" +
                    "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"center\" vertical=\"center\" wrapText=\"1\"/></xf>" +
                    "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"3\" borderId=\"1\" xfId=\"0\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"center\" vertical=\"center\" wrapText=\"1\"/></xf>" +
                    "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"4\" borderId=\"1\" xfId=\"0\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"center\" vertical=\"center\" wrapText=\"1\"/></xf>" +
                    "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"5\" borderId=\"1\" xfId=\"0\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"center\" vertical=\"center\" wrapText=\"1\"/></xf>" +
                    "<xf numFmtId=\"0\" fontId=\"2\" fillId=\"6\" borderId=\"1\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"center\" vertical=\"center\" wrapText=\"1\"/></xf>" +
                    "<xf numFmtId=\"0\" fontId=\"3\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyAlignment=\"1\"><alignment horizontal=\"left\" vertical=\"center\" wrapText=\"1\"/></xf>" +
                    "</cellXfs>" +
                    "<cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles>" +
                    "</styleSheet>";
            }

            private static string SheetXml(Sheet sheet)
            {
                int cols = sheet.Headers.Length;
                bool titled = !string.IsNullOrEmpty(sheet.TitleText);
                int headerRow = titled ? 2 : 1;
                var sb = new StringBuilder();
                sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                sb.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
                sb.Append("<sheetViews><sheetView workbookViewId=\"0\"><pane ySplit=\"").Append(headerRow)
                    .Append("\" topLeftCell=\"A").Append(headerRow + 1).Append("\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews>");
                sb.Append("<cols>");
                for (int c = 0; c < cols; c++)
                {
                    int w = sheet.Widths != null && c < sheet.Widths.Length ? sheet.Widths[c] : 16;
                    sb.Append("<col min=\"").Append(c + 1).Append("\" max=\"").Append(c + 1).Append("\" width=\"").Append(w).Append("\" customWidth=\"1\"/>");
                }
                sb.Append("</cols><sheetData>");
                int r = 1;
                if (titled)
                {
                    sb.Append("<row r=\"1\">");
                    Cell(sb, 0, 1, sheet.TitleText, 7);
                    sb.Append("</row>");
                    r = 2;
                }
                sb.Append("<row r=\"").Append(r).Append("\"");
                if (sheet.HeaderHeight > 0) sb.Append(" ht=\"").Append(sheet.HeaderHeight).Append("\" customHeight=\"1\"");
                sb.Append(">");
                for (int c = 0; c < cols; c++) Cell(sb, c, r, sheet.Headers[c], 1);
                sb.Append("</row>");
                var merges = new List<string>();
                if (titled) merges.Add("A1:" + Col(cols - 1) + "1");
                for (int i = 0; i < sheet.Rows.Count; i++)
                {
                    r++;
                    Row row = sheet.Rows[i];
                    sb.Append("<row r=\"").Append(r).Append("\">");
                    int style = row.Merge ? 6 : FillStyle(row.Fill);
                    int n = row.Merge ? 1 : row.Cells.Count;
                    for (int c = 0; c < n; c++) Cell(sb, c, r, Display(row.Cells[c]), style);
                    sb.Append("</row>");
                    if (row.Merge) merges.Add("A" + r.ToString(CultureInfo.InvariantCulture) + ":" + Col(cols - 1) + r.ToString(CultureInfo.InvariantCulture));
                }
                sb.Append("</sheetData>");
                if (merges.Count > 0)
                {
                    sb.Append("<mergeCells count=\"").Append(merges.Count).Append("\">");
                    for (int i = 0; i < merges.Count; i++)
                        sb.Append("<mergeCell ref=\"").Append(merges[i]).Append("\"/>");
                    sb.Append("</mergeCells>");
                }
                sb.Append("</worksheet>");
                return sb.ToString();
            }

            private static int FillStyle(string fill)
            {
                if (fill == "E8EFB0") return 3;
                if (fill == "DDEBF7") return 4;
                if (fill == "F4B183") return 5;
                return 2;
            }

            private static string Display(object v)
            {
                if (v == null) return "";
                When w = v as When;
                if (w != null)
                {
                    if (w.DateOnly) return w.Value.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
                    return w.Value.ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);
                }
                if (v is double) return ((double)v).ToString("0.0", CultureInfo.InvariantCulture);
                return Convert.ToString(v, CultureInfo.InvariantCulture);
            }

            private static void Cell(StringBuilder sb, int col, int row, string text, int style)
            {
                sb.Append("<c r=\"").Append(Col(col)).Append(row).Append("\" t=\"inlineStr\"");
                if (style != 0) sb.Append(" s=\"").Append(style).Append("\"");
                sb.Append("><is><t xml:space=\"preserve\">").Append(Xml(text)).Append("</t></is></c>");
            }

            private static string Col(int index)
            {
                string s = "";
                int n = index + 1;
                while (n > 0)
                {
                    int rem = (n - 1) % 26;
                    s = (char)('A' + rem) + s;
                    n = (n - 1) / 26;
                }
                return s;
            }

            private static string Xml(string v)
            {
                if (string.IsNullOrEmpty(v)) return "";
                var sb = new StringBuilder(v.Length + 8);
                for (int i = 0; i < v.Length; i++)
                {
                    char ch = v[i];
                    if (ch == '&') sb.Append("&amp;");
                    else if (ch == '<') sb.Append("&lt;");
                    else if (ch == '>') sb.Append("&gt;");
                    else if (ch == '"') sb.Append("&quot;");
                    else if (ch >= 0x20 || ch == '\t' || ch == '\n' || ch == '\r') sb.Append(ch);
                }
                return sb.ToString();
            }

            private static void Add(ZipArchive zip, string name, string content)
            {
                var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
                using (var stream = entry.Open())
                {
                    byte[] bytes = new UTF8Encoding(false).GetBytes(content);
                    stream.Write(bytes, 0, bytes.Length);
                }
            }
        }
    }
}
