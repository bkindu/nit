using System.Globalization;
using Core.Calculations;
using Core.Calculations.Swiss;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Swiss <see cref="PanchangResult"/> ko purane <see cref="FullDailyPanchang"/> me badalta hai,
    /// taaki Home, Muhurat, Panchang view aur API bina badlaav ke chalein.
    /// </summary>
    public static class SwissPanchangAdapter
    {
        public static FullDailyPanchang ToFullDailyPanchang(PanchangResult r, string country)
        {
            bool krishna = r.Tithi != null && r.Tithi.Number > 15;
            var f = new FullDailyPanchang
            {
                Date = r.Date,
                DateText = r.Date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture),
                PlaceName = r.PlaceName,
                Country = country ?? string.Empty,
                LatitudeDecimal = r.Latitude,
                LongitudeDecimal = r.Longitude,
                TimeZoneDecimal = r.TimeZone,
                VaarNumber = r.VaarNumber,
                VaarName = r.VaarName,
                VaarNameHi = r.VaarNameHi,
                VaarLord = r.VaarLord,
                Paksha = krishna ? "Krishna" : "Shukla",
                PakshaHi = krishna ? "कृष्ण पक्ष" : "शुक्ल पक्ष",
                TithiNumber = r.Tithi.Number,
                Tithi = Anga(r.Tithi, krishna ? "Krishna Paksha" : "Shukla Paksha"),
                NextTithi = Anga(r.NextTithi, null),
                NakshatraNumber = r.Nakshatra.Number,
                NakshatraPada = r.Nakshatra.Pada,
                NakshatraLord = r.Nakshatra.Lord,
                Nakshatra = Anga(r.Nakshatra, "Pada " + r.Nakshatra.Pada + " | Lord: " + r.Nakshatra.Lord),
                NextNakshatra = Anga(r.NextNakshatra, null),
                YogaNumber = r.Yoga.Number,
                Yoga = Anga(r.Yoga, null),
                NextYoga = Anga(r.NextYoga, null),
                Sunrise = r.Sunrise.Display,
                Sunset = r.Sunset.Display,
                SunriseHour = r.Sunrise.HourOfDay,
                SunsetHour = r.Sunset.HourOfDay,
                Moonrise = r.Moonrise != null ? r.Moonrise.Display : "No Moonrise",
                Moonset = r.Moonset != null ? r.Moonset.Display : "No Moonset",
                MoonriseHour = r.Moonrise != null ? (double?)r.Moonrise.HourOfDay : null,
                MoonsetHour = r.Moonset != null ? (double?)r.Moonset.HourOfDay : null,
                RahuKaal = Window(r.RahuKaal),
                GulikaKaal = Window(r.Gulika),
                Yamaganda = Window(r.Yamaganda),
                AbhijitMuhurta = Abhijit(r),
                AmantaMaas = r.AmantaMaas,
                PurnimantaMaas = r.PurnimantaMaas,
                VikramSamvat = r.VikramSamvat.ToString(CultureInfo.InvariantCulture),
                ShakaSamvat = r.ShakaSamvat.ToString(CultureInfo.InvariantCulture),
                MoonSign = r.MoonRashi.Name,
                MoonSignHi = r.MoonRashi.NameHi,
                SunSign = r.SunRashi.Name,
                SunSignHi = r.SunRashi.NameHi,
                Dinman = r.DinmaanGhatyadi + " Ghatyadi (" + r.DinmaanText + ")"
            };

            foreach (var k in r.Karanas)
                f.Karanas.Add(Anga(k, null));

            for (int i = 0; i < r.DayChoghadiya.Count; i++)
                f.DayChoghadiya.Add(Slot(r.DayChoghadiya[i], i + 1, true));
            for (int i = 0; i < r.NightChoghadiya.Count; i++)
                f.NightChoghadiya.Add(Slot(r.NightChoghadiya[i], i + 1, false));

            return f;
        }

        private static PanchangWindow Anga(AngaSpan a, string extra)
        {
            if (a == null) return null;
            return new PanchangWindow
            {
                Name = a.Name,
                NameHi = a.NameHi,
                Extra = extra ?? string.Empty,
                StartText = a.Start.Display,
                EndText = a.End.Display,
                StartHour = a.Start.HourOfDay,
                EndHour = a.End.HourOfDay,
                IsAuspicious = true
            };
        }

        private static PanchangWindow Window(TimeWindow w)
        {
            return new PanchangWindow
            {
                Name = w.Name,
                NameHi = w.NameHi,
                Extra = w.Quality,
                StartText = w.Start.Display,
                EndText = w.End.Display,
                StartHour = w.Start.HourOfDay,
                EndHour = w.End.HourOfDay,
                IsAuspicious = w.IsAuspicious
            };
        }

        private static PanchangWindow Abhijit(PanchangResult r)
        {
            var w = Window(r.Abhijit);
            w.Name = "Abhijit Muhurta";
            w.NameHi = "अभिजीत मुहूर्त";
            if (r.VaarNumber == 4)
            {
                // Budhvaar ko Abhijit shubh nahi — purane engine jaisa display
                w.Extra = "Avoid on Wednesday";
                w.StartText = "Inauspicious (Wed)";
                w.EndText = "-";
            }
            else
            {
                w.Extra = "Auspicious";
            }
            return w;
        }

        private static ChoghadiyaSlot Slot(TimeWindow w, int index, bool isDay)
        {
            return new ChoghadiyaSlot
            {
                Index = index,
                IsDay = isDay,
                Name = w.Name,
                NameHi = w.NameHi,
                Effect = ChaturGhatika.Effect(w.Name),
                Quality = w.Quality,
                StartText = w.Start.Display,
                EndText = w.End.Display,
                StartHour = w.Start.HourOfDay,
                EndHour = w.End.HourOfDay
            };
        }
    }
}
