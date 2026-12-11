using System;
using System.Collections.Generic;

namespace PanchangCore
{
    /// <summary>
    /// Shadbala (six-fold strength) in virupas, following Brihat Parashara Hora Shastra / B.V. Raman.
    /// Planet order: Sun, Moon, Mars, Mercury, Jupiter, Venus, Saturn.
    /// Cheshta bala is computed from mean and true longitudes with modern mean-element formulas.
    /// Yuddha bala (planetary war) is not applied (0).
    /// </summary>
    internal static class Shadbala
    {
        private static readonly double[] DebilDeg = { 190, 213, 118, 345, 275, 177, 20 };
        private static readonly double[] Naisargika = { 60.0, 51.43, 17.14, 25.71, 34.29, 42.86, 8.57 };
        private static readonly double[] Required = { 5.0, 6.0, 5.0, 7.0, 6.5, 5.5, 5.0 };
        private static readonly int[] WeekdayLord = { 0, 1, 2, 3, 4, 5, 6 }; // Sunday..Saturday -> Sun, Moon, Mars, Mercury, Jupiter, Venus, Saturn
        private static readonly int[] HoraSequence = { 0, 5, 3, 1, 6, 4, 2 }; // Sun, Venus, Mercury, Moon, Saturn, Jupiter, Mars
        private const double R = Math.PI / 180.0;

        public static List<PlanetStrength> Compute(KundliResult r, Ephemeris eph, PanchangCalculator pc, double jdUt, double jdLocal, ChartAngles ang, KundliOptions opt)
        {
            var res = new List<PlanetStrength>();
            double[] lon = new double[9]; int[] sign = new int[9]; int[] house = new int[9];
            for (int i = 0; i < 9; i++) { lon[i] = r.Planets[i].Longitude; sign[i] = r.Planets[i].Sign; house[i] = r.Planets[i].RasiHouse; }
            double lagna = r.Lagna.Longitude, mc = r.MidheavenSidereal;
            int[] d2 = Chart(r, 2), d3 = Chart(r, 3), d7 = Chart(r, 7), d9 = Chart(r, 9), d12 = Chart(r, 12), d30 = Chart(r, 30);

            // ---- time dependent inputs
            double jdTt = ang.JdTt;
            double tc = (jdTt - TimeScale.J2000) / 36525.0;
            double epsa; Mat3 pm = Ephemeris.PrecessionMatrix(tc, out epsa);
            Body[] bodies = { Body.Sun, Body.Moon, Body.Mars, Body.Mercury, Body.Jupiter, Body.Venus, Body.Saturn };
            double[] dec = new double[7];
            double sunRa = 0;
            for (int i = 0; i < 7; i++)
            {
                Vec3 q = pm * eph.Apparent(bodies[i], jdTt);
                dec[i] = Math.Asin(q.Z / q.Norm) / R;
                if (i == 0) sunRa = TimeScale.Norm360(Math.Atan2(q.Y, q.X) / R);
            }
            double hourAngle = TimeScale.Wrap180(ang.Ramc - sunRa);          // Sun's hour angle: 0 at local apparent noon

            double elong = TimeScale.Norm360(lon[1] - lon[0]);
            double dPaksha = elong > 180 ? 360 - elong : elong;
            bool waxing = elong < 180;

            // sunrise based vara / hora / tribhaga
            DateTime birth = r.BirthLocal;
            PanchangResult pr = pc.Calculate(birth.Date, r.Latitude, r.Longitude, r.UtcOffsetHours);
            DateTime varaDay = birth.Date; DateTime riseT = pr.Sunrise, setT = pr.Sunset, nextRise = pr.NextSunrise, prevSet = pr.Sunset.AddDays(-1);
            if (birth < pr.Sunrise)
            {
                PanchangResult prev = pc.Calculate(birth.Date.AddDays(-1), r.Latitude, r.Longitude, r.UtcOffsetHours);
                varaDay = birth.Date.AddDays(-1); riseT = prev.Sunrise; setT = prev.Sunset; nextRise = prev.NextSunrise; prevSet = prev.Sunset;
            }
            int varaLord = WeekdayLord[(int)varaDay.DayOfWeek];
            double hoursSinceRise = (birth - riseT).TotalHours;
            int horaIdx = (int)Math.Floor(hoursSinceRise);
            int horaLord = HoraSequence[(((horaIdx % 7) + 7 + Array.IndexOf(HoraSequence, varaLord)) % 7)];
            int tribhagaLord;
            if (birth < setT)
            {
                double part = (birth - riseT).TotalSeconds / (setT - riseT).TotalSeconds;
                tribhagaLord = part < 1.0 / 3 ? 3 : (part < 2.0 / 3 ? 0 : 6);        // Mercury, Sun, Saturn
            }
            else
            {
                DateTime ns = nextRise;
                double part = (birth - setT).TotalSeconds / (ns - setT).TotalSeconds;
                tribhagaLord = part < 1.0 / 3 ? 1 : (part < 2.0 / 3 ? 5 : 2);        // Moon, Venus, Mars
            }
            int abdaLord, masaLord;
            YearMonthLords(eph, pc, r, jdUt, out abdaLord, out masaLord);

            // ---- benefic / malefic classification
            bool[] benefic = new bool[7];
            benefic[4] = true; benefic[5] = true; benefic[1] = waxing;
            if (opt.MercuryByCompany)
            {
                int mal = 0, ben = 0;
                for (int j = 0; j < 9; j++)
                {
                    if (j == 3 || sign[j] != sign[3]) continue;
                    if (j == 0 || j == 2 || j == 6 || j == 7 || j == 8 || (j == 1 && !waxing)) mal++; else ben++;
                }
                benefic[3] = !(mal > 0 && ben == 0);
            }
            else { benefic[3] = true; benefic[1] = true; }

            // ---- mean longitudes (tropical) for cheshta
            double ayanMean = Ephemeris.LahiriAyanamsa(jdTt);
            double meanSun = TimeScale.Norm360(280.4664567 + 36000.76983 * tc + 0.0003032 * tc * tc);
            double sunTrop = TimeScale.Norm360(lon[0] + ayanMean);
            double[] meanHelio = new double[7];
            meanHelio[3] = TimeScale.Norm360(252.250906 + 149474.0722491 * tc + 0.00030350 * tc * tc);
            meanHelio[5] = TimeScale.Norm360(181.979801 + 58519.2130302 * tc + 0.00031014 * tc * tc);
            meanHelio[2] = TimeScale.Norm360(355.433275 + 19141.6964746 * tc + 0.00031052 * tc * tc);
            meanHelio[4] = TimeScale.Norm360(34.351484 + 3036.3027889 * tc + 0.00022374 * tc * tc);
            meanHelio[6] = TimeScale.Norm360(50.077471 + 1223.5110141 * tc + 0.00051952 * tc * tc);

            for (int p = 0; p < 7; p++)
            {
                var s = new PlanetStrength { Planet = KundliCalculator.PlanetNames[p] };

                // Sthana
                double diff = Math.Abs(TimeScale.Wrap180(lon[p] - DebilDeg[p]));
                s.Uchcha = diff / 3.0;
                s.Saptavargaja = Saptavargaja(p, lon, sign, d2, d3, d7, d9, d12, d30);
                bool evenFemale = (p == 1 || p == 5);
                bool oddRasi = sign[p] % 2 == 0, oddNav = d9[p] % 2 == 0;
                s.Ojhayugma = (evenFemale ? (!oddRasi ? 15 : 0) + (!oddNav ? 15 : 0) : (oddRasi ? 15 : 0) + (oddNav ? 15 : 0));
                int h = house[p];
                s.Kendradi = (h == 1 || h == 4 || h == 7 || h == 10) ? 60 : ((h == 2 || h == 5 || h == 8 || h == 11) ? 30 : 15);
                int dre = (int)((lon[p] - sign[p] * 30.0) / 10.0);
                bool dMatch = (p == 0 || p == 2 || p == 4) ? dre == 0 : (p == 3 || p == 6) ? dre == 1 : dre == 2;
                s.Drekkana = dMatch ? 15 : 0;
                s.Sthana = s.Uchcha + s.Saptavargaja + s.Ojhayugma + s.Kendradi + s.Drekkana;

                // Dig
                double strongPoint = (p == 3 || p == 4) ? lagna : (p == 0 || p == 2) ? mc : (p == 6) ? TimeScale.Norm360(lagna + 180) : TimeScale.Norm360(mc + 180);
                double weak = TimeScale.Norm360(strongPoint + 180);
                s.Dig = Math.Abs(TimeScale.Wrap180(lon[p] - weak)) / 3.0;

                // Kala
                double near = 60.0 * (1.0 - Math.Abs(hourAngle) / 180.0);                      // 60 at noon, 0 at midnight
                s.Natonnata = (p == 3) ? 60.0 : (p == 0 || p == 4 || p == 5) ? near : 60.0 - near;
                double pk = dPaksha / 3.0;
                s.Paksha = (p == 1) ? 2.0 * pk : (benefic[p] ? pk : 60.0 - pk);
                s.Tribhaga = (p == 4) ? 60.0 : (p == tribhagaLord ? 60.0 : 0.0);
                s.Abda = p == abdaLord ? 15.0 : 0.0;
                s.Masa = p == masaLord ? 30.0 : 0.0;
                s.Vara = p == varaLord ? 45.0 : 0.0;
                s.Hora = p == horaLord ? 60.0 : 0.0;
                double ob = 24.0;
                double ay;
                if (p == 1 || p == 6) ay = (ob - dec[p]) / (2 * ob) * 60.0;
                else if (p == 3) ay = (ob + Math.Abs(dec[p])) / (2 * ob) * 60.0;
                else ay = (ob + dec[p]) / (2 * ob) * 60.0;
                if (ay < 0) ay = 0; if (ay > 60) ay = 60;
                s.Ayana = (p == 0) ? ay * 2.0 : ay;
                s.Yuddha = 0;
                s.Kala = s.Natonnata + s.Paksha + s.Tribhaga + s.Abda + s.Masa + s.Vara + s.Hora + s.Ayana + s.Yuddha;

                // Cheshta
                if (p == 0) s.Cheshta = opt.SunMoonCheshtaFromAyanaPaksha ? ay : 0.0;
                else if (p == 1) s.Cheshta = opt.SunMoonCheshtaFromAyanaPaksha ? pk : 0.0;
                else
                {
                    // Cheshta kendra: Mars/Jupiter/Saturn = mean Sun - true heliocentric planet;
                    // Mercury/Venus = own mean heliocentric longitude - true Sun. Folded to 0..180, bala = kendra / 3.
                    double k;
                    if (p == 3 || p == 5) k = Math.Abs(TimeScale.Wrap180(meanHelio[p] - sunTrop));
                    else k = Math.Abs(TimeScale.Wrap180(meanSun - eph.HeliocentricLongitudeTropical(bodies[p], jdTt)));
                    s.Cheshta = k / 3.0;
                }

                s.Naisargika = Naisargika[p];

                // Drik
                double dk = 0;
                for (int a = 0; a < 7; a++)
                {
                    if (a == p) continue;
                    double d = TimeScale.Norm360(lon[p] - lon[a]);        // from aspector to aspected
                    double v = AspectValue(d, a);
                    dk += benefic[a] ? v : -v;
                }
                s.Drik = dk / 4.0;

                s.TotalVirupa = s.Sthana + s.Dig + s.Kala + s.Cheshta + s.Naisargika + s.Drik;
                s.TotalRupa = s.TotalVirupa / 60.0;
                s.RequiredRupa = Required[p];
                s.Ratio = s.TotalRupa / s.RequiredRupa;
                double uch = Math.Min(60.0, s.Uchcha), ch = Math.Min(60.0, s.Cheshta);
                s.IshtaPhala = Math.Sqrt(uch * ch);
                s.KashtaPhala = Math.Sqrt((60.0 - uch) * (60.0 - ch));
                res.Add(s);
            }
            ApplyYuddha(res, lon);
            return res;
        }

        // Planetary war: two of Mars, Mercury, Jupiter, Venus, Saturn within 1 degree. The planet with the smaller longitude wins.
        // Yuddha bala = difference of (Sthana+Dig+Natonnata+Paksha+Tribhaga+Hora) / difference of apparent disc diameters.
        private static readonly double[] DiscArcsec = { 0, 0, 9.4, 6.6, 190.4, 16.6, 158.0 };

        private static void ApplyYuddha(List<PlanetStrength> res, double[] lon)
        {
            int[] war = { 2, 3, 4, 5, 6 };
            for (int x = 0; x < war.Length; x++)
                for (int y = x + 1; y < war.Length; y++)
                {
                    int a = war[x], b = war[y];
                    if (Math.Abs(TimeScale.Wrap180(lon[a] - lon[b])) >= 1.0) continue;
                    int win = lon[a] < lon[b] ? a : b, lose = win == a ? b : a;
                    double sw = Sub(res[win]), sl = Sub(res[lose]);
                    double dia = Math.Abs(DiscArcsec[a] - DiscArcsec[b]);
                    if (dia < 1e-9) continue;
                    double y1 = Math.Abs(sw - sl) / dia;
                    Add(res[win], +y1); Add(res[lose], -y1);
                }
        }

        private static double Sub(PlanetStrength s) { return s.Sthana + s.Dig + s.Natonnata + s.Paksha + s.Tribhaga + s.Hora; }

        private static void Add(PlanetStrength s, double yb)
        {
            s.Yuddha += yb; s.Kala += yb; s.TotalVirupa += yb; s.TotalRupa = s.TotalVirupa / 60.0; s.Ratio = s.TotalRupa / s.RequiredRupa;
        }

        private static int[] Chart(KundliResult r, int factor)
        {
            foreach (var c in r.Charts) if (c.Factor == factor) return c.PlanetSigns;
            throw new InvalidOperationException("chart missing");
        }

        // dignity points in the seven vargas
        private static double Saptavargaja(int p, double[] lon, int[] rasiSign, int[] d2, int[] d3, int[] d7, int[] d9, int[] d12, int[] d30)
        {
            double total = 0;
            int[][] vargas = { rasiSign, d2, d3, d7, d9, d12, d30 };
            for (int v = 0; v < vargas.Length; v++)
            {
                int sg = vargas[v][p];
                int lord = Dignity.SignLord[sg];
                double pts;
                if (v == 0 && sg == Dignity.MoolaSign[p] && (lon[p] - sg * 30.0) >= Dignity.MoolaFrom[p] && (lon[p] - sg * 30.0) < Dignity.MoolaTo[p]) pts = 45.0;
                else if (lord == p) pts = 30.0;
                else
                {
                    // panchadha relation, temporary friendship taken from the rasi positions
                    int rel = Dignity.Compound(p, lord, rasiSign[p], rasiSign[lord]);
                    pts = rel == 5 ? 22.5 : rel == 4 ? 15.0 : rel == 3 ? 7.5 : rel == 2 ? 3.75 : 1.875;
                }
                total += pts;
            }
            return total;
        }

        // drishti value (virupas) of an aspect cast over d degrees (aspector to aspected), a = aspector planet index
        private static double AspectValue(double d, int a)
        {
            double v;
            if (d < 30) v = 0;
            else if (d < 60) v = (d - 30) / 2.0;
            else if (d < 90) { v = (d - 60) + 15; if (a == 6) v += 45; }
            else if (d < 120) { v = (120 - d) / 2.0 + 30; if (a == 2) v += 15; }
            else if (d < 150) { v = 150 - d; if (a == 4) v += 30; }
            else if (d < 180) v = 2 * (d - 150);
            else if (d < 300)
            {
                v = (300 - d) / 2.0;
                if (a == 2 && d >= 210 && d < 240) v += 15;
                if (a == 4 && d >= 240 && d < 270) v += 30;
                if (a == 6 && d >= 270 && d < 300) v += 45;
            }
            else v = 0;
            return v;
        }

        // Lord of the Hindu solar year (weekday of Mesha Sankranti) and of the solar month (weekday of the last sankranti)
        private static void YearMonthLords(Ephemeris eph, PanchangCalculator pc, KundliResult r, double jdUt, out int abda, out int masa)
        {
            double sunLon = eph.SiderealLongitude(Body.Sun, jdUt);
            double daysBackMonth = (sunLon % 30.0) / 0.9856;
            double daysBackYear = sunLon / 0.9856;
            double tMonth = CrossBack(eph, jdUt, jdUt - daysBackMonth, Math.Floor(sunLon / 30.0) * 30.0);
            double tYear = CrossBack(eph, jdUt, jdUt - daysBackYear, 0.0);
            masa = VaraLordAt(pc, r, tMonth);
            abda = VaraLordAt(pc, r, tYear);
        }

        private static double CrossBack(Ephemeris eph, double jdNow, double guess, double target)
        {
            double lo = guess - 3.0, hi = guess + 3.0;
            if (hi > jdNow) hi = jdNow;
            for (int i = 0; i < 50; i++)
            {
                double m = 0.5 * (lo + hi);
                if (TimeScale.Wrap180(eph.SiderealLongitude(Body.Sun, m) - target) < 0) lo = m; else hi = m;
            }
            return 0.5 * (lo + hi);
        }

        private static int VaraLordAt(PanchangCalculator pc, KundliResult r, double jdUt)
        {
            DateTime local = TimeScale.FromJd(jdUt + r.UtcOffsetHours / 24.0);
            PanchangResult p = pc.Calculate(local.Date, r.Latitude, r.Longitude, r.UtcOffsetHours);
            DateTime day = local < p.Sunrise ? local.Date.AddDays(-1) : local.Date;
            return WeekdayLord[(int)day.DayOfWeek];
        }
    }
}
