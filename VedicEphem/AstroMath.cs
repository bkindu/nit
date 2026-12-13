using System;

namespace VedicEphem
{
    internal static class AstroMath
    {
        public const double Deg2Rad = Math.PI / 180.0;
        public const double Rad2Deg = 180.0 / Math.PI;
        public const double AS2Rad = Deg2Rad / 3600.0;
        public const double J2000 = 2451545.0;
        public const double AuKm = 149597870.7;
        public const double CKmS = 299792.458;

        public static double Norm360(double d)
        {
            d = d % 360.0;
            if (d < 0) d += 360.0;
            return d;
        }

        public static double Norm180(double d)
        {
            d = Norm360(d);
            if (d > 180.0) d -= 360.0;
            return d;
        }

        /// <summary>Gregorian calendar Julian Day. hour may be outside 0..24 (it is simply added as a fraction of a day).</summary>
        public static double JulianDay(int year, int month, int day, double hour)
        {
            int y = year, m = month;
            if (m <= 2) { y -= 1; m += 12; }
            int a = y / 100;
            int b = 2 - a + a / 4;
            double jd = Math.Floor(365.25 * (y + 4716)) + Math.Floor(30.6001 * (m + 1)) + day + b - 1524.5;
            return jd + hour / 24.0;
        }

        public static double DecimalYear(double jd)
        {
            return 2000.0 + (jd - 2451544.5) / 365.25;
        }

        // ---------- rotation helpers (SOFA convention) ----------
        private static double[,] Rz(double a)
        {
            double c = Math.Cos(a), s = Math.Sin(a);
            return new double[,] { { c, s, 0 }, { -s, c, 0 }, { 0, 0, 1 } };
        }

        private static double[,] Rx(double a)
        {
            double c = Math.Cos(a), s = Math.Sin(a);
            return new double[,] { { 1, 0, 0 }, { 0, c, s }, { 0, -s, c } };
        }

        public static double[,] Mul(double[,] a, double[,] b)
        {
            double[,] r = new double[3, 3];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    r[i, j] = a[i, 0] * b[0, j] + a[i, 1] * b[1, j] + a[i, 2] * b[2, j];
            return r;
        }

        public static double[] Mul(double[,] a, double[] v)
        {
            return new double[]
            {
                a[0,0]*v[0]+a[0,1]*v[1]+a[0,2]*v[2],
                a[1,0]*v[0]+a[1,1]*v[1]+a[1,2]*v[2],
                a[2,0]*v[0]+a[2,1]*v[1]+a[2,2]*v[2]
            };
        }

        public static double[,] Transpose(double[,] a)
        {
            double[,] r = new double[3, 3];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    r[i, j] = a[j, i];
            return r;
        }

        public static double Norm(double[] v)
        {
            return Math.Sqrt(v[0] * v[0] + v[1] * v[1] + v[2] * v[2]);
        }

        // ---------- IAU 2006 precession (Fukushima-Williams angles) ----------
        /// <param name="t">Julian centuries TT since J2000</param>
        public static void FwAngles(double t, out double gam, out double phi, out double psi, out double epsA)
        {
            gam = (-0.052928 + (10.556378 + (0.4932044 + (-0.00031238 + (-0.000002788 + 0.0000000260 * t) * t) * t) * t) * t) * AS2Rad;
            phi = (84381.412819 + (-46.811016 + (0.0511268 + (0.00053289 + (-0.000000440 - 0.0000000176 * t) * t) * t) * t) * t) * AS2Rad;
            psi = (-0.041775 + (5038.481484 + (1.5584175 + (-0.00018522 + (-0.000026452 - 0.0000000148 * t) * t) * t) * t) * t) * AS2Rad;
            epsA = (84381.406 + (-46.836769 + (-0.0001831 + (0.00200340 + (-0.000000576 - 0.0000000434 * t) * t) * t) * t) * t) * AS2Rad;
        }

        /// <summary>Mean obliquity of date (IAU 2006), radians.</summary>
        public static double MeanObliquity(double t)
        {
            double g, p, s, e;
            FwAngles(t, out g, out p, out s, out e);
            return e;
        }

        /// <summary>Matrix: GCRS/ICRS equatorial vector -> mean ecliptic &amp; mean equinox of date.</summary>
        public static double[,] EclipticOfDate(double t)
        {
            double gam, phi, psi, eps;
            FwAngles(t, out gam, out phi, out psi, out eps);
            return Mul(Rz(-psi), Mul(Rx(phi), Rz(gam)));
        }

        // ---------- IAU 1980 nutation (106 terms) ----------
        // l, l', F, D, Omega, dpsi sin (0.1 mas), dpsi sin*t, deps cos, deps cos*t
        private static readonly double[,] Nut = new double[,]
        {
            {0,0,0,0,1,-171996,-174.2,92025,8.9},{0,0,0,0,2,2062,0.2,-895,0.5},{-2,0,2,0,1,46,0,-24,0},
            {2,0,-2,0,0,11,0,0,0},{-2,0,2,0,2,-3,0,1,0},{1,-1,0,-1,0,-3,0,0,0},{0,-2,2,-2,1,-2,0,1,0},
            {2,0,-2,0,1,1,0,0,0},{0,0,2,-2,2,-13187,-1.6,5736,-3.1},{0,1,0,0,0,1426,-3.4,54,-0.1},
            {0,1,2,-2,2,-517,1.2,224,-0.6},{0,-1,2,-2,2,217,-0.5,-95,0.3},{0,0,2,-2,1,129,0.1,-70,0},
            {2,0,0,-2,0,48,0,1,0},{0,0,2,-2,0,-22,0,0,0},{0,2,0,0,0,17,-0.1,0,0},{0,1,0,0,1,-15,0,9,0},
            {0,2,2,-2,2,-16,0.1,7,0},{0,-1,0,0,1,-12,0,6,0},{-2,0,0,2,1,-6,0,3,0},{0,-1,2,-2,1,-5,0,3,0},
            {2,0,0,-2,1,4,0,-2,0},{0,1,2,-2,1,4,0,-2,0},{1,0,0,-1,0,-4,0,0,0},{2,1,0,-2,0,1,0,0,0},
            {0,0,-2,2,1,1,0,0,0},{0,1,-2,2,0,-1,0,0,0},{0,1,0,0,2,1,0,0,0},{-1,0,0,1,1,1,0,0,0},
            {0,1,2,-2,0,-1,0,0,0},{0,0,2,0,2,-2274,-0.2,977,-0.5},{1,0,0,0,0,712,0.1,-7,0},
            {0,0,2,0,1,-386,-0.4,200,0},{1,0,2,0,2,-301,0,129,-0.1},{1,0,0,-2,0,-158,0,-1,0},
            {-1,0,2,0,2,123,0,-53,0},{0,0,0,2,0,63,0,-2,0},{1,0,0,0,1,63,0.1,-33,0},{-1,0,0,0,1,-58,-0.1,32,0},
            {-1,0,2,2,2,-59,0,26,0},{1,0,2,0,1,-51,0,27,0},{0,0,2,2,2,-38,0,16,0},{2,0,0,0,0,29,0,-1,0},
            {1,0,2,-2,2,29,0,-12,0},{2,0,2,0,2,-31,0,13,0},{0,0,2,0,0,26,0,-1,0},{-1,0,2,0,1,21,0,-10,0},
            {-1,0,0,2,1,16,0,-8,0},{1,0,0,-2,1,-13,0,7,0},{-1,0,2,2,1,-10,0,5,0},{1,1,0,-2,0,-7,0,0,0},
            {0,1,2,0,2,7,0,0,0},{0,-1,2,0,2,-7,0,3,0},{1,0,2,2,2,-8,0,3,0},{1,0,0,2,0,6,0,0,0},
            {2,0,2,-2,2,6,0,-3,0},{0,0,0,2,1,-6,0,3,0},{0,0,2,2,1,-7,0,3,0},{1,0,2,-2,1,6,0,-3,0},
            {0,0,0,-2,1,-5,0,3,0},{1,-1,0,0,0,5,0,0,0},{2,0,2,0,1,-5,0,3,0},{0,1,0,-2,0,-4,0,0,0},
            {1,0,-2,0,0,4,0,0,0},{0,0,0,1,0,-4,0,0,0},{1,1,0,0,0,-3,0,0,0},{1,0,2,0,0,3,0,0,0},
            {1,-1,2,0,2,-3,0,1,0},{-1,-1,2,2,2,-3,0,1,0},{-2,0,0,0,1,-2,0,1,0},{3,0,2,0,2,-3,0,1,0},
            {0,-1,2,2,2,-3,0,1,0},{1,1,2,0,2,2,0,-1,0},{-1,0,2,-2,1,-2,0,1,0},{2,0,0,0,1,2,0,-1,0},
            {1,0,0,0,2,-2,0,1,0},{3,0,0,0,0,2,0,0,0},{0,0,2,1,2,2,0,-1,0},{-1,0,0,0,2,1,0,-1,0},
            {1,0,0,-4,0,-1,0,0,0},{-2,0,2,2,2,1,0,-1,0},{-1,0,2,4,2,-2,0,1,0},{2,0,0,-4,0,-1,0,0,0},
            {1,1,2,-2,2,1,0,-1,0},{1,0,2,2,1,-1,0,1,0},{-2,0,2,4,2,-1,0,1,0},{-1,0,4,0,2,1,0,0,0},
            {1,-1,0,-2,0,1,0,0,0},{2,0,2,-2,1,1,0,-1,0},{2,0,2,2,2,-1,0,0,0},{1,0,0,2,1,-1,0,0,0},
            {0,0,4,-2,2,1,0,0,0},{3,0,2,-2,2,1,0,0,0},{1,0,2,-2,0,-1,0,0,0},{0,1,2,0,1,1,0,0,0},
            {-1,-1,0,2,1,1,0,0,0},{0,0,-2,0,1,-1,0,0,0},{0,0,2,-1,2,-1,0,0,0},{0,1,0,2,0,-1,0,0,0},
            {1,0,-2,-2,0,-1,0,0,0},{0,-1,2,0,1,-1,0,0,0},{1,1,0,-2,1,-1,0,0,0},{1,0,-2,2,0,-1,0,0,0},
            {2,0,0,2,0,1,0,0,0},{0,0,2,4,2,-1,0,0,0},{0,1,0,1,0,1,0,0,0}
        };

        /// <summary>Nutation in longitude and obliquity (radians), t = Julian centuries TT.</summary>
        public static void Nutation(double t, out double dpsi, out double deps)
        {
            double l = Norm360(134.96298139 + (477198.8673981 + (0.0086972 + t / 56250.0) * t) * t) * Deg2Rad;
            double lp = Norm360(357.52772333 + (35999.05034 + (-0.0001603 - t / 300000.0) * t) * t) * Deg2Rad;
            double f = Norm360(93.27191028 + (483202.0175381 + (-0.0036825 + t / 327270.0) * t) * t) * Deg2Rad;
            double d = Norm360(297.85036306 + (445267.11148 + (-0.0019142 + t / 189474.0) * t) * t) * Deg2Rad;
            double om = Norm360(125.04452222 + (-1934.1362608 + (0.0020708 + t / 450000.0) * t) * t) * Deg2Rad;

            double sp = 0.0, ce = 0.0;
            int n = Nut.GetLength(0);
            for (int i = n - 1; i >= 0; i--)
            {
                double arg = Nut[i, 0] * l + Nut[i, 1] * lp + Nut[i, 2] * f + Nut[i, 3] * d + Nut[i, 4] * om;
                sp += (Nut[i, 5] + Nut[i, 6] * t) * Math.Sin(arg);
                ce += (Nut[i, 7] + Nut[i, 8] * t) * Math.Cos(arg);
            }
            dpsi = sp * 1e-4 * AS2Rad;
            deps = ce * 1e-4 * AS2Rad;
        }

        // ---------- Sidereal time & ascendant ----------
        /// <summary>Greenwich mean sidereal time in degrees (UT).</summary>
        public static double GreenwichMeanSiderealDeg(double jdUT)
        {
            double d = jdUT - J2000;
            double t = d / 36525.0;
            double g = 280.46061837 + 360.98564736629 * d + 0.000387933 * t * t - t * t * t / 38710000.0;
            return Norm360(g);
        }

        /// <summary>Ascendant (tropical, true equinox) in degrees. armc/lat/eps in degrees.</summary>
        public static double Ascendant(double armcDeg, double latDeg, double epsTrueDeg)
        {
            double th = armcDeg * Deg2Rad, ph = latDeg * Deg2Rad, e = epsTrueDeg * Deg2Rad;
            double y = Math.Cos(th);
            double x = -(Math.Sin(th) * Math.Cos(e) + Math.Tan(ph) * Math.Sin(e));
            return Norm360(Math.Atan2(y, x) * Rad2Deg);
        }

        public static double MidHeaven(double armcDeg, double epsTrueDeg)
        {
            double th = armcDeg * Deg2Rad, e = epsTrueDeg * Deg2Rad;
            return Norm360(Math.Atan2(Math.Sin(th), Math.Cos(th) * Math.Cos(e)) * Rad2Deg);
        }

        // ---------- Mean nodes ----------
        /// <summary>Mean lunar ascending node (Rahu), degrees, mean equinox of date.</summary>
        public static double MeanNode(double t)
        {
            return Norm360(125.0445479 + (-1934.1362891 + (0.0020754 + (1.0 / 467441.0 - t / 60616000.0) * t) * t) * t);
        }
    }
}
