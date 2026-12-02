using System;
using System.Globalization;
using System.Web.Mvc;
using Core.Calculations;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Controllers
{
    /// <summary>
    /// Full Numerology module backed by Core.Calculations.NumerologyEngine + LegacyNumerologyService
    /// with server-side Free vs Paid field gating (Mulank/Bhagyank/Name free; Pyramid, Lucky & Full Readings Pro).
    /// </summary>
    public class NumerologyController : Controller
    {
        private readonly LegacyNumerologyService _legacyNumerology = new LegacyNumerologyService();
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index()
        {
            var access = _tier.ResolveCurrentUser(HttpContext);
            ViewBag.FullAccess = _tier.IsFieldUnlocked(access, "Numerology", "pyramid_remedies");
            ViewBag.CoreResult = null;
            return View(new NumerologyViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(NumerologyViewModel input)
        {
            var access = _tier.ResolveCurrentUser(HttpContext);
            bool fullAccess = _tier.IsFieldUnlocked(access, "Numerology", "pyramid_remedies");
            ViewBag.FullAccess = fullAccess;

            string limitMsg;
            if (!_tier.TryConsumeCalculationQuota(access, "NUMEROLOGY", out limitMsg))
            {
                TempData["ErrorMessage"] = limitMsg;
                return RedirectToAction("Index", "Pricing");
            }

            if (ModelState.IsValid && input != null)
            {
                input.Result = _legacyNumerology.Calculate(input.Name, input.DateOfBirth, input.NickName, input.VehicleOrPan);
                try
                {
                    DateTime dob = input.DateOfBirth == DateTime.MinValue ? new DateTime(1990, 1, 1) : input.DateOfBirth;
                    var coreRes = NumerologyEngine.Calculate(input.Name ?? "Native", dob.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
                    ViewBag.CoreResult = coreRes;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.WriteLine("[Numerology Core] " + ex.Message);
                }
            }
            return View(input ?? new NumerologyViewModel());
        }
    }
}
