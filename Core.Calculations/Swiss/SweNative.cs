using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Core.Calculations.Swiss
{
    /// <summary>
    /// Swiss Ephemeris (swedll64.dll) ke P/Invoke wrappers.
    /// swe_* functions thread-safe nahi hain, isliye har call <see cref="SweLock"/> ke andar hoti hai.
    /// </summary>
    public static class SweNative
    {
        public const string DllName = "swedll64.dll";

        public const int SE_SUN = 0;
        public const int SE_MOON = 1;
        public const int SE_GREG_CAL = 1;
        public const int SEFLG_SWIEPH = 2;
        public const int SEFLG_SPEED = 256;
        public const int SEFLG_SIDEREAL = 65536;
        public const int SE_SIDM_LAHIRI = 1;
        public const int SE_CALC_RISE = 1;
        public const int SE_CALC_SET = 2;
        public const int SE_BIT_DISC_CENTER = 256;
        public const int SE_BIT_NO_REFRACTION = 512;

        /// <summary>
        /// DrikPanchang Moonrise/Moonset = disc centre + bina refraction (1 Dec 2026 Delhi: 00:42 / 12:33 se match).
        /// Sun ke liye default (upper limb + refraction) hi sahi hai.
        /// </summary>
        public const int MoonRiseBits = SE_BIT_DISC_CENTER | SE_BIT_NO_REFRACTION;

        /// <summary>Sidereal Lahiri + Swiss eph + speed — Panchang longitudes ke liye.</summary>
        public const int SiderealFlags = SEFLG_SWIEPH | SEFLG_SIDEREAL | SEFLG_SPEED;

        public static readonly object SweLock = new object();

        private static bool _initialized;
        private static string _ephePath = string.Empty;

        public static bool IsInitialized { get { return _initialized; } }
        public static string EphePath { get { return _ephePath; } }

        // ---------------- Raw imports (x64 export names undecorated hain) ----------------

        [DllImport(DllName, EntryPoint = "swe_julday", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private static extern double swe_julday(int year, int month, int day, double hour, int gregflag);

        [DllImport(DllName, EntryPoint = "swe_revjul", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private static extern void swe_revjul(double tjd, int gregflag, out int year, out int month, out int day, out double hour);

        [DllImport(DllName, EntryPoint = "swe_calc_ut", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private static extern int swe_calc_ut(double tjd_ut, int ipl, int iflag, [Out] double[] xx, StringBuilder serr);

        [DllImport(DllName, EntryPoint = "swe_rise_trans", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private static extern int swe_rise_trans(double tjd_ut, int ipl, StringBuilder starname, int epheflag, int rsmi,
            double[] geopos, double atpress, double attemp, ref double tret, StringBuilder serr);

        [DllImport(DllName, EntryPoint = "swe_set_ephe_path", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private static extern void swe_set_ephe_path(string path);

        [DllImport(DllName, EntryPoint = "swe_set_sid_mode", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private static extern void swe_set_sid_mode(int sid_mode, double t0, double ayan_t0);

        [DllImport(DllName, EntryPoint = "swe_close", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private static extern void swe_close();

        [DllImport(DllName, EntryPoint = "swe_get_ayanamsa_ut", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private static extern double swe_get_ayanamsa_ut(double tjd_ut);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr LoadLibrary(string lpFileName);

        // ---------------- Init ----------------

        /// <summary>
        /// DLL ko full path se load karo (ASP.NET bin shadow-copy ki wajah se DllImport khud nahi dhoondh pata),
        /// phir ephe path aur Lahiri ayanamsa set karo. Sirf ek baar chalta hai.
        /// </summary>
        public static void Initialize(string dllDirectory, string ephePath)
        {
            lock (SweLock)
            {
                if (_initialized) return;

                if (!string.IsNullOrEmpty(dllDirectory))
                {
                    string full = Path.Combine(dllDirectory, DllName);
                    if (!File.Exists(full))
                        throw new FileNotFoundException("Swiss Ephemeris DLL nahi mili: " + full, full);
                    if (IntPtr.Size != 8)
                        throw new BadImageFormatException("swedll64.dll ke liye 64-bit process chahiye (IIS app pool me 'Enable 32-bit Applications' = False karo).");
                    IntPtr h = LoadLibrary(full);
                    if (h == IntPtr.Zero)
                        throw new DllNotFoundException("swedll64.dll load nahi hui (Win32 error " + Marshal.GetLastWin32Error() + "): " + full);
                }

                if (string.IsNullOrEmpty(ephePath) || !Directory.Exists(ephePath))
                    throw new DirectoryNotFoundException("Ephemeris folder nahi mila: " + ephePath);

                swe_set_ephe_path(ephePath);
                swe_set_sid_mode(SE_SIDM_LAHIRI, 0, 0);
                _ephePath = ephePath;
                _initialized = true;
            }
        }

        public static void Close()
        {
            lock (SweLock)
            {
                if (!_initialized) return;
                swe_close();
                _initialized = false;
            }
        }

        private static void EnsureInit()
        {
            if (!_initialized)
                throw new InvalidOperationException("SweNative.Initialize() pehle call karo.");
        }

        // ---------------- Safe wrappers ----------------

        public static double JulDay(int year, int month, int day, double hour)
        {
            lock (SweLock) { return swe_julday(year, month, day, hour, SE_GREG_CAL); }
        }

        public static DateTime RevJul(double jd)
        {
            int y, m, d; double h;
            lock (SweLock) { swe_revjul(jd, SE_GREG_CAL, out y, out m, out d, out h); }
            return new DateTime(y, m, d, 0, 0, 0, DateTimeKind.Unspecified).AddHours(h);
        }

        /// <summary>Planet ki position (xx[0]=longitude, xx[3]=speed). Return &lt; 0 par serr ke saath exception.</summary>
        public static double[] CalcUt(double jdUt, int planet, int flags)
        {
            var xx = new double[6];
            var serr = new StringBuilder(256);
            int ret;
            lock (SweLock)
            {
                EnsureInit();
                ret = swe_calc_ut(jdUt, planet, flags, xx, serr);
            }
            if (ret < 0)
                throw new InvalidOperationException("swe_calc_ut failed: " + serr);
            return xx;
        }

        /// <summary>
        /// Rise/Set event ka JD (UT). rsmi = SE_CALC_RISE / SE_CALC_SET. atpress=0, attemp=0 => upper limb + standard refraction.
        /// Circumpolar (-2) par null.
        /// </summary>
        public static double? RiseTrans(double jdUtStart, int planet, int rsmi, double lon, double lat, double altitude = 0)
        {
            var geopos = new[] { lon, lat, altitude };
            var serr = new StringBuilder(256);
            double tret = 0;
            int ret;
            lock (SweLock)
            {
                EnsureInit();
                ret = swe_rise_trans(jdUtStart, planet, null, SEFLG_SWIEPH, rsmi, geopos, 0, 0, ref tret, serr);
            }
            if (ret == -2) return null;
            if (ret < 0)
                throw new InvalidOperationException("swe_rise_trans failed: " + serr);
            return tret;
        }

        public static double AyanamsaUt(double jdUt)
        {
            lock (SweLock)
            {
                EnsureInit();
                return swe_get_ayanamsa_ut(jdUt);
            }
        }
    }
}
