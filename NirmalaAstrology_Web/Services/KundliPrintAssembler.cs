using System;
using System.Globalization;
using System.Security.Principal;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services.Reports;
using NirmalaAstrology_Web.ViewModels;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Builds a role-filtered print ViewModel from session birth data + workflow cache.
    /// Admin-only payloads are never attached for User/Guest.
    /// </summary>
    public sealed class KundliPrintAssembler
    {
        public KundliPrintViewModel Build(IPrincipal user, BirthDataSessionModel birth, KundliWorkflowResult workflow, bool autoPrint)
        {
            if (birth == null) throw new ArgumentNullException("birth");
            if (workflow == null) throw new ArgumentNullException("workflow");

            var role = KundliSectionCatalog.ResolveRole(user);
            var isAdmin = KundliSectionCatalog.IsAdmin(role);

            // Hard-enforce: strip admin-only branches for non-admin even if cache was stale.
            if (!isAdmin)
            {
                workflow.Bhava = null;
                workflow.Dasha = null;
                workflow.Vargas = null;
                workflow.Ashtakavarga = null;
                workflow.Ganit = null;
                if (workflow.Details != null)
                    workflow.Details.DatabaseContent = null;
            }

            var name = string.IsNullOrWhiteSpace(birth.Name) ? "Native" : birth.Name.Trim();
            var culture = CultureInfo.GetCultureInfo("en-IN");
            DateTime dob;
            try { dob = new DateTime(birth.Year, birth.Month, birth.Day); }
            catch { dob = DateTime.Today; }

            var vm = new KundliPrintViewModel
            {
                Role = role,
                VisibleSections = KundliSectionCatalog.GetVisibleSections(role),
                LimitedPublic = !isAdmin,
                AutoPrint = autoPrint,
                NativeName = name,
                Gender = string.IsNullOrWhiteSpace(birth.Gender) ? "Male" : birth.Gender.Trim(),
                BirthDateLabel = string.Format(culture, "{0:00}.{1:00}.{2}", birth.Day, birth.Month, birth.Year),
                BirthTimeLabel = string.Format(culture, "{0:00}:{1:00}", birth.Hours, birth.Minutes),
                PlaceLabel = string.IsNullOrWhiteSpace(birth.Place)
                    ? (birth.Country ?? "-")
                    : birth.Place + (string.IsNullOrWhiteSpace(birth.Country) ? "" : ", " + birth.Country),
                LongitudeLabel = birth.Longitude.ToString("0.00", CultureInfo.InvariantCulture)
                    + (birth.Longitude < 0 ? " WEST" : " EAST"),
                LatitudeLabel = birth.Latitude.ToString("0.00", CultureInfo.InvariantCulture)
                    + (birth.Latitude < 0 ? " SOUTH" : " NORTH"),
                DayOfWeek = dob.ToString("dddd", culture).ToUpperInvariant(),
                Birth = birth,
                Workflow = workflow
            };

            try
            {
                if (workflow.Calculation != null)
                {
                    var png = new NorthIndianKundliChartRenderer().RenderPng(workflow.Calculation, 900);
                    vm.LagnaChartPngBase64 = Convert.ToBase64String(png);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[KundliPrintAssembler chart] " + ex.Message);
            }

            return vm;
        }
    }
}
