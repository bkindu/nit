using System;
using Core.Calculations;
using Xunit;

namespace Core.Calculations.Tests
{
    public class AdminUpsertKeysTests
    {
        [Fact]
        public void PlaceKey_NormalizesWhitespaceAndCase()
        {
            var a = AdminUpsertKeys.PlaceKey("  Jaipur ", "Rajasthan", "India");
            var b = AdminUpsertKeys.PlaceKey("jaipur", "  rajasthan", "INDIA");
            Assert.Equal(a, b);
            Assert.Equal("jaipur|rajasthan|india", a);
        }

        [Fact]
        public void ArticleKey_SlugStyle()
        {
            Assert.Equal("sample-article", AdminUpsertKeys.ArticleKey("Sample Article"));
        }

        [Fact]
        public void MantraAndRemedyKeys()
        {
            Assert.Equal("gayatri|surya", AdminUpsertKeys.MantraKey("Gayatri", "Surya"));
            Assert.Equal("shani shanti|saturn", AdminUpsertKeys.RemedyKey("Shani Shanti", "Saturn"));
        }

        [Fact]
        public void UserKey_PrefersEmailThenMobile()
        {
            Assert.Equal("e:a@b.com", AdminUpsertKeys.UserKey("A@B.com", "999"));
            Assert.Equal("m:9999999999", AdminUpsertKeys.UserKey("", "9999999999"));
            Assert.Equal("", AdminUpsertKeys.UserKey("", ""));
        }

        [Theory]
        [InlineData(null, false)]
        [InlineData("2099-01-01", false)]
        [InlineData("2000-01-01", true)]
        public void LicenceExpiry(string dateText, bool expired)
        {
            DateTime? d = null;
            if (dateText != null) d = DateTime.Parse(dateText);
            Assert.Equal(expired, AdminUpsertKeys.IsLicenceExpired(d, new DateTime(2026, 12, 5)));
        }
    }
}
