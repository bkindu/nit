using System.IO;
using System.Web.Mvc;
using Newtonsoft.Json;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Controllers
{
    /// <summary>
    /// Desktop VB validation API (JWT session token — not Forms cookie).
    /// POST /api/desktop/validate-user
    /// </summary>
    public class DesktopApiController : Controller
    {
        private readonly DesktopAuthService _desktop = new DesktopAuthService();

        [HttpPost]
        public ActionResult ValidateUser()
        {
            var request = BindRequest();
            var result = _desktop.Validate(request, Request.UserHostAddress);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        private DesktopValidateRequest BindRequest()
        {
            var req = new DesktopValidateRequest();
            var ct = (Request.ContentType ?? "").ToLowerInvariant();
            if (ct.Contains("application/json"))
            {
                Request.InputStream.Position = 0;
                using (var sr = new StreamReader(Request.InputStream))
                {
                    var raw = sr.ReadToEnd();
                    if (!string.IsNullOrWhiteSpace(raw))
                    {
                        try
                        {
                            req = JsonConvert.DeserializeObject<DesktopValidateRequest>(raw) ?? req;
                        }
                        catch
                        {
                            // fall through to form
                        }
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(req.Username))
                req.Username = Request["username"] ?? Request["Username"];
            if (string.IsNullOrWhiteSpace(req.Password))
                req.Password = Request["password"] ?? Request["Password"];
            if (string.IsNullOrWhiteSpace(req.LicenceKey))
                req.LicenceKey = Request["licenceKey"] ?? Request["LicenceKey"] ?? Request["licenseKey"];
            if (string.IsNullOrWhiteSpace(req.DeviceId))
                req.DeviceId = Request["deviceId"] ?? Request["DeviceId"];
            return req;
        }
    }
}
