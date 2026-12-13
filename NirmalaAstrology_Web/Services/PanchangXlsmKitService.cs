using System;
using System.Globalization;
using System.Web;
using System.Web.Caching;
using Newtonsoft.Json.Linq;
using NirmalaAstrology_Web.Models;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Booklet-style Panchang Excel and dashboard JSON.
    /// Calculated in C# (PanchangBookletBuilder). No Python and no .exe.
    /// </summary>
    public sealed class PanchangXlsmKitService
    {
        public const int MaxDays = 366;
        private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(6);
        private static string _lastError;

        public static string LastError { get { return _lastError; } }

        public static bool IsAvailable
        {
            get { return PanchangCoreHost.IsAvailable; }
        }

        public static int EstimateSamvat(DateTime date)
        {
            return date.Year + 57;
        }

        public byte[] BuildXlsx(DateTime from, DateTime to, PlaceModel place, int? samvat = null)
        {
            NormalizeRange(ref from, ref to);
            string cacheKey = "pk-xlsx|" + CacheKey(from, to, place, samvat);
            var cached = HttpRuntime.Cache[cacheKey] as byte[];
            if (cached != null) return cached;

            PanchangBookletBuilder.PanchangBooklet book = BuildBook(from, to, place, samvat);
            byte[] bytes = PanchangBookletBuilder.ToXlsx(book);
            HttpRuntime.Cache.Insert(cacheKey, bytes, null, DateTime.UtcNow.Add(CacheDuration), Cache.NoSlidingExpiration);
            return bytes;
        }

        public JObject BuildData(DateTime from, DateTime to, PlaceModel place, int? samvat = null)
        {
            NormalizeRange(ref from, ref to);
            string cacheKey = "pk-json|" + CacheKey(from, to, place, samvat);
            var cached = HttpRuntime.Cache[cacheKey] as JObject;
            if (cached != null) return (JObject)cached.DeepClone();

            PanchangBookletBuilder.PanchangBooklet book = BuildBook(from, to, place, samvat);
            JObject obj = PanchangBookletBuilder.ToJson(book);
            HttpRuntime.Cache.Insert(cacheKey, obj, null, DateTime.UtcNow.Add(CacheDuration), Cache.NoSlidingExpiration);
            return (JObject)obj.DeepClone();
        }

        private static PanchangBookletBuilder.PanchangBooklet BuildBook(DateTime from, DateTime to, PlaceModel place, int? samvat)
        {
            try
            {
                _lastError = null;
                return PanchangBookletBuilder.Build(from, to, place, samvat);
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                System.Diagnostics.Trace.WriteLine("[PanchangBooklet] " + ex);
                throw;
            }
        }

        private static void NormalizeRange(ref DateTime from, ref DateTime to)
        {
            from = from.Date;
            to = to.Date;
            if (to < from) { var t = from; from = to; to = t; }
            if ((to - from).TotalDays + 1 > MaxDays) to = from.AddDays(MaxDays - 1);
        }

        private static string CacheKey(DateTime from, DateTime to, PlaceModel place, int? samvat)
        {
            double lat = place == null ? 0 : (double)place.Latitude;
            double lon = place == null ? 0 : (double)place.Longitude;
            string name = place == null ? "" : (place.PlaceName ?? "");
            string tz = place == null ? "" : (place.TimeZone ?? "");
            int sv = samvat ?? EstimateSamvat(from);
            return string.Format(CultureInfo.InvariantCulture, "{0:yyyyMMdd}|{1:yyyyMMdd}|{2:F4}|{3:F4}|{4}|{5}|{6}",
                from, to, lat, lon, name, tz, sv);
        }
    }
}
