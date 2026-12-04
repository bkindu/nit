using System;
using Core.Calculations.Swiss;
using Xunit;

namespace Core.Calculations.Tests
{
    public class SwissPanchangTests
    {
        private const double DelhiLat = 28.6139;
        private const double DelhiLon = 77.2090;
        private const double Ist = 5.5;
        private static readonly DateTime Dec1 = new DateTime(2026, 12, 1);

        private static void AssertNear(DateTime expectedLocal, PanchangTime actual, string what, double toleranceMinutes = 2.0)
        {
            Assert.NotNull(actual);
            double diff = Math.Abs((actual.Local - expectedLocal).TotalMinutes);
            Assert.True(diff <= toleranceMinutes,
                what + ": expected " + expectedLocal.ToString("yyyy-MM-dd HH:mm") + ", got " + actual.Local.ToString("yyyy-MM-dd HH:mm:ss") +
                " (diff " + diff.ToString("F1") + " min)");
        }

        private static DateTime At(int hour, int minute, int dayOffset = 0)
        {
            return Dec1.AddDays(dayOffset).AddHours(hour).AddMinutes(minute);
        }

        [Fact]
        public void NewDelhi_2026_12_01_MatchesDrikPanchangWithinTwoMinutes()
        {
            var p = PanchangService.Compute(Dec1, DelhiLat, DelhiLon, Ist, "New Delhi", new DateTime(2026, 12, 1, 6, 0, 0, DateTimeKind.Utc));

            AssertNear(At(6, 56), p.Sunrise, "Sunrise");
            AssertNear(At(17, 24), p.Sunset, "Sunset", 1.0);
            double nightHours = (p.NextSunrise.JdUt - p.Sunset.JdUt) * 24.0;
            var ratri = TimeSpan.Parse(p.RatrimaanText, System.Globalization.CultureInfo.InvariantCulture);
            Assert.True(Math.Abs(ratri.TotalHours - nightHours) < (2.0 / 3600.0), "Ratrimaan " + p.RatrimaanText);
            Assert.Equal(12, p.DayHora.Count);
            Assert.Equal(12, p.NightHora.Count);
            Assert.True(p.Varjyam.Count >= 1);
            Assert.True(p.AmritKalam.Count >= 1);
            Assert.NotNull(p.Nishita);
            Assert.NotNull(p.Godhuli);
            Assert.Equal("North", p.DishaShool);

            Assert.Equal(23, p.Tithi.Number);
            Assert.Equal("Ashtami", p.Tithi.Name);
            Assert.Equal("Krishna", p.Tithi.Paksha);
            AssertNear(At(23, 13), p.Tithi.End, "Ashtami end");
            Assert.Equal("Navami", p.NextTithi.Name);

            Assert.Equal("Magha", p.Nakshatra.Name);
            Assert.Equal("Ketu", p.Nakshatra.Lord);
            AssertNear(At(9, 0), p.Nakshatra.End, "Magha end");
            Assert.Equal("Purva Phalguni", p.NextNakshatra.Name);

            Assert.Equal("Vaidhriti", p.Yoga.Name);
            AssertNear(At(12, 15), p.Yoga.End, "Vaidhriti end");
            Assert.Equal("Vishkambha", p.NextYoga.Name);

            Assert.True(p.Karanas.Count >= 2);
            Assert.Equal("Balava", p.Karanas[0].Name);
            AssertNear(At(11, 38), p.Karanas[0].End, "Balava end");
            Assert.Equal("Kaulava", p.Karanas[1].Name);
            AssertNear(At(23, 13), p.Karanas[1].End, "Kaulava end");

            AssertNear(At(14, 47), p.RahuKaal.Start, "Rahu start");
            AssertNear(At(16, 5), p.RahuKaal.End, "Rahu end");
            AssertNear(At(9, 33), p.Yamaganda.Start, "Yamaganda start");
            AssertNear(At(10, 52), p.Yamaganda.End, "Yamaganda end");
            AssertNear(At(12, 10), p.Gulika.Start, "Gulika start");
            AssertNear(At(13, 28), p.Gulika.End, "Gulika end");
            AssertNear(At(11, 49), p.Abhijit.Start, "Abhijit start");
            AssertNear(At(12, 31), p.Abhijit.End, "Abhijit end");

            AssertNear(At(0, 42, 1), p.Moonrise, "Moonrise");
            Assert.Equal("Next", p.Moonrise.DayLabel);
            AssertNear(At(12, 33), p.Moonset, "Moonset");

            Assert.Equal("Tuesday", p.VaarName);
            Assert.StartsWith("Leo", p.MoonRashi.Name);
            Assert.StartsWith("Scorpio", p.SunRashi.Name);
            Assert.Equal("Kartika", p.AmantaMaas);
            Assert.Equal("Margashirsha", p.PurnimantaMaas);
            Assert.Equal(2083, p.VikramSamvat);
            Assert.Equal(1948, p.ShakaSamvat);
            Assert.InRange(p.Ayanamsa, 24.20, 24.27);
            Assert.Equal(8, p.DayChoghadiya.Count);
            Assert.Equal(8, p.NightChoghadiya.Count);
            Assert.Equal("Rog", p.DayChoghadiya[0].Name);
            Assert.Equal("Kaal", p.NightChoghadiya[0].Name);
        }

        [Fact]
        public void Muktsar_SunriseIsLaterThanDelhi_AndAngaEndsAreTheSame()
        {
            var delhi = PanchangService.Compute(Dec1, DelhiLat, DelhiLon, Ist);
            var muktsar = PanchangService.Compute(Dec1, PanchangService.MuktsarLatitude, PanchangService.MuktsarLongitude, Ist, "Muktsar");

            AssertNear(At(7, 9), muktsar.Sunrise, "Muktsar sunrise", 5.0);
            Assert.True(muktsar.Sunrise.Local > delhi.Sunrise.Local);
            Assert.Equal(delhi.Tithi.Number, muktsar.Tithi.Number);
            Assert.True(Math.Abs((muktsar.Tithi.End.Local - delhi.Tithi.End.Local).TotalSeconds) <= 2);
            Assert.True(Math.Abs((muktsar.Nakshatra.End.Local - delhi.Nakshatra.End.Local).TotalSeconds) <= 2);
        }

        [Fact]
        public void Choghadiya_MarksNowSlot()
        {
            // 1 Dec 2026 10:00 IST = 04:30 UTC — din ka teesra/chautha slot
            var p = PanchangService.Compute(Dec1, DelhiLat, DelhiLon, Ist, null, new DateTime(2026, 12, 1, 4, 30, 0, DateTimeKind.Utc));
            int nowCount = 0;
            foreach (var s in p.DayChoghadiya) if (s.IsNow) nowCount++;
            foreach (var s in p.NightChoghadiya) if (s.IsNow) nowCount++;
            Assert.Equal(1, nowCount);
        }

        [Fact]
        public void Wednesday_Abhijit_KeepsClockTime()
        {
            var p = PanchangService.Compute(new DateTime(2026, 12, 2), DelhiLat, DelhiLon, Ist);
            Assert.False(p.Abhijit.IsAuspicious);
            Assert.Contains(":", p.Abhijit.Start.Text);
            Assert.Contains(":", p.Abhijit.End.Text);
            Assert.Equal("North", p.DishaShool);
            Assert.True(p.Durmuhurta.Count >= 1);
        }

        [Theory]
        [InlineData(1, "Kimstughna")]
        [InlineData(2, "Bava")]
        [InlineData(3, "Balava")]
        [InlineData(8, "Vishti")]
        [InlineData(9, "Bava")]
        [InlineData(57, "Vishti")]
        [InlineData(58, "Shakuni")]
        [InlineData(59, "Chatushpada")]
        [InlineData(60, "Naga")]
        public void KaranaMapping(int number, string expected)
        {
            Assert.Equal(expected, PanchangService.KaranaName(number));
        }

        [Theory]
        [InlineData(1, "Pratipada", "Shukla")]
        [InlineData(15, "Purnima", "Shukla")]
        [InlineData(16, "Pratipada", "Krishna")]
        [InlineData(23, "Ashtami", "Krishna")]
        [InlineData(30, "Amavasya", "Krishna")]
        public void TithiNamesAndPaksha(int number, string name, string paksha)
        {
            Assert.Equal(name, PanchangService.TithiName(number));
            Assert.Equal(paksha, PanchangService.PakshaOf(number));
        }

        [Theory]
        [InlineData(370, 10)]
        [InlineData(-10, -10)]
        [InlineData(190, -170)]
        [InlineData(180, 180)]
        [InlineData(-190, 170)]
        public void Normalize180_HandlesWrap(double input, double expected)
        {
            Assert.Equal(expected, PanchangService.Normalize180(input), 9);
        }
    }
}
