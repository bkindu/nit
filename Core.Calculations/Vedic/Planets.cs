using System;

namespace VedicPanchang
{
    /// <summary>
    /// Mercury..Saturn geocentric tropical longitudes from Keplerian elements with the main Jupiter/Saturn
    /// perturbations (P. Schlyter's method). Accuracy about 1-2 arcminutes: fine for rashi/nakshatra,
    /// vakri/margi (stations within a few hours) and uday/asta. Not a substitute for DE440 for precise work.
    /// </summary>
    internal static class Planets
    {
        // N0,N1, i0,i1, w0,w1, a, e0,e1, M0,M1   (angles deg, rates deg/day, d = days since 1999-12-31 0h TT)
        static readonly double[][] El = {
            new[]{48.3313,3.24587E-5,7.0047,5.00E-8,29.1241,1.01444E-5,0.387098,0.205635,5.59E-10,168.6562,4.0923344368},   // Mercury
            new[]{76.6799,2.46590E-5,3.3946,2.75E-8,54.8910,1.38374E-5,0.723330,0.006773,-1.302E-9,48.0052,1.6021302244},   // Venus
            new[]{49.5574,2.11081E-5,1.8497,-1.78E-8,286.5016,2.92961E-5,1.523688,0.093405,2.516E-9,18.6021,0.5240207766}, // Mars
            new[]{100.4542,2.76854E-5,1.3030,-1.557E-7,273.8777,1.64505E-5,5.20256,0.048498,4.469E-9,19.8950,0.0830853001},// Jupiter
            new[]{113.6634,2.38980E-5,2.4886,-1.081E-7,339.3939,2.97661E-5,9.55475,0.055546,-9.499E-9,316.9670,0.0334442282} // Saturn
        };

        static int Idx(Body b)
        {
            switch (b) { case Body.Mercury: return 0; case Body.Venus: return 1; case Body.Mars: return 2; case Body.Jupiter: return 3; default: return 4; }
        }

        static double MeanAnomaly(int i, double d) { return AstroMath.Norm360(El[i][9] + El[i][10] * d); }

        public static double GeocentricLongitude(Body body, double jdUt)
        {
            double d = jdUt + AstroTime.DeltaT(jdUt) / 86400.0 - 2451543.5;
            int i = Idx(body);
            double[] e = El[i];
            double R = AstroMath.D2R;
            double N = e[0] + e[1] * d, inc = e[2] + e[3] * d, w = e[4] + e[5] * d, a = e[6], ecc = e[7] + e[8] * d;
            double M = MeanAnomaly(i, d);
            double E = M + ecc / R * Math.Sin(M * R) * (1 + ecc * Math.Cos(M * R));
            for (int k = 0; k < 6; k++)
                E = E - (E - ecc / R * Math.Sin(E * R) - M) / (1 - ecc * Math.Cos(E * R));
            double xv = a * (Math.Cos(E * R) - ecc), yv = a * Math.Sqrt(1 - ecc * ecc) * Math.Sin(E * R);
            double v = Math.Atan2(yv, xv) / R, r = Math.Sqrt(xv * xv + yv * yv);
            double vw = (v + w) * R, Nr = N * R, ir = inc * R;
            double xh = r * (Math.Cos(Nr) * Math.Cos(vw) - Math.Sin(Nr) * Math.Sin(vw) * Math.Cos(ir));
            double yh = r * (Math.Sin(Nr) * Math.Cos(vw) + Math.Cos(Nr) * Math.Sin(vw) * Math.Cos(ir));
            double zh = r * Math.Sin(vw) * Math.Sin(ir);
            double lon = Math.Atan2(yh, xh) / R, lat = Math.Atan2(zh, Math.Sqrt(xh * xh + yh * yh)) / R;
            if (body == Body.Jupiter || body == Body.Saturn)
            {
                double Mj = MeanAnomaly(3, d) * R, Ms = MeanAnomaly(4, d) * R;
                if (body == Body.Jupiter)
                    lon += -0.332 * Math.Sin(2 * Mj - 5 * Ms - 67.6 * R) - 0.056 * Math.Sin(2 * Mj - 2 * Ms + 21 * R)
                         + 0.042 * Math.Sin(3 * Mj - 5 * Ms + 21 * R) - 0.036 * Math.Sin(Mj - 2 * Ms)
                         + 0.022 * Math.Cos(Mj - Ms) + 0.023 * Math.Sin(2 * Mj - 3 * Ms + 52 * R) - 0.016 * Math.Sin(Mj - 5 * Ms - 69 * R);
                else
                {
                    lon += 0.812 * Math.Sin(2 * Mj - 5 * Ms - 67.6 * R) - 0.229 * Math.Cos(2 * Mj - 4 * Ms - 2 * R)
                         + 0.119 * Math.Sin(Mj - 2 * Ms - 3 * R) + 0.046 * Math.Sin(2 * Mj - 6 * Ms - 69 * R) + 0.014 * Math.Sin(Mj - 3 * Ms + 32 * R);
                    lat += -0.020 * Math.Cos(2 * Mj - 4 * Ms - 2 * R) + 0.018 * Math.Sin(2 * Mj - 6 * Ms - 49 * R);
                }
            }
            // heliocentric -> geocentric: add the Sun's geocentric vector
            double T = AstroTime.CenturiesTT(jdUt);
            double sl = Ephemeris.SunLongitude(jdUt) * R, sr = Ephemeris.SunDistanceAU(T);
            double x = r * Math.Cos(lat * R) * Math.Cos(lon * R) + sr * Math.Cos(sl);
            double y = r * Math.Cos(lat * R) * Math.Sin(lon * R) + sr * Math.Sin(sl);
            return AstroMath.Norm360(Math.Atan2(y, x) / R);
        }
    }

    /// <summary>Root finding on periodic angles (degrees).</summary>
    internal static class Solver
    {
        /// <summary>Newton refinement of the time at which angle(jd) == target (mod 360).</summary>
        public static double Refine(Func<double, double> f, double target, double jd)
        {
            const double h = 1e-3;
            for (int i = 0; i < 12; i++)
            {
                double diff = AstroMath.Norm180(f(jd) - target);
                double der = AstroMath.Norm180(f(jd + h) - f(jd)) / h;
                if (Math.Abs(der) < 1e-6) break;
                double dt = diff / der;
                jd -= dt;
                if (Math.Abs(dt) < 1e-8) break;
            }
            return jd;
        }

        /// <summary>First time after jd0 that f reaches target; rate = mean deg/day.</summary>
        public static double Forward(Func<double, double> f, double target, double jd0, double rate)
        {
            double d = AstroMath.Norm360(target - f(jd0));
            return Refine(f, target, jd0 + d / rate);
        }

        /// <summary>Last time before jd0 that f was at target.</summary>
        public static double Backward(Func<double, double> f, double target, double jd0, double rate)
        {
            double d = AstroMath.Norm360(f(jd0) - target);
            return Refine(f, target, jd0 - d / rate);
        }

        /// <summary>Bisection of g between a (g(a)&lt;0 or &gt;0) and b where the sign differs.</summary>
        public static double Bisect(Func<double, double> g, double a, double b)
        {
            double ga = g(a);
            for (int i = 0; i < 60 && (b - a) > 1e-8; i++)
            {
                double m = 0.5 * (a + b), gm = g(m);
                if ((gm < 0) == (ga < 0)) { a = m; ga = gm; } else b = m;
            }
            return 0.5 * (a + b);
        }
    }
}
