using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NirmalaAstrology_Web.Models;
using NirmalaHoroscope;

namespace NirmalaAstrology_Web.Services.Reports
{
    /// <summary>Maps Varsh Phal web Result → A4 HoroscopeData.</summary>
    public static class VarshPhalHoroscopeMapper
    {
        public static HoroscopeData FromResult(BirthDataSessionModel birth, VarshPhalResult result)
        {
            var h = new HoroscopeData { Pack = ReportPack.Detailed };
            HoroscopeDataMapper.ApplyBranding(h);
            string name = birth != null && !string.IsNullOrWhiteSpace(birth.Name) ? birth.Name.Trim()
                : (result != null ? (result.NativeName ?? "Native") : "Native");
            h.Name = name;
            h.Gender = birth != null ? (birth.Gender ?? "") : "";
            if (birth != null && birth.Year > 1900)
                h.BirthDateTime = new DateTime(birth.Year, birth.Month, birth.Day, birth.Hours, birth.Minutes, 0);
            h.BirthPlace = birth != null ? (birth.Place ?? "") : "";
            h.LagnaName = result != null ? (result.VarshLagnaSignName ?? result.BirthLagnaSignName ?? "") : "";
            h.Nakshatra = result != null ? (result.VarshNakshatra ?? "") : "";
            h.ReportDate = DateTime.Today;

            h.BirthDetails.Add(new KeyValue("Name", h.Name));
            h.BirthDetails.Add(new KeyValue("Report", "Varsh Phal"));
            if (result != null)
            {
                h.BirthDetails.Add(new KeyValue("Target year", result.TargetYear.ToString(CultureInfo.InvariantCulture)));
                h.BirthDetails.Add(new KeyValue("Completed years", result.CompletedYears.ToString(CultureInfo.InvariantCulture)));
                h.BirthDetails.Add(new KeyValue("Varsh Parvesh", (result.ParveshDateText ?? "") + " " + (result.ParveshTimeText ?? "")));
                h.BirthDetails.Add(new KeyValue("Muntha", result.MunthaSignName ?? "—"));
                h.BirthDetails.Add(new KeyValue("Birth Lagna", result.BirthLagnaSignName ?? "—"));
                h.BirthDetails.Add(new KeyValue("Varsh Lagna", result.VarshLagnaSignName ?? "—"));
                h.BirthDetails.Add(new KeyValue("Birth Nakshatra", result.BirthNakshatra ?? "—"));
                h.BirthDetails.Add(new KeyValue("Varsh Nakshatra", result.VarshNakshatra ?? "—"));
            }

            if (result != null && result.VarshPlanets != null && result.VarshPlanets.Count > 0)
            {
                int lagna0 = 0;
                var lag = result.VarshPlanets.FirstOrDefault(p =>
                    p != null && p.Name != null
                    && (p.Name.IndexOf("Lagna", StringComparison.OrdinalIgnoreCase) >= 0
                        || p.Name.IndexOf("Asc", StringComparison.OrdinalIgnoreCase) >= 0));
                if (lag != null && lag.Sign > 0) lagna0 = lag.Sign - 1;
                else if (!string.IsNullOrEmpty(result.VarshLagnaSignName))
                    lagna0 = NameToSign0(result.VarshLagnaSignName);

                h.SpecialCharts.Add(BuildFromNamed("VARSH LAGNA KUNDALI", "Annual chart " + result.TargetYear, lagna0, result.VarshPlanets));

                var tb = new TableSection
                {
                    Title = "Varsh Graha Spasta",
                    Headers = new[] { "Planet", "Sign", "House", "Longitude" }
                };
                foreach (var p in result.VarshPlanets)
                {
                    if (p == null) continue;
                    tb.Rows.Add(new[]
                    {
                        p.Name ?? "",
                        p.SignName ?? "",
                        p.House.ToString(CultureInfo.InvariantCulture),
                        p.Longitude.ToString("0.00", CultureInfo.InvariantCulture)
                    });
                }
                h.Tables.Add(tb);
            }

            if (result != null && result.Mudda != null && result.Mudda.Count > 0)
            {
                var tb = new TableSection
                {
                    Title = "Mudda Dasha",
                    Headers = new[] { "Lord", "End", "Label" }
                };
                foreach (var m in result.Mudda)
                {
                    if (m == null) continue;
                    tb.Rows.Add(new[] { m.Lord ?? "", m.EndDate ?? "", m.Label ?? "" });
                }
                h.Tables.Add(tb);
            }

            if (result != null && result.Sahams != null && result.Sahams.Count > 0)
            {
                var tb = new TableSection
                {
                    Title = "Sahams",
                    Headers = new[] { "Saham", "Longitude", "R/A/K/V" }
                };
                foreach (var s in result.Sahams)
                {
                    if (s == null) continue;
                    tb.Rows.Add(new[]
                    {
                        s.Name ?? "",
                        s.Longitude.ToString("0.00", CultureInfo.InvariantCulture),
                        s.Rakv ?? ""
                    });
                }
                h.Tables.Add(tb);
            }

            if (result != null && result.Notes != null)
            {
                foreach (var n in result.Notes.Where(x => !string.IsNullOrWhiteSpace(x)))
                    h.Readings.Add(new ReadingSection("Note", n.Trim()));
            }

            HoroscopeDataMapper.LoadLogo(h);
            return h;
        }

        private static ExtraChart BuildFromNamed(string title, string sub, int lagna0, List<NamedLongitude> planets)
        {
            var chart = new ExtraChart
            {
                Title = title,
                Subtitle = sub,
                LagnaSign = ((lagna0 % 12) + 12) % 12,
                HouseLabels = new string[13]
            };
            var buckets = new List<string>[13];
            for (int i = 0; i < 13; i++) buckets[i] = new List<string>();
            if (planets != null)
            {
                foreach (var p in planets)
                {
                    if (p == null) continue;
                    if (p.Name != null && p.Name.IndexOf("Lagna", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                    int house = p.House;
                    if (house < 1 || house > 12)
                    {
                        int sign0 = p.Sign > 0 ? p.Sign - 1 : 0;
                        house = ((sign0 - chart.LagnaSign + 12) % 12) + 1;
                    }
                    string code = Short(p.Name);
                    if (!string.IsNullOrEmpty(code)) buckets[house].Add(code);
                }
            }
            for (int i = 1; i <= 12; i++)
                chart.HouseLabels[i] = string.Join(" ", buckets[i].ToArray());
            return chart;
        }

        private static string Short(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            if (name.StartsWith("Su", StringComparison.OrdinalIgnoreCase) || name.IndexOf("Sun", StringComparison.OrdinalIgnoreCase) >= 0) return "Su";
            if (name.StartsWith("Mo", StringComparison.OrdinalIgnoreCase) || name.IndexOf("Moon", StringComparison.OrdinalIgnoreCase) >= 0) return "Mo";
            if (name.StartsWith("Ma", StringComparison.OrdinalIgnoreCase) || name.IndexOf("Mar", StringComparison.OrdinalIgnoreCase) >= 0) return "Ma";
            if (name.StartsWith("Me", StringComparison.OrdinalIgnoreCase) || name.IndexOf("Mer", StringComparison.OrdinalIgnoreCase) >= 0) return "Me";
            if (name.StartsWith("Ju", StringComparison.OrdinalIgnoreCase) || name.IndexOf("Jup", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Guru", StringComparison.OrdinalIgnoreCase) >= 0) return "Ju";
            if (name.StartsWith("Ve", StringComparison.OrdinalIgnoreCase) || name.IndexOf("Ven", StringComparison.OrdinalIgnoreCase) >= 0) return "Ve";
            if (name.StartsWith("Sa", StringComparison.OrdinalIgnoreCase) || name.IndexOf("Sat", StringComparison.OrdinalIgnoreCase) >= 0) return "Sa";
            if (name.StartsWith("Ra", StringComparison.OrdinalIgnoreCase)) return "Ra";
            if (name.StartsWith("Ke", StringComparison.OrdinalIgnoreCase)) return "Ke";
            return name.Length <= 3 ? name : name.Substring(0, 2);
        }

        private static int NameToSign0(string name)
        {
            string[] signs = { "aries", "taurus", "gemini", "cancer", "leo", "virgo", "libra", "scorpio", "sagittarius", "capricorn", "aquarius", "pisces",
                "mesha", "vrishabha", "mithuna", "karka", "simha", "kanya", "tula", "vrishchika", "dhanu", "makara", "kumbha", "meena" };
            if (string.IsNullOrEmpty(name)) return 0;
            string n = name.Trim().ToLowerInvariant();
            for (int i = 0; i < 12; i++)
                if (n.IndexOf(signs[i], StringComparison.Ordinal) >= 0 || n.IndexOf(signs[i + 12], StringComparison.Ordinal) >= 0)
                    return i;
            return 0;
        }
    }
}
