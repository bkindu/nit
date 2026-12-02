using System.Collections.Generic;
using System.Web.Mvc;
using Core.Calculations;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Controllers
{
    [AdminAuthorize]
    public class ResearchController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.RequestModel = new PhalitAndResearchEngine.ResearchQueryRequest { CaseNumber = 39 };
            return View(new List<PhalitAndResearchEngine.ResearchMatchItem>());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(PhalitAndResearchEngine.ResearchQueryRequest req)
        {
            var r = req ?? new PhalitAndResearchEngine.ResearchQueryRequest { CaseNumber = 39 };
            var providers = CoreCalcAdapter.GetProviders();
            var records = providers.RecordNatives != null
                ? providers.RecordNatives.GetAll()
                : new List<NativeResearchRecord>();
            var matches = PhalitAndResearchEngine.RunResearchQuery(records, r);
            ViewBag.RequestModel = r;
            ViewBag.TotalScanned = records.Count;
            return View(matches);
        }
    }
}
