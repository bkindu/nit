using System;
using System.Collections.Generic;

namespace PanchangCore
{
    public enum PositionMode { Apparent, True }
    public enum NodeMode { Mean, True }
    public enum BhavaSystem { Sripati, Placidus, Equal, WholeSign }

    public sealed class KundliOptions
    {
        /// <summary>Apparent = Swiss default (light-time + aberration). True = geometric positions (Jagannatha Hora style).</summary>
        public PositionMode Positions = PositionMode.Apparent;
        public NodeMode Nodes = NodeMode.Mean;
        /// <summary>System used for the Bhava (house) column of the planet table.</summary>
        public BhavaSystem Bhava = BhavaSystem.Sripati;
        /// <summary>Days in a dasha year (365.25 is the usual Vimshottari convention; 360 is also used).</summary>
        public double DashaYearDays = 365.25;
        /// <summary>true: Sun gets Ayana bala and Moon Paksha bala also as Cheshta bala (BPHS). false: Sun/Moon Cheshta = 0.</summary>
        public bool SunMoonCheshtaFromAyanaPaksha = true;
        /// <summary>true: Mercury is benefic/malefic by company (Raman). false: Moon, Mercury, Jupiter, Venus always benefic.</summary>
        public bool MercuryByCompany = true;

        public static KundliOptions Swiss() { return new KundliOptions(); }
        public static KundliOptions JHora() { return new KundliOptions { Positions = PositionMode.True, Nodes = NodeMode.True }; }
    }

    public sealed class KundliPlanet
    {
        public int Index { get; set; }                  // 0 Sun,1 Moon,2 Mars,3 Mercury,4 Jupiter,5 Venus,6 Saturn,7 Rahu,8 Ketu; -1 = Lagna
        public string Name { get; set; }
        public double Longitude { get; set; }           // sidereal (Lahiri), 0..360
        public int Sign { get; set; }                   // 0 = Aries
        public string SignName { get; set; }
        public double DegreeInSign { get; set; }
        public int NakshatraNo { get; set; }            // 1..27
        public string Nakshatra { get; set; }
        public int Pada { get; set; }
        public string NakshatraLord { get; set; }
        public string SubLord { get; set; }             // KP sub lord
        public double SpeedDegPerDay { get; set; }
        public bool Retrograde { get; set; }
        public bool Asta { get; set; }
        public string Dignity { get; set; }
        public int RasiHouse { get; set; }              // whole-sign house from Lagna, 1..12
        public int BhavaHouse { get; set; }             // house in the chosen bhava system, 1..12
        public int NavamsaSign { get; set; }
    }

    public sealed class KundliHouse
    {
        public int Number { get; set; }
        public double Start { get; set; }               // sidereal degrees
        public double Madhya { get; set; }
        public double End { get; set; }
        public int SignOfMadhya { get; set; }
    }

    public sealed class DivisionalChart
    {
        public int Factor { get; set; }
        public string Name { get; set; }
        public int LagnaSign { get; set; }
        /// <summary>Sign (0..11) of Sun, Moon, Mars, Mercury, Jupiter, Venus, Saturn, Rahu, Ketu.</summary>
        public int[] PlanetSigns { get; set; }
        /// <summary>House (1..12) of each planet counted from this chart's lagna.</summary>
        public int[] PlanetHouses { get; set; }
    }

    public sealed class BirthPanchang
    {
        public string Vara { get; set; }
        public string Tithi { get; set; }
        public string Paksha { get; set; }
        public string Karana { get; set; }
        public string Yoga { get; set; }
        public string Nakshatra { get; set; }
        public DateTime Sunrise { get; set; }
        public DateTime Sunset { get; set; }
    }

    public sealed class KundliResult
    {
        public DateTime BirthLocal { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double UtcOffsetHours { get; set; }
        public double Ayanamsa { get; set; }            // true (with nutation) ayanamsa used for the Lagna
        public KundliPlanet Lagna { get; set; }
        public List<KundliPlanet> Planets { get; set; }
        public double MidheavenSidereal { get; set; }
        /// <summary>Houses of the chosen bhava system.</summary>
        public List<KundliHouse> Houses { get; set; }
        public Dictionary<string, double[]> Cusps { get; set; }   // "Placidus", "Sripati", "Equal", "WholeSign": cusp (start) degrees [0..11]
        public List<DivisionalChart> Charts { get; set; }
        public VimshottariDasha Dasha { get; set; }
        public AshtakavargaResult Ashtakavarga { get; set; }
        public List<PlanetStrength> Shadbala { get; set; }
        public BirthPanchang Panchang { get; set; }
        public KundliOptions Options { get; set; }
    }

    public sealed class PlanetStrength
    {
        public string Planet { get; set; }
        // Sthana bala (virupa)
        public double Uchcha, Saptavargaja, Ojhayugma, Kendradi, Drekkana, Sthana;
        public double Dig;
        // Kala bala
        public double Natonnata, Paksha, Tribhaga, Abda, Masa, Vara, Hora, Ayana, Yuddha, Kala;
        public double Cheshta, Naisargika, Drik;
        public double TotalVirupa, TotalRupa, RequiredRupa, Ratio;
        public double IshtaPhala, KashtaPhala;
        public bool Strong { get { return Ratio >= 1.0; } }
    }
}
