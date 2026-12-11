using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using Core.Calculations;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Controllers
{
    /// <summary>
    /// Clean REST JSON API layer under /api/v1/* supporting both Forms Auth cookies and Bearer HS256 JWT tokens.
    /// </summary>
    public class PortalApiController : Controller
    {
        private readonly TierAccessService _tier = new TierAccessService();
        private readonly PanchangCacheService _panchangCache = new PanchangCacheService();
        private readonly MantraCatalogService _mantras = new MantraCatalogService();

        // GET /api/v1/panchang?date=2026-11-29&placeId=0&lat=28.6139&lon=77.2090&tz=5.5&placeName=New+Delhi
        [HttpGet]
        public JsonResult Panchang(string date = null, int? placeId = null, double? lat = null, double? lon = null, double? tz = null, string placeName = null)
        {
            try
            {
                DateTime day = DateTime.Today;
                DateTime parsed;
                if (!string.IsNullOrWhiteSpace(date) && DateTime.TryParse(date, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                    day = parsed.Date;

                PlaceModel loc = (placeId.HasValue || (lat.HasValue && lon.HasValue))
                    ? CoreCalcAdapter.ResolvePlaceOrDefault(placeId, lat, lon, placeName, tz)
                    : LocalizationService.GetSelectedLocation(HttpContext);

                var data = _panchangCache.GetOrCompute(day, loc);
                return Json(new { success = true, location = loc, panchang = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET /api/v1/mantras?day=Sunday
        [HttpGet]
        public JsonResult Mantras(string day = null)
        {
            var ds = _mantras.LoadDataset();
            var list = ds.mantras ?? new List<MantraItem>();
            if (!string.IsNullOrWhiteSpace(day))
            {
                list = list.Where(m => string.Equals(m.day, day.Trim(), StringComparison.OrdinalIgnoreCase)
                                    || string.Equals(m.day, "Any", StringComparison.OrdinalIgnoreCase)).ToList();
            }
            return Json(new
            {
                success = true,
                version = ds.version,
                todayDay = DateTime.Today.DayOfWeek.ToString(),
                mantras = list
            }, JsonRequestBehavior.AllowGet);
        }

        // POST /api/v1/location
        [HttpPost]
        public JsonResult Location(int? placeId, string placeName, double lat, double lon, double tz = 5.5)
        {
            var loc = CoreCalcAdapter.ResolvePlaceOrDefault(placeId, lat, lon, placeName, tz);
            double latDec = CoreCalcAdapter.NormalizeCoordinateToDecimal((double)loc.Latitude);
            double lonDec = CoreCalcAdapter.NormalizeCoordinateToDecimal((double)loc.Longitude);
            double tzDec = CoreCalcAdapter.ParseTimeZoneToDecimal(loc.TimeZone, 5.5);
            LocalizationService.SetSelectedLocation(HttpContext, loc.PlaceID, loc.PlaceName, latDec, lonDec, tzDec);
            return Json(new { success = true, placeId = loc.PlaceID, placeName = loc.PlaceName, lat = latDec, lon = lonDec, tz = tzDec });
        }

        // POST /api/v1/guest-trial
        [HttpPost]
        public JsonResult GuestTrial()
        {
            var token = _tier.ActivateGuestTrial(HttpContext);
            int limit = _tier.GetIntSetting("GuestDailyLimit", 3);
            return Json(new { success = true, guestToken = token, dailyLimit = limit, message = "Guest trial activated (" + limit + " free calculations today)." });
        }

        // POST /api/v1/auth/token
        [HttpPost]
        public JsonResult AuthToken(string username, string password)
        {
            var auth = new AuthService();
            var user = auth.ValidateUser(username, password);
            if (user == null)
            {
                Response.StatusCode = 401;
                return Json(new { success = false, message = "Invalid username or password." });
            }
            var token = JwtTokenService.IssueToken(user.Username, user.Roles, 24);
            _tier.LogAudit(user.UserId, user.Username, "API_JWT_ISSUED", "User", user.UserId.ToString(), null, Request.UserHostAddress);
            return Json(new { success = true, token = token, expiresInHours = 24, user = new { user.UserId, user.Username, user.DisplayName, user.Roles } });
        }

        // POST /api/v1/kundli
        [HttpPost]
        public JsonResult Kundli(string name, string gender, string birthDate, int hour = 12, int minute = 0, string placeName = "New Delhi", string country = "India", double lat = 28.6139, double lon = 77.2090, double tz = 5.5)
        {
            var access = _tier.ResolveCurrentUser(HttpContext);
            string limitMsg;
            if (!_tier.TryConsumeCalculationQuota(access, "KUNDLI", out limitMsg))
            {
                Response.StatusCode = 429;
                return Json(new { success = false, limitReached = true, message = limitMsg, upgradeUrl = "/Pricing" });
            }

            DateTime dt;
            if (!DateTime.TryParse(birthDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                dt = new DateTime(1990, 1, 1);

            var ctx = CoreCalcAdapter.CreateContext(name, gender, dt, hour, minute, placeName, country, lat, lon, tz);
            AstronomyFunctions.Basic_Astronomy_Calc(ctx);
            try
            {
                var chart = new NirmalaAstrology_Web.Services.KundliCalculator().CalculateKundli(
                    dt.Day, dt.Month, dt.Year, hour, minute, lon, lat, tz);
                NirmalaAstrology_Web.Services.PanchangCoreKundliMapper.ApplyToAstroContext(ctx, chart);
            }
            catch (Exception seedEx)
            {
                System.Diagnostics.Trace.WriteLine("[PortalApi.Kundli] PanchangCore seed: " + seedEx.Message);
            }
            HoroscopeChartsModule.PlanetsLongAndKundli_Printing_Janam_Patri(ctx);

            var planets = new List<object>();
            string[] names = { "", "Lagna", "Sun", "Moon", "Mars", "Mercury", "Jupiter", "Venus", "Saturn", "Rahu", "Ketu" };
            string[] rashis = { "", "Aries", "Taurus", "Gemini", "Cancer", "Leo", "Virgo", "Libra", "Scorpio", "Sagittarius", "Capricorn", "Aquarius", "Pisces" };
            for (int p = 1; p <= 10; p++)
            {
                int r = Math.Max(1, Math.Min(12, ctx.iRasi[p]));
                int lagR = Math.Max(1, Math.Min(12, ctx.iRasi[1]));
                int house = ((r - lagR + 12) % 12) + 1;
                planets.Add(new
                {
                    index = p,
                    planet = names[p],
                    longitude = Math.Round(ctx.dPlt[p], 4),
                    rashiNumber = r,
                    rashi = rashis[r],
                    house = house,
                    nakshatraNumber = ctx.NakNumber[p],
                    pada = ctx.NakCharan[p],
                    motion = ctx.sVakMar[p] ?? "Direct",
                    combust = ctx.sUdayAsta[p] ?? "Uday"
                });
            }

            var dashaGate = _tier.GateField(access, "Kundli", "dashas", () =>
            {
                ctx.Tx = "";
                DashasModule.DashasCalcAndPrinting(ctx);
                return ctx.Tx;
            }, "Upgrade to Jyotish Pro to unlock Vimshottari Dasha periods.");

            var vargaGate = _tier.GateField(access, "Kundli", "navamsa_vargas", () =>
            {
                ctx.Tx = "";
                HoroscopeChartsModule.Varg16KundaliesCalcAndPrinting(ctx);
                return ctx.Tx;
            }, "Upgrade to Jyotish Pro to unlock Navamsa & 16 Divisional Charts.");

            return Json(new
            {
                success = true,
                tier = access.TierCode,
                ayanamsa = Math.Round(ctx.dAyanamsa, 4),
                lagnaRashi = rashis[Math.Max(1, Math.Min(12, ctx.iRasi[1]))],
                moonRashi = rashis[Math.Max(1, Math.Min(12, ctx.iRasi[3]))],
                planets = planets,
                dashas = dashaGate,
                vargas = vargaGate
            });
        }

        // POST /api/v1/numerology
        [HttpPost]
        public JsonResult Numerology(string name, string birthDate)
        {
            var access = _tier.ResolveCurrentUser(HttpContext);
            string limitMsg;
            if (!_tier.TryConsumeCalculationQuota(access, "NUMEROLOGY", out limitMsg))
            {
                Response.StatusCode = 429;
                return Json(new { success = false, limitReached = true, message = limitMsg, upgradeUrl = "/Pricing" });
            }

            DateTime dt;
            if (!DateTime.TryParse(birthDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                dt = new DateTime(1990, 1, 1);

            var numRes = NumerologyEngine.Calculate(name ?? "Native", dt.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
            var pyramidGate = _tier.GateField(access, "Numerology", "pyramid_remedies", () => new
            {
                soulUrge = numRes.SoulUrgeNumber,
                compoundNumber = numRes.CompoundNumber,
                pyramidNumber = numRes.PyramidNumber,
                pyramidRows = numRes.PyramidRows,
                missingNumbers = numRes.MissingNumbers,
                advice = numRes.BirthAdvice
            }, "Upgrade to Jyotish Pro to unlock Name Pyramid & full Numerology remedies.");

            return Json(new
            {
                success = true,
                tier = access.TierCode,
                fullName = numRes.FullName,
                mulank = numRes.BirthNumber,
                bhagyank = numRes.LifePathNumber,
                nameNumber = numRes.NameNumber,
                compoundNumber = numRes.CompoundNumber,
                premiumDetails = pyramidGate
            });
        }

        // POST /api/v1/vastu
        [HttpPost]
        public JsonResult Vastu(string plotFacing, string plotShape, List<VastuRoomInput> rooms)
        {
            var access = _tier.ResolveCurrentUser(HttpContext);
            string limitMsg;
            if (!_tier.TryConsumeCalculationQuota(access, "VASTU", out limitMsg))
            {
                Response.StatusCode = 429;
                return Json(new { success = false, limitReached = true, message = limitMsg, upgradeUrl = "/Pricing" });
            }

            var report = VastuEngine.Evaluate(plotFacing, plotShape, rooms);
            bool unlockRemedies = _tier.IsFieldUnlocked(access, "Vastu", "remedies");
            var evals = report.Evaluations.Select(e => new
            {
                e.RoomType,
                e.RoomLabel,
                e.Direction,
                e.Status,
                e.Score,
                e.IdealDirections,
                e.BriefAdvice,
                detailedRemedy = unlockRemedies
                    ? TieredField<string>.Unlocked(e.DetailedRemedy)
                    : TieredField<string>.Locked("Upgrade to Jyotish Pro to unlock detailed Vastu remedies.")
            }).ToList();

            return Json(new
            {
                success = true,
                tier = access.TierCode,
                report.PlotFacing,
                report.PlotShape,
                report.OverallScore,
                report.Verdict,
                report.Summary,
                evaluations = evals
            });
        }

        // POST /api/v1/match
        [HttpPost]
        public JsonResult Match(string boyName, string boyDob, int boyHour, int boyMin, double boyLat, double boyLon,
                                string girlName, string girlDob, int girlHour, int girlMin, double girlLat, double girlLon)
        {
            var access = _tier.ResolveCurrentUser(HttpContext);
            string limitMsg;
            if (!_tier.TryConsumeCalculationQuota(access, "MATCH", out limitMsg))
            {
                Response.StatusCode = 429;
                return Json(new { success = false, limitReached = true, message = limitMsg, upgradeUrl = "/Pricing" });
            }

            DateTime bDt, gDt;
            if (!DateTime.TryParse(boyDob, CultureInfo.InvariantCulture, DateTimeStyles.None, out bDt)) bDt = new DateTime(1992, 5, 10);
            if (!DateTime.TryParse(girlDob, CultureInfo.InvariantCulture, DateTimeStyles.None, out gDt)) gDt = new DateTime(1994, 8, 15);

            var ctxM = CoreCalcAdapter.CreateContext(boyName ?? "Groom", "Male", bDt, boyHour, boyMin, "India", "India", boyLat == 0 ? 28.6139 : boyLat, boyLon == 0 ? 77.2090 : boyLon, 5.5);
            var ctxF = CoreCalcAdapter.CreateContext(girlName ?? "Bride", "Female", gDt, girlHour, girlMin, "India", "India", girlLat == 0 ? 28.6139 : girlLat, girlLon == 0 ? 77.2090 : girlLon, 5.5);
            AstronomyFunctions.Basic_Astronomy_Calc(ctxM);
            AstronomyFunctions.Basic_Astronomy_Calc(ctxF);
            try
            {
                var calc = new NirmalaAstrology_Web.Services.KundliCalculator();
                double bLat = boyLat == 0 ? 28.6139 : boyLat, bLon = boyLon == 0 ? 77.2090 : boyLon;
                double gLat = girlLat == 0 ? 28.6139 : girlLat, gLon = girlLon == 0 ? 77.2090 : girlLon;
                NirmalaAstrology_Web.Services.PanchangCoreKundliMapper.ApplyToAstroContext(ctxM,
                    calc.CalculateKundli(bDt.Day, bDt.Month, bDt.Year, boyHour, boyMin, bLon, bLat, 5.5));
                NirmalaAstrology_Web.Services.PanchangCoreKundliMapper.ApplyToAstroContext(ctxF,
                    calc.CalculateKundli(gDt.Day, gDt.Month, gDt.Year, girlHour, girlMin, gLon, gLat, 5.5));
            }
            catch (Exception seedEx)
            {
                System.Diagnostics.Trace.WriteLine("[PortalApi.Match] PanchangCore seed: " + seedEx.Message);
            }
            HoroscopeChartsModule.PlanetsLongAndKundli_Printing_Janam_Patri(ctxM);
            HoroscopeChartsModule.PlanetsLongAndKundli_Printing_Janam_Patri(ctxF);

            var detailsGate = _tier.GateField(access, "MatchMaking", "manglik_remedies", () => new
            {
                boyMarsHouse = ((ctxM.iRasi[4] - ctxM.iRasi[1] + 12) % 12) + 1,
                girlMarsHouse = ((ctxF.iRasi[4] - ctxF.iRasi[1] + 12) % 12) + 1,
                remedyAdvice = "Consult detailed Ashtakoot & Manglik cancellation table in full report."
            }, "Upgrade to Jyotish Pro to unlock detailed Manglik analysis & remedies.");

            return Json(new
            {
                success = true,
                tier = access.TierCode,
                boy = new { name = boyName, moonRashi = ctxM.iRasi[3], nakshatra = ctxM.NakNumber[3] },
                girl = new { name = girlName, moonRashi = ctxF.iRasi[3], nakshatra = ctxF.NakNumber[3] },
                premiumAnalysis = detailsGate
            });
        }

        // GET /api/v1/profiles
        [HttpGet]
        public JsonResult Profiles()
        {
            var access = _tier.ResolveCurrentUser(HttpContext);
            if (!access.IsAuthenticated || !access.UserId.HasValue)
            {
                Response.StatusCode = 401;
                return Json(new { success = false, message = "Authentication required." }, JsonRequestBehavior.AllowGet);
            }
            var list = _tier.GetUserProfiles(access.UserId.Value);
            return Json(new { success = true, maxAllowed = access.MaxSavedProfiles, profiles = list }, JsonRequestBehavior.AllowGet);
        }
    }
}
