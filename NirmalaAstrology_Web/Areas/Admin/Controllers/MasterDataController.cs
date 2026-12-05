using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class MasterDataController : Controller
    {
        private readonly AdminMasterService _masters = new AdminMasterService();
        private readonly AdminBulkUploadService _bulk = new AdminBulkUploadService();
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index(string q = null, string status = null, int page = 1)
        {
            ViewBag.Query = q ?? "";
            ViewBag.Status = status ?? "";
            var data = _masters.SearchPlaces(q, status, page, 50);
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddPlace(string placeName, string stateName, string countryName,
            decimal latitude, decimal longitude, string timeZone, string smtCorr)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            if (string.IsNullOrWhiteSpace(placeName))
            {
                TempData["ErrorMessage"] = "Place name is required.";
                return RedirectToAction("Index");
            }
            var row = new Dictionary<string, string>
            {
                { "place_name", placeName.Trim() },
                { "state_name", stateName ?? "" },
                { "country", string.IsNullOrWhiteSpace(countryName) ? "India" : countryName.Trim() },
                { "latitude", latitude.ToString(System.Globalization.CultureInfo.InvariantCulture) },
                { "longitude", longitude.ToString(System.Globalization.CultureInfo.InvariantCulture) },
                { "time_zone", string.IsNullOrWhiteSpace(timeZone) ? "5.30" : timeZone.Trim() },
                { "smt_corr", string.IsNullOrWhiteSpace(smtCorr) ? "N" : smtCorr.Trim() },
                { "is_active", "1" }
            };
            string outcome = _masters.UpsertPlace(row, actor.UserId);
            _tier.LogAudit(actor.UserId, actor.Username, "PLACE_" + outcome.ToUpperInvariant(), "Place", placeName,
                new { placeName, countryName, stateName }, Request.UserHostAddress);
            TempData["SuccessMessage"] = "Place '" + placeName + "' " + outcome + ".";
            return RedirectToAction("Index", new { q = placeName });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleActive(int id, bool isActive)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            _masters.SetPlaceActive(id, isActive, actor.UserId);
            TempData["SuccessMessage"] = "Updated place #" + id + ".";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BulkToggle(int[] ids, bool isActive)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            _masters.SetPlacesActive(ids ?? new int[0], isActive, actor.UserId);
            TempData["SuccessMessage"] = "Updated " + (ids == null ? 0 : ids.Length) + " place(s).";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Template()
        {
            return File(_bulk.BuildTemplateCsv("place"), "text/csv", "places_template.csv");
        }

        [HttpGet]
        public ActionResult Export(string q = null, string status = null)
        {
            return File(_masters.ExportPlacesXlsx(q, status),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "places.xlsx");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BulkUpload(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength <= 0)
            {
                TempData["ErrorMessage"] = "Choose a CSV or XLSX file.";
                return RedirectToAction("Index");
            }
            var actor = _tier.ResolveCurrentUser(HttpContext);
            var result = _bulk.ProcessUpload(file.InputStream, file.FileName, "place", actor.UserId);
            TempData["SuccessMessage"] = string.Format(
                "Bulk place upload #{0}: inserted={1}, updated={2}, skipped={3}, failed={4}",
                result.BatchId, result.Inserted, result.Updated, result.Skipped, result.Failed);
            return RedirectToAction("Index");
        }
    }
}
