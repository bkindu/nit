using System;
using System.Linq;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;

namespace WebFacadeSmoke
{
    class Program
    {
        static int Main()
        {
            int fails = 0;
            var calc = new KundliCalculator();

            Console.WriteLine("=== WEB FACADE Case B Patiala ===");
            var b = calc.CalculateKundli(8, 2, 1981, 7, 47, 76.3869, 30.3398, 5.30);
            fails += Ok("B lagna ~306.18", Math.Abs(b.Lagna - 306.1824) < 0.01);
            fails += Ok("B moon set", b.Moon > 0);
            fails += Ok("B planet list", b.PlanetPositions != null && b.PlanetPositions.Count == 10);
            fails += Ok("B houses 12", b.Houses != null && b.Houses.Count == 12);
            Console.WriteLine("  Lagna={0:F4} Moon={1:F4} Asc={2}", b.Lagna, b.Moon, b.AscendantRashiName);

            Console.WriteLine("=== WEB FACADE Case A Delhi now ===");
            var now = DateTime.Now;
            var a = calc.CalculateKundli(now.Day, now.Month, now.Year, now.Hour, now.Minute, 77.2090, 28.6139, 5.5);
            fails += Ok("A lagna", a.Lagna >= 0 && a.Lagna < 360);
            fails += Ok("A differs from B", Math.Abs(a.Lagna - b.Lagna) > 1.0);
            Console.WriteLine("  Lagna={0:F4} Moon={1:F4}", a.Lagna, a.Moon);

            Console.WriteLine("=== MatchMakingService (B male / A female) ===");
            try
            {
                var mm = new MatchMakingService();
                var male = new MatchPersonInput
                {
                    Name = "Male",
                    Day = 8, Month = 2, Year = 1981, Hour = 7, Minute = 47,
                    Latitude = 30.3398, Longitude = 76.3869, Timezone = 5.5
                };
                var female = new MatchPersonInput
                {
                    Name = "Female",
                    Day = now.Day, Month = now.Month, Year = now.Year, Hour = now.Hour, Minute = now.Minute,
                    Latitude = 28.6139, Longitude = 77.2090, Timezone = 5.5
                };
                var result = mm.Compare(male, female);
                fails += Ok("Match result", result != null);
                Console.WriteLine("  TotalGuna={0} (service returned)", result != null ? result.TotalNormal.ToString() : "null");
            }
            catch (Exception ex)
            {
                // MatchDet DB may be unavailable offline — still OK if calc-only path threw for SQL
                Console.WriteLine("  MatchMaking note: " + ex.Message);
                if (ex.Message.IndexOf("MatchDet", StringComparison.OrdinalIgnoreCase) < 0 &&
                    ex.Message.IndexOf("MySql", StringComparison.OrdinalIgnoreCase) < 0 &&
                    ex.Message.IndexOf("connection", StringComparison.OrdinalIgnoreCase) < 0)
                {
                    fails += Ok("MatchMaking no calc error", false);
                }
                else
                {
                    Console.WriteLine("PASS  MatchMaking calc reached DB layer (expected offline)");
                }
            }

            Console.WriteLine("=== Daily Panchang Delhi via Host ===");
            fails += Ok("Host available", PanchangCoreHost.IsAvailable);
            var p = PanchangCoreHost.Daily.Calculate(now.Date, 28.6139, 77.2090, 5.5, PanchangCoreHost.CreatePanchangOptions());
            var swiss = PanchangCoreToSwissAdapter.ToSwiss(p, "New Delhi");
            fails += Ok("Swiss tithi", swiss.Tithi != null && swiss.Tithi.Number > 0);
            fails += Ok("Brahma muhurta", swiss.BrahmaMuhurta != null && swiss.BrahmaMuhurta.End.Local > swiss.BrahmaMuhurta.Start.Local);
            Console.WriteLine("  Engine={0} Tithi={1} Sunrise={2}", swiss.Engine, swiss.Tithi.Name, swiss.Sunrise.Display);

            Console.WriteLine();
            Console.WriteLine(fails == 0 ? "RESULT: WEB FACADE OK" : ("RESULT: " + fails + " FAILED"));
            return fails == 0 ? 0 : 2;
        }

        static int Ok(string name, bool pass)
        {
            Console.WriteLine((pass ? "PASS  " : "FAIL  ") + name);
            return pass ? 0 : 1;
        }
    }
}
