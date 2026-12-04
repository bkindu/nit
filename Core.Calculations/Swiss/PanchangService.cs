using System;
using System.Collections.Generic;
using System.Globalization;

namespace Core.Calculations.Swiss
{
    /// <summary>
    /// MIT VedicPanchang (Lahiri, sidereal) par based Vedic Panchang — DrikPanchang style.
    /// Panchang din = local sunrise se agle sunrise tak. Sab times local zone (default IST) me.
    /// MIT VedicPanchang ephemeris (koi native DLL nahi).
    /// </summary>
    public static class PanchangService
    {
        public const double MuktsarLatitude = 30.4745;
        public const double MuktsarLongitude = 74.5164;
        public const double DefaultTimeZone = 5.5;

        private const double Seg27 = 360.0 / 27.0;          // 13°20' — nakshatra / yoga
        private const double OneSecond = 1.0 / 86400.0;     // bisection tolerance (days)
        private const double OneHour = 1.0 / 24.0;
        private const int MaxSearchHours = 48;

        // ------------------------------------------------------------------
        // Naam tables
        // ------------------------------------------------------------------

        private static readonly string[] VaarEn = { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
        private static readonly string[] VaarHi = { "रविवार", "सोमवार", "मंगलवार", "बुधवार", "गुरुवार", "शुक्रवार", "शनिवार" };
        private static readonly string[] VaarLord = { "Sun", "Moon", "Mars", "Mercury", "Jupiter", "Venus", "Saturn" };

        private static readonly string[] TithiEn =
        {
            "Pratipada", "Dwitiya", "Tritiya", "Chaturthi", "Panchami", "Shashthi", "Saptami", "Ashtami",
            "Navami", "Dashami", "Ekadashi", "Dwadashi", "Trayodashi", "Chaturdashi", "Purnima", "Amavasya"
        };
        private static readonly string[] TithiHi =
        {
            "प्रतिपदा", "द्वितीया", "तृतीया", "चतुर्थी", "पंचमी", "षष्ठी", "सप्तमी", "अष्टमी",
            "नवमी", "दशमी", "एकादशी", "द्वादशी", "त्रयोदशी", "चतुर्दशी", "पूर्णिमा", "अमावस्या"
        };

        private static readonly string[] NakshatraEn =
        {
            "Ashwini", "Bharani", "Krittika", "Rohini", "Mrigashira", "Ardra", "Punarvasu", "Pushya", "Ashlesha",
            "Magha", "Purva Phalguni", "Uttara Phalguni", "Hasta", "Chitra", "Swati", "Vishakha", "Anuradha", "Jyeshtha",
            "Mula", "Purva Ashadha", "Uttara Ashadha", "Shravana", "Dhanishtha", "Shatabhisha", "Purva Bhadrapada",
            "Uttara Bhadrapada", "Revati"
        };
        private static readonly string[] NakshatraHi =
        {
            "अश्विनी", "भरणी", "कृत्तिका", "रोहिणी", "मृगशिरा", "आर्द्रा", "पुनर्वसु", "पुष्य", "आश्लेषा",
            "मघा", "पूर्वा फाल्गुनी", "उत्तरा फाल्गुनी", "हस्त", "चित्रा", "स्वाति", "विशाखा", "अनुराधा", "ज्येष्ठा",
            "मूल", "पूर्वाषाढ़ा", "उत्तराषाढ़ा", "श्रवण", "धनिष्ठा", "शतभिषा", "पूर्वा भाद्रपद",
            "उत्तरा भाद्रपद", "रेवती"
        };
        private static readonly string[] NakshatraLords = { "Ketu", "Venus", "Sun", "Moon", "Mars", "Rahu", "Jupiter", "Saturn", "Mercury" };

        private static readonly string[] YogaEn =
        {
            "Vishkambha", "Priti", "Ayushman", "Saubhagya", "Shobhana", "Atiganda", "Sukarma", "Dhriti", "Shula",
            "Ganda", "Vriddhi", "Dhruva", "Vyaghata", "Harshana", "Vajra", "Siddhi", "Vyatipata", "Variyana",
            "Parigha", "Shiva", "Siddha", "Sadhya", "Shubha", "Shukla", "Brahma", "Indra", "Vaidhriti"
        };
        private static readonly string[] YogaHi =
        {
            "विष्कम्भ", "प्रीति", "आयुष्मान", "सौभाग्य", "शोभन", "अतिगण्ड", "सुकर्मा", "धृति", "शूल",
            "गण्ड", "वृद्धि", "ध्रुव", "व्याघात", "हर्षण", "वज्र", "सिद्धि", "व्यतीपात", "वरीयान",
            "परिघ", "शिव", "सिद्ध", "साध्य", "शुभ", "शुक्ल", "ब्रह्म", "इन्द्र", "वैधृति"
        };

        // Karana #2..#57 me yeh 7 naam 8 baar repeat hote hain
        private static readonly string[] KaranaCycleEn = { "Bava", "Balava", "Kaulava", "Taitila", "Garaja", "Vanija", "Vishti" };
        private static readonly string[] KaranaCycleHi = { "बव", "बालव", "कौलव", "तैतिल", "गर", "वणिज", "विष्टि" };

        private static readonly string[] RashiEn = { "Aries", "Taurus", "Gemini", "Cancer", "Leo", "Virgo", "Libra", "Scorpio", "Sagittarius", "Capricorn", "Aquarius", "Pisces" };
        private static readonly string[] RashiSa = { "Mesha", "Vrishabha", "Mithuna", "Karka", "Simha", "Kanya", "Tula", "Vrishchika", "Dhanu", "Makara", "Kumbha", "Meena" };
        private static readonly string[] RashiHi = { "मेष", "वृषभ", "मिथुन", "कर्क", "सिंह", "कन्या", "तुला", "वृश्चिक", "धनु", "मकर", "कुम्भ", "मीन" };

        private static readonly string[] MaasEn = { "Chaitra", "Vaishakha", "Jyeshtha", "Ashadha", "Shravana", "Bhadrapada", "Ashwin", "Kartika", "Margashirsha", "Pausha", "Magha", "Phalguna" };

        // Rahu / Yamaganda / Gulika — din ke 8 bhaag me kaunsa (1-indexed), index 0 = Sunday
        private static readonly int[] RahuBhaag = { 8, 2, 7, 5, 6, 4, 3 };
        private static readonly int[] YamagandaBhaag = { 5, 4, 3, 2, 1, 7, 6 };
        private static readonly int[] GulikaBhaag = { 7, 6, 5, 4, 3, 2, 1 };

        private static readonly string[][] DayChoghadiyaSeq =
        {
            new[] { "Udveg", "Char", "Labh", "Amrit", "Kaal", "Shubh", "Rog", "Udveg" },   // Sun
            new[] { "Amrit", "Kaal", "Shubh", "Rog", "Udveg", "Char", "Labh", "Amrit" },   // Mon
            new[] { "Rog", "Udveg", "Char", "Labh", "Amrit", "Kaal", "Shubh", "Rog" },     // Tue
            new[] { "Labh", "Amrit", "Kaal", "Shubh", "Rog", "Udveg", "Char", "Labh" },    // Wed
            new[] { "Shubh", "Rog", "Udveg", "Char", "Labh", "Amrit", "Kaal", "Shubh" },   // Thu
            new[] { "Char", "Labh", "Amrit", "Kaal", "Shubh", "Rog", "Udveg", "Char" },    // Fri
            new[] { "Kaal", "Shubh", "Rog", "Udveg", "Char", "Labh", "Amrit", "Kaal" }     // Sat
        };

        private static readonly string[][] NightChoghadiyaSeq =
        {
            new[] { "Shubh", "Amrit", "Char", "Rog", "Kaal", "Labh", "Udveg", "Shubh" },   // Sun
            new[] { "Char", "Rog", "Kaal", "Labh", "Udveg", "Shubh", "Amrit", "Char" },    // Mon
            new[] { "Kaal", "Labh", "Udveg", "Shubh", "Amrit", "Char", "Rog", "Kaal" },    // Tue
            new[] { "Udveg", "Shubh", "Amrit", "Char", "Rog", "Kaal", "Labh", "Udveg" },   // Wed
            new[] { "Amrit", "Char", "Rog", "Kaal", "Labh", "Udveg", "Shubh", "Amrit" },   // Thu
            new[] { "Rog", "Kaal", "Labh", "Udveg", "Shubh", "Amrit", "Char", "Rog" },     // Fri
            new[] { "Labh", "Udveg", "Shubh", "Amrit", "Char", "Rog", "Kaal", "Labh" }     // Sat
        };

        // ------------------------------------------------------------------
        // Public helpers (unit tests bhi inhe use karte hain)
        // ------------------------------------------------------------------

        /// <summary>Angle ko [0, 360) me laao.</summary>
        public static double Normalize360(double deg)
        {
            double r = deg % 360.0;
            return r < 0 ? r + 360.0 : r;
        }

        /// <summary>Angle ko (-180, +180] me laao — Moon ke 360 wrap-around ke liye.</summary>
        public static double Normalize180(double deg)
        {
            double r = Normalize360(deg);
            return r > 180.0 ? r - 360.0 : r;
        }

        /// <summary>Tithi 1-30 ka naam (15 = Purnima, 30 = Amavasya).</summary>
        public static string TithiName(int tithi)
        {
            if (tithi == 15) return TithiEn[14];
            if (tithi == 30) return TithiEn[15];
            return TithiEn[(tithi - 1) % 15];
        }

        public static string TithiNameHi(int tithi)
        {
            if (tithi == 15) return TithiHi[14];
            if (tithi == 30) return TithiHi[15];
            return TithiHi[(tithi - 1) % 15];
        }

        public static string PakshaOf(int tithi)
        {
            return tithi <= 15 ? "Shukla" : "Krishna";
        }

        /// <summary>Karana 1-60: #1 Kimstughna, #2-#57 Bava..Vishti cycle, #58 Shakuni, #59 Chatushpada, #60 Naga.</summary>
        public static string KaranaName(int karana)
        {
            if (karana == 1) return "Kimstughna";
            if (karana == 58) return "Shakuni";
            if (karana == 59) return "Chatushpada";
            if (karana == 60) return "Naga";
            return KaranaCycleEn[(karana - 2) % 7];
        }

        public static string KaranaNameHi(int karana)
        {
            if (karana == 1) return "किंस्तुघ्न";
            if (karana == 58) return "शकुनि";
            if (karana == 59) return "चतुष्पद";
            if (karana == 60) return "नाग";
            return KaranaCycleHi[(karana - 2) % 7];
        }

        public static string ChoghadiyaQuality(string name)
        {
            switch (name)
            {
                case "Amrit":
                case "Shubh":
                case "Labh": return "Good";
                case "Char": return "Neutral";
                default: return "Inauspicious";
            }
        }

        private static string ChoghadiyaHi(string name)
        {
            switch (name)
            {
                case "Amrit": return "अमृत";
                case "Shubh": return "शुभ";
                case "Labh": return "लाभ";
                case "Char": return "चर";
                case "Udveg": return "उद्वेग";
                case "Rog": return "रोग";
                case "Kaal": return "काल";
                default: return name;
            }
        }

        // ------------------------------------------------------------------
        // Main entry
        // ------------------------------------------------------------------

        /// <summary>
        /// Ek din ka Panchang. date = civil date (local), lat/lon decimal degrees (East +), tz = hours (IST 5.5).
        /// nowUtc sirf Choghadiya "NOW" marker ke liye (default DateTime.UtcNow).
        /// </summary>
        public static PanchangResult Compute(DateTime date, double lat, double lon, double tz, string placeName = null, DateTime? nowUtc = null)
        {
            IPanchangSky sky = VedicSky.Instance;
            DateTime day = date.Date;
            var ctx = new Ctx { Day = day, Tz = tz, Sky = sky };

            // Local midnight ka JD (UT)
            double jdMidnightUt = sky.JulianDayUt(day.Year, day.Month, day.Day, 0.0) - tz / 24.0;

            // 1. Sunrise / Sunset / agla Sunrise (upper limb + refraction)
            double sunrise = RequireEvent(sky.NextSunEvent(jdMidnightUt, true, lon, lat), "Sunrise");
            double sunset = RequireEvent(sky.NextSunEvent(sunrise, false, lon, lat), "Sunset");
            double nextSunrise = RequireEvent(sky.NextSunEvent(sunset, true, lon, lat), "Next sunrise");

            // 2. Moonrise / Moonset — sunrise ke baad ka pehla event
            double? moonrise = sky.NextMoonEvent(sunrise, true, lon, lat);
            double? moonset = sky.NextMoonEvent(sunrise, false, lon, lat);

            int vaar = (int)day.DayOfWeek; // 0 = Sunday (civil weekday)

            var res = new PanchangResult
            {
                Date = day,
                PlaceName = placeName ?? string.Empty,
                Latitude = lat,
                Longitude = lon,
                TimeZone = tz,
                VaarNumber = vaar + 1,
                VaarName = VaarEn[vaar],
                VaarNameHi = VaarHi[vaar],
                VaarLord = VaarLord[vaar],
                Sunrise = ctx.Time(sunrise),
                Sunset = ctx.Time(sunset),
                NextSunrise = ctx.Time(nextSunrise),
                Moonrise = moonrise.HasValue ? ctx.Time(moonrise.Value) : null,
                Moonset = moonset.HasValue ? ctx.Time(moonset.Value) : null
            };

            res.Engine = sky.Name;
            res.Ayanamsa = sky.Ayanamsa(sunrise);
            res.AyanamsaText = FormatDms(res.Ayanamsa);

            // 3-6. Angas: Tithi, Nakshatra, Yoga, Karana (sunrise -> next sunrise window)
            var tithis = CollectSpans(jd => Elongation(sky, jd), 12.0, 30, sunrise, nextSunrise);
            res.Tithi = MakeTithi(ctx, tithis[0]);
            res.NextTithi = MakeTithi(ctx, tithis[1]);

            var naks = CollectSpans(jd => MoonLon(sky, jd), Seg27, 27, sunrise, nextSunrise);
            res.Nakshatra = MakeNakshatra(ctx, naks[0], PadaAt(sky, sunrise));
            res.NextNakshatra = MakeNakshatra(ctx, naks[1], 1);

            var yogas = CollectSpans(jd => YogaSum(sky, jd), Seg27, 27, sunrise, nextSunrise);
            res.Yoga = MakeYoga(ctx, yogas[0]);
            res.NextYoga = MakeYoga(ctx, yogas[1]);

            var karanas = CollectSpans(jd => Elongation(sky, jd), 6.0, 60, sunrise, nextSunrise);
            foreach (var k in karanas)
            {
                if (k.StartJd >= nextSunrise) break;
                res.Karanas.Add(new AngaSpan
                {
                    Number = k.Number,
                    Name = KaranaName(k.Number),
                    NameHi = KaranaNameHi(k.Number),
                    Start = ctx.Time(k.StartJd),
                    End = ctx.Time(k.EndJd)
                });
            }

            // 7. Sun / Moon rashi (nirayana, sunrise par)
            res.SunRashi = MakeRashi(SunLon(sky, sunrise));
            res.MoonRashi = MakeRashi(MoonLon(sky, sunrise));

            // 8. Dinmaan / Ratrimaan / Ghatyadi
            double dinDays = sunset - sunrise;
            double ratriDays = nextSunrise - sunset;
            res.DinmaanHours = dinDays * 24.0;
            res.DinmaanText = FormatHms(dinDays * 24.0);
            res.RatrimaanText = FormatHms(ratriDays * 24.0);
            res.DinmaanGhatyadi = FormatGhatyadi(dinDays * 86400.0);
            res.RatrimaanGhatyadi = FormatGhatyadi(ratriDays * 86400.0);

            // NOW marker ke liye current JD (UT)
            DateTime n = (nowUtc ?? DateTime.UtcNow);
            double nowJd = sky.JulianDayUt(n.Year, n.Month, n.Day, n.TimeOfDay.TotalHours);

            // 9. Rahu / Yamaganda / Gulika — ek bhaag = dinmaan / 8
            double part = dinDays / 8.0;
            res.RahuKaal = MakeWindow(ctx, "Rahu Kaal", "राहु काल", sunrise + (RahuBhaag[vaar] - 1) * part, part, false, "Inauspicious", nowJd);
            res.Yamaganda = MakeWindow(ctx, "Yamaganda", "यमगण्ड", sunrise + (YamagandaBhaag[vaar] - 1) * part, part, false, "Inauspicious", nowJd);
            res.Gulika = MakeWindow(ctx, "Gulika Kaal", "गुलिक काल", sunrise + (GulikaBhaag[vaar] - 1) * part, part, false, "Inauspicious", nowJd);

            // 10. Abhijit = 15 din-muhurta me 8th; Budhvaar ko shubh nahi maana jaata
            double muhurta = dinDays / 15.0;
            bool wed = vaar == 3;
            res.Abhijit = MakeWindow(ctx, "Abhijit", "अभिजित", sunrise + 7 * muhurta, muhurta, !wed, wed ? "Inauspicious" : "Good", nowJd);
            // Bramha Muhurta = sunrise se 96 min pehle se 48 min pehle tak
            res.BrahmaMuhurta = MakeWindow(ctx, "Brahma Muhurta", "ब्रह्म मुहूर्त", sunrise - 96.0 / 1440.0, 48.0 / 1440.0, true, "Good", nowJd);

            // 11. Choghadiya — din aur raat ke 8-8 hisse
            double dayPart = dinDays / 8.0;
            double nightPart = ratriDays / 8.0;
            for (int i = 0; i < 8; i++)
            {
                string dn = DayChoghadiyaSeq[vaar][i];
                string q = ChoghadiyaQuality(dn);
                res.DayChoghadiya.Add(MakeWindow(ctx, dn, ChoghadiyaHi(dn), sunrise + i * dayPart, dayPart, q == "Good", q, nowJd));
                string nn = NightChoghadiyaSeq[vaar][i];
                string nq = ChoghadiyaQuality(nn);
                res.NightChoghadiya.Add(MakeWindow(ctx, nn, ChoghadiyaHi(nn), sunset + i * nightPart, nightPart, nq == "Good", nq, nowJd));
            }

            // 12. Maas + Samvat
            FillMaasAndSamvat(sky, res, sunrise, res.Tithi.Number);

            // 13. Hora, Durmuhurta, Varjyam, Amrit, Nishita, Godhuli, Disha Shool
            FillDrikSections(sky, ctx, res, vaar, sunrise, sunset, nextSunrise, dinDays, ratriDays, nowJd);

            return res;
        }

        /// <summary>
        /// Cached result ke "NOW" flags dobara set karo (cache 6 ghante tak rehta hai, current time badalta rehta hai).
        /// </summary>
        public static void RefreshNow(PanchangResult r, DateTime nowUtc)
        {
            if (r == null) return;
            double nowJd = SkyTime.JulianDayUt(nowUtc.Year, nowUtc.Month, nowUtc.Day, nowUtc.TimeOfDay.TotalHours);
            foreach (var w in new[] { r.RahuKaal, r.Yamaganda, r.Gulika, r.Abhijit, r.BrahmaMuhurta }) MarkNow(w, nowJd);
            foreach (var w in r.DayChoghadiya) MarkNow(w, nowJd);
            foreach (var w in r.NightChoghadiya) MarkNow(w, nowJd);
            foreach (var w in r.DayHora) MarkNow(w, nowJd);
            foreach (var w in r.NightHora) MarkNow(w, nowJd);
            foreach (var w in r.Durmuhurta) MarkNow(w, nowJd);
            foreach (var w in r.Varjyam) MarkNow(w, nowJd);
            foreach (var w in r.AmritKalam) MarkNow(w, nowJd);
            MarkNow(r.Nishita, nowJd);
            MarkNow(r.Godhuli, nowJd);
        }

        private static void MarkNow(TimeWindow w, double nowJd)
        {
            if (w == null || w.Start == null || w.End == null) return;
            w.IsNow = nowJd >= w.Start.JdUt && nowJd < w.End.JdUt;
        }

        // Hora lords: Sun, Venus, Mercury, Moon, Saturn, Jupiter, Mars.
        // Weekday lord ka index isi order mein (Sun=0 .. Sat=6).
        private static readonly int[] HoraLordIndex = { 0, 3, 6, 2, 5, 1, 4 };
        private static readonly string[] HoraEn = { "Sun", "Venus", "Mercury", "Moon", "Saturn", "Jupiter", "Mars" };
        private static readonly string[] HoraHi = { "सूर्य", "शुक्र", "बुध", "चन्द्र", "शनि", "गुरु", "मंगल" };

        // Din ke 15 muhurta mein Durmuhurta (1-based). Drik daytime table.
        private static readonly int[][] DurmuhurtaSlots =
        {
            new[] { 14 },
            new[] { 8, 12 },
            new[] { 4, 10 },
            new[] { 8 },
            new[] { 6, 12 },
            new[] { 4, 9 },
            new[] { 1, 2, 7, 8 }
        };

        // Nakshatra ke 60 ghati mein Varjyam / Amrit ka start. Dono ki lambai 4 ghati (Drik / Prashnamarga).
        // Mula varjyam 56: almanac wala value (kuch granth 20 likhte hain).
        private static readonly double[] VarjyamGhati =
        {
            50, 24, 30, 40, 14, 21, 30, 20, 32, 30, 20, 18, 21, 20, 14, 14, 10, 14, 56, 24, 20, 10, 10, 18, 16, 24, 30
        };
        private static readonly double[] AmritGhati =
        {
            42, 48, 54, 52, 38, 45, 54, 44, 56, 54, 44, 42, 45, 44, 38, 38, 34, 38, 44, 48, 44, 34, 34, 42, 40, 48, 54
        };

        private static readonly string[] DishaEn = { "West", "East", "North", "North", "South", "West", "East" };
        private static readonly string[] DishaHi = { "पश्चिम", "पूर्व", "उत्तर", "उत्तर", "दक्षिण", "पश्चिम", "पूर्व" };

        private static void FillDrikSections(IPanchangSky sky, Ctx ctx, PanchangResult res, int vaar, double sunrise, double sunset, double nextSunrise, double dinDays, double ratriDays, double nowJd)
        {
            int lord0 = HoraLordIndex[vaar];
            double dayHora = dinDays / 12.0;
            double nightHora = ratriDays / 12.0;
            for (int i = 0; i < 12; i++)
            {
                int d = (lord0 + i) % 7;
                int n = (lord0 + 12 + i) % 7;
                res.DayHora.Add(MakeWindow(ctx, HoraEn[d], HoraHi[d], sunrise + i * dayHora, dayHora, true, "Hora", nowJd));
                res.NightHora.Add(MakeWindow(ctx, HoraEn[n], HoraHi[n], sunset + i * nightHora, nightHora, true, "Hora", nowJd));
            }

            double muhurta = dinDays / 15.0;
            foreach (int slot in DurmuhurtaSlots[vaar])
            {
                res.Durmuhurta.Add(MakeWindow(ctx, "Durmuhurta", "दुर्मुहूर्त", sunrise + (slot - 1) * muhurta, muhurta, false, "Inauspicious", nowJd));
            }

            double nightMuhurta = ratriDays / 15.0;
            res.Nishita = MakeWindow(ctx, "Nishita", "निशीथ", sunset + 7 * nightMuhurta, nightMuhurta, true, "Auspicious", nowJd);
            res.Godhuli = MakeWindow(ctx, "Godhuli", "गोधूलि", sunset, 24.0 / 1440.0, true, "Auspicious", nowJd);
            res.DishaShool = DishaEn[vaar];
            res.DishaShoolHi = DishaHi[vaar];

            var naks = CollectSpans(jd => MoonLon(sky, jd), Seg27, 27, sunrise - 0.05, nextSunrise + 0.05);
            foreach (var s in naks)
            {
                if (s.EndJd <= sunrise || s.StartJd >= nextSunrise) continue;
                double dur = s.EndJd - s.StartJd;
                if (dur <= 0) continue;
                int idx = s.Number - 1;
                AddGhatiWindow(ctx, res.Varjyam, "Varjyam", "वर्ज्यम्", s, VarjyamGhati[idx], sunrise, nextSunrise, false, nowJd);
                AddGhatiWindow(ctx, res.AmritKalam, "Amrit Kalam", "अमृत काल", s, AmritGhati[idx], sunrise, nextSunrise, true, nowJd);
            }
        }

        /// <summary>Nakshatra ke 60 ghati par 4 ghati ki khidki, phir panchang din (sunrise..next sunrise) tak kaat do.</summary>
        private static void AddGhatiWindow(Ctx ctx, List<TimeWindow> list, string name, string nameHi, RawSpan span, double startGhati, double winStart, double winEnd, bool good, double nowJd)
        {
            double dur = span.EndJd - span.StartJd;
            double a = span.StartJd + (startGhati / 60.0) * dur;
            double b = a + (4.0 / 60.0) * dur;
            if (b > span.EndJd) b = span.EndJd;
            double c0 = a > winStart ? a : winStart;
            double c1 = b < winEnd ? b : winEnd;
            if (c1 - c0 < 30.0 / 86400.0) return;
            list.Add(MakeWindow(ctx, name, nameHi, c0, c1 - c0, good, good ? "Auspicious" : "Inauspicious", nowJd));
        }

        // ------------------------------------------------------------------
        // Longitudes (sidereal Lahiri)
        // ------------------------------------------------------------------

        private static double SunLon(IPanchangSky sky, double jd) { return sky.SunSidereal(jd); }
        private static double MoonLon(IPanchangSky sky, double jd) { return sky.MoonSidereal(jd); }
        private static double Elongation(IPanchangSky sky, double jd) { return Normalize360(MoonLon(sky, jd) - SunLon(sky, jd)); }
        private static double YogaSum(IPanchangSky sky, double jd) { return Normalize360(SunLon(sky, jd) + MoonLon(sky, jd)); }

        private static int PadaAt(IPanchangSky sky, double jd)
        {
            double m = MoonLon(sky, jd);
            int pada = (int)Math.Floor((m % Seg27) / (Seg27 / 4.0)) + 1;
            return Math.Min(Math.Max(pada, 1), 4);
        }

        // ------------------------------------------------------------------
        // Boundary search (1-hour step bracket + 1-second bisection)
        // ------------------------------------------------------------------

        private sealed class RawSpan
        {
            public int Number;
            public double StartJd;
            public double EndJd;
        }

        /// <summary>
        /// Window [jdFrom, jdTo) me aane wale sab spans + kam se kam 2 (taaki "Next" hamesha mile).
        /// angleFn time ke saath badhta hai (Moon fast hai), isliye forward = next boundary.
        /// </summary>
        private static List<RawSpan> CollectSpans(Func<double, double> angleFn, double seg, int count, double jdFrom, double jdTo)
        {
            var list = new List<RawSpan>();
            double a = angleFn(jdFrom);
            int idx = (int)Math.Floor(a / seg);
            if (idx >= count) idx = count - 1;

            double start = FindCrossing(angleFn, idx * seg, jdFrom, false);
            double end = FindCrossing(angleFn, (idx + 1) * seg, jdFrom, true);
            list.Add(new RawSpan { Number = idx + 1, StartJd = start, EndJd = end });

            while (list.Count < 2 || end < jdTo)
            {
                idx = (idx + 1) % count;
                start = end;
                end = FindCrossing(angleFn, (idx + 1) * seg, start + OneSecond, true);
                list.Add(new RawSpan { Number = idx + 1, StartJd = start, EndJd = end });
                if (list.Count > 12) break; // safety (karana max ~5 per din)
            }
            return list;
        }

        /// <summary>
        /// Wo JD jab angleFn(jd) target ko cross kare. forward=true => aage, false => peeche.
        /// Residual Normalize180(angle - target) se 360 wrap-around safe hai.
        /// </summary>
        private static double FindCrossing(Func<double, double> angleFn, double target, double jdFrom, bool forward)
        {
            Func<double, double> r = jd => Normalize180(angleFn(jd) - target);

            double prev = jdFrom;
            double rPrev = r(prev);
            for (int i = 1; i <= MaxSearchHours; i++)
            {
                double cur = forward ? jdFrom + i * OneHour : jdFrom - i * OneHour;
                double rCur = r(cur);
                if (forward && rPrev < 0 && rCur >= 0)
                    return Bisect(r, prev, cur);
                if (!forward && rPrev >= 0 && rCur < 0)
                    return Bisect(r, cur, prev);
                prev = cur;
                rPrev = rCur;
            }
            throw new InvalidOperationException("Boundary " + target.ToString("F2", CultureInfo.InvariantCulture) + "° " + MaxSearchHours + " ghante me nahi mili.");
        }

        /// <summary>lo par residual &lt; 0, hi par &gt;= 0. Gap 1 second se kam hone tak half karo.</summary>
        private static double Bisect(Func<double, double> r, double lo, double hi)
        {
            while (hi - lo > OneSecond)
            {
                double mid = 0.5 * (lo + hi);
                if (r(mid) < 0) lo = mid; else hi = mid;
            }
            return 0.5 * (lo + hi);
        }

        /// <summary>Amavasya (Moon-Sun elongation = 0) — Newton iteration with relative speed.</summary>
        private static double FindNewMoon(IPanchangSky sky, double jdGuess)
        {
            double jd = jdGuess;
            for (int i = 0; i < 30; i++)
            {
                double diff = Normalize180(MoonLon(sky, jd) - SunLon(sky, jd));
                double speed = sky.MoonSpeedDegPerDay(jd) - sky.SunSpeedDegPerDay(jd);
                if (speed <= 0) speed = 12.19;
                double step = diff / speed;
                jd -= step;
                if (Math.Abs(step) < OneSecond) break;
            }
            return jd;
        }

        // ------------------------------------------------------------------
        // Maas / Samvat
        // ------------------------------------------------------------------

        private static void FillMaasAndSamvat(IPanchangSky sky, PanchangResult res, double sunrise, int tithiAtSunrise)
        {
            double elong = Elongation(sky, sunrise);
            double prevNm = FindNewMoon(sky, sunrise - elong / 12.19);
            if (prevNm > sunrise) prevNm = FindNewMoon(sky, prevNm - 29.53);
            double nextNm = FindNewMoon(sky, prevNm + 29.53);

            int r1 = (int)Math.Floor(SunLon(sky, prevNm) / 30.0) % 12;
            int r2 = (int)Math.Floor(SunLon(sky, nextNm) / 30.0) % 12;

            // Amanta month: Amavasya par Sun ki rashi + 1 (0 = Chaitra). Rashi same rahe => koi sankranti nahi => Adhik.
            int amanta = (r1 + 1) % 12;
            bool adhik = r1 == r2;
            res.IsAdhikMaas = adhik;
            res.AmantaMaas = (adhik ? "Adhik " : string.Empty) + MaasEn[amanta];

            // Purnimanta: Krishna paksha me agla naam
            int purni = tithiAtSunrise > 15 ? (amanta + 1) % 12 : amanta;
            res.PurnimantaMaas = (adhik ? "Adhik " : string.Empty) + MaasEn[purni];

            // Samvat: Chaitra Shukla Pratipada se pehle (Jan-Apr me Pausha/Magha/Phalguna) purana saal
            int year = res.Date.Year;
            bool beforeChaitra = res.Date.Month <= 4 && amanta >= 9;
            res.VikramSamvat = year + (beforeChaitra ? 56 : 57);
            res.ShakaSamvat = year - (beforeChaitra ? 79 : 78);
        }

        // ------------------------------------------------------------------
        // Builders
        // ------------------------------------------------------------------

        private sealed class Ctx
        {
            public DateTime Day;
            public double Tz;
            public IPanchangSky Sky;

            /// <summary>JD (UT) -> local time + text + Prev/Next label (requested date ke relative).</summary>
            public PanchangTime Time(double jdUt)
            {
                DateTime local = Sky.ToUtc(jdUt + Tz / 24.0);
                DateTime rounded = local.AddSeconds(30);
                rounded = new DateTime(rounded.Year, rounded.Month, rounded.Day, rounded.Hour, rounded.Minute, 0);
                string label = rounded.Date > Day ? "Next" : (rounded.Date < Day ? "Prev" : string.Empty);
                string text = rounded.ToString("hh:mm tt", CultureInfo.InvariantCulture);
                return new PanchangTime
                {
                    Local = local,
                    JdUt = jdUt,
                    Text = text,
                    DayLabel = label,
                    Display = label.Length == 0 ? text : text + ", " + label,
                    HourOfDay = (local - Day).TotalHours
                };
            }
        }

        private static double RequireEvent(double? jd, string what)
        {
            if (!jd.HasValue)
                throw new InvalidOperationException(what + " is location par nahi hota (circumpolar).");
            return jd.Value;
        }

        private static AngaSpan MakeTithi(Ctx ctx, RawSpan s)
        {
            return new AngaSpan
            {
                Number = s.Number,
                Name = TithiName(s.Number),
                NameHi = TithiNameHi(s.Number),
                Paksha = PakshaOf(s.Number),
                Start = ctx.Time(s.StartJd),
                End = ctx.Time(s.EndJd)
            };
        }

        private static AngaSpan MakeNakshatra(Ctx ctx, RawSpan s, int pada)
        {
            return new AngaSpan
            {
                Number = s.Number,
                Name = NakshatraEn[s.Number - 1],
                NameHi = NakshatraHi[s.Number - 1],
                Pada = pada,
                Lord = NakshatraLords[(s.Number - 1) % 9],
                Start = ctx.Time(s.StartJd),
                End = ctx.Time(s.EndJd)
            };
        }

        private static AngaSpan MakeYoga(Ctx ctx, RawSpan s)
        {
            return new AngaSpan
            {
                Number = s.Number,
                Name = YogaEn[s.Number - 1],
                NameHi = YogaHi[s.Number - 1],
                Start = ctx.Time(s.StartJd),
                End = ctx.Time(s.EndJd)
            };
        }

        private static RashiInfo MakeRashi(double lon)
        {
            int r = (int)Math.Floor(lon / 30.0) % 12;
            return new RashiInfo
            {
                Number = r + 1,
                Name = RashiEn[r] + " (" + RashiSa[r] + ")",
                NameHi = RashiHi[r],
                Longitude = lon
            };
        }

        private static TimeWindow MakeWindow(Ctx ctx, string name, string nameHi, double startJd, double lengthDays, bool good, string quality, double nowJd)
        {
            double endJd = startJd + lengthDays;
            return new TimeWindow
            {
                Name = name,
                NameHi = nameHi,
                Start = ctx.Time(startJd),
                End = ctx.Time(endJd),
                IsAuspicious = good,
                Quality = quality,
                IsNow = nowJd >= startJd && nowJd < endJd
            };
        }

        // ------------------------------------------------------------------
        // Formatting
        // ------------------------------------------------------------------

        private static string FormatHms(double hours)
        {
            long secs = (long)Math.Round(hours * 3600.0);
            return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00}", secs / 3600, (secs % 3600) / 60, secs % 60);
        }

        /// <summary>Seconds -> Ghati:Pala:Vipala (1 ghati = 1440 sec).</summary>
        private static string FormatGhatyadi(double seconds)
        {
            double g = seconds / 1440.0;
            int ghati = (int)Math.Floor(g);
            double p = (g - ghati) * 60.0;
            int pala = (int)Math.Floor(p);
            int vipala = (int)Math.Floor((p - pala) * 60.0);
            return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00}", ghati, pala, vipala);
        }

        private static string FormatDms(double deg)
        {
            int d = (int)Math.Floor(deg);
            double mFull = (deg - d) * 60.0;
            int m = (int)Math.Floor(mFull);
            int s = (int)Math.Round((mFull - m) * 60.0);
            if (s == 60) { s = 0; m++; }
            if (m == 60) { m = 0; d++; }
            return string.Format(CultureInfo.InvariantCulture, "{0}° {1:00}' {2:00}\"", d, m, s);
        }
    }
}
