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

        private static List<PortalMenuItem> GetFallbackMenu(UserAccessContext access)
        {
            bool isAdmin = access != null && access.IsAdmin;
            bool isPaid = access != null && (access.IsPaid || access.IsAdmin);
            var list = new List<PortalMenuItem>
            {
                new PortalMenuItem { MenuKey = "home", MenuGroup = "Core", TitleEn = "Home", TitleHi = "होम", IconClass = "bi-house-heart-fill", RouteUrl = "/" },
                new PortalMenuItem { MenuKey = "panchang", MenuGroup = "Core", TitleEn = "Panchang", TitleHi = "पंचांग", IconClass = "bi-calendar2-week-fill", RouteUrl = "/Panchang" },
                new PortalMenuItem { MenuKey = "rashifal", MenuGroup = "Core", TitleEn = "Rashifal", TitleHi = "राशिफल", IconClass = "bi-brightness-high-fill", RouteUrl = "/Zodiac" },
                new PortalMenuItem { MenuKey = "kundli", MenuGroup = "Core", TitleEn = "Kundli", TitleHi = "कुंडली", IconClass = "bi-compass-fill", RouteUrl = "/Kundli" },
                new PortalMenuItem { MenuKey = "match", MenuGroup = "Core", TitleEn = "Match Making", TitleHi = "कुंडली मिलान", IconClass = "bi-hearts", RouteUrl = "/MatchMaking" },
                new PortalMenuItem { MenuKey = "numerology", MenuGroup = "Core", TitleEn = "Numerology", TitleHi = "अंक ज्योतिष", IconClass = "bi-123", RouteUrl = "/Numerology" },
                new PortalMenuItem { MenuKey = "palmistry", MenuGroup = "Core", TitleEn = "Palmistry", TitleHi = "हस्तरेखा", IconClass = "bi-hand-index-thumb-fill", RouteUrl = "/Palmistry" },
                new PortalMenuItem { MenuKey = "vastu", MenuGroup = "Core", TitleEn = "Vastu Shastra", TitleHi = "वास्तु शास्त्र", IconClass = "bi-bounding-box-circles", RouteUrl = "/Vastu" },
                new PortalMenuItem { MenuKey = "mantras", MenuGroup = "Core", TitleEn = "Mantras", TitleHi = "मंत्र संग्रह", IconClass = "bi-music-note-beamed", RouteUrl = "/Mantras" },
                new PortalMenuItem { MenuKey = "articles", MenuGroup = "Core", TitleEn = "Articles & Blog", TitleHi = "लेख और ब्लॉग", IconClass = "bi-journal-richtext", RouteUrl = "/Articles" },
                new PortalMenuItem { MenuKey = "detailed", MenuGroup = "Desktop", TitleEn = "Detailed Horoscope", TitleHi = "विस्तृत जन्मपत्रिका", IconClass = "bi-book-half", RouteUrl = "/Kundli?mode=DETAILED", IsLockedForUser = !isPaid },
                new PortalMenuItem { MenuKey = "medium", MenuGroup = "Desktop", TitleEn = "Medium Horoscope", TitleHi = "मध्यम जन्मपत्रिका", IconClass = "bi-file-earmark-text", RouteUrl = "/Kundli?mode=MEDIUM", IsLockedForUser = !isPaid },
                new PortalMenuItem { MenuKey = "prashan", MenuGroup = "Desktop", TitleEn = "Prashan Kundli", TitleHi = "प्रश्न कुंडली", IconClass = "bi-question-diamond-fill", RouteUrl = "/Kundli?mode=PRASHAN", IsLockedForUser = !isPaid },
                new PortalMenuItem { MenuKey = "varsh", MenuGroup = "Desktop", TitleEn = "Varsh Phal", TitleHi = "वर्षफल", IconClass = "bi-sun-fill", RouteUrl = "/VarshPhal", IsLockedForUser = !isPaid },
                new PortalMenuItem { MenuKey = "muhurat", MenuGroup = "Desktop", TitleEn = "Muhurat", TitleHi = "मुहूर्त", IconClass = "bi-clock-history", RouteUrl = "/Muhurat" },
                new PortalMenuItem { MenuKey = "gochar", MenuGroup = "Desktop", TitleEn = "Gochar (Transits)", TitleHi = "गोचर फल", IconClass = "bi-globe2", RouteUrl = "/Gochar" },
                new PortalMenuItem { MenuKey = "lal", MenuGroup = "Desktop", TitleEn = "Lal Kitab", TitleHi = "लाल किताब", IconClass = "bi-journal-bookmark-fill", RouteUrl = "/LalKitab", IsLockedForUser = !isPaid },
                new PortalMenuItem { MenuKey = "bio", MenuGroup = "Desktop", TitleEn = "Bio-Rhythms", TitleHi = "बायो-रिदम", IconClass = "bi-activity", RouteUrl = "/BioRhythms", IsLockedForUser = !isPaid },
                new PortalMenuItem { MenuKey = "graph", MenuGroup = "Desktop", TitleEn = "Graphology", TitleHi = "हस्तलेखन विज्ञान", IconClass = "bi-pen-fill", RouteUrl = "/Graphology", IsLockedForUser = !isPaid },
                new PortalMenuItem { MenuKey = "pricing", MenuGroup = "Account", TitleEn = "Pricing & Plans", TitleHi = "सदस्यता योजनाएं", IconClass = "bi-award-fill", RouteUrl = "/Pricing" },
                new PortalMenuItem { MenuKey = "account", MenuGroup = "Account", TitleEn = "My Account", TitleHi = "मेरा खाता", IconClass = "bi-person-circle", RouteUrl = "/Account" }
            };
            if (isAdmin)
            {
                list.Add(new PortalMenuItem { MenuKey = "research", MenuGroup = "Desktop", TitleEn = "Yog Research", TitleHi = "योग शोध", IconClass = "bi-search-heart", RouteUrl = "/Research" });
                list.Add(new PortalMenuItem { MenuKey = "search", MenuGroup = "Desktop", TitleEn = "Search Record", TitleHi = "रिकॉर्ड खोजें", IconClass = "bi-database-fill-check", RouteUrl = "/Records" });
                list.Add(new PortalMenuItem { MenuKey = "admin_dash", MenuGroup = "Admin", TitleEn = "Admin Dashboard", TitleHi = "एडमिन डैशबोर्ड", IconClass = "bi-speedometer2", RouteUrl = "/Admin/Dashboard" });
                list.Add(new PortalMenuItem { MenuKey = "admin_users", MenuGroup = "Admin", TitleEn = "Users & Roles", TitleHi = "उपयोगकर्ता", IconClass = "bi-people-fill", RouteUrl = "/Admin/Users" });
                list.Add(new PortalMenuItem { MenuKey = "admin_plans", MenuGroup = "Admin", TitleEn = "Plans & Payments", TitleHi = "योजनाएं", IconClass = "bi-credit-card-2-front-fill", RouteUrl = "/Admin/Plans" });
                list.Add(new PortalMenuItem { MenuKey = "admin_articles", MenuGroup = "Admin", TitleEn = "Articles CMS", TitleHi = "लेख प्रबंधन", IconClass = "bi-newspaper", RouteUrl = "/Admin/Articles" });
                list.Add(new PortalMenuItem { MenuKey = "admin_mantras", MenuGroup = "Admin", TitleEn = "Mantra JSON Editor", TitleHi = "मंत्र संपादक", IconClass = "bi-file-earmark-code-fill", RouteUrl = "/Admin/Mantras" });
                list.Add(new PortalMenuItem { MenuKey = "admin_master", MenuGroup = "Admin", TitleEn = "Master Data & Atlas", TitleHi = "मास्टर डेटा", IconClass = "bi-geo-alt-fill", RouteUrl = "/Admin/MasterData" });
                list.Add(new PortalMenuItem { MenuKey = "admin_access", MenuGroup = "Admin", TitleEn = "Free/Paid & Menus", TitleHi = "एक्सेस और मेनू", IconClass = "bi-sliders", RouteUrl = "/Admin/AccessConfig" });
                list.Add(new PortalMenuItem { MenuKey = "admin_audit", MenuGroup = "Admin", TitleEn = "Audit Logs", TitleHi = "ऑडिट लॉग", IconClass = "bi-shield-check", RouteUrl = "/Admin/Audit" });
                list.Add(new PortalMenuItem { MenuKey = "admin_settings", MenuGroup = "Admin", TitleEn = "Portal Settings", TitleHi = "सेटिंग्स", IconClass = "bi-gear-fill", RouteUrl = "/Admin/Settings" });
            }
            return list;
        }
    }
}
