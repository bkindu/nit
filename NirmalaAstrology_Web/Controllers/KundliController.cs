using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.ViewModels;
using NirmalaAstrology_Web.Repositories;
using NirmalaAstrology_Web.Services;
using NirmalaAstrology_Web.Services.Reports;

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
                Latitude = 30.326944444444,
                Longitude = 76.400277777778,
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

            double lat = input.Latitude.HasValue && input.Latitude.Value != 0 ? input.Latitude.Value : 30.326944444444;
            double lon = input.Longitude.HasValue && input.Longitude.Value != 0 ? input.Longitude.Value : 76.400277777778;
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
                if (input.Second < 0) { input.Second = 0; }
                if (input.Second > 59) { input.Second = 59; }
                var result = calc.CalculateKundli(
                    input.Day, input.Month, input.Year,
                    input.Hour, input.Minute,
                    lon, lat, tz, input.Second
                );
                input.Result = result;
                ViewBag.KundliChartHtml = _kundliDrawer.RenderHtml(result, "Kundli");
                AttachPublicSuite(input, result, lat, lon, tz);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("Kundli Calculation Error: " + ex);
                ModelState.AddModelError("", "Error calculating Kundli: " + ex.Message);
            }

            return View(input);
        }

        /// <summary>
        /// Public kundli: same life/planet graphs as the horoscope suite, plus Manglik highlight for every visitor.
        /// </summary>
        private void AttachPublicSuite(KundliViewModel input, KundliResult result, double lat, double lon, double tz)
        {
            var details = new KundliDetailsBuilder().Build(result);
            var mars = result.PlanetPositions == null ? null : result.PlanetPositions.FirstOrDefault(p =>
                string.Equals(p.Name, "Mars", StringComparison.OrdinalIgnoreCase)
                || string.Equals(p.Name, "Mangal", StringComparison.OrdinalIgnoreCase));
            var moon = result.PlanetPositions == null ? null : result.PlanetPositions.FirstOrDefault(p =>
                string.Equals(p.Name, "Moon", StringComparison.OrdinalIgnoreCase)
                || string.Equals(p.Name, "Chandra", StringComparison.OrdinalIgnoreCase));
            int lagnaHouse = mars == null ? 0 : mars.House;
            int chandraHouse = HouseFrom(moon, mars);
            bool lagnaManglik = lagnaHouse == 1 || lagnaHouse == 4 || lagnaHouse == 7 || lagnaHouse == 8 || lagnaHouse == 12;
            bool chandraManglik = chandraHouse == 1 || chandraHouse == 4 || chandraHouse == 7 || chandraHouse == 8 || chandraHouse == 12;
            details.IsManglik = lagnaManglik;

            var graha = new GrahaBalaResult();
            try
            {
                var yoga = CoreCalcAdapter.ComputeYogaBalPercents(new KundliWorkflowRequest
                {
                    Day = input.Day,
                    Month = input.Month,
                    Year = input.Year,
                    Hour = input.Hour,
                    Minute = input.Minute,
                    Second = input.Second,
                    Latitude = lat,
                    Longitude = lon,
                    TimezoneOffset = tz
                });
                if (yoga != null && yoga.HousePercent != null)
                {
                    for (int h = 1; h <= 12; h++)
                    {
                        graha.Bhavas.Add(new BhavaBalaRow { House = h, Percent = yoga.HousePercent[h] });
                    }
                }
                if (yoga != null && yoga.PlanetPercent != null)
                {
                    string[] names = { "", "", "Sun", "Moon", "Mars", "Mercury", "Jupiter", "Venus", "Saturn" };
                    for (int p = 2; p <= 8; p++)
                    {
                        graha.Planets.Add(new GrahaBalaPlanetRow
                        {
                            PlanetIndex = p,
                            Planet = names[p],
                            Percent = yoga.PlanetPercent[p]
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[Kundli.PublicSuite] " + ex.Message);
            }

            ViewBag.PublicSuiteGraphs = new KundliBasicInfoViewModel
            {
                Details = details,
                Calculation = result,
                Workflow = new KundliWorkflowResult
                {
                    Choice = "OPT_KUNDLI",
                    Calculation = result,
                    Details = details,
                    Ganit = new GanitChainResult { GrahaBala = graha }
                }
            };
            ViewBag.ManglikLagna = lagnaManglik;
            ViewBag.ManglikLagnaHouse = lagnaHouse;
            ViewBag.ManglikChandra = chandraManglik;
            ViewBag.ManglikChandraHouse = chandraHouse;
        }

        private static int HouseFrom(PlanetPosition fromBody, PlanetPosition body)
        {
            if (fromBody == null || body == null || fromBody.Rashi < 1 || body.Rashi < 1)
            {
                return 0;
            }
            return ((body.Rashi - fromBody.Rashi + 12) % 12) + 1;
        }

        /// <summary>
        /// Print-only HTML template (role-filtered). Used by browser Print and by Puppeteer.
        /// Role is read from Forms auth — never from query string.
        /// </summary>
        [HttpGet]
        public ActionResult Print(bool autoprint = false, bool inkSaver = false)
        {
            var birth = BirthDataSessionStore.Get(Session);
            if (birth == null || birth.Year < 1900)
                return RedirectToAction("KundliResult", "Home");

            var role = KundliSectionCatalog.ResolveRole(User);
            var workflow = KundliWorkflowCache.GetWorkflow(Session);
            // A4 report needs full DETAILED ganit (dasha, 16 vargas, ashtak, yogas) like the sample PDF.
            workflow = NirmalaHoroscopeReportFacade.EnsureWorkflow(birth, workflow, Session);

            var vm = _printAssembler.Build(User, birth, workflow, autoprint);
            vm.InkSaver = inkSaver;
            try
            {
                var report = NirmalaHoroscopeReportFacade.BuildReport(birth, workflow, inkSaver);
                NirmalaHoroscopeReportFacade.AttachA4Pages(vm, report, 96);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[Kundli.Print] NirmalaHoroscope: " + ex);
                vm.A4PagePngBase64 = new List<string>();
                vm.PageCount = 0;
            }
            return View(vm);
        }

        /// <summary>
        /// POST /Kundli/ExportPdf — A4 PDF via NirmalaHoroscope (primary). Puppeteer is fallback only.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ExportPdf(bool inkSaver = false)
        {
            var birth = BirthDataSessionStore.Get(Session);
            if (birth == null || birth.Year < 1900)
                return Json(new { success = false, message = "Save birth data and calculate Kundli first." });

            try
            {
                var workflow = NirmalaHoroscopeReportFacade.EnsureWorkflow(
                    birth, KundliWorkflowCache.GetWorkflow(Session), Session);

                var report = NirmalaHoroscopeReportFacade.BuildReport(birth, workflow, inkSaver);
                var bytes = NirmalaHoroscopeReportFacade.ToPdf(report, 110);
                var fileName = NirmalaHoroscopeReportFacade.SafeFileName(birth);
                // Do not keep PDF bytes in Session (multi-user memory); workflow cache is enough to rebuild.
                KundliWorkflowCache.ClearPdf(Session);
                return File(bytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[Kundli.ExportPdf] " + ex);
                if (_pdfClient.IsConfigured)
                {
                    string err;
                    var printUrl = Url.Action("Print", "Kundli", null, Request.Url.Scheme);
                    var cookie = Request.Headers["Cookie"] ?? "";
                    var bytes = _pdfClient.RenderPdf(printUrl, cookie, out err);
                    if (bytes != null && bytes.Length > 0)
                        return File(bytes, "application/pdf", NirmalaHoroscopeReportFacade.SafeFileName(birth));
                }
                return Json(new
                {
                    success = false,
                    message = "PDF failed: " + ex.Message + ". Opening print view.",
                    printUrl = Url.Action("Print", "Kundli", new { autoprint = true, inkSaver = inkSaver })
                });
            }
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
                    Latitude = 30.326944444444m,
                    Longitude = 76.400277777778m,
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
