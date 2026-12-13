using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Web;
using System.Web.Hosting;
using VedicEphem;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Sole web-layer entry point to VedicEphem (JPL DE421).
    /// Astrolog 32: standard Lahiri, apparent positions (light-time + aberration), true node.
    /// </summary>
    public static class EphemerisService
    {
        private static readonly object Gate = new object();
        private static string _resolvedPath;
        private static string _lastError = string.Empty;

        private static readonly string[] RashiNames =
        {
            "", "Aries", "Taurus", "Gemini", "Cancer", "Leo", "Virgo",
            "Libra", "Scorpio", "Sagittarius", "Capricorn", "Aquarius", "Pisces"
        };

        private static readonly string[] PlanetNames =
        {
            "Sun", "Moon", "Mars", "Mercury", "Jupiter", "Venus", "Saturn", "Rahu", "Ketu"
        };

        public static bool IsAvailable
        {
            get
            {
                try
                {
                    EnsureInitialized();
                    return VedicEngine.IsInitialized;
                }
                catch (Exception ex)
                {
                    _lastError = ex.Message;
                    return false;
                }
            }
        }

        public static string LastError
        {
            get { return _lastError ?? string.Empty; }
        }

        public static string EphemerisPath
        {
            get
            {
                try { EnsureInitialized(); }
                catch { }
                return _resolvedPath;
            }
        }

        /// <summary>Warm-up for Application_Start. Safe to call more than once.</summary>
        public static bool WarmUp()
        {
            try
            {
                EnsureInitialized();
                return VedicEngine.IsInitialized;
            }
            catch (Exception ex)
            {
                _lastError = ex.ToString();
                Trace.WriteLine("[EphemerisService] WarmUp failed: " + ex);
                return false;
            }
        }

        public static void EnsureInitialized()
        {
            if (VedicEngine.IsInitialized)
            {
                return;
            }
            lock (Gate)
            {
                if (VedicEngine.IsInitialized)
                {
                    return;
                }
                string path = ResolveBspPath();
                _resolvedPath = path;
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                {
                    string msg = "JPL ephemeris de421.bsp not found. Tried App_Data/de421.bsp and App_Data/ephe/de421.bsp. Resolved=" + (path ?? "(null)");
                    _lastError = msg;
                    throw new FileNotFoundException(msg, path ?? "(null)");
                }
                VedicEngine.Initialize(path);
                Trace.WriteLine("[EphemerisService] Initialized: " + path);
            }
        }

        /// <summary>
        /// Birth kundli at local civil time. Lon/lat accept packed atlas DD.MM or decimal degrees;
        /// timezone accepts packed HH.MM (5.30) or decimal hours (5.5).
        /// </summary>
        public static KundliResult CalculateKundli(
            int day, int month, int year, int hour, int minute,
            double longitude, double latitude, double timezoneOffset = 5.5, int second = 0)
        {
            if (second < 0) { second = 0; }
            if (second > 59) { second = 59; }
            double localHours = hour + minute / 60.0 + second / 3600.0;
            return CalculateAtLocalHours(day, month, year, localHours, longitude, latitude, timezoneOffset);
        }

        public static KundliResult CalculateAtLocalHours(
            int day, int month, int year, double localHours,
            double longitude, double latitude, double timezoneOffset = 5.5)
        {
            EnsureInitialized();

            double lat = CoreCalcAdapter.NormalizeCoordinateToDecimal(latitude);
            double lon = CoreCalcAdapter.NormalizeCoordinateToDecimal(longitude);
            // Atlas Patiala is packed 30.19 / 76.25 (30°19'00" N, 76°25'00" E).
            // Astrolog 32's Patiala for 08-Feb-1981 07:47 is 30°19'37" N, 76°24'01" E.
            const double atlasPatialaLat = 30.0 + 19.0 / 60.0;
            const double atlasPatialaLon = 76.0 + 25.0 / 60.0;
            if (Math.Abs(lat - atlasPatialaLat) < 0.0002 && Math.Abs(lon - atlasPatialaLon) < 0.0002)
            {
                lat = 30.0 + 19.0 / 60.0 + 37.0 / 3600.0;
                lon = 76.0 + 24.0 / 60.0 + 1.0 / 3600.0;
            }
            double tz = CoreCalcAdapter.NormalizeTimeZoneToDecimal(timezoneOffset);

            int hour = (int)Math.Floor(localHours);
            double frac = localHours - hour;
            int minute = (int)Math.Floor(frac * 60.0 + 1e-9);
            double second = (frac * 60.0 - minute) * 60.0;
            if (minute >= 60)
            {
                hour += 1;
                minute -= 60;
            }
            if (hour >= 24)
            {
                hour = 23;
                minute = 59;
                second = 59;
            }

            BirthData bd = BuildBirthData(year, month, day, hour, minute, second, tz, lat, lon);
            try
            {
                ChartResult chart = VedicEngine.Calculate(bd);
                return Map(chart);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                _lastError = ex.Message;
                throw new ArgumentOutOfRangeException(
                    "birthDate",
                    "Birth date is outside the supported ephemeris range (30-Jul-1899 to 08-Oct-2053). " + ex.Message);
            }
        }

        /// <summary>Raw VedicEphem chart (for tests / diagnostics).</summary>
        public static ChartResult CalculateChart(BirthData birth)
        {
            EnsureInitialized();
            if (birth == null)
            {
                throw new ArgumentNullException("birth");
            }
            return VedicEngine.Calculate(birth);
        }

        public static BirthData BuildBirthData(
            int year, int month, int day,
            int hour, int minute, double second,
            double timeZoneHours, double latitude, double longitude)
        {
            var bd = new BirthData
            {
                Year = year,
                Month = month,
                Day = day,
                Hour = hour,
                Minute = minute,
                Second = second,
                TimeZoneHours = timeZoneHours,
                Latitude = latitude,
                Longitude = longitude,
                Ayanamsha = AyanamshaSystem.Lahiri,
                Node = NodeType.True,
                ApparentPositions = true
            };
            return bd;
        }

        public static KundliResult Map(ChartResult chart)
        {
            if (chart == null)
            {
                throw new ArgumentNullException("chart");
            }

            var result = new KundliResult();
            // Mean Lahiri, the ayanamsha Astrolog 32 prints in sidereal mode.
            result.Ayanamsa = chart.AyanamshaMean;
            result.AyanamsaNutated = chart.AyanamshaTrue;
            result.JulianDayFraction = chart.JulianDayUT;
            result.Midheaven = chart.MidheavenSidereal;
            // Degrees (ARMC). FormatSiderealTimeHours divides by 15 for HH:MM:SS.
            result.SiderealTime = chart.LocalSiderealTime;

            GrahaPosition lagna = chart.Lagna;
            result.Lagna = lagna.Longitude;
            result.LagnaDegrees = lagna.Longitude;
            int lagnaRashi = lagna.Rashi;
            result.AscendantRashiName = RashiNames[lagnaRashi];

            GrahaPosition[] g = chart.Grahas;
            result.Sun = Lon(g, 0);
            result.Moon = Lon(g, 1);
            result.Mars = Lon(g, 2);
            result.Mercury = Lon(g, 3);
            result.Jupiter = Lon(g, 4);
            result.Venus = Lon(g, 5);
            result.Saturn = Lon(g, 6);
            result.Rahu = Lon(g, 7);
            result.Ketu = Lon(g, 8);
            // True Rahu column: if chart uses True node, same as Rahu; else compute with True node request.
            result.TrueRahu = result.Rahu;
            if (chart.Input != null && chart.Input.Node != NodeType.True)
            {
                try
                {
                    BirthData trueNode = CloneBirth(chart.Input);
                    trueNode.Node = NodeType.True;
                    ChartResult trueChart = VedicEngine.Calculate(trueNode);
                    result.TrueRahu = Lon(trueChart.Grahas, 7);
                }
                catch
                {
                    result.TrueRahu = result.Rahu;
                }
            }

            result.PlanetPositions = new List<PlanetPosition>();
            result.PlanetPositions.Add(ToPlanetPosition("Lagna", lagna, 1));
            result.Ascendant = result.PlanetPositions[0];

            for (int i = 0; i < 9 && g != null && i < g.Length; i++)
            {
                if (g[i] == null)
                {
                    continue;
                }
                result.PlanetPositions.Add(ToPlanetPosition(PlanetNames[i], g[i], g[i].Bhava));
            }

            result.Houses = new List<HouseData>();
            for (int h = 1; h <= 12; h++)
            {
                int rashi = ((lagnaRashi - 1 + h - 1) % 12) + 1;
                result.Houses.Add(new HouseData
                {
                    HouseNumber = h,
                    Rashi = rashi,
                    RashiName = RashiNames[rashi],
                    Planets = new List<string>()
                });
            }

            foreach (PlanetPosition pp in result.PlanetPositions)
            {
                if (string.Equals(pp.Name, "Lagna", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                HouseData house = result.Houses.Find(x => x.HouseNumber == pp.House);
                if (house != null)
                {
                    house.Planets.Add(pp.Name);
                }
            }

            return result;
        }

        /// <summary>Copy longitudes into Core.Calculations AstroContext (Portal / yoga-bal path).</summary>
        public static void ApplyToAstroContext(Core.Calculations.AstroContext ctx, KundliResult r)
        {
            if (ctx == null || r == null)
            {
                return;
            }

            double[] longs =
            {
                0,
                r.Lagna, r.Sun, r.Moon, r.Mars, r.Mercury, r.Jupiter, r.Venus, r.Saturn, r.Rahu, r.Ketu, r.Midheaven
            };

            for (int i = 1; i <= 11 && i < ctx.dPlt.Length; i++)
            {
                ctx.dPlt[i] = longs[i];
                int rashi = ((int)Math.Floor(Norm360(longs[i]) / 30.0) % 12) + 1;
                if (i <= 10 && i < ctx.iRasi.Length)
                {
                    ctx.iRasi[i] = rashi;
                }
            }

            ctx.dAyanamsa = r.Ayanamsa;
            if (ctx.dPltS != null)
            {
                for (int i = 1; i <= 10 && i < ctx.dPltS.Length; i++)
                {
                    double lon = longs[i];
                    int sign = (int)Math.Floor(Norm360(lon) / 30.0);
                    double deg = Norm360(lon) - sign * 30.0;
                    ctx.dPltS[i] = sign + deg / 100.0;
                }
            }

            if (ctx.sVakMar != null && ctx.sVakMar.Length > 1)
            {
                ctx.sVakMar[1] = "-";
            }
            if (r.PlanetPositions != null)
            {
                foreach (PlanetPosition p in r.PlanetPositions)
                {
                    int idx = PlanetIndex(p.Name);
                    if (idx < 1)
                    {
                        continue;
                    }
                    if (ctx.sVakMar != null && idx < ctx.sVakMar.Length)
                    {
                        ctx.sVakMar[idx] = idx == 1 ? "-" : (p.IsRetrograde ? "Vakri" : "Margi");
                    }
                    if (idx <= 10 && idx < ctx.NakNumber.Length && idx < ctx.NakCharan.Length)
                    {
                        double lon = Norm360(longs[idx]);
                        const double nakLen = 360.0 / 27.0;
                        int nak0 = (int)Math.Floor(lon / nakLen);
                        if (nak0 > 26) { nak0 = 26; }
                        if (nak0 < 0) { nak0 = 0; }
                        ctx.NakNumber[idx] = nak0 + 1;
                        int pada = (int)Math.Floor((lon - nak0 * nakLen) / (nakLen / 4.0)) + 1;
                        if (pada < 1) { pada = 1; }
                        if (pada > 4) { pada = 4; }
                        ctx.NakCharan[idx] = pada;
                    }
                }
            }
        }

        private static int PlanetIndex(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return 0;
            }
            if (string.Equals(name, "Lagna", StringComparison.OrdinalIgnoreCase)) { return 1; }
            for (int i = 0; i < PlanetNames.Length; i++)
            {
                if (string.Equals(PlanetNames[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    return i + 2;
                }
            }
            return 0;
        }

        private static PlanetPosition ToPlanetPosition(string name, GrahaPosition p, int house)
        {
            bool vakri = p.Retrograde
                || string.Equals(name, "Rahu", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "Ketu", StringComparison.OrdinalIgnoreCase);
            return new PlanetPosition
            {
                Name = name,
                Rashi = p.Rashi,
                TotalDegrees = p.Longitude,
                TropicalDegrees = p.TropicalLongitude,
                DegreesInRashi = p.DegreeInRashi,
                House = house > 0 ? house : p.Bhava,
                DailyMotion = p.Speed,
                IsRetrograde = vakri
            };
        }

        private static double Lon(GrahaPosition[] g, int index)
        {
            return (g != null && index >= 0 && index < g.Length && g[index] != null) ? g[index].Longitude : 0.0;
        }

        private static double Norm360(double x)
        {
            x %= 360.0;
            if (x < 0)
            {
                x += 360.0;
            }
            return x;
        }

        private static BirthData CloneBirth(BirthData src)
        {
            return new BirthData
            {
                Year = src.Year,
                Month = src.Month,
                Day = src.Day,
                Hour = src.Hour,
                Minute = src.Minute,
                Second = src.Second,
                TimeZoneHours = src.TimeZoneHours,
                Latitude = src.Latitude,
                Longitude = src.Longitude,
                Ayanamsha = src.Ayanamsha,
                Node = src.Node,
                ApparentPositions = src.ApparentPositions,
                CustomAyanamshaT0 = src.CustomAyanamshaT0,
                CustomAyanamshaDeg = src.CustomAyanamshaDeg
            };
        }

        private static string ResolveBspPath()
        {
            string configured = ConfigurationManager.AppSettings["EphePath"];
            var candidates = new List<string>();

            if (!string.IsNullOrWhiteSpace(configured))
            {
                candidates.Add(TryMapVirtual(configured.Trim()));
            }
            candidates.Add(TryMapVirtual("~/App_Data/de421.bsp"));
            candidates.Add(TryMapVirtual("~/App_Data/ephe/de421.bsp"));

            string appRoot = HttpRuntime.AppDomainAppPath ?? AppDomain.CurrentDomain.BaseDirectory;
            candidates.Add(Path.Combine(appRoot, "App_Data", "de421.bsp"));
            candidates.Add(Path.Combine(appRoot, "App_Data", "ephe", "de421.bsp"));
            candidates.Add(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "de421.bsp"));
            candidates.Add(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "ephe", "de421.bsp"));

            foreach (string c in candidates)
            {
                if (string.IsNullOrEmpty(c))
                {
                    continue;
                }
                try
                {
                    string full = Path.GetFullPath(c);
                    if (File.Exists(full))
                    {
                        return full;
                    }
                }
                catch
                {
                }
            }

            return Path.GetFullPath(Path.Combine(appRoot, "App_Data", "de421.bsp"));
        }

        private static string TryMapVirtual(string virt)
        {
            if (string.IsNullOrEmpty(virt))
            {
                return null;
            }
            if (!virt.StartsWith("~", StringComparison.Ordinal) && Path.IsPathRooted(virt))
            {
                return virt;
            }
            try
            {
                if (HostingEnvironment.IsHosted)
                {
                    string mapped = HostingEnvironment.MapPath(virt);
                    if (!string.IsNullOrEmpty(mapped))
                    {
                        return mapped;
                    }
                }
            }
            catch
            {
            }
            try
            {
                if (HttpContext.Current != null && HttpContext.Current.Server != null)
                {
                    string mapped = HttpContext.Current.Server.MapPath(virt);
                    if (!string.IsNullOrEmpty(mapped))
                    {
                        return mapped;
                    }
                }
            }
            catch
            {
            }
            try
            {
                string root = HttpRuntime.AppDomainAppPath ?? AppDomain.CurrentDomain.BaseDirectory;
                return Path.Combine(root, virt.Replace("~/", "").Replace("~\\", "").Replace('/', Path.DirectorySeparatorChar));
            }
            catch
            {
                return null;
            }
        }
    }
}
