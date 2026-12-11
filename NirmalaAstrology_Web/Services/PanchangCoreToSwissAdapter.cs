using System;
using System.Collections.Generic;
using System.Globalization;
using Core.Calculations.Swiss;
using PanchangCore;
using PcPanchang = PanchangCore.PanchangResult;
using PcChoghadiya = PanchangCore.ChoghadiyaSlot;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Maps PanchangCore daily result into the existing Swiss.PanchangResult view/API DTO.
    /// </summary>
    public static class PanchangCoreToSwissAdapter
    {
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

        private static readonly string[] RashiEn = { "Aries", "Taurus", "Gemini", "Cancer", "Leo", "Virgo", "Libra", "Scorpio", "Sagittarius", "Capricorn", "Aquarius", "Pisces" };
        private static readonly string[] RashiHi = { "मेष", "वृषभ", "मिथुन", "कर्क", "सिंह", "कन्या", "तुला", "वृश्चिक", "धनु", "मकर", "कुम्भ", "मीन" };

        private static readonly Dictionary<string, string> ChoghadiyaHi = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Udvega", "उद्वेग" }, { "Udveg", "उद्वेग" },
            { "Chara", "चर" }, { "Char", "चर" },
            { "Labha", "लाभ" }, { "Labh", "लाभ" },
            { "Amrita", "अमृत" }, { "Amrit", "अमृत" },
            { "Kaal", "काल" }, { "Kala", "काल" },
            { "Shubha", "शुभ" }, { "Shubh", "शुभ" },
            { "Roga", "रोग" }, { "Rog", "रोग" }
        };

        public static Core.Calculations.Swiss.PanchangResult ToSwiss(
            PcPanchang src,
            string placeName,
            DateTime? nowLocal = null)
        {
            if (src == null)
            {
                throw new ArgumentNullException("src");
            }

            DateTime day = src.Date.Date;
            double tz = src.UtcOffsetHours;
            int vaar = (int)src.Weekday; // Sunday=0

            var r = new Core.Calculations.Swiss.PanchangResult
            {
                Date = day,
                PlaceName = placeName ?? string.Empty,
                Latitude = src.Latitude,
                Longitude = src.Longitude,
                TimeZone = tz,
                Engine = "PanchangCore (JPL DE)",
                VaarNumber = vaar + 1,
                VaarName = VaarEn[vaar],
                VaarNameHi = VaarHi[vaar],
                VaarLord = VaarLord[vaar],
                Ayanamsa = src.Ayanamsa,
                AyanamsaText = FormatDeg(src.Ayanamsa),
                Sunrise = ToTime(src.Sunrise, day, tz),
                Sunset = ToTime(src.Sunset, day, tz),
                NextSunrise = ToTime(src.NextSunrise, day, tz),
                Moonrise = src.Moonrise.HasValue ? ToTime(src.Moonrise.Value, day, tz) : null,
                Moonset = src.Moonset.HasValue ? ToTime(src.Moonset.Value, day, tz) : null,
                Tithi = ToAngaTithi(src.Tithi, day, tz),
                NextTithi = NextTithiSpan(src.Tithi, day, tz),
                Nakshatra = ToAngaNak(src.Nakshatra, day, tz),
                NextNakshatra = NextNakSpan(src.Nakshatra, day, tz),
                Yoga = ToAngaYoga(src.Yoga, day, tz),
                NextYoga = NextYogaSpan(src.Yoga, day, tz),
                SunRashi = ToRashi(src.SunSign, src.SunSiderealLongitude),
                MoonRashi = ToRashi(src.MoonSign, src.MoonSiderealLongitude),
                DinmaanHours = src.DayLength.TotalHours,
                DinmaanText = FormatHm(src.DayLength),
                RatrimaanText = FormatHm(TimeSpan.FromHours(24.0) - src.DayLength),
                DinmaanGhatyadi = src.Dinman,
                RatrimaanGhatyadi = string.Empty,
                Abhijit = ToWindow("Abhijit", "अभिजीत", src.Abhijit, day, tz, src.AbhijitApplicable),
                BrahmaMuhurta = Brahma(src.Sunrise, day, tz),
                RahuKaal = ToWindow("Rahu Kaal", "राहुकाल", src.RahuKaal, day, tz, false),
                Yamaganda = ToWindow("Yamaganda", "यमगण्ड", src.Yamaganda, day, tz, false),
                Gulika = ToWindow("Gulika", "गुलिक", src.GulikaKaal, day, tz, false),
                AmantaMaas = src.AmantaMonth ?? string.Empty,
                PurnimantaMaas = src.PurnimantaMonth ?? string.Empty,
                IsAdhikMaas = src.IsAdhikaMonth,
                VikramSamvat = src.VikramSamvat,
                ShakaSamvat = src.ShakaSamvat
            };

            if (src.Karanas != null)
            {
                foreach (var k in src.Karanas)
                {
                    r.Karanas.Add(new AngaSpan
                    {
                        Number = k.Number,
                        Name = k.Name,
                        NameHi = k.Name,
                        Start = ToTime(k.Start, day, tz),
                        End = ToTime(k.End, day, tz)
                    });
                }
            }

            AddChoghadiya(r.DayChoghadiya, src.DayChoghadiya, day, tz);
            AddChoghadiya(r.NightChoghadiya, src.NightChoghadiya, day, tz);

            if (nowLocal.HasValue)
            {
                PanchangService.RefreshNow(r, nowLocal.Value.ToUniversalTime());
            }

            return r;
        }

        public static List<PanchangEvent> ToEvents(IEnumerable<PlanetEvent> events)
        {
            var list = new List<PanchangEvent>();
            if (events == null)
            {
                return list;
            }
            foreach (var e in events)
            {
                string kind = e.Category ?? string.Empty;
                if (string.Equals(kind, "Sankranti", StringComparison.OrdinalIgnoreCase))
                {
                    kind = "Sankranti";
                }
                else if (string.Equals(kind, "Vakri", StringComparison.OrdinalIgnoreCase))
                {
                    kind = "Vakri";
                }
                else if (string.Equals(kind, "Margi", StringComparison.OrdinalIgnoreCase))
                {
                    kind = "Margi";
                }
                else if (string.Equals(kind, "Asta", StringComparison.OrdinalIgnoreCase))
                {
                    kind = "Asta";
                }
                else if (string.Equals(kind, "Uday", StringComparison.OrdinalIgnoreCase))
                {
                    kind = "Uday";
                }

                list.Add(new PanchangEvent
                {
                    Local = e.Time,
                    Kind = kind,
                    Planet = e.Planet ?? string.Empty,
                    Rashi = string.Empty,
                    Title = string.IsNullOrEmpty(e.Title) ? (e.Detail ?? kind) : e.Title
                });
            }
            list.Sort((a, b) => a.Local.CompareTo(b.Local));
            return list;
        }

        private static void AddChoghadiya(List<TimeWindow> dest, List<PcChoghadiya> src, DateTime day, double tz)
        {
            if (src == null)
            {
                return;
            }
            foreach (var s in src)
            {
                string hi;
                if (!ChoghadiyaHi.TryGetValue(s.Name ?? string.Empty, out hi))
                {
                    hi = s.Name ?? string.Empty;
                }
                bool good = string.Equals(s.Nature, "Good", StringComparison.OrdinalIgnoreCase);
                dest.Add(new TimeWindow
                {
                    Name = s.Name,
                    NameHi = hi,
                    Start = ToTime(s.Start, day, tz),
                    End = ToTime(s.End, day, tz),
                    IsAuspicious = good,
                    Quality = s.Nature ?? string.Empty
                });
            }
        }

        private static TimeWindow Brahma(DateTime sunrise, DateTime day, double tz)
        {
            return new TimeWindow
            {
                Name = "Brahma Muhurta",
                NameHi = "ब्रह्म मुहूर्त",
                Start = ToTime(sunrise.AddMinutes(-96), day, tz),
                End = ToTime(sunrise.AddMinutes(-48), day, tz),
                IsAuspicious = true,
                Quality = "Auspicious"
            };
        }

        private static TimeWindow ToWindow(string name, string nameHi, TimeRange range, DateTime day, double tz, bool auspicious)
        {
            if (range == null)
            {
                return new TimeWindow { Name = name, NameHi = nameHi };
            }
            return new TimeWindow
            {
                Name = name,
                NameHi = nameHi,
                Start = ToTime(range.Start, day, tz),
                End = ToTime(range.End, day, tz),
                IsAuspicious = auspicious,
                Quality = auspicious ? "Auspicious" : "Inauspicious"
            };
        }

        private static AngaSpan ToAngaTithi(TithiInfo t, DateTime day, double tz)
        {
            if (t == null)
            {
                return null;
            }
            int idx = TithiDisplayIndex(t.Number);
            return new AngaSpan
            {
                Number = t.Number,
                Name = t.Name,
                NameHi = TithiHi[idx],
                Paksha = t.Paksha,
                Start = ToTime(t.Start, day, tz),
                End = ToTime(t.End, day, tz)
            };
        }

        private static AngaSpan NextTithiSpan(TithiInfo t, DateTime day, double tz)
        {
            if (t == null)
            {
                return null;
            }
            int nextNum = t.Number >= 30 ? 1 : t.Number + 1;
            int idx = TithiDisplayIndex(nextNum);
            return new AngaSpan
            {
                Number = nextNum,
                Name = string.IsNullOrEmpty(t.NextName) ? TithiEn[idx] : t.NextName,
                NameHi = TithiHi[idx],
                Paksha = nextNum > 15 ? "Krishna" : "Shukla",
                Start = ToTime(t.End, day, tz),
                End = ToTime(t.End.AddHours(24), day, tz)
            };
        }

        private static AngaSpan ToAngaNak(NakshatraInfo n, DateTime day, double tz)
        {
            if (n == null)
            {
                return null;
            }
            int idx = Math.Max(0, Math.Min(26, n.Number - 1));
            return new AngaSpan
            {
                Number = n.Number,
                Name = n.Name,
                NameHi = NakshatraHi[idx],
                Pada = n.Pada,
                Lord = n.Lord,
                Start = ToTime(n.Start, day, tz),
                End = ToTime(n.End, day, tz)
            };
        }

        private static AngaSpan NextNakSpan(NakshatraInfo n, DateTime day, double tz)
        {
            if (n == null)
            {
                return null;
            }
            int nextNum = n.Number >= 27 ? 1 : n.Number + 1;
            int idx = Math.Max(0, Math.Min(26, nextNum - 1));
            return new AngaSpan
            {
                Number = nextNum,
                Name = string.IsNullOrEmpty(n.NextName) ? NakshatraEn[idx] : n.NextName,
                NameHi = NakshatraHi[idx],
                Start = ToTime(n.End, day, tz),
                End = ToTime(n.End.AddHours(24), day, tz)
            };
        }

        private static AngaSpan ToAngaYoga(YogaInfo y, DateTime day, double tz)
        {
            if (y == null)
            {
                return null;
            }
            int idx = Math.Max(0, Math.Min(26, y.Number - 1));
            return new AngaSpan
            {
                Number = y.Number,
                Name = y.Name,
                NameHi = YogaHi[idx],
                Start = ToTime(y.Start, day, tz),
                End = ToTime(y.End, day, tz)
            };
        }

        private static AngaSpan NextYogaSpan(YogaInfo y, DateTime day, double tz)
        {
            if (y == null)
            {
                return null;
            }
            int nextNum = y.Number >= 27 ? 1 : y.Number + 1;
            int idx = Math.Max(0, Math.Min(26, nextNum - 1));
            return new AngaSpan
            {
                Number = nextNum,
                Name = string.IsNullOrEmpty(y.NextName) ? YogaEn[idx] : y.NextName,
                NameHi = YogaHi[idx],
                Start = ToTime(y.End, day, tz),
                End = ToTime(y.End.AddHours(24), day, tz)
            };
        }

        private static RashiInfo ToRashi(string name, double lon)
        {
            int num = ((int)Math.Floor(TimeScale.Norm360(lon) / 30.0) % 12) + 1;
            int idx = num - 1;
            return new RashiInfo
            {
                Number = num,
                Name = string.IsNullOrEmpty(name) ? RashiEn[idx] : name,
                NameHi = RashiHi[idx],
                Longitude = lon
            };
        }

        private static PanchangTime ToTime(DateTime local, DateTime requestedDay, double tz)
        {
            double hourOfDay = (local - requestedDay.Date).TotalHours;
            string dayLabel = "";
            if (local.Date < requestedDay.Date)
            {
                dayLabel = "Prev";
            }
            else if (local.Date > requestedDay.Date)
            {
                dayLabel = "Next";
            }

            double jdUt = TimeScale.ToJd(local) - tz / 24.0;
            string text = local.ToString("h:mm tt", CultureInfo.InvariantCulture);
            string display = string.IsNullOrEmpty(dayLabel) ? text : (text + ", " + dayLabel);
            return new PanchangTime
            {
                Local = local,
                JdUt = jdUt,
                Text = text,
                DayLabel = dayLabel,
                Display = display,
                HourOfDay = hourOfDay
            };
        }

        private static int TithiDisplayIndex(int number)
        {
            // 1..14,15(Purnima),16..29,30(Amavasya) → table 0..15
            if (number <= 0)
            {
                return 0;
            }
            if (number == 15)
            {
                return 14;
            }
            if (number == 30)
            {
                return 15;
            }
            if (number > 15)
            {
                return Math.Min(13, number - 16);
            }
            return Math.Min(13, number - 1);
        }

        private static string FormatDeg(double deg)
        {
            int d = (int)Math.Floor(deg);
            double mf = (deg - d) * 60.0;
            int m = (int)Math.Floor(mf);
            int s = (int)Math.Round((mf - m) * 60.0);
            return string.Format(CultureInfo.InvariantCulture, "{0}° {1:00}' {2:00}\"", d, m, s);
        }

        private static string FormatHm(TimeSpan ts)
        {
            int h = (int)Math.Floor(ts.TotalHours);
            int m = ts.Minutes;
            return string.Format(CultureInfo.InvariantCulture, "{0}h {1:00}m", h, m);
        }
    }
}
