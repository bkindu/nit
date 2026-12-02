using System.Web.Mvc;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class SettingsController : Controller
    {
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index()
        {
            var settings = _tier.GetAllSettings();
            return View(settings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(string[] keys, string[] values)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            if (keys != null && values != null)
            {
                int count = keys.Length < values.Length ? keys.Length : values.Length;
                for (int i = 0; i < count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(keys[i]))
                        _tier.SaveSetting(keys[i], values[i] ?? "");
                }
                _tier.LogAudit(actor.UserId, actor.Username, "SETTINGS_UPDATED", "PortalSetting", "bulk", new { count }, Request.UserHostAddress);
                TempData["SuccessMessage"] = "Saved " + count + " portal settings.";
            }
            return RedirectToAction("Index");
        }
    }
}
