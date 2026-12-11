using System;

namespace PanchangCore
{
    /// <summary>Nutation in longitude/obliquity (Meeus ch. 22 series, 37 largest terms; error below 0.002 arcsec).</summary>
    internal static class Nutation
    {
        // D, M, M', F, Om, psi(1e-4"), psi*T, eps(1e-4"), eps*T
        private static readonly double[][] Terms =
        {
            new double[]{0,0,0,0,1,-171996,-174.2,92025,8.9}, new double[]{-2,0,0,2,2,-13187,-1.6,5736,-3.1},
            new double[]{0,0,0,2,2,-2274,-0.2,977,-0.5}, new double[]{0,0,0,0,2,2062,0.2,-895,0.5},
            new double[]{0,1,0,0,0,1426,-3.4,54,-0.1}, new double[]{0,0,1,0,0,712,0.1,-7,0},
            new double[]{-2,1,0,2,2,-517,1.2,224,-0.6}, new double[]{0,0,0,2,1,-386,-0.4,200,0},
            new double[]{0,0,1,2,2,-301,0,129,-0.1}, new double[]{-2,-1,0,2,2,217,-0.5,-95,0.3},
            new double[]{-2,0,1,0,0,-158,0,0,0}, new double[]{-2,0,0,2,1,129,0.1,-70,0},
            new double[]{0,0,-1,2,2,123,0,-53,0}, new double[]{2,0,0,0,0,63,0,0,0},
            new double[]{0,0,1,0,1,63,0.1,-33,0}, new double[]{2,0,-1,2,2,-59,0,26,0},
            new double[]{0,0,-1,0,1,-58,-0.1,32,0}, new double[]{0,0,1,2,1,-51,0,27,0},
            new double[]{-2,0,2,0,0,48,0,0,0}, new double[]{0,0,-2,2,1,46,0,-24,0},
            new double[]{2,0,0,2,2,-38,0,16,0}, new double[]{0,0,2,2,2,-31,0,13,0},
            new double[]{0,0,2,0,0,29,0,0,0}, new double[]{-2,0,1,2,2,29,0,-12,0},
            new double[]{0,0,0,2,0,26,0,0,0}, new double[]{-2,0,0,2,0,-22,0,0,0},
            new double[]{0,0,-1,2,1,21,0,-10,0}, new double[]{0,2,0,0,0,17,-0.1,0,0},
            new double[]{2,0,-1,0,1,16,0,-8,0}, new double[]{-2,2,0,2,2,-16,0.1,7,0},
            new double[]{0,1,0,0,1,-15,0,9,0}, new double[]{-2,0,1,0,1,-13,0,7,0},
            new double[]{0,-1,0,0,1,-12,0,6,0}, new double[]{0,0,2,-2,0,11,0,0,0},
            new double[]{2,0,-1,2,1,-10,0,5,0}, new double[]{2,0,1,2,2,-8,0,3,0},
            new double[]{0,1,0,2,2,7,0,0,0}
        };

        /// <summary>T = Julian centuries TT from J2000. Results in degrees.</summary>
        public static void Compute(double t, out double dpsiDeg, out double depsDeg)
        {
            const double R = Math.PI / 180.0;
            double d = 297.85036 + 445267.111480 * t - 0.0019142 * t * t + t * t * t / 189474.0;
            double m = 357.52772 + 35999.050340 * t - 0.0001603 * t * t - t * t * t / 300000.0;
            double mp = 134.96298 + 477198.867398 * t + 0.0086972 * t * t + t * t * t / 56250.0;
            double f = 93.27191 + 483202.017538 * t - 0.0036825 * t * t + t * t * t / 327270.0;
            double om = 125.04452 - 1934.136261 * t + 0.0020708 * t * t + t * t * t / 450000.0;
            double sp = 0, se = 0;
            foreach (var c in Terms)
            {
                double arg = (c[0] * d + c[1] * m + c[2] * mp + c[3] * f + c[4] * om) * R;
                sp += (c[5] + c[6] * t) * Math.Sin(arg);
                se += (c[7] + c[8] * t) * Math.Cos(arg);
            }
            dpsiDeg = sp * 1e-4 / 3600.0;
            depsDeg = se * 1e-4 / 3600.0;
        }
    }
}
