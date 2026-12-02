using System;
using System.Linq;
using System.Web.Mvc;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Controllers
{
    public class PricingController : Controller
    {
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index(string reason = null)
        {
            var access = _tier.ResolveCurrentUser(HttpContext);
            var plans = _tier.GetAllPlans(true);
            ViewBag.Access = access;
            ViewBag.PaymentGatewayMode = _tier.GetSetting("PaymentGatewayMode", "ManualUpi");
            ViewBag.Reason = reason;
            return View(plans);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Subscribe(int planId, string gateway = "ManualUpi", string txnRef = null)
        {
            var access = _tier.ResolveCurrentUser(HttpContext);
            if (!access.IsAuthenticated || !access.UserId.HasValue)
            {
                TempData["ErrorMessage"] = "Please sign in or create a free account before subscribing to a plan.";
                return RedirectToAction("Login", "Auth", new { returnUrl = "/Pricing" });
            }

            var plan = _tier.GetAllPlans(true).FirstOrDefault(p => p.PlanId == planId);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Selected plan was not found.";
                return RedirectToAction("Index");
            }

            string refCode = string.IsNullOrWhiteSpace(txnRef)
                ? (gateway + "-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss"))
                : txnRef.Trim();

            _tier.ActivateSubscription(access.UserId.Value, plan.PlanId, refCode);
            _tier.LogAudit(access.UserId, access.Username, "SUBSCRIPTION_ACTIVATED", "Plan", plan.PlanCode,
                new { plan.PlanName, plan.PriceInr, gateway, refCode }, Request.UserHostAddress);

            TempData["SuccessMessage"] = "Congratulations! Your '" + plan.PlanName + "' plan is now active. Reference: " + refCode;
            return RedirectToAction("Index", "Account");
        }
    }
}
