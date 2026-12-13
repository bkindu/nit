using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;

namespace NirmalaAstrology_Web.Helpers
{
    public static class PortalHtmlHelpers
    {
        public static string T(this HtmlHelper html, string key, string fallback = null)
        {
            return LocalizationService.T(key, fallback);
        }

        public static string Lang(this HtmlHelper html)
        {
            return LocalizationService.GetCurrentLanguage(html.ViewContext.HttpContext);
        }

        public static bool IsHindi(this HtmlHelper html)
        {
            return string.Equals(html.Lang(), "hi", StringComparison.OrdinalIgnoreCase);
        }

        public static UserAccessContext PortalAccess(this HtmlHelper html)
        {
            var items = html.ViewContext.HttpContext.Items;
            var cached = items["__NirmalaPortalAccess"] as UserAccessContext;
            if (cached != null) return cached;
            cached = new TierAccessService().ResolveCurrentUser(html.ViewContext.HttpContext);
            items["__NirmalaPortalAccess"] = cached;
            return cached;
        }

        public static PlaceModel SelectedLocation(this HtmlHelper html)
        {
            var items = html.ViewContext.HttpContext.Items;
            var cached = items["__NirmalaSelectedLoc"] as PlaceModel;
            if (cached != null) return cached;
            cached = LocalizationService.GetSelectedLocation(html.ViewContext.HttpContext);
            items["__NirmalaSelectedLoc"] = cached;
            return cached;
        }

        public static List<PortalMenuItem> PortalMenu(this HtmlHelper html)
        {
            var items = html.ViewContext.HttpContext.Items;
            var cached = items["__NirmalaPortalMenu"] as List<PortalMenuItem>;
            if (cached != null) return cached;
            var access = html.PortalAccess();
            cached = new TierAccessService().GetMenuForUser(access);
            if (cached == null || cached.Count == 0)
            {
                cached = GetFallbackMenu(access);
            }
            items["__NirmalaPortalMenu"] = cached;
            return cached;
        }

        public static MvcHtmlString PremiumLockOverlay(this HtmlHelper html, string title, string message = null)
        {
            string safeTitle = HttpUtility.HtmlEncode(title ?? T(html, "tier.lockedTitle", "Premium Section"));
            string safeMsg = HttpUtility.HtmlEncode(message ?? "Upgrade to Jyotish Pro to unlock detailed calculations, remedies, and A4 PDF exports.");
            string btnText = HttpUtility.HtmlEncode(T(html, "tier.lockedBtn", "Unlock with Jyotish Pro"));

            string markup =
                "<div class=\"premium-blur-lock\">" +
                "  <div class=\"premium-blur-placeholder\" aria-hidden=\"true\">" +
                "    <div class=\"placeholder-line w-75\"></div>" +
                "    <div class=\"placeholder-line w-100\"></div>" +
                "    <div class=\"placeholder-line w-60\"></div>" +
                "    <div class=\"placeholder-line w-90\"></div>" +
                "  </div>" +
                "  <div class=\"premium-lock-cta\">" +
                "    <span class=\"premium-lock-icon\"><i class=\"bi bi-lock-fill\"></i></span>" +
                "    <h6 class=\"mb-1\">" + safeTitle + "</h6>" +
                "    <p class=\"small mb-3\">" + safeMsg + "</p>" +
                "    <a href=\"/Pricing\" class=\"btn btn-gold btn-sm px-3\"><i class=\"bi bi-stars me-1\"></i>" + btnText + "</a>" +
                "  </div>" +
                "</div>";
            return MvcHtmlString.Create(markup);
        }

        /// <summary>Admin sidebar order: Kundli Generation first, then Match → suite tools → core tools.</summary>
        public static int AdminSuiteSortRank(string menuKey)
        {
            if (string.IsNullOrEmpty(menuKey)) return 900;
            switch (menuKey.Trim().ToLowerInvariant())
            {
                case "kundli_gen": return 10;
                case "match": return 40;
                case "varsh": return 50;
                case "muhurat": return 60;
                case "vivah": return 70;
                case "gochar": return 80;
                case "research": return 100;
                case "bio": return 110;
                case "graph": return 120;
                case "search": return 130;
                case "home": return 200;
                case "panchang": return 210;
                case "rashifal": return 220;
                case "numerology": return 230;
                case "palmistry": return 240;
                case "vastu": return 250;
                case "mantras": return 260;
                case "articles": return 270;
                default: return 500;
            }
        }

        private static List<PortalMenuItem> GetFallbackMenu(UserAccessContext access)
        {
            bool isAdmin = access != null && access.IsAdmin;
            var list = new List<PortalMenuItem>
            {
                new PortalMenuItem { MenuKey = "panchang", MenuGroup = "Core", TitleEn = "Panchang", TitleHi = "पंचांग", IconClass = "bi-calendar2-week-fill", RouteUrl = "/Panchang", SortOrder = 2 },
                new PortalMenuItem { MenuKey = "rashifal", MenuGroup = "Core", TitleEn = "Rashifal", TitleHi = "राशिफल", IconClass = "bi-brightness-high-fill", RouteUrl = "/Zodiac", SortOrder = 3 },
                new PortalMenuItem { MenuKey = "match", MenuGroup = "Core", TitleEn = "Match Making", TitleHi = "कुंडली मिलान", IconClass = "bi-hearts", RouteUrl = "/MatchMaking", SortOrder = 5 }
            };
            // Free Kundli + public Home + Account — public/guest only.
            if (!isAdmin)
            {
                list.Insert(0, new PortalMenuItem { MenuKey = "home", MenuGroup = "Core", TitleEn = "Home", TitleHi = "होम", IconClass = "bi-house-heart-fill", RouteUrl = "/", SortOrder = 1 });
                list.Insert(3, new PortalMenuItem { MenuKey = "kundli", MenuGroup = "Core", TitleEn = "Kundli", TitleHi = "कुंडली", IconClass = "bi-compass-fill", RouteUrl = "/Kundli", SortOrder = 4 });
                list.Add(new PortalMenuItem { MenuKey = "numerology", MenuGroup = "Core", TitleEn = "Numerology", TitleHi = "अंक ज्योतिष", IconClass = "bi-123", RouteUrl = "/Numerology", SortOrder = 6 });
                list.Add(new PortalMenuItem { MenuKey = "palmistry", MenuGroup = "Core", TitleEn = "Palmistry", TitleHi = "हस्तरेखा", IconClass = "bi-hand-index-thumb-fill", RouteUrl = "/Palmistry", SortOrder = 7 });
                list.Add(new PortalMenuItem { MenuKey = "vastu", MenuGroup = "Core", TitleEn = "Vastu Shastra", TitleHi = "वास्तु शास्त्र", IconClass = "bi-bounding-box-circles", RouteUrl = "/Vastu", SortOrder = 8 });
                list.Add(new PortalMenuItem { MenuKey = "mantras", MenuGroup = "Core", TitleEn = "Mantras", TitleHi = "मंत्र संग्रह", IconClass = "bi-music-note-beamed", RouteUrl = "/Mantras", SortOrder = 9 });
                list.Add(new PortalMenuItem { MenuKey = "articles", MenuGroup = "Core", TitleEn = "Articles & Blog", TitleHi = "लेख और ब्लॉग", IconClass = "bi-journal-richtext", RouteUrl = "/Articles", SortOrder = 10 });
                list.Add(new PortalMenuItem { MenuKey = "book_appointment", MenuGroup = "Core", TitleEn = "Appointment", TitleHi = "अपॉइंटमेंट", IconClass = "bi-calendar-check-fill", RouteUrl = "/Appointment", SortOrder = 11 });
                list.Add(new PortalMenuItem { MenuKey = "pricing", MenuGroup = "Account", TitleEn = "Pricing & Plans", TitleHi = "सदस्यता योजनाएं", IconClass = "bi-award-fill", RouteUrl = "/Pricing", SortOrder = 40 });
                list.Add(new PortalMenuItem { MenuKey = "account", MenuGroup = "Account", TitleEn = "My Account", TitleHi = "मेरा खाता", IconClass = "bi-person-circle", RouteUrl = "/Account", SortOrder = 41 });
            }
            else
            {
                list.Add(new PortalMenuItem { MenuKey = "numerology", MenuGroup = "Core", TitleEn = "Numerology", TitleHi = "अंक ज्योतिष", IconClass = "bi-123", RouteUrl = "/Numerology", SortOrder = 6 });
                list.Add(new PortalMenuItem { MenuKey = "palmistry", MenuGroup = "Core", TitleEn = "Palmistry", TitleHi = "हस्तरेखा", IconClass = "bi-hand-index-thumb-fill", RouteUrl = "/Palmistry", SortOrder = 7 });
                list.Add(new PortalMenuItem { MenuKey = "vastu", MenuGroup = "Core", TitleEn = "Vastu Shastra", TitleHi = "वास्तु शास्त्र", IconClass = "bi-bounding-box-circles", RouteUrl = "/Vastu", SortOrder = 8 });
                list.Add(new PortalMenuItem { MenuKey = "mantras", MenuGroup = "Core", TitleEn = "Mantras", TitleHi = "मंत्र संग्रह", IconClass = "bi-music-note-beamed", RouteUrl = "/Mantras", SortOrder = 9 });
                list.Add(new PortalMenuItem { MenuKey = "articles", MenuGroup = "Core", TitleEn = "Articles & Blog", TitleHi = "लेख और ब्लॉग", IconClass = "bi-journal-richtext", RouteUrl = "/Articles", SortOrder = 10 });
                list.Add(new PortalMenuItem { MenuKey = "book_appointment", MenuGroup = "Core", TitleEn = "Appointment", TitleHi = "अपॉइंटमेंट", IconClass = "bi-calendar-check-fill", RouteUrl = "/Appointment", SortOrder = 11 });
                list.Add(new PortalMenuItem { MenuKey = "kundli_gen", MenuGroup = "Desktop", TitleEn = "Kundli Generation", TitleHi = "कुंडली निर्माण", IconClass = "bi-stars", RouteUrl = "/BirthData", SortOrder = 20 });
                list.Add(new PortalMenuItem { MenuKey = "muhurat", MenuGroup = "Desktop", TitleEn = "Muhurat", TitleHi = "मुहूर्त", IconClass = "bi-clock-history", RouteUrl = "/Muhurat", SortOrder = 25 });
                list.Add(new PortalMenuItem { MenuKey = "vivah", MenuGroup = "Desktop", TitleEn = "Vivah Muhurta", TitleHi = "विवाह मुहूर्त", IconClass = "bi-gem", RouteUrl = "/VivahMuhurta", SortOrder = 26 });
                list.Add(new PortalMenuItem { MenuKey = "gochar", MenuGroup = "Desktop", TitleEn = "Gochar (Transits)", TitleHi = "गोचर फल", IconClass = "bi-globe2", RouteUrl = "/Gochar", SortOrder = 27 });
                list.Add(new PortalMenuItem { MenuKey = "research", MenuGroup = "Desktop", TitleEn = "Yog Research", TitleHi = "योग शोध", IconClass = "bi-search-heart", RouteUrl = "/Research", SortOrder = 29 });
                list.Add(new PortalMenuItem { MenuKey = "bio", MenuGroup = "Desktop", TitleEn = "Bio-Rhythms", TitleHi = "बायो-रिदम", IconClass = "bi-activity", RouteUrl = "/BioRhythms", SortOrder = 30 });
                list.Add(new PortalMenuItem { MenuKey = "graph", MenuGroup = "Desktop", TitleEn = "Graphology", TitleHi = "हस्तलेखन विज्ञान", IconClass = "bi-pen-fill", RouteUrl = "/Graphology", SortOrder = 31 });
                list.Add(new PortalMenuItem { MenuKey = "search", MenuGroup = "Desktop", TitleEn = "Search Record", TitleHi = "रिकॉर्ड खोजें", IconClass = "bi-database-fill-check", RouteUrl = "/Records", SortOrder = 32 });
                list.Add(new PortalMenuItem { MenuKey = "admin_dash", MenuGroup = "Admin", TitleEn = "Admin Dashboard", TitleHi = "एडमिन डैशबोर्ड", IconClass = "bi-speedometer2", RouteUrl = "/Admin/Dashboard", SortOrder = 60 });
                list.Add(new PortalMenuItem { MenuKey = "admin_users", MenuGroup = "Admin", TitleEn = "Users & Roles", TitleHi = "उपयोगकर्ता", IconClass = "bi-people-fill", RouteUrl = "/Admin/Users", SortOrder = 61 });
                list.Add(new PortalMenuItem { MenuKey = "admin_plans", MenuGroup = "Admin", TitleEn = "Plans & Payments", TitleHi = "योजनाएं", IconClass = "bi-credit-card-2-front-fill", RouteUrl = "/Admin/Plans", SortOrder = 62 });
                list.Add(new PortalMenuItem { MenuKey = "admin_articles", MenuGroup = "Admin", TitleEn = "Articles CMS", TitleHi = "लेख प्रबंधन", IconClass = "bi-newspaper", RouteUrl = "/Admin/Articles", SortOrder = 63 });
                list.Add(new PortalMenuItem { MenuKey = "admin_mantras", MenuGroup = "Admin", TitleEn = "Mantra JSON Editor", TitleHi = "मंत्र संपादक", IconClass = "bi-file-earmark-code-fill", RouteUrl = "/Admin/Mantras", SortOrder = 64 });
                list.Add(new PortalMenuItem { MenuKey = "admin_master", MenuGroup = "Admin", TitleEn = "Places Atlas", TitleHi = "स्थान", IconClass = "bi-geo-alt-fill", RouteUrl = "/Admin/MasterData", SortOrder = 65 });
                list.Add(new PortalMenuItem { MenuKey = "admin_remedies", MenuGroup = "Admin", TitleEn = "Remedies", TitleHi = "उपाय", IconClass = "bi-flower2", RouteUrl = "/Admin/Remedies", SortOrder = 66 });
                list.Add(new PortalMenuItem { MenuKey = "admin_mantras_db", MenuGroup = "Admin", TitleEn = "Mantras DB / Bulk", TitleHi = "मंत्र DB", IconClass = "bi-table", RouteUrl = "/Admin/Mantras/DbList", SortOrder = 67 });
                list.Add(new PortalMenuItem { MenuKey = "admin_charts", MenuGroup = "Admin", TitleEn = "Chart Summaries", TitleHi = "कुंडली सार", IconClass = "bi-diagram-3", RouteUrl = "/Admin/ChartSummary", SortOrder = 68 });
                list.Add(new PortalMenuItem { MenuKey = "admin_reports", MenuGroup = "Admin", TitleEn = "Reports / PDF / Email", TitleHi = "रिपोर्ट", IconClass = "bi-file-earmark-pdf", RouteUrl = "/Admin/Reports", SortOrder = 69 });
                list.Add(new PortalMenuItem { MenuKey = "admin_access", MenuGroup = "Admin", TitleEn = "Free/Paid & Menus", TitleHi = "एक्सेस और मेनू", IconClass = "bi-sliders", RouteUrl = "/Admin/AccessConfig", SortOrder = 70 });
                list.Add(new PortalMenuItem { MenuKey = "admin_audit", MenuGroup = "Admin", TitleEn = "Audit Logs", TitleHi = "ऑडिट लॉग", IconClass = "bi-shield-check", RouteUrl = "/Admin/Audit", SortOrder = 71 });
                list.Add(new PortalMenuItem { MenuKey = "admin_settings", MenuGroup = "Admin", TitleEn = "Portal Settings", TitleHi = "सेटिंग्स", IconClass = "bi-gear-fill", RouteUrl = "/Admin/Settings", SortOrder = 72 });
            }
            return list;
        }
    }
}
