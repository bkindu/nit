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

        public KundliWorkflowResult Workflow { get; set; }
        public BirthDataSessionModel Birth { get; set; }

        /// <summary>Base64 PNG of D-1 chart (high-DPI) for print/PDF without relying on interactive SVG.</summary>
        public string LagnaChartPngBase64 { get; set; }

        public bool CanSee(string sectionKey)
        {
            return KundliSectionCatalog.CanSee(Role, sectionKey);
        }
    }
}
