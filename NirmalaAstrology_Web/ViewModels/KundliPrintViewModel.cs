using System.Collections.Generic;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.ViewModels
{
    public sealed class KundliPrintViewModel
    {
        public string Role { get; set; }
        public IList<string> VisibleSections { get; set; }
        public string NativeName { get; set; }
        public string Gender { get; set; }
        public string BirthDateLabel { get; set; }
        public string BirthTimeLabel { get; set; }
        public string PlaceLabel { get; set; }
        public string LongitudeLabel { get; set; }
        public string LatitudeLabel { get; set; }
        public string DayOfWeek { get; set; }
        public bool AutoPrint { get; set; }
        public bool LimitedPublic { get; set; }
        public bool InkSaver { get; set; }
        public int PageCount { get; set; }

        public KundliWorkflowResult Workflow { get; set; }
        public BirthDataSessionModel Birth { get; set; }

        /// <summary>Base64 PNG of D-1 chart (high-DPI) for print/PDF without relying on interactive SVG.</summary>
        public string LagnaChartPngBase64 { get; set; }

        /// <summary>A4 pages rendered by NirmalaHoroscope (PNG base64, no data: prefix).</summary>
        public IList<string> A4PagePngBase64 { get; set; }

        /// <summary>Optional PDF post target (defaults to Kundli/ExportPdf).</summary>
        public string ExportController { get; set; }
        public string ExportAction { get; set; }
        public int ExportAgeYear { get; set; }
        public string ExportRemedyMode { get; set; }
        public int ExportTargetYear { get; set; }

        public bool CanSee(string sectionKey)
        {
            return KundliSectionCatalog.CanSee(Role, sectionKey);
        }
    }
}

