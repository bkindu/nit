using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using NirmalaAstrology_Web.Models;
using NirmalaHoroscope;

namespace NirmalaAstrology_Web.Services.Reports
{
    /// <summary>
    /// Maps Kundli workflow + birth session into NirmalaHoroscope.HoroscopeData for A4 reports.
    /// </summary>
    public static class HoroscopeDataMapper
    {
        private static readonly string[] LifeTitles =
        {
            "", "Self", "Wealth & Family", "Courage & Siblings", "Home & Comfort",
            "Children & Intellect", "Enemies & Service", "Marriage & Partners", "Legacy & Transformation",
            "Luck & Dharma", "Career & Status", "Gains & Friends", "Expenses & Losses"
        };
        private static readonly string[] LifeSubs =
        {
            "", "Health, body, personality", "Money, speech, food", "Communication, efforts", "Mother, property, vehicle",
            "Creativity, love, hobbies", "Debt, disease, court-case", "Spouse, partnerships", "Pension, insurance, sudden events",
            "Beliefs, guru-kripa, foreign travel", "Father, social status, fame", "Income, desires, ambitions", "Foreign, hidden enemies, sleep"
        };
        private static readonly string[] PlanetMeanings =
        {
            "Father, power, vitality", "Mother, mind, travel", "Brother, energy, land",
            "Education, business, nerves", "Children, finance, wisdom", "Spouse, luxury, arts", "Karma, sorrows, bones"
        };
        private static readonly string[] PlanetFull =
        {
            "Surya", "Chandra", "Mangala", "Budha", "Guru", "Shukra", "Shani"
        };
        private static readonly Dictionary<string, string> CodeMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Lagna", "Asc" }, { "Asc", "Asc" }, { "Ascendant", "Asc" },
            { "Sun", "Su" }, { "Surya", "Su" }, { "SUR", "Su" },
            { "Moon", "Mo" }, { "Chandra", "Mo" }, { "CHA", "Mo" },
            { "Mars", "Ma" }, { "Mangala", "Ma" }, { "MGL", "Ma" },
            { "Mercury", "Me" }, { "Budha", "Me" }, { "BUD", "Me" },
            { "Jupiter", "Ju" }, { "Guru", "Ju" }, { "GUR", "Ju" },
            { "Venus", "Ve" }, { "Shukra", "Ve" }, { "SUK", "Ve" },
            { "Saturn", "Sa" }, { "Shani", "Sa" }, { "SAN", "Sa" },
            { "Rahu", "Ra" }, { "RAH", "Ra" },
            { "Ketu", "Ke" }, { "KET", "Ke" }
        };

        public static HoroscopeData FromWorkflow(BirthDataSessionModel birth, KundliWorkflowResult workflow)
        {
            return FromWorkflow(birth, workflow, ResolvePack(birth, workflow));
        }

        public static HoroscopeData FromWorkflow(BirthDataSessionModel birth, KundliWorkflowResult workflow, ReportPack pack)
        {
            if (birth == null) throw new ArgumentNullException("birth");
            if (workflow == null) throw new ArgumentNullException("workflow");

            var h = new HoroscopeData();
            h.Pack = pack;
            ApplyBranding(h);

            string name = string.IsNullOrWhiteSpace(birth.Name) ? "Native" : birth.Name.Trim();
            h.Name = name;
            h.Gender = string.IsNullOrWhiteSpace(birth.Gender) ? "" : birth.Gender.Trim();
            int hour = birth.Hours, minute = birth.Minutes, second = birth.Seconds;
            if (hour < 0) hour = 0;
            if (hour > 23) hour = 23;
            if (minute < 0) minute = 0;
            if (minute > 59) minute = 59;
            if (second < 0) second = 0;
            if (second > 59) second = 59;
            h.BirthDateTime = new DateTime(birth.Year, birth.Month, birth.Day, hour, minute, second);
            h.BirthPlace = string.IsNullOrWhiteSpace(birth.Place) ? "—" : birth.Place.Trim();
            h.Latitude = FormatCoord(birth.Latitude, true);
            h.Longitude = FormatCoord(birth.Longitude, false);
            h.ReportDate = DateTime.Today;

            var details = workflow.Details;
            var calc = workflow.Calculation;
            var panch = details != null ? details.Panchang : null;

            if (details != null)
            {
                h.Rashi = details.BirthRashiName ?? "";
                h.Nakshatra = details.NakshatraName ?? "";
                h.LagnaName = LagnaNameFromCalc(calc, details);
            }

            FillBirthDetails(h, birth, calc, panch);
            FillPanchang(h, panch, details);
            FillRashiDetails(h, details, panch);
            FillPlanets(h, details, calc);
            FillLifeAreas(h, details, workflow);
            FillPlanetStrengths(h, details, workflow);

            bool mediumPlus = pack == ReportPack.Medium || pack == ReportPack.Detailed;
            bool detailed = pack == ReportPack.Detailed;

            if (mediumPlus)
            {
                FillShadbala(h, workflow);
                FillAshtak(h, workflow);
                FillDashas(h, workflow);
                FillYogas(h, workflow);
                FillSpecialCharts(h, workflow);
                FillVargaCharts(h, workflow);
            }

            if (detailed)
            {
                FillGanitTables(h, workflow);
                FillReadings(h, workflow);
            }

            LoadLogo(h);
            return h;
        }

        public static ReportPack ResolvePack(BirthDataSessionModel birth, KundliWorkflowResult workflow)
        {
            string choice = birth != null ? birth.ReportChoice : null;
            if (string.IsNullOrWhiteSpace(choice) && workflow != null) choice = workflow.Choice;
            if (string.IsNullOrWhiteSpace(choice)) return ReportPack.Detailed;
            choice = choice.Trim().ToUpperInvariant();
            if (choice == "OPT_KUNDLI" || choice == "KUNDALI") return ReportPack.OptKundli;
            if (choice == "MEDIUM") return ReportPack.Medium;
            return ReportPack.Detailed;
        }

        /// <summary>Desktop Special_Lagnas pairs: Bhav|Ghati, Hora|Varnada, Pada|Uppada, Karakamsha|Janam.</summary>
        private static void FillSpecialCharts(HoroscopeData h, KundliWorkflowResult workflow)
        {
            if (workflow == null || workflow.Ganit == null || workflow.Ganit.SpecialLagnas == null) return;
            var list = workflow.Ganit.SpecialLagnas.Lagnas;
            if (list == null || list.Count == 0) return;

            NamedSign Find(string contains)
            {
                foreach (var n in list)
                    if (n != null && n.Name != null && n.Name.IndexOf(contains, StringComparison.OrdinalIgnoreCase) >= 0)
                        return n;
                return null;
            }

            void AddPair(NamedSign a, string titleA, string subA, NamedSign b, string titleB, string subB)
            {
                if (a != null)
                    h.SpecialCharts.Add(BuildChartFromPlanets(titleA, subA, Sign0(a.Sign), h.Planets));
                if (b != null)
                    h.SpecialCharts.Add(BuildChartFromPlanets(titleB, subB, Sign0(b.Sign), h.Planets));
            }

            AddPair(Find("Bhava"), "BHAV LAGAN KUNDALI", "Bhava Lagna",
                Find("Ghati"), "GHATI LAGAN KUNDALI", "Ghati Lagna");
            AddPair(Find("Hora"), "HORA LAGAN KUNDALI", "Hora Lagna",
                Find("Varnad"), "VARNAD LAGAN KUNDALI", "Varnada Lagna");
            NamedSign pada = null, uppad = null;
            foreach (var n in list)
            {
                if (n == null || n.Name == null) continue;
                if (string.Equals(n.Name, "Pada Lagna", StringComparison.OrdinalIgnoreCase)
                    || (n.Name.IndexOf("Pada", StringComparison.OrdinalIgnoreCase) >= 0
                        && n.Name.IndexOf("Uppad", StringComparison.OrdinalIgnoreCase) < 0
                        && n.Name.IndexOf("Prana", StringComparison.OrdinalIgnoreCase) < 0))
                    pada = n;
                if (n.Name.IndexOf("Uppad", StringComparison.OrdinalIgnoreCase) >= 0)
                    uppad = n;
            }
            AddPair(pada, "PAD LAGAN KUNDALI", "Pada Lagna",
                uppad, "UPPAD LAGAN KUNDALI", "Uppada Lagna");

            var kark = Find("Karak");
            // Karakamsha uses Navamsa (D-9) planet signs when available
            ExtraChart karkChart = null;
            if (kark != null)
            {
                var d9 = FindVargaChart(workflow, "D-9", "Navam");
                if (d9 != null)
                    karkChart = BuildChartFromVarga("KARKAMSHA LAGAN KUNDALI", "Karakamsha", Sign0(kark.Sign), d9);
                else
                    karkChart = BuildChartFromPlanets("KARKAMSHA LAGAN KUNDALI", "Karakamsha", Sign0(kark.Sign), h.Planets);
                h.SpecialCharts.Add(karkChart);
            }
            if (h.Planets != null && h.Planets.Count > 0)
                h.SpecialCharts.Add(BuildChartFromPlanets("JANAM LAGAN KUNDALI", "D-1 Physique", h.Planets[0].Sign, h.Planets));
        }

        /// <summary>16 Shodasha Vargas — desktop Print2Kundlies order (pair later in Report).</summary>
        private static void FillVargaCharts(HoroscopeData h, KundliWorkflowResult workflow)
        {
            if (workflow == null || workflow.Vargas == null || workflow.Vargas.Charts == null) return;
            foreach (var vc in workflow.Vargas.Charts)
            {
                if (vc == null) continue;
                // Desktop D-1 left of first pair is Chandra-as-lagna named CHANDER
                bool isD1 = string.Equals(vc.Code, "D-1", StringComparison.OrdinalIgnoreCase)
                    || (vc.Name != null && vc.Name.IndexOf("Rashi", StringComparison.OrdinalIgnoreCase) >= 0
                        && h.VargaCharts.Count == 0);
                if (isD1 && h.Planets != null)
                {
                    PlanetRow moon = null;
                    foreach (var p in h.Planets)
                    {
                        if (string.Equals(p.Code, "Mo", StringComparison.OrdinalIgnoreCase)
                            || string.Equals(p.Name, "Chandra", StringComparison.OrdinalIgnoreCase)
                            || string.Equals(p.Name, "Moon", StringComparison.OrdinalIgnoreCase))
                        { moon = p; break; }
                    }
                    if (moon != null)
                    {
                        h.VargaCharts.Add(BuildChartFromPlanets(
                            "CHANDER KUNDALI",
                            "D-1 for Rashi/Chandra",
                            moon.Sign,
                            h.Planets));
                        continue;
                    }
                }
                h.VargaCharts.Add(BuildChartFromVarga(
                    ((vc.Name ?? "VARGA") + " KUNDALI").ToUpperInvariant(),
                    (vc.Code ?? "") + (string.IsNullOrEmpty(vc.Purpose) ? "" : " · " + vc.Purpose),
                    vc.LagnaSign > 0 ? vc.LagnaSign - 1 : 0,
                    vc));
            }
        }

        private static void FillGanitTables(HoroscopeData h, KundliWorkflowResult workflow)
        {
            if (workflow == null) return;
            if (workflow.Bhava != null && workflow.Bhava.Houses != null && workflow.Bhava.Houses.Count > 0)
            {
                var tb = new TableSection
                {
                    Title = "Bhava Spasta (Chalit)",
                    Subtitle = "House cusps",
                    Headers = new[] { "House", "Madhya", "Sandhi" }
                };
                foreach (var house in workflow.Bhava.Houses)
                {
                    tb.Rows.Add(new[]
                    {
                        house.HouseNumber.ToString(CultureInfo.InvariantCulture),
                        house.MadhyaRakv ?? FormatDeg(house.MadhyaDegrees),
                        house.SandhiRakv ?? ""
                    });
                }
                h.Tables.Add(tb);
            }

            if (workflow.Ganit != null && workflow.Ganit.UpGrahas != null)
            {
                var pts = workflow.Ganit.UpGrahas.Points;
                if (pts != null && pts.Count > 0)
                {
                    var tb = new TableSection
                    {
                        Title = "Upagrahas",
                        Subtitle = "Dhoomadi / Gulikadi",
                        Headers = new[] { "Point", "Sign", "Longitude" }
                    };
                    foreach (var p in pts)
                    {
                        if (p == null) continue;
                        tb.Rows.Add(new[]
                        {
                            p.Name ?? "",
                            p.SignName ?? "",
                            FormatDeg(p.Longitude)
                        });
                    }
                    h.Tables.Add(tb);
                }
            }

            if (workflow.Ganit != null && workflow.Ganit.Avasthas != null && workflow.Ganit.Avasthas.Rows != null
                && workflow.Ganit.Avasthas.Rows.Count > 0)
            {
                var tb = new TableSection
                {
                    Title = "Graha Avasthas",
                    Headers = new[] { "Planet", "Baladi", "Jagradadi", "Deeptadi", "Arohi" }
                };
                foreach (var r in workflow.Ganit.Avasthas.Rows)
                {
                    if (r == null) continue;
                    tb.Rows.Add(new[]
                    {
                        r.Planet ?? "",
                        r.Baladi ?? "",
                        r.Jagradadi ?? "",
                        r.Deeptadi ?? "",
                        r.Arohi ?? ""
                    });
                }
                h.Tables.Add(tb);
            }

            if (workflow.Ganit != null && workflow.Ganit.Kinshukadi != null && workflow.Ganit.Kinshukadi.Rows != null
                && workflow.Ganit.Kinshukadi.Rows.Count > 0)
            {
                var tb = new TableSection
                {
                    Title = "Kinshukadi / Varga strength",
                    Headers = new[] { "Planet", "Shodasha", "Dasa Varga", "Sapta Varga" }
                };
                foreach (var r in workflow.Ganit.Kinshukadi.Rows)
                {
                    if (r == null) continue;
                    tb.Rows.Add(new[]
                    {
                        r.Planet ?? "",
                        (r.Shodasha ?? "") + " (" + r.ShodashaCount + ")",
                        (r.DasaVarga ?? "") + " (" + r.DasaCount + ")",
                        (r.SaptaVarga ?? "") + " (" + r.SaptaCount + ")"
                    });
                }
                h.Tables.Add(tb);
            }
        }

        private static VargaChartRow FindVargaChart(KundliWorkflowResult workflow, string code, string namePart)
        {
            if (workflow == null || workflow.Vargas == null || workflow.Vargas.Charts == null) return null;
            foreach (var c in workflow.Vargas.Charts)
            {
                if (c == null) continue;
                if (!string.IsNullOrEmpty(code) && string.Equals(c.Code, code, StringComparison.OrdinalIgnoreCase))
                    return c;
                if (!string.IsNullOrEmpty(namePart) && c.Name != null
                    && c.Name.IndexOf(namePart, StringComparison.OrdinalIgnoreCase) >= 0)
                    return c;
            }
            return null;
        }

        private static ExtraChart BuildChartFromVarga(string title, string sub, int lagnaSign0, VargaChartRow vc)
        {
            var chart = new ExtraChart
            {
                Title = title,
                Subtitle = sub,
                LagnaSign = ((lagnaSign0 % 12) + 12) % 12,
                HouseLabels = new string[13]
            };
            var buckets = new List<string>[13];
            for (int i = 0; i < 13; i++) buckets[i] = new List<string>();
            if (vc != null && vc.Planets != null)
            {
                foreach (var pl in vc.Planets)
                {
                    if (pl == null) continue;
                    if (string.Equals(pl.PlanetName, "Lagna", StringComparison.OrdinalIgnoreCase)) continue;
                    int house = pl.HouseFromLagna;
                    if (house < 1 || house > 12)
                    {
                        int sign0 = pl.Sign > 0 ? pl.Sign - 1 : 0;
                        house = ((sign0 - chart.LagnaSign + 12) % 12) + 1;
                    }
                    string code = ShortPlanet(pl.PlanetName);
                    if (!string.IsNullOrEmpty(code)) buckets[house].Add(code);
                }
            }
            for (int hno = 1; hno <= 12; hno++)
                chart.HouseLabels[hno] = string.Join(" ", buckets[hno].ToArray());
            return chart;
        }

        private static int Sign0(int sign1to12)
        {
            if (sign1to12 <= 0) return 0;
            return ((sign1to12 - 1) % 12 + 12) % 12;
        }

        private static ExtraChart BuildChartFromPlanets(string title, string sub, int lagnaSign0, List<PlanetRow> planets)
        {
            var chart = new ExtraChart
            {
                Title = title,
                Subtitle = sub,
                LagnaSign = ((lagnaSign0 % 12) + 12) % 12,
                HouseLabels = new string[13]
            };
            var buckets = new List<string>[13];
            for (int i = 0; i < 13; i++) buckets[i] = new List<string>();
            foreach (var p in planets)
            {
                if (p == null || string.Equals(p.Code, "Asc", StringComparison.OrdinalIgnoreCase)) continue;
                int house = ((p.Sign - chart.LagnaSign + 12) % 12) + 1;
                string code = string.IsNullOrEmpty(p.Code) ? ShortPlanet(p.Name) : p.Code;
                if (!string.IsNullOrEmpty(code)) buckets[house].Add(code);
            }
            for (int hno = 1; hno <= 12; hno++)
                chart.HouseLabels[hno] = string.Join(" ", buckets[hno].ToArray());
            return chart;
        }

        private static string ShortPlanet(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            string n = name.Trim();
            if (n.StartsWith("Su", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Sun", StringComparison.OrdinalIgnoreCase) >= 0) return "Su";
            if (n.StartsWith("Mo", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Moon", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Mon", StringComparison.OrdinalIgnoreCase) >= 0) return "Mo";
            if (n.StartsWith("Ma", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Mar", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Mang", StringComparison.OrdinalIgnoreCase) >= 0) return "Ma";
            if (n.StartsWith("Me", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Mer", StringComparison.OrdinalIgnoreCase) >= 0) return "Me";
            if (n.StartsWith("Ju", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Jup", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Guru", StringComparison.OrdinalIgnoreCase) >= 0) return "Ju";
            if (n.StartsWith("Ve", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Ven", StringComparison.OrdinalIgnoreCase) >= 0) return "Ve";
            if (n.StartsWith("Sa", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Sat", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("San", StringComparison.OrdinalIgnoreCase) >= 0) return "Sa";
            if (n.StartsWith("Ra", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Rah", StringComparison.OrdinalIgnoreCase) >= 0) return "Ra";
            if (n.StartsWith("Ke", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Ket", StringComparison.OrdinalIgnoreCase) >= 0) return "Ke";
            if (n.StartsWith("La", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Asc", StringComparison.OrdinalIgnoreCase) >= 0) return "Asc";
            return n.Length <= 3 ? n : n.Substring(0, 2);
        }

        private static void FillReadings(HoroscopeData h, KundliWorkflowResult workflow)
        {
            if (workflow == null || workflow.Details == null || workflow.Details.DatabaseContent == null) return;
            var db = workflow.Details.DatabaseContent;
            AddReading(h, "Nakshatra Reading", db.NakshatraReading);
            AddReading(h, "Nakshatra Charan", db.NakshatraCharanReading);
            AddReading(h, "Birth Rashi Reading", db.SignReading);
            AddReading(h, "Lagna / House Reading", db.HouseReading);
            if (!string.IsNullOrWhiteSpace(db.UdayaAsthaRule))
                AddReading(h, "Udaya / Asta Rules", db.UdayaAsthaRule);
            if (db.PlanetHouseReadings != null)
            {
                foreach (var pr in db.PlanetHouseReadings)
                {
                    if (pr == null) continue;
                    string body = FirstNonEmpty(pr.BirthReading, pr.SourceReading, pr.LalKitabReading, pr.GocharReading);
                    if (string.IsNullOrWhiteSpace(body)) continue;
                    string title = (pr.PlanetName ?? pr.PlanetCode ?? "Planet") + " in House " + pr.House;
                    AddReading(h, title, body);
                }
            }
            if (db.PlanetSignReadings != null)
            {
                foreach (var pr in db.PlanetSignReadings)
                {
                    if (pr == null) continue;
                    string body = FirstNonEmpty(pr.BirthReading, pr.SourceReading, pr.LalKitabReading);
                    if (string.IsNullOrWhiteSpace(body)) continue;
                    string title = (pr.PlanetName ?? pr.PlanetCode ?? "Planet") + " in Sign " + pr.Sign;
                    AddReading(h, title, body);
                }
            }
        }

        private static void AddReading(HoroscopeData h, string title, string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return;
            h.Readings.Add(new ReadingSection(title, body.Trim()));
        }

        private static string FirstNonEmpty(params string[] parts)
        {
            if (parts == null) return null;
            foreach (var p in parts)
                if (!string.IsNullOrWhiteSpace(p)) return p;
            return null;
        }

        /// <summary>Shared letterhead branding for Kundli / Lal Kitab / Varshphal A4.</summary>
        public static void ApplyBranding(HoroscopeData h)
        {
            // Title case like Vivek sample ("Nirmala Astrology"), not all-caps (avoids letterhead overflow).
            h.CompanyName = Cfg("SiteName", "Nirmala Astrology");
            string year = Cfg("EstablishedYear", "1974");
            h.Tagline = Cfg("SiteTagline", "A Group of Scholars") + "  |  Estd. " + year;
            h.SubTagline = Cfg("Report:SubTagline",
                "Motivational Astro-Guide / Counselor - using self-coded astrological software & self-written books");
            h.AstrologerName = Cfg("Report:AstrologerName", "Indu Sharma");
            h.AstrologerTitle = Cfg("Report:AstrologerTitle", "Astrologer");
            h.Phone = Cfg("Email:PublicPhone", "98551-10123");
            h.Note = Cfg("Report:Note", "Pre-appointment only");
            h.Email = Cfg("Email:FromAddress", Cfg("Email:ContactTo", "nirmala.astrology@gmail.com"));
            string addr = Cfg("Email:PublicAddress", "58-A/3, Sidhu Colony, Bhadson Road, Patiala");
            h.AddressLines.Clear();
            foreach (var part in addr.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string t = part.Trim();
                if (t.Length > 0) h.AddressLines.Add(t);
            }
            if (h.AddressLines.Count == 0) h.AddressLines.Add(addr);
            h.CompanyAddress = string.Join("  |  ", h.AddressLines) + "  |  " + h.Phone + "  |  " + h.Email;
        }

        public static void LoadLogo(HoroscopeData h)
        {
            try
            {
                string path = MapPath("~/Images/logo.png");
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    h.Logo = Image.FromFile(path);
                    HoroscopeReport.FallbackLogoPath = path;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[HoroscopeDataMapper.Logo] " + ex.Message);
            }
        }

        private static void FillBirthDetails(HoroscopeData h, BirthDataSessionModel birth, KundliResult calc, LegacyPanchangModel panch)
        {
            var inv = CultureInfo.InvariantCulture;
            string dob = h.BirthDateTime.ToString("dd MMM yyyy (dddd)", inv);
            string tob = h.BirthDateTime.ToString("hh:mm:ss tt", inv);
            h.BirthDetails.Add(new KeyValue("Name", h.Name));
            h.BirthDetails.Add(new KeyValue("Gender", string.IsNullOrEmpty(h.Gender) ? "—" : h.Gender));
            h.BirthDetails.Add(new KeyValue("Date of Birth", dob));
            h.BirthDetails.Add(new KeyValue("Birth Time", tob));
            h.BirthDetails.Add(new KeyValue("Birth Place", h.BirthPlace));
            h.BirthDetails.Add(new KeyValue("Lat / Long", h.Latitude + " / " + h.Longitude));
            string ayan = panch != null && !string.IsNullOrEmpty(panch.Ayanamsa)
                ? panch.Ayanamsa
                : (calc != null ? FormatDeg(calc.Ayanamsa) : "—");
            h.BirthDetails.Add(new KeyValue("Ayanamsa", ayan));
            string st = panch != null && !string.IsNullOrEmpty(panch.SiderealTime)
                ? panch.SiderealTime
                : (calc != null ? FormatSidereal(calc.SiderealTime) : "—");
            h.BirthDetails.Add(new KeyValue("Sidereal Time", st));
        }

        private static void FillPanchang(HoroscopeData h, LegacyPanchangModel p, KundliDetailsModel details)
        {
            if (p == null)
            {
                h.Panchang.Add(new KeyValue("Tithi", "—"));
                h.Panchang.Add(new KeyValue("Nakshatra", details != null ? (details.NakshatraName ?? "—") : "—"));
                return;
            }
            h.Panchang.Add(new KeyValue("Samvatsar", Nz(p.Samvatsar)));
            h.Panchang.Add(new KeyValue("Vikrami Samvat", p.VikramiSamvat > 0 ? p.VikramiSamvat.ToString(CultureInfo.InvariantCulture) : "—"));
            h.Panchang.Add(new KeyValue("Saka Samvat", p.SakaSamvat > 0 ? p.SakaSamvat.ToString(CultureInfo.InvariantCulture) : "—"));
            h.Panchang.Add(new KeyValue("Ayan / Gola", Nz(p.Ayan) + " / " + Nz(p.Gola)));
            h.Panchang.Add(new KeyValue("Ritu", Nz(p.Ritu)));
            h.Panchang.Add(new KeyValue("Maas / Paksha", Nz(p.SaurMaas) + " / " + Nz(p.Paksha)));
            h.Panchang.Add(new KeyValue("Tithi", Nz(p.Tithi)));
            string nak = Nz(p.Nakshatra);
            if (p.NakshatraPada > 0) nak += " (Charan " + p.NakshatraPada + ")";
            h.Panchang.Add(new KeyValue("Nakshatra", nak));
            h.Panchang.Add(new KeyValue("Yoga", Nz(p.Yoga)));
            h.Panchang.Add(new KeyValue("Karan", Nz(p.Karan)));
            h.Panchang.Add(new KeyValue("Sunrise", Nz(p.Sunrise)));
            h.Panchang.Add(new KeyValue("Sunset", Nz(p.Sunset)));
        }

        private static void FillRashiDetails(HoroscopeData h, KundliDetailsModel details, LegacyPanchangModel p)
        {
            if (details == null) return;
            h.RashiDetails.Add(new KeyValue("Rashi", Nz(details.BirthRashiName)));
            h.RashiDetails.Add(new KeyValue("Rashi Lord", LordOfRashi(details.BirthRashi)));
            h.RashiDetails.Add(new KeyValue("Lagna", Nz(h.LagnaName)));
            if (p != null)
            {
                h.RashiDetails.Add(new KeyValue("Varna", Nz(p.HoraVaran)));
                h.RashiDetails.Add(new KeyValue("Vashya", Nz(p.HoraVashya)));
                h.RashiDetails.Add(new KeyValue("Yoni", Nz(p.HoraYoni)));
                h.RashiDetails.Add(new KeyValue("Gana", Nz(p.HoraGana)));
                h.RashiDetails.Add(new KeyValue("Nadi", Nz(p.HoraNadi)));
                h.RashiDetails.Add(new KeyValue("Name Letters", Nz(p.HoraNameLetter)));
                h.RashiDetails.Add(new KeyValue("Tatva", Nz(p.HoraHansak)));
            }
            h.RashiDetails.Add(new KeyValue("Paya", Nz(details.PayaRashiWise) + (string.IsNullOrEmpty(details.PayaNakshatraWise) ? "" : " / " + details.PayaNakshatraWise)));
            h.RashiDetails.Add(new KeyValue("Sun Sign", Nz(details.SunSignName)));
        }

        private static void FillPlanets(HoroscopeData h, KundliDetailsModel details, KundliResult calc)
        {
            if (details != null && details.Planets != null && details.Planets.Count > 0)
            {
                foreach (var p in details.Planets)
                {
                    string code = ResolveCode(p.Code, p.Name, p.FullName);
                    int sign = p.Rashi > 0 ? p.Rashi - 1 : Math.Max(0, p.Rashi0);
                    string deg = FormatDegInSign(p.DegreesInRashi);
                    string dig = string.IsNullOrWhiteSpace(p.Dignity) ? "" : p.Dignity.Trim();
                    string display = string.IsNullOrWhiteSpace(p.FullName) ? (p.Name ?? code) : p.FullName;
                    if (string.Equals(code, "Asc", StringComparison.OrdinalIgnoreCase)) display = "Lagna";
                    h.Planets.Add(new PlanetRow
                    {
                        Name = display,
                        Code = code,
                        Sign = sign,
                        Degree = deg,
                        NakshatraNo = Math.Max(1, Math.Min(27, p.NakshatraNumber)),
                        Pada = Math.Max(1, Math.Min(4, p.NakshatraPada <= 0 ? 1 : p.NakshatraPada)),
                        Dignity = dig,
                        Retrograde = p.IsRetrograde
                    });
                }
                h.Prepare();
                return;
            }

            // Fallback from KundliResult longitudes
            if (calc == null || calc.PlanetPositions == null) return;
            foreach (var p in calc.PlanetPositions)
            {
                string code = ResolveCode(null, p.Name, null);
                int sign = p.Rashi > 0 ? p.Rashi - 1 : (int)Math.Floor(Norm360(p.TotalDegrees) / 30.0);
                h.Planets.Add(new PlanetRow
                {
                    Name = p.Name,
                    Code = code,
                    Sign = sign,
                    Degree = FormatDegInSign(p.DegreesInRashi),
                    NakshatraNo = NakFromLon(p.TotalDegrees),
                    Pada = PadaFromLon(p.TotalDegrees),
                    Dignity = "",
                    Retrograde = p.IsRetrograde
                });
            }
            h.Prepare();
        }

        private static void FillLifeAreas(HoroscopeData h, KundliDetailsModel details, KundliWorkflowResult workflow)
        {
            int[] pct = new int[13];
            if (workflow.Ganit != null && workflow.Ganit.GrahaBala != null && workflow.Ganit.GrahaBala.Bhavas != null)
            {
                foreach (var b in workflow.Ganit.GrahaBala.Bhavas)
                {
                    if (b.House >= 1 && b.House <= 12)
                        pct[b.House] = (int)Math.Round(b.Percent);
                }
            }
            if (details != null && details.HousePercentages != null)
            {
                foreach (var hp in details.HousePercentages)
                {
                    if (hp.House >= 1 && hp.House <= 12 && pct[hp.House] == 0)
                        pct[hp.House] = hp.OccupancyPercent;
                }
            }

            for (int i = 1; i <= 12; i++)
            {
                int p = pct[i];
                if (p <= 0) p = 40;
                h.LifeAreas.Add(new LifeArea(i, LifeTitles[i], LifeSubs[i], Clamp(p, 5, 95), LabelOf(p)));
            }
        }

        private static void FillPlanetStrengths(HoroscopeData h, KundliDetailsModel details, KundliWorkflowResult workflow)
        {
            double[] pct = new double[8];
            if (workflow.Ganit != null && workflow.Ganit.GrahaBala != null && workflow.Ganit.GrahaBala.Planets != null)
            {
                foreach (var row in workflow.Ganit.GrahaBala.Planets)
                {
                    int idx = PlanetIndex(row.PlanetName ?? row.Planet);
                    if (idx >= 0 && idx <= 6)
                        pct[idx] = row.Percent > 0 ? row.Percent : row.Rupas;
                }
            }
            if (details != null && details.Planets != null)
            {
                foreach (var p in details.Planets)
                {
                    int idx = PlanetIndex(p.FullName ?? p.Name);
                    if (idx >= 0 && idx <= 6 && pct[idx] <= 0 && p.StrengthPercent.HasValue)
                        pct[idx] = p.StrengthPercent.Value;
                }
            }
            for (int i = 0; i < 7; i++)
            {
                int p = (int)Math.Round(pct[i] > 0 ? pct[i] : 50);
                h.PlanetStrengths.Add(new PlanetStrength(PlanetFull[i], PlanetMeanings[i], Clamp(p, 5, 95), LabelOf(p)));
            }
        }

        private static void FillShadbala(HoroscopeData h, KundliWorkflowResult workflow)
        {
            h.ShadbalaRupa = new double[7];
            h.ShadbalaRequired = new double[] { 6.5, 6.0, 5.0, 7.0, 6.5, 5.5, 5.0 };
            if (workflow.Ganit == null || workflow.Ganit.GrahaBala == null || workflow.Ganit.GrahaBala.Planets == null)
                return;
            bool any = false;
            foreach (var row in workflow.Ganit.GrahaBala.Planets)
            {
                int idx = PlanetIndex(row.PlanetName ?? row.Planet);
                if (idx < 0 || idx > 6) continue;
                double rupa = row.Rupas > 0 ? row.Rupas : (row.ShadbalaTotal > 0 ? row.ShadbalaTotal / 60.0 : 0);
                if (rupa > 0) { h.ShadbalaRupa[idx] = Math.Round(rupa, 2); any = true; }
                if (row.RequiredRupas > 0) h.ShadbalaRequired[idx] = row.RequiredRupas;
                else if (row.Required > 0) h.ShadbalaRequired[idx] = row.Required;
            }
            if (!any) h.ShadbalaRupa = new double[0];
        }

        private static void FillAshtak(HoroscopeData h, KundliWorkflowResult workflow)
        {
            h.SarvaAshtak = new int[0];
            if (workflow.Ashtakavarga == null || workflow.Ashtakavarga.SarvaBySign == null) return;
            var src = workflow.Ashtakavarga.SarvaBySign;
            var dest = new int[12];
            bool any = false;
            for (int i = 0; i < 12; i++)
            {
                int v = 0;
                if (src.Length > i + 1) v = src[i + 1];
                else if (src.Length > i) v = src[i];
                dest[i] = v;
                if (v > 0) any = true;
            }
            if (any) h.SarvaAshtak = dest;
        }

        private static void FillDashas(HoroscopeData h, KundliWorkflowResult workflow)
        {
            if (workflow.Dasha == null || workflow.Dasha.MahaDashas == null) return;
            foreach (var m in workflow.Dasha.MahaDashas)
            {
                DateTime start, end;
                if (!TryParseDate(m.FromDate, out start)) continue;
                if (!TryParseDate(m.ToDate, out end)) end = start.AddYears(Math.Max(1, m.Years));
                var period = new DashaPeriod { Planet = m.Lord ?? "", Start = start, End = end };
                if (workflow.Dasha.AntarDashas != null)
                {
                    foreach (var a in workflow.Dasha.AntarDashas.Where(x => x.MahaSequence == m.Sequence))
                    {
                        DateTime as_, ae;
                        if (!TryParseDate(a.FromDate, out as_)) continue;
                        if (!TryParseDate(a.ToDate, out ae)) continue;
                        period.Antar.Add(new AntarDasha { Planet = a.AntarLord ?? "", Start = as_, End = ae });
                    }
                }
                h.Dashas.Add(period);
            }
        }

        private static void FillYogas(HoroscopeData h, KundliWorkflowResult workflow)
        {
            if (workflow.Ganit == null || workflow.Ganit.Yogas == null || workflow.Ganit.Yogas.Yogas == null) return;
            foreach (var y in workflow.Ganit.Yogas.Yogas)
            {
                bool major = string.Equals(y.Category, "Major", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(y.Category, "Raja", StringComparison.OrdinalIgnoreCase);
                var item = new YogaItem(y.Name ?? "Yoga", y.Note ?? "", major);
                item.Formed = true;
                h.Yogas.Add(item);
            }
        }

        private static string LagnaNameFromCalc(KundliResult calc, KundliDetailsModel details)
        {
            if (calc != null && !string.IsNullOrEmpty(calc.AscendantRashiName)) return calc.AscendantRashiName;
            if (calc != null && calc.Ascendant != null && !string.IsNullOrEmpty(calc.Ascendant.RashiName)) return calc.Ascendant.RashiName;
            if (details != null && details.Planets != null)
            {
                var lag = details.Planets.FirstOrDefault(p =>
                    string.Equals(p.Name, "Lagna", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(p.Code, "Asc", StringComparison.OrdinalIgnoreCase));
                if (lag != null) return lag.RashiName ?? "";
            }
            return "";
        }

        private static string ResolveCode(string code, string name, string full)
        {
            string c;
            if (!string.IsNullOrEmpty(code) && CodeMap.TryGetValue(code, out c)) return c;
            if (!string.IsNullOrEmpty(name) && CodeMap.TryGetValue(name, out c)) return c;
            if (!string.IsNullOrEmpty(full) && CodeMap.TryGetValue(full, out c)) return c;
            if (!string.IsNullOrEmpty(code) && code.Length <= 3) return code;
            return name ?? "Su";
        }

        private static int PlanetIndex(string name)
        {
            if (string.IsNullOrEmpty(name)) return -1;
            string n = name.Trim();
            if (n.StartsWith("Su", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Sun", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Surya", StringComparison.OrdinalIgnoreCase) >= 0) return 0;
            if (n.StartsWith("Mo", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Moon", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Chandra", StringComparison.OrdinalIgnoreCase) >= 0) return 1;
            if (n.StartsWith("Ma", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Mars", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Mangal", StringComparison.OrdinalIgnoreCase) >= 0) return 2;
            if (n.StartsWith("Me", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Merc", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Budh", StringComparison.OrdinalIgnoreCase) >= 0) return 3;
            if (n.StartsWith("Ju", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Jup", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Guru", StringComparison.OrdinalIgnoreCase) >= 0) return 4;
            if (n.StartsWith("Ve", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Ven", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Shuk", StringComparison.OrdinalIgnoreCase) >= 0) return 5;
            if (n.StartsWith("Sa", StringComparison.OrdinalIgnoreCase) || n.IndexOf("Sat", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Shani", StringComparison.OrdinalIgnoreCase) >= 0) return 6;
            return -1;
        }

        private static string LordOfRashi(int rashi1to12)
        {
            string[] lords = { "", "Mangala", "Shukra", "Budha", "Chandra", "Surya", "Budha", "Shukra", "Mangala", "Guru", "Shani", "Shani", "Guru" };
            if (rashi1to12 < 1 || rashi1to12 > 12) return "—";
            return lords[rashi1to12];
        }

        private static string LabelOf(int p)
        {
            if (p >= 70) return "Good";
            if (p >= 50) return "Good";
            if (p >= 35) return "Average";
            return "Not Good";
        }

        private static int Clamp(int v, int lo, int hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }

        private static string FormatCoord(double v, bool lat)
        {
            double abs = Math.Abs(v);
            string hemi = lat ? (v >= 0 ? "N" : "S") : (v >= 0 ? "E" : "W");
            return string.Format(CultureInfo.InvariantCulture, "{0:0.00}° {1}", abs, hemi);
        }

        private static string FormatDeg(double deg)
        {
            int d = (int)Math.Floor(deg);
            double mf = (deg - d) * 60.0;
            int m = (int)Math.Floor(mf);
            int s = (int)Math.Round((mf - m) * 60.0);
            if (s >= 60) { s = 0; m++; }
            if (m >= 60) { m = 0; d++; }
            return string.Format(CultureInfo.InvariantCulture, "{0}°{1:00}′{2:00}″", d, m, s);
        }

        private static string FormatDegInSign(double deg)
        {
            if (deg < 0) deg = 0;
            int d = (int)Math.Floor(deg);
            int m = (int)Math.Round((deg - d) * 60.0);
            if (m >= 60) { m = 0; d++; }
            return string.Format(CultureInfo.InvariantCulture, "{0}°{1:00}′", d, m);
        }

        private static string FormatSidereal(double deg)
        {
            // Treat as degrees of time *15 → hours if large; otherwise display DMS-like HH:MM:SS from deg/15
            double hours = deg / 15.0;
            if (hours < 0) hours += 24;
            int h = (int)Math.Floor(hours) % 24;
            double mf = (hours - Math.Floor(hours)) * 60.0;
            int m = (int)Math.Floor(mf);
            int s = (int)Math.Round((mf - m) * 60.0);
            return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00}", h, m, s);
        }

        private static double Norm360(double x)
        {
            x %= 360.0;
            if (x < 0) x += 360.0;
            return x;
        }

        private static int NakFromLon(double lon)
        {
            return (int)Math.Floor(Norm360(lon) / (360.0 / 27.0)) + 1;
        }

        private static int PadaFromLon(double lon)
        {
            double seg = 360.0 / 27.0;
            double inNak = Norm360(lon) % seg;
            return (int)Math.Floor(inNak / (seg / 4.0)) + 1;
        }

        private static bool TryParseDate(string s, out DateTime dt)
        {
            dt = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(s)) return false;
            string[] formats = { "dd.MM.yyyy", "dd/MM/yyyy", "yyyy-MM-dd", "dd MMM yyyy", "d.M.yyyy" };
            if (DateTime.TryParseExact(s.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                return true;
            return DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt);
        }

        private static string Nz(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();
        }

        private static string Cfg(string key, string fallback)
        {
            try
            {
                string v = ConfigurationManager.AppSettings[key];
                return string.IsNullOrWhiteSpace(v) ? fallback : v.Trim();
            }
            catch { return fallback; }
        }

        private static string MapPath(string virt)
        {
            try
            {
                if (HostingEnvironment.IsHosted) return HostingEnvironment.MapPath(virt);
            }
            catch { }
            try
            {
                if (HttpContext.Current != null) return HttpContext.Current.Server.MapPath(virt);
            }
            catch { }
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, virt.Replace("~/", "").Replace('/', Path.DirectorySeparatorChar));
        }
    }
}
