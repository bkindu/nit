using System;
using System.Collections.Generic;

namespace NirmalaHoroscope
{
    public class KeyValue
    {
        public string Key; public string Value;
        public KeyValue() { }
        public KeyValue(string k, string v) { Key = k; Value = v; }
    }

    public class PlanetRow
    {
        public string Name;       // Lagna, Surya, Chandra ...
        public string Code;       // short code used inside chart: Asc, Su, Mo ...
        public int Sign;          // 0 = Mesha ... 11 = Meena
        public string Degree;     // e.g. 23°16'
        public int NakshatraNo;   // 1..27
        public int Pada;          // 1..4
        public string Dignity;    // Exalted / Own sign / Friend / Enemy / Neutral / Debilitated
        public bool Retrograde;
        public int House;         // filled by HoroscopeData.Prepare()
    }

    public class LifeArea
    {
        public int No; public string Title; public string Subtitle;
        public int Percent; public string Label;
        public LifeArea(int no, string t, string s, int p, string l) { No = no; Title = t; Subtitle = s; Percent = p; Label = l; }
    }

    public class PlanetStrength
    {
        public string Name; public string Meaning; public int Percent; public string Label;
        public PlanetStrength(string n, string m, int p, string l) { Name = n; Meaning = m; Percent = p; Label = l; }
    }

    public class AntarDasha { public string Planet; public DateTime Start; public DateTime End; }

    public class DashaPeriod
    {
        public string Planet; public DateTime Start; public DateTime End;
        public List<AntarDasha> Antar = new List<AntarDasha>();
    }

    public class YogaItem
    {
        public string Title; public string Description; public bool Major; public bool Formed;
        public YogaItem(string t, string d, bool major) { Title = t; Description = d; Major = major; Formed = true; }
    }

    /// <summary>Compact North-Indian chart: lagna sign 0..11 + planet codes in houses 1..12.</summary>
    public class ExtraChart
    {
        public string Title;
        public string Subtitle;
        public int LagnaSign; // 0..11
        public string[] HouseLabels = new string[13]; // 1..12 planet codes joined
    }

    public class ReadingSection
    {
        public string Title;
        public string Body;
        public ReadingSection() { }
        public ReadingSection(string title, string body) { Title = title; Body = body ?? ""; }
    }

    /// <summary>Simple multi-column table for ganit pages (Bhava, Avastha, etc.).</summary>
    public class TableSection
    {
        public string Title;
        public string Subtitle;
        public string[] Headers;
        public List<string[]> Rows = new List<string[]>();
    }

    /// <summary>Which sections to include — mirrors desktop MEDIUM / DETAILED / Opt_Kundli.</summary>
    public enum ReportPack
    {
        OptKundli = 0,
        Medium = 1,
        Detailed = 2
    }

    /// <summary>All data needed by the report. Fill it from your own calculation engine / database.</summary>
    public class HoroscopeData
    {
        public string Name = "";
        public string Gender = "";
        public DateTime BirthDateTime;
        public string BirthPlace = "";
        public string Latitude = "", Longitude = "";
        public string Rashi = "", Nakshatra = "", LagnaName = "";
        public ReportPack Pack = ReportPack.Detailed;

        public string CompanyName = "NIRMALA ASTROLOGY";
        public string CompanyAddress = "";            // one-line footer text
        public string Tagline = "";                   // e.g. A Group of Scholars  |  Estd. 1974
        public string SubTagline = "";                // e.g. Motivational Astro-Guide / Counselor
        public string AstrologerName = "", AstrologerTitle = "";
        public string Phone = "", Email = "", Note = "";
        public List<string> AddressLines = new List<string>();
        public System.Drawing.Image Logo;             // null = built-in Nirmala logo
        public DateTime ReportDate = DateTime.Today;   // used to highlight running Dasha

        public List<KeyValue> BirthDetails = new List<KeyValue>();
        public List<KeyValue> Panchang = new List<KeyValue>();
        public List<KeyValue> RashiDetails = new List<KeyValue>();

        /// <summary>Index 0 = Lagna, then Surya, Chandra, Mangala, Budha, Guru, Shukra, Shani, Rahu, Ketu.</summary>
        public List<PlanetRow> Planets = new List<PlanetRow>();
        public List<LifeArea> LifeAreas = new List<LifeArea>();         // 12 items
        public List<PlanetStrength> PlanetStrengths = new List<PlanetStrength>(); // 7 items
        public List<DashaPeriod> Dashas = new List<DashaPeriod>();
        public List<YogaItem> Yogas = new List<YogaItem>();

        public int[] SarvaAshtak = new int[12];                // totals per sign
        public double[] ShadbalaRupa = new double[7];          // Su Mo Ma Me Ju Ve Sa
        public double[] ShadbalaRequired = new double[7];

        /// <summary>Legacy: all extra charts. Prefer SpecialCharts + VargaCharts.</summary>
        public List<ExtraChart> ExtraCharts = new List<ExtraChart>();
        /// <summary>Special lagna kundlis (Bhav/Ghati/…), paired 2-up.</summary>
        public List<ExtraChart> SpecialCharts = new List<ExtraChart>();
        /// <summary>Shodasha vargas (16), paired 2-up like Print2Kundlies.</summary>
        public List<ExtraChart> VargaCharts = new List<ExtraChart>();
        public List<TableSection> Tables = new List<TableSection>();
        /// <summary>Long interpretive readings split across A4 pages.</summary>
        public List<ReadingSection> Readings = new List<ReadingSection>();

        public int LagnaSign { get { return Planets.Count > 0 ? Planets[0].Sign : 0; } }

        /// <summary>Computes house numbers from sign positions. Called automatically by the report.</summary>
        public void Prepare()
        {
            if (Planets.Count == 0) return;
            int l = Planets[0].Sign;
            foreach (PlanetRow p in Planets) p.House = ((p.Sign - l + 12) % 12) + 1;
        }
    }
}
