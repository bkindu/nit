using System;

namespace PanchangCore
{
    public static class TimeScale
    {
        public const double J2000 = 2451545.0;
        private const double TicksPerDay = 864000000000.0;

        public static double ToJd(DateTime dt) => dt.Ticks / TicksPerDay + 1721425.5;

        public static DateTime FromJd(double jd)
            => new DateTime((long)Math.Round((jd - 1721425.5) * TicksPerDay));

        public static double Norm360(double x) { x %= 360.0; if (x < 0) x += 360.0; return x; }
        public static double Wrap180(double x) { x = Norm360(x + 180.0) - 180.0; return x; }

        // Observed TT-UT1 (seconds), IERS, used between 2005 and 2026; Espenak & Meeus polynomials elsewhere.
        private static readonly double[] TabYear = { 2005, 2008, 2010, 2012, 2014, 2016, 2018, 2020, 2022, 2024, 2026 };
        private static readonly double[] TabDt = { 64.69, 65.46, 66.07, 66.60, 67.28, 68.10, 68.97, 69.36, 69.29, 69.18, 69.20 };

        /// <summary>TT - UT1 in seconds.</summary>
        public static double DeltaT(double jdUt)
        {
            double y = 2000.0 + (jdUt - J2000) / 365.2425;
            if (y >= TabYear[0] && y <= TabYear[TabYear.Length - 1])
            {
                for (int i = 0; i < TabYear.Length - 1; i++)
                    if (y <= TabYear[i + 1])
                        return TabDt[i] + (TabDt[i + 1] - TabDt[i]) * (y - TabYear[i]) / (TabYear[i + 1] - TabYear[i]);
            }
            if (y > TabYear[TabYear.Length - 1])
                return 69.20 + 0.10 * (y - 2026.0); // gentle extrapolation; error stays well under a few seconds for the DE421 range
            double t;
            if (y < 1920) { t = y - 1900; return -2.79 + 1.494119 * t - 0.0598939 * t * t + 0.0061966 * t * t * t - 0.000197 * t * t * t * t; }
            if (y < 1941) { t = y - 1920; return 21.20 + 0.84493 * t - 0.076100 * t * t + 0.0020936 * t * t * t; }
            if (y < 1961) { t = y - 1950; return 29.07 + 0.407 * t - t * t / 233.0 + t * t * t / 2547.0; }
            if (y < 1986) { t = y - 1975; return 45.45 + 1.067 * t - t * t / 260.0 - t * t * t / 718.0; }
            t = y - 2000;
            return 63.86 + 0.3345 * t - 0.060374 * t * t + 0.0017275 * t * t * t + 0.000651814 * Math.Pow(t, 4) + 0.00002373599 * Math.Pow(t, 5);
        }

        /// <summary>Greenwich mean sidereal time (radians), IAU 2006.</summary>
        public static double Gmst(double jdUt, double jdTt)
        {
            double du = jdUt - J2000;
            double era = 2 * Math.PI * ((0.7790572732640 + 1.00273781191135448 * du) % 1.0);
            double t = (jdTt - J2000) / 36525.0;
            double poly = 0.014506 + 4612.156534 * t + 1.3915817 * t * t - 0.00000044 * t * t * t
                          - 0.000029956 * Math.Pow(t, 4) - 0.0000000368 * Math.Pow(t, 5);
            double g = era + poly * Math.PI / (180.0 * 3600.0);
            g %= 2 * Math.PI; if (g < 0) g += 2 * Math.PI;
            return g;
        }
    }
}
