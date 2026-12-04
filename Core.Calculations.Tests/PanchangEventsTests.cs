using System;
using System.Linq;
using Core.Calculations.Swiss;
using Xunit;

namespace Core.Calculations.Tests
{
    public class PanchangEventsTests
    {
        private const double Ist = 5.5;

        [Fact]
        public void December2026_HasDhanuSankranti_MidMonth()
        {
            var ev = PanchangEvents.Between(new DateTime(2026, 12, 1), new DateTime(2027, 1, 1), Ist);
            var s = ev.FirstOrDefault(e => e.Kind == "Sankranti");
            Assert.NotNull(s);
            Assert.Equal("Dhanu", s.Rashi);
            Assert.InRange(s.Local.Day, 15, 17);
        }

        [Fact]
        public void Events_AreSortedAndInsideRange()
        {
            var from = new DateTime(2026, 6, 1);
            var to = new DateTime(2026, 9, 1);
            var ev = PanchangEvents.Between(from, to, Ist);
            Assert.NotEmpty(ev);
            for (int i = 1; i < ev.Count; i++) Assert.True(ev[i - 1].Local <= ev[i].Local);
            Assert.All(ev, e => Assert.InRange(e.Local, from, to));
        }

        [Fact]
        public void Year2026_MercuryTurnsRetrogradeAndDirect()
        {
            var ev = PanchangEvents.Between(new DateTime(2026, 1, 1), new DateTime(2027, 1, 1), Ist);
            int vakri = ev.Count(e => e.Planet == "Mercury" && e.Kind == "Vakri");
            int margi = ev.Count(e => e.Planet == "Mercury" && e.Kind == "Margi");
            Assert.InRange(vakri, 2, 4);
            Assert.InRange(margi, 2, 4);
        }

        [Fact]
        public void EmptyOrReversedRange_ReturnsNothing()
        {
            Assert.Empty(PanchangEvents.Between(new DateTime(2026, 5, 2), new DateTime(2026, 5, 2), Ist));
            Assert.Empty(PanchangEvents.Between(new DateTime(2026, 5, 3), new DateTime(2026, 5, 2), Ist));
        }
    }
}
