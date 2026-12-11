using System;
using System.Globalization;
using System.Web.Mvc;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class ChartSummaryController : Controller
    {
        private readonly AdminMasterService _masters = new AdminMasterService();
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index(string q = null)
        {
            new AdminPanelSchemaService().EnsureSchema();
            ViewBag.Query = q ?? "";
            return View(_masters.SearchChartSummaries(q, 1, 50));
        }

        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (!id.HasValue || id.Value <= 0)
                return View(new ChartSummaryModel { BirthDate = DateTime.Today, IsActive = true });
            var model = _masters.GetChartSummary(id.Value);
            if (model == null) return HttpNotFound();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ChartSummaryModel model, string birthTimeText)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            TimeSpan ts;
            if (!string.IsNullOrWhiteSpace(birthTimeText)
                && TimeSpan.TryParse(birthTimeText, CultureInfo.InvariantCulture, out ts))
                model.BirthTime = ts;
            try
            {
                int id = _masters.SaveChartSummary(model, actor.UserId);
                TempData["SuccessMessage"] = "Saved chart summary #" + id + " (read-only highlights — not full horoscope).";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View(model);
            }
        }
    }
}
