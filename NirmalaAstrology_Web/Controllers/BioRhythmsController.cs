using System;
using System.Globalization;
using System.Web.Mvc;
using Core.Calculations;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Controllers
{
    [AdminAuthorize]
    public class BioRhythmsController : Controller
    {
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index()
        {
            var access = _tier.ResolveCurrentUser(HttpContext);
            ViewBag.IsUnlocked = access.IsPaid || access.IsAdmin;
            ViewBag.Name = "Native";
            ViewBag.BirthDateIso = "1990-01-01";
            return View((BioRhythmResult)null);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(string name, string birthDate)
        {
            var access = _tier.ResolveCurrentUser(HttpContext);
            ViewBag.IsUnlocked = access.IsPaid || access.IsAdmin;
            ViewBag.Name = string.IsNullOrWhiteSpace(name) ? "Native" : name.Trim();
            ViewBag.BirthDateIso = string.IsNullOrWhiteSpace(birthDate) ? "1990-01-01" : birthDate;

            if (!access.IsPaid && !access.IsAdmin)
            {
                return View((BioRhythmResult)null);
            }

            DateTime dob;
            if (!DateTime.TryParse(birthDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out dob))
                dob = new DateTime(1990, 1, 1);

            var ctx = CoreCalcAdapter.CreateContext(ViewBag.Name, "Male", dob, 12, 0, "New Delhi", "India", 28.6139, 77.2090, 5.5, "N", true);
            var res = BioRhythmsEngine.Calculate(ctx);
            return View(res);
        }
    }
}
