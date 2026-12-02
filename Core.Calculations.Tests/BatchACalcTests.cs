using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Xunit;

namespace Core.Calculations.Tests
{
    public class BatchACalcTests
    {
        private static AstroContext NewCtx(AstroProviders providers = null)
        {
            return new AstroContext(providers ?? TestFixtureProviders.Create())
            {
                NowProvider = () => new DateTime(2026, 11, 28, 12, 0, 0),
                TodayProvider = () => new DateTime(2026, 11, 28)
            };
        }

        // =========================================================================
        // 1. AstronomyFunctions: FNDG / FNDM / FNQ / FNR / DT2JDF (10+ cases each)
        // =========================================================================

        [Theory]
        [InlineData(5.3, 5.5)]
        [InlineData(7.47, 7.7833333333)]
        [InlineData(21.05, 21.0833333333)]
        [InlineData(30.19, 30.3166666667)]
        [InlineData(76.25, 76.4166666667)]
        [InlineData(0.0, 0.0)]
        [InlineData(-5.0, -5.0)]
        [InlineData(-33.87, -33.0 - 87.0 / 60.0)]
        [InlineData(151.21, 151.35)]
        [InlineData(23.59, 23.0 + 59.0 / 60.0)]
        public void FNDG_ConvertsPackedDegMinToDecimal(double packed, double expected)
        {
            var ctx = NewCtx();
            double got = AstronomyFunctions.FNDG(ctx, packed);
            Assert.Equal(expected, got, 6);
        }

        [Theory]
        [InlineData(5.5, 5.3)]
        [InlineData(7.78333333333333, 7.47)]
        [InlineData(21.08333333333333, 21.05)]
        [InlineData(30.31666666666667, 30.19)]
        [InlineData(76.41666666666667, 76.25)]
        [InlineData(0.0, 0.0)]
        [InlineData(-5.5, -5.3)]
        [InlineData(12.25, 12.15)]
        [InlineData(23.5, 23.3)]
        [InlineData(1.75, 1.45)]
        public void FNDM_ConvertsDecimalToPackedDegMin(double decimalDeg, double expected)
        {
            var ctx = NewCtx();
            double got = AstronomyFunctions.FNDM(ctx, decimalDeg);
            Assert.Equal(expected, got, 3);
        }

        [Theory]
        [InlineData(0.0, 360.0, 0.0)]
        [InlineData(360.0, 360.0, 0.0)]
        [InlineData(725.5, 360.0, 5.5)]
        [InlineData(-10.0, 360.0, 350.0)]
        [InlineData(-370.0, 360.0, 350.0)]
        [InlineData(12.0, 12.0, 0.0)]
        [InlineData(-1.0, 12.0, 11.0)]
        [InlineData(13.25, 12.0, 1.25)]
        [InlineData(45.5, 30.0, 15.5)]
        [InlineData(-0.25, 30.0, 29.75)]
        public void FNR_WrapsPositiveModulus(double a, double b, double expected)
        {
            double got = AstronomyFunctions.FNR(a, b);
            Assert.Equal(expected, got, 6);
        }

        [Theory]
        [InlineData(1981, 2, 8, 7.47, 5.3, 29624.095138889)]
        [InlineData(1987, 2, 3, 21.05, 5.3, 31810.649305556)]
        [InlineData(2000, 1, 1, 12.00, 0.0, 36525.5)]
        [InlineData(2000, 2, 29, 0.00, 5.3, 36583.770833333)]
        [InlineData(1900, 1, 1, 0.00, 0.0, 1.0)]
        [InlineData(2024, 6, 21, 6.00, 5.3, 45463.020833333)]
        [InlineData(2025, 12, 25, 18.30, -5.0, 46015.979166667)]
        [InlineData(1947, 8, 15, 0.00, 5.3, 17392.770833333)]
        [InlineData(1995, 5, 12, 14.20, 5.3, 34830.368055556)]
        [InlineData(2026, 11, 28, 11.15, 5.3, 46353.239583333)]
        public void DT2JDF_ComputesExpected1900EpochJulianDays(int y, int m, int d, double timePacked, double tzPacked, double expectedMinRough)
        {
            var ctx = NewCtx();
            double t = AstronomyFunctions.FNDG(ctx, timePacked);
            double tz = AstronomyFunctions.FNDG(ctx, tzPacked);
            double jdf = AstronomyFunctions.DT2JDF(ctx, new DateTime(y, m, d), t, tz, "INDIA", "N");
            Assert.Equal(expectedMinRough, jdf, 5);
            // Monotonic within same day by +1 hour = +1/24
            double jdfNextHr = AstronomyFunctions.DT2JDF(ctx, new DateTime(y, m, d), t + 1.0, tz, "INDIA", "N");
            Assert.Equal(1.0 / 24.0, jdfNextHr - jdf, 6);
        }

        // =========================================================================
        // 2. Ayanamsa, Sun/Moon/Planets, Lagna, Sunrise/Sunset (10+ birth charts)
        // =========================================================================

        [Theory]
        [InlineData(1981, 2, 8, 7.47, 30.19, 76.25, 5.3, "PATIALA", "INDIA")]
        [InlineData(1987, 2, 3, 21.05, 30.57, 76.32, 5.3, "ROPAR", "INDIA")]
        [InlineData(1990, 1, 1, 0.01, 28.39, 77.13, 5.3, "DELHI", "INDIA")]
        [InlineData(2000, 2, 29, 12.00, 19.04, 72.52, 5.3, "MUMBAI", "INDIA")]
        [InlineData(2024, 3, 20, 6.30, 13.05, 80.17, 5.3, "CHENNAI", "INDIA")]
        [InlineData(1985, 7, 15, 16.45, 51.30, -0.10, 0.0, "LONDON", "ENGLAND")]
        [InlineData(1998, 10, 10, 8.15, 40.71, -74.01, -5.0, "NEW YORK", "USA")]
        [InlineData(2010, 6, 21, 14.30, -33.87, 151.21, 10.0, "SYDNEY", "AUSTRALIA")]
        [InlineData(1975, 12, 22, 23.50, 22.34, 88.22, 5.3, "KOLKATA", "INDIA")]
        [InlineData(2026, 11, 28, 9.00, 30.19, 76.25, 5.3, "PATIALA", "INDIA")]
        public void BasicAstronomyCalc_ProducesValidLongitudesLagnaAyanamsaAndGati(
            int y, int m, int d, double timePacked, double lat, double lon, double tz, string place, string country)
        {
            var ctx = NewCtx();
            ctx.ApplyBirthInput(new BirthInput
            {
                Name = "TEST",
                BirthDate = new DateTime(y, m, d),
                BirthTimePackedOrHours = timePacked,
                PlaceName = place,
                Country = country,
                Latitude = lat,
                Longitude = lon,
                TimeZone = tz
            });

            AstronomyFunctions.Basic_Astronomy_Calc(ctx);

            // Ayanamsa in reasonable Lahiri/Nirmala range for 1975..2026
            Assert.InRange(ctx.dAyanamsa, 23.0, 24.5);

            // All 10 longitudes normalised in [0, 360)
            for (int p = 1; p <= 10; p++)
            {
                Assert.InRange(ctx.dPlt[p], 0.0, 360.0);
                int rasi = (int)AstronomyFunctions.FNTGR(ctx.dPlt[p] / 30.0) + 1;
                Assert.InRange(rasi, 1, 12);
                AstronomyFunctions.Cal_Nak_N_Charan(ctx, ctx.dPlt[p]);
                Assert.InRange(ctx.iAry[0], 1, 27);
                Assert.InRange(ctx.iAry[1], 1, 4);
            }

            HoroscopeChartsModule.PlanetsLongAndKundli_Printing_Janam_Patri(ctx);
            for (int p = 1; p <= 10; p++)
            {
                Assert.InRange(ctx.iRasi[p], 1, 12);
                Assert.InRange(ctx.NakNumber[p], 1, 27);
                Assert.InRange(ctx.NakCharan[p], 1, 4);
            }

            // Rahu & Ketu are exactly 180 degrees apart
            double sep = Math.Abs(ctx.dPlt[9] - ctx.dPlt[10]);
            if (sep > 180.0) sep = 360.0 - sep;
            Assert.Equal(180.0, sep, 2);

            // Sun motion ~ 57..62 arcminutes/day, Moon ~ 700..900 arcminutes/day
            Assert.InRange(ctx.dGati[2], 56.0, 63.0);
            Assert.InRange(ctx.dGati[3], 680.0, 930.0);

            // Rahu & Ketu UdayAsta/VakMar conventions preserved
            Assert.Equal("-", ctx.sUdayAsta[9]);
            Assert.Equal("-", ctx.sUdayAsta[10]);
            Assert.Equal("Vakri", ctx.sVakMar[9]);
            Assert.Equal("Vakri", ctx.sVakMar[10]);
        }

        // =========================================================================
        // 3. PanchangaModule: ReadPanchangSnapshot / Vaar / LagnaText (10+ cases)
        // =========================================================================

        // Exact parity with Nirmala.PanchangBridge.Read (SunRiseSetTimeZST from 6:00 AM + VaarAnkHindu).
        // Legacy sData[19] Vaar is one day behind the civil weekday; the web Panchang uses the civil weekday
        // (ComputeFullDailyPanchang), so these legacy expectations are intentionally unchanged.
        [Theory]
        [InlineData(2026, 11, 22, 7, "09.00 am to 10.30 am")]
        [InlineData(2026, 11, 23, 1, "04.30 pm to 06.00 pm")]
        [InlineData(2026, 11, 24, 2, "07.30 am to 09.00 am")]
        [InlineData(2026, 11, 25, 3, "03.00 pm to 04.30 pm")]
        [InlineData(2026, 11, 26, 4, "12.00 Nn to 01.30 pm")]
        [InlineData(2026, 11, 27, 5, "01.30 pm to 03.00 pm")]
        [InlineData(2026, 11, 28, 6, "10.30 am to 12.00 Nn")]
        [InlineData(2026, 6, 21, 0, "")]
        [InlineData(1981, 2, 8, 7, "09.00 am to 10.30 am")]
        [InlineData(1987, 2, 3, 2, "07.30 am to 09.00 am")]
        [InlineData(2000, 1, 1, 6, "10.30 am to 12.00 Nn")]
        public void PanchangaSnapshot_PopulatesAllFieldsAndRahuKaal(int y, int m, int d, int expectedVaar, string expectedRahu)
        {
            var snap = PanchangaModule.ReadPanchangSnapshot(new DateTime(y, m, d), "PATIALA,INDIA,30.19,76.25,5.3,N");
            Assert.True(string.IsNullOrEmpty(snap.Error), snap.Error);
            Assert.Equal(expectedVaar, snap.Vaar);
            Assert.Equal(expectedRahu, snap.RahuKaal);
            Assert.False(string.IsNullOrWhiteSpace(snap.Tithi));
            Assert.False(string.IsNullOrWhiteSpace(snap.Nakshatra));
            Assert.False(string.IsNullOrWhiteSpace(snap.Yoga));
            Assert.False(string.IsNullOrWhiteSpace(snap.Karan));
            Assert.False(string.IsNullOrWhiteSpace(snap.Sunrise));
            Assert.False(string.IsNullOrWhiteSpace(snap.Sunset));
            Assert.Equal(expectedVaar == 0 ? 0 : 8, snap.Parts.Count);
            if (expectedVaar == 4)
                Assert.Contains("Inauspicious", snap.Abhijit, StringComparison.OrdinalIgnoreCase);
            else
                Assert.Contains(" to ", snap.Abhijit, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(5)]
        [InlineData(6)]
        [InlineData(7)]
        [InlineData(8)]
        [InlineData(9)]
        [InlineData(10)]
        [InlineData(11)]
        [InlineData(12)]
        [InlineData(13)]
        public void LagnaTextForDay_SupportsAll12SignsPlusGodhuli13(int lagnaNo)
        {
            string text = PanchangaModule.LagnaTextForDay(new DateTime(2026, 11, 28), "PATIALA,INDIA,30.19,76.25,5.3,N", lagnaNo);
            Assert.False(string.IsNullOrWhiteSpace(text));
            Assert.Contains("to", text, StringComparison.OrdinalIgnoreCase);
        }

        // =========================================================================
        // 4. HoroscopeCharts, Dashas, Varga/Avastha, GrahBala, Ashtakavarga, Melapak, Yogas
        // =========================================================================

        [Theory]
        [InlineData(1981, 2, 8, 7.47, "KUNDALI")]
        [InlineData(1981, 2, 8, 7.47, "MEDIUM")]
        [InlineData(1981, 2, 8, 7.47, "DETAILED")]
        [InlineData(1987, 2, 3, 21.05, "KUNDALI")]
        [InlineData(1987, 2, 3, 21.05, "MEDIUM")]
        [InlineData(1987, 2, 3, 21.05, "DETAILED")]
        [InlineData(1992, 6, 15, 11.30, "KUNDALI")]
        [InlineData(1999, 9, 9, 4.15, "MEDIUM")]
        [InlineData(2005, 11, 14, 19.20, "DETAILED")]
        [InlineData(2020, 4, 2, 13.05, "PRASHAN")]
        public void ActionPlanOrchestrator_RunsAllReportChoicesCleanly(int y, int m, int d, double timePacked, string choice)
        {
            var input = new BirthInput
            {
                Name = "SAMPLE",
                Gender = "Male",
                BirthDate = new DateTime(y, m, d),
                BirthTimePackedOrHours = timePacked,
                PlaceName = "PATIALA",
                Country = "INDIA",
                Latitude = 30.19,
                Longitude = 76.25,
                TimeZone = 5.3
            };
            var res = ActionPlanOrchestrator.RunReport(
                input,
                choice,
                TestFixtureProviders.Create(),
                () => new DateTime(2026, 11, 28, 12, 0, 0),
                () => new DateTime(2026, 11, 28));

            Assert.False(string.IsNullOrWhiteSpace(res.ReportText));
            Assert.Equal(10, res.Board.Graha.Count);
            Assert.Equal(12, res.Board.HouseSigns.Count);
            Assert.Equal(12, res.Board.HouseLabels.Count);
            Assert.Equal(12, res.Board.Life.Count);
            Assert.Equal(7, res.Board.Strength.Count);
            Assert.True(res.Board.Birth.Count >= 6);
            Assert.True(res.Board.Sunrise.Count >= 6);
            Assert.Contains("Page No. :1", res.ReportText, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData(0, "Not Good")]
        [InlineData(15, "Not Good")]
        [InlineData(32, "Not Good")]
        [InlineData(33, "Average")]
        [InlineData(40, "Average")]
        [InlineData(49, "Average")]
        [InlineData(50, "Good")]
        [InlineData(75, "Good")]
        [InlineData(100, "Good")]
        [InlineData(150, "Good")]
        public void VerdictWord_MapsThresholdsCorrectly(int pct, string expected)
        {
            Assert.Equal(expected, ActionPlanOrchestrator.VerdictWord(pct));
        }

        [Theory]
        [InlineData(5, 15, 49, 60, 5, 15, 50, 0)]
        [InlineData(5, 15, 59, 60, 5, 16, 0, 0)]
        [InlineData(5, 29, 59, 60, 6, 0, 0, 0)]
        [InlineData(11, 29, 59, 60, 0, 0, 0, 0)]
        [InlineData(0, 0, 0, 120, 0, 0, 2, 0)]
        [InlineData(2, 10, 20, 30, 2, 10, 20, 30)]
        [InlineData(9, 25, 39, 39, 9, 25, 39, 39)]
        [InlineData(-1, 5, 0, 0, 11, 5, 0, 0)]
        [InlineData(0, 30, 0, 0, 1, 0, 0, 0)]
        [InlineData(10, 6, 13, 13, 10, 6, 13, 13)]
        public void NormaliseDms_CarriesSecondsMinutesDegreesAcrossSigns(
            int s, int d, int m, int sec, int es, int ed, int em, int esec)
        {
            ActionPlanOrchestrator.NormaliseDms(ref s, ref d, ref m, ref sec);
            Assert.Equal(es, s);
            Assert.Equal(ed, d);
            Assert.Equal(em, m);
            Assert.Equal(esec, sec);
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(2, 18)]
        [InlineData(5, 25)]
        [InlineData(7, 12)]
        [InlineData(10, 33)]
        [InlineData(14, 15)]
        [InlineData(19, 28)]
        [InlineData(22, 6)]
        [InlineData(27, 27)]
        [InlineData(36, 1)]
        public void MelapakCalc_ComputesAshtakootOutOf36UsingMatchDetFixture(int maleNak, int femaleNak)
        {
            var ctx = NewCtx();
            // Test direct MatchDet cell lookup:
            string cell = ctx.Providers.MatchDet.GetCell(maleNak <= 27 ? maleNak : 27, femaleNak <= 27 ? femaleNak : 27);
            Assert.False(string.IsNullOrWhiteSpace(cell));
            Assert.Contains("/", cell, StringComparison.Ordinal);

            // Also run full MelapakModule.Matching_for_27Nak on chart pairs
            ctx.ApplyBirthInput(new BirthInput
            {
                Name = "PARTNER",
                BirthDate = new DateTime(1981, 2, 8).AddDays(maleNak),
                BirthTimePackedOrHours = 8.00,
                PlaceName = "PATIALA",
                Country = "INDIA",
                Latitude = 30.19,
                Longitude = 76.25,
                TimeZone = 5.3
            });
            AstronomyFunctions.Basic_Astronomy_Calc(ctx);
            ctx.iRasiNum_M = (maleNak % 12) + 1;
            ctx.iRasiNum_F = (femaleNak % 12) + 1;
            MelapakModule.Matching_for_27Nak(ctx);
            Assert.Contains("MELAPAK", ctx.Tx, StringComparison.OrdinalIgnoreCase);
        }

        [Theory]
        [InlineData(1981, 2, 8, 7.47)]
        [InlineData(1987, 2, 3, 21.05)]
        [InlineData(1995, 5, 12, 14.20)]
        [InlineData(1975, 12, 22, 23.50)]
        [InlineData(2000, 1, 1, 12.00)]
        [InlineData(2012, 3, 31, 22.30)]
        [InlineData(1998, 1, 29, 10.10)]
        [InlineData(1994, 2, 3, 17.58)]
        [InlineData(2010, 1, 19, 3.25)]
        [InlineData(1982, 5, 15, 8.12)]
        public void AshtakavargaAndShadbala_PreserveCanonicalSums(int y, int m, int d, double timePacked)
        {
            var ctx = NewCtx();
            ActionPlanOrchestrator.InitControlPanelDefaults(ctx);
            ctx.ApplyBirthInput(new BirthInput
            {
                Name = "CHECK",
                BirthDate = new DateTime(y, m, d),
                BirthTimePackedOrHours = timePacked,
                PlaceName = "PATIALA",
                Country = "INDIA",
                Latitude = 30.19,
                Longitude = 76.25,
                TimeZone = 5.3
            });
            AstronomyFunctions.Basic_Astronomy_Calc(ctx);
            VargaAndAvasthaModule.Panchadha_Matri_Calc(ctx);
            HoroscopeChartsModule.Varg16KundaliesCalcAndPrinting(ctx);
            HoroscopeChartsModule.BhavaSpastaAndChalitKundli(ctx);
            GrahBalaModule.Graha_Bala_Calc_Printing(ctx);
            AshtakavargaModule.Astak_Varg(ctx);

            // Sarvashtakavarga total bindus across 12 signs = 337 (7 planets) + 49 (Lagna) = 386
            var avLines = ctx.Tx.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
            int srvIdx = Array.FindIndex(avLines, l => l.Contains("SARVASTAK VARG", StringComparison.Ordinal));
            Assert.True(srvIdx >= 0);
            string srvTotalLine = avLines.Skip(srvIdx).First(l => l.TrimStart().StartsWith("TOTAL", StringComparison.Ordinal));
            var srvNums = srvTotalLine.Substring(srvTotalLine.IndexOf("TOTAL", StringComparison.Ordinal) + 5)
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.Parse(s, CultureInfo.InvariantCulture))
                .ToList();
            Assert.Equal(12, srvNums.Count);
            Assert.Equal(386, srvNums.Sum());

            // First 7 planets (Surya..Sani) sum to 337 bindus
            var planetRows = avLines.Skip(srvIdx).Take(15).Where(l =>
            {
                string t = l.TrimStart();
                return t.StartsWith("Surya", StringComparison.Ordinal) || t.StartsWith("Chandra", StringComparison.Ordinal) ||
                       t.StartsWith("Mangla", StringComparison.Ordinal) || t.StartsWith("Budha", StringComparison.Ordinal) ||
                       t.StartsWith("Guru", StringComparison.Ordinal) || t.StartsWith("Sukra", StringComparison.Ordinal) ||
                       t.StartsWith("Sani", StringComparison.Ordinal);
            }).ToList();
            Assert.Equal(7, planetRows.Count);
            int sevenPlanetsTotal = planetRows.Sum(row => row.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Skip(1).Sum(n => int.Parse(n, CultureInfo.InvariantCulture)));
            Assert.Equal(337, sevenPlanetsTotal);

            // Shadbala Rupa and %age Obtained are positive and consistent for all 7 planets
            double[] minReq = { 0, 0, 6.5, 6.0, 5.0, 7.0, 6.5, 5.5, 5.0 };
            for (int p = 2; p <= 8; p++)
            {
                Assert.True(ctx.dShadbalaVirupas[p] > 0.0);
                Assert.Equal(ctx.dShadbalaVirupas[p] / 60.0, ctx.dShadbalaRupa[p], 6);
                Assert.Equal((ctx.dShadbalaRupa[p] / minReq[p]) * 100.0, ctx.dShadbalaPercent[p], 4);
                Assert.InRange(ctx.dIshtaBala[p], 0.0, 60.0);
                Assert.InRange(ctx.dKashtaBala[p], 0.0, 60.0);
            }
        }

        [Theory]
        [InlineData(2026, 11, 29, "NEW DELHI", "INDIA", 28.6139, 77.2090, 5.5, true)]
        [InlineData(2026, 3, 20, "PATIALA", "INDIA", 30.20, 76.24, 5.30, false)]
        [InlineData(2026, 6, 21, "MUMBAI", "INDIA", 19.0760, 72.8777, 5.5, true)]
        [InlineData(2026, 10, 29, "VARANASI", "INDIA", 25.3176, 82.9739, 5.5, true)]
        public void FullDailyPanchang_ComputesAllWindowsChoghadiyaMoonRiseSetAndMonths(
            int y, int m, int d, string place, string country, double lat, double lon, double tz, bool isDecimal)
        {
            var p = PanchangaModule.ComputeFullDailyPanchang(
                new DateTime(y, m, d), place, country, lat, lon, tz, "N", isDecimal, isDecimal);

            Assert.NotNull(p);
            Assert.False(string.IsNullOrWhiteSpace(p.Tithi.Name));
            Assert.False(string.IsNullOrWhiteSpace(p.Nakshatra.Name));
            Assert.False(string.IsNullOrWhiteSpace(p.Yoga.Name));
            Assert.InRange(p.NakshatraPada, 1, 4);
            Assert.NotEmpty(p.Karanas);
            Assert.InRange(p.Karanas.Count, 1, 2);
            Assert.Equal(8, p.DayChoghadiya.Count);
            Assert.Equal(8, p.NightChoghadiya.Count);
            Assert.InRange(p.SunriseHour, 4.5, 8.0);
            Assert.InRange(p.SunsetHour, 16.5, 20.5);
            Assert.False(string.IsNullOrWhiteSpace(p.RahuKaal.StartText));
            Assert.False(string.IsNullOrWhiteSpace(p.GulikaKaal.StartText));
            Assert.False(string.IsNullOrWhiteSpace(p.Yamaganda.StartText));
            Assert.False(string.IsNullOrWhiteSpace(p.AbhijitMuhurta.StartText));
            Assert.False(string.IsNullOrWhiteSpace(p.AmantaMaas));
            Assert.False(string.IsNullOrWhiteSpace(p.PurnimantaMaas));
            Assert.False(string.IsNullOrWhiteSpace(p.MoonSign));
            Assert.False(string.IsNullOrWhiteSpace(p.SunSign));
            Assert.True(p.MoonriseHour.HasValue || p.MoonsetHour.HasValue);
        }

        [Fact]
        public void FullDailyPanchang_DecimalAndPackedCoordsProduceIdenticalTithiAndSunrise()
        {
            // 30°30' N, 76°30' E, +5h30m
            var packed = PanchangaModule.ComputeFullDailyPanchang(
                new DateTime(2026, 11, 29), "PATIALA", "INDIA", 30.30, 76.30, 5.30, "N", false, false);
            var dec = PanchangaModule.ComputeFullDailyPanchang(
                new DateTime(2026, 11, 29), "PATIALA", "INDIA", 30.5, 76.5, 5.5, "N", true, true);

            Assert.Equal(packed.Tithi.Name, dec.Tithi.Name);
            Assert.Equal(packed.Nakshatra.Name, dec.Nakshatra.Name);
            Assert.Equal(packed.Sunrise, dec.Sunrise);
            Assert.Equal(packed.Sunset, dec.Sunset);
        }

        [Fact]
        public void VastuEngine_ScoresIdealAndDefectLayoutsCorrectly()
        {
            var good = VastuEngine.Evaluate("E", "Rectangular", new[]
            {
                new VastuRoomInput { RoomType = "Entrance", Direction = "NE" },
                new VastuRoomInput { RoomType = "Kitchen", Direction = "SE" },
                new VastuRoomInput { RoomType = "MasterBedroom", Direction = "SW" },
                new VastuRoomInput { RoomType = "Pooja", Direction = "NE" }
            });
            Assert.True(good.OverallScore >= 90);
            Assert.Equal("Highly Auspicious", good.Verdict);

            var defect = VastuEngine.Evaluate("SW", "Irregular", new[]
            {
                new VastuRoomInput { RoomType = "Toilet", Direction = "NE" },
                new VastuRoomInput { RoomType = "Kitchen", Direction = "SW" }
            });
            Assert.True(defect.OverallScore < 50);
            Assert.All(defect.Evaluations, e => Assert.False(string.IsNullOrWhiteSpace(e.DetailedRemedy)));
        }
    }
}
