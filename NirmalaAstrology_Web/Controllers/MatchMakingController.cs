using System;
using System.Web.Mvc;
using System.Web.SessionState;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;
using NirmalaAstrology_Web.ViewModels;

namespace NirmalaAstrology_Web.Controllers
{
    /// <summary>
    /// /MatchMaking — Ashtakoot milan from VB6 nMatchMaking (role-filtered report + print/PDF).
    /// </summary>
    [SessionState(SessionStateBehavior.Required)]
    [AllowAnonymous]
    public class MatchMakingController : Controller
    {
        public const string FemaleSessionKey = "NirmalaAstrology.BirthData.Female";
        public const string ResultSessionKey = "NirmalaAstrology.MatchMaking.Result";

        private readonly PdfExportClient _pdfClient = new PdfExportClient();

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Title = "Match Making";
            var model = new MatchMakingViewModel();
            ApplyRole(model);
            var male = BirthDataSessionStore.Get(Session);
            if (male != null) model.Male = ToView(male, "M");
            var female = Session[FemaleSessionKey] as BirthDataSessionModel;
            if (female != null) model.Female = ToView(female, "F");
            var cached = Session[ResultSessionKey] as MatchMakingResult;
            if (cached != null)
            {
                // Older session payloads may lack ManglikLines — rebuild once from birth data.
                if (cached.ManglikLines == null || cached.ManglikLines.Count == 0)
                {
                    try
                    {
                        var maleS = BirthDataSessionStore.Get(Session);
                        var femaleS = Session[FemaleSessionKey] as BirthDataSessionModel;
                        if (maleS != null && femaleS != null && maleS.Year >= 1900 && femaleS.Year >= 1900)
                        {
                            cached = new MatchMakingService().Compare(ToInput(maleS), ToInput(femaleS));
                            Session[ResultSessionKey] = cached;
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.WriteLine("[MatchMaking.Index rebuild] " + ex);
                    }
                }
                model.Result = CloneForRole(cached, model.Role);
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(MatchMakingViewModel model)
        {
            ViewBag.Title = "Match Making";
            if (model.Male == null) model.Male = new BirthDataViewModel { Gender = "M" };
            if (model.Female == null) model.Female = new BirthDataViewModel { Gender = "F" };
            ApplyRole(model);

            if (!model.Male.DateOfBirth.HasValue) ModelState.AddModelError("Male.DateOfBirth", "Male date of birth is required.");
            if (!model.Female.DateOfBirth.HasValue) ModelState.AddModelError("Female.DateOfBirth", "Female date of birth is required.");
            if (!model.Male.Latitude.HasValue || !model.Male.Longitude.HasValue)
                ModelState.AddModelError("Male.PlaceId", "Select the male birth place so latitude/longitude are filled.");
            if (!model.Female.Latitude.HasValue || !model.Female.Longitude.HasValue)
                ModelState.AddModelError("Female.PlaceId", "Select the female birth place so latitude/longitude are filled.");
            if (!ModelState.IsValid) return View(model);

            BirthDataSessionStore.Set(Session, ToSession(model.Male, "Male"));
            Session[FemaleSessionKey] = ToSession(model.Female, "Female");

            try
            {
                var service = new MatchMakingService();
                var full = service.Compare(ToInput(model.Male), ToInput(model.Female));
                Session[ResultSessionKey] = full;
                model.Result = CloneForRole(full, model.Role);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[MatchMaking] " + ex);
                var detail = ex.GetBaseException().Message ?? "";
                if (detail.Length > 180) detail = detail.Substring(0, 180);
                ModelState.AddModelError("", "Match making could not be completed. " + detail);
            }
            return View(model);
        }

        /// <summary>Print-only HTML (role-filtered). Used by browser Print and Puppeteer PDF.</summary>
        [HttpGet]
        public ActionResult Print(bool autoprint = false)
        {
            var role = MatchMakingSectionCatalog.ResolveRole(User);
            var result = Session[ResultSessionKey] as MatchMakingResult;
            if (result == null)
            {
                var male = BirthDataSessionStore.Get(Session);
                var female = Session[FemaleSessionKey] as BirthDataSessionModel;
                if (male == null || female == null || male.Year < 1900 || female.Year < 1900)
                    return RedirectToAction("Index");
                try
                {
                    result = new MatchMakingService().Compare(ToInput(male), ToInput(female));
                    Session[ResultSessionKey] = result;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.WriteLine("[MatchMaking.Print] " + ex);
                    return RedirectToAction("Index");
                }
            }

            var filtered = CloneForRole(result, role);
            var vm = new MatchMakingPrintViewModel
            {
                Role = role,
                LimitedPublic = !MatchMakingSectionCatalog.IsAdmin(role),
                AutoPrint = autoprint,
                VisibleSections = MatchMakingSectionCatalog.GetVisibleSections(role),
                Result = filtered,
                MaleName = filtered.Male != null ? filtered.Male.Name : "Male",
                FemaleName = filtered.Female != null ? filtered.Female.Name : "Female"
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ExportPdf()
        {
            if (Session[ResultSessionKey] == null)
            {
                return Json(new { success = false, message = "Calculate Match Making first." });
            }

            var printUrl = Url.Action("Print", "MatchMaking", null, Request.Url.Scheme);
            if (_pdfClient.IsConfigured)
            {
                string err;
                var cookie = Request.Headers["Cookie"] ?? "";
                var bytes = _pdfClient.RenderPdf(printUrl, cookie, out err);
                if (bytes != null && bytes.Length > 0)
                {
                    var fileName = "NirmalaAstrology_MatchMaking_" + DateTime.Now.ToString("yyyyMMdd") + ".pdf";
                    return File(bytes, "application/pdf", fileName);
                }
                return Json(new
                {
                    success = false,
                    message = "PDF service failed: " + (err ?? "unknown") + ". Opening print view instead.",
                    printUrl = Url.Action("Print", "MatchMaking", new { autoprint = true })
                });
            }

            return Json(new
            {
                success = true,
                mode = "print",
                printUrl = Url.Action("Print", "MatchMaking", new { autoprint = true })
            });
        }

        private void ApplyRole(MatchMakingViewModel model)
        {
            model.Role = MatchMakingSectionCatalog.ResolveRole(User);
            model.VisibleSections = MatchMakingSectionCatalog.GetVisibleSections(model.Role);
        }

        private static MatchMakingResult CloneForRole(MatchMakingResult source, string role)
        {
            if (source == null) return null;
            // Shallow copy of result bag so session keeps full admin payload.
            var copy = new MatchMakingResult
            {
                Male = source.Male,
                Female = source.Female,
                GunaString = source.GunaString,
                MatrixRow = source.MatrixRow,
                MatrixColumn = source.MatrixColumn,
                MatrixIX = source.MatrixIX,
                MatrixIY = source.MatrixIY,
                BhakootName = source.BhakootName,
                MaleTara = source.MaleTara,
                FemaleTara = source.FemaleTara,
                MaleTaraNumber = source.MaleTaraNumber,
                FemaleTaraNumber = source.FemaleTaraNumber,
                MaleCharanDisplay = source.MaleCharanDisplay,
                FemaleCharanDisplay = source.FemaleCharanDisplay,
                RashiMaitri = source.RashiMaitri,
                NavamsaMaitri = source.NavamsaMaitri,
                Koots = source.Koots,
                TotalNormal = source.TotalNormal,
                TotalModified = source.TotalModified,
                Verdict = source.Verdict,
                ManglikNote = source.ManglikNote,
                ManglikMaitri = source.ManglikMaitri,
                ManglikBhangYes = source.ManglikBhangYes,
                ManglikLines = source.ManglikLines != null
                    ? new System.Collections.Generic.List<string>(source.ManglikLines)
                    : null,
                Cancellations = source.Cancellations,
                NarrativeLines = source.NarrativeLines != null
                    ? new System.Collections.Generic.List<string>(source.NarrativeLines)
                    : null
            };
            MatchMakingSectionCatalog.ApplyRoleFilter(copy, role);
            return copy;
        }

        private static BirthDataViewModel ToView(BirthDataSessionModel session, string gender)
        {
            var hour24 = session.Hours;
            var meridiem = hour24 >= 12 ? "PM" : "AM";
            var hour12 = hour24 % 12;
            if (hour12 == 0) hour12 = 12;
            DateTime? dob = null;
            if (session.Year > 0 && session.Month > 0 && session.Day > 0)
                dob = new DateTime(session.Year, session.Month, session.Day);
            return new BirthDataViewModel
            {
                Name = session.Name,
                Gender = gender,
                DateOfBirth = dob,
                Hour = hour12,
                Minute = session.Minutes,
                Second = session.Seconds,
                Meridiem = meridiem,
                PlaceId = session.PlaceId,
                PlaceName = session.Place,
                CountryName = session.Country,
                Latitude = Convert.ToDecimal(session.Latitude),
                Longitude = Convert.ToDecimal(session.Longitude),
                Timezone = session.Timezone == 0 ? 5.5 : session.Timezone
            };
        }

        private static BirthDataSessionModel ToSession(BirthDataViewModel model, string fallbackName)
        {
            var time = model.To24HourTime();
            var dob = model.DateOfBirth.GetValueOrDefault(DateTime.Today);
            return new BirthDataSessionModel
            {
                Name = String.IsNullOrWhiteSpace(model.Name) ? fallbackName : model.Name,
                Gender = model.Gender,
                Day = dob.Day,
                Month = dob.Month,
                Year = dob.Year,
                Hours = time.Hours,
                Minutes = time.Minutes,
                Seconds = time.Seconds,
                Latitude = Convert.ToDouble(model.Latitude.GetValueOrDefault()),
                Longitude = Convert.ToDouble(model.Longitude.GetValueOrDefault()),
                Timezone = model.Timezone == 0 ? 5.5 : model.Timezone,
                PlaceId = model.PlaceId,
                Place = model.PlaceName,
                Country = model.CountryName,
                ReportChoice = "MATCH_MAKING"
            };
        }

        private static MatchPersonInput ToInput(BirthDataViewModel model)
        {
            var time = model.To24HourTime();
            var dob = model.DateOfBirth.GetValueOrDefault();
            return new MatchPersonInput
            {
                Name = model.Name,
                Day = dob.Day,
                Month = dob.Month,
                Year = dob.Year,
                Hour = time.Hours,
                Minute = time.Minutes,
                Second = time.Seconds,
                Latitude = Convert.ToDouble(model.Latitude.GetValueOrDefault()),
                Longitude = Convert.ToDouble(model.Longitude.GetValueOrDefault()),
                Timezone = model.Timezone == 0 ? 5.5 : model.Timezone,
                Place = model.PlaceName
            };
        }

        private static MatchPersonInput ToInput(BirthDataSessionModel session)
        {
            return new MatchPersonInput
            {
                Name = session.Name,
                Day = session.Day,
                Month = session.Month,
                Year = session.Year,
                Hour = session.Hours,
                Minute = session.Minutes,
                Second = session.Seconds,
                Latitude = session.Latitude,
                Longitude = session.Longitude,
                Timezone = session.Timezone == 0 ? 5.5 : session.Timezone,
                Place = session.Place
            };
        }
    }
}
