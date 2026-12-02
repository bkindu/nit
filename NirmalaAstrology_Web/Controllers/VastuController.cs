using System.Collections.Generic;
using System.Web.Mvc;
using Core.Calculations;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Controllers
{
    public class VastuController : Controller
    {
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index()
        {
            var access = _tier.ResolveCurrentUser(HttpContext);
            ViewBag.UnlockRemedies = _tier.IsFieldUnlocked(access, "Vastu", "remedies");
            ViewBag.Directions = VastuEngine.AllDirections();
            ViewBag.RoomTypes = VastuEngine.RoomTypes();
            var sample = VastuEngine.Evaluate("E", "Rectangular", new[]
            {
                new VastuRoomInput { RoomType = "Entrance", Direction = "NE" },
                new VastuRoomInput { RoomType = "Kitchen", Direction = "SE" },
                new VastuRoomInput { RoomType = "MasterBedroom", Direction = "SW" },
                new VastuRoomInput { RoomType = "Pooja", Direction = "NE" },
                new VastuRoomInput { RoomType = "Toilet", Direction = "NW" }
            });
            return View(sample);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(string plotFacing, string plotShape, string[] roomTypes, string[] roomDirections)
        {
            var access = _tier.ResolveCurrentUser(HttpContext);
            string limitMsg;
            if (!_tier.TryConsumeCalculationQuota(access, "VASTU", out limitMsg))
            {
                TempData["ErrorMessage"] = limitMsg;
                return RedirectToAction("Index", "Pricing");
            }

            var inputs = new List<VastuRoomInput>();
            if (roomTypes != null && roomDirections != null)
            {
                int count = roomTypes.Length < roomDirections.Length ? roomTypes.Length : roomDirections.Length;
                for (int i = 0; i < count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(roomTypes[i]))
                        inputs.Add(new VastuRoomInput { RoomType = roomTypes[i], Direction = roomDirections[i] });
                }
            }

            var report = VastuEngine.Evaluate(plotFacing, plotShape, inputs);
            bool unlockRemedies = _tier.IsFieldUnlocked(access, "Vastu", "remedies");
            if (!unlockRemedies)
            {
                foreach (var ev in report.Evaluations)
                    ev.DetailedRemedy = null; // Server-side strip for non-paid users
            }

            ViewBag.UnlockRemedies = unlockRemedies;
            ViewBag.Directions = VastuEngine.AllDirections();
            ViewBag.RoomTypes = VastuEngine.RoomTypes();
            return View(report);
        }
    }
}
