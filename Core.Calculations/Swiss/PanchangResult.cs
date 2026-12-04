using System;
using System.Collections.Generic;

namespace Core.Calculations.Swiss
{
    /// <summary>Ek local (zone) time + display text + din label ("", "Prev", "Next").</summary>
    public sealed class PanchangTime
    {
        public DateTime Local { get; set; }
        public double JdUt { get; set; }
        /// <summary>12-hour text, jaise "11:13 PM".</summary>
        public string Text { get; set; } = string.Empty;
        /// <summary>"" = requested date, "Prev" = pichla din, "Next" = agla din.</summary>
        public string DayLabel { get; set; } = string.Empty;
        /// <summary>Text + label, jaise "12:42 AM, Next".</summary>
        public string Display { get; set; } = string.Empty;
        /// <summary>Requested date ki midnight se ghante (agle din ke liye &gt; 24).</summary>
        public double HourOfDay { get; set; }
    }

    /// <summary>Tithi / Nakshatra / Yoga / Karana ka ek span.</summary>
    public sealed class AngaSpan
    {
        public int Number { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NameHi { get; set; } = string.Empty;
        public string Paksha { get; set; } = string.Empty;
        public int Pada { get; set; }
        public string Lord { get; set; } = string.Empty;
        public PanchangTime Start { get; set; }
        public PanchangTime End { get; set; }
    }

    /// <summary>Rahu Kaal, Abhijit, Choghadiya jaisi koi time window.</summary>
    public sealed class TimeWindow
    {
        public string Name { get; set; } = string.Empty;
        public string NameHi { get; set; } = string.Empty;
        public PanchangTime Start { get; set; }
        public PanchangTime End { get; set; }
        public bool IsAuspicious { get; set; }
        public bool IsNow { get; set; }
        /// <summary>Good / Neutral / Inauspicious.</summary>
        public string Quality { get; set; } = string.Empty;
    }

    public sealed class RashiInfo
    {
        public int Number { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NameHi { get; set; } = string.Empty;
        public double Longitude { get; set; }
    }

    /// <summary>Swiss Ephemeris se bana poora daily Panchang (local sunrise se agle sunrise tak).</summary>
    public sealed class PanchangResult
    {
        public DateTime Date { get; set; }
        public string PlaceName { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double TimeZone { get; set; }
        public string Engine { get; set; } = "Swiss Ephemeris";

        public int VaarNumber { get; set; }
        public string VaarName { get; set; } = string.Empty;
        public string VaarNameHi { get; set; } = string.Empty;
        public string VaarLord { get; set; } = string.Empty;
        public double Ayanamsa { get; set; }
        public string AyanamsaText { get; set; } = string.Empty;

        public PanchangTime Sunrise { get; set; }
        public PanchangTime Sunset { get; set; }
        public PanchangTime NextSunrise { get; set; }
        public PanchangTime Moonrise { get; set; }
        public PanchangTime Moonset { get; set; }

        public AngaSpan Tithi { get; set; }
        public AngaSpan NextTithi { get; set; }
        public AngaSpan Nakshatra { get; set; }
        public AngaSpan NextNakshatra { get; set; }
        public AngaSpan Yoga { get; set; }
        public AngaSpan NextYoga { get; set; }
        public List<AngaSpan> Karanas { get; } = new List<AngaSpan>();

        public RashiInfo SunRashi { get; set; }
        public RashiInfo MoonRashi { get; set; }

        public double DinmaanHours { get; set; }
        public string DinmaanText { get; set; } = string.Empty;
        public string RatrimaanText { get; set; } = string.Empty;
        public string DinmaanGhatyadi { get; set; } = string.Empty;
        public string RatrimaanGhatyadi { get; set; } = string.Empty;

        public TimeWindow Abhijit { get; set; }
        public TimeWindow BrahmaMuhurta { get; set; }
        public TimeWindow RahuKaal { get; set; }
        public TimeWindow Yamaganda { get; set; }
        public TimeWindow Gulika { get; set; }
        public List<TimeWindow> DayChoghadiya { get; } = new List<TimeWindow>();
        public List<TimeWindow> NightChoghadiya { get; } = new List<TimeWindow>();
        public List<TimeWindow> DayHora { get; } = new List<TimeWindow>();
        public List<TimeWindow> NightHora { get; } = new List<TimeWindow>();
        public List<TimeWindow> Durmuhurta { get; } = new List<TimeWindow>();
        public List<TimeWindow> Varjyam { get; } = new List<TimeWindow>();
        public List<TimeWindow> AmritKalam { get; } = new List<TimeWindow>();
        public TimeWindow Nishita { get; set; }
        public TimeWindow Godhuli { get; set; }
        public string DishaShool { get; set; } = string.Empty;
        public string DishaShoolHi { get; set; } = string.Empty;

        public string AmantaMaas { get; set; } = string.Empty;
        public string PurnimantaMaas { get; set; } = string.Empty;
        public bool IsAdhikMaas { get; set; }
        public int VikramSamvat { get; set; }
        public int ShakaSamvat { get; set; }
    }
}
