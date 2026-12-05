using System.Text;
using System.Web.Hosting;
using System.Web.Mvc;
using NirmalaAstrology_Web.Filters;
using NirmalaAstrology_Web.Models.Reports;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class ReportsController : Controller
    {
        private readonly AdminReportService _reports = new AdminReportService();
        private readonly AdminMasterService _masters = new AdminMasterService();
        private readonly TierAccessService _tier = new TierAccessService();

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Uploads = _masters.GetUploadHistory(50);
            ViewBag.Charts = _masters.SearchChartSummaries(null, 1, 30).Items;
            return View();
        }

        [HttpGet]
        public ActionResult Pdf(string type, int? id = null, string q = null)
        {
            var doc = BuildDoc(type, id, q);
            string letterhead = HostingEnvironment.MapPath("~/Images/Indu_Visiting_LetterHead.png");
            var bytes = _reports.RenderPdf(doc, letterhead);
            string name = (doc.Title ?? "report").Replace(' ', '_') + ".pdf";
            return File(bytes, "application/pdf", name);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Email(string type, int? id, string q, string toEmail, string ccEmail, string subject)
        {
            var actor = _tier.ResolveCurrentUser(HttpContext);
            var doc = BuildDoc(type, id, q);
            if (string.IsNullOrWhiteSpace(subject))
                subject = doc.Title ?? "Nirmala Astrology Report";

            var html = new StringBuilder();
            html.Append("<h2>").Append(System.Web.HttpUtility.HtmlEncode(doc.Title)).Append("</h2>");
            if (!string.IsNullOrWhiteSpace(doc.Subtitle))
                html.Append("<p>").Append(System.Web.HttpUtility.HtmlEncode(doc.Subtitle)).Append("</p>");
            foreach (var s in doc.Sections ?? new System.Collections.Generic.List<ReportSection>())
            {
                html.Append("<h3>").Append(System.Web.HttpUtility.HtmlEncode(s.Heading)).Append("</h3>");
                foreach (var p in s.Paragraphs ?? new System.Collections.Generic.List<string>())
                    html.Append("<pre style='white-space:pre-wrap;font-family:Segoe UI,Arial,sans-serif'>")
                        .Append(System.Web.HttpUtility.HtmlEncode(p)).Append("</pre>");
            }

            string err;
            bool ok = _reports.SendReportEmail(toEmail, ccEmail, subject, html.ToString(), type, actor.UserId, out err);
            TempData[ok ? "SuccessMessage" : "ErrorMessage"] = ok
                ? "Email queued/sent to " + toEmail + "."
                : (err ?? "Email failed.");
            return RedirectToAction("Index");
        }

        private OfficialReportDocument BuildDoc(string type, int? id, string q)
        {
            switch ((type ?? "").Trim().ToLowerInvariant())
            {
                case "remedies": return _reports.BuildRemediesReport(q);
                case "mantras": return _reports.BuildMantrasReport(q);
                case "chart":
                case "chartsummary":
                    return _reports.BuildChartSummaryReport(id.GetValueOrDefault());
                case "phaladesh": return _reports.BuildPhaladeshTemplate(id);
                case "activity":
                case "uploads":
                default:
                    return _reports.BuildUserActivityReport();
            }
        }
    }
}
