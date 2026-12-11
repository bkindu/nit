using System;
using System.Collections.Generic;
using PanchangCore;
using PcKundli = PanchangCore.KundliResult;
using PcPlanet = PanchangCore.KundliPlanet;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>Maps PanchangCore kundli output to the web <see cref="KundliResult"/> DTO.</summary>
    public static class PanchangCoreKundliMapper
    {
        private static readonly string[] RashiNames =
        {
            "", "Aries", "Taurus", "Gemini", "Cancer", "Leo", "Virgo",
            "Libra", "Scorpio", "Sagittarius", "Capricorn", "Aquarius", "Pisces"
        };

        /// <summary>
        /// Web API uses packed atlas HH.MM (5.30) or decimal (5.5) and packed DD.MM coords.
        /// </summary>
        public static KundliResult Calculate(
            int day, int month, int year,
            double localHours,
            double longitude, double latitude,
            double timezoneOffset)
        {
            double lat = CoreCalcAdapter.NormalizeCoordinateToDecimal(latitude);
            double lon = CoreCalcAdapter.NormalizeCoordinateToDecimal(longitude);
            double tz = CoreCalcAdapter.NormalizeTimeZoneToDecimal(timezoneOffset);

            int hour = (int)Math.Floor(localHours);
            int minute = (int)Math.Round((localHours - hour) * 60.0);
            if (minute >= 60)
            {
                hour += 1;
                minute -= 60;
            }
            if (hour >= 24)
            {
                hour = 23;
                minute = 59;
            }
            DateTime birthLocal = new DateTime(year, month, day, hour, minute, 0);

            PcKundli raw = PanchangCoreHost.Kundli.Calculate(birthLocal, lat, lon, tz, PanchangCoreHost.CreateKundliOptions());
            return Map(raw, tz);
        }

        public static KundliResult Map(PcKundli raw, double tzHours)
        {
            if (raw == null)
            {
                throw new ArgumentNullException("raw");
            }

            double jdLocal = TimeScale.ToJd(raw.BirthLocal);
            double jdUt = jdLocal - tzHours / 24.0;

            var result = new KundliResult();
            result.Ayanamsa = Math.Round(raw.Ayanamsa, 6);
            result.AyanamsaNutated = Math.Round(raw.Ayanamsa, 6);
            result.JulianDayFraction = jdUt;
            result.Midheaven = raw.MidheavenSidereal;
            result.Lagna = raw.Lagna.Longitude;
            result.LagnaDegrees = raw.Lagna.Longitude;
            result.SiderealTime = Math.Round(TimeScale.Norm360(TimeScale.Gmst(jdUt, jdUt + TimeScale.DeltaT(jdUt) / 86400.0) * 180.0 / Math.PI + raw.Longitude), 6);

            // True Rahu always available from ephemeris (even when chart uses mean node).
            result.TrueRahu = Math.Round(PanchangCoreHost.Ephemeris.TrueRahu(jdUt), 6);

            PcPlanet[] ordered = new PcPlanet[9];
            for (int i = 0; i < raw.Planets.Count && i < 9; i++)
            {
                ordered[raw.Planets[i].Index] = raw.Planets[i];
            }

            result.Sun = Lon(ordered, 0);
            result.Moon = Lon(ordered, 1);
            result.Mars = Lon(ordered, 2);
            result.Mercury = Lon(ordered, 3);
            result.Jupiter = Lon(ordered, 4);
            result.Venus = Lon(ordered, 5);
            result.Saturn = Lon(ordered, 6);
            result.Rahu = Lon(ordered, 7);
            result.Ketu = Lon(ordered, 8);

            int lagnaRashi = raw.Lagna.Sign + 1;
            result.AscendantRashiName = RashiNames[lagnaRashi];
            result.PlanetPositions = new List<PlanetPosition>();

            result.PlanetPositions.Add(ToPlanetPosition("Lagna", raw.Lagna, lagnaRashi, 1));
            result.Ascendant = result.PlanetPositions[0];

            string[] names = { "Sun", "Moon", "Mars", "Mercury", "Jupiter", "Venus", "Saturn", "Rahu", "Ketu" };
            for (int i = 0; i < 9; i++)
            {
                PcPlanet p = ordered[i] ?? FindByName(raw.Planets, names[i]);
                if (p == null)
                {
                    continue;
                }
                int house = ((p.Sign - raw.Lagna.Sign + 12) % 12) + 1;
                result.PlanetPositions.Add(ToPlanetPosition(names[i], p, p.Sign + 1, house));
            }

            result.Houses = new List<HouseData>();
            for (int h = 1; h <= 12; h++)
            {
                int rashi = ((lagnaRashi - 1 + h - 1) % 12) + 1;
                result.Houses.Add(new HouseData
                {
                    HouseNumber = h,
                    Rashi = rashi,
                    RashiName = RashiNames[rashi],
                    Planets = new List<string>()
                });
            }

            foreach (PlanetPosition pp in result.PlanetPositions)
            {
                HouseData house = result.Houses.Find(x => x.HouseNumber == pp.House);
                if (house != null)
                {
                    house.Planets.Add(pp.Name);
                }
            }

            return result;
        }

        /// <summary>Copy longitudes into Core.Calculations AstroContext (Portal / yoga-bal path).</summary>
        public static void ApplyToAstroContext(Core.Calculations.AstroContext ctx, KundliResult r)
        {
            if (ctx == null || r == null)
            {
                return;
            }

            double[] longs =
            {
                0,
                r.Lagna, r.Sun, r.Moon, r.Mars, r.Mercury, r.Jupiter, r.Venus, r.Saturn, r.Rahu, r.Ketu, r.Midheaven
            };

            for (int i = 1; i <= 11 && i < ctx.dPlt.Length; i++)
            {
                ctx.dPlt[i] = longs[i];
                int rashi = ((int)Math.Floor(TimeScale.Norm360(longs[i]) / 30.0) % 12) + 1;
                if (i <= 10 && i < ctx.iRasi.Length)
                {
                    ctx.iRasi[i] = rashi;
                }
            }

            ctx.dAyanamsa = r.Ayanamsa;
            if (ctx.dPltS != null)
            {
                for (int i = 1; i <= 10 && i < ctx.dPltS.Length; i++)
                {
                    double lon = longs[i];
                    int sign = (int)Math.Floor(TimeScale.Norm360(lon) / 30.0);
                    double deg = TimeScale.Norm360(lon) - sign * 30.0;
                    ctx.dPltS[i] = sign + deg / 100.0;
                }
            }
        }

        private static double Lon(PcPlanet[] ordered, int index)
        {
            return ordered[index] != null ? ordered[index].Longitude : 0.0;
        }

        private static PcPlanet FindByName(List<PcPlanet> list, string name)
        {
            if (list == null)
            {
                return null;
            }
            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(list[i].Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return list[i];
                }
            }
            return null;
        }

        private static PlanetPosition ToPlanetPosition(string name, PcPlanet p, int rashi, int house)
        {
            bool vakri = p.Retrograde || string.Equals(name, "Rahu", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "Ketu", StringComparison.OrdinalIgnoreCase);
            return new PlanetPosition
            {
                Name = name,
                Rashi = rashi,
                TotalDegrees = p.Longitude,
                DegreesInRashi = p.DegreeInSign,
                House = house,
                DailyMotion = p.SpeedDegPerDay,
                IsRetrograde = vakri
            };
        }
    }
}
