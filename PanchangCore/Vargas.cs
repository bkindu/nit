using System;

namespace PanchangCore
{
    /// <summary>Parashara divisional (varga) signs. Sign index 0 = Aries ... 11 = Pisces; longitude is sidereal.</summary>
    public static class Vargas
    {
        public static readonly int[] Shodasha = { 1, 2, 3, 4, 7, 9, 10, 12, 16, 20, 24, 27, 30, 40, 45, 60 };

        public static string Name(int f)
        {
            switch (f)
            {
                case 1: return "Rasi"; case 2: return "Hora"; case 3: return "Drekkana"; case 4: return "Chaturthamsa";
                case 7: return "Saptamsa"; case 9: return "Navamsa"; case 10: return "Dasamsa"; case 12: return "Dwadasamsa";
                case 16: return "Shodasamsa"; case 20: return "Vimshamsa"; case 24: return "Chaturvimshamsa";
                case 27: return "Bhamsa"; case 30: return "Trimshamsa"; case 40: return "Khavedamsa";
                case 45: return "Akshavedamsa"; case 60: return "Shashtiamsa"; default: return "D" + f;
            }
        }

        private static int Mod(int x) { return ((x % 12) + 12) % 12; }
        private static bool IsOdd(int sign) { return sign % 2 == 0; }      // Aries (0) is an odd sign
        private static int Modality(int sign) { return sign % 3; }         // 0 movable, 1 fixed, 2 dual
        private static int Element(int sign) { return sign % 4; }          // 0 fire, 1 earth, 2 air, 3 water

        /// <summary>Sign of the longitude in divisional chart D<paramref name="factor"/>.</summary>
        public static int Sign(int factor, double lon)
        {
            lon = TimeScale.Norm360(lon);
            int s = (int)(lon / 30.0);
            double d = lon - s * 30.0;
            switch (factor)
            {
                case 1: return s;
                case 2: { bool first = d < 15.0; return IsOdd(s) ? (first ? 4 : 3) : (first ? 3 : 4); }
                case 3: return Mod(s + 4 * Part(d, 10.0));
                case 4: return Mod(s + 3 * Part(d, 7.5));
                case 7: return Mod((IsOdd(s) ? s : s + 6) + Part(d, 30.0 / 7));
                case 9: { int[] start = { 0, 9, 6, 3 }; return Mod(start[Element(s)] + Part(d, 30.0 / 9)); }
                case 10: return Mod((IsOdd(s) ? s : s + 8) + Part(d, 3.0));
                case 12: return Mod(s + Part(d, 2.5));
                case 16: { int[] start = { 0, 4, 8 }; return Mod(start[Modality(s)] + Part(d, 30.0 / 16)); }
                case 20: { int[] start = { 0, 8, 4 }; return Mod(start[Modality(s)] + Part(d, 1.5)); }
                case 24: return Mod((IsOdd(s) ? 4 : 3) + Part(d, 1.25));
                case 27: { int[] start = { 0, 3, 6, 9 }; return Mod(start[Element(s)] + Part(d, 30.0 / 27)); }
                case 30: return Trimsamsa(s, d);
                case 40: return Mod((IsOdd(s) ? 0 : 6) + Part(d, 0.75));
                case 45: { int[] start = { 0, 4, 8 }; return Mod(start[Modality(s)] + Part(d, 30.0 / 45)); }
                case 60: return Mod(s + Part(d, 0.5));
                default: throw new ArgumentException("Unsupported divisional factor " + factor);
            }
        }

        private static int Part(double degInSign, double width)
        {
            int p = (int)Math.Floor(degInSign / width + 1e-12);
            return p;
        }

        private static int Trimsamsa(int s, double d)
        {
            if (IsOdd(s))
            {
                if (d < 5) return 0;      // Mars   - Aries
                if (d < 10) return 10;    // Saturn - Aquarius
                if (d < 18) return 8;     // Jupiter- Sagittarius
                if (d < 25) return 2;     // Mercury- Gemini
                return 6;                 // Venus  - Libra
            }
            if (d < 5) return 1;          // Venus  - Taurus
            if (d < 12) return 5;         // Mercury- Virgo
            if (d < 20) return 11;        // Jupiter- Pisces
            if (d < 25) return 9;         // Saturn - Capricorn
            return 7;                     // Mars   - Scorpio
        }
    }
}
