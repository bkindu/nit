using System;
using System.Collections.Generic;

namespace NirmalaAstrology_Web.Services
{
public class PlanetPosition
    {
        public string Name { get; set; }
        public int Rashi { get; set; }           // Sign number 1-12 (Aries=1 ... Pisces=12)
        public double DegreesInRashi { get; set; } // Degrees within the sign (0-30)
        public double TotalDegrees { get; set; }   // Total sidereal longitude (0-360)
        public double TropicalDegrees { get; set; } // Sayana longitude (0-360), Astrolog 32 location
        public int House { get; set; }               // House placement (1-12)
        public bool IsRetrograde { get; set; }      // True if planet is retrograde (Vakri)
        public double DailyMotion { get; set; }      // Legacy Gati in degrees per day

        private static readonly string[] RashiNames = {
            "", "Aries", "Taurus", "Gemini", "Cancer", "Leo", "Virgo",
            "Libra", "Scorpio", "Sagittarius", "Capricorn", "Aquarius", "Pisces"
        };

        public string PlanetName { get { return Name; } }
        public string Retrograde { get { return IsRetrograde ? "R" : null; } }
        public string RashiName { get { return Rashi > 0 && Rashi <= 12 ? RashiNames[Rashi] : "?"; } }
        public int Degrees { get { return (int)DegreesInRashi; } }
        public int Minutes { get { return (int)((DegreesInRashi - (int)DegreesInRashi) * 60); } }

        /// <summary>Rounded rashi, ansh, kala, vikala from sidereal longitude (nearest arc-second, with carry).</summary>
        public AstroMath.RakvParts Rakv
        {
            get
            {
                double lon = TotalDegrees;
                if (Math.Abs(lon) < 1e-12 && (Math.Abs(DegreesInRashi) > 1e-12 || Rashi > 0))
                {
                    int sign = Rashi > 0 ? Rashi - 1 : 0;
                    lon = sign * 30.0 + DegreesInRashi;
                }
                return AstroMath.ToRakvParts(lon);
            }
        }

        public int Ansha { get { return Rakv.Ansha; } }
        public int Kala { get { return Rakv.Kala; } }
        public int Vikala { get { return Rakv.Vikala; } }

        public string RakvRashiName
        {
            get
            {
                int rashi = Rakv.Rashi0 + 1;
                return rashi > 0 && rashi <= 12 ? RashiNames[rashi] : RashiName;
            }
        }

        /// <summary>Ansh, kala, vikala inside the rashi. Example: 6° 14' 36.41"</summary>
        public string SpashtaText
        {
            get
            {
                double lon = TotalDegrees;
                if (Math.Abs(lon) < 1e-12 && (Math.Abs(DegreesInRashi) > 1e-12 || Rashi > 0))
                {
                    int signIndex = Rashi > 0 ? Rashi - 1 : 0;
                    lon = signIndex * 30.0 + DegreesInRashi;
                }
                return AstroMath.FormatDms(lon);
            }
        }

        /// <summary>Tropical sign name. Matches Astrolog 32's location sign.</summary>
        public string SayanaRashiName
        {
            get
            {
                double lon = AstroMath.FnR(TropicalDegrees, 360.0);
                int rashi = (int)Math.Floor(lon / 30.0) + 1;
                if (rashi < 1) { rashi = 1; }
                if (rashi > 12) { rashi = 12; }
                return RashiNames[rashi];
            }
        }

        /// <summary>Tropical ansh, kala, vikala. Example: 29° 47' 42.40"</summary>
        public string SayanaText
        {
            get { return AstroMath.FormatDms(TropicalDegrees); }
        }
    }
}
