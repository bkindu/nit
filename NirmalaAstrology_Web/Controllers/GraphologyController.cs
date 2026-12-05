using System.Web.Mvc;
using Core.Calculations;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Controllers
{
    [AdminAuthorize]
    public class GraphologyController : Controller
    {
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index()
        {
            var access = _tier.ResolveCurrentUser(HttpContext);
            ViewBag.IsUnlocked = access.IsPaid || access.IsAdmin;
            ViewBag.Report = null;
            return View(new GraphologyInput { NativeName = access.DisplayName ?? "" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(GraphologyInput input)
        {
            var access = _tier.ResolveCurrentUser(HttpContext);
            ViewBag.IsUnlocked = access.IsPaid || access.IsAdmin;
            var model = input ?? new GraphologyInput();
            if (access.IsPaid || access.IsAdmin)
            {
                var ctx = new AstroContext { sNativeName = model.NativeName ?? "Native" };
                ViewBag.Report = GraphologyEngine.BuildReport(ctx, model);
            }
            return View(model);
        }
    }
}
