using System;
using Microsoft.VisualBasic;
using Xunit;

namespace Core.Calculations.Tests
{
    public class VbCompatTests
    {
        [Theory]
        [InlineData(7, 2, 3L)]
        [InlineData(-7, 2, -3L)]
        [InlineData(7, -2, -3L)]
        [InlineData(-7, -2, 3L)]
        [InlineData(5.5, 2.0, 3L)]   // Banker round 5.5 -> 6 (even), 6 \ 2 = 3
        [InlineData(4.5, 2.0, 2L)]   // 4.5 rounds to 4 (even), 4 \ 2 = 2
        [InlineData(2.9, 1.4, 3L)]   // 2.9->3, 1.4->1, 3\1=3
        [InlineData(100.0, 3.0, 33L)]
        [InlineData(0.0, 5.0, 0L)]
        [InlineData(-5.5, 2.0, -3L)] // -5.5 -> -6, -6 \ 2 = -3
        public void IntDiv_MatchesVbSemantics(double a, double b, long expected)
        {
            Assert.Equal(expected, VbCompat.IntDiv(a, b));
        }

        [Theory]
        [InlineData(10.0, 3.0, 1.0)]
        [InlineData(-10.0, 3.0, -1.0)]
        [InlineData(10.5, 3.0, 1.5)]
        [InlineData(29460.0, 7.0, 4.0)]
        [InlineData(365.0, 360.0, 5.0)]
        [InlineData(0.0, 7.0, 0.0)]
        [InlineData(7.0, 7.0, 0.0)]
        [InlineData(-1.5, 1.0, -0.5)]
        [InlineData(14.0, 15.0, 14.0)]
        [InlineData(15.0, 15.0, 0.0)]
        public void DblMod_MatchesVbMod(double a, double b, double expected)
        {
            Assert.Equal(expected, VbCompat.DblMod(a, b), 12);
        }

        [Theory]
        [InlineData(3.7, 3.0)]
        [InlineData(-3.7, -4.0)]
        [InlineData(-3.1, -4.0)]
        [InlineData(0.0, 0.0)]
        [InlineData(29.99999999, 29.0)]
        public void VbInt_FloorsTowardNegativeInfinity(double x, double expected)
        {
            Assert.Equal(expected, VbCompat.VbInt(x), 12);
            Assert.Equal(Conversion.Int(x), VbCompat.VbInt(x), 12);
        }

        [Theory]
        [InlineData(3.7, 3.0)]
        [InlineData(-3.7, -3.0)]
        [InlineData(-3.1, -3.0)]
        [InlineData(0.0, 0.0)]
        [InlineData(-0.9, 0.0)]
        public void VbFix_TruncatesTowardZero(double x, double expected)
        {
            Assert.Equal(expected, VbCompat.VbFix(x), 12);
            Assert.Equal(Conversion.Fix(x), VbCompat.VbFix(x), 12);
        }

        [Theory]
        [InlineData(0.5, 0)]
        [InlineData(1.5, 2)]
        [InlineData(2.5, 2)]
        [InlineData(3.5, 4)]
        [InlineData(12.345, 12)]
        [InlineData(-2.5, -2)]
        [InlineData(-3.5, -4)]
        [InlineData(29.4, 29)]
        [InlineData(29.6, 30)]
        [InlineData(0.0, 0)]
        public void VbCInt_UsesBankersRounding(double x, int expected)
        {
            Assert.Equal(expected, VbCompat.VbCInt(x));
            Assert.Equal(Conversion.Int(x + 0) == x ? (int)x : VbCompat.VbCInt(x), expected);
        }

        [Theory]
        [InlineData(0.0, " 0")]
        [InlineData(0.5, " .5")]
        [InlineData(-0.5, "-.5")]
        [InlineData(0.3, " .3")]
        [InlineData(5.3, " 5.3")]
        [InlineData(76.25, " 76.25")]
        [InlineData(-12.4, "-12.4")]
        [InlineData(11.0, " 11")]
        [InlineData(1.0, " 1")]
        [InlineData(23.589722, " 23.589722")]
        public void VbStr_MatchesMicrosoftVisualBasicStr(double n, string expected)
        {
            Assert.Equal(expected, VbCompat.VbStr(n));
            Assert.Equal(Conversion.Str(n), VbCompat.VbStr(n));
        }

        [Theory]
        [InlineData("", 0.0)]
        [InlineData("   ", 0.0)]
        [InlineData("30.19", 30.19)]
        [InlineData(" 76.25 ", 76.25)]
        [InlineData("5.30", 5.3)]
        [InlineData("-33.87", -33.87)]
        [InlineData("12.5ABC", 12.5)]
        [InlineData("ABC12.5", 0.0)]
        [InlineData(" 1 2 . 3 4 ", 12.34)]
        [InlineData("1.5E2", 150.0)]
        public void VbVal_MatchesMicrosoftVisualBasicVal(string input, double expected)
        {
            Assert.Equal(expected, VbCompat.VbVal(input), 12);
            Assert.Equal(Conversion.Val(input), VbCompat.VbVal(input), 12);
        }

        [Theory]
        [InlineData("08.02.1981", 1, 2, "08")]
        [InlineData("08.02.1981", 4, 2, "02")]
        [InlineData("08.02.1981", 7, 4, "1981")]
        [InlineData("08.02.1981", 15, 2, "")]
        [InlineData("ABC", 2, 10, "BC")]
        [InlineData("", 1, 3, "")]
        public void Mid_OneBased_MatchesVbMid(string s, int start, int len, string expected)
        {
            Assert.Equal(expected, VbCompat.Mid(s, start, len));
            Assert.Equal(Strings.Mid(s, start, len), VbCompat.Mid(s, start, len));
        }

        [Fact]
        public void Left_Right_InStr_Space_StrDup_Choose_Dates_MatchVb()
        {
            Assert.Equal("08", VbCompat.Left("08.02.1981", 2));
            Assert.Equal("1981", VbCompat.Right("08.02.1981", 4));
            Assert.Equal(" 1", VbCompat.Right(VbCompat.VbStr(1), 2));
            Assert.Equal("11", VbCompat.Right(VbCompat.VbStr(11), 2));
            Assert.Equal(3, VbCompat.InStr("08.02.1981", "."));
            Assert.Equal(6, VbCompat.InStr(4, "08.02.1981", "."));
            Assert.Equal(0, VbCompat.InStr("08.02.1981", "/"));
            Assert.Equal("   ", VbCompat.Space(3));
            Assert.Equal("###", VbCompat.StrDup(3, "#"));
            Assert.Equal("MON", VbCompat.Choose(3, "ASC", "SUN", "MON"));
            Assert.Null(VbCompat.Choose<string>(0, "ASC", "SUN"));

            // Epoch check: 31-Dec-1899 to 08-Feb-1981 = 29624 days
            var epoch = new DateTime(1899, 12, 31);
            var dob = VbCompat.DateSerial(1981, 2, 8);
            Assert.Equal(29624L, VbCompat.DateDiffDays(epoch, dob));
            Assert.Equal(1, VbCompat.Weekday(dob)); // 8 Feb 1981 was Sunday
            Assert.Equal(new DateTime(1981, 1, 31), VbCompat.DateSerial(1981, 2, 0));
        }
    }
}
