using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using NirmalaAstrology_Web.Models;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Role visibility for MatchMaking screen + print/PDF (server-enforced).
    /// Admin = full VB6 report; User/Guest = limited public sections only.
    /// </summary>
    public static class MatchMakingSectionCatalog
    {
        public static class Keys
        {
            public const string BirthParticulars = "birthParticulars";
            public const string KootTable = "kootTable";
            public const string TotalsVerdict = "totalsVerdict";
            public const string ManglikSummary = "manglikSummary";
            public const string Charts = "charts";
            public const string PlanetTables = "planetTables";
            public const string GunaNarratives = "gunaNarratives";
            public const string DoshaParihar = "doshaParihar";
            public const string OtherMatchingTerms = "otherMatchingTerms";
            public const string FinalConclusion = "finalConclusion";
        }

        public static readonly HashSet<string> FullWidthSections = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            Keys.GunaNarratives,
            Keys.DoshaParihar,
            Keys.OtherMatchingTerms,
            Keys.FinalConclusion
        };

        private static readonly string[] PublicSections =
        {
            Keys.BirthParticulars,
            Keys.KootTable,
            Keys.TotalsVerdict,
            Keys.ManglikSummary,
            Keys.Charts,
            Keys.PlanetTables,
            Keys.FinalConclusion
        };

        private static readonly string[] AdminOnlySections =
        {
            Keys.GunaNarratives,
            Keys.DoshaParihar,
            Keys.OtherMatchingTerms
        };

        public static string ResolveRole(IPrincipal user)
        {
            return KundliSectionCatalog.ResolveRole(user);
        }

        public static bool IsAdmin(string role)
        {
            return KundliSectionCatalog.IsAdmin(role);
        }

        public static IList<string> GetVisibleSections(string role)
        {
            if (IsAdmin(role))
            {
                var all = new List<string>(PublicSections.Length + AdminOnlySections.Length);
                all.AddRange(PublicSections);
                all.AddRange(AdminOnlySections);
                return all;
            }
            return new List<string>(PublicSections);
        }

        public static IList<string> GetVisibleSections(IPrincipal user)
        {
            return GetVisibleSections(ResolveRole(user));
        }

        public static bool CanSee(string role, string sectionKey)
        {
            if (string.IsNullOrWhiteSpace(sectionKey)) return false;
            return GetVisibleSections(role).Any(s =>
                string.Equals(s, sectionKey, StringComparison.OrdinalIgnoreCase));
        }

        public static bool CanSee(IPrincipal user, string sectionKey)
        {
            return CanSee(ResolveRole(user), sectionKey);
        }

        /// <summary>Strip admin-only payloads before sending to User/Guest views.</summary>
        public static void ApplyRoleFilter(MatchMakingResult result, string role)
        {
            if (result == null || IsAdmin(role)) return;

            if (!CanSee(role, Keys.GunaNarratives) && !CanSee(role, Keys.OtherMatchingTerms))
            {
                result.NarrativeLines = null;
            }
            if (!CanSee(role, Keys.DoshaParihar))
            {
                result.Cancellations = new string[0];
            }
        }
    }
}
