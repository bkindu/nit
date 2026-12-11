using System;
using System.Collections.Generic;

namespace PanchangCore
{
    public sealed class PlanetPosition
    {
        public string Name { get; set; }
        public double SiderealLongitude { get; set; }
        public string Sign { get; set; }                 // "Leo (Simha)"
        public double DegreeInSign { get; set; }
        public string Nakshatra { get; set; }
        public int Pada { get; set; }
        public double SpeedDegPerDay { get; set; }
        public bool IsRetrograde { get; set; }           // Vakri (Rahu/Ketu are always retrograde)
        public bool IsAsta { get; set; }                 // combust (within the classical limit of the Sun)
        public double ElongationFromSun { get; set; }    // degrees, 0..180
    }

    public sealed class PlanetEvent
    {
        public DateTime Time { get; set; }               // local civil time
        public string Category { get; set; }             // Sankranti / Vakri / Margi / Asta / Uday
        public string Planet { get; set; }
        public string Title { get; set; }
        public string Detail { get; set; }
    }

    /// <summary>Planet positions, Vakri/Margi, Asta/Uday and Sankranti. Thread-safe.</summary>
    public sealed class PlanetCalculator
    {
        /// <summary>Classical combustion limits in degrees from the Sun. (direct, retrograde)</summary>
        public static readonly Dictionary<Body, double[]> AstaLimits = new Dictionary<Body, double[]>
        {
            { Body.Mars,    new[] { 17.0, 17.0 } },
            { Body.Mercury, new[] { 14.0, 12.0 } },
            { Body.Jupiter, new[] { 11.0, 11.0 } },
            { Body.Venus,   new[] { 10.0, 8.0 } },
            { Body.Saturn,  new[] { 15.0, 15.0 } }
        };

        private static readonly Body[] EventBodies = { Body.Mars, Body.Mercury, Body.Jupiter, Body.Venus, Body.Saturn };

        private readonly Ephemeris _eph;
        public PlanetCalculator(Ephemeris ephemeris) { _eph = ephemeris; }
        public static PlanetCalculator Create(string spkPath) { return new PlanetCalculator(Ephemeris.Open(spkPath)); }

        // ------------------------------------------------------------ positions
        /// <summary>Positions of Sun, Moon, Mars, Mercury, Jupiter, Venus, Saturn, Rahu, Ketu (mean node) at a local time.</summary>
        public List<PlanetPosition> Positions(DateTime localTime, double utcOffsetHours)
        {
            double jd = TimeScale.ToJd(localTime) - utcOffsetHours / 24.0;
            double sun = _eph.SiderealLongitude(Body.Sun, jd);
            var list = new List<PlanetPosition>();
            Add(list, "Sun", sun, _eph.SpeedDegPerDay(Body.Sun, jd), false, sun, null, jd);
            Add(list, "Moon", _eph.SiderealLongitude(Body.Moon, jd), _eph.SpeedDegPerDay(Body.Moon, jd), false, sun, null, jd);
            Body[] order = { Body.Mars, Body.Mercury, Body.Jupiter, Body.Venus, Body.Saturn };
            foreach (var b in order)
                Add(list, b.ToString(), _eph.SiderealLongitude(b, jd), _eph.SpeedDegPerDay(b, jd), true, sun, b, jd);
            double rahu = Ephemeris.MeanRahu(jd);
            list.Add(Make("Rahu", rahu, -0.0529539, sun, true, false));
            list.Add(Make("Ketu", TimeScale.Norm360(rahu + 180.0), -0.0529539, sun, true, false));
            return list;
        }

        private void Add(List<PlanetPosition> list, string name, double lon, double speed, bool checkAsta, double sun, Body? b, double jd)
        {
            bool asta = false;
            if (checkAsta && b.HasValue) asta = IsAsta(b.Value, lon, sun, speed < 0);
            list.Add(Make(name, lon, speed, sun, speed < 0, asta));
        }

        private static PlanetPosition Make(string name, double lon, double speed, double sun, bool retro, bool asta)
        {
            double w = 360.0 / 27.0;
            int n = (int)(lon / w);
            return new PlanetPosition
            {
                Name = name, SiderealLongitude = lon,
                Sign = Names.Rashi[(int)(lon / 30.0)], DegreeInSign = lon % 30.0,
                Nakshatra = Names.Nakshatra[n], Pada = (int)((lon - n * w) / (w / 4.0)) + 1,
                SpeedDegPerDay = speed, IsRetrograde = retro, IsAsta = asta,
                ElongationFromSun = Math.Abs(TimeScale.Wrap180(lon - sun))
            };
        }

        private static bool IsAsta(Body b, double lon, double sunLon, bool retro)
        {
            double[] lim;
            if (!AstaLimits.TryGetValue(b, out lim)) return false;
            return Math.Abs(TimeScale.Wrap180(lon - sunLon)) < lim[retro ? 1 : 0];
        }

        // ------------------------------------------------------------ events
        /// <summary>
        /// All Sankrantis, Vakri/Margi stations and Asta/Uday changes from <paramref name="fromLocal"/> (inclusive)
        /// to <paramref name="toLocal"/> (exclusive), sorted by time. Up to a few years per call is fine.
        /// </summary>
        public List<PlanetEvent> Events(DateTime fromLocal, DateTime toLocal, double utcOffsetHours)
        {
            double off = utcOffsetHours / 24.0;
            double j0 = TimeScale.ToJd(fromLocal.Date) - off, j1 = TimeScale.ToJd(toLocal.Date) - off;
            var ev = new List<PlanetEvent>();
            Func<double, DateTime> L = jd => TimeScale.FromJd(jd + off);

            int n = (int)Math.Ceiling(j1 - j0);
            double[] t = new double[n + 2];
            for (int i = 0; i < t.Length; i++) t[i] = j0 + i;

            // Sankranti
            int prevSign = (int)(_eph.SiderealLongitude(Body.Sun, t[0]) / 30.0);
            for (int i = 1; i < t.Length; i++)
            {
                int sg = (int)(_eph.SiderealLongitude(Body.Sun, t[i]) / 30.0);
                if (sg != prevSign)
                {
                    double tc = Bisect(x => _eph.SiderealLongitude(Body.Sun, x), TimeScale.Norm360(sg * 30.0), t[i - 1], t[i]);
                    if (tc >= j0 && tc < j1)
                        ev.Add(new PlanetEvent
                        {
                            Time = L(tc), Category = "Sankranti", Planet = "Sun",
                            Title = Names.Sankranti[sg] + " Sankranti",
                            Detail = "Sun enters " + Names.Rashi[sg]
                        });
                    prevSign = sg;
                }
            }

            foreach (var b in EventBodies)
            {
                // Vakri / Margi: sign change of apparent longitudinal speed
                double prevSp = _eph.SpeedDegPerDay(b, t[0]);
                bool prevAsta = IsAstaAt(b, t[0]);
                for (int i = 1; i < t.Length; i++)
                {
                    double sp = _eph.SpeedDegPerDay(b, t[i]);
                    if ((prevSp >= 0) != (sp >= 0))
                    {
                        double a = t[i - 1], c = t[i];
                        for (int k = 0; k < 45; k++)
                        {
                            double m = 0.5 * (a + c);
                            if ((_eph.SpeedDegPerDay(b, m) >= 0) == (prevSp >= 0)) a = m; else c = m;
                        }
                        double ts = 0.5 * (a + c);
                        if (ts >= j0 && ts < j1)
                        {
                            bool toRetro = sp < 0;
                            double lon = _eph.SiderealLongitude(b, ts);
                            ev.Add(new PlanetEvent
                            {
                                Time = L(ts), Category = toRetro ? "Vakri" : "Margi", Planet = b.ToString(),
                                Title = b + (toRetro ? " Vakri (retrograde begins)" : " Margi (direct again)"),
                                Detail = Names.Rashi[(int)(lon / 30.0)] + " " + Deg(lon % 30.0)
                            });
                        }
                    }
                    prevSp = sp;

                    // Asta / Uday: flip of the combustion predicate
                    bool asta = IsAstaAt(b, t[i]);
                    if (asta != prevAsta)
                    {
                        double a = t[i - 1], c = t[i];
                        for (int k = 0; k < 45; k++)
                        {
                            double m = 0.5 * (a + c);
                            if (IsAstaAt(b, m) == prevAsta) a = m; else c = m;
                        }
                        double tu = 0.5 * (a + c);
                        if (tu >= j0 && tu < j1)
                        {
                            double pl = _eph.SiderealLongitude(b, tu), sl = _eph.SiderealLongitude(Body.Sun, tu);
                            bool morning = TimeScale.Wrap180(pl - sl) < 0;   // planet behind the Sun -> rises before it
                            string side = morning ? "Purva (morning, eastern sky)" : "Paschim (evening, western sky)";
                            ev.Add(new PlanetEvent
                            {
                                Time = L(tu), Category = asta ? "Asta" : "Uday", Planet = b.ToString(),
                                Title = b + (asta ? " Asta (combust, sets)" : " Uday (rises, visible again)"),
                                Detail = side + " - " + Names.Rashi[(int)(pl / 30.0)] + " " + Deg(pl % 30.0)
                            });
                        }
                    }
                    prevAsta = asta;
                }
            }
            ev.Sort((x, y) => x.Time.CompareTo(y.Time));
            return ev;
        }

        private bool IsAstaAt(Body b, double jd)
        {
            double pl = _eph.SiderealLongitude(b, jd), sl = _eph.SiderealLongitude(Body.Sun, jd);
            return IsAsta(b, pl, sl, _eph.SpeedDegPerDay(b, jd) < 0);
        }

        private static double Bisect(Func<double, double> angle, double target, double lo, double hi)
        {
            double a = lo, b = hi;
            for (int i = 0; i < 50; i++)
            {
                double m = 0.5 * (a + b);
                if (TimeScale.Wrap180(angle(m) - target) < 0) a = m; else b = m;
            }
            return 0.5 * (a + b);
        }

        public static string Deg(double d)
        {
            int deg = (int)d;
            double mf = (d - deg) * 60.0;
            int min = (int)mf;
            int sec = (int)Math.Round((mf - min) * 60.0);
            if (sec == 60) { sec = 0; min++; }
            if (min == 60) { min = 0; deg++; }
            return deg + "\u00B0" + min.ToString("00") + "'" + sec.ToString("00") + "\"";
        }
    }
}
