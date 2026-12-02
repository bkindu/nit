using System;
using System.Diagnostics;
using Core.Calculations.Swiss;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Swiss Ephemeris ko Application_Start par ek baar initialize karta hai.
    /// Fail ho jaye (DLL missing, 32-bit app pool, ephe folder missing) to IsAvailable = false
    /// aur Panchang purane Core.Calculations engine par chalta hai.
    /// </summary>
    public static class SwissEphemerisHost
    {
        private static readonly object InitLock = new object();
        private static bool _attempted;
        private static bool _available;
        private static string _lastError = string.Empty;

        public static bool IsAvailable { get { return _available; } }
        public static string LastError { get { return _lastError; } }

        public static void Initialize(string binDirectory, string epheDirectory)
        {
            lock (InitLock)
            {
                if (_attempted) return;
                _attempted = true;
                try
                {
                    SweNative.Initialize(binDirectory, epheDirectory);
                    _available = true;
                    _lastError = string.Empty;
                    Trace.WriteLine("[SwissEphemeris] Ready. Ephe: " + epheDirectory);
                }
                catch (Exception ex)
                {
                    _available = false;
                    _lastError = ex.GetType().Name + ": " + ex.Message;
                    Trace.WriteLine("[SwissEphemeris] Init failed, legacy Panchang engine use hoga. " + _lastError);
                }
            }
        }

        /// <summary>Runtime par Swiss call fail ho to engine disable mat karo, sirf error note karo.</summary>
        public static void ReportFailure(Exception ex)
        {
            _lastError = ex.GetType().Name + ": " + ex.Message;
            Trace.WriteLine("[SwissEphemeris] Compute failed, fallback used. " + _lastError);
        }
    }
}
