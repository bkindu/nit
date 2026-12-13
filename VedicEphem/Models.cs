using System;
using System.Globalization;
using System.Text;

namespace VedicEphem
{
    public enum AyanamshaSystem
    {
        FaganBradley = 0,
        Lahiri = 1,
        Raman = 3,
        Krishnamurti = 5,
        Yukteshwar = 7,
        /// <summary>Lahiri defined as 22°26'45" at 1900 (same family as SE "Lahiri 1940").</summary>
        Lahiri1940 = 43,
        /// <summary>Lahiri 1900-based, calibrated to match Jagannath Hora's displayed ayanamsa (23°34'39.56" on 08-Feb-1981 02:17 UT).</summary>
        LahiriJHora = 100,
        /// <summary>Use BirthData.CustomAyanamshaT0 (Julian Day, TT) and BirthData.CustomAyanamshaDeg (value at that epoch).</summary>
        Custom = 101
    }

    public enum NodeType
    {
        Mean = 0,
        True = 1
    }

    public enum Graha
    {
        Surya = 0, Chandra = 1, Mangal = 2, Budh = 3, Guru = 4, Shukra = 5, Shani = 6, Rahu = 7, Ketu = 8, Lagna = 9
    }

    /// <summary>Input for a chart. Time is LOCAL civil time; TimeZoneHours = offset from UTC (India = 5.5).</summary>
    public sealed class BirthData
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
        public int Hour { get; set; }
        public int Minute { get; set; }
        public double Second { get; set; }
        public double TimeZoneHours { get; set; }
        /// <summary>North positive, degrees.</summary>
        public double Latitude { get; set; }
        /// <summary>East positive, degrees.</summary>
        public double Longitude { get; set; }
        public AyanamshaSystem Ayanamsha { get; set; }
        public NodeType Node { get; set; }
        /// <summary>
        /// false (default) = TRUE/geometric positions (no light-time, no aberration) - this is what Jagannath Hora shows.
        /// true = apparent positions (light-time + aberration), like Swiss Ephemeris default.
        /// </summary>
        public bool ApparentPositions { get; set; }
        /// <summary>Only for AyanamshaSystem.Custom: epoch (Julian Day TT) at which the ayanamsha equals CustomAyanamshaDeg.</summary>
        public double CustomAyanamshaT0 { get; set; }
        /// <summary>Only for AyanamshaSystem.Custom: mean ayanamsha (degrees) at CustomAyanamshaT0.</summary>
        public double CustomAyanamshaDeg { get; set; }

        public BirthData()
        {
            TimeZoneHours = 5.5;
            Ayanamsha = AyanamshaSystem.Lahiri;
            Node = NodeType.Mean;
        }
    }

    public sealed class GrahaPosition
    {
        public Graha Id { get; internal set; }
        public string Name { get; internal set; }
        public string EnglishName { get; internal set; }

        /// <summary>Sidereal (nirayana) longitude 0..360.</summary>
        public double Longitude { get; internal set; }
        /// <summary>Tropical (sayana) apparent longitude, true equinox of date.</summary>
        public double TropicalLongitude { get; internal set; }
        public double Latitude { get; internal set; }
        /// <summary>Distance from Earth in AU (0 for nodes / lagna).</summary>
        public double DistanceAu { get; internal set; }
        /// <summary>Daily motion in sidereal longitude, deg/day (negative = vakri).</summary>
        public double Speed { get; internal set; }
        public bool Retrograde { get; internal set; }

        public int Rashi { get; internal set; }              // 1..12
        public string RashiName { get; internal set; }
        public double DegreeInRashi { get; internal set; }   // 0..30
        public int Nakshatra { get; internal set; }          // 1..27
        public string NakshatraName { get; internal set; }
        public int Pada { get; internal set; }               // 1..4
        public int NavamsaRashi { get; internal set; }       // 1..12
        /// <summary>Whole-sign house from lagna (1..12).</summary>
        public int Bhava { get; internal set; }

        /// <summary>e.g. 25°38'44.12"</summary>
        public string DmsInRashi { get { return Zodiac.Dms(DegreeInRashi); } }
        /// <summary>e.g. 295°38'44.12"</summary>
        public string DmsAbsolute { get { return Zodiac.Dms(Longitude); } }

        public override string ToString()
        {
            return Name + " " + RashiName + " " + DmsInRashi + (Retrograde ? " (R)" : "");
        }
    }

    public sealed class ChartResult
    {
        public BirthData Input { get; internal set; }
        public double JulianDayUT { get; internal set; }
        public double JulianDayTT { get; internal set; }
        public double DeltaTSeconds { get; internal set; }
        public DateTime UtcDateTime { get; internal set; }

        /// <summary>Mean ayanamsha (what Jagannath Hora / Swiss Ephemeris show by default).</summary>
        public double AyanamshaMean { get; internal set; }
        /// <summary>Mean ayanamsha + nutation in longitude ("true" ayanamsha, same equinox as true tropical positions).</summary>
        public double AyanamshaTrue { get; internal set; }
        public double NutationLongitude { get; internal set; }   // degrees
        public double NutationObliquity { get; internal set; }   // degrees
        public double MeanObliquity { get; internal set; }       // degrees
        public double TrueObliquity { get; internal set; }       // degrees
        public double GreenwichSiderealTime { get; internal set; } // apparent, degrees
        public double LocalSiderealTime { get; internal set; }     // apparent, degrees (=ARMC)

        /// <summary>Lagna (Ascendant), sidereal.</summary>
        public GrahaPosition Lagna { get; internal set; }
        /// <summary>Madhya (MC / 10th cusp), sidereal longitude.</summary>
        public double MidheavenSidereal { get; internal set; }

        /// <summary>Surya, Chandra, Mangal, Budh, Guru, Shukra, Shani, Rahu, Ketu (index = (int)Graha).</summary>
        public GrahaPosition[] Grahas { get; internal set; }

        /// <summary>Equal-house bhava madhya (middle of house) sidereal longitudes, index 0..11 = house 1..12.</summary>
        public double[] BhavaMadhya { get; internal set; }

        public GrahaPosition this[Graha g]
        {
            get { return g == Graha.Lagna ? Lagna : Grahas[(int)g]; }
        }

        public string ToText()
        {
            StringBuilder sb = new StringBuilder();
            CultureInfo ci = CultureInfo.InvariantCulture;
            sb.AppendLine(string.Format(ci, "Local: {0:0000}-{1:00}-{2:00} {3:00}:{4:00}:{5:00.##}  TZ {6:+0.##;-0.##}  Lat {7:0.####} Lon {8:0.####}",
                Input.Year, Input.Month, Input.Day, Input.Hour, Input.Minute, Input.Second, Input.TimeZoneHours, Input.Latitude, Input.Longitude));
            sb.AppendLine(string.Format(ci, "UT   : {0:yyyy-MM-dd HH:mm:ss}   JD(UT)={1:0.000000}  JD(TT)={2:0.000000}  DeltaT={3:0.00}s",
                UtcDateTime, JulianDayUT, JulianDayTT, DeltaTSeconds));
            sb.AppendLine(string.Format(ci, "Ayanamsha ({0}): mean {1:0.000000} = {2}   true(+nutation) {3:0.000000} = {4}",
                Input.Ayanamsha, AyanamshaMean, Zodiac.Dms(AyanamshaMean), AyanamshaTrue, Zodiac.Dms(AyanamshaTrue)));
            sb.AppendLine(string.Format(ci, "Nutation dPsi={0:0.0000}\" dEps={1:0.0000}\"  Obliquity mean {2:0.0000} true {3:0.0000}",
                NutationLongitude * 3600.0, NutationObliquity * 3600.0, MeanObliquity, TrueObliquity));
            sb.AppendLine(string.Format(ci, "Sidereal time: GAST {0}  LST {1}", Zodiac.Dms(GreenwichSiderealTime / 15.0), Zodiac.Dms(LocalSiderealTime / 15.0)) + "  (hours)");
            sb.AppendLine();
            sb.AppendLine("Graha        Sidereal Long     Rashi         Deg in Rashi        Nakshatra (Pada)          Speed/day   Bhava  Tropical");
            AppendRow(sb, Lagna, ci);
            for (int i = 0; i < Grahas.Length; i++) AppendRow(sb, Grahas[i], ci);
            sb.AppendLine(string.Format(ci, "MC (sidereal): {0}", Zodiac.Dms(MidheavenSidereal)));
            return sb.ToString();
        }

        private static void AppendRow(StringBuilder sb, GrahaPosition p, CultureInfo ci)
        {
            string nak = p.NakshatraName + " (" + p.Pada + ")";
            sb.AppendLine(string.Format(ci, "{0,-12} {1,10:0.000000}   {2,-12} {3,-18} {4,-24} {5,9:0.0000}  {6,3}    {7,10:0.000000}{8}",
                p.Name, p.Longitude, p.RashiName, p.DmsInRashi, nak, p.Speed, p.Bhava, p.TropicalLongitude, p.Retrograde ? "  R" : ""));
        }
    }

    internal static class Zodiac
    {
        public static readonly string[] RashiNames =
        {
            "Mesha", "Vrishabha", "Mithuna", "Karka", "Simha", "Kanya",
            "Tula", "Vrischika", "Dhanu", "Makara", "Kumbha", "Meena"
        };

        public static readonly string[] NakshatraNames =
        {
            "Ashwini", "Bharani", "Krittika", "Rohini", "Mrigashira", "Ardra", "Punarvasu", "Pushya", "Ashlesha",
            "Magha", "Purva Phalguni", "Uttara Phalguni", "Hasta", "Chitra", "Swati", "Vishakha", "Anuradha", "Jyeshtha",
            "Mula", "Purva Ashadha", "Uttara Ashadha", "Shravana", "Dhanishta", "Shatabhisha", "Purva Bhadrapada",
            "Uttara Bhadrapada", "Revati"
        };

        public static string Dms(double deg)
        {
            double a = Math.Abs(deg);
            double total = Math.Round(a * 3600.0, 2);
            int d = (int)Math.Floor(total / 3600.0);
            total -= d * 3600.0;
            int m = (int)Math.Floor(total / 60.0);
            double s = total - m * 60.0;
            return (deg < 0 ? "-" : "") + d.ToString(CultureInfo.InvariantCulture) + "\u00B0" +
                   m.ToString("00", CultureInfo.InvariantCulture) + "'" +
                   s.ToString("00.00", CultureInfo.InvariantCulture) + "\"";
        }
    }
}
