using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Single source of truth for which Kundli sections a role may see on screen and in PDF.
    /// Role is always resolved from the authenticated principal — never from the client.
    /// </summary>
    public static class KundliSectionCatalog
    {
        public const string RoleGuest = "Guest";
        public const string RoleUser = "User"; // Forms "Public" maps here for visibility

        /// <summary>Canonical section keys used by Result, Print, and export.</summary>
        public static class Keys
        {
            public const string BirthData = "birthData";
            public const string Calendarical = "calendarical";
            public const string SuryodayaPanchang = "suryodayaPanchang";
            public const string TaatkalikPanchang = "taatkalikPanchang";
            public const string HoraChakram = "horaChakram";
            public const string GhatChakram = "ghatChakram";
            public const string Miscellaneous = "miscellaneous";
            public const string NirayanaGrahaSpasta = "nirayanaGrahaSpasta";
            public const string LagnaChart = "lagnaChart";
            public const string KeyDetails = "keyDetails";
            public const string HousePlanetStrength = "housePlanetStrength";
            public const string DatabaseReadings = "databaseReadings";
            public const string NakshatraCharanReading = "nakshatraCharanReading";
            public const string BirthRashiReading = "birthRashiReading";
            public const string LagnaHouseReading = "lagnaHouseReading";
            public const string GanitChain = "ganitChain";
            public const string Ashtakavarga = "ashtakavarga";
            public const string Varga16 = "varga16";
            public const string BhavaDasha = "bhavaDasha";
        }

        /// <summary>
        /// Sections that must print at 100% page width (no multi-column grid).
        /// </summary>
        public static readonly HashSet<string> FullWidthSections = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            Keys.NakshatraCharanReading,
            Keys.DatabaseReadings,
            Keys.BirthRashiReading,
            Keys.LagnaHouseReading
        };

        private static readonly string[] PublicSections =
        {
            Keys.BirthData,
            Keys.Calendarical,
            Keys.SuryodayaPanchang,
            Keys.TaatkalikPanchang,
            Keys.HoraChakram,
            Keys.GhatChakram,
            Keys.Miscellaneous,
            Keys.NirayanaGrahaSpasta,
            Keys.LagnaChart,
            Keys.KeyDetails,
            Keys.HousePlanetStrength
        };

        private static readonly string[] AdminOnlySections =
        {
            Keys.DatabaseReadings,
            Keys.NakshatraCharanReading,
            Keys.BirthRashiReading,
            Keys.LagnaHouseReading,
            Keys.GanitChain,
            Keys.Ashtakavarga,
            Keys.Varga16,
            Keys.BhavaDasha
        };

        /// <summary>Resolve app role: Admin | User | Guest from Forms principal.</summary>
        public static string ResolveRole(IPrincipal user)
        {
            if (user != null && user.Identity != null && user.Identity.IsAuthenticated)
            {
                if (user.IsInRole(AuthService.RoleAdmin))
                    return AuthService.RoleAdmin;
                // Authenticated public account
                if (user.IsInRole(AuthService.RolePublic) || user.IsInRole(RoleUser))
                    return RoleUser;
                // Authenticated but role missing — treat as User (limited)
                return RoleUser;
            }
            return RoleGuest;
        }

        public static bool IsAdmin(string role)
        {
            return string.Equals(role, AuthService.RoleAdmin, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Shared visibility helper for screen + PDF. Admin = all; User/Guest = public set only.
        /// </summary>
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

        /// <summary>Report choice for KundliWorkflowService based on role.</summary>
        public static string WorkflowChoiceForRole(string role)
        {
            return IsAdmin(role) ? "DETAILED" : "OPT_KUNDLI";
        }
    }
}
