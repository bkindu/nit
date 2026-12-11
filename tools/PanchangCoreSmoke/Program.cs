using System;
using System.IO;
using System.Linq;
using PanchangCore;

namespace PanchangCoreSmoke
{
    /// <summary>
    /// Validates PanchangCore for Case A (Delhi now) and Case B (Patiala 8-Feb-1981 07:47).
    /// Also checks MatchMaking inputs (Moon longitudes) and detailed chart fields.
    /// </summary>
    class Program
    {
        static int Main(string[] args)
        {
            string bsp = args.Length > 0
                ? args[0]
                : Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\..\NirmalaAstrology_Web\App_Data\ephe\de421.bsp"));
            if (!File.Exists(bsp))
            {
                Console.WriteLine("FAIL ephemeris missing: " + bsp);
                return 1;
            }

            int fails = 0;
            var daily = PanchangCalculator.Create(bsp);
            var kundli = KundliCalculator.Create(bsp);
            var opt = new PanchangOptions { Horizon = HorizonMode.UpperLimbWithRefraction };

            // ---- Case A: Delhi now ----
            DateTime now = DateTime.Now;
            Console.WriteLine("=== CASE A: Delhi now {0:yyyy-MM-dd HH:mm} lat=28.6139 lon=77.2090 tz=5.5 ===", now);
            var pa = daily.Calculate(now.Date, 28.6139, 77.2090, 5.5, opt);
            fails += Check("A sunrise set", pa.Sunrise < pa.Sunset);
            fails += Check("A tithi 1..30", pa.Tithi != null && pa.Tithi.Number >= 1 && pa.Tithi.Number <= 30);
            fails += Check("A nakshatra 1..27", pa.Nakshatra != null && pa.Nakshatra.Number >= 1 && pa.Nakshatra.Number <= 27);
            fails += Check("A yoga", pa.Yoga != null && pa.Yoga.Number >= 1);
            fails += Check("A karanas", pa.Karanas != null && pa.Karanas.Count >= 1);
            fails += Check("A rahu kaal", pa.RahuKaal != null && pa.RahuKaal.End > pa.RahuKaal.Start);
            fails += Check("A choghadiya day", pa.DayChoghadiya != null && pa.DayChoghadiya.Count == 8);
            Console.WriteLine("  Sunrise={0:HH:mm} Sunset={1:HH:mm} Tithi={2} Nak={3} Yoga={4}",
                pa.Sunrise, pa.Sunset, pa.Tithi.Name, pa.Nakshatra.Name, pa.Yoga.Name);

            var ka = kundli.Calculate(now, 28.6139, 77.2090, 5.5, KundliOptions.Swiss());
            fails += Check("A lagna", ka.Lagna != null && ka.Lagna.Longitude >= 0 && ka.Lagna.Longitude < 360);
            fails += Check("A 9 planets", ka.Planets != null && ka.Planets.Count == 9);
            fails += Check("A dasha", ka.Dasha != null && ka.Dasha.Maha != null && ka.Dasha.Maha.Count == 9);
            fails += Check("A charts", ka.Charts != null && ka.Charts.Count >= 10);
            fails += Check("A ashtakavarga", ka.Ashtakavarga != null && ka.Ashtakavarga.Sav != null);
            Console.WriteLine("  Lagna={0:F4} ({1}) Moon={2:F4} Sun={3:F4}",
                ka.Lagna.Longitude, ka.Lagna.SignName,
                ka.Planets.First(p => p.Name == "Moon").Longitude,
                ka.Planets.First(p => p.Name == "Sun").Longitude);

            // ---- Case B: Patiala birth ----
            DateTime birth = new DateTime(1981, 2, 8, 7, 47, 0);
            Console.WriteLine();
            Console.WriteLine("=== CASE B: Patiala 1981-02-08 07:47 lat=30.3398 lon=76.3869 tz=5.5 ===");
            var kb = kundli.Calculate(birth, 30.3398, 76.3869, 5.5, KundliOptions.Swiss());
            fails += Check("B lagna Aquarius ~306.18", kb.Lagna.Sign == 10 && Math.Abs(kb.Lagna.Longitude - 306.1824) < 0.01);
            fails += Check("B planets 9", kb.Planets.Count == 9);
            fails += Check("B dasha balance Saturn", kb.Dasha.StartLord == "Saturn");
            fails += Check("B D9 present", kb.Charts.Any(c => c.Factor == 9));
            fails += Check("B ashtakavarga SAV 337", kb.Ashtakavarga.Sav.Sum() == 337);
            var moonB = kb.Planets.First(p => p.Name == "Moon");
            var marsB = kb.Planets.First(p => p.Name == "Mars");
            Console.WriteLine("  Lagna={0:F4} {1} Moon={2:F4} {3} pada {4} Mars house={5}",
                kb.Lagna.Longitude, kb.Lagna.SignName, moonB.Longitude, moonB.Nakshatra, moonB.Pada, marsB.RasiHouse);

            var pb = daily.Calculate(birth.Date, 30.3398, 76.3869, 5.5, opt);
            fails += Check("B panchang Sunday", pb.Weekday == DayOfWeek.Sunday);
            Console.WriteLine("  Birth-day Panchang: {0} Tithi={1} {2}", pb.Weekday, pb.Tithi.Paksha, pb.Tithi.Name);

            // MatchMaking-style: two charts (B male, A female) — Moon/Lagna only need valid longitudes
            Console.WriteLine();
            Console.WriteLine("=== MATCH inputs (B male / A female) ===");
            double moonMale = moonB.Longitude;
            double moonFemale = ka.Planets.First(p => p.Name == "Moon").Longitude;
            fails += Check("Match moon male", moonMale >= 0 && moonMale < 360);
            fails += Check("Match moon female", moonFemale >= 0 && moonFemale < 360);
            Console.WriteLine("  Male Moon={0:F4} Female Moon={1:F4}", moonMale, moonFemale);

            // Packed vs decimal Patiala coords should be close for lagna when using atlas packed 30.19/76.25
            double latPacked = 30.0 + 19.0 / 60.0; // 30.3166...
            double lonPacked = 76.0 + 25.0 / 60.0; // 76.4166...
            var kbPacked = kundli.Calculate(birth, latPacked, lonPacked, 5.5, KundliOptions.Swiss());
            double lagDiff = Math.Abs(kbPacked.Lagna.Longitude - kb.Lagna.Longitude);
            if (lagDiff > 180) lagDiff = 360 - lagDiff;
            Console.WriteLine("  Packed-coords lagna delta vs decimal: {0:F4} deg", lagDiff);
            fails += Check("Packed vs decimal lagna < 1 deg", lagDiff < 1.0);

            Console.WriteLine();
            Console.WriteLine(fails == 0 ? "RESULT: ALL CHECKS PASSED" : ("RESULT: " + fails + " FAILED"));
            return fails == 0 ? 0 : 2;
        }

        static int Check(string name, bool ok)
        {
            Console.WriteLine((ok ? "PASS  " : "FAIL  ") + name);
            return ok ? 0 : 1;
        }
    }
}
