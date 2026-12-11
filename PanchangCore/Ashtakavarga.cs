using System;

namespace PanchangCore
{
    public sealed class AshtakavargaResult
    {
        /// <summary>Rows: Sun, Moon, Mars, Mercury, Jupiter, Venus, Saturn, Lagna. Columns: sign Aries..Pisces.</summary>
        public int[][] Bav { get; set; }
        /// <summary>Sarvashtakavarga by sign (sum of the 7 planet rows).</summary>
        public int[] Sav { get; set; }
        public static readonly string[] Rows = { "Sun", "Moon", "Mars", "Mercury", "Jupiter", "Venus", "Saturn", "Lagna" };
    }

    internal static class Ashtakavarga
    {
        // Brihat Parashara Hora Shastra tables. Target row -> contributors (Sun, Moon, Mars, Mercury, Jupiter, Venus, Saturn, Lagna) -> houses.
        private static readonly int[][][] Tables =
        {
            /* Sun     */ new[] { new[]{1,2,4,7,8,9,10,11}, new[]{3,6,10,11}, new[]{1,2,4,7,8,9,10,11}, new[]{3,5,6,9,10,11,12}, new[]{5,6,9,11}, new[]{6,7,12}, new[]{1,2,4,7,8,9,10,11}, new[]{3,4,6,10,11,12} },
            /* Moon    */ new[] { new[]{3,6,7,8,10,11}, new[]{1,3,6,7,10,11}, new[]{2,3,5,6,9,10,11}, new[]{1,3,4,5,7,8,10,11}, new[]{1,4,7,8,10,11,12}, new[]{3,4,5,7,9,10,11}, new[]{3,5,6,11}, new[]{3,6,10,11} },
            /* Mars    */ new[] { new[]{3,5,6,10,11}, new[]{3,6,11}, new[]{1,2,4,7,8,10,11}, new[]{3,5,6,11}, new[]{6,10,11,12}, new[]{6,8,11,12}, new[]{1,4,7,8,9,10,11}, new[]{1,3,6,10,11} },
            /* Mercury */ new[] { new[]{5,6,9,11,12}, new[]{2,4,6,8,10,11}, new[]{1,2,4,7,8,9,10,11}, new[]{1,3,5,6,9,10,11,12}, new[]{6,8,11,12}, new[]{1,2,3,4,5,8,9,11}, new[]{1,2,4,7,8,9,10,11}, new[]{1,2,4,6,8,10,11} },
            /* Jupiter */ new[] { new[]{1,2,3,4,7,8,9,10,11}, new[]{2,5,7,9,11}, new[]{1,2,4,7,8,10,11}, new[]{1,2,4,5,6,9,10,11}, new[]{1,2,3,4,7,8,10,11}, new[]{2,5,6,9,10,11}, new[]{3,5,6,12}, new[]{1,2,4,5,6,7,9,10,11} },
            /* Venus   */ new[] { new[]{8,11,12}, new[]{1,2,3,4,5,8,9,11,12}, new[]{3,4,6,9,11,12}, new[]{3,5,6,9,11}, new[]{5,8,9,10,11}, new[]{1,2,3,4,5,8,9,10,11}, new[]{3,4,5,8,9,10,11}, new[]{1,2,3,4,5,8,9,11} },
            /* Saturn  */ new[] { new[]{1,2,4,7,8,10,11}, new[]{3,6,11}, new[]{3,5,6,10,11,12}, new[]{6,8,9,10,11,12}, new[]{5,6,11,12}, new[]{6,11,12}, new[]{3,5,6,11}, new[]{1,3,4,6,10,11} },
            /* Lagna   */ new[] { new[]{3,4,6,10,11,12}, new[]{3,6,10,11,12}, new[]{1,3,6,10,11}, new[]{1,2,4,6,8,10,11}, new[]{1,2,4,5,6,7,9,10,11}, new[]{1,2,3,4,5,8,9}, new[]{1,3,4,6,10,11}, new[]{3,6,10,11} }
        };

        /// <param name="signOf">Sign index (0..11) of Sun, Moon, Mars, Mercury, Jupiter, Venus, Saturn, Lagna in that order.</param>
        public static AshtakavargaResult Compute(int[] signOf)
        {
            var bav = new int[8][];
            for (int target = 0; target < 8; target++)
            {
                bav[target] = new int[12];
                for (int contributor = 0; contributor < 8; contributor++)
                    foreach (int house in Tables[target][contributor])
                        bav[target][(signOf[contributor] + house - 1) % 12]++;
            }
            var sav = new int[12];
            for (int s = 0; s < 12; s++) for (int p = 0; p < 7; p++) sav[s] += bav[p][s];
            return new AshtakavargaResult { Bav = bav, Sav = sav };
        }
    }
}
