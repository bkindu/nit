using System;
using System.Web.Mvc;
using System.Web.SessionState;
using NirmalaAstrology_Web.Services;
using NirmalaAstrology_Web.ViewModels;

namespace NirmalaAstrology_Web.Controllers
{
    /// <summary>
    /// Muhurat & Kaal Shuddhi module — open to all tiers with automatic today/location calculation
    /// and server-side Free vs Paid gating (Free: Abhijit, Rahu Kaal & Day Choghadiya; Paid/Admin: Night Choghadiya, Gulika/Yamaganda & Kaal Shuddhi).
    /// </summary>
    [SessionState(SessionStateBehavior.Required)]
    public class MuhuratController : Controller
    {
        private readonly TierAccessService _tier = new TierAccessService();
        private readonly PanchangCacheService _panchangCache = new PanchangCacheService();

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Title = "Muhurat & Kaal Shuddhi";
            var access = _tier.ResolveCurrentUser(HttpContext);
            bool fullAccess = access.IsPaid || access.IsAdmin;
            ViewBag.FullAccess = fullAccess;

            var loc = LocalizationService.GetSelectedLocation(HttpContext);
            var model = new MuhuratViewModel
            {
                Date = DateTime.Today,
                PlaceId = loc.PlaceID > 0 ? (int?)loc.PlaceID : null,
                PlaceName = loc.PlaceName,
                CountryName = loc.CountryName,
                Latitude = loc.Latitude,
                Longitude = loc.Longitude,
                Timezone = CoreCalcAdapter.ParseTimeZoneToDecimal(loc.TimeZone, 5.5)
            };

            PopulateResults(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(MuhuratViewModel model)
        {
            ViewBag.Title = "Muhurat & Kaal Shuddhi";
            var access = _tier.ResolveCurrentUser(HttpContext);
            bool fullAccess = access.IsPaid || access.IsAdmin;
            ViewBag.FullAccess = fullAccess;

            if (model == null) model = new MuhuratViewModel();
            if (!model.Date.HasValue) model.Date = DateTime.Today;
            if (!model.Latitude.HasValue || !model.Longitude.HasValue)
            {
                var loc = LocalizationService.GetSelectedLocation(HttpContext);
                model.Latitude = loc.Latitude;
                model.Longitude = loc.Longitude;
                model.PlaceName = string.IsNullOrWhiteSpace(model.PlaceName) ? loc.PlaceName : model.PlaceName;
                model.CountryName = string.IsNullOrWhiteSpace(model.CountryName) ? loc.CountryName : model.CountryName;
                model.Timezone = CoreCalcAdapter.ParseTimeZoneToDecimal(loc.TimeZone, 5.5);
            }

            string limitMsg;
            if (!_tier.TryConsumeCalculationQuota(access, "MUHURAT", out limitMsg))
            {
                TempData["ErrorMessage"] = limitMsg;
                return RedirectToAction("Index", "Pricing");
            }

            PopulateResults(model);
            return View(model);
        }

        private void PopulateResults(MuhuratViewModel model)
        {
            try
            {
                DateTime day = model.Date.Value.Date;
                double lat = (double)model.Latitude.Value;
                double lon = (double)model.Longitude.Value;
                double tz = model.Timezone > 0 ? model.Timezone : 5.5;
                string placeLabel = (model.PlaceName ?? "New Delhi") + (string.IsNullOrWhiteSpace(model.CountryName) ? "" : ", " + model.CountryName);

                var service = new MuhuratService();
                model.Result = service.Calculate(day, lat, lon, tz, placeLabel);
                ViewBag.FullPanchang = _panchangCache.GetOrCompute(day, model.PlaceId, lat, lon, model.PlaceName, tz);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[Muhurat] " + ex);
                ModelState.AddModelError("", "Muhurat calculation failed. Check date and place.");
            }
        }
    }
}
