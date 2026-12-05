using System;
using System.Globalization;
using System.Web;
using System.Web.Mvc;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class UsersController : Controller
    {
        private readonly AuthService _auth = new AuthService();
        private readonly AdminMasterService _masters = new AdminMasterService();
        private readonly AdminBulkUploadService _bulk = new AdminBulkUploadService();
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index(string q = null)
        {
            ViewBag.Query = q ?? "";
            var users = _auth.GetAllUsers(q);
            // Enrich licence fields for display
            foreach (var u in users)
            {
                var full = _masters.GetUserAdmin(u.UserId);
                if (full == null) continue;
                u.LicenceKey = full.LicenceKey;
                u.LicenceExpiresAt = full.LicenceExpiresAt;
                u.DeviceIdLast = full.DeviceIdLast;
            }
            return View(users);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(string username, string password, string displayName, string email, string mobile,
            string roleCode, string licenceKey, string licenceExpiresAt, string isActive)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            bool active = string.Equals(isActive, "true", StringComparison.OrdinalIgnoreCase)
                || string.Equals(isActive, "on", StringComparison.OrdinalIgnoreCase)
                || string.Equals(isActive, "1", StringComparison.OrdinalIgnoreCase);
            DateTime? exp = null;
            DateTime parsed;
            if (!string.IsNullOrWhiteSpace(licenceExpiresAt)
                && DateTime.TryParse(licenceExpiresAt, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out parsed))
                exp = parsed;

            string error;
            int id = _masters.CreateAdminUser(username, password, displayName, email, mobile, roleCode, licenceKey, exp, active, out error);
            if (id <= 0)
            {
                TempData["ErrorMessage"] = error ?? "Could not create user.";
                return View();
            }
            _tier.LogAudit(actor.UserId, actor.Username, "USER_CREATED", "User", id.ToString(), new { username, roleCode }, Request.UserHostAddress);
            TempData["SuccessMessage"] = "Created user #" + id + " (" + username + ").";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var user = _masters.GetUserAdmin(id);
            if (user == null) return HttpNotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int userId, string displayName, string email, string mobile, string roleCode,
            string licenceKey, string licenceExpiresAt, string newPassword, string isActive)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            bool active = string.Equals(isActive, "true", StringComparison.OrdinalIgnoreCase)
                || string.Equals(isActive, "on", StringComparison.OrdinalIgnoreCase)
                || string.Equals(isActive, "1", StringComparison.OrdinalIgnoreCase);
            string err;
            _auth.UpdateProfile(userId, displayName, email, mobile, out err);
            _auth.SetUserPrimaryRole(userId, roleCode);
            _auth.SetUserActive(userId, active);
            _masters.UpdateLicence(userId, licenceKey, licenceExpiresAt, actor.UserId);
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                string perr;
                if (!_auth.SetPassword(userId, newPassword, out perr))
                {
                    TempData["ErrorMessage"] = perr ?? "Password update failed.";
                    return RedirectToAction("Edit", new { id = userId });
                }
            }
            _tier.LogAudit(actor.UserId, actor.Username, "USER_UPDATED", "User", userId.ToString(), new { roleCode, isActive = active }, Request.UserHostAddress);
            TempData["SuccessMessage"] = "Updated user #" + userId + ".";
            return RedirectToAction("Index");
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

        [HttpGet]
        public ActionResult Template()
        {
            return File(_bulk.BuildTemplateCsv("user"), "text/csv", "users_template.csv");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BulkUpload(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength <= 0)
            {
                TempData["ErrorMessage"] = "Choose a CSV or XLSX file.";
                return RedirectToAction("Index");
            }
            var actor = _tier.ResolveCurrentUser(HttpContext);
            var result = _bulk.ProcessUpload(file.InputStream, file.FileName, "user", actor.UserId);
            TempData["SuccessMessage"] = string.Format(
                "Bulk user upload #{0}: inserted={1}, updated={2}, skipped={3}, failed={4}",
                result.BatchId, result.Inserted, result.Updated, result.Skipped, result.Failed);
            return RedirectToAction("Index");
        }
    }
}
