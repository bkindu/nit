using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using MySql.Data.MySqlClient;
using NirmalaAstrology_Web.DAL;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Models.Reports;
using NirmalaAstrology_Web.Services.Reports;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace NirmalaAstrology_Web.Services
{
    public sealed class AdminReportService
    {
        private readonly AdminMasterService _masters = new AdminMasterService();
        private readonly EmailService _email = new EmailService();

        public OfficialReportDocument BuildRemediesReport(string q)
        {
            var page = _masters.SearchRemedies(q, "active", 1, 500);
            var doc = new OfficialReportDocument
            {
                Title = "Remedies Catalog",
                Subtitle = "Admin export",
                ReportType = "Remedies",
                Sections = new List<ReportSection>()
            };
            var sb = new StringBuilder();
            foreach (var r in page.Items)
            {
                sb.AppendLine(r.Title + " (" + (r.PlanetOrProblem ?? "") + ")");
                sb.AppendLine(r.Description ?? "");
                if (!string.IsNullOrWhiteSpace(r.ProcedureText))
                    sb.AppendLine("Procedure: " + r.ProcedureText);
                sb.AppendLine();
            }
            doc.Sections.Add(SectionFromText("Remedies", sb.ToString()));
            return doc;
        }

        public OfficialReportDocument BuildMantrasReport(string q)
        {
            var page = _masters.SearchMantras(q, "active", 1, 500);
            var doc = new OfficialReportDocument
            {
                Title = "Mantras Catalog",
                Subtitle = "Admin export",
                ReportType = "Mantras",
                Sections = new List<ReportSection>()
            };
            var sb = new StringBuilder();
            foreach (var m in page.Items)
            {
                sb.AppendLine(m.Title + " — " + m.Deity + " (" + m.DayName + ")");
                sb.AppendLine(m.Sanskrit ?? "");
                if (!string.IsNullOrWhiteSpace(m.Meaning)) sb.AppendLine(m.Meaning);
                sb.AppendLine();
            }
            doc.Sections.Add(SectionFromText("Mantras", sb.ToString()));
            return doc;
        }

        public OfficialReportDocument BuildChartSummaryReport(int summaryId)
        {
            var c = _masters.GetChartSummary(summaryId);
            var doc = new OfficialReportDocument
            {
                Title = "Birth Chart Summary",
                Subtitle = c != null ? c.ClientName : "Not found",
                ReportType = "ChartSummary",
                Sections = new List<ReportSection>()
            };
            if (c == null)
            {
                doc.Sections.Add(SectionFromText("Error", "Chart summary not found."));
                return doc;
            }
            var sb = new StringBuilder();
            sb.AppendLine("Name: " + c.ClientName);
            sb.AppendLine("Birth: " + c.BirthDate.ToString("dd MMM yyyy")
                + (c.BirthTime.HasValue ? " " + c.BirthTime.Value.ToString(@"hh\:mm") : ""));
            sb.AppendLine("Place: " + (c.PlaceText ?? ""));
            sb.AppendLine("Lagna: " + (c.LagnaText ?? ""));
            sb.AppendLine("Moon: " + (c.MoonText ?? ""));
            sb.AppendLine("Sun: " + (c.SunText ?? ""));
            sb.AppendLine();
            sb.AppendLine("Highlights:");
            sb.AppendLine(c.HighlightsJson ?? "(none)");
            doc.Sections.Add(SectionFromText("Summary", sb.ToString()));
            return doc;
        }

        public OfficialReportDocument BuildPhaladeshTemplate(int? summaryId)
        {
            var doc = new OfficialReportDocument
            {
                Title = "Phaladesh (Template)",
                Subtitle = "Assembled from Remedies / Mantras / Chart Summary — not full VB engine",
                ReportType = "Phaladesh",
                Sections = new List<ReportSection>()
            };

            if (summaryId.HasValue)
            {
                var chart = BuildChartSummaryReport(summaryId.Value);
                if (chart.Sections != null && chart.Sections.Count > 0)
                    doc.Sections.Add(chart.Sections[0]);
            }

            var remedies = _masters.SearchRemedies(null, "active", 1, 20);
            var rsb = new StringBuilder();
            foreach (var r in remedies.Items)
                rsb.AppendLine("• " + r.Title + " — " + Trunc(r.Description, 200));
            doc.Sections.Add(SectionFromText("Suggested Remedies", rsb.ToString()));

            var mantras = _masters.SearchMantras(null, "active", 1, 20);
            var msb = new StringBuilder();
            foreach (var m in mantras.Items)
                msb.AppendLine("• " + m.Title + " (" + m.Deity + ")");
            doc.Sections.Add(SectionFromText("Suggested Mantras", msb.ToString()));

            var arts = new ArticleService().GetPublished(10);
            var asb = new StringBuilder();
            foreach (var a in arts)
                asb.AppendLine("• " + a.Title + " [/" + a.Slug + "]");
            doc.Sections.Add(SectionFromText("Related Articles", asb.ToString()));
            return doc;
        }

        public OfficialReportDocument BuildUserActivityReport()
        {
            var doc = new OfficialReportDocument
            {
                Title = "User Activity Snapshot",
                Subtitle = "Desktop auth + upload history",
                ReportType = "UserActivity",
                Sections = new List<ReportSection>()
            };
            var sb = new StringBuilder();
            using (var db = new DatabaseHelper())
            {
                var dt = db.ExecuteDataTable(@"
SELECT username_or_key, device_id, ip_address, success, fail_reason, created_at
FROM tbl_desktop_auth_log ORDER BY log_id DESC LIMIT 100");
                foreach (DataRow row in dt.Rows)
                {
                    sb.AppendFormat("{0:dd MMM HH:mm} | {1} | {2} | {3} | {4}\n",
                        Convert.ToDateTime(row["created_at"]),
                        row["username_or_key"],
                        Convert.ToInt32(row["success"]) == 1 ? "OK" : "FAIL",
                        row["ip_address"],
                        row["fail_reason"]);
                }
            }
            doc.Sections.Add(SectionFromText("Desktop Auth Log", sb.ToString()));

            var uploads = _masters.GetUploadHistory(50);
            var usb = new StringBuilder();
            foreach (var u in uploads)
            {
                usb.AppendFormat("#{0} {1} {2} total={3} ins={4} upd={5} fail={6}\n",
                    u.BatchId, u.UploadedAt.ToString("dd MMM HH:mm"), u.MasterType,
                    u.RowsTotal, u.RowsInserted, u.RowsUpdated, u.RowsFailed);
            }
            doc.Sections.Add(SectionFromText("Upload History", usb.ToString()));
            return doc;
        }

        public byte[] RenderPdf(OfficialReportDocument document, string letterheadPath)
        {
            if (!string.IsNullOrWhiteSpace(letterheadPath) && File.Exists(letterheadPath))
            {
                try
                {
                    return new LetterheadPdfReportRenderer(letterheadPath).Render(document);
                }
                catch
                {
                    // fall through to plain PDF
                }
            }
            return RenderPlainPdf(document);
        }

        public byte[] RenderPlainPdf(OfficialReportDocument document)
        {
            using (var pdf = new PdfDocument())
            {
                pdf.Info.Title = document.Title ?? "Report";
                var page = pdf.AddPage();
                page.Size = PdfSharp.PageSize.A4;
                var gfx = XGraphics.FromPdfPage(page);
                var titleFont = new XFont("Times New Roman", 16, XFontStyle.Bold);
                var bodyFont = new XFont("Times New Roman", 10, XFontStyle.Regular);
                double y = 40;
                gfx.DrawString(document.Title ?? "Report", titleFont, XBrushes.DarkRed, 40, y);
                y += 28;
                if (!string.IsNullOrWhiteSpace(document.Subtitle))
                {
                    gfx.DrawString(document.Subtitle, bodyFont, XBrushes.Black, 40, y);
                    y += 18;
                }
                foreach (var section in document.Sections ?? new List<ReportSection>())
                {
                    if (y > 750)
                    {
                        gfx.Dispose();
                        page = pdf.AddPage();
                        gfx = XGraphics.FromPdfPage(page);
                        y = 40;
                    }
                    gfx.DrawString(section.Heading ?? "", new XFont("Times New Roman", 12, XFontStyle.Bold), XBrushes.DarkRed, 40, y);
                    y += 18;
                    var lines = section.Paragraphs ?? new List<string>();
                    foreach (var para in lines)
                    {
                        foreach (var line in (para ?? "").Replace("\r\n", "\n").Split('\n'))
                        {
                            if (y > 780)
                            {
                                gfx.Dispose();
                                page = pdf.AddPage();
                                gfx = XGraphics.FromPdfPage(page);
                                y = 40;
                            }
                            gfx.DrawString(Trunc(line, 110), bodyFont, XBrushes.Black, 40, y);
                            y += 14;
                        }
                    }
                    y += 10;
                }
                gfx.Dispose();
                using (var ms = new MemoryStream())
                {
                    pdf.Save(ms, false);
                    return ms.ToArray();
                }
            }
        }

        public bool SendReportEmail(string to, string cc, string subject, string htmlBody, string reportType, int? sentBy, out string error)
        {
            long logId = CreateEmailLog(to, cc, subject, reportType, sentBy);
            string sendErr;
            bool ok = _email.TrySend(to, null, subject, htmlBody, out sendErr);
            if (!string.IsNullOrWhiteSpace(cc))
            {
                foreach (var part in cc.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string e2;
                    _email.TrySend(part.Trim(), null, subject, htmlBody, out e2);
                }
            }
            UpdateEmailLog(logId, ok, sendErr);
            error = sendErr;
            return ok;
        }

        private long CreateEmailLog(string to, string cc, string subject, string reportType, int? sentBy)
        {
            using (var db = new DatabaseHelper())
            {
                return db.ExecuteScalarWithIdentity(@"
INSERT INTO tbl_admin_email_log
(to_address, cc_address, subject, report_type, status, attempt_count, sent_by)
VALUES (@t,@c,@s,@r,'Queued',0,@by)",
                    new MySqlParameter("@t", Trunc(to, 300)),
                    new MySqlParameter("@c", string.IsNullOrWhiteSpace(cc) ? (object)DBNull.Value : Trunc(cc, 500)),
                    new MySqlParameter("@s", Trunc(subject, 300)),
                    new MySqlParameter("@r", Trunc(reportType, 80)),
                    new MySqlParameter("@by", sentBy.HasValue ? (object)sentBy.Value : DBNull.Value));
            }
        }

        private void UpdateEmailLog(long id, bool ok, string err)
        {
            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery(@"
UPDATE tbl_admin_email_log
SET status=@st, attempt_count=attempt_count+1, error_message=@e, sent_at=CASE WHEN @ok=1 THEN NOW() ELSE sent_at END
WHERE email_log_id=@id",
                    new MySqlParameter("@st", ok ? "Sent" : "Failed"),
                    new MySqlParameter("@e", Trunc(err, 1000)),
                    new MySqlParameter("@ok", ok ? 1 : 0),
                    new MySqlParameter("@id", id));
            }
        }

        private static ReportSection SectionFromText(string heading, string text)
        {
            return new ReportSection
            {
                Heading = heading,
                Paragraphs = new List<string> { text ?? "" }
            };
        }

        private static string Trunc(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return s.Length <= max ? s : s.Substring(0, max);
        }
    }
}
