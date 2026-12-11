using System;
using System.Globalization;
using System.Web;
using System.Web.Caching;
using Core.Calculations;
using Core.Calculations.Swiss;
using NirmalaAstrology_Web.Models;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Caches FullDailyPanchang results by (placeKey, yyyy-MM-dd) in HttpRuntime.Cache
    /// so Home, Panchang, and /api/v1/panchang respond instantaneously.
    /// Swiss Ephemeris engine pehle; fail hone par purana Core.Calculations engine.
    /// </summary>
    public sealed class PanchangCacheService
    {
        private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(6);

        public FullDailyPanchang GetOrCompute(DateTime day, int? placeId = null, double? lat = null, double? lon = null, string placeName = null, double? tz = null)
        {
            var place = CoreCalcAdapter.ResolvePlaceOrDefault(placeId, lat, lon, placeName, tz);
            return GetOrCompute(day, place);
        }

        public FullDailyPanchang GetOrCompute(DateTime day, PlaceModel place)
        {
            var p = place ?? CoreCalcAdapter.ResolvePlaceOrDefault(null);

            var swiss = GetSwissResult(day, p);
            if (swiss != null)
            {
                string fKey = CacheKey("vedic-full", day, p);
                var fHit = Get<FullDailyPanchang>(fKey);
                if (fHit != null) return fHit;
                var full = SwissPanchangAdapter.ToFullDailyPanchang(swiss, p.CountryName);
                Put(fKey, full);
                return full;
            }

            string key = CacheKey("legacy", day, p);
            var hit = Get<FullDailyPanchang>(key);
            if (hit != null) return hit;

            var computed = CoreCalcAdapter.ComputePanchangForPlace(day.Date, p);
            if (computed != null) Put(key, computed);
            return computed;
        }

        /// <summary>
        /// Daily Panchang DTO for views/JSON. Primary engine: PanchangCore (JPL DE).
        /// Falls back to legacy Vedic/Kepler engine only if PanchangCore is unavailable.
        /// </summary>
        public PanchangResult GetSwissResult(DateTime day, PlaceModel place)
        {
            var p = place ?? CoreCalcAdapter.ResolvePlaceOrDefault(null);

            string key = CacheKey("panchangcore", day, p);
            var hit = Get<PanchangResult>(key);
            if (hit != null) return hit;

            try
            {
                if (PanchangCoreHost.IsAvailable)
                {
                    double lat = CoreCalcAdapter.NormalizeCoordinateToDecimal((double)p.Latitude);
                    double lon = CoreCalcAdapter.NormalizeCoordinateToDecimal((double)p.Longitude);
                    double tz = CoreCalcAdapter.ParseTimeZoneToDecimal(p.TimeZone, 5.5);
                    var raw = PanchangCoreHost.Daily.Calculate(day.Date, lat, lon, tz, PanchangCoreHost.CreatePanchangOptions());
                    var res = PanchangCoreToSwissAdapter.ToSwiss(raw, p.PlaceName);
                    Put(key, res);
                    return res;
                }
            }
            catch (Exception ex)
            {
                SwissEphemerisHost.ReportFailure(ex);
                System.Diagnostics.Trace.WriteLine("[PanchangCache] PanchangCore failed: " + ex.Message);
            }

            // Legacy fallback (Kepler / VedicPanchang)
            if (!SwissEphemerisHost.IsAvailable) return null;
            try
            {
                string legacyKey = CacheKey("vedic", day, p);
                var legacyHit = Get<PanchangResult>(legacyKey);
                if (legacyHit != null) return legacyHit;

                double lat = CoreCalcAdapter.NormalizeCoordinateToDecimal((double)p.Latitude);
                double lon = CoreCalcAdapter.NormalizeCoordinateToDecimal((double)p.Longitude);
                double tz = CoreCalcAdapter.ParseTimeZoneToDecimal(p.TimeZone, 5.5);
                var res = PanchangService.Compute(day.Date, lat, lon, tz, p.PlaceName);
                Put(legacyKey, res);
                return res;
            }
            catch (Exception ex)
            {
                SwissEphemerisHost.ReportFailure(ex);
                return null;
            }
        }

        private static string CacheKey(string engine, DateTime day, PlaceModel p)
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "nirmala:panchang:{0}:{1:yyyy-MM-dd}:{2}:{3:F3}:{4:F3}:{5}",
                engine,
                day.Date,
                p.PlaceID,
                p.Latitude,
                p.Longitude,
                p.TimeZone ?? "5.5");
        }

        private static T Get<T>(string key) where T : class
        {
            var cache = HttpRuntime.Cache;
            return cache != null ? cache[key] as T : null;
        }

        private static void Put(string key, object value)
        {
            var cache = HttpRuntime.Cache;
            if (cache != null && value != null)
                cache.Insert(key, value, null, DateTime.UtcNow.Add(CacheDuration), Cache.NoSlidingExpiration);
        }
    }
}
