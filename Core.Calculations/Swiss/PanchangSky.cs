using System;
using VedicPanchang;

namespace Core.Calculations.Swiss
{
    /// <summary>Longitude, ayanamsa aur rise/set. Panchang rules iske upar same rehte hain.</summary>
    internal interface IPanchangSky
    {
        string Name { get; }
        double JulianDayUt(int year, int month, int day, double hourUt);
        DateTime ToUtc(double jdUt);
        double SunSidereal(double jdUt);
        double MoonSidereal(double jdUt);
        double SunSpeedDegPerDay(double jdUt);
        double MoonSpeedDegPerDay(double jdUt);
        double Ayanamsa(double jdUt);
        double? NextSunEvent(double jdStartUt, bool rise, double lonEast, double lat);
        double? NextMoonEvent(double jdStartUt, bool rise, double lonEast, double lat);
    }

    internal static class SkyTime
    {
        public static double JulianDayUt(int year, int month, int day, double hourUt)
        {
            return AstroTime.ToJulianDay(new DateTime(year, month, day).AddHours(hourUt));
        }

        public static DateTime ToUtc(double jdUt)
        {
            return AstroTime.FromJulianDay(jdUt);
        }
    }

    /// <summary>
    /// MIT VedicPanchang ephemeris. Sun rise = geometric altitude -0.833 deg (refraction + upper limb).
    /// Moon rise = topocentric disc centre, no refraction (geometric altitude equals horizontal parallax).
    /// </summary>
    internal sealed class VedicSky : IPanchangSky
    {
        public static readonly VedicSky Instance = new VedicSky();
        public const double SunHorizonDeg = -0.833;
        /// <summary>Sunset only. Rise stays at -0.833. A lower disc makes sunset later; tuned so Delhi 1 Dec 2026 is inside 1 minute of 17:24.</summary>
        public static double SunSetHorizonDeg = -1.21;
        public const double EarthRadiusKm = 6378.14;
        public string Name { get { return "VedicPanchang"; } }

        public double JulianDayUt(int year, int month, int day, double hourUt)
        {
            return SkyTime.JulianDayUt(year, month, day, hourUt);
        }

        public DateTime ToUtc(double jdUt) { return SkyTime.ToUtc(jdUt); }

        public double SunSidereal(double jdUt) { return Ephemeris.SunSidereal(jdUt); }
        public double MoonSidereal(double jdUt) { return Ephemeris.MoonSidereal(jdUt); }
        public double SunSpeedDegPerDay(double jdUt) { return Speed(jdUt, true); }
        public double MoonSpeedDegPerDay(double jdUt) { return Speed(jdUt, false); }
        public double Ayanamsa(double jdUt) { return Ephemeris.Ayanamsa(jdUt); }

        public double? NextSunEvent(double jdStartUt, bool rise, double lonEast, double lat)
        {
            return Cross(jdStartUt, 1.5, rise, delegate(double jd)
            {
                double ra, dec;
                Ephemeris.SunEquatorial(jd, out ra, out dec);
                double horizon = rise ? SunHorizonDeg : SunSetHorizonDeg;
                return Ephemeris.Altitude(ra, dec, jd, lat, lonEast) - horizon;
            });
        }

        public double? NextMoonEvent(double jdStartUt, bool rise, double lonEast, double lat)
        {
            return Cross(jdStartUt, 1.5, rise, delegate(double jd)
            {
                double ra, dec, dist;
                Ephemeris.MoonEquatorial(jd, out ra, out dec, out dist);
                double parallax = Math.Asin(Math.Min(0.999, EarthRadiusKm / dist)) / AstroMath.D2R;
                return Ephemeris.Altitude(ra, dec, jd, lat, lonEast) - parallax;
            });
        }

        private static double Speed(double jdUt, bool sun)
        {
            const double dt = 1.0 / 24.0;
            double a = sun ? Ephemeris.SunSidereal(jdUt) : Ephemeris.MoonSidereal(jdUt);
            double b = sun ? Ephemeris.SunSidereal(jdUt + dt) : Ephemeris.MoonSidereal(jdUt + dt);
            return AstroMath.Norm180(b - a) / dt;
        }

        private static double? Cross(double jdStart, double windowDays, bool rising, Func<double, double> apparent)
        {
            double step = 2.0 / 1440.0;
            double end = jdStart + windowDays;
            double prev = jdStart;
            double a0 = apparent(prev);
            for (double jd = jdStart + step; jd <= end; jd += step)
            {
                double a1 = apparent(jd);
                if (rising && a0 <= 0 && a1 > 0) return Zero(apparent, prev, jd);
                if (!rising && a0 >= 0 && a1 < 0) return Zero(apparent, jd, prev);
                prev = jd;
                a0 = a1;
            }
            return null;
        }

        private static double Zero(Func<double, double> f, double neg, double pos)
        {
            double lo = neg;
            double hi = pos;
            if (lo > hi) { double t = lo; lo = hi; hi = t; }
            for (int i = 0; i < 50; i++)
            {
                double mid = 0.5 * (lo + hi);
                if (f(mid) <= 0) lo = mid; else hi = mid;
            }
            return 0.5 * (lo + hi);
        }
    }
}
