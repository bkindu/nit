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
    public class LalKitabController : Controller
    {
        private const string SessionResultKey = "LalKitab.LastResult";

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Title = "Lal Kitab";
            var model = new LalKitabViewModel();
            FillSession(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(LalKitabViewModel model)
        {
            ViewBag.Title = "Lal Kitab";
            if (model == null) model = new LalKitabViewModel();
            FillSession(model);

            if (!model.HasBirthSession)
                ModelState.AddModelError("", "Save birth data first (Birth Data hub), then open Lal Kitab.");
            if (model.AgeYear < 1 || model.AgeYear > 110)
                ModelState.AddModelError("AgeYear", "Age year must be 1–110 (Lal_Kitab_Digits).");
            if (!ModelState.IsValid) return View(model);

            try
            {
                model.Result = Calculate(model.AgeYear, model.RemedyMode);
                Session[SessionResultKey] = model.Result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[LalKitab] " + ex);
                ModelState.AddModelError("", "Lal Kitab calculation failed. Confirm birth data and age year.");
            }
            return View(model);
        }

        [HttpGet]
        public ActionResult Print(int ageYear = 0, string remedyMode = "Janam", bool autoprint = false, bool inkSaver = false)
        {
            var birth = BirthDataSessionStore.Get(Session);
            if (birth == null || birth.Year < 1900)
                return RedirectToAction("Index", "BirthData", new { report = "LALKITAB" });

            if (ageYear < 1)
                ageYear = Math.Max(1, Math.Min(110, DateTime.Today.Year - birth.Year));

            LalKitabResult result = Session[SessionResultKey] as LalKitabResult;
            if (result == null || result.AgeYear != ageYear)
                result = Calculate(ageYear, remedyMode ?? "Janam");

            var data = LalKitabHoroscopeMapper.FromResult(birth, result);
            var report = NirmalaHoroscopePdfRenderer.CreateReport(data, inkSaver);
            var vm = new KundliPrintViewModel
            {
                NativeName = birth.Name ?? "Native",
                BirthDateLabel = string.Format(CultureInfo.InvariantCulture, "{0:00}.{1:00}.{2}", birth.Day, birth.Month, birth.Year),
                AutoPrint = autoprint,
                InkSaver = inkSaver,
                Birth = birth,
                A4PagePngBase64 = new List<string>(),
                ExportController = "LalKitab",
                ExportAction = "ExportPdf",
                ExportAgeYear = ageYear,
                ExportRemedyMode = remedyMode ?? "Janam"
            };
            NirmalaHoroscopeReportFacade.AttachA4Pages(vm, report, 96);
            return View("~/Views/Kundli/Print.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ExportPdf(int ageYear = 0, string remedyMode = "Janam", bool inkSaver = false)
        {
            var birth = BirthDataSessionStore.Get(Session);
            if (birth == null || birth.Year < 1900)
                return Json(new { success = false, message = "Save birth data first." });

            if (ageYear < 1)
                ageYear = Math.Max(1, Math.Min(110, DateTime.Today.Year - birth.Year));

            try
            {
                var result = Calculate(ageYear, remedyMode ?? "Janam");
                Session[SessionResultKey] = result;
                var data = LalKitabHoroscopeMapper.FromResult(birth, result);
                var report = NirmalaHoroscopePdfRenderer.CreateReport(data, inkSaver);
                var bytes = NirmalaHoroscopeReportFacade.ToPdf(report, 110);
                var fileName = NirmalaHoroscopeReportFacade.SafeFileName("LalKitab", birth.Name);
                return File(bytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[LalKitab.ExportPdf] " + ex);
                return Json(new { success = false, message = "PDF failed." });
            }
        }

        private LalKitabResult Calculate(int ageYear, string remedyMode)
        {
            var birth = BirthDataSessionStore.Get(Session);
            var scriptPath = Server.MapPath("~/Scripts/Custom/kundli-reference-engine.js");
            var digitsPath = Server.MapPath("~/App_Data/lal_kitab_digits.json");
            return new LalKitabService(scriptPath, digitsPath).Calculate(birth, ageYear, remedyMode);
        }

        private void FillSession(LalKitabViewModel model)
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
                "{0} · {1:00}.{2:00}.{3} {4:00}:{5:00}:{6:00} · {7}",
                birth.Name ?? "Native", birth.Day, birth.Month, birth.Year,
                birth.Hours, birth.Minutes, birth.Seconds, birth.Place ?? "");
            if (model.AgeYear < 1)
                model.AgeYear = Math.Max(1, Math.Min(110, DateTime.Today.Year - birth.Year));
            if (string.IsNullOrWhiteSpace(model.RemedyMode))
                model.RemedyMode = "Janam";
        }
    }
}
