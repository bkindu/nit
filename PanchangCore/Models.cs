using System;
using System.Collections.Generic;

namespace PanchangCore
{
    public enum HorizonMode
    {
        /// <summary>Centre of the Sun/Moon on the geometric horizon, no refraction (matches the existing page: 07:00 / 17:20 for Delhi in December).</summary>
        DiscCenterNoRefraction = 0,
        /// <summary>Upper limb with standard refraction (the usual almanac / Drik-style sunrise).</summary>
        UpperLimbWithRefraction = 1
    }

    public sealed class PanchangOptions
    {
        public HorizonMode Horizon = HorizonMode.DiscCenterNoRefraction;
        /// <summary>Observer height in metres (0 = sea level).</summary>
        public double HeightMeters = 0;
    }

    public sealed class TimeRange
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }

    public sealed class TithiInfo
    {
        public int Number { get; set; }            // 1..30
        public string Name { get; set; }           // Ashtami
        public string Paksha { get; set; }         // Shukla / Krishna
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string NextName { get; set; }
    }

    public sealed class NakshatraInfo
    {
        public int Number { get; set; }            // 1..27
        public string Name { get; set; }
        public int Pada { get; set; }              // 1..4
        public string Lord { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string NextName { get; set; }
    }

    public sealed class YogaInfo
    {
        public int Number { get; set; }            // 1..27
        public string Name { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string NextName { get; set; }
    }

    public sealed class KaranaInfo
    {
        public int Number { get; set; }            // 1..60
        public string Name { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }

    public sealed class ChoghadiyaSlot
    {
        public int Index { get; set; }             // 1..8
        public string Name { get; set; }
        public string Nature { get; set; }         // Good / Neutral / Inauspicious
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }

    public sealed class PanchangResult
    {
        public DateTime Date { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double UtcOffsetHours { get; set; }
        public DayOfWeek Weekday { get; set; }

        public DateTime Sunrise { get; set; }
        public DateTime Sunset { get; set; }
        public DateTime NextSunrise { get; set; }
        /// <summary>First moonrise / moonset at or after local midnight; can fall on the next calendar date. Null if none within 48 h.</summary>
        public DateTime? Moonrise { get; set; }
        public DateTime? Moonset { get; set; }

        public TithiInfo Tithi { get; set; }
        public NakshatraInfo Nakshatra { get; set; }
        public YogaInfo Yoga { get; set; }
        /// <summary>The two karanas (half-tithis) of the tithi prevailing at sunrise.</summary>
        public List<KaranaInfo> Karanas { get; set; }

        public string AmantaMonth { get; set; }
        public string PurnimantaMonth { get; set; }
        public bool IsAdhikaMonth { get; set; }
        public int VikramSamvat { get; set; }
        public int ShakaSamvat { get; set; }

        public string MoonSign { get; set; }        // "Leo (Simha)"
        public DateTime MoonSignEnd { get; set; }
        public string SunSign { get; set; }
        public double SunSiderealLongitude { get; set; }
        public double MoonSiderealLongitude { get; set; }
        public double Ayanamsa { get; set; }

        /// <summary>Length of the day as ghati:pala:vipala.</summary>
        public string Dinman { get; set; }
        public TimeSpan DayLength { get; set; }

        public TimeRange Abhijit { get; set; }
        /// <summary>Traditionally Abhijit Muhurta is not used on Wednesdays.</summary>
        public bool AbhijitApplicable { get; set; }
        public TimeRange RahuKaal { get; set; }
        public TimeRange GulikaKaal { get; set; }
        public TimeRange Yamaganda { get; set; }

        public List<ChoghadiyaSlot> DayChoghadiya { get; set; }
        public List<ChoghadiyaSlot> NightChoghadiya { get; set; }
    }
}
