using System;
using System.Collections.Concurrent;

namespace PanchangCore
{
    public enum Body { Sun, Moon, Mercury, Venus, Mars, Jupiter, Saturn }

    /// <summary>
    /// Apparent geocentric Sun/Moon from a JPL DE kernel: light-time + stellar aberration,
    /// IAU 2006 bias-precession, mean ecliptic of date, Lahiri (Chitrapaksha) ayanamsa.
    /// Nutation cancels in sidereal longitudes (the ayanamsa is a mean quantity), so it is not applied.
    /// </summary>
    public sealed class Ephemeris
    {
        private const double C = 299792.458;           // km/s
        private const double AuKm = 149597870.700;
        private static readonly ConcurrentDictionary<string, Ephemeris> Cache = new ConcurrentDictionary<string, Ephemeris>();

        private readonly SpkFile _spk;
        private readonly SpkFile.Segment _emb, _sun, _moonEmb, _earthEmb;
        private readonly SpkFile.Segment[] _pBary = new SpkFile.Segment[7];   // index = (int)Body
        private readonly SpkFile.Segment[] _pOff = new SpkFile.Segment[7];    // planet centre relative to its barycentre (if kernel has it)

        /// <summary>Lahiri mean ayanamsa at J2000.0 (degrees), calibrated against the published Lahiri definition.</summary>
        public const double LahiriAtJ2000 = 23.857092354202784;

        private Ephemeris(string path)
        {
            _spk = new SpkFile(path);
            _emb = _spk.Find(0, 3);
            _sun = _spk.Find(0, 10);
            _moonEmb = _spk.Find(3, 301);
            _earthEmb = _spk.Find(3, 399);
            int[] bary = { 0, 0, 1, 2, 4, 5, 6 };            // NAIF barycentre ids: Mercury 1, Venus 2, Mars 4, Jupiter 5, Saturn 6
            for (int i = 2; i < 7; i++)
            {
                _pBary[i] = _spk.Find(0, bary[i]);
                _pOff[i] = _spk.TryFind(bary[i], bary[i] * 100 + 99);
            }
        }

        /// <summary>Open (and cache) an SPK kernel such as de440s.bsp.</summary>
        public static Ephemeris Open(string spkPath)
        {
            string key = System.IO.Path.GetFullPath(spkPath);
            return Cache.GetOrAdd(key, p => new Ephemeris(p));
        }

        private Vec3 EarthSsb(double et, out Vec3 vel)
        {
            Vec3 p1, v1, p2, v2;
            _spk.Evaluate(_emb, et, out p1, out v1);
            _spk.Evaluate(_earthEmb, et, out p2, out v2);
            vel = v1 + v2;
            return p1 + p2;
        }

        private Vec3 BodySsb(Body b, double et)
        {
            Vec3 p, v, q, w;
            if (b == Body.Sun) { _spk.Evaluate(_sun, et, out p, out v); return p; }
            if (b >= Body.Mercury)
            {
                _spk.Evaluate(_pBary[(int)b], et, out p, out v);
                if (_pOff[(int)b] != null) { _spk.Evaluate(_pOff[(int)b], et, out q, out w); p = p + q; }
                return p;
            }
            _spk.Evaluate(_emb, et, out p, out v);
            _spk.Evaluate(_moonEmb, et, out q, out w);
            return p + q;
        }

        /// <summary>Apparent geocentric vector (km), ICRF axes: light-time and aberration applied.</summary>
        internal Vec3 Apparent(Body b, double jdTt)
        {
            double et = (jdTt - TimeScale.J2000) * 86400.0;
            Vec3 ev;
            Vec3 earth = EarthSsb(et, out ev);
            double tau = 0;
            Vec3 r = new Vec3();
            for (int i = 0; i < 4; i++)
            {
                r = BodySsb(b, et - tau) - earth;
                tau = r.Norm / C;
            }
            double dist = r.Norm;
            Vec3 u = r * (1.0 / dist);
            Vec3 v = ev * (1.0 / C);
            double bm1 = Math.Sqrt(1.0 - v.Dot(v));
            double pdv = u.Dot(v);
            Vec3 p = (u * bm1 + v * (1.0 + pdv / (1.0 + bm1))) * (1.0 / (1.0 + pdv));
            return p * (dist / p.Norm);
        }

        // ---- IAU 2006 precession (Fukushima-Williams angles, arcseconds) ----
        private static double Arc(double a) => a * Math.PI / (180.0 * 3600.0);

        internal static void PrecessionAngles(double t, out double gamb, out double phib, out double psib, out double epsa)
        {
            gamb = Arc(-0.052928 + 10.556378 * t + 0.4932044 * t * t - 0.00031238 * t * t * t - 0.000002788 * Math.Pow(t, 4) + 0.0000000260 * Math.Pow(t, 5));
            phib = Arc(84381.412819 - 46.811016 * t + 0.0511268 * t * t + 0.00053289 * t * t * t - 0.000000440 * Math.Pow(t, 4) - 0.0000000176 * Math.Pow(t, 5));
            psib = Arc(-0.041775 + 5038.481484 * t + 1.5584175 * t * t - 0.00018522 * t * t * t - 0.000026452 * Math.Pow(t, 4) - 0.0000000148 * Math.Pow(t, 5));
            epsa = Arc(84381.406 - 46.836769 * t - 0.0001831 * t * t + 0.00200340 * t * t * t - 0.000000576 * Math.Pow(t, 4) - 0.0000000434 * Math.Pow(t, 5));
        }

        /// <summary>ICRF -> mean equator &amp; equinox of date (bias + precession).</summary>
        internal static Mat3 PrecessionMatrix(double t, out double epsa)
        {
            double g, ph, ps;
            PrecessionAngles(t, out g, out ph, out ps, out epsa);
            return Mat3.Rx(-epsa) * Mat3.Rz(-ps) * Mat3.Rx(ph) * Mat3.Rz(g);
        }

        /// <summary>Mean Lahiri ayanamsa in degrees at the given TT Julian date.</summary>
        public static double LahiriAyanamsa(double jdTt)
        {
            double t = (jdTt - TimeScale.J2000) / 36525.0;
            double pa = (5028.796195 * t + 1.1054348 * t * t + 0.00007964 * t * t * t - 0.000023857 * Math.Pow(t, 4) - 0.0000000383 * Math.Pow(t, 5)) / 3600.0;
            return LahiriAtJ2000 + pa;
        }

        /// <summary>Geometric geocentric vector (no light-time, no aberration): Swiss 'true position' / Hindu-software style.</summary>
        internal Vec3 Geometric(Body b, double jdTt)
        {
            double et = (jdTt - TimeScale.J2000) * 86400.0;
            Vec3 ev;
            Vec3 earth = EarthSsb(et, out ev);
            return BodySsb(b, et) - earth;
        }

        /// <summary>Sidereal (Lahiri) ecliptic longitude in degrees [0,360) at a UT Julian date (apparent position).</summary>
        public double SiderealLongitude(Body b, double jdUt) { return SiderealLongitude(b, jdUt, true); }

        /// <summary>apparent=false gives the geometric ("true") position, apparent=true the Swiss default.</summary>
        public double SiderealLongitude(Body b, double jdUt, bool apparent)
        {
            double jdTt = jdUt + TimeScale.DeltaT(jdUt) / 86400.0;
            double t = (jdTt - TimeScale.J2000) / 36525.0;
            double epsa;
            Mat3 p = PrecessionMatrix(t, out epsa);
            Vec3 q = p * (apparent ? Apparent(b, jdTt) : Geometric(b, jdTt));
            double y = q.Y * Math.Cos(epsa) + q.Z * Math.Sin(epsa);
            double lon = Math.Atan2(y, q.X) * 180.0 / Math.PI;
            return TimeScale.Norm360(lon - LahiriAyanamsa(jdTt));
        }

        /// <summary>Mean lunar node (Rahu) sidereal longitude, degrees. Ketu = Rahu + 180.</summary>
        public static double MeanRahu(double jdUt)
        {
            double jdTt = jdUt + TimeScale.DeltaT(jdUt) / 86400.0;
            double t = (jdTt - TimeScale.J2000) / 36525.0;
            double om = 125.0445479 - 1934.1362891 * t + 0.0020754 * t * t + t * t * t / 467441.0 - Math.Pow(t, 4) / 60616000.0;
            return TimeScale.Norm360(om - LahiriAyanamsa(jdTt));
        }

        /// <summary>Apparent longitudinal speed in degrees/day (negative = retrograde).</summary>
        public double SpeedDegPerDay(Body b, double jdUt) { return SpeedDegPerDay(b, jdUt, true); }

        public double SpeedDegPerDay(Body b, double jdUt, bool apparent)
        {
            const double h = 0.02;
            double d = TimeScale.Wrap180(SiderealLongitude(b, jdUt + h, apparent) - SiderealLongitude(b, jdUt - h, apparent));
            return d / (2 * h);
        }

        /// <summary>True (osculating) lunar node, sidereal Lahiri degrees. Ketu = Rahu + 180.</summary>
        public double TrueRahu(double jdUt)
        {
            double jdTt = jdUt + TimeScale.DeltaT(jdUt) / 86400.0;
            double et = (jdTt - TimeScale.J2000) * 86400.0;
            Vec3 p1, v1, p2, v2;
            _spk.Evaluate(_moonEmb, et, out p1, out v1);
            _spk.Evaluate(_earthEmb, et, out p2, out v2);
            Vec3 r = p1 - p2, v = v1 - v2;                      // geocentric Moon, ICRF, km and km/s
            double t = (jdTt - TimeScale.J2000) / 36525.0;
            double epsa;
            Mat3 pm = PrecessionMatrix(t, out epsa);
            Vec3 re = ToEcliptic(pm * r, epsa), ve = ToEcliptic(pm * v, epsa);
            double hx = re.Y * ve.Z - re.Z * ve.Y, hy = re.Z * ve.X - re.X * ve.Z;
            double om = Math.Atan2(hx, -hy) * 180.0 / Math.PI;
            return TimeScale.Norm360(om - LahiriAyanamsa(jdTt));
        }

        /// <summary>Heliocentric (geometric) ecliptic longitude of a planet, tropical, mean equinox of date, degrees.</summary>
        internal double HeliocentricLongitudeTropical(Body b, double jdTt)
        {
            double et = (jdTt - TimeScale.J2000) * 86400.0;
            Vec3 p = BodySsb(b, et) - BodySsb(Body.Sun, et);
            double t = (jdTt - TimeScale.J2000) / 36525.0;
            double epsa;
            Mat3 pm = PrecessionMatrix(t, out epsa);
            Vec3 q = ToEcliptic(pm * p, epsa);
            return TimeScale.Norm360(Math.Atan2(q.Y, q.X) * 180.0 / Math.PI);
        }

        private static Vec3 ToEcliptic(Vec3 q, double eps)
        {
            return new Vec3(q.X, q.Y * Math.Cos(eps) + q.Z * Math.Sin(eps), -q.Y * Math.Sin(eps) + q.Z * Math.Cos(eps));
        }

        /// <summary>
        /// Topocentric altitude of the body's centre (degrees, geometric, no refraction) and its
        /// geocentric distance in km. Uses mean equator/equinox of date and GMST.
        /// </summary>
        internal double TopocentricAltitude(Body b, double jdUt, double latDeg, double lonDeg, double heightM, out double distKm)
        {
            double jdTt = jdUt + TimeScale.DeltaT(jdUt) / 86400.0;
            double t = (jdTt - TimeScale.J2000) / 36525.0;
            double epsa;
            Mat3 p = PrecessionMatrix(t, out epsa);
            Vec3 geo = p * Apparent(b, jdTt);
            distKm = geo.Norm;

            double lst = TimeScale.Gmst(jdUt, jdTt) + lonDeg * Math.PI / 180.0;
            double phi = latDeg * Math.PI / 180.0;
            const double A = 6378.137, F = 1.0 / 298.257223563;
            double e2 = F * (2 - F);
            double sp = Math.Sin(phi), cp = Math.Cos(phi);
            double n = A / Math.Sqrt(1 - e2 * sp * sp);
            double h = heightM / 1000.0;
            double xy = (n + h) * cp;
            double z = (n * (1 - e2) + h) * sp;
            Vec3 obs = new Vec3(xy * Math.Cos(lst), xy * Math.Sin(lst), z);

            Vec3 topo = geo - obs;
            double ra = Math.Atan2(topo.Y, topo.X);
            double dec = Math.Asin(topo.Z / topo.Norm);
            double ha = lst - ra;
            double sinAlt = sp * Math.Sin(dec) + cp * Math.Cos(dec) * Math.Cos(ha);
            return Math.Asin(sinAlt) * 180.0 / Math.PI;
        }
    }
}
