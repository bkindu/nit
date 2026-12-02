using System;
using System.Web.Mvc;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Filters
{
    /// <summary>
    /// Enforces daily calculation quota for Guest/Free users via tbl_usage_counter.
    /// Paid subscribers and Admins bypass quota limits cleanly.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public sealed class UsageRateLimitAttribute : ActionFilterAttribute
    {
        public string ModuleCode { get; set; }

        public UsageRateLimitAttribute(string moduleCode = "GENERAL")
        {
            ModuleCode = moduleCode;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext == null || filterContext.HttpContext == null) return;
            var svc = new TierAccessService();
            var user = svc.ResolveCurrentUser(filterContext.HttpContext);
            string limitMsg;
            if (!svc.TryConsumeCalculationQuota(user, ModuleCode, out limitMsg))
            {
                if (filterContext.HttpContext.Request.IsAjaxRequest() ||
                    (filterContext.HttpContext.Request.RawUrl ?? "").StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
                {
                    filterContext.HttpContext.Response.StatusCode = 429;
                    filterContext.Result = new JsonResult
                    {
                        Data = new { success = false, limitReached = true, message = limitMsg, upgradeUrl = "/Pricing" },
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet
                    };
                }
                else
                {
                    filterContext.Controller.TempData["ErrorMessage"] = limitMsg;
                    filterContext.Result = new RedirectResult("/Pricing?reason=limit");
                }
                return;
            }
            base.OnActionExecuting(filterContext);
        }
    }
}
