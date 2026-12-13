using System;
using System.Globalization;
using System.IO;
using System.Text;
using NUnit.Framework;
using VedicEphem;

namespace VedicEphem.Tests
{
    /// <summary>
    /// Prints VedicEphem positions for the acceptance birth (manual compare vs old PanchangCore if needed).
    /// </summary>
    [TestFixture]
    public class PanchangCoreDiffSmoke
    {
        [Test]
        public void PrintArcsecondTable_Patiala1981()
        {
            string bsp = JHoraPatiala1981Tests_Resolve();
            Assert.That(File.Exists(bsp), bsp);
            VedicEngine.Initialize(bsp);

            BirthData bd = new BirthData
            {
                Year = 1981, Month = 2, Day = 8, Hour = 7, Minute = 47, Second = 0,
                TimeZoneHours = 5.5, Latitude = 30.3255, Longitude = 76.41667,
                Ayanamsha = AyanamshaSystem.LahiriJHora, Node = NodeType.True, ApparentPositions = false
            };
            ChartResult c = VedicEngine.Calculate(bd);
            var sb = new StringBuilder();
            sb.AppendLine("Name,Rashi,DegInRashi,Longitude,AyanMean");
            Append(sb, "Lagna", c.Lagna);
            for (int i = 0; i < c.Grahas.Length; i++)
            {
                Append(sb, c.Grahas[i].EnglishName ?? c.Grahas[i].Name, c.Grahas[i]);
            }
            sb.AppendLine("AyanamshaMean," + c.AyanamshaMean.ToString("0.000000", CultureInfo.InvariantCulture));
            sb.AppendLine("LST_hours," + (c.LocalSiderealTime / 15.0).ToString("0.000000", CultureInfo.InvariantCulture));
            TestContext.WriteLine(sb.ToString());
            Assert.Pass();
        }

        private static void Append(StringBuilder sb, string name, GrahaPosition p)
        {
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0},{1},{2:0.000000},{3:0.000000}",
                name, p.Rashi, p.DegreeInRashi, p.Longitude));
        }

        private static string JHoraPatiala1981Tests_Resolve()
        {
            string[] candidates =
            {
                @"e:\NirmalaAstrology\NirmalaAstrology_Web\App_Data\de421.bsp",
                @"e:\NirmalaAstrology\NirmalaAstrology_Web\App_Data\ephe\de421.bsp"
            };
            foreach (string c in candidates)
            {
                if (File.Exists(c)) return c;
            }
            return candidates[0];
        }
    }
}
