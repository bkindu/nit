using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Mvc;
using MySql.Data.MySqlClient;
using NirmalaAstrology_Web.DAL;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class PlansController : Controller
    {
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index()
        {
            var plans = _tier.GetAllPlans(false);
            var subs = new List<object>();
            try
            {
                using (var db = new DatabaseHelper())
                {
                    var dt = db.ExecuteDataTable(@"SELECT s.subscription_id, u.username, p.plan_name, s.status, s.start_utc, s.end_utc, s.gateway_ref
FROM tbl_subscription s
INNER JOIN tbl_app_user u ON u.user_id = s.user_id
INNER JOIN tbl_plan p ON p.plan_id = s.plan_id
ORDER BY s.subscription_id DESC LIMIT 50");
                    ViewBag.SubscriptionsTable = dt;
                }
            }
            catch { ViewBag.SubscriptionsTable = new DataTable(); }
            return View(plans);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdatePlan(int planId, string planName, decimal priceInr, int durationDays, int dailyCalcLimit, int maxSavedProfiles, bool allowPdfExport, bool isActive)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery(@"UPDATE tbl_plan SET
  plan_name=@N, price_inr=@P, duration_days=@D, daily_calc_limit=@DL, max_saved_profiles=@MP, allow_pdf_export=@PDF, is_active=@A
WHERE plan_id=@Id",
                    new MySqlParameter("@N", planName),
                    new MySqlParameter("@P", priceInr),
                    new MySqlParameter("@D", durationDays),
                    new MySqlParameter("@DL", dailyCalcLimit),
                    new MySqlParameter("@MP", maxSavedProfiles),
                    new MySqlParameter("@PDF", allowPdfExport ? 1 : 0),
                    new MySqlParameter("@A", isActive ? 1 : 0),
                    new MySqlParameter("@Id", planId));
            }
            _tier.LogAudit(actor.UserId, actor.Username, "PLAN_UPDATED", "Plan", planId.ToString(), new { planName, priceInr }, Request.UserHostAddress);
            TempData["SuccessMessage"] = "Updated plan '" + planName + "'.";
            return RedirectToAction("Index");
        }
    }
}
