using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.ViewModels
{
    /// <summary>
    /// Screen 1 after Generate Kundli — desktop first page (birth + panchang + planet summary).
    /// Full Medium/Detailed report opens via Print.
    /// </summary>
    public sealed class KundliBasicInfoViewModel
    {
        public BirthDataSessionModel Birth { get; set; }
        public string ReportChoice { get; set; }
        public KundliWorkflowResult Workflow { get; set; }
        public KundliDetailsModel Details { get; set; }
        public KundliResult Calculation { get; set; }
    }
}
