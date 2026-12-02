using System.Web.Mvc;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Repositories;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class MasterDataController : Controller
    {
        private readonly PlaceRepository _places = new PlaceRepository();
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index(string q = null)
        {
            ViewBag.Query = q ?? "";
            var list = string.IsNullOrWhiteSpace(q) ? _places.GetAllPlaces(100) : _places.SearchPlaces(q);
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddPlace(string placeName, string countryName, decimal latitude, decimal longitude, string timeZone, string smtCorr)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            if (string.IsNullOrWhiteSpace(placeName))
            {
                TempData["ErrorMessage"] = "Place name is required.";
                return RedirectToAction("Index");
            }
            int id = _places.InsertPlace(new PlaceModel
            {
                PlaceName = placeName.Trim(),
                CountryName = string.IsNullOrWhiteSpace(countryName) ? "India" : countryName.Trim(),
                Latitude = latitude,
                Longitude = longitude,
                TimeZone = string.IsNullOrWhiteSpace(timeZone) ? "5.30" : timeZone.Trim(),
                SMTCorr = string.IsNullOrWhiteSpace(smtCorr) ? "N" : smtCorr.Trim()
            });
            _tier.LogAudit(actor.UserId, actor.Username, "PLACE_ADDED", "Place", id.ToString(), new { placeName, countryName }, Request.UserHostAddress);
            TempData["SuccessMessage"] = "Added place '" + placeName + "' to Atlas (ID #" + id + ").";
            return RedirectToAction("Index", new { q = placeName });
        }
    }
}
