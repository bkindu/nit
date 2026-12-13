using System;
using System.Globalization;
using System.Web.Mvc;
using System.Web.SessionState;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Repositories;
using NirmalaAstrology_Web.Services;
using NirmalaAstrology_Web.ViewModels;

namespace NirmalaAstrology_Web.Controllers
{
    [AdminAuthorize]
    [SessionState(SessionStateBehavior.Required)]
    public class BirthDataController : Controller
    {
        private readonly NativeRepository _natives = new NativeRepository();

        [HttpGet]
        public ActionResult Index(int? id, string report = null)
        {
            ViewBag.Title = "Birth Data";
            var model = new BirthDataViewModel();
            var loadedExisting = false;
            if (id.HasValue)
            {
                try
                {
                    var native = _natives.GetById(id.Value);
                    if (native != null)
                    {
                        model = FromNative(native);
                        model.AllowGeoAutofill = false;
                        loadedExisting = true;
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "The native record could not be loaded. Confirm tbl_native exists.";
                    System.Diagnostics.Trace.WriteLine("[BirthData.Index] " + ex.Message);
                }
            }
            else
            {
                var session = BirthDataSessionStore.Get(Session);
                if (session != null)
                {
                    model = FromSession(session);
                    model.AllowGeoAutofill = false;
                    loadedExisting = true;
                }
            }

            if (!loadedExisting)
            {
                model.ApplyNowClock(DateTime.Now);
                try
                {
                    var loc = LocalizationService.GetSelectedLocation(HttpContext);
                    if (loc != null) model.ApplyPlace(loc);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.WriteLine("[BirthData.Index loc] " + ex.Message);
                }
                model.AllowGeoAutofill = true;
            }

            // Desktop suite deep-link: /BirthData?report=DETAILED|MEDIUM|PRASHAN
            // Fresh form defaults to Prashan Kundli (ViewModel); query ?report= overrides.
            var choice = NormalizeReportChoice(report);
            if (!string.IsNullOrEmpty(choice))
                model.ReportChoice = choice;
            else if (string.IsNullOrWhiteSpace(model.ReportChoice))
                model.ReportChoice = "PRASHAN";

            if (string.IsNullOrWhiteSpace(model.Name))
                model.Name = "Native";

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(BirthDataViewModel model, string command)
        {
            ViewBag.Title = "Birth Data";
            if (!ModelState.IsValid)
                return View(model);

            var time = model.To24HourTime();
            var dob = model.DateOfBirth.GetValueOrDefault(DateTime.Today);
            var session = new BirthDataSessionModel
            {
                Name = model.Name,
                Gender = ExpandGender(model.Gender),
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
                ReportChoice = NormalizeReportChoice(model.ReportChoice) ?? "PRASHAN"
            };
            BirthDataSessionStore.Set(Session, session);
            KundliWorkflowCache.Clear(Session);

            if (model.SaveRecord || String.Equals(command, "save", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var native = ToNative(model, dob, time);
                    if (model.NativeId.HasValue && model.NativeId.Value > 0)
                    {
                        native.NativeId = model.NativeId.Value;
                        _natives.Update(native);
                        TempData["SuccessMessage"] = "Birth data updated.";
                    }
                    else
                    {
                        model.NativeId = _natives.Save(native);
                        TempData["SuccessMessage"] = "Birth data saved as native record #" + model.NativeId + ".";
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.WriteLine("[BirthData.Save] " + ex.Message);
                    TempData["ErrorMessage"] = "The record could not be saved. Run App_Data/04_tbl_native.sql on MySQL.";
                    return View(model);
                }
            }

            if (String.Equals(command, "match", StringComparison.OrdinalIgnoreCase)
                || String.Equals(session.ReportChoice, "MATCH_MAKING", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Index", "MatchMaking");
            if (String.Equals(command, "numerology", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Index", "Numerology");
            if (String.Equals(command, "lalkitab", StringComparison.OrdinalIgnoreCase)
                || String.Equals(session.ReportChoice, "LALKITAB", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Index", "LalKitab");
            if (String.Equals(command, "varshphal", StringComparison.OrdinalIgnoreCase)
                || String.Equals(session.ReportChoice, "VARSHPHAL", StringComparison.OrdinalIgnoreCase)
                || String.Equals(session.ReportChoice, "VARSH", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Index", "VarshPhal");

            // Screen 1 — Detailed / Medium / Prashan kundli result dashboard.
            return RedirectToAction("BasicInfo");
        }

        /// <summary>
        /// Screen 1 — birth + panchang + planet summary (desktop Prn_HoroPanchang order).
        /// Print → Report/KundliPreview (full MEDIUM/DETAILED PDF).
        /// </summary>
        [HttpGet]
        public ActionResult BasicInfo()
        {
            ViewBag.Title = "Horoscope — Basic Information";
            var birth = BirthDataSessionStore.Get(Session);
            if (birth == null || birth.Year < 1)
            {
                TempData["ErrorMessage"] = "Enter birth data first, then generate the kundli.";
                return RedirectToAction("Index");
            }

            var choice = string.IsNullOrWhiteSpace(birth.ReportChoice) ? "DETAILED" : birth.ReportChoice.Trim().ToUpperInvariant();
            if (choice != "MEDIUM" && choice != "DETAILED" && choice != "PRASHAN" && choice != "KUNDALI")
                choice = "DETAILED";

            KundliWorkflowResult workflow = null;
            try
            {
                var cached = KundliWorkflowCache.GetWorkflow(Session);
                if (cached != null
                    && string.Equals(cached.Choice, choice, StringComparison.OrdinalIgnoreCase))
                {
                    workflow = cached;
                }
                else
                {
                    // DETAILED/MEDIUM need full ganit; PRASHAN/KUNDALI map to DETAILED-style page-1 + chart data.
                    var runChoice = (choice == "MEDIUM") ? "MEDIUM" : "DETAILED";
                    if (choice == "PRASHAN" || choice == "KUNDALI")
                        runChoice = "DETAILED";
                    var scriptPath = Server.MapPath("~/Scripts/Custom/kundli-reference-engine.js");
                    workflow = new KundliWorkflowService(scriptPath).Generate(runChoice, new KundliWorkflowRequest
                    {
                        Day = birth.Day,
                        Month = birth.Month,
                        Year = birth.Year,
                        Hour = birth.Hours,
                        Minute = birth.Minutes,
                        Second = birth.Seconds,
                        Latitude = birth.Latitude,
                        Longitude = birth.Longitude,
                        // Decimal hours (5.5) or packed (5.30) — calculator normalizes both
                        TimezoneOffset = CoreCalcAdapter.NormalizeTimeZoneToDecimal(birth.Timezone == 0 ? 5.5 : birth.Timezone)
                    });
                    // Preserve user's report label on session for PDF builder.
                    if (!string.Equals(workflow.Choice, choice, StringComparison.OrdinalIgnoreCase)
                        && (choice == "PRASHAN" || choice == "KUNDALI"))
                    {
                        workflow.Choice = choice;
                    }
                    KundliWorkflowCache.Store(Session, workflow);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[BirthData.BasicInfo] " + ex);
                TempData["ErrorMessage"] = "Astronomy calculation failed. Check date, time and place.";
                return RedirectToAction("Index", new { report = choice });
            }

            var vm = new KundliBasicInfoViewModel
            {
                Birth = birth,
                ReportChoice = choice,
                Workflow = workflow,
                Details = workflow != null ? workflow.Details : null,
                Calculation = workflow != null ? workflow.Calculation : null
            };
            return View(vm);
        }

        private static string NormalizeReportChoice(string report)
        {
            if (string.IsNullOrWhiteSpace(report)) return null;
            var c = report.Trim().ToUpperInvariant();
            if (c == "DETAILED" || c == "MEDIUM" || c == "PRASHAN" || c == "KUNDALI" || c == "OPT_KUNDLI" || c == "MATCH_MAKING" || c == "LALKITAB" || c == "VARSHPHAL")
                return c;
            if (c == "DETAIL" || c == "DETAILED_HOROSCOPE") return "DETAILED";
            if (c == "MED") return "MEDIUM";
            if (c == "VARSH" || c == "VARSH_PHAL" || c == "VARSHPHAL_HOROSCOPE") return "VARSHPHAL";
            return null;
        }

        private static string ExpandGender(string gender)
        {
            if (String.IsNullOrWhiteSpace(gender)) return "Male";
            var code = gender.Trim().Substring(0, 1).ToUpperInvariant();
            return code == "F" ? "Female" : (code == "O" ? "Other" : "Male");
        }

        private static BirthDataViewModel FromSession(BirthDataSessionModel session)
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
                Gender = String.IsNullOrWhiteSpace(session.Gender) ? "M" : session.Gender.Substring(0, 1).ToUpperInvariant(),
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
                Timezone = session.Timezone,
                ReportChoice = session.ReportChoice
            };
        }

        private static BirthDataViewModel FromNative(NativeRecordModel native)
        {
            var time = native.BirthTime.GetValueOrDefault(new TimeSpan(7, 47, 0));
            var hour24 = time.Hours;
            var meridiem = hour24 >= 12 ? "PM" : "AM";
            var hour12 = hour24 % 12;
            if (hour12 == 0) hour12 = 12;
            return new BirthDataViewModel
            {
                NativeId = native.NativeId,
                Name = native.NativeName,
                NickName = native.NickName,
                FatherName = native.FatherName,
                Gender = native.Gender,
                DateOfBirth = native.BirthDate,
                Hour = hour12,
                Minute = time.Minutes,
                Second = time.Seconds,
                Meridiem = meridiem,
                PlaceId = native.PlaceId,
                PlaceName = native.BirthPlace,
                CountryName = native.CountryName,
                Latitude = native.Latitude,
                Longitude = native.Longitude,
                Timezone = native.TimeZone.HasValue ? Convert.ToDouble(native.TimeZone.Value) : 5.5,
                Address = native.AddressText,
                Remarks = native.Remarks,
                SaveRecord = true
            };
        }

        private static NativeRecordModel ToNative(BirthDataViewModel model, DateTime dob, TimeSpan time)
        {
            return new NativeRecordModel
            {
                NativeName = model.Name,
                Gender = model.Gender,
                BirthDate = dob,
                BirthDateText = dob.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                BirthTime = time,
                BirthTimeText = time.ToString(@"hh\:mm\:ss"),
                BirthPlace = model.PlaceName,
                CountryName = model.CountryName,
                PlaceId = model.PlaceId,
                Latitude = model.Latitude,
                Longitude = model.Longitude,
                TimeZone = Convert.ToDecimal(model.Timezone),
                NickName = model.NickName,
                FatherName = model.FatherName,
                AddressText = model.Address,
                Remarks = model.Remarks
            };
        }
    }
}
