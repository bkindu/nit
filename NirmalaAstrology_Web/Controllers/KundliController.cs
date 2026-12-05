using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Repositories;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Controllers
{
    [SessionState(SessionStateBehavior.Required)]
    public class KundliController : Controller
    {
        private readonly PlaceRepository _placeRepo = new PlaceRepository();
        private readonly KundliDrawer _kundliDrawer = new KundliDrawer();
        private readonly KundliPrintAssembler _printAssembler = new KundliPrintAssembler();
        private readonly PdfExportClient _pdfClient = new PdfExportClient();

        // GET: /Kundli  (or /Kundli/Index)
        // Server-side defaults are set here as a fallback.
        // The client-side JS in Index.cshtml also auto-fills current date/time
        // and selects "Patiala" on page load, so the form is never empty.
        public ActionResult Index()
        {
            // Admin: Core free Kundli is replaced by Desktop Detailed Horoscope.
            if (User != null && User.IsInRole("Admin"))
                return RedirectToAction("Index", "BirthData", new { report = "DETAILED" });

            PopulateCities();

            // Default Name & Gender (used by the view's ViewBag fallback)
            if (ViewBag.Name == null) ViewBag.Name = "Native";
            if (ViewBag.Gender == null) ViewBag.Gender = "Male";

            var model = new KundliViewModel
            {
                Day = 8,
                Month = 2,
                Year = 1981,
                Hour = 7,
                Minute = 47,
                Place = "Patiala",
                Latitude = 30.20,
                Longitude = 76.24,
                Timezone = 5.30
            };

            // Prefer a real Patiala row when present (targeted search, not atlas dump).
            try
            {
                var patiala = FindPatialaPlace();
                if (patiala != null)
                {
                    model.Place = patiala.PlaceName;
                    model.Latitude = (double)patiala.Latitude;
                    model.Longitude = (double)patiala.Longitude;
                    double tz;
                    if (double.TryParse(patiala.TimeZone, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out tz))
                        model.Timezone = tz;
                    ViewBag.PlaceId = patiala.PlaceID;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[KundliController.Index] Place lookup failed: " + ex.Message);
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(KundliViewModel input)
        {
            PopulateCities();

            var nativeName = !string.IsNullOrWhiteSpace(Request.Form["Name"]) ? Request.Form["Name"].Trim() : "Native";
            var gender = !string.IsNullOrWhiteSpace(Request.Form["Gender"]) ? Request.Form["Gender"].Trim() : "Male";
            ViewBag.Name = nativeName;
                ViewBag.Gender = gender;

            if (input == null) input = new KundliViewModel();
            if (input.Day <= 0) input.Day = 8;
            if (input.Month <= 0) input.Month = 2;
            if (input.Year <= 0) input.Year = 1981;

            int placeId = 0;
            int.TryParse(Request.Form["PlaceId"] ?? input.Place, out placeId);
            var placeNameText = !string.IsNullOrWhiteSpace(Request.Form["PlaceName"])
                ? Request.Form["PlaceName"].Trim()
                : (!string.IsNullOrWhiteSpace(input.Place) && placeId == 0 ? input.Place.Trim() : "Patiala");

            if (placeId > 0)
            {
                try
                {
                    var place = _placeRepo.GetPlaceById(placeId);
                    if (place != null)
                    {
                        placeNameText = place.PlaceName;
                        input.Latitude = (double)place.Latitude;
                        input.Longitude = (double)place.Longitude;
                        double tzVal;
                        if (double.TryParse(place.TimeZone, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out tzVal))
                            input.Timezone = tzVal;
                    }
                }
                catch (Exception dbEx)
                {
                    System.Diagnostics.Trace.WriteLine("[KundliController] Place DB lookup fallback: " + dbEx.Message);
                }
            }

            input.Place = placeNameText;
            ViewBag.PlaceId = placeId;

            double lat = input.Latitude.HasValue && input.Latitude.Value != 0 ? input.Latitude.Value : 30.20;
            double lon = input.Longitude.HasValue && input.Longitude.Value != 0 ? input.Longitude.Value : 76.24;
            double tz = input.Timezone.HasValue ? input.Timezone.Value : 5.30;
            input.Latitude = lat;
            input.Longitude = lon;
            input.Timezone = tz;

            try
            {
                // Clamp day to valid days in month so e.g. Feb 30 never throws ArgumentOutOfRangeException
                int maxDay = DateTime.DaysInMonth(Math.Max(1900, Math.Min(2100, input.Year)), Math.Max(1, Math.Min(12, input.Month)));
                if (input.Day > maxDay) input.Day = maxDay;

                var calc = new KundliCalculator();
                var result = calc.CalculateKundli(
                    input.Day, input.Month, input.Year,
                    input.Hour, input.Minute,
                    lon, lat, tz
                );
                input.Result = result;
                ViewBag.KundliChartHtml = _kundliDrawer.RenderHtml(result, "Kundli");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("Kundli Calculation Error: " + ex);
                ModelState.AddModelError("", "Error calculating Kundli: " + ex.Message);
            }

            return View(input);
        }

        /// <summary>
        /// Print-only HTML template (role-filtered). Used by browser Print and by Puppeteer.
        /// Role is read from Forms auth — never from query string.
        /// </summary>
        [HttpGet]
        public ActionResult Print(bool autoprint = false)
        {
            var birth = BirthDataSessionStore.Get(Session);
            if (birth == null || birth.Year < 1900)
                return RedirectToAction("KundliResult", "Home");

            var role = KundliSectionCatalog.ResolveRole(User);
            var choice = KundliSectionCatalog.WorkflowChoiceForRole(role);

            var workflow = KundliWorkflowCache.GetWorkflow(Session);
            var needRebuild = workflow == null || workflow.Calculation == null
                || (KundliSectionCatalog.IsAdmin(role) && string.Equals(workflow.Choice, "OPT_KUNDLI", StringComparison.OrdinalIgnoreCase));
            if (needRebuild)
            {
                var tz = birth.Timezone == 0 ? 5.30 : birth.Timezone;
                workflow = new KundliWorkflowService().Generate(choice, new KundliWorkflowRequest
                {
                    Day = birth.Day,
                    Month = birth.Month,
                    Year = birth.Year,
                    Hour = birth.Hours,
                    Minute = birth.Minutes,
                    Latitude = birth.Latitude,
                    Longitude = birth.Longitude,
                    TimezoneOffset = tz
                });
                KundliWorkflowCache.Store(Session, workflow);
            }

            var vm = _printAssembler.Build(User, birth, workflow, autoprint);
            return View(vm);
        }

        /// <summary>
        /// POST /Kundli/ExportPdf (also routed as api/export-pdf).
        /// Server builds role-filtered print URL; optional Puppeteer microservice renders PDF.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ExportPdf()
        {
            var birth = BirthDataSessionStore.Get(Session);
            if (birth == null || birth.Year < 1900)
                return Json(new { success = false, message = "Save birth data and calculate Kundli first." });

            var printUrl = Url.Action("Print", "Kundli", null, Request.Url.Scheme);
            if (_pdfClient.IsConfigured)
            {
                string err;
                var cookie = Request.Headers["Cookie"] ?? "";
                var bytes = _pdfClient.RenderPdf(printUrl, cookie, out err);
                if (bytes != null && bytes.Length > 0)
                {
                    var safeName = string.IsNullOrWhiteSpace(birth.Name) ? "Kundli" : birth.Name.Trim();
                    foreach (var c in System.IO.Path.GetInvalidFileNameChars())
                        safeName = safeName.Replace(c, '_');
                    var fileName = "NirmalaAstrology_" + safeName + "_" + DateTime.Now.ToString("yyyyMMdd") + ".pdf";
                    return File(bytes, "application/pdf", fileName);
                }
                return Json(new
                {
                    success = false,
                    message = "PDF service failed: " + (err ?? "unknown") + ". Opening print view instead.",
                    printUrl = Url.Action("Print", "Kundli", new { autoprint = true })
                });
            }

            // Shared hosting fallback: print HTML (Chrome "Save as PDF") — WYSIWYG, multi-page, role-safe.
            return Json(new
            {
                success = true,
                mode = "print",
                printUrl = Url.Action("Print", "Kundli", new { autoprint = true })
            });
        }

        /// <summary>
        /// Seed dropdown with Patiala only; full place search is AJAX (Home/SearchPlace).
        /// </summary>
        private void PopulateCities()
        {
            var places = new List<PlaceModel>();
            try
            {
                var patiala = FindPatialaPlace();
                if (patiala != null)
                    places.Add(patiala);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[PopulateCities] Error loading places: " + ex.Message);
            }

            if (places.Count == 0)
            {
                places.Add(new PlaceModel
                {
                    PlaceID = 0,
                    PlaceName = "Patiala",
                    Latitude = 30.3398m,
                    Longitude = 76.3869m,
                    TimeZone = "5.5"
                });
            }

            var items = places.Select(p => new SelectListItem
            {
                Value = p.PlaceID.ToString(),
                Text = p.DisplayText ?? p.PlaceName
            }).ToList();

            ViewBag.Cities = new SelectList(items, "Value", "Text");
        }

        private PlaceModel FindPatialaPlace()
        {
            var hits = _placeRepo.SearchPlaces("Patiala") ?? new List<PlaceModel>();
            return hits.FirstOrDefault(p =>
                !string.IsNullOrEmpty(p.PlaceName) &&
                p.PlaceName.IndexOf("Patiala", StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }
}
