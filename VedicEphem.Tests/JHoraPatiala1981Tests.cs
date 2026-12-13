using System;
using System.Globalization;
using System.IO;
using NUnit.Framework;
using VedicEphem;

namespace VedicEphem.Tests
{
    /// <summary>
    /// Acceptance: 08-Feb-1981 07:47 IST Patiala vs Jagannath Hora (tolerance 1 arcsecond).
    /// </summary>
    [TestFixture]
    public class JHoraPatiala1981Tests
    {
        private const double ArcSec = 1.0 / 3600.0;
        private const double Lat = 30.3255;
        private const double Lon = 76.41667;

        [OneTimeSetUp]
        public void Init()
        {
            string bsp = ResolveBsp();
            Assert.That(File.Exists(bsp), "de421.bsp not found at " + bsp);
            VedicEngine.Initialize(bsp);
        }

        [Test]
        public void Patiala_1981_02_08_0747_IST_MatchesJHoraWithinOneArcsecond()
        {
            BirthData bd = new BirthData
            {
                Year = 1981,
                Month = 2,
                Day = 8,
                Hour = 7,
                Minute = 47,
                Second = 0,
                TimeZoneHours = 5.5,
                Latitude = Lat,
                Longitude = Lon,
                Ayanamsha = AyanamshaSystem.LahiriJHora,
                Node = NodeType.True,
                ApparentPositions = false
            };

            ChartResult c = VedicEngine.Calculate(bd);

            // Expected (JHora): rashi 1..12, degree-in-rashi as DMS
            AssertLon("Lagna", c.Lagna, 11 /* Kumbha */, 6, 14, 36.41);
            AssertLon("Surya", c.Grahas[0], 10 /* Makara */, 25, 40, 13.48);
            AssertLon("Chandra", c.Grahas[1], 12 /* Meena */, 7, 10, 46.02);
            AssertLon("Mangal", c.Grahas[2], 11 /* Kumbha */, 7, 20, 31.06);
            AssertLon("Budh", c.Grahas[3], 11 /* Kumbha */, 11, 20, 00.18);
            AssertLon("Guru", c.Grahas[4], 6 /* Kanya */, 16, 29, 19.55);
            Assert.That(c.Grahas[4].Retrograde, Is.True, "Guru should be retrograde");
            AssertLon("Shukra", c.Grahas[5], 10 /* Makara */, 11, 14, 34.97);
            AssertLon("Shani", c.Grahas[6], 6 /* Kanya */, 15, 50, 23.23);
            Assert.That(c.Grahas[6].Retrograde, Is.True, "Shani should be retrograde");
            AssertLon("Rahu", c.Grahas[7], 4 /* Karka */, 17, 18, 54.00);
            AssertLon("Ketu", c.Grahas[8], 10 /* Makara */, 17, 18, 54.00);

            // Ayanamsha 23-34-39.56
            double expectedAyan = 23.0 + 34.0 / 60.0 + 39.56 / 3600.0;
            Assert.That(c.AyanamshaMean, Is.EqualTo(expectedAyan).Within(ArcSec),
                "AyanamshaMean Δ″=" + ((c.AyanamshaMean - expectedAyan) * 3600.0).ToString("0.00", CultureInfo.InvariantCulture));

            // Sidereal time 16:35:05 → hours from LST degrees / 15
            double stHours = c.LocalSiderealTime / 15.0;
            double expectedSt = 16.0 + 35.0 / 60.0 + 5.0 / 3600.0;
            Assert.That(stHours, Is.EqualTo(expectedSt).Within(1.0 / 3600.0),
                "Sidereal time hours Δs=" + ((stHours - expectedSt) * 3600.0).ToString("0.00", CultureInfo.InvariantCulture));

            Assert.That(c.Lagna.NakshatraName, Does.Contain("Dhanishta").IgnoreCase);
            Assert.That(c.Lagna.Pada, Is.EqualTo(4));
        }

        [Test]
        public void OutOfRangeDate_ThrowsArgumentOutOfRange()
        {
            BirthData bd = new BirthData
            {
                Year = 1800,
                Month = 1,
                Day = 1,
                Hour = 12,
                Minute = 0,
                Second = 0,
                TimeZoneHours = 5.5,
                Latitude = Lat,
                Longitude = Lon,
                Ayanamsha = AyanamshaSystem.LahiriJHora,
                Node = NodeType.True,
                ApparentPositions = false
            };
            Assert.Throws<ArgumentOutOfRangeException>(() => VedicEngine.Calculate(bd));
        }

        private static void AssertLon(string name, GrahaPosition p, int rashi, int d, int m, double s)
        {
            Assert.That(p, Is.Not.Null, name + " null");
            Assert.That(p.Rashi, Is.EqualTo(rashi), name + " rashi");
            double expected = d + m / 60.0 + s / 3600.0;
            double deltaArcSec = (p.DegreeInRashi - expected) * 3600.0;
            Assert.That(p.DegreeInRashi, Is.EqualTo(expected).Within(ArcSec),
                name + " DegInRashi expected " + d + "°" + m + "'" + s.ToString("0.00", CultureInfo.InvariantCulture)
                + "\" got " + p.DmsInRashi + " Δ″=" + deltaArcSec.ToString("0.00", CultureInfo.InvariantCulture));
        }

        private static string ResolveBsp()
        {
            string[] candidates =
            {
                Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\..\NirmalaAstrology_Web\App_Data\de421.bsp")),
                Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\..\NirmalaAstrology_Web\App_Data\ephe\de421.bsp")),
                Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\NirmalaAstrology_Web\App_Data\de421.bsp")),
                @"e:\NirmalaAstrology\NirmalaAstrology_Web\App_Data\de421.bsp",
                @"e:\NirmalaAstrology\NirmalaAstrology_Web\App_Data\ephe\de421.bsp"
            };
            foreach (string c in candidates)
            {
                if (File.Exists(c))
                {
                    return c;
                }
            }
            return candidates[candidates.Length - 1];
        }
    }
}
