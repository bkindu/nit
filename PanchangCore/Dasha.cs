using System;
using System.Collections.Generic;

namespace PanchangCore
{
    public sealed class DashaPeriod
    {
        public int Level { get; set; }              // 1 Maha, 2 Antar, 3 Pratyantar, 4 Sookshma ...
        public string Lord { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public double Years { get; set; }
        public double StartJd, EndJd;               // local-time Julian dates
        public double YearDays;

        /// <summary>Sub-periods (next level) of this period.</summary>
        public List<DashaPeriod> Children()
        {
            return Vimshottari.Split(this);
        }
    }

    public sealed class VimshottariDasha
    {
        public string BirthNakshatra { get; set; }
        public string StartLord { get; set; }
        /// <summary>Balance of the first dasha at birth, in years.</summary>
        public double BalanceYears { get; set; }
        public int BalanceYearsPart { get; set; }
        public int BalanceMonthsPart { get; set; }
        public int BalanceDaysPart { get; set; }
        public List<DashaPeriod> Maha { get; set; }

        /// <summary>Running period at each level (Maha, Antar, Pratyantar, Sookshma) on the given local date/time.</summary>
        public List<DashaPeriod> Running(DateTime local, int levels)
        {
            double jd = TimeScale.ToJd(local);
            var result = new List<DashaPeriod>();
            List<DashaPeriod> list = Maha;
            for (int lv = 0; lv < levels && list != null; lv++)
            {
                DashaPeriod hit = null;
                foreach (var p in list) if (jd >= p.StartJd && jd < p.EndJd) { hit = p; break; }
                if (hit == null) break;
                result.Add(hit);
                list = hit.Children();
            }
            return result;
        }
    }

    internal static class Vimshottari
    {
        public static readonly string[] Order = { "Ketu", "Venus", "Sun", "Moon", "Mars", "Rahu", "Jupiter", "Saturn", "Mercury" };
        public static readonly double[] Years = { 7, 20, 6, 10, 7, 18, 16, 19, 17 };

        public static int Index(string lord) { return Array.IndexOf(Order, lord); }

        public static VimshottariDasha Build(double moonSidereal, double birthJdLocal, double yearDays)
        {
            double w = 360.0 / 27.0;
            int nak = (int)(moonSidereal / w);
            int start = nak % 9;
            double frac = (moonSidereal - nak * w) / w;           // elapsed part of the nakshatra
            double balance = Years[start] * (1.0 - frac);
            double elapsed = Years[start] * frac;
            double jd0 = birthJdLocal - elapsed * yearDays;       // start of the first (birth) maha dasha

            var res = new VimshottariDasha();
            res.BirthNakshatra = Names.Nakshatra[nak];
            res.StartLord = Order[start];
            res.BalanceYears = balance;
            double b = balance;
            res.BalanceYearsPart = (int)b; b = (b - (int)b) * 12;
            res.BalanceMonthsPart = (int)b; b = (b - (int)b) * 30;
            res.BalanceDaysPart = (int)Math.Round(b);
            res.Maha = new List<DashaPeriod>();
            double t = jd0;
            for (int i = 0; i < 9; i++)
            {
                int li = (start + i) % 9;
                var p = new DashaPeriod { Level = 1, Lord = Order[li], Years = Years[li], YearDays = yearDays, StartJd = t };
                t += Years[li] * yearDays;
                p.EndJd = t; p.Start = TimeScale.FromJd(p.StartJd); p.End = TimeScale.FromJd(p.EndJd);
                res.Maha.Add(p);
            }
            return res;
        }

        public static List<DashaPeriod> Split(DashaPeriod parent)
        {
            var list = new List<DashaPeriod>();
            int s = Index(parent.Lord);
            double t = parent.StartJd;
            for (int i = 0; i < 9; i++)
            {
                int li = (s + i) % 9;
                double yrs = parent.Years * Years[li] / 120.0;
                var p = new DashaPeriod { Level = parent.Level + 1, Lord = Order[li], Years = yrs, YearDays = parent.YearDays, StartJd = t };
                t += yrs * parent.YearDays;
                p.EndJd = t; p.Start = TimeScale.FromJd(p.StartJd); p.End = TimeScale.FromJd(p.EndJd);
                list.Add(p);
            }
            // keep the last end exactly equal to the parent's end (no drift)
            list[list.Count - 1].EndJd = parent.EndJd; list[list.Count - 1].End = parent.End;
            return list;
        }
    }
}
