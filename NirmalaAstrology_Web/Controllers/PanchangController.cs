using System;
using System.Globalization;
using System.Web.Mvc;
using Core.Calculations.Swiss;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;
using Newtonsoft.Json;

namespace NirmalaAstrology_Web.Controllers
{
    public class PanchangController : Controller
    {
        private readonly PanchangCacheService _cache = new PanchangCacheService();

        /// <summary>
        /// /Panchang?date=2026-12-01&amp;lat=30.4745&amp;lon=74.5164&amp;tz=5.5[&amp;format=json]
        /// Location order: query lat/lon -> user ki chuni location (cookie) -> Muktsar default.
        /// </summary>
        [HttpGet]
        public ActionResult Index(DateTime? date = null, double? lat = null, double? lon = null, string tz = null, string format = null, string place = null)
        {
            DateTime day = (date ?? DateTime.Today).Date;
            PlaceModel loc = ResolveLocation(lat, lon, tz, place);

            var full = _cache.GetOrCompute(day, loc);
            var swiss = _cache.GetSwissResult(day, loc);

            if (string.Equals(format, "json", StringComparison.OrdinalIgnoreCase))
                return BuildJson(full, swiss);

            ViewBag.SelectedDateIso = day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            ViewBag.SelectedLocation = loc;
            ViewBag.Swiss = swiss;
            ViewBag.SwissError = swiss == null ? SwissEphemerisHost.LastError : null;
            return View(full);
        }

        private ActionResult BuildJson(Core.Calculations.FullDailyPanchang full, PanchangResult swiss)
        {
            string json;
            var settings = new JsonSerializerSettings { DateFormatString = "yyyy-MM-ddTHH:mm:ss", Formatting = Formatting.None };
            if (swiss != null)
            {
                lock (swiss)
                {
                    PanchangService.RefreshNow(swiss, DateTime.UtcNow);
                    json = JsonConvert.SerializeObject(new { success = true, message = string.Empty, engine = "SwissEphemeris", data = swiss }, settings);
                }
            }
            else
            {
                json = JsonConvert.SerializeObject(new
                {
                    success = full != null,
                    message = string.IsNullOrEmpty(SwissEphemerisHost.LastError) ? string.Empty : "Swiss Ephemeris unavailable: " + SwissEphemerisHost.LastError,
                    engine = "Legacy",
                    data = full
                }, settings);
            }
            return Content(json, "application/json");
        }

        private PlaceModel ResolveLocation(double? lat, double? lon, string tz, string place)
        {
            if (lat.HasValue && lon.HasValue)
            {
                double tzDec = CoreCalcAdapter.ParseTimeZoneToDecimal(tz, PanchangService.DefaultTimeZone);
                return CoreCalcAdapter.ResolvePlaceOrDefault(null, lat, lon, string.IsNullOrWhiteSpace(place) ? "Custom Location" : place, tzDec);
            }

            if (HasSelectedLocationCookie())
                return LocalizationService.GetSelectedLocation(HttpContext);

            return new PlaceModel
            {
                PlaceID = 0,
                PlaceName = "Muktsar",
                CountryName = "India",
                Latitude = (decimal)PanchangService.MuktsarLatitude,
                Longitude = (decimal)PanchangService.MuktsarLongitude,
                TimeZone = PanchangService.DefaultTimeZone.ToString(CultureInfo.InvariantCulture),
                SMTCorr = "N"
            };
        }

        private bool HasSelectedLocationCookie()
        {
            var cookies = Request.Cookies;
            var id = cookies[LocalizationService.LocIdCookie];
            int pid;
            if (id != null && int.TryParse(id.Value, out pid) && pid > 0) return true;
            return cookies[LocalizationService.LocLatCookie] != null && cookies[LocalizationService.LocLonCookie] != null;
        }
    }
}
