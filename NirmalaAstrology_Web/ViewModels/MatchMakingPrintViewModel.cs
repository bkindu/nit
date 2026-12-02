using System.Collections.Generic;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.ViewModels
{
    public sealed class MatchMakingPrintViewModel
    {
        public string Role { get; set; }
        public bool LimitedPublic { get; set; }
        public bool AutoPrint { get; set; }
        public IList<string> VisibleSections { get; set; }
        public MatchMakingResult Result { get; set; }
        public string MaleName { get; set; }
        public string FemaleName { get; set; }

        public bool CanSee(string sectionKey)
        {
            return MatchMakingSectionCatalog.CanSee(Role, sectionKey);
        }
    }
}
