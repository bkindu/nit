using System;
using System.Collections.Generic;
using System.Web;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.ViewModels;
using NirmalaHoroscope;

namespace NirmalaAstrology_Web.Services.Reports
{
    /// <summary>Builds A4 HoroscopeReport + PNG pages / PDF bytes for controllers.</summary>
    public static class NirmalaHoroscopeReportFacade
    {
        /// <summary>Maps session ReportChoice → workflow Generate choice.</summary>
        public static string WorkflowChoiceForBirth(BirthDataSessionModel birth)
        {
            string c = birth != null ? birth.ReportChoice : null;
            if (string.IsNullOrWhiteSpace(c)) return "DETAILED";
            c = c.Trim().ToUpperInvariant();
            if (c == "MEDIUM") return "MEDIUM";
            if (c == "OPT_KUNDLI" || c == "KUNDALI") return "OPT_KUNDLI";
            // PRASHAN / DETAILED / default → full DETAILED ganit
            return "DETAILED";
        }

        /// <summary>
        /// Ensures workflow has ganit matching the report pack (MEDIUM or DETAILED).
        /// OPT_KUNDLI keeps thin calc unless dasha/varga already present.
        /// </summary>
        public static KundliWorkflowResult EnsureWorkflow(BirthDataSessionModel birth, KundliWorkflowResult workflow, HttpSessionStateBase session)
        {
            string want = WorkflowChoiceForBirth(birth);
            bool needGanit = !string.Equals(want, "OPT_KUNDLI", StringComparison.OrdinalIgnoreCase);
            bool needs = workflow == null || workflow.Calculation == null;
            if (!needs && needGanit)
            {
                needs = workflow.Dasha == null || workflow.Vargas == null
                    || workflow.Ashtakavarga == null || workflow.Ganit == null
                    || !string.Equals(workflow.Choice, want, StringComparison.OrdinalIgnoreCase);
                // MEDIUM cache is OK for MEDIUM; DETAILED required when want DETAILED
                if (string.Equals(want, "DETAILED", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(workflow.Choice, "MEDIUM", StringComparison.OrdinalIgnoreCase))
                    needs = true;
                if (string.Equals(want, "MEDIUM", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(workflow.Choice, "DETAILED", StringComparison.OrdinalIgnoreCase)
                    && workflow.Vargas != null && workflow.Ganit != null)
                    needs = false; // DETAILED cache supersets MEDIUM
            }
            if (!needs) return workflow;

            if (birth == null) return workflow;
            double tz = birth.Timezone == 0 ? 5.30 : birth.Timezone;
            var fresh = new KundliWorkflowService().Generate(want, new KundliWorkflowRequest
            {
                Day = birth.Day,
                Month = birth.Month,
                Year = birth.Year,
                Hour = birth.Hours,
                Minute = birth.Minutes,
                Second = birth.Seconds,
                Latitude = birth.Latitude,
                Longitude = birth.Longitude,
                TimezoneOffset = tz
            });
            if (session != null) KundliWorkflowCache.Store(session, fresh);
            return fresh;
        }

        /// <summary>Backward-compatible alias — prefer <see cref="EnsureWorkflow"/>.</summary>
        public static KundliWorkflowResult EnsureDetailedWorkflow(BirthDataSessionModel birth, KundliWorkflowResult workflow, HttpSessionStateBase session)
        {
            if (birth != null && string.IsNullOrWhiteSpace(birth.ReportChoice))
                birth.ReportChoice = "DETAILED";
            return EnsureWorkflow(birth, workflow, session);
        }

        public static HoroscopeReport BuildReport(BirthDataSessionModel birth, KundliWorkflowResult workflow, bool inkSaver)
        {
            var pack = HoroscopeDataMapper.ResolvePack(birth, workflow);
            var data = HoroscopeDataMapper.FromWorkflow(birth, workflow, pack);
            return NirmalaHoroscopePdfRenderer.CreateReport(data, inkSaver);
        }

        /// <summary>Screen preview pages — keep DPI low for multi-user Print speed.</summary>
        public static void AttachA4Pages(KundliPrintViewModel vm, HoroscopeReport report, int screenDpi = 96)
        {
            if (vm == null || report == null) return;
            if (screenDpi < 72) screenDpi = 72;
            if (screenDpi > 110) screenDpi = 110;
            vm.PageCount = report.PageCount;
            vm.A4PagePngBase64 = new List<string>();
            for (int i = 0; i < report.PageCount; i++)
            {
                // JPEG preview bytes (lighter than PNG) stored as base64
                byte[] jpg = report.RenderPageJpeg(i, screenDpi, 78);
                vm.A4PagePngBase64.Add(Convert.ToBase64String(jpg));
            }
        }

        public static byte[] ToPdf(HoroscopeReport report, int dpi = 110)
        {
            return new NirmalaHoroscopePdfRenderer(dpi).Render(report);
        }

        public static string SafeFileName(BirthDataSessionModel birth)
        {
            string name = birth != null && !string.IsNullOrWhiteSpace(birth.Name) ? birth.Name.Trim() : "Kundli";
            foreach (char c in System.IO.Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return "NirmalaAstrology_" + name + "_" + DateTime.Now.ToString("yyyyMMdd") + ".pdf";
        }

        public static string SafeFileName(string prefix, string nativeName)
        {
            string name = string.IsNullOrWhiteSpace(nativeName) ? prefix : nativeName.Trim();
            foreach (char c in System.IO.Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return "NirmalaAstrology_" + prefix + "_" + name + "_" + DateTime.Now.ToString("yyyyMMdd") + ".pdf";
        }
    }
}
