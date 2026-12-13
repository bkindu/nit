using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Mvc;
using System.Web.SessionState;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;
using NirmalaAstrology_Web.Services.Reports;
using NirmalaAstrology_Web.ViewModels;
using NirmalaHoroscope;

namespace NirmalaAstrology_Web.Controllers
{
    [AdminAuthorize]
    [SessionState(SessionStateBehavior.Required)]
    public class VarshPhalController : Controller
    {
        private const string SessionResultKey = "VarshPhal.LastResult";

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Title = "Varsh Phal";
            var model = new VarshPhalViewModel();
            FillSession(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(VarshPhalViewModel model)
        {
            ViewBag.Title = "Varsh Phal";
            if (model == null) model = new VarshPhalViewModel();
            FillSession(model);

            if (!model.HasBirthSession)
                ModelState.AddModelError("", "Save birth data first (Birth Data hub), then open Varsh Phal.");
            if (model.TargetYear < 1900 || model.TargetYear > 2100)
                ModelState.AddModelError("TargetYear", "Enter a valid target year.");
            if (!ModelState.IsValid) return View(model);

            try
            {
                model.Result = Calculate(model.TargetYear);
                Session[SessionResultKey] = model.Result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[VarshPhal] " + ex);
                ModelState.AddModelError("", "Varsh Phal calculation failed. Confirm birth data and year.");
            }
            return View(model);
        }

        [HttpGet]
        public ActionResult Print(int targetYear = 0, bool autoprint = false, bool inkSaver = false)
        {
            var birth = BirthDataSessionStore.Get(Session);
            if (birth == null || birth.Year < 1900)
                return RedirectToAction("Index", "BirthData", new { report = "VARSHPHAL" });

            if (targetYear < 1900) targetYear = DateTime.Today.Year;

            VarshPhalResult result = Session[SessionResultKey] as VarshPhalResult;
            if (result == null || result.TargetYear != targetYear)
                result = Calculate(targetYear);

            var data = VarshPhalHoroscopeMapper.FromResult(birth, result);
            var report = NirmalaHoroscopePdfRenderer.CreateReport(data, inkSaver);
            var vm = new KundliPrintViewModel
            {
                NativeName = birth.Name ?? "Native",
                BirthDateLabel = string.Format(CultureInfo.InvariantCulture, "{0:00}.{1:00}.{2}", birth.Day, birth.Month, birth.Year),
                AutoPrint = autoprint,
                InkSaver = inkSaver,
                Birth = birth,
                A4PagePngBase64 = new List<string>(),
                ExportController = "VarshPhal",
                ExportAction = "ExportPdf",
                ExportTargetYear = targetYear
            };
            NirmalaHoroscopeReportFacade.AttachA4Pages(vm, report, 96);
            return View("~/Views/Kundli/Print.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ExportPdf(int targetYear = 0, bool inkSaver = false)
        {
            var birth = BirthDataSessionStore.Get(Session);
            if (birth == null || birth.Year < 1900)
                return Json(new { success = false, message = "Save birth data first." });

            if (targetYear < 1900) targetYear = DateTime.Today.Year;

            try
            {
                var result = Calculate(targetYear);
                Session[SessionResultKey] = result;
                var data = VarshPhalHoroscopeMapper.FromResult(birth, result);
                var report = NirmalaHoroscopePdfRenderer.CreateReport(data, inkSaver);
                var bytes = NirmalaHoroscopeReportFacade.ToPdf(report, 110);
                var fileName = NirmalaHoroscopeReportFacade.SafeFileName("VarshPhal", birth.Name);
                return File(bytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[VarshPhal.ExportPdf] " + ex);
                return Json(new { success = false, message = "PDF failed." });
            }
        }

        private VarshPhalResult Calculate(int targetYear)
        {
            var birth = BirthDataSessionStore.Get(Session);
            var scriptPath = Server.MapPath("~/Scripts/Custom/kundli-reference-engine.js");
            return new VarshPhalService(scriptPath).Calculate(birth, targetYear);
        }

        private void FillSession(VarshPhalViewModel model)
        {
            var birth = BirthDataSessionStore.Get(Session);
            if (birth == null || birth.Year < 1)
            {
                model.HasBirthSession = false;
                model.BirthSummary = "No birth data in session.";
                return;
            }
            model.HasBirthSession = true;
            model.NativeName = birth.Name;
            model.BirthSummary = string.Format(CultureInfo.InvariantCulture,
                "{0} · {1:00}.{2:00}.{3} {4:00}:{5:00}:{6:00} · {7} ({8:0.####}N, {9:0.####}E)",
                birth.Name ?? "Native", birth.Day, birth.Month, birth.Year,
                birth.Hours, birth.Minutes, birth.Seconds, birth.Place ?? "", birth.Latitude, birth.Longitude);
            if (model.TargetYear < birth.Year) model.TargetYear = DateTime.Today.Year;
        }
    }
}
