using System;
using System.Collections.Generic;

namespace PanchangCore
{
    /// <summary>
    /// Full birth chart: planets, lagna, bhavas, 16 divisional charts, Vimshottari dasha, Ashtakavarga, Shadbala.
    /// <code>
    /// var k = KundliCalculator.Create(@"...\de440s.bsp");
    /// KundliResult r = k.Calculate(new DateTime(1981,2,8,7,47,0), 30.3398, 76.3869, 5.5);
    /// </code>
    /// </summary>
    public sealed class KundliCalculator
    {
        public static readonly string[] PlanetNames = { "Sun", "Moon", "Mars", "Mercury", "Jupiter", "Venus", "Saturn", "Rahu", "Ketu" };
        private static readonly Body[] Bodies = { Body.Sun, Body.Moon, Body.Mars, Body.Mercury, Body.Jupiter, Body.Venus, Body.Saturn };

        private readonly Ephemeris _eph;
        private readonly PanchangCalculator _panchang;

        public KundliCalculator(Ephemeris eph) { _eph = eph; _panchang = new PanchangCalculator(eph); }
        public static KundliCalculator Create(string spkPath) { return new KundliCalculator(Ephemeris.Open(spkPath)); }

        public KundliResult Calculate(DateTime birthLocal, double latitude, double longitude, double utcOffsetHours, KundliOptions options = null)
        {
            if (options == null) options = new KundliOptions();
            double jdLocal = TimeScale.ToJd(birthLocal);
            double jdUt = jdLocal - utcOffsetHours / 24.0;
            bool apparent = options.Positions == PositionMode.Apparent;

            ChartAngles ang = HouseMath.Angles(jdUt, latitude, longitude);
            double ayan = ang.AyanamsaTrue;
            double lagnaLon = TimeScale.Norm360(ang.AscTropical - ayan);
            double mcLon = TimeScale.Norm360(ang.McTropical - ayan);

            // ---- planets
            double[] lon = new double[9], spd = new double[9];
            for (int i = 0; i < 7; i++)
            {
                lon[i] = _eph.SiderealLongitude(Bodies[i], jdUt, apparent);
                spd[i] = _eph.SpeedDegPerDay(Bodies[i], jdUt, apparent);
            }
            double rahu = options.Nodes == NodeMode.True ? _eph.TrueRahu(jdUt) : Ephemeris.MeanRahu(jdUt);
            lon[7] = rahu; lon[8] = TimeScale.Norm360(rahu + 180.0);
            spd[7] = spd[8] = -0.0529539;

            var res = new KundliResult();
            res.BirthLocal = birthLocal; res.Latitude = latitude; res.Longitude = longitude; res.UtcOffsetHours = utcOffsetHours;
            res.Ayanamsa = ayan; res.Options = options; res.MidheavenSidereal = mcLon;

            res.Lagna = MakePlanet(-1, "Lagna", lagnaLon, 0, false);
            res.Planets = new List<KundliPlanet>();
            int lagnaSign = res.Lagna.Sign;
            for (int i = 0; i < 9; i++)
            {
                bool retro = i >= 7 || spd[i] < 0;
                var p = MakePlanet(i, PlanetNames[i], lon[i], spd[i], retro);
                if (i >= 2 && i <= 6)
                {
                    double[] lim;
                    if (PlanetCalculator.AstaLimits.TryGetValue(Bodies[i], out lim))
                        p.Asta = Math.Abs(TimeScale.Wrap180(lon[i] - lon[0])) < lim[retro ? 1 : 0];
                }
                p.RasiHouse = ((p.Sign - lagnaSign + 12) % 12) + 1;
                p.Dignity = (i < 7) ? Dignity.Describe(i, lon[i], lon) : "-";
                res.Planets.Add(p);
            }
            res.Lagna.RasiHouse = 1;

            // ---- houses
            double[] plac = HouseMath.Placidus(ang), porph = HouseMath.Porphyry(ang);
            var cusps = new Dictionary<string, double[]>();
            cusps["Placidus"] = ToSidereal(plac, ayan);
            double[] sripatiMadhya = ToSidereal(porph, ayan);
            cusps["Sripati"] = SripatiStarts(sripatiMadhya);
            var eq = new double[12]; var ws = new double[12];
            for (int i = 0; i < 12; i++) { eq[i] = TimeScale.Norm360(lagnaLon + 30.0 * i); ws[i] = TimeScale.Norm360(lagnaSign * 30.0 + 30.0 * i); }
            cusps["Equal"] = eq; cusps["WholeSign"] = ws;
            res.Cusps = cusps;
            res.Houses = BuildHouses(options.Bhava, cusps, sripatiMadhya);
            foreach (var p in res.Planets) p.BhavaHouse = HouseOf(res.Houses, p.Longitude);
            res.Lagna.BhavaHouse = 1;

            // ---- divisional charts
            res.Charts = new List<DivisionalChart>();
            foreach (int f in Vargas.Shodasha)
            {
                var ch = new DivisionalChart { Factor = f, Name = Vargas.Name(f), PlanetSigns = new int[9], PlanetHouses = new int[9] };
                ch.LagnaSign = Vargas.Sign(f, lagnaLon);
                for (int i = 0; i < 9; i++)
                {
                    ch.PlanetSigns[i] = Vargas.Sign(f, lon[i]);
                    ch.PlanetHouses[i] = ((ch.PlanetSigns[i] - ch.LagnaSign + 12) % 12) + 1;
                }
                res.Charts.Add(ch);
            }
            res.Lagna.NavamsaSign = Vargas.Sign(9, lagnaLon);
            foreach (var p in res.Planets) p.NavamsaSign = Vargas.Sign(9, p.Longitude);

            // ---- dasha, ashtakavarga
            res.Dasha = Vimshottari.Build(lon[1], jdLocal, options.DashaYearDays);
            int[] signs8 = new int[8];
            int[] order = { 0, 1, 2, 3, 4, 5, 6 };
            for (int i = 0; i < 7; i++) signs8[i] = res.Planets[i].Sign;
            signs8[7] = lagnaSign;
            res.Ashtakavarga = Ashtakavarga.Compute(signs8);

            // ---- birth panchang (instant values) + sunrise/sunset of the birth day
            res.Panchang = BirthPanchangAt(birthLocal, lon, jdUt, latitude, longitude, utcOffsetHours);

            // ---- shadbala
            res.Shadbala = Shadbala.Compute(res, _eph, _panchang, jdUt, jdLocal, ang, options);
            return res;
        }

        // -------------------------------------------------------------- helpers
        private static KundliPlanet MakePlanet(int idx, string name, double lon, double speed, bool retro)
        {
            double w = 360.0 / 27.0;
            int n = (int)(lon / w);
            int sign = (int)(lon / 30.0);
            var p = new KundliPlanet
            {
                Index = idx, Name = name, Longitude = lon, Sign = sign, SignName = Names.Rashi[sign],
                DegreeInSign = lon - sign * 30.0, NakshatraNo = n + 1, Nakshatra = Names.Nakshatra[n],
                Pada = (int)((lon - n * w) / (w / 4.0)) + 1, NakshatraLord = Names.NakshatraLord[n],
                SubLord = SubLord(lon), SpeedDegPerDay = speed, Retrograde = retro, Dignity = "-"
            };
            return p;
        }

        /// <summary>KP sub lord: Vimshottari proportional division of the nakshatra.</summary>
        public static string SubLord(double lon)
        {
            double w = 360.0 / 27.0;
            int n = (int)(lon / w);
            double frac = (lon - n * w) / w;
            int start = n % 9;
            double acc = 0;
            for (int i = 0; i < 9; i++)
            {
                int li = (start + i) % 9;
                acc += Vimshottari.Years[li] / 120.0;
                if (frac < acc + 1e-12) return Vimshottari.Order[li];
            }
            return Vimshottari.Order[(start + 8) % 9];
        }

        private static double[] ToSidereal(double[] c1to12, double ayan)
        {
            var r = new double[12];
            for (int i = 0; i < 12; i++) r[i] = TimeScale.Norm360(c1to12[i + 1] - ayan);
            return r;
        }

        /// <summary>Sripati: Porphyry cusps are bhava madhya (centres); a bhava begins midway between two madhyas.</summary>
        private static double[] SripatiStarts(double[] madhya)
        {
            var s = new double[12];
            for (int i = 0; i < 12; i++)
            {
                double prev = madhya[(i + 11) % 12], cur = madhya[i];
                s[i] = TimeScale.Norm360(prev + TimeScale.Norm360(cur - prev) / 2.0);
            }
            return s;
        }

        private static List<KundliHouse> BuildHouses(BhavaSystem sys, Dictionary<string, double[]> cusps, double[] sripatiMadhya)
        {
            double[] st = cusps[sys.ToString()];
            var list = new List<KundliHouse>();
            for (int i = 0; i < 12; i++)
            {
                double start = st[i], end = st[(i + 1) % 12];
                double mid = sys == BhavaSystem.Sripati ? sripatiMadhya[i] : TimeScale.Norm360(start + TimeScale.Norm360(end - start) / 2.0);
                list.Add(new KundliHouse { Number = i + 1, Start = start, End = end, Madhya = mid, SignOfMadhya = (int)(mid / 30.0) });
            }
            return list;
        }

        private static int HouseOf(List<KundliHouse> houses, double lon)
        {
            foreach (var h in houses)
            {
                double span = TimeScale.Norm360(h.End - h.Start);
                if (TimeScale.Norm360(lon - h.Start) < span) return h.Number;
            }
            return 1;
        }

        private BirthPanchang BirthPanchangAt(DateTime birth, double[] lon, double jdUt, double lat, double lon0, double off)
        {
            double elong = TimeScale.Norm360(lon[1] - lon[0]);
            int t = (int)(elong / 12.0);
            int k = (int)(elong / 6.0) + 1;
            int y = (int)(TimeScale.Norm360(lon[0] + lon[1]) / (360.0 / 27.0));
            var bp = new BirthPanchang();
            bp.Vara = birth.DayOfWeek.ToString();
            bp.Tithi = Names.TithiName(t + 1); bp.Paksha = t < 15 ? "Shukla" : "Krishna";
            bp.Karana = Names.KaranaName(k); bp.Yoga = Names.Yoga[y];
            bp.Nakshatra = Names.Nakshatra[(int)(lon[1] / (360.0 / 27.0))];
            // civil weekday at birth: before sunrise belongs to the previous Vara
            try
            {
                var pr = _panchang.Calculate(birth.Date, lat, lon0, off);
                bp.Sunrise = pr.Sunrise; bp.Sunset = pr.Sunset;
                if (birth < pr.Sunrise) bp.Vara = birth.AddDays(-1).DayOfWeek.ToString();
            }
            catch (InvalidOperationException) { }
            return bp;
        }
    }

    internal static class Dignity
    {
        // 0 Sun,1 Moon,2 Mars,3 Mercury,4 Jupiter,5 Venus,6 Saturn
        public static readonly int[] SignLord = { 2, 5, 3, 1, 0, 3, 5, 2, 4, 6, 6, 4 };
        public static readonly int[] ExaltSign = { 0, 1, 9, 5, 3, 11, 6 };
        public static readonly double[] ExaltDeg = { 10, 3, 28, 15, 5, 27, 20 };
        public static readonly int[] MoolaSign = { 4, 1, 0, 5, 8, 6, 10 };
        public static readonly double[] MoolaFrom = { 0, 3, 0, 15, 0, 0, 0 };
        public static readonly double[] MoolaTo = { 20, 30, 12, 20, 10, 15, 20 };

        // Natural relation of row planet to column planet: 1 friend, 0 neutral, -1 enemy. Order: Sun Moon Mars Mercury Jupiter Venus Saturn
        public static readonly int[][] Natural =
        {
            new[]{ 0, 1, 1, 0, 1,-1,-1 },
            new[]{ 1, 0, 0, 1, 0, 0, 0 },
            new[]{ 1, 1, 0,-1, 1, 0, 0 },
            new[]{ 1,-1, 0, 0, 0, 1, 0 },
            new[]{ 1, 1, 1,-1, 0,-1, 0 },
            new[]{-1,-1, 0, 1, 0, 0, 1 },
            new[]{-1,-1,-1, 1, 0, 1, 0 }
        };

        /// <summary>Compound (panchadha) relation of planet p towards planet q: 5 adhimitra, 4 mitra, 3 sama, 2 shatru, 1 adhishatru.</summary>
        public static int Compound(int p, int q, int signP, int signQ)
        {
            int dist = ((signQ - signP + 12) % 12) + 1;
            bool tempFriend = dist == 2 || dist == 3 || dist == 4 || dist == 10 || dist == 11 || dist == 12;
            int nat = Natural[p][q];
            if (nat == 1) return tempFriend ? 5 : 3;
            if (nat == 0) return tempFriend ? 4 : 2;
            return tempFriend ? 3 : 1;
        }

        public static string Describe(int planet, double lon, double[] allLon)
        {
            int sign = (int)(lon / 30.0);
            double deg = lon - sign * 30.0;
            if (sign == ExaltSign[planet]) return "Exalted";
            if (sign == (ExaltSign[planet] + 6) % 12) return "Debilitated";
            if (sign == MoolaSign[planet] && deg >= MoolaFrom[planet] && deg < MoolaTo[planet]) return "Moolatrikona";
            int lord = SignLord[sign];
            if (lord == planet) return "Own";
            int lordSign = (int)(allLon[lord] / 30.0);
            switch (Compound(planet, lord, sign, lordSign))
            {
                case 5: return "Adhimitra"; case 4: return "Friend"; case 3: return "Neutral"; case 2: return "Enemy"; default: return "Adhishatru";
            }
        }
    }
}
