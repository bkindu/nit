using System;

namespace VedicEphem
{
    /// <summary>
    /// Vedic (sidereal) planetary calculation engine driven by the JPL DE421 kernel (de421.bsp).
    /// Call Initialize(path) once (e.g. Application_Start), then Calculate(...) from any thread.
    /// </summary>
    public static class VedicEngine
    {
        private static SpkKernel _kernel;
        private static readonly object Sync = new object();

        // NAIF ids
        private const int Earth = 399, Moon = 301, Sun = 10, Mercury = 199, Venus = 299, Mars = 499, JupiterBary = 5, SaturnBary = 6;

        public static bool IsInitialized { get { return _kernel != null; } }

        /// <summary>Loads de421.bsp (16 MB) into memory. Safe to call more than once.</summary>
        public static void Initialize(string bspPath)
        {
            if (string.IsNullOrEmpty(bspPath)) throw new ArgumentNullException("bspPath");
            lock (Sync)
            {
                if (_kernel == null) _kernel = new SpkKernel(bspPath);
            }
        }

        private static SpkKernel K
        {
            get
            {
                if (_kernel == null) throw new InvalidOperationException("VedicEngine.Initialize(\"...\\de421.bsp\") must be called first.");
                return _kernel;
            }
        }

        // ------------------------------------------------------------------ public helpers
        public static double JulianDayUT(int year, int month, int day, int hour, int minute, double second, double timeZoneHours)
        {
            double h = hour + minute / 60.0 + second / 3600.0 - timeZoneHours;
            return AstroMath.JulianDay(year, month, day, h);
        }

        public static double DeltaT(double jdUT)
        {
            return DeltaTModel.Seconds(AstroMath.DecimalYear(jdUT));
        }

        /// <summary>Mean ayanamsha in degrees for a Julian Day (UT).</summary>
        public static double GetAyanamsha(double jdUT, AyanamshaSystem system)
        {
            double jdTT = jdUT + DeltaT(jdUT) / 86400.0;
            return MeanAyanamsha(jdTT, system, 0.0, 0.0);
        }

        /// <summary>Mean ayanamsha for a user defined system: value customDeg at epoch customT0 (Julian Day TT).</summary>
        public static double GetAyanamsha(double jdUT, double customT0, double customDeg)
        {
            double jdTT = jdUT + DeltaT(jdUT) / 86400.0;
            return MeanAyanamsha(jdTT, AyanamshaSystem.Custom, customT0, customDeg);
        }

        // offset (degrees) of Lahiri1940 minus Jagannath Hora's value on 08-Feb-1981 02:17 UT (23-34-39.56)
        private const double JHoraLahiriOffset = 0.00082694444;

        // ------------------------------------------------------------------ ayanamsha
        private static void AyanamshaDef(AyanamshaSystem s, double cT0, double cA0, out double t0, out double a0)
        {
            switch (s)
            {
                case AyanamshaSystem.FaganBradley: t0 = 2433282.42346; a0 = 24.042044444; break;
                case AyanamshaSystem.Raman: t0 = 2415020.0; a0 = 360.0 - 338.98556; break;
                case AyanamshaSystem.Krishnamurti: t0 = 2415020.0; a0 = 360.0 - 337.636111; break;
                case AyanamshaSystem.Yukteshwar: t0 = 2415020.0; a0 = 360.0 - 338.917778; break;
                case AyanamshaSystem.Lahiri1940: t0 = 2415020.0; a0 = 22.0 + 26.0 / 60.0 + 45.0 / 3600.0; break;
                case AyanamshaSystem.LahiriJHora: t0 = 2415020.0; a0 = 22.0 + 26.0 / 60.0 + 45.0 / 3600.0 - JHoraLahiriOffset; break;
                case AyanamshaSystem.Custom: t0 = cT0; a0 = cA0; break;
                default: t0 = 2435553.5; a0 = 23.250182778 - 0.004658035; break; // Lahiri
            }
        }

        /// <summary>
        /// Mean ayanamsha: the sidereal zero point is fixed at tropical longitude a0 on the mean ecliptic of epoch t0,
        /// then carried (by IAU 2006 precession) to the mean ecliptic of the requested date.
        /// </summary>
        private static double MeanAyanamsha(double jdTT, AyanamshaSystem system, double cT0, double cA0)
        {
            double t0, a0;
            AyanamshaDef(system, cT0, cA0, out t0, out a0);
            double tc = (jdTT - AstroMath.J2000) / 36525.0;
            double tz = (t0 - AstroMath.J2000) / 36525.0;
            double[,] eNow = AstroMath.EclipticOfDate(tc);
            double[,] eZero = AstroMath.EclipticOfDate(tz);
            double a = a0 * AstroMath.Deg2Rad;
            double[] v0 = new double[] { Math.Cos(a), Math.Sin(a), 0.0 };
            double[] g = AstroMath.Mul(AstroMath.Transpose(eZero), v0);
            double[] v = AstroMath.Mul(eNow, g);
            return AstroMath.Norm360(Math.Atan2(v[1], v[0]) * AstroMath.Rad2Deg);
        }

        // ------------------------------------------------------------------ planets
        /// <summary>Apparent geocentric place (light-time + annual aberration) in mean ecliptic/equinox of date. lon/lat in degrees, dist in AU.</summary>
        private static void ApparentMean(SpkKernel k, int body, double et, double[,] ecl, bool apparent, out double lon, out double lat, out double distAu)
        {
            double[] pE = new double[3], vE = new double[3];
            k.State(Earth, et, true, pE, vE);

            double[] pB = new double[3], dummy = new double[3];
            double[] d = new double[3];
            double tau = 0.0;
            for (int it = 0; it < (apparent ? 4 : 1); it++)
            {
                k.State(body, et - tau, false, pB, dummy);
                d[0] = pB[0] - pE[0]; d[1] = pB[1] - pE[1]; d[2] = pB[2] - pE[2];
                tau = AstroMath.Norm(d) / AstroMath.CKmS;
            }
            double r = AstroMath.Norm(d);
            distAu = r / AstroMath.AuKm;

            // annual aberration (SOFA iauAb formulation)
            double[] u = new double[] { d[0] / r, d[1] / r, d[2] / r };
            double[] v = new double[] { vE[0] / AstroMath.CKmS, vE[1] / AstroMath.CKmS, vE[2] / AstroMath.CKmS };
            double pdv = u[0] * v[0] + u[1] * v[1] + u[2] * v[2];
            double v2 = v[0] * v[0] + v[1] * v[1] + v[2] * v[2];
            double bm1 = Math.Sqrt(1.0 - v2);
            double w1 = 1.0 + pdv / (1.0 + bm1);
            double[] ua = new double[3];
            for (int i = 0; i < 3; i++) ua[i] = apparent ? (bm1 * u[i] + w1 * v[i]) / (1.0 + pdv) : u[i];

            double[] e = AstroMath.Mul(ecl, ua);
            lon = AstroMath.Norm360(Math.Atan2(e[1], e[0]) * AstroMath.Rad2Deg);
            lat = Math.Asin(e[2] / AstroMath.Norm(e)) * AstroMath.Rad2Deg;
        }

        /// <summary>Osculating (true) lunar ascending node, degrees, mean equinox of date.</summary>
        private static double TrueNodeMean(SpkKernel k, double et, double[,] ecl)
        {
            double[] pM = new double[3], vM = new double[3], pE = new double[3], vE = new double[3];
            k.State(Moon, et, true, pM, vM);
            k.State(Earth, et, true, pE, vE);
            double[] r = new double[] { pM[0] - pE[0], pM[1] - pE[1], pM[2] - pE[2] };
            double[] v = new double[] { vM[0] - vE[0], vM[1] - vE[1], vM[2] - vE[2] };
            r = AstroMath.Mul(ecl, r);
            v = AstroMath.Mul(ecl, v);
            double hx = r[1] * v[2] - r[2] * v[1];
            double hy = r[2] * v[0] - r[0] * v[2];
            return AstroMath.Norm360(Math.Atan2(hx, -hy) * AstroMath.Rad2Deg);
        }

        private static double MeanEquinoxLongitude(SpkKernel k, int body, double et, double[,] ecl, bool apparent, out double lat, out double dist)
        {
            double lon;
            ApparentMean(k, body, et, ecl, apparent, out lon, out lat, out dist);
            return lon;
        }

        private static readonly int[] BodyIds = { Sun, Moon, Mars, Mercury, JupiterBary, Venus, SaturnBary };
        private static readonly string[] SanskritNames = { "Surya", "Chandra", "Mangal", "Budh", "Guru", "Shukra", "Shani", "Rahu", "Ketu", "Lagna" };
        private static readonly string[] EnglishNames = { "Sun", "Moon", "Mars", "Mercury", "Jupiter", "Venus", "Saturn", "Rahu (N.Node)", "Ketu (S.Node)", "Ascendant" };

        // ------------------------------------------------------------------ main entry
        public static ChartResult Calculate(BirthData b)
        {
            if (b == null) throw new ArgumentNullException("b");
            SpkKernel k = K;

            double jdUT = JulianDayUT(b.Year, b.Month, b.Day, b.Hour, b.Minute, b.Second, b.TimeZoneHours);
            double dT = DeltaT(jdUT);
            double jdTT = jdUT + dT / 86400.0;
            double et = (jdTT - AstroMath.J2000) * 86400.0;
            if (et < k.MinEt + 86400.0 || et > k.MaxEt - 86400.0)
                throw new ArgumentOutOfRangeException("b", "Date outside DE421 range (1899-07-30 .. 2053-10-08).");

            double t = (jdTT - AstroMath.J2000) / 36525.0;
            double[,] ecl = AstroMath.EclipticOfDate(t);

            double dpsi, deps;
            AstroMath.Nutation(t, out dpsi, out deps);
            double dpsiDeg = dpsi * AstroMath.Rad2Deg;
            double depsDeg = deps * AstroMath.Rad2Deg;
            double epsMean = AstroMath.MeanObliquity(t) * AstroMath.Rad2Deg;
            double epsTrue = epsMean + depsDeg;

            double ayanMean = MeanAyanamsha(jdTT, b.Ayanamsha, b.CustomAyanamshaT0, b.CustomAyanamshaDeg);
            double ayanTrue = ayanMean + dpsiDeg;

            ChartResult res = new ChartResult();
            res.Input = b;
            res.JulianDayUT = jdUT;
            res.JulianDayTT = jdTT;
            res.DeltaTSeconds = dT;
            res.UtcDateTime = DateTime.SpecifyKind(new DateTime(2000, 1, 1, 12, 0, 0).AddDays(jdUT - 2451545.0), DateTimeKind.Utc);
            res.AyanamshaMean = ayanMean;
            res.AyanamshaTrue = ayanTrue;
            res.NutationLongitude = dpsiDeg;
            res.NutationObliquity = depsDeg;
            res.MeanObliquity = epsMean;
            res.TrueObliquity = epsTrue;

            // sidereal time, lagna, MC
            double gast = AstroMath.Norm360(AstroMath.GreenwichMeanSiderealDeg(jdUT) + dpsiDeg * Math.Cos(epsTrue * AstroMath.Deg2Rad));
            double armc = AstroMath.Norm360(gast + b.Longitude);
            res.GreenwichSiderealTime = gast;
            res.LocalSiderealTime = armc;
            double ascTrop = AstroMath.Ascendant(armc, b.Latitude, epsTrue);
            double mcTrop = AstroMath.MidHeaven(armc, epsTrue);
            // asc/mc are on the TRUE equinox -> subtract true ayanamsha (= planets' mean-equinox value minus mean ayanamsha)
            double ascSid = AstroMath.Norm360(ascTrop - ayanTrue);
            res.MidheavenSidereal = AstroMath.Norm360(mcTrop - ayanTrue);

            GrahaPosition lagna = MakePos(Graha.Lagna, ascSid, ascTrop, 0, 0, 0, 0, false, ascSid);
            res.Lagna = lagna;
            int lagnaRashi = lagna.Rashi;

            GrahaPosition[] list = new GrahaPosition[9];
            const double h = 0.01; // days, for numerical speed
            double hs = h * 86400.0;

            for (int i = 0; i < 7; i++)
            {
                int body = BodyIds[i];
                double lat, dist, lat1, d1, lat2, d2;
                double lon = MeanEquinoxLongitude(k, body, et, ecl, b.ApparentPositions, out lat, out dist);
                double l1 = MeanEquinoxLongitude(k, body, et - hs, ecl, b.ApparentPositions, out lat1, out d1);
                double l2 = MeanEquinoxLongitude(k, body, et + hs, ecl, b.ApparentPositions, out lat2, out d2);
                double speed = AstroMath.Norm180(l2 - l1) / (2.0 * h);
                double sid = AstroMath.Norm360(lon - ayanMean);
                double trop = AstroMath.Norm360(lon + dpsiDeg);
                list[i] = MakePos((Graha)i, sid, trop, lat, dist, speed, 0, speed < 0, lagnaRashi * 30.0 - 15.0);
            }

            // Rahu / Ketu
            double nodeLon, nodeSpeed;
            if (b.Node == NodeType.True)
            {
                nodeLon = TrueNodeMean(k, et, ecl);
                double n1 = TrueNodeMean(k, et - hs, AstroMath.EclipticOfDate(t - h / 36525.0));
                double n2 = TrueNodeMean(k, et + hs, AstroMath.EclipticOfDate(t + h / 36525.0));
                nodeSpeed = AstroMath.Norm180(n2 - n1) / (2.0 * h);
            }
            else
            {
                nodeLon = AstroMath.MeanNode(t);
                double n1 = AstroMath.MeanNode(t - h / 36525.0);
                double n2 = AstroMath.MeanNode(t + h / 36525.0);
                nodeSpeed = AstroMath.Norm180(n2 - n1) / (2.0 * h);
            }
            double rahuSid = AstroMath.Norm360(nodeLon - ayanMean);
            double ketuSid = AstroMath.Norm360(rahuSid + 180.0);
            list[7] = MakePos(Graha.Rahu, rahuSid, AstroMath.Norm360(nodeLon + dpsiDeg), 0, 0, nodeSpeed, 0, nodeSpeed < 0, 0);
            list[8] = MakePos(Graha.Ketu, ketuSid, AstroMath.Norm360(nodeLon + 180.0 + dpsiDeg), 0, 0, nodeSpeed, 0, nodeSpeed < 0, 0);

            for (int i = 0; i < list.Length; i++)
                list[i].Bhava = ((list[i].Rashi - lagnaRashi + 12) % 12) + 1;
            lagna.Bhava = 1;

            res.Grahas = list;

            double[] bm = new double[12];
            for (int i = 0; i < 12; i++) bm[i] = AstroMath.Norm360(ascSid + 30.0 * i);
            res.BhavaMadhya = bm;
            return res;
        }

        private static GrahaPosition MakePos(Graha id, double sid, double trop, double lat, double dist, double speed, int bhava, bool retro, double unused)
        {
            GrahaPosition p = new GrahaPosition();
            p.Id = id;
            p.Name = SanskritNames[(int)id];
            p.EnglishName = EnglishNames[(int)id];
            p.Longitude = sid;
            p.TropicalLongitude = trop;
            p.Latitude = lat;
            p.DistanceAu = dist;
            p.Speed = speed;
            p.Retrograde = retro;
            p.Bhava = bhava;

            int rashi0 = (int)Math.Floor(sid / 30.0);
            if (rashi0 > 11) rashi0 = 11;
            p.Rashi = rashi0 + 1;
            p.RashiName = Zodiac.RashiNames[rashi0];
            p.DegreeInRashi = sid - rashi0 * 30.0;

            double nakLen = 360.0 / 27.0;
            int nak0 = (int)Math.Floor(sid / nakLen);
            if (nak0 > 26) nak0 = 26;
            p.Nakshatra = nak0 + 1;
            p.NakshatraName = Zodiac.NakshatraNames[nak0];
            double inNak = sid - nak0 * nakLen;
            int pada = (int)Math.Floor(inNak / (nakLen / 4.0)) + 1;
            if (pada > 4) pada = 4;
            p.Pada = pada;

            // Navamsa: 108 divisions of 3°20'
            int nav = (int)Math.Floor(sid / (360.0 / 108.0));
            if (nav > 107) nav = 107;
            p.NavamsaRashi = (nav % 12) + 1;
            return p;
        }
    }
}
