using System;
using System.Diagnostics;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// VedicPanchang (MIT, managed) hamesha available hai. Compute fail ho to LastError me reason,
    /// aur PanchangCacheService purane engine par gir jata hai.
    /// </summary>
    public static class SwissEphemerisHost
    {
        private static string _lastError = string.Empty;

        public static bool IsAvailable { get { return true; } }
        public static string LastError { get { return _lastError; } }

        public static void ReportFailure(Exception ex)
        {
            _lastError = ex.GetType().Name + ": " + ex.Message;
            Trace.WriteLine("[VedicPanchang] Compute failed, fallback used. " + _lastError);
        }
    }
}
