using System.Web.Mvc;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class AuditController : Controller
    {
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index(string q = null)
        {
            ViewBag.Query = q ?? "";
            var logs = _tier.GetRecentAuditLogs(q, 150);
            return View(logs);
        }
    }
}
