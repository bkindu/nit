using System;
using System.Collections.Generic;

namespace VedicPanchang
{
    public static class Names
    {
        public static readonly string[] Vara = { "Ravivara", "Somavara", "Mangalavara", "Budhavara", "Guruvara", "Shukravara", "Shanivara" };
        public static readonly string[] Tithi = { "Pratipada","Dwitiya","Tritiya","Chaturthi","Panchami","Shashthi","Saptami","Ashtami","Navami","Dashami","Ekadashi","Dwadashi","Trayodashi","Chaturdashi","Purnima" };
        public static readonly string[] Nakshatra = {
            "Ashwini","Bharani","Krittika","Rohini","Mrigashira","Ardra","Punarvasu","Pushya","Ashlesha","Magha","Purva Phalguni","Uttara Phalguni",
            "Hasta","Chitra","Swati","Vishakha","Anuradha","Jyeshtha","Mula","Purva Ashadha","Uttara Ashadha","Shravana","Dhanishta","Shatabhisha",
            "Purva Bhadrapada","Uttara Bhadrapada","Revati" };
        public static readonly string[] NakshatraLord = { "Ketu","Venus","Sun","Moon","Mars","Rahu","Jupiter","Saturn","Mercury" };
        public static readonly string[] Yoga = { "Vishkambha","Priti","Ayushman","Saubhagya","Shobhana","Atiganda","Sukarma","Dhriti","Shula","Ganda","Vriddhi","Dhruva","Vyaghata","Harshana","Vajra","Siddhi","Vyatipata","Variyana","Parigha","Shiva","Siddha","Sadhya","Shubha","Shukla","Brahma","Indra","Vaidhriti" };
        public static readonly string[] KaranaRepeating = { "Bava","Balava","Kaulava","Taitila","Gara","Vanija","Vishti" };
        public static readonly string[] Rashi = { "Mesha","Vrishabha","Mithuna","Karka","Simha","Kanya","Tula","Vrishchika","Dhanu","Makara","Kumbha","Meena" };
        public static readonly string[] RashiEn = { "Aries","Taurus","Gemini","Cancer","Leo","Virgo","Libra","Scorpio","Sagittarius","Capricorn","Aquarius","Pisces" };
        public static readonly string[] LunarMonth = { "Chaitra","Vaishakha","Jyeshtha","Ashadha","Shravana","Bhadrapada","Ashvina","Kartika","Margashirsha","Pausha","Magha","Phalguna" };
        public static readonly string[] Ritu = { "Vasanta","Grishma","Varsha","Sharad","Hemanta","Shishira" };
        public static readonly string[] Samvatsara = {
            "Prabhava","Vibhava","Shukla","Pramoda","Prajapati","Angira","Shrimukha","Bhava","Yuva","Dhata","Ishvara","Bahudhanya","Pramathi","Vikrama","Vrisha",
            "Chitrabhanu","Subhanu","Tarana","Parthiva","Vyaya","Sarvajit","Sarvadhari","Virodhi","Vikriti","Khara","Nandana","Vijaya","Jaya","Manmatha","Durmukhi",
            "Hevilambi","Vilambi","Vikari","Sharvari","Plava","Shubhakrit","Shobhana","Krodhi","Vishvavasu","Parabhava","Plavanga","Kilaka","Saumya","Sadharana","Virodhikrit",
            "Paridhavi","Pramadicha","Ananda","Rakshasa","Nala","Pingala","Kalayukti","Siddharthi","Raudra","Durmati","Dundubhi","Rudhirodgari","Raktakshi","Krodhana","Akshaya" };
        public static string Karana(int k0) // k0 = 0..59
        {
            if (k0 == 0) return "Kimstughna";
            if (k0 >= 57) return k0 == 57 ? "Shakuni" : (k0 == 58 ? "Chatushpada" : "Naga");
            return KaranaRepeating[(k0 - 1) % 7];
        }
    }

    public class SankrantiEvent { public int SignIndex; public string SignName; public DateTime Time; public double Jd; }
    public class IngressEvent { public Body Body; public int SignIndex; public string SignName; public bool Retrograde; public DateTime Time; }
    /// <summary>Kind: Vakri (turns retrograde), Margi (turns direct), Asta (combust/sets), Uday (rises from combustion).</summary>
    public class PlanetEvent { public Body Body; public string Kind; public DateTime Time; public double SiderealLongitude; public string Rashi; }

    public class LunarMonthInfo
    {
        public int AmantaIndex; public string AmantaName; public bool IsAdhika;
        public int PurnimantaIndex; public string PurnimantaName;
        public bool Krishna;
        public DateTime NewMoonStart, NewMoonEnd;   // local times
    }

    public class SamvatInfo
    {
        public int Vikram, Shaka, Kali, Gujarati;
        public int SamvatsaraNumber;     // 1..60
        public string SamvatsaraName;    // Brihaspati (60-year) cycle
    }

    public class PositionInfo
    {
        public double SiderealLongitude;
        public int RashiIndex; public string Rashi, RashiEnglish;
        public double DegreesInRashi;
        public int NakshatraNumber; public string Nakshatra, NakshatraLord; public int Pada;
        public double DegreesInNakshatra;
    }

    public static class VedicCalendar
    {
        const double MoonRate = 12.19;

        static DateTime Local(double jd, double tz) { return AstroTime.FromJulianDay(jd + tz / 24.0); }
        internal static double ToJd(DateTime local, double tz) { return AstroTime.ToJulianDay(local) - tz / 24.0; }

        // ------------------------------------------------------- Rashi / Nakshatra
        /// <summary>Rashi: floor(lon/30). Nakshatra: floor(lon/13.3333); pada: floor((lon mod 13.3333)/3.3333)+1.</summary>
        public static PositionInfo Describe(double siderealLon)
        {
            siderealLon = AstroMath.Norm360(siderealLon);
            double nk = 360.0 / 27.0;
            int ri = (int)Math.Floor(siderealLon / 30.0), ni = (int)Math.Floor(siderealLon / nk);
            if (ni > 26) ni = 26; if (ri > 11) ri = 11;
            double inNak = siderealLon - ni * nk;
            return new PositionInfo
            {
                SiderealLongitude = siderealLon, RashiIndex = ri, Rashi = Names.Rashi[ri], RashiEnglish = Names.RashiEn[ri],
                DegreesInRashi = siderealLon - ri * 30.0,
                NakshatraNumber = ni + 1, Nakshatra = Names.Nakshatra[ni], NakshatraLord = Names.NakshatraLord[ni % 9],
                Pada = Math.Min(4, (int)Math.Floor(inNak / (nk / 4.0)) + 1), DegreesInNakshatra = inNak
            };
        }

        /// <summary>Rashi + Nakshatra of any body at a UT Julian day.</summary>
        public static PositionInfo BodyPosition(Body body, double jdUt) { return Describe(Ephemeris.SiderealLongitude(jdUt, body)); }

        // ------------------------------------------------------- Sankranti / ingress
        static double ScanStep(Body b)
        {
            switch (b) { case Body.Moon: return 0.25; case Body.Mercury: case Body.Venus: case Body.Sun: return 0.5; default: return 1.0; }
        }

        /// <summary>All times body's sidereal longitude crosses target (either direction) in [jdFrom, jdTo].</summary>
        static List<double[]> Crossings(Body b, double target, double jdFrom, double jdTo)
        {
            var res = new List<double[]>();
            Func<double, double> g = jd => AstroMath.Norm180(Ephemeris.SiderealLongitude(jd, b) - target);
            double step = ScanStep(b), a = jdFrom, ga = g(a);
            while (a < jdTo)
            {
                double c = Math.Min(a + step, jdTo + step), gc = g(c);
                if (Math.Abs(ga) < 90 && Math.Abs(gc) < 90 && ((ga < 0) != (gc < 0)))
                    res.Add(new[] { Solver.Bisect(g, a, c), gc > ga ? 1.0 : -1.0 });
                a = c; ga = gc;
            }
            return res;
        }

        /// <summary>Surya sankrantis (Sun entering each nirayana rashi, Lahiri) between two local dates.</summary>
        public static List<SankrantiEvent> Sankrantis(DateTime fromLocal, DateTime toLocal, double tz)
        {
            double j0 = ToJd(fromLocal, tz), j1 = ToJd(toLocal, tz);
            var list = new List<SankrantiEvent>();
            for (int s = 0; s < 12; s++)
                foreach (var c in Crossings(Body.Sun, s * 30.0, j0, j1))
                    list.Add(new SankrantiEvent { SignIndex = s, SignName = Names.Rashi[s], Jd = c[0], Time = Local(c[0], tz) });
            list.Sort((x, y) => x.Jd.CompareTo(y.Jd));
            return list;
        }

        /// <summary>Rashi changes (gochar ingress) of any body between two local dates. Includes retrograde re-entries.</summary>
        public static List<IngressEvent> Ingresses(Body body, DateTime fromLocal, DateTime toLocal, double tz)
        {
            double j0 = ToJd(fromLocal, tz), j1 = ToJd(toLocal, tz);
            var tmp = new List<double[]>();
            for (int s = 0; s < 12; s++)
                foreach (var c in Crossings(body, s * 30.0, j0, j1)) tmp.Add(new[] { c[0], s, c[1] });
            tmp.Sort((x, y) => x[0].CompareTo(y[0]));
            var list = new List<IngressEvent>();
            foreach (var t in tmp)
            {
                int s = (int)t[1];
                int entered = t[2] > 0 ? s : (s + 11) % 12;      // moving backwards enters the previous sign
                list.Add(new IngressEvent { Body = body, SignIndex = entered, SignName = Names.Rashi[entered], Retrograde = t[2] < 0, Time = Local(t[0], tz) });
            }
            return list;
        }

        // ------------------------------------------------------- Vakri / Margi
        static double Speed(Body b, double jd)
        {
            const double h = 0.05;
            return AstroMath.Norm180(Ephemeris.TropicalLongitude(jd + h, b) - Ephemeris.TropicalLongitude(jd - h, b)) / (2 * h);
        }

        public static bool IsRetrograde(Body b, double jdUt) { return Speed(b, jdUt) < 0; }

        /// <summary>Vakri (retrograde start) and Margi (direct) station times for Mercury..Saturn.</summary>
        public static List<PlanetEvent> Stations(Body body, DateTime fromLocal, DateTime toLocal, double tz)
        {
            if (body < Body.Mercury) throw new ArgumentException("Only Mercury..Saturn can be retrograde.");
            double j0 = ToJd(fromLocal, tz), j1 = ToJd(toLocal, tz);
            var list = new List<PlanetEvent>();
            Func<double, double> g = jd => Speed(body, jd);
            double a = j0, ga = g(a);
            while (a < j1)
            {
                double c = a + 1.0, gc = g(c);
                if ((ga < 0) != (gc < 0))
                {
                    double t = Solver.Bisect(g, a, c);
                    var p = Describe(Ephemeris.SiderealLongitude(t, body));
                    list.Add(new PlanetEvent { Body = body, Kind = gc < 0 ? "Vakri" : "Margi", Time = Local(t, tz), SiderealLongitude = p.SiderealLongitude, Rashi = p.Rashi });
                }
                a = c; ga = gc;
            }
            return list;
        }

        // ------------------------------------------------------- Uday / Asta (combustion)
        /// <summary>Classical combustion orb (degrees from Sun).</summary>
        public static double CombustionOrb(Body b, bool retrograde)
        {
            switch (b)
            {
                case Body.Moon: return 12;
                case Body.Mars: return 17;
                case Body.Mercury: return retrograde ? 12 : 14;
                case Body.Jupiter: return 11;
                case Body.Venus: return retrograde ? 8 : 10;
                case Body.Saturn: return 15;
                default: throw new ArgumentException("No combustion orb for " + b);
            }
        }

        /// <summary>Asta (enters combustion) and Uday (leaves combustion) times.</summary>
        public static List<PlanetEvent> UdayAsta(Body body, DateTime fromLocal, DateTime toLocal, double tz)
        {
            double j0 = ToJd(fromLocal, tz), j1 = ToJd(toLocal, tz);
            var list = new List<PlanetEvent>();
            bool moonOrSun = body == Body.Moon;
            Func<double, double> g = jd =>
            {
                double e = Math.Abs(AstroMath.Norm180(Ephemeris.TropicalLongitude(jd, body) - Ephemeris.SunLongitude(jd)));
                bool retro = !moonOrSun && IsRetrograde(body, jd);
                return e - CombustionOrb(body, retro);
            };
            double step = ScanStep(body), a = j0, ga = g(a);
            while (a < j1)
            {
                double c = a + step, gc = g(c);
                if ((ga < 0) != (gc < 0))
                {
                    double t = Solver.Bisect(g, a, c);
                    var p = Describe(Ephemeris.SiderealLongitude(t, body));
                    list.Add(new PlanetEvent { Body = body, Kind = gc < 0 ? "Asta" : "Uday", Time = Local(t, tz), SiderealLongitude = p.SiderealLongitude, Rashi = p.Rashi });
                }
                a = c; ga = gc;
            }
            return list;
        }

        // ------------------------------------------------------- Lunar month
        /// <summary>
        /// Amanta month = (nirayana Sun rashi at the new moon that starts the month) + 1, Chaitra = 0.
        /// If the Sun is in the same rashi at both bounding new moons there is no sankranti: Adhika month.
        /// Purnimanta: Krishna paksha belongs to the next month name.
        /// </summary>
        public static LunarMonthInfo GetLunarMonth(double jdUt, double tz)
        {
            Func<double, double> el = Ephemeris.Elongation;
            double a = el(jdUt);
            double ns = Solver.Backward(el, 0, jdUt, MoonRate), ne = Solver.Forward(el, 360, jdUt, MoonRate);
            int s0 = (int)Math.Floor(Ephemeris.SunSidereal(ns) / 30.0), s1 = (int)Math.Floor(Ephemeris.SunSidereal(ne) / 30.0);
            int idx = (s0 + 1) % 12;
            bool krishna = a >= 180.0;
            int p = krishna ? (idx + 1) % 12 : idx;
            return new LunarMonthInfo
            {
                AmantaIndex = idx, AmantaName = Names.LunarMonth[idx], IsAdhika = s0 == s1,
                PurnimantaIndex = p, PurnimantaName = Names.LunarMonth[p], Krishna = krishna,
                NewMoonStart = Local(ns, tz), NewMoonEnd = Local(ne, tz)
            };
        }

        // ------------------------------------------------------- Samvat / Samvatsara
        /// <summary>Chaitra-based Vikram/Shaka/Kali years and the 60-year Brihaspati samvatsara for a local date.</summary>
        public static SamvatInfo GetSamvat(DateTime localDate, LunarMonthInfo m)
        {
            int b = localDate.Year;
            if (localDate.Month <= 2 || (localDate.Month <= 4 && m.AmantaIndex >= 10)) b--;
            int shaka = b - 78;
            int n = ((shaka + 11) % 60 + 60) % 60;
            bool beforeGujNewYear = m.AmantaIndex < 7 || (m.AmantaIndex == 7 && m.Krishna);
            return new SamvatInfo
            {
                Shaka = shaka, Vikram = b + 57, Kali = b + 3101, Gujarati = b + 57 - (beforeGujNewYear ? 1 : 0),
                SamvatsaraNumber = n + 1, SamvatsaraName = Names.Samvatsara[n]
            };
        }

        // ------------------------------------------------------- Ritu / Ayana
        /// <summary>Drik/sayana ritu: tropical Sun 330-30 Vasanta, 30-90 Grishma, ... 270-330 Shishira.</summary>
        public static string RituSayana(double jdUt)
        {
            double t = Ephemeris.SunLongitude(jdUt);
            return Names.Ritu[(int)Math.Floor(AstroMath.Norm360(t + 30.0) / 60.0) % 6];
        }
        /// <summary>Nirayana ritu from the sidereal Sun rashi (Meena+Mesha Vasanta, ... Makara+Kumbha Shishira).</summary>
        public static string RituNirayana(double jdUt)
        {
            int r = (int)Math.Floor(Ephemeris.SunSidereal(jdUt) / 30.0);
            return Names.Ritu[((r + 1) % 12) / 2];
        }
        /// <summary>Vedic ritu from the amanta lunar month (Chaitra-Vaishakha Vasanta ...).</summary>
        public static string RituLunar(int amantaIndex) { return Names.Ritu[amantaIndex / 2]; }

        /// <summary>Uttarayana when tropical Sun is in 270..90 (solstice to solstice).</summary>
        public static string AyanaSayana(double jdUt)
        {
            double t = Ephemeris.SunLongitude(jdUt);
            return (t >= 90.0 && t < 270.0) ? "Dakshinayana" : "Uttarayana";
        }
        /// <summary>Nirayana ayana: Uttarayana from Makara sankranti to Karka sankranti.</summary>
        public static string AyanaNirayana(double jdUt)
        {
            double s = Ephemeris.SunSidereal(jdUt);
            return (s >= 90.0 && s < 270.0) ? "Dakshinayana" : "Uttarayana";
        }

        /// <summary>Solstices and equinoxes (tropical Sun at 0/90/180/270) in a Gregorian year.</summary>
        public static List<KeyValuePair<string, DateTime>> SolarTurningPoints(int year, double tz)
        {
            var res = new List<KeyValuePair<string, DateTime>>();
            string[] n = { "Vernal equinox (Vasanta Sampat)", "Summer solstice (Dakshinayana start)", "Autumnal equinox (Sharad Sampat)", "Winter solstice (Uttarayana start)" };
            double j0 = ToJd(new DateTime(year, 1, 1), tz), j1 = ToJd(new DateTime(year + 1, 1, 1), tz);
            for (int k = 0; k < 4; k++)
            {
                double target = k * 90.0;
                Func<double, double> g = jd => AstroMath.Norm180(Ephemeris.SunLongitude(jd) - target);
                double a = j0, ga = g(a);
                while (a < j1)
                {
                    double c = a + 1.0, gc = g(c);
                    if (Math.Abs(ga) < 90 && Math.Abs(gc) < 90 && (ga < 0) != (gc < 0))
                        res.Add(new KeyValuePair<string, DateTime>(n[k], Local(Solver.Bisect(g, a, c), tz)));
                    a = c; ga = gc;
                }
            }
            res.Sort((x, y) => x.Value.CompareTo(y.Value));
            return res;
        }
    }
}
