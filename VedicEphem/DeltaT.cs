using System;

namespace VedicEphem
{
    /// <summary>Delta-T (TT - UT) in seconds. Yearly observed/predicted values 1900..2027, linear interpolation.</summary>
    internal static class DeltaTModel
    {
        private const int FirstYear = 1900;
        private static readonly double[] Table = new double[]
        {
            -1.99, -0.76, 0.61, 2.05, 3.50, 4.91, 6.23, 7.48,
            8.68, 9.89, 11.13, 12.43, 13.74, 15.05, 16.31, 17.47,
            18.51, 19.43, 20.25, 20.97, 21.61, 22.18, 22.68, 23.12,
            23.48, 23.78, 24.02, 24.19, 24.31, 24.39, 24.42, 24.41,
            24.37, 24.32, 24.24, 24.16, 24.08, 24.04, 24.06, 24.17,
            24.42, 24.83, 25.35, 25.92, 26.51, 27.05, 27.50, 27.89,
            28.24, 28.58, 28.93, 29.32, 29.70, 30.18, 30.62, 31.07,
            31.35, 31.68, 32.18, 32.68, 33.15, 33.59, 34.00, 34.47,
            35.03, 35.73, 36.54, 37.43, 38.29, 39.20, 40.18, 41.17,
            42.23, 43.37, 44.49, 45.48, 46.46, 47.52, 48.54, 49.59,
            50.54, 51.38, 52.17, 52.96, 53.79, 54.34, 54.87, 55.32,
            55.82, 56.30, 56.86, 57.57, 58.31, 59.12, 59.99, 60.79,
            61.63, 62.30, 62.97, 63.47, 63.83, 64.09, 64.30, 64.47,
            64.57, 64.69, 64.85, 65.15, 65.46, 65.78, 66.07, 66.32,
            66.60, 66.91, 67.28, 67.64, 68.10, 68.59, 68.97, 69.22,
            69.36, 69.36, 69.29, 69.18, 69.10, 69.00, 68.90, 68.80
        };

        // Espenak-Meeus polynomial 2005-2050 (used only for shape beyond the table)
        private static double Poly2005(double y)
        {
            double t = y - 2000.0;
            return 62.92 + 0.32217 * t + 0.005589 * t * t;
        }

        public static double Seconds(double decimalYear)
        {
            int last = FirstYear + Table.Length - 1;
            if (decimalYear >= last)
                return Table[Table.Length - 1] + (Poly2005(decimalYear) - Poly2005(last));
            if (decimalYear <= FirstYear)
                return Table[0];
            int i = (int)Math.Floor(decimalYear) - FirstYear;
            double f = decimalYear - Math.Floor(decimalYear);
            return Table[i] + (Table[i + 1] - Table[i]) * f;
        }
    }
}
