using System;
using System.Collections.Generic;
using System.Globalization;
using VedicPanchang;

namespace Core.Calculations.Swiss
{
    /// <summary>Ek grah ghatna: Sankranti, rashi parivartan, Vakri/Margi, Uday/Asta.</summary>
    public sealed class PanchangEvent
    {
        /// <summary>Local (zone) time.</summary>
        public DateTime Local { get; set; }
        /// <summary>Sankranti | Ingress | Vakri | Margi | Asta | Uday.</summary>
        public string Kind { get; set; } = string.Empty;
        public string Planet { get; set; } = string.Empty;
        public string Rashi { get; set; } = string.Empty;
        /// <summary>Short readable line, jaise "Mars enters Simha".</summary>
        public string Title { get; set; } = string.Empty;
    }

    /// <summary>
    /// Mahine / date-range ki grah ghatnayein (MIT VedicPanchang VedicCalendar par). Sun sankranti, Mercury..Saturn ka
    /// rashi parivartan, Vakri/Margi aur Uday/Asta. Time zone ke hisab se local time.
    /// </summary>
    public static class PanchangEvents
    {
        private static readonly Body[] Planets5 = { Body.Mercury, Body.Venus, Body.Mars, Body.Jupiter, Body.Saturn };

        /// <summary>Events in [fromLocal, toLocalExclusive) sorted by time.</summary>
        public static List<PanchangEvent> Between(DateTime fromLocal, DateTime toLocalExclusive, double tz)
        {
            var list = new List<PanchangEvent>();
            DateTime a = fromLocal.Date, b = toLocalExclusive.Date;
            if (b <= a) return list;

            foreach (var s in VedicCalendar.Sankrantis(a, b, tz))
                list.Add(new PanchangEvent
                {
                    Local = s.Time, Kind = "Sankranti", Planet = "Sun", Rashi = s.SignName,
                    Title = "Sun enters " + s.SignName + " (" + s.SignName + " Sankranti)"
                });

            foreach (var body in Planets5)
            {
                string name = body.ToString();
                foreach (var e in VedicCalendar.Ingresses(body, a, b, tz))
                    list.Add(new PanchangEvent
                    {
                        Local = e.Time, Kind = "Ingress", Planet = name, Rashi = e.SignName,
                        Title = name + " enters " + e.SignName + (e.Retrograde ? " (retrograde)" : string.Empty)
                    });

                foreach (var e in VedicCalendar.Stations(body, a, b, tz))
                    list.Add(new PanchangEvent
                    {
                        Local = e.Time, Kind = e.Kind, Planet = name, Rashi = e.Rashi,
                        Title = name + " " + e.Kind + (e.Kind == "Vakri" ? " (turns retrograde)" : " (turns direct)") + " in " + e.Rashi
                    });

                foreach (var e in VedicCalendar.UdayAsta(body, a, b, tz))
                    list.Add(new PanchangEvent
                    {
                        Local = e.Time, Kind = e.Kind, Planet = name, Rashi = e.Rashi,
                        Title = name + " " + e.Kind + (e.Kind == "Asta" ? " (combust)" : " (rises from combustion)") + " in " + e.Rashi
                    });
            }

            list.Sort((x, y) => x.Local.CompareTo(y.Local));
            return list;
        }

        /// <summary>"3 Dec 10:45 PM".</summary>
        public static string TimeText(DateTime t)
        {
            DateTime r = t.AddSeconds(30);
            return r.ToString("d MMM hh:mm tt", CultureInfo.InvariantCulture);
        }
    }
}
