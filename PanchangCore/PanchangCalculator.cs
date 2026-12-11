using System;
using System.Collections.Generic;

namespace PanchangCore
{
    /// <summary>
    /// Daily Panchang for a date + latitude/longitude. Thread-safe; create once and reuse.
    /// <code>
    /// var calc = PanchangCalculator.Create(@"C:\ephe\de440s.bsp");
    /// PanchangResult r = calc.Calculate(new DateTime(2026,12,1), 28.6139, 77.2090, 5.5);
    /// </code>
    /// </summary>
    public sealed class PanchangCalculator
    {
        private const double SunRadiusKm = 696000.0;
        private const double MoonRadiusKm = 1737.4;
        private const double RefractionDeg = 0.5597;            // horizon refraction, calibrated to Swiss Ephemeris default (1013.25 mbar, 15 C)
        private const double SynodicMonth = 29.530589;

        private static readonly int[] RahuPart = { 8, 2, 7, 5, 6, 4, 3 };      // index = DayOfWeek (Sunday = 0)
        private static readonly int[] GulikaPart = { 7, 6, 5, 4, 3, 2, 1 };
        private static readonly int[] YamaPart = { 5, 4, 3, 2, 1, 7, 6 };
        private static readonly int[] ChoghadiyaDayStart = { 0, 3, 6, 2, 5, 1, 4 }; // index into Names.Choghadiya

        private readonly Ephemeris _eph;

        public PanchangCalculator(Ephemeris ephemeris) { _eph = ephemeris; }

        public static PanchangCalculator Create(string spkPath) { return new PanchangCalculator(Ephemeris.Open(spkPath)); }

        // ------------------------------------------------------------------ public API
        public PanchangResult Calculate(DateTime date, double latitude, double longitude, double utcOffsetHours, PanchangOptions options = null)
        {
            if (options == null) options = new PanchangOptions();
            DateTime day = date.Date;
            double off = utcOffsetHours / 24.0;
            double jdMid = TimeScale.ToJd(day) - off;               // local midnight, as UT Julian date

            double? sr = RiseSet(Body.Sun, jdMid, true, latitude, longitude, options);
            double? ss = RiseSet(Body.Sun, jdMid, false, latitude, longitude, options);
            double? nsr = RiseSet(Body.Sun, jdMid + 1.0, true, latitude, longitude, options);
            if (sr == null || ss == null || nsr == null)
                throw new InvalidOperationException("The Sun does not rise or set on this date at this latitude.");
            double rise = sr.Value, set = ss.Value, nextRise = nsr.Value;

            Func<double, DateTime> L = jd => TimeScale.FromJd(jd + off);
            var res = new PanchangResult();
            res.Date = day; res.Latitude = latitude; res.Longitude = longitude; res.UtcOffsetHours = utcOffsetHours;
            res.Weekday = day.DayOfWeek;
            res.Sunrise = L(rise); res.Sunset = L(set); res.NextSunrise = L(nextRise);
            // first moonrise / moonset at or after local midnight (may fall on the next calendar date)
            double? mr = RiseSet(Body.Moon, jdMid, true, latitude, longitude, options, 2);
            double? ms = RiseSet(Body.Moon, jdMid, false, latitude, longitude, options, 2);
            res.Moonrise = mr.HasValue ? (DateTime?)L(mr.Value) : null;
            res.Moonset = ms.HasValue ? (DateTime?)L(ms.Value) : null;

            // ---- positions at sunrise
            double sun = Sun(rise), moon = Moon(rise);
            double elong = TimeScale.Norm360(moon - sun);
            res.SunSiderealLongitude = sun; res.MoonSiderealLongitude = moon;
            double jdTtRise = rise + TimeScale.DeltaT(rise) / 86400.0;
            res.Ayanamsa = Ephemeris.LahiriAyanamsa(jdTtRise);

            // ---- tithi
            int tIdx = (int)(elong / 12.0);
            double tEnd = EndOf(Elong, 12.0, rise), tStart = StartOf(Elong, 12.0, rise);
            res.Tithi = new TithiInfo
            {
                Number = tIdx + 1, Name = Names.TithiName(tIdx + 1),
                Paksha = tIdx < 15 ? "Shukla" : "Krishna",
                Start = L(tStart), End = L(tEnd), NextName = Names.TithiName((tIdx + 1) % 30 + 1)
            };

            // ---- karana: the two half-tithis of the sunrise tithi
            double kMid = Cross(Elong, TimeScale.Norm360(tIdx * 12.0 + 6.0), tStart, tEnd);
            res.Karanas = new List<KaranaInfo>
            {
                new KaranaInfo { Number = 2 * tIdx + 1, Name = Names.KaranaName(2 * tIdx + 1), Start = L(tStart), End = L(kMid) },
                new KaranaInfo { Number = 2 * tIdx + 2, Name = Names.KaranaName(2 * tIdx + 2), Start = L(kMid), End = L(tEnd) }
            };

            // ---- nakshatra
            double w = 360.0 / 27.0;
            int nIdx = (int)(moon / w);
            res.Nakshatra = new NakshatraInfo
            {
                Number = nIdx + 1, Name = Names.Nakshatra[nIdx], Lord = Names.NakshatraLord[nIdx],
                Pada = (int)((moon - nIdx * w) / (w / 4.0)) + 1,
                Start = L(StartOf(Moon, w, rise)), End = L(EndOf(Moon, w, rise)),
                NextName = Names.Nakshatra[(nIdx + 1) % 27]
            };

            // ---- yoga
            double ya = TimeScale.Norm360(sun + moon);
            int yIdx = (int)(ya / w);
            res.Yoga = new YogaInfo
            {
                Number = yIdx + 1, Name = Names.Yoga[yIdx],
                Start = L(StartOf(YogaAngle, w, rise)), End = L(EndOf(YogaAngle, w, rise)),
                NextName = Names.Yoga[(yIdx + 1) % 27]
            };

            // ---- signs
            int mIdx = (int)(moon / 30.0);
            res.MoonSign = Names.Rashi[mIdx];
            res.MoonSignEnd = L(Cross(Moon, TimeScale.Norm360((mIdx + 1) * 30.0), rise, rise + 3.0));
            res.SunSign = Names.Rashi[(int)(sun / 30.0)];

            // ---- lunar month, samvat
            LunarMonth(rise, elong, tIdx < 15, res);
            int monthIdx = Array.IndexOf(Names.LunarMonth, res.AmantaMonth);
            bool beforeChaitra = day.Month <= 4 && monthIdx >= 9;
            res.VikramSamvat = day.Year + 57 - (beforeChaitra ? 1 : 0);
            res.ShakaSamvat = day.Year - 78 - (beforeChaitra ? 1 : 0);

            // ---- day parts
            double dayLen = set - rise, part = dayLen / 8.0;
            int dow = (int)day.DayOfWeek;
            res.DayLength = TimeSpan.FromSeconds(dayLen * 86400.0);
            res.Dinman = Ghati(dayLen * 86400.0);
            res.RahuKaal = Part(rise, part, RahuPart[dow], L);
            res.GulikaKaal = Part(rise, part, GulikaPart[dow], L);
            res.Yamaganda = Part(rise, part, YamaPart[dow], L);
            double muhurta = dayLen / 15.0;
            res.Abhijit = new TimeRange { Start = L(rise + 7 * muhurta), End = L(rise + 8 * muhurta) };
            res.AbhijitApplicable = day.DayOfWeek != DayOfWeek.Wednesday;

            // ---- choghadiya
            int ds = ChoghadiyaDayStart[dow];
            res.DayChoghadiya = Choghadiya(rise, set, ds, +1, L);
            res.NightChoghadiya = Choghadiya(set, nextRise, (ds + 5) % 7, -2, L);
            return res;
        }

        public PanchangResult Calculate(DateTime date, double latitude, double longitude, TimeZoneInfo tz, PanchangOptions options = null)
        {
            double off = tz.GetUtcOffset(date.Date.AddHours(12)).TotalHours;
            return Calculate(date, latitude, longitude, off, options);
        }

        // ------------------------------------------------------------------ angles
        private double Sun(double jd) { return _eph.SiderealLongitude(Body.Sun, jd); }
        private double Moon(double jd) { return _eph.SiderealLongitude(Body.Moon, jd); }
        private double Elong(double jd) { return TimeScale.Norm360(Moon(jd) - Sun(jd)); }
        private double YogaAngle(double jd) { return TimeScale.Norm360(Sun(jd) + Moon(jd)); }

        /// <summary>Time in [lo,hi] when a steadily increasing angle passes target (bisection).</summary>
        private static double Cross(Func<double, double> angle, double target, double lo, double hi)
        {
            double a = lo, b = hi;
            for (int i = 0; i < 52; i++)
            {
                double m = 0.5 * (a + b);
                if (TimeScale.Wrap180(angle(m) - target) < 0) a = m; else b = m;
            }
            return 0.5 * (a + b);
        }

        private static double EndOf(Func<double, double> angle, double width, double t0)
        {
            int idx = (int)(angle(t0) / width);
            return Cross(angle, TimeScale.Norm360((idx + 1) * width), t0, t0 + 1.6);
        }

        private static double StartOf(Func<double, double> angle, double width, double t0)
        {
            int idx = (int)(angle(t0) / width);
            return Cross(angle, TimeScale.Norm360(idx * width), t0 - 1.6, t0);
        }

        // ------------------------------------------------------------------ lunar month
        private double NewMoonNear(double guess)
        {
            return Cross(Elong, 0.0, guess - 6.0, guess + 6.0);
        }

        private int SunSign(double jd) { return (int)(Sun(jd) / 30.0); }

        private static int MonthIndex(int signStart, int signEnd, out bool adhika)
        {
            adhika = signStart == signEnd;
            return adhika ? (signEnd + 1) % 12 : signEnd;
        }

        private void LunarMonth(double rise, double elong, bool shukla, PanchangResult res)
        {
            double nm0 = NewMoonNear(rise - elong / 12.19);
            if (nm0 > rise) nm0 = NewMoonNear(nm0 - SynodicMonth);
            double nm1 = NewMoonNear(nm0 + SynodicMonth);
            if (nm1 <= rise) nm1 = NewMoonNear(nm1 + SynodicMonth);
            double nm2 = NewMoonNear(nm1 + SynodicMonth);

            int s0 = SunSign(nm0), s1 = SunSign(nm1), s2 = SunSign(nm2);
            bool adhika, adhikaNext;
            int cur = MonthIndex(s0, s1, out adhika);
            int next = MonthIndex(s1, s2, out adhikaNext);
            res.AmantaMonth = Names.LunarMonth[cur];
            res.PurnimantaMonth = shukla ? Names.LunarMonth[cur] : Names.LunarMonth[next];
            res.IsAdhikaMonth = adhika;
        }

        // ------------------------------------------------------------------ rise / set
        private double? RiseSet(Body body, double jdStart, bool rising, double lat, double lon, PanchangOptions opt, int days = 1)
        {
            const double step = 1.0 / 96.0; // 15 minutes
            double prevT = jdStart, prevF = Altitude(body, prevT, lat, lon, opt);
            for (int i = 1; i <= 96 * days; i++)
            {
                double t = jdStart + i * step, f = Altitude(body, t, lat, lon, opt);
                bool hit = rising ? (prevF < 0 && f >= 0) : (prevF >= 0 && f < 0);
                if (hit)
                {
                    double a = prevT, b = t;
                    for (int k = 0; k < 40; k++)
                    {
                        double m = 0.5 * (a + b);
                        double fm = Altitude(body, m, lat, lon, opt);
                        bool below = rising ? fm < 0 : fm >= 0;
                        if (below) a = m; else b = m;
                    }
                    return 0.5 * (a + b);
                }
                prevT = t; prevF = f;
            }
            return null;
        }

        /// <summary>Altitude of the reference point minus the horizon threshold (degrees); crosses 0 at rise/set.</summary>
        private double Altitude(Body body, double jdUt, double lat, double lon, PanchangOptions opt)
        {
            double dist;
            double alt = _eph.TopocentricAltitude(body, jdUt, lat, lon, opt.HeightMeters, out dist);
            if (opt.Horizon == HorizonMode.DiscCenterNoRefraction) return alt;
            double radius = body == Body.Sun ? SunRadiusKm : MoonRadiusKm;
            double sd = Math.Asin(radius / dist) * 180.0 / Math.PI;
            return alt + sd + RefractionDeg;
        }

        // ------------------------------------------------------------------ helpers
        private static TimeRange Part(double rise, double part, int n, Func<double, DateTime> L)
        {
            return new TimeRange { Start = L(rise + (n - 1) * part), End = L(rise + n * part) };
        }

        private static List<ChoghadiyaSlot> Choghadiya(double from, double to, int startIdx, int step, Func<double, DateTime> L)
        {
            var list = new List<ChoghadiyaSlot>();
            double len = (to - from) / 8.0;
            for (int i = 0; i < 8; i++)
            {
                int c = ((startIdx + i * step) % 7 + 7) % 7;
                list.Add(new ChoghadiyaSlot
                {
                    Index = i + 1, Name = Names.Choghadiya[c], Nature = Names.ChoghadiyaNature[c],
                    Start = L(from + i * len), End = L(from + (i + 1) * len)
                });
            }
            return list;
        }

        private static string Ghati(double seconds)
        {
            double g = seconds / 1440.0;                 // 1 ghati = 24 minutes
            int gh = (int)g;
            double rem = (g - gh) * 60.0;                // pala
            int pa = (int)rem;
            int vi = (int)Math.Round((rem - pa) * 60.0); // vipala
            if (vi == 60) { vi = 0; pa++; }
            if (pa == 60) { pa = 0; gh++; }
            return gh.ToString("00") + ":" + pa.ToString("00") + ":" + vi.ToString("00");
        }
    }
}
