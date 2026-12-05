using System;
using System.IO;
using System.Web;
using System.Web.Mvc;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class MantrasController : Controller
    {
        private readonly MantraCatalogService _catalog = new MantraCatalogService();
        private readonly AdminMasterService _masters = new AdminMasterService();
        private readonly AdminBulkUploadService _bulk = new AdminBulkUploadService();
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.RawJson = _catalog.LoadRawJson();
            ViewBag.JsonPath = _catalog.GetJsonFilePath();
            var ds = _catalog.LoadDataset();
            return View(ds);
        }

        [HttpGet]
        public ActionResult DbList(string q = null, string status = null, int page = 1)
        {
            ViewBag.Query = q ?? "";
            ViewBag.Status = status ?? "";
            return View(_masters.SearchMantras(q, status, page, 50));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult SaveJson(string rawJson)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            MantraDataset parsed;
            var err = _catalog.SaveRawJson(rawJson, out parsed);
            if (!string.IsNullOrEmpty(err))
            {
                TempData["ErrorMessage"] = err;
            }
            else
            {
                _tier.LogAudit(actor.UserId, actor.Username, "MANTRAS_JSON_UPDATED", "Mantra", "mantras.json", new { count = parsed.mantras.Count }, Request.UserHostAddress);
                TempData["SuccessMessage"] = "Saved /data/mantras.json (" + parsed.mantras.Count + " mantras) and synced to database.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadJson(HttpPostedFileBase jsonFile)
        {
            if (jsonFile == null || jsonFile.ContentLength <= 0)
            {
                TempData["ErrorMessage"] = "Please select a .json file to upload.";
                return RedirectToAction("Index");
            }
            using (var sr = new StreamReader(jsonFile.InputStream))
            {
                string raw = sr.ReadToEnd();
                MantraDataset parsed;
                var err = _catalog.SaveRawJson(raw, out parsed);
                if (!string.IsNullOrEmpty(err))
                    TempData["ErrorMessage"] = err;
                else
                    TempData["SuccessMessage"] = "Uploaded and synced " + parsed.mantras.Count + " mantras.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleActive(int id, bool isActive)
        {
            _masters.SetMantraActive(id, isActive);
            TempData["SuccessMessage"] = "Updated mantra #" + id + ".";
            return RedirectToAction("DbList");
        }

        [HttpGet]
        public ActionResult Template()
        {
            return File(_bulk.BuildTemplateCsv("mantra"), "text/csv", "mantras_template.csv");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BulkUpload(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength <= 0)
            {
                TempData["ErrorMessage"] = "Choose a CSV or XLSX file.";
                return RedirectToAction("DbList");
            }
            var actor = _tier.ResolveCurrentUser(HttpContext);
            var result = _bulk.ProcessUpload(file.InputStream, file.FileName, "mantra", actor.UserId);
            TempData["SuccessMessage"] = string.Format(
                "Bulk mantra upload #{0}: inserted={1}, updated={2}, skipped={3}, failed={4}",
                result.BatchId, result.Inserted, result.Updated, result.Skipped, result.Failed);
            return RedirectToAction("DbList");
        }
    }
}
