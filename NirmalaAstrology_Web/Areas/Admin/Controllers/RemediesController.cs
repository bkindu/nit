using System.Web;
using System.Web.Mvc;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class RemediesController : Controller
    {
        private readonly AdminMasterService _masters = new AdminMasterService();
        private readonly AdminBulkUploadService _bulk = new AdminBulkUploadService();
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index(string q = null, string status = null, int page = 1)
        {
            ViewBag.Query = q ?? "";
            ViewBag.Status = status ?? "";
            var data = _masters.SearchRemedies(q, status, page, 50);
            return View(data);
        }

        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (!id.HasValue || id.Value <= 0)
                return View(new RemedyModel { IsActive = true });
            var model = _masters.GetRemedy(id.Value);
            if (model == null) return HttpNotFound();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(RemedyModel model)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            try
            {
                int id = _masters.SaveRemedy(model, actor.UserId);
                TempData["SuccessMessage"] = "Saved remedy #" + id + ".";
                return RedirectToAction("Index");
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleActive(int id, bool isActive)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            _masters.SetRemedyActive(id, isActive, actor.UserId);
            TempData["SuccessMessage"] = "Updated remedy #" + id + ".";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Template()
        {
            return File(_bulk.BuildTemplateCsv("remedy"), "text/csv", "remedies_template.csv");
        }

        [HttpGet]
        public ActionResult Export(string q = null, string status = null)
        {
            return File(_masters.ExportRemediesXlsx(q, status),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "remedies.xlsx");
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
            var result = _bulk.ProcessUpload(file.InputStream, file.FileName, "remedy", actor.UserId);
            TempData["SuccessMessage"] = string.Format(
                "Bulk remedy upload #{0}: inserted={1}, updated={2}, skipped={3}, failed={4}",
                result.BatchId, result.Inserted, result.Updated, result.Skipped, result.Failed);
            if (result.Failed > 0)
                TempData["ErrorMessage"] = result.Failed + " row(s) failed — download error report from Reports → Upload history.";
            return RedirectToAction("Index");
        }
    }
}
