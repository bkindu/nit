using System.Web.Mvc;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class UsersController : Controller
    {
        private readonly AuthService _auth = new AuthService();
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index(string q = null)
        {
            ViewBag.Query = q ?? "";
            var users = _auth.GetAllUsers(q);
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AssignRole(int userId, string roleCode)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            _auth.SetUserPrimaryRole(userId, roleCode);
            _tier.LogAudit(actor.UserId, actor.Username, "USER_ROLE_CHANGED", "User", userId.ToString(), new { roleCode }, Request.UserHostAddress);
            TempData["SuccessMessage"] = "Updated role for user #" + userId + " to " + roleCode + ".";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleActive(int userId, bool isActive)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            _auth.SetUserActive(userId, isActive);
            _tier.LogAudit(actor.UserId, actor.Username, "USER_STATUS_CHANGED", "User", userId.ToString(), new { isActive }, Request.UserHostAddress);
            TempData["SuccessMessage"] = "Updated status for user #" + userId + ".";
            return RedirectToAction("Index");
        }
    }
}
