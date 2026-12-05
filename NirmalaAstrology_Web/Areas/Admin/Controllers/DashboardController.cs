using System.Collections.Generic;
using System.Web.Mvc;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class DashboardController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Title = "Admin Dashboard";
            ViewBag.Reports = new ReportAccessService().GetAll();
            ViewBag.UserName = User.Identity.Name;
            var tier = new TierAccessService();
            ViewBag.RecentAudits = tier.GetRecentAuditLogs(null, 10);

            int totalUsers = 0, activeSubs = 0, todayCalcs = 0, totalProfiles = 0, totalPlaces = 0, totalArticles = 0;
            try
            {
                using (var db = new DAL.DatabaseHelper())
                {
                    totalUsers = System.Convert.ToInt32(db.ExecuteScalar("SELECT COUNT(*) FROM tbl_app_user") ?? 0);
                    activeSubs = System.Convert.ToInt32(db.ExecuteScalar("SELECT COUNT(*) FROM tbl_subscription WHERE status='Active'") ?? 0);
                    todayCalcs = System.Convert.ToInt32(db.ExecuteScalar("SELECT COALESCE(SUM(hit_count),0) FROM tbl_usage_counter WHERE usage_date=CURDATE()") ?? 0);
                    totalProfiles = System.Convert.ToInt32(db.ExecuteScalar("SELECT COUNT(*) FROM tbl_user_profile") ?? 0);
                    totalPlaces = System.Convert.ToInt32(db.ExecuteScalar("SELECT COUNT(*) FROM tbl_place") ?? 0);
                    totalArticles = System.Convert.ToInt32(db.ExecuteScalar("SELECT COUNT(*) FROM tbl_article") ?? 0);
                }
            }
            catch { }
            ViewBag.TotalUsers = totalUsers;
            ViewBag.ActiveSubs = activeSubs;
            ViewBag.TodayCalcs = todayCalcs;
            ViewBag.TotalProfiles = totalProfiles;
            ViewBag.TotalPlaces = totalPlaces;
            ViewBag.TotalArticles = totalArticles;

            // New appointments (actionable = PendingApproval)
            int pendingApproval = 0, pendingPayment = 0;
            IList<AppointmentRecord> recentPending = new List<AppointmentRecord>();
            try
            {
                var appt = new AppointmentService();
                recentPending = appt.SearchAdmin(AppointmentStatuses.PendingApproval, null, 1, 5, out pendingApproval);
                appt.SearchAdmin(AppointmentStatuses.PendingPayment, null, 1, 1, out pendingPayment);
            }
            catch { }
            ViewBag.PendingAppointments = pendingApproval;
            ViewBag.PendingPaymentAppointments = pendingPayment;
            ViewBag.RecentAppointments = recentPending;

            return View();
        }

        /// <summary>
        /// Sends a branded test email. Requires App_Data/smtp.local.config with mailbox password.
        /// Example: /Admin/Dashboard/SendTestEmail?to=user@example.com
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendTestEmail(string to)
        {
            var target = string.IsNullOrWhiteSpace(to) ? "kumarbirinder@gmail.com" : to.Trim();
            var body = EmailService.WrapHtml(
                "Email template test",
                "<p>This is a test message from the Nirmala Astrology web application.</p>"
                + "<p>If you received this, SMTP branding and delivery are working.</p>"
                + "<ul>"
                + "<li>Short Kundli / Numerology PDFs are <strong>FREE</strong> (no payment).</li>"
                + "<li>Appointments and Detailed reports remain paid / admin workflows.</li>"
                + "</ul>");
            string error;
            var ok = new EmailService().TrySend(target, "Nirmala Test", "Nirmala Astrology — email template test", body, out error);
            TempData[ok ? "SuccessMessage" : "ErrorMessage"] = ok
                ? ("Test email sent to " + target + ".")
                : ("Test email failed: " + (error ?? "unknown error"));
            return RedirectToAction("Index");
        }
    }
}
