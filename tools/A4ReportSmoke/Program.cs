using System;
using System.Drawing;
using System.IO;
using System.Linq;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Services;
using NirmalaAstrology_Web.Services.Reports;
using NirmalaHoroscope;
using PdfSharp.Pdf.IO;

namespace A4ReportSmoke
{
    class Program
    {
        static int Main()
        {
            int fails = 0;
            string outDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "out");
            Directory.CreateDirectory(outDir);

            Console.WriteLine("=== Desktop parity A4 (DETAILED / MEDIUM / OPT) ===");
            try
            {
                bool warm = PanchangCoreHost.WarmUp();
                Console.WriteLine("  WarmUp={0} path={1}", warm, PanchangCoreHost.EphemerisPath);
                fails += Ok("WarmUp", warm);

                fails += RunPack("DETAILED", ReportPack.Detailed, outDir, expectVargaPairs: true, expectSpecial: true, expectTables: true);
                fails += RunPack("MEDIUM", ReportPack.Medium, outDir, expectVargaPairs: true, expectSpecial: true, expectTables: false);
                fails += RunPack("OPT_KUNDLI", ReportPack.OptKundli, outDir, expectVargaPairs: false, expectSpecial: false, expectTables: false);
            }
            catch (Exception ex)
            {
                Console.WriteLine("FAIL  cases: " + ex);
                fails++;
            }

            Console.WriteLine(fails == 0 ? "RESULT: A4 PARITY OK" : ("RESULT: " + fails + " FAILED"));
            return fails == 0 ? 0 : 2;
        }

        static int RunPack(string choice, ReportPack pack, string outDir, bool expectVargaPairs, bool expectSpecial, bool expectTables)
        {
            int fails = 0;
            var birth = new BirthDataSessionModel
            {
                Name = "Patiala",
                Gender = "Male",
                Day = 8, Month = 2, Year = 1981, Hours = 7, Minutes = 47,
                Latitude = 30.3398, Longitude = 76.3869, Timezone = 5.5,
                Place = "Patiala",
                ReportChoice = choice
            };
            string wfChoice = choice == "OPT_KUNDLI" ? "OPT_KUNDLI" : (choice == "MEDIUM" ? "MEDIUM" : "DETAILED");
            var wf = new KundliWorkflowService().Generate(wfChoice, new KundliWorkflowRequest
            {
                Day = 8, Month = 2, Year = 1981, Hour = 7, Minute = 47,
                Latitude = 30.3398, Longitude = 76.3869, TimezoneOffset = 5.5
            });
            var data = HoroscopeDataMapper.FromWorkflow(birth, wf, pack);
            fails += Ok(choice + " planets", data.Planets != null && data.Planets.Count >= 9);

            if (expectVargaPairs)
            {
                fails += Ok(choice + " vargas>=14", data.VargaCharts != null && data.VargaCharts.Count >= 14);
                // Pairing: 16 charts → 8 MiniKundaliPairBlocks with ForceNewPage every 4 pairs → ~3 pages for vargas alone + front matter
            }
            else
            {
                fails += Ok(choice + " no vargas", data.VargaCharts == null || data.VargaCharts.Count == 0);
            }

            if (expectSpecial)
                fails += Ok(choice + " special>=6", data.SpecialCharts != null && data.SpecialCharts.Count >= 6);
            else
                fails += Ok(choice + " no special", data.SpecialCharts == null || data.SpecialCharts.Count == 0);

            if (expectTables)
                fails += Ok(choice + " tables", data.Tables != null && data.Tables.Count >= 1);
            else
                fails += Ok(choice + " no tables", data.Tables == null || data.Tables.Count == 0);

            var report = NirmalaHoroscopePdfRenderer.CreateReport(data, true);
            // DETAILED should NOT be ~23 one-chart pages; expect denser 2-up
            if (pack == ReportPack.Detailed)
            {
                fails += Ok(choice + " pages<=18", report.PageCount <= 18);
                fails += Ok(choice + " pages>=6", report.PageCount >= 6);
            }
            if (pack == ReportPack.OptKundli)
                fails += Ok(choice + " pages<=6", report.PageCount <= 6);

            string pdf = Path.Combine(outDir, choice + "_patiala.pdf");
            File.WriteAllBytes(pdf, NirmalaHoroscopeReportFacade.ToPdf(report, 120));
            using (var ms = new MemoryStream(File.ReadAllBytes(pdf)))
            using (var doc = PdfReader.Open(ms, PdfDocumentOpenMode.Import))
            {
                fails += Ok(choice + " pdf A4", Math.Abs(doc.Pages[0].Width.Millimeter - 210) < 1.5);
            }
            Console.WriteLine("  {0}: pages={1} special={2} varga={3} tables={4}",
                choice, report.PageCount,
                data.SpecialCharts != null ? data.SpecialCharts.Count : 0,
                data.VargaCharts != null ? data.VargaCharts.Count : 0,
                data.Tables != null ? data.Tables.Count : 0);
            return fails;
        }

        static int Ok(string name, bool pass)
        {
            Console.WriteLine((pass ? "PASS  " : "FAIL  ") + name);
            return pass ? 0 : 1;
        }
    }
}
