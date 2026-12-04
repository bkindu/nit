using System;

namespace VedicPanchang
{
    // Order matters: VedicCalendar.Stations uses "body < Body.Mercury" to reject non-planets.
    public enum Body { Sun, Moon, MeanRahu, MeanKetu, Mercury, Venus, Mars, Jupiter, Saturn }

    public static class AstroMath
    {
        public const double D2R = Math.PI / 180.0;
        public static double Norm360(double x) { x %= 360.0; if (x < 0) x += 360.0; return x; }
        /// <summary>Normalise to (-180,180]</summary>
        public static double Norm180(double x) { x = Norm360(x); if (x > 180.0) x -= 360.0; return x; }
    }

    public static class AstroTime
    {
        static readonly DateTime J2000 = new DateTime(2000, 1, 1, 12, 0, 0);
        public static double ToJulianDay(DateTime utc) { return (utc - J2000).TotalDays + 2451545.0; }
        public static DateTime FromJulianDay(double jd) { return J2000.AddDays(jd - 2451545.0); }

        /// <summary>Delta-T (TT-UT) in seconds, Espenak &amp; Meeus polynomials.</summary>
        public static double DeltaT(double jdUt)
        {
            double y = 2000.0 + (jdUt - 2451545.0) / 365.25, t;
            if (y < 1900) { double u = (y - 1820) / 100; return -20 + 32 * u * u; }
            if (y < 1920) { t = y - 1900; return -2.79 + 1.494119 * t - 0.0598939 * t * t + 0.0061966 * t * t * t - 0.000197 * t * t * t * t; }
            if (y < 1941) { t = y - 1920; return 21.20 + 0.84493 * t - 0.076100 * t * t + 0.0020936 * t * t * t; }
            if (y < 1961) { t = y - 1950; return 29.07 + 0.407 * t - t * t / 233 + t * t * t / 2547; }
            if (y < 1986) { t = y - 1975; return 45.45 + 1.067 * t - t * t / 260 - t * t * t / 718; }
            if (y < 2005) { t = y - 2000; return 63.86 + 0.3345 * t - 0.060374 * t * t + 0.0017275 * t * t * t + 0.000651814 * t * t * t * t + 0.00002373599 * t * t * t * t * t; }
            if (y < 2050) { t = y - 2000; return 62.92 + 0.32217 * t + 0.005589 * t * t; }
            if (y < 2150) { double u = (y - 1820) / 100; return -20 + 32 * u * u - 0.5628 * (2150 - y); }
            { double u = (y - 1820) / 100; return -20 + 32 * u * u; }
        }

        /// <summary>Julian centuries of TT since J2000 for a UT Julian day.</summary>
        public static double CenturiesTT(double jdUt) { return (jdUt + DeltaT(jdUt) / 86400.0 - 2451545.0) / 36525.0; }
    }

    /// <summary>
    /// Sun / Moon / lunar-node positions and Lahiri ayanamsa. All times are Julian Day UT.
    /// Longitudes are degrees. "Tropical" = referred to the mean equinox of date (aberration included).
    /// Sidereal = tropical - mean Lahiri ayanamsa.
    /// </summary>
    public static class Ephemeris
    {
        /// <summary>Mean Lahiri (Chitrapaksha) ayanamsa at J2000.0 in degrees. Adjust here to calibrate.</summary>
        public static double AyanamsaAtJ2000 = 23.857092;

        static double Series(double[,] t, double tau)
        {
            double s = 0;
            for (int i = 0; i < t.GetLength(0); i++) s += t[i, 0] * Math.Cos(t[i, 1] + t[i, 2] * tau);
            return s;
        }

        /// <summary>Mean Lahiri ayanamsa (degrees) for the given instant.</summary>
        public static double Ayanamsa(double jdUt)
        {
            double T = AstroTime.CenturiesTT(jdUt);
            return AyanamsaAtJ2000 + (5028.796195 * T + 1.1054348 * T * T) / 3600.0;
        }

        // ---------------------------------------------------------------- Sun
        internal static double SunDistanceAU(double T)
        {
            double e = 0.016708634 - 0.000042037 * T;
            double M = AstroMath.D2R * (357.52911 + 35999.05029 * T);
            double C = (1.914602 - 0.004817 * T) * Math.Sin(M) + 0.019993 * Math.Sin(2 * M) + 0.000289 * Math.Sin(3 * M);
            double v = M + AstroMath.D2R * C;
            return 1.000001018 * (1 - e * e) / (1 + e * Math.Cos(v));
        }

        /// <summary>Geocentric tropical longitude of the Sun (mean equinox of date, aberration corrected).</summary>
        public static double SunLongitude(double jdUt)
        {
            double T = AstroTime.CenturiesTT(jdUt), tau = T / 10.0;
            double L = (Series(Tables.EarthL0, tau) + Series(Tables.EarthL1, tau) * tau + Series(Tables.EarthL2, tau) * tau * tau
                      + Series(Tables.EarthL3, tau) * tau * tau * tau + Series(Tables.EarthL4, tau) * Math.Pow(tau, 4)
                      + Series(Tables.EarthL5, tau) * Math.Pow(tau, 5)) / 1e8;
            double lon = L / AstroMath.D2R + 180.0;
            lon -= 0.09033 / 3600.0;                         // VSOP -> FK5
            lon -= 20.4898 / 3600.0 / SunDistanceAU(T);      // aberration
            return AstroMath.Norm360(lon);
        }

        // --------------------------------------------------------------- Moon
        static void MoonArgs(double T, out double Lp, out double D, out double M, out double Mp, out double F)
        {
            double T2 = T * T, T3 = T2 * T, T4 = T3 * T;
            Lp = AstroMath.Norm360(218.3164477 + 481267.88123421 * T - 0.0015786 * T2 + T3 / 538841.0 - T4 / 65194000.0);
            D = AstroMath.Norm360(297.8501921 + 445267.1114034 * T - 0.0018819 * T2 + T3 / 545868.0 - T4 / 113065000.0);
            M = AstroMath.Norm360(357.5291092 + 35999.0502909 * T - 0.0001536 * T2 + T3 / 24490000.0);
            Mp = AstroMath.Norm360(134.9633964 + 477198.8675055 * T + 0.0087414 * T2 + T3 / 69699.0 - T4 / 14712000.0);
            F = AstroMath.Norm360(93.2720950 + 483202.0175233 * T - 0.0036539 * T2 - T3 / 3526000.0 + T4 / 863310000.0);
        }

        static double EFactor(double e, int m) { m = Math.Abs(m); return m == 0 ? 1.0 : (m == 1 ? e : e * e); }

        /// <summary>Geocentric tropical Moon longitude (mean equinox of date).</summary>
        public static double MoonLongitude(double jdUt)
        {
            double T = AstroTime.CenturiesTT(jdUt), Lp, D, M, Mp, F;
            MoonArgs(T, out Lp, out D, out M, out Mp, out F);
            double e = 1 - 0.002516 * T - 0.0000074 * T * T;
            double r = AstroMath.D2R;
            double sl = 0;
            for (int i = 0; i < Tables.MoonLR.GetLength(0); i++)
            {
                double arg = r * (Tables.MoonLR[i, 0] * D + Tables.MoonLR[i, 1] * M + Tables.MoonLR[i, 2] * Mp + Tables.MoonLR[i, 3] * F);
                sl += Tables.MoonLR[i, 4] * EFactor(e, Tables.MoonLR[i, 1]) * Math.Sin(arg);
            }
            double A1 = 119.75 + 131.849 * T, A2 = 53.09 + 479264.290 * T;
            sl += 3958 * Math.Sin(r * A1) + 1962 * Math.Sin(r * (Lp - F)) + 318 * Math.Sin(r * A2);
            return AstroMath.Norm360(Lp + sl / 1e6);
        }

        /// <summary>Full geocentric Moon position: tropical longitude, latitude (deg), distance (km).</summary>
        public static void MoonPosition(double jdUt, out double lon, out double lat, out double distKm)
        {
            double T = AstroTime.CenturiesTT(jdUt), Lp, D, M, Mp, F;
            MoonArgs(T, out Lp, out D, out M, out Mp, out F);
            double e = 1 - 0.002516 * T - 0.0000074 * T * T;
            double r = AstroMath.D2R;
            double sl = 0, sr = 0, sb = 0;
            for (int i = 0; i < Tables.MoonLR.GetLength(0); i++)
            {
                double arg = r * (Tables.MoonLR[i, 0] * D + Tables.MoonLR[i, 1] * M + Tables.MoonLR[i, 2] * Mp + Tables.MoonLR[i, 3] * F);
                double ef = EFactor(e, Tables.MoonLR[i, 1]);
                sl += Tables.MoonLR[i, 4] * ef * Math.Sin(arg);
                sr += Tables.MoonLR[i, 5] * ef * Math.Cos(arg);
            }
            for (int i = 0; i < Tables.MoonB.GetLength(0); i++)
            {
                double arg = r * (Tables.MoonB[i, 0] * D + Tables.MoonB[i, 1] * M + Tables.MoonB[i, 2] * Mp + Tables.MoonB[i, 3] * F);
                sb += Tables.MoonB[i, 4] * EFactor(e, Tables.MoonB[i, 1]) * Math.Sin(arg);
            }
            double A1 = 119.75 + 131.849 * T, A2 = 53.09 + 479264.290 * T, A3 = 313.45 + 481266.484 * T;
            sl += 3958 * Math.Sin(r * A1) + 1962 * Math.Sin(r * (Lp - F)) + 318 * Math.Sin(r * A2);
            sb += -2235 * Math.Sin(r * Lp) + 382 * Math.Sin(r * A3) + 175 * Math.Sin(r * (A1 - F)) + 175 * Math.Sin(r * (A1 + F))
                + 127 * Math.Sin(r * (Lp - Mp)) - 115 * Math.Sin(r * (Lp + Mp));
            lon = AstroMath.Norm360(Lp + sl / 1e6);
            lat = sb / 1e6;
            distKm = 385000.56 + sr / 1000.0;
        }

        /// <summary>Mean lunar ascending node (Rahu), tropical.</summary>
        public static double MeanNode(double jdUt)
        {
            double T = AstroTime.CenturiesTT(jdUt);
            return AstroMath.Norm360(125.0445479 - 1934.1362891 * T + 0.0020754 * T * T + T * T * T / 467441.0 - T * T * T * T / 60616000.0);
        }

        // ------------------------------------------------- generic Swiss-like API
        /// <summary>Tropical (mean equinox of date) longitude of a body.</summary>
        public static double TropicalLongitude(double jdUt, Body body)
        {
            switch (body)
            {
                case Body.Sun: return SunLongitude(jdUt);
                case Body.Moon: return MoonLongitude(jdUt);
                case Body.MeanRahu: return MeanNode(jdUt);
                case Body.MeanKetu: return AstroMath.Norm360(MeanNode(jdUt) + 180.0);
                default: return Planets.GeocentricLongitude(body, jdUt);   // Mercury..Saturn
            }
        }

        /// <summary>Sidereal (Lahiri) longitude of a body, 0..360.</summary>
        public static double SiderealLongitude(double jdUt, Body body)
        {
            return AstroMath.Norm360(TropicalLongitude(jdUt, body) - Ayanamsa(jdUt));
        }

        public static double SunSidereal(double jdUt) { return AstroMath.Norm360(SunLongitude(jdUt) - Ayanamsa(jdUt)); }
        public static double MoonSidereal(double jdUt) { return AstroMath.Norm360(MoonLongitude(jdUt) - Ayanamsa(jdUt)); }
        /// <summary>Moon-Sun elongation 0..360 (tithi = floor(x/12)+1).</summary>
        public static double Elongation(double jdUt) { return AstroMath.Norm360(MoonLongitude(jdUt) - SunLongitude(jdUt)); }

        // ---------------------------------------------- apparent place, rise/set
        public static void Nutation(double T, out double dpsiDeg, out double depsDeg)
        {
            double r = AstroMath.D2R;
            double om = 125.04452 - 1934.136261 * T;
            double L = 280.4665 + 36000.7698 * T, Lm = 218.3165 + 481267.8813 * T;
            dpsiDeg = (-17.20 * Math.Sin(r * om) - 1.32 * Math.Sin(2 * r * L) - 0.23 * Math.Sin(2 * r * Lm) + 0.21 * Math.Sin(2 * r * om)) / 3600.0;
            depsDeg = (9.20 * Math.Cos(r * om) + 0.57 * Math.Cos(2 * r * L) + 0.10 * Math.Cos(2 * r * Lm) - 0.09 * Math.Cos(2 * r * om)) / 3600.0;
        }

        static void ToEquatorial(double lonDeg, double latDeg, double epsDeg, out double raDeg, out double decDeg)
        {
            double r = AstroMath.D2R, l = lonDeg * r, b = latDeg * r, e = epsDeg * r;
            raDeg = AstroMath.Norm360(Math.Atan2(Math.Sin(l) * Math.Cos(e) - Math.Tan(b) * Math.Sin(e), Math.Cos(l)) / r);
            decDeg = Math.Asin(Math.Sin(b) * Math.Cos(e) + Math.Cos(b) * Math.Sin(e) * Math.Sin(l)) / r;
        }

        static double Obliquity(double T)
        {
            return 23.0 + 26.0 / 60.0 + 21.448 / 3600.0 - (46.8150 * T + 0.00059 * T * T - 0.001813 * T * T * T) / 3600.0;
        }

        /// <summary>Greenwich apparent sidereal time in degrees.</summary>
        public static double GreenwichApparentSiderealTime(double jdUt)
        {
            double T = (jdUt - 2451545.0) / 36525.0;
            double gmst = 280.46061837 + 360.98564736629 * (jdUt - 2451545.0) + 0.000387933 * T * T - T * T * T / 38710000.0;
            double Tt = AstroTime.CenturiesTT(jdUt), dpsi, deps;
            Nutation(Tt, out dpsi, out deps);
            double eps = Obliquity(Tt) + deps;
            return AstroMath.Norm360(gmst + dpsi * Math.Cos(AstroMath.D2R * eps));
        }

        public static void SunEquatorial(double jdUt, out double ra, out double dec)
        {
            double T = AstroTime.CenturiesTT(jdUt), dpsi, deps;
            Nutation(T, out dpsi, out deps);
            ToEquatorial(SunLongitude(jdUt) + dpsi, 0.0, Obliquity(T) + deps, out ra, out dec);
        }

        public static void MoonEquatorial(double jdUt, out double ra, out double dec, out double distKm)
        {
            double T = AstroTime.CenturiesTT(jdUt), dpsi, deps, lon, lat;
            Nutation(T, out dpsi, out deps);
            MoonPosition(jdUt, out lon, out lat, out distKm);
            ToEquatorial(lon + dpsi, lat, Obliquity(T) + deps, out ra, out dec);
        }

        /// <summary>Geometric altitude (deg) of an equatorial point for an observer.</summary>
        public static double Altitude(double raDeg, double decDeg, double jdUt, double latDeg, double lonEastDeg)
        {
            double H = (GreenwichApparentSiderealTime(jdUt) + lonEastDeg - raDeg) * AstroMath.D2R;
            double phi = latDeg * AstroMath.D2R, d = decDeg * AstroMath.D2R;
            double s = Math.Sin(phi) * Math.Sin(d) + Math.Cos(phi) * Math.Cos(d) * Math.Cos(H);
            return Math.Asin(Math.Max(-1.0, Math.Min(1.0, s))) / AstroMath.D2R;
        }
    }
}
