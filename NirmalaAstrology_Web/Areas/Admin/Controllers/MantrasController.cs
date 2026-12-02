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
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.RawJson = _catalog.LoadRawJson();
            ViewBag.JsonPath = _catalog.GetJsonFilePath();
            var ds = _catalog.LoadDataset();
            return View(ds);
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
    }
}
