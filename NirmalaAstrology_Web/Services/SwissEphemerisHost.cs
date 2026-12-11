using System;
using System.Diagnostics;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Reports daily-panchang engine health. Primary engine is PanchangCore (JPL DE).
    /// Legacy Vedic/Kepler remains a fallback inside <see cref="PanchangCacheService"/>.
    /// </summary>
    public static class SwissEphemerisHost
    {
        private static string _lastError = string.Empty;

        public static bool IsAvailable
        {
            get { return PanchangCoreHost.IsAvailable || true; }
        }

        public static string LastError
        {
            get
            {
                if (!string.IsNullOrEmpty(_lastError))
                {
                    return _lastError;
                }
                return PanchangCoreHost.LastError ?? string.Empty;
            }
        }

        public static void ReportFailure(Exception ex)
        {
            _lastError = ex.GetType().Name + ": " + ex.Message;
            Trace.WriteLine("[Panchang] Compute failed. " + _lastError);
        }
    }
}
