using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NirmalaAstrology_Web.Models;
using NirmalaHoroscope;

namespace NirmalaAstrology_Web.Services.Reports
{
    /// <summary>Maps Lal Kitab web Result → A4 HoroscopeData (letterhead + charts + remedies).</summary>
    public static class LalKitabHoroscopeMapper
    {
        public static HoroscopeData FromResult(BirthDataSessionModel birth, LalKitabResult result)
        {
            var h = new HoroscopeData { Pack = ReportPack.Detailed };
            HoroscopeDataMapper.ApplyBranding(h);
            string name = birth != null && !string.IsNullOrWhiteSpace(birth.Name) ? birth.Name.Trim()
                : (result != null && !string.IsNullOrWhiteSpace(result.NativeName) ? result.NativeName : "Native");
            h.Name = name;
            h.Gender = birth != null ? (birth.Gender ?? "") : "";
            if (birth != null && birth.Year > 1900)
                h.BirthDateTime = new DateTime(birth.Year, birth.Month, birth.Day, birth.Hours, birth.Minutes, 0);
            h.BirthPlace = birth != null ? (birth.Place ?? "") : "";
            h.LagnaName = result != null ? (result.LagnaSignName ?? "") : "";
            h.ReportDate = DateTime.Today;

            h.BirthDetails.Add(new KeyValue("Name", h.Name));
            h.BirthDetails.Add(new KeyValue("Report", "Lal Kitab"));
            if (result != null)
            {
                h.BirthDetails.Add(new KeyValue("Age year", result.AgeYear.ToString(CultureInfo.InvariantCulture)));
                h.BirthDetails.Add(new KeyValue("Remedy mode", result.RemedyMode ?? "—"));
                h.BirthDetails.Add(new KeyValue("Lagna", result.LagnaSignName ?? "—"));
                if (!string.IsNullOrWhiteSpace(result.BirthSummary))
                    h.BirthDetails.Add(new KeyValue("Birth", result.BirthSummary));
            }

            if (result != null && result.HouseRemap != null)
            {
                var remap = new List<KeyValue>();
                for (int i = 1; i <= 12 && i < result.HouseRemap.Length; i++)
                    remap.Add(new KeyValue("House " + i, "→ " + result.HouseRemap[i]));
                h.RashiDetails.AddRange(remap);
            }

            if (result != null && result.JanamPlanets != null && result.JanamPlanets.Count > 0)
            {
                int lagna0 = result.LagnaSign > 0 ? result.LagnaSign - 1 : 0;
                h.SpecialCharts.Add(BuildFromLkPlanets("JANAM KUNDALI (Lal Kitab)", "Birth chart remap", lagna0, result.JanamPlanets));
                h.VargaCharts.Add(BuildFromLkPlanets("VARSH KUNDALI (Lal Kitab)", "Year chart · age " + result.AgeYear,
                    lagna0, result.VarshPlanets ?? result.JanamPlanets));
            }

            if (result != null && result.Remedies != null)
            {
                foreach (var r in result.Remedies.Where(x => x != null && !string.IsNullOrWhiteSpace(x.Reading)))
                {
                    string title = (r.Planet ?? r.Code ?? "Planet") + " · House " + r.House;
                    h.Readings.Add(new ReadingSection(title, r.Reading.Trim()));
                }
            }
            if (result != null && result.Notes != null)
            {
                foreach (var n in result.Notes.Where(x => !string.IsNullOrWhiteSpace(x)))
                    h.Readings.Add(new ReadingSection("Note", n.Trim()));
            }

            HoroscopeDataMapper.LoadLogo(h);
            return h;
        }

        private static ExtraChart BuildFromLkPlanets(string title, string sub, int lagna0, List<LalKitabPlanetRow> planets)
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
                    int house = p.House;
                    if (house < 1 || house > 12)
                    {
                        int sign0 = p.Sign > 0 ? p.Sign - 1 : 0;
                        house = ((sign0 - chart.LagnaSign + 12) % 12) + 1;
                    }
                    string code = string.IsNullOrEmpty(p.Code) ? (p.Planet ?? "").Substring(0, Math.Min(2, (p.Planet ?? "XX").Length)) : p.Code;
                    if (code.Length > 3) code = code.Substring(0, 2);
                    buckets[house].Add(code);
                }
            }
            for (int h = 1; h <= 12; h++)
                chart.HouseLabels[h] = string.Join(" ", buckets[h].ToArray());
            return chart;
        }
    }
}
