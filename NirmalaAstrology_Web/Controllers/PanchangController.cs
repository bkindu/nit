using System;
using System.Globalization;
using System.Web.Mvc;
using Core.Calculations.Swiss;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace NirmalaAstrology_Web.Controllers
{
    public class PanchangController : Controller
    {
        private readonly PanchangCacheService _cache = new PanchangCacheService();
        private readonly MonthlyPanchangService _monthly = new MonthlyPanchangService();
        private readonly PanchangXlsmKitService _kit = new PanchangXlsmKitService();

        /// <summary>Diagnostic: /Panchang/EngineStatus — VedicEphem kundli + PanchangCore sunrise.</summary>
        [HttpGet]
        public ActionResult EngineStatus()
        {
            bool kundliOk = EphemerisService.IsAvailable;
            bool panchOk = PanchangCoreHost.IsAvailable;
            string sample = null;
            if (panchOk)
            {
                try
                {
                    var r = PanchangCoreHost.Daily.Calculate(DateTime.Today, 28.6139, 77.2090, 5.5, PanchangCoreHost.CreatePanchangOptions());
                    sample = string.Format(CultureInfo.InvariantCulture,
                        "Delhi today sunrise={0:HH:mm} tithi={1}", r.Sunrise, r.Tithi != null ? r.Tithi.Name : "?");
                }
                catch (Exception ex)
                {
                    panchOk = false;
                    sample = ex.Message;
                }
            }
            return Json(new
            {
                success = kundliOk,
                kundliEngine = kundliOk ? "VedicEphem (Astrolog 32 Lahiri / JPL DE421)" : "unavailable",
                kundliPath = EphemerisService.EphemerisPath,
                kundliError = EphemerisService.LastError,
                panchangEngine = panchOk ? "PanchangCore (sunrise/events)" : "unavailable",
                panchangPath = PanchangCoreHost.EphemerisPath,
                panchangError = PanchangCoreHost.LastError,
                sample = sample
            }, JsonRequestBehavior.AllowGet);
        }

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
            if (swiss != null)
            {
                var first = new DateTime(day.Year, day.Month, 1);
                ViewBag.MonthEvents = _monthly.GetEvents(first, first.AddMonths(1), swiss.TimeZone);
                ViewBag.MonthFirstIso = first.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                ViewBag.MonthLastIso = first.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
            return View(full);
        }

        /// <summary>
        /// /Panchang/Monthly?from=2026-12-01&amp;to=2026-12-31[&amp;format=csv|xlsx]
        /// Date range ka Panchang table (max 366 din) aur CSV / Excel download.
        /// </summary>
        [HttpGet]
        public ActionResult Monthly(DateTime? from = null, DateTime? to = null, double? lat = null, double? lon = null, string tz = null, string format = null, string place = null)
        {
            DateTime today = DateTime.Today;
            DateTime start = (from ?? new DateTime(today.Year, today.Month, 1)).Date;
            DateTime end = (to ?? start.AddMonths(1).AddDays(-1)).Date;
            if (end < start) { var t = start; start = end; end = t; }

            bool trimmed = (end - start).TotalDays + 1 > MonthlyPanchangService.MaxDays;
            PlaceModel loc = ResolveLocation(lat, lon, tz, place);
            var result = _monthly.Build(start, end, loc);

            bool wantCsv = string.Equals(format, "csv", StringComparison.OrdinalIgnoreCase);
            bool wantXlsx = string.Equals(format, "xlsx", StringComparison.OrdinalIgnoreCase) || string.Equals(format, "excel", StringComparison.OrdinalIgnoreCase);
            if (wantCsv || wantXlsx)
            {
                string baseName = "Panchang_" + SafeFileName(result.PlaceName) + "_" + result.From.ToString("yyyyMMdd", CultureInfo.InvariantCulture)
                    + "_" + result.To.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
                if (wantCsv)
                    return File(MonthlyPanchangService.ToCsv(result), "text/csv; charset=utf-8", baseName + ".csv");

                byte[] xlsx = BuildExcel(result.From, result.To, loc);
                return File(xlsx,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    baseName + ".xlsx");
            }

            ViewBag.Title = "Monthly Panchang";
            ViewBag.SelectedLocation = loc;
            ViewBag.FromIso = result.From.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            ViewBag.ToIso = result.To.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            ViewBag.Trimmed = trimmed;
            ViewBag.MaxDays = MonthlyPanchangService.MaxDays;
            ViewBag.KitAvailable = PanchangXlsmKitService.IsAvailable;
            return View(result);
        }

        public const int YearlyMinYear = 2000;
        public const int YearlyMaxYear = 2050;

        /// <summary>
        /// /Panchang/Yearly?year=2026[&amp;format=xlsx]
        /// Full civil year Excel (9 booklet sheets). No on-screen dashboard.
        /// </summary>
        [HttpGet]
        public ActionResult Yearly(int? year = null, double? lat = null, double? lon = null, string tz = null, string format = null, string place = null)
        {
            int y = year ?? DateTime.Today.Year;
            if (y < YearlyMinYear) { y = YearlyMinYear; }
            if (y > YearlyMaxYear) { y = YearlyMaxYear; }

            DateTime start = new DateTime(y, 1, 1);
            DateTime end = new DateTime(y, 12, 31);
            PlaceModel loc = ResolveLocation(lat, lon, tz, place);

            bool wantXlsx = string.Equals(format, "xlsx", StringComparison.OrdinalIgnoreCase)
                || string.Equals(format, "excel", StringComparison.OrdinalIgnoreCase);
            if (wantXlsx)
            {
                if (HttpContext != null && HttpContext.Server != null)
                {
                    HttpContext.Server.ScriptTimeout = 600;
                }
                byte[] xlsx = BuildExcel(start, end, loc);
                string baseName = "Panchang_" + SafeFileName(loc == null ? null : loc.PlaceName) + "_" + y.ToString(CultureInfo.InvariantCulture);
                return File(xlsx,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    baseName + ".xlsx");
            }

            ViewBag.Title = "Yearly Panchang";
            ViewBag.Year = y;
            ViewBag.MinYear = YearlyMinYear;
            ViewBag.MaxYear = YearlyMaxYear;
            ViewBag.SelectedLocation = loc;
            return View();
        }

        /// <summary>Nine booklet sheets, calculated in C#. No Python.</summary>
        private byte[] BuildExcel(DateTime from, DateTime to, PlaceModel loc)
        {
            if (HttpContext != null && HttpContext.Server != null)
                HttpContext.Server.ScriptTimeout = 600;
            try
            {
                int samvat = PanchangXlsmKitService.EstimateSamvat(from);
                return _kit.BuildXlsx(from, to, loc, samvat);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[Panchang.xlsx] " + ex.Message);
                return MonthlyPanchangService.ToXlsx(_monthly.Build(from, to, loc));
            }
        }

        /// <summary>
        /// /Panchang/KitData?from=&amp;to= — JSON of the 9 booklet sheets (C#, no Python).
        /// </summary>
        [HttpGet]
        public ActionResult KitData(DateTime? from = null, DateTime? to = null, double? lat = null, double? lon = null, string tz = null, string place = null, int? samvat = null)
        {
            DateTime today = DateTime.Today;
            DateTime start = (from ?? new DateTime(today.Year, today.Month, 1)).Date;
            DateTime end = (to ?? start.AddMonths(1).AddDays(-1)).Date;
            if (end < start) { var t = start; start = end; end = t; }
            PlaceModel loc = ResolveLocation(lat, lon, tz, place);
            int sv = samvat ?? PanchangXlsmKitService.EstimateSamvat(start);

            try
            {
                JObject data = _kit.BuildData(start, end, loc, sv);
                if (data == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = PanchangXlsmKitService.LastError ?? "Kit returned no data."
                    }, JsonRequestBehavior.AllowGet);
                }
                return Content(data.ToString(Formatting.None), "application/json");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[Panchang.KitData] " + ex);
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        private static string SafeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "Place";
            var sb = new System.Text.StringBuilder();
            foreach (char c in name)
                sb.Append(char.IsLetterOrDigit(c) && c < 128 ? c : '_');
            return sb.ToString();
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
                    json = JsonConvert.SerializeObject(new
                    {
                        success = true,
                        message = string.Empty,
                        engine = string.IsNullOrEmpty(swiss.Engine) ? "PanchangCore" : swiss.Engine,
                        data = swiss
                    }, settings);
                }
            }
            else
            {
                json = JsonConvert.SerializeObject(new
                {
                    success = full != null,
                    message = string.IsNullOrEmpty(SwissEphemerisHost.LastError) ? string.Empty : "Vedic ephemeris failed: " + SwissEphemerisHost.LastError,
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
