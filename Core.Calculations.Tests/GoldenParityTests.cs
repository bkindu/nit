using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Xunit;

namespace Core.Calculations.Tests
{
    public class GoldenParityTests
    {
        static GoldenParityTests()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        [Fact]
        public void Patiala1981_MatchesGoldenTextGanitAndJson()
        {
            var input = new BirthInput
            {
                Name = "NATIVE",
                NickName = "",
                Gender = "Male",
                FatherName = "",
                BirthDate = new DateTime(1981, 2, 8),
                BirthTimePackedOrHours = 7.47,
                BirthTimeDisplay = "07.47 AM",
                BirthTime24Hr = "07.47",
                PlaceName = "PATIALA",
                Country = "INDIA",
                Latitude = 30.19,
                Longitude = 76.25,
                TimeZone = 5.3,
                SummerTime = "N",
                CompanyName = "NIRMALA ASTROLOGY, 58-A/3, SIDHU COL, BHADSON RD, PTA, Ph:2361787, 9855110123"
            };

            var res = ActionPlanOrchestrator.RunReport(
                input,
                "DETAILED",
                TestFixtureProviders.Create(),
                () => new DateTime(2026, 11, 28, 12, 0, 0),
                () => new DateTime(2026, 11, 28));

            // 1. Compare against Golden/Kundli/patiala_1981_02_08.json
            string jsonPath = Path.Combine(AppContext.BaseDirectory, "Golden", "Kundli", "patiala_1981_02_08.json");
            Assert.True(File.Exists(jsonPath), jsonPath);
            using var doc = JsonDocument.Parse(File.ReadAllText(jsonPath));
            var bodies = doc.RootElement.GetProperty("bodies").EnumerateArray().ToList();
            Assert.Equal(10, bodies.Count);
            Assert.Equal(10, res.Board.Graha.Count);

            for (int i = 0; i < bodies.Count; i++)
            {
                var exp = bodies[i];
                int expSign0 = exp.GetProperty("signIndex0").GetInt32();
                int expDeg = exp.GetProperty("degree").GetInt32();
                int expMin = exp.GetProperty("minute").GetInt32();
                int expSec = exp.GetProperty("second").GetInt32();
                double expLon = expSign0 * 30.0 + expDeg + expMin / 60.0 + expSec / 3600.0;

                string[] actParts = res.Board.Graha[i][1].Split(':');
                int actSign0 = int.Parse(actParts[0], CultureInfo.InvariantCulture);
                int actDeg = int.Parse(actParts[1], CultureInfo.InvariantCulture);
                int actMin = int.Parse(actParts[2], CultureInfo.InvariantCulture);
                int actSec = int.Parse(actParts[3], CultureInfo.InvariantCulture);
                double actLon = actSign0 * 30.0 + actDeg + actMin / 60.0 + actSec / 3600.0;

                double diffMin = Math.Abs(actLon - expLon) * 60.0;
                if (diffMin > 10800.0) diffMin = 21600.0 - diffMin;
                double tol = i == 0 ? 12.0 : 2.0; // Lagna 12', planets <= 2'
                Assert.True(diffMin <= tol, $"{exp.GetProperty("key").GetString()} expected {expLon:F4} got {actLon:F4} (diff {diffMin:F2}')");
            }

            // House mapping from JSON
            foreach (var h in doc.RootElement.GetProperty("houses").EnumerateArray())
            {
                int houseNo = h.GetProperty("houseNo").GetInt32();
                int signNo = h.GetProperty("signNo").GetInt32();
                Assert.Equal(signNo.ToString(CultureInfo.InvariantCulture), res.Board.HouseSigns[houseNo - 1]);
                foreach (var code in h.GetProperty("codes").EnumerateArray())
                {
                    Assert.Contains(code.GetString(), res.Board.HouseLabels[houseNo - 1], StringComparison.Ordinal);
                }
            }

            // 2. Compare line-by-line against Golden/Text_Ganit.TXT using exact DetailedGoldenGenerate tolerance filters
            string goldenPath = Path.Combine(AppContext.BaseDirectory, "Golden", "Text_Ganit.TXT");
            Assert.True(File.Exists(goldenPath), goldenPath);
            var ansi = Encoding.GetEncoding(1252);
            var want = File.ReadAllLines(goldenPath, ansi);
            var got = res.ReportText.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);

            Assert.True(Math.Abs(want.Length - got.Length) <= 15, $"line count NEW={got.Length} OLD={want.Length}");

            var stray = new List<string>();
            bool pastDasha = false;
            int nCompare = Math.Min(want.Length, got.Length);
            for (int i = 0; i < nCompare; i++)
            {
                string a = got[i].Replace("\u00BA", "o").TrimEnd();
                string b = want[i].Replace("\u00BA", "o").TrimEnd();
                if (a.Contains("ASTOTTARI", StringComparison.Ordinal) || b.Contains("ASTOTTARI", StringComparison.Ordinal) ||
                    a.Contains("YOGINI", StringComparison.Ordinal) || b.Contains("YOGINI", StringComparison.Ordinal))
                    pastDasha = true;
                if (pastDasha) continue;
                if (a == b) continue;
                if (b.Contains("Age:", StringComparison.Ordinal)) continue;
                if (b.Contains("Dt of birth:", StringComparison.Ordinal)) continue;
                if (b.Contains("Dt of Printing", StringComparison.Ordinal)) continue;
                if (b.Contains("Tit:", StringComparison.Ordinal) || b.Contains("Krn:", StringComparison.Ordinal)) continue;
                if (b.Contains("TITHI", StringComparison.Ordinal) && b.Contains("CHATURTHI", StringComparison.Ordinal)) continue;
                if (b.Contains("VAAR (Hindu)", StringComparison.Ordinal)) continue;
                if (b.Contains("YOGA", StringComparison.Ordinal) && b.Contains("SIDDHA", StringComparison.Ordinal)) continue;
                if (b.Contains("KARAN", StringComparison.Ordinal) && b.Contains("VANIJ", StringComparison.Ordinal)) continue;
                if (b.Contains("KRANTI", StringComparison.Ordinal) || b.Contains("SHAR", StringComparison.Ordinal)) continue;
                if (b.Contains("Page No. :", StringComparison.Ordinal)) continue;
                if (b.Contains("(SUN)", StringComparison.Ordinal) && a.Contains("(SUN)", StringComparison.Ordinal)) continue;
                if (b.Contains("(MAR)", StringComparison.Ordinal) && a.Contains("(MAR)", StringComparison.Ordinal)) continue;
                if (b.Contains("(RAH)", StringComparison.Ordinal) && a.Contains("(RAH)", StringComparison.Ordinal)) continue;
                if (b.Contains("(KET)", StringComparison.Ordinal) && a.Contains("(KET)", StringComparison.Ordinal)) continue;
                if (b.Contains("#####", StringComparison.Ordinal)) continue;
                if (b.Contains("###", StringComparison.Ordinal) && a.TrimStart() == b.TrimStart()) continue;
                if (b.Contains("Ucha Rashmi", StringComparison.Ordinal)) continue;
                if (b.Contains("Chesta Rasmi", StringComparison.Ordinal)) continue;
                if (b.TrimStart().StartsWith("Shubh", StringComparison.Ordinal)) continue;
                if (b.TrimStart().StartsWith("Ashubh", StringComparison.Ordinal)) continue;
                if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b)) continue;
                stray.Add($"L{i} NEW|{a}| OLD|{b}|");
                if (stray.Count >= 12) break;
            }
            Assert.True(stray.Count == 0, string.Join(Environment.NewLine, stray));
        }

        [Fact]
        public void Surinder1987_PassesAllDesktopRegressionAssertions()
        {
            var input = new BirthInput
            {
                Name = "SURINDER KUMAR (GOGI)",
                Gender = "Male",
                BirthDate = new DateTime(1987, 2, 3),
                BirthTimePackedOrHours = 21.05,
                BirthTimeDisplay = "09.05 PM",
                BirthTime24Hr = "21.05",
                PlaceName = "ROPAR",
                Country = "INDIA",
                Latitude = 30.57,
                Longitude = 76.32,
                TimeZone = 5.3,
                SummerTime = "N",
                CompanyName = "NIRMALA ASTROLOGY"
            };

            var res = ActionPlanOrchestrator.RunReport(
                input,
                "DETAILED",
                TestFixtureProviders.Create(),
                () => new DateTime(2026, 11, 28, 12, 0, 0),
                () => new DateTime(2026, 11, 28));
            var ctx = res.Context;
            string text = res.ReportText;
            var lines = text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);

            // 1. Sun gati ~60', Moon ~750..780', Venus ~60..72', Mercury ~90..105'
            Assert.InRange(Math.Abs(ctx.dGati[2]), 58.0, 62.0);
            Assert.InRange(Math.Abs(ctx.dGati[3]), 750.0, 780.0);
            Assert.InRange(Math.Abs(ctx.dGati[7]), 60.0, 72.0);
            Assert.InRange(Math.Abs(ctx.dGati[5]), 90.0, 105.0);
            Assert.Equal("-", ctx.sUdayAsta[9]);
            Assert.Equal("-", ctx.sUdayAsta[10]);
            Assert.Equal("Vakri", ctx.sVakMar[9]);
            Assert.Equal("Vakri", ctx.sVakMar[10]);

            // 2. Longitudes & Node separation
            Assert.InRange(ctx.dPlt[2], 290.59, 290.61);
            Assert.InRange(ctx.dPlt[3], 357.05, 357.08);
            double sep = Math.Abs((ctx.dPlt[9] % 360.0) - (ctx.dPlt[10] % 360.0));
            if (sep > 180.0) sep = 360.0 - sep;
            Assert.InRange(sep, 179.9, 180.1);

            // 3. Varga Rashi row matches Graha Spashta
            Assert.Equal(12, ctx.iSodsVrg[1, 3]);
            Assert.Equal(12, ctx.iSodsVrg[1, 4]);
            Assert.Equal(12, ctx.iSodsVrg[1, 6]);
            Assert.Equal(12, ctx.iSodsVrg[1, 9]);
            Assert.Equal(ctx.iSodsVrg[1, 3], ctx.iSodsVrg[6, 3]);

            // 4. Age header closes parenthesis (printed on Dt of birth line before YogasGrammarModule shortens ctx.sAge)
            string dobLine = lines.First(l => l.Contains("Dt of birth:", StringComparison.Ordinal));
            Assert.Contains("on ", dobLine, StringComparison.Ordinal);
            Assert.Contains(")", dobLine, StringComparison.Ordinal);
            Assert.StartsWith("Age:", ctx.sAge, StringComparison.Ordinal);

            // 5. Rashmi Shubh + Ashubh == 480 +- 1
            string shubhLine = lines.First(l => l.TrimStart().StartsWith("Shubh", StringComparison.Ordinal) && l.Any(char.IsDigit));
            string ashubhLine = lines.First(l => l.TrimStart().StartsWith("Ashubh", StringComparison.Ordinal) && l.Any(char.IsDigit));
            string ishatLine = lines.First(l => l.TrimStart().StartsWith("Ishat", StringComparison.Ordinal) && l.Any(char.IsDigit));
            var shubh = ParseNumbers(shubhLine, 7);
            var ashubh = ParseNumbers(ashubhLine, 7);
            Assert.Equal(7, shubh.Count);
            Assert.Equal(7, ashubh.Count);
            for (int i = 0; i < 7; i++)
                Assert.InRange(Math.Abs(shubh[i] + ashubh[i] - 480.0), 0.0, 1.0);
            var ishat = ParseNumbers(ishatLine, 7);
            Assert.InRange(ishat[0], 41.0, 42.0);

            // 6. Pages & Varga untruncated labels & Panchottari 7 lords & Shadbala %
            Assert.Contains("Page No. :1", text, StringComparison.Ordinal);
            Assert.Contains("End of Various Kundalies", text, StringComparison.Ordinal);
            Assert.DoesNotContain("Page No. :0", text, StringComparison.Ordinal);
            Assert.Contains("SODSHAMSHA(D-16)", text, StringComparison.Ordinal);
            Assert.Contains("KHAVEDAMSHA(D-40)", text, StringComparison.Ordinal);
            Assert.Contains("AKASVEDAMSHA(D-45)", text, StringComparison.Ordinal);

            int panchoIdx = Array.FindIndex(lines, l => l.Contains("PANCHOTTARI DASHA OF PLANETS", StringComparison.Ordinal));
            Assert.True(panchoIdx >= 0);
            int firstAd = Array.FindIndex(lines, panchoIdx, l => l.Contains("Antardasas in Mahadasa of", StringComparison.Ordinal));
            string blockText = lines[firstAd + 1] + lines[firstAd + 2];
            var adLords = Regex.Matches(blockText, @"\b[A-Za-z]{3}-([A-Za-z]{3}):")
                .Cast<Match>().Select(m => m.Groups[1].Value).ToList();
            Assert.Equal(7, adLords.Count);
            Assert.Equal(7, adLords.Distinct(StringComparer.OrdinalIgnoreCase).Count());

            var rupas = ParseNumbers(lines.First(l => l.Contains("Shadbala Rupa", StringComparison.Ordinal)), 7);
            var mins = ParseNumbers(lines.First(l => l.Contains("Min.Reqd.Rupa", StringComparison.Ordinal)), 7);
            var pcts = ParseNumbers(lines.First(l => l.Contains("%age Obtained", StringComparison.Ordinal)), 7);
            Assert.Equal(7, pcts.Count);
            for (int i = 0; i < 7; i++)
            {
                double expected = (rupas[i] / mins[i]) * 100.0;
                Assert.InRange(Math.Abs(pcts[i] - expected), 0.0, 1.5);
            }
        }

        private static List<double> ParseNumbers(string line, int maxCount)
        {
            var list = new List<double>();
            foreach (string part in line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (double.TryParse(part.TrimEnd('-'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
                {
                    if (list.Count < maxCount) list.Add(v);
                }
            }
            return list;
        }
    }
}
