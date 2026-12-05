using System.Web.Mvc;
using System.Web.Routing;

namespace NirmalaAstrology_Web
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            var rootNs = new[] { "NirmalaAstrology_Web.Controllers" };

            // Detail only — exclude Index/Detail/Details so /Zodiac and /Zodiac/Index hit Index action.
            routes.MapRoute(
                name: "ZodiacDetail",
                url: "Zodiac/{name}",
                defaults: new { controller = "Zodiac", action = "Detail" },
                constraints: new { name = @"^(?!index$|detail$|details$)[a-z0-9\-]+$" },
                namespaces: rootNs
            );

            routes.MapRoute(
                name: "ArticleDetail",
                url: "Articles/{slug}",
                defaults: new { controller = "Articles", action = "Detail" },
                constraints: new { slug = @"^(?!Index$).+" },
                namespaces: rootNs
            );

            routes.MapRoute(
                name: "BirthDataSession",
                url: "api/birth-data/session",
                defaults: new { controller = "Home", action = "SetBirthDataSession" },
                namespaces: rootNs
            );

            routes.MapRoute(
                name: "ExportKundliPdf",
                url: "api/export-pdf",
                defaults: new { controller = "Kundli", action = "ExportPdf" },
                namespaces: rootNs
            );

            routes.MapRoute(
                name: "DesktopValidateUser",
                url: "api/desktop/validate-user",
                defaults: new { controller = "DesktopApi", action = "ValidateUser" },
                namespaces: rootNs
            );

            // Versioned REST API (/api/v1/*)
            routes.MapRoute(name: "ApiV1Panchang", url: "api/v1/panchang", defaults: new { controller = "PortalApi", action = "Panchang" }, namespaces: rootNs);
            routes.MapRoute(name: "ApiV1Mantras", url: "api/v1/mantras", defaults: new { controller = "PortalApi", action = "Mantras" }, namespaces: rootNs);
            routes.MapRoute(name: "ApiV1Location", url: "api/v1/location", defaults: new { controller = "PortalApi", action = "Location" }, namespaces: rootNs);
            routes.MapRoute(name: "ApiV1GuestTrial", url: "api/v1/guest-trial", defaults: new { controller = "PortalApi", action = "GuestTrial" }, namespaces: rootNs);
            routes.MapRoute(name: "ApiV1AuthToken", url: "api/v1/auth/token", defaults: new { controller = "PortalApi", action = "AuthToken" }, namespaces: rootNs);
            routes.MapRoute(name: "ApiV1Kundli", url: "api/v1/kundli", defaults: new { controller = "PortalApi", action = "Kundli" }, namespaces: rootNs);
            routes.MapRoute(name: "ApiV1Numerology", url: "api/v1/numerology", defaults: new { controller = "PortalApi", action = "Numerology" }, namespaces: rootNs);
            routes.MapRoute(name: "ApiV1Vastu", url: "api/v1/vastu", defaults: new { controller = "PortalApi", action = "Vastu" }, namespaces: rootNs);
            routes.MapRoute(name: "ApiV1Match", url: "api/v1/match", defaults: new { controller = "PortalApi", action = "Match" }, namespaces: rootNs);
            routes.MapRoute(name: "ApiV1Profiles", url: "api/v1/profiles", defaults: new { controller = "PortalApi", action = "Profiles" }, namespaces: rootNs);

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                namespaces: rootNs
            );
        }
    }
}
