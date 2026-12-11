using System;

namespace PanchangCore
{
    internal sealed class ChartAngles
    {
        public double AscTropical, McTropical, Ramc, Eps, Dpsi, AyanamsaTrue, Latitude;
        public double JdUt, JdTt;
    }

    /// <summary>Ascendant, MC and house cusps (Placidus / Porphyry). Cusps are 1-based arrays [1..12], tropical true-equinox degrees.</summary>
    internal static class HouseMath
    {
        private const double R = Math.PI / 180.0;

        public static ChartAngles Angles(double jdUt, double latDeg, double lonDeg)
        {
            double jdTt = jdUt + TimeScale.DeltaT(jdUt) / 86400.0;
            double t = (jdTt - TimeScale.J2000) / 36525.0;
            double dpsi, deps;
            Nutation.Compute(t, out dpsi, out deps);
            double g, ph, ps, epsa;
            Ephemeris.PrecessionAngles(t, out g, out ph, out ps, out epsa);
            double eps = epsa / R + deps;                               // true obliquity, degrees
            double gast = TimeScale.Gmst(jdUt, jdTt) / R + dpsi * Math.Cos(eps * R);
            double ramc = TimeScale.Norm360(gast + lonDeg);
            double r = ramc * R, e = eps * R, phi = latDeg * R;
            var a = new ChartAngles();
            a.AscTropical = TimeScale.Norm360(Math.Atan2(Math.Cos(r), -(Math.Sin(r) * Math.Cos(e) + Math.Tan(phi) * Math.Sin(e))) / R);
            a.McTropical = TimeScale.Norm360(Math.Atan2(Math.Sin(r), Math.Cos(r) * Math.Cos(e)) / R);
            a.Ramc = ramc; a.Eps = eps; a.Dpsi = dpsi; a.Latitude = latDeg; a.JdUt = jdUt; a.JdTt = jdTt;
            a.AyanamsaTrue = Ephemeris.LahiriAyanamsa(jdTt) + dpsi;     // mean ayanamsa + nutation, as Swiss does for houses
            return a;
        }

        private static double LamFromRa(double raDeg, double e)
        {
            return TimeScale.Norm360(Math.Atan2(Math.Sin(raDeg * R), Math.Cos(raDeg * R) * Math.Cos(e)) / R);
        }

        public static double[] Placidus(ChartAngles a)
        {
            double e = a.Eps * R, phi = a.Latitude * R;
            var c = new double[13];
            c[1] = a.AscTropical; c[10] = a.McTropical;
            c[4] = TimeScale.Norm360(a.McTropical + 180); c[7] = TimeScale.Norm360(a.AscTropical + 180);
            int[] houses = { 11, 12, 2, 3 };
            double[] frac = { 1.0 / 3, 2.0 / 3, 1.0 / 3, 2.0 / 3 };
            bool[] above = { true, true, false, false };
            double[] init = { 30, 60, 120, 150 };
            for (int i = 0; i < 4; i++)
            {
                double ra = a.Ramc + init[i];
                for (int k = 0; k < 80; k++)
                {
                    double lam = LamFromRa(ra, e);
                    double dec = Math.Asin(Math.Sin(e) * Math.Sin(lam * R));
                    double x = -Math.Tan(phi) * Math.Tan(dec);
                    if (x > 1) x = 1; if (x < -1) x = -1;
                    double dsa = Math.Acos(x) / R, nsa = 180 - dsa;
                    double nra = a.Ramc + (above[i] ? dsa * frac[i] : dsa + nsa * frac[i]);
                    if (Math.Abs(nra - ra) < 1e-10) { ra = nra; break; }
                    ra = nra;
                }
                c[houses[i]] = LamFromRa(ra, e);
            }
            c[5] = TimeScale.Norm360(c[11] + 180); c[6] = TimeScale.Norm360(c[12] + 180);
            c[8] = TimeScale.Norm360(c[2] + 180); c[9] = TimeScale.Norm360(c[3] + 180);
            return c;
        }

        public static double[] Porphyry(ChartAngles a)
        {
            double asc = a.AscTropical, mc = a.McTropical, ic = TimeScale.Norm360(mc + 180), dsc = TimeScale.Norm360(asc + 180);
            var c = new double[13];
            c[1] = asc; c[10] = mc; c[4] = ic; c[7] = dsc;
            Tri(mc, asc, out c[11], out c[12]); Tri(asc, ic, out c[2], out c[3]);
            Tri(ic, dsc, out c[5], out c[6]); Tri(dsc, mc, out c[8], out c[9]);
            return c;
        }

        private static void Tri(double from, double to, out double c1, out double c2)
        {
            double d = TimeScale.Norm360(to - from);
            c1 = TimeScale.Norm360(from + d / 3); c2 = TimeScale.Norm360(from + 2 * d / 3);
        }
    }
}
