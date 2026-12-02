using System.Collections.Generic;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.ViewModels
{
    public sealed class MatchMakingViewModel
    {
        public BirthDataViewModel Male { get; set; }
        public BirthDataViewModel Female { get; set; }
        public MatchMakingResult Result { get; set; }
        public string Role { get; set; }
        public IList<string> VisibleSections { get; set; }

        public MatchMakingViewModel()
        {
            Male = new BirthDataViewModel { Gender = "M", ReportChoice = "MATCH_MAKING" };
            Female = new BirthDataViewModel { Gender = "F", ReportChoice = "MATCH_MAKING", Hour = 10, Minute = 0 };
        }

        public bool CanSee(string sectionKey)
        {
            return MatchMakingSectionCatalog.CanSee(Role, sectionKey);
        }
    }
}
