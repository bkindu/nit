using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Xunit;

namespace Core.Calculations.Tests
{
    public class BatchBCalcTests
    {
        private static readonly AstroProviders Providers = TestFixtureProviders.Create();

        private static BirthInput SampleMale() => new BirthInput
        {
            Name = "AARAV SHARMA",
            Gender = "Male",
            BirthDate = new DateTime(1990, 5, 15),
            BirthTimePackedOrHours = 14.30,
            PlaceName = "PATIALA",
            Country = "INDIA",
            Latitude = 30.20,
            Longitude = 76.24,
            TimeZone = 5.30,
            SummerTime = "N"
        };

        private static BirthInput SampleFemale() => new BirthInput
        {
            Name = "MEERA VERMA",
            Gender = "Female",
            BirthDate = new DateTime(1992, 8, 22),
            BirthTimePackedOrHours = 9.15,
            PlaceName = "PATIALA",
            Country = "INDIA",
            Latitude = 30.20,
            Longitude = 76.24,
            TimeZone = 5.30,
            SummerTime = "N"
        };

        // =========================================================================
        // 1. NumerologyEngine (10+ checks + VB.NET NumerologyTests parity)
        // =========================================================================

        [Fact]
        public void Numerology_RejectsEmptyAndInvalidInput()
        {
            Assert.Equal("Run from Main-Menu. Inputs are Date of birth, Name(optional)", NumerologyCheck.Reject("", "", false));
            Assert.Equal("Name is required.", NumerologyCheck.Reject("", "15.05.1990", false));
            Assert.Equal("Name can contain letters, spaces and dots only.", NumerologyCheck.Reject("AARAV 123", "15.05.1990", false));
            Assert.Equal(string.Empty, NumerologyCheck.Reject("PB11AB1234", "15.05.1990", true));
            Assert.Equal(string.Empty, NumerologyCheck.Reject("AARAV SHARMA", "15.05.1990", false));
        }

        [Fact]
        public void Numerology_ChaldeanAndPythagoreanAndRootReduction()
        {
            Assert.Equal(4, NumerologyEngine.FnCalcRootNum(22));
            Assert.Equal(9, NumerologyEngine.FnCalcRootNum(18));
            Assert.Equal(1, NumerologyEngine.FnCalcRootNum(19));

            var res = NumerologyEngine.Calculate("INDU SHARMA", "19.07.1985");
            Assert.Equal(1, res.BirthNumber);
            Assert.Equal(4, res.LifePathNumber);
            Assert.True(res.NameNumber >= 1 && res.NameNumber <= 9);
            Assert.True(res.PyramidNumber >= 1 && res.PyramidNumber <= 9);
            Assert.True(res.SoulUrgeNumber >= 1 && res.SoulUrgeNumber <= 9);
            Assert.Equal("Friendly", NumerologyEngine.FnCalcFriendship(1, 3));
            Assert.Equal("Unfortunate", NumerologyEngine.FnCalcFriendship(4, 8));

            int vehicleRoot = NumerologyEngine.CalcVehicleOrPanRootNumber("PB11AB1234");
            int panRoot = NumerologyEngine.CalcVehicleOrPanRootNumber("ABCDE1234F");
            Assert.True(vehicleRoot >= 1 && vehicleRoot <= 9);
            Assert.True(panRoot >= 1 && panRoot <= 9);

            var ctx = new AstroContext(Providers);
            ctx.ApplyBirthInput(new BirthInput { Name = "INDU SHARMA", BirthDate = new DateTime(1985, 7, 19), BirthTimePackedOrHours = 10.0 });
            var rep = NumerologyEngine.RunReport(ctx);
            Assert.Contains("L I F E   R E A D I N G  -  N U M E R O L O G Y", rep.FullText);
            Assert.Contains("PYRAMID OF YOUR NAME", rep.FullText);
            Assert.Contains("ESSENCE NUMBER", rep.FullText);
            Assert.True(rep.Sections.Count >= 5);
        }

        [Fact]
        public void Numerology_AllLifePathsAndBirthDayParagraphsPopulated()
        {
            for (int day = 1; day <= 31; day++)
                Assert.False(string.IsNullOrWhiteSpace(NumerologyEngine.BirthDayParagraph(day)));
            for (int lp = 1; lp <= 9; lp++)
                Assert.False(string.IsNullOrWhiteSpace(NumerologyEngine.LifePathParagraph(lp)));
            for (int e = 1; e <= 9; e++)
                Assert.False(string.IsNullOrWhiteSpace(NumerologyEngine.EssenceParagraph(e)));
            for (int c = 0; c <= 8; c++)
                Assert.False(string.IsNullOrWhiteSpace(NumerologyEngine.ChallengeParagraph(c)));
        }

        // =========================================================================
        // 2. BioRhythmsEngine (3 cycles, row counts, legacy formatting parity)
        // =========================================================================

        [Fact]
        public void BioRhythms_Produces3CyclesAndAllRows()
        {
            var ctx = new AstroContext(Providers) { NowProvider = () => new DateTime(2024, 6, 15, 10, 0, 0) };
            ctx.ApplyBirthInput(SampleMale());
            AstronomyFunctions.Basic_Astronomy_Calc(ctx);

            var res = BioRhythmsEngine.Calculate(ctx);
            Assert.True(res.DaysElapsed > 12000);
            Assert.Equal(16, res.PhysicalRows.Count);
            Assert.Equal(12, res.EmotionalRows.Count);
            Assert.Equal(12, res.IntellectualRows.Count);
            Assert.Contains("BIORYTHMS", res.ReportText);
            Assert.Contains("PHYSICAL CYCLE", res.ReportText);
            Assert.Contains("EMOTIONAL CYCLE", res.ReportText);
            Assert.Contains("INTELLECTUAL CYCLE", res.ReportText);
            // Physical col 2 intentional reuse of col 1 date
            Assert.Equal(res.PhysicalRows[0].AscendingDates[0], res.PhysicalRows[0].AscendingDates[1]);
        }

        // =========================================================================
        // 3. LalKitabEngine (Json Digits + Janam/Varsh + Punjabi/English/Hindi)
        // =========================================================================

        [Fact]
        public void LalKitab_ValidAgeYearBuildsJanamAndVarshAndSheet()
        {
            var ctx = new AstroContext(Providers);
            ctx.ApplyBirthInput(SampleMale());
            AstronomyFunctions.Basic_Astronomy_Calc(ctx);

            var res = LalKitabEngine.Calculate(ctx, true, "E", 2024);
            Assert.Equal(34, res.YearOfAge);
            Assert.Contains("JANAM", res.ReportText);
            Assert.Contains("VARSH", res.ReportText);
            Assert.Contains("LAL-KITAB", res.ReportText);
            Assert.NotNull(res.Sheet);
            Assert.Equal("34", res.Sheet.YearOfAge);

            var punjabiRes = LalKitabEngine.Calculate(ctx, true, "P", 2024);
            Assert.Contains("Punjabi", punjabiRes.ReportText, StringComparison.OrdinalIgnoreCase);

            var hindiRes = LalKitabEngine.Calculate(ctx, true, "H", 2024);
            Assert.Contains("not available", hindiRes.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void LalKitab_OutOfRangeYearEmitsExactMissingRowNotice()
        {
            var ctx = new AstroContext(Providers);
            ctx.ApplyBirthInput(SampleMale());
            AstronomyFunctions.Basic_Astronomy_Calc(ctx);

            var res = LalKitabEngine.Calculate(ctx, true, "E", 1985);
            Assert.Contains("The table covers years 1 to 110", res.ReportText);
            Assert.Contains("The table covers years 1 to 110", res.ErrorMessage);
        }

        // =========================================================================
        // 4. VarshPhalEngine (Mudda, 19 Sahams, Muntha, Tripataka, Panch-Adhikari)
        // =========================================================================

        [Fact]
        public void VarshPhal_ComputesMuddaSahamsMunthaHarshBalaAndSummary()
        {
            var ctx = new AstroContext(Providers);
            ctx.ApplyBirthInput(SampleMale());
            AstronomyFunctions.Basic_Astronomy_Calc(ctx);

            var res = VarshPhalEngine.Calculate(ctx, "2024", "E");
            Assert.Equal(34, res.CompletedYears);
            Assert.Equal(35, res.AgeYear);
            Assert.True(res.MunthaRashi >= 0 && res.MunthaRashi <= 12);
            Assert.Equal(19, res.Sahams.Count);
            Assert.Equal(9, res.MuddaDashas.Count);
            Assert.Contains("VARSH PHAL", res.ReportText);
            Assert.Contains("TRIPTAKA CHAKAR", res.ReportText);
            Assert.Contains("PANCH-ADHIKARI", res.ReportText);
            Assert.NotNull(res.Summary);
            Assert.Equal("35", res.Summary.YearOfAge);
        }

        // =========================================================================
        // 5. PalmistryEngine & PalmCatalog (real App_Data/PalmIndex.txt + JSON)
        // =========================================================================

        [Fact]
        public void Palmistry_CatalogParsesAppDataIndexAndBuildsReport()
        {
            string rawIndex = Providers.PalmIndex.ReadText("PalmIndex.txt");
            var catalog = PalmCatalog.Parse(rawIndex);
            Assert.True(catalog.Count >= 5);
            Assert.Equal("D4", PalmCatalog.CodeOf("from Mount of Jupiter and less spaced from line of Life (D4)"));
            Assert.Equal(57, PalmCatalog.Mounts().Count);
            Assert.Equal(10, PalmCatalog.Remedies().Count);
            Assert.Equal(10, PalmCatalog.Luckies().Count);
            Assert.Equal(11, PalmCatalog.Tabs().Count);

            var ctx = new AstroContext(Providers) { sNativeName = "AARAV SHARMA" };
            var draft = PalmistryEngine.BuildReport(ctx, new[] { "D4", "H4", "L1", "S1", "TS" }, "SR", "SRU", "L1", "E");
            Assert.Contains("PALM READING OF AARAV SHARMA", draft.Report);
            Assert.True(draft.Pieces.Count >= 5);
            Assert.Contains("head line is separated", draft.Report, StringComparison.OrdinalIgnoreCase);
        }

        // =========================================================================
        // 6. GraphologyEngine (all 21 traits + quirky section 19 parity)
        // =========================================================================

        [Fact]
        public void Graphology_BuildsFull21SectionReport()
        {
            Assert.True(GraphologyOptions.Margins.Length > 5);
            Assert.True(GraphologyOptions.Signatures.Length == 20);
            var ctx = new AstroContext(Providers) { sNativeName = "AARAV SHARMA" };
            var input = new GraphologyInput
            {
                NativeName = "AARAV SHARMA",
                Margins = GraphologyOptions.Margins[0],
                Size = GraphologyOptions.Size[0],
                Slant = GraphologyOptions.Slant[1],
                Regularity = GraphologyOptions.Regularity[0],
                Legibility = GraphologyOptions.Legibility[0],
                Pressure = GraphologyOptions.Pressure[0],
                Zones = GraphologyOptions.Zones[0],
                ZoneDominating = GraphologyOptions.ZoneDominating[0],
                Lines = GraphologyOptions.Lines[0],
                LineDirection = GraphologyOptions.LineDirection[1],
                LinesSpace = GraphologyOptions.LinesSpace[0],
                WidthWords = GraphologyOptions.WidthWords[0],
                TerminalOfWords = GraphologyOptions.TerminalOfWords[0],
                ThinThickWords = GraphologyOptions.ThinThickWords[0],
                WidthOfLetters = GraphologyOptions.WidthOfLetters[0],
                JoiningLetters = GraphologyOptions.JoiningLetters[0],
                FormsOfLetters = GraphologyOptions.FormsOfLetters[0],
                TypeOfLoops = GraphologyOptions.TypeOfLoops[0],
                LoopUpper = GraphologyOptions.LoopUpper[0],
                LowerLoop = GraphologyOptions.LowerLoop[0],
                Signatures = GraphologyOptions.Signatures[0]
            };
            string rep = GraphologyEngine.BuildReport(ctx, input);
            Assert.Contains("NIRMALA ASTROLOGY", rep);
            Assert.Contains("Margins", rep);
            Assert.Contains("SIGNATURES", rep);
        }

        // =========================================================================
        // 7. MatchMakingEngine (Match_Making + Print2Kundlies + MatchReportReader)
        // =========================================================================

        [Fact]
        public void MatchMaking_CalculatesKootsManglik2KundliesAndParsesSheet()
        {
            var res = MatchMakingEngine.Calculate(SampleMale(), SampleFemale(), Providers, includeMarriageMuhurat: true);
            Assert.True(res.TotalGunNormal >= 0 && res.TotalGunNormal <= 36);
            Assert.True(res.TotalGunAfterCancellation >= res.TotalGunNormal);
            Assert.False(string.IsNullOrWhiteSpace(res.GunVerdict));
            Assert.False(string.IsNullOrWhiteSpace(res.ManglikVerdict));
            Assert.Contains("ASATA KOOT MILAN", res.ReportText);
            Assert.Contains("FINAL REPORT", res.ReportText);
            Assert.Contains("BOYs JANAM KUNDALI", res.ReportText);

            Assert.NotNull(res.Sheet);
            Assert.True(res.Sheet.SplitOk);
            Assert.Equal(8, res.Sheet.Koots.Count);
            Assert.Equal("AARAV SHARMA", res.Sheet.MaleName);
            Assert.Equal("MEERA VERMA", res.Sheet.FemaleName);
            Assert.True(res.Sheet.Facts.Count >= 10);
            Assert.True(res.Sheet.Findings.Count >= 10);

            var lines = MatchFilesHelper.ParseCsvLines("\"Boy A\",\"15.05.1990\",\"14.30\",\"PATIALA\"\n\"Girl B\",\"22.08.1992\",\"09.15\",\"DELHI\"");
            Assert.Equal(2, lines.Count);
            Assert.Equal("Boy A", lines[0].PersonName);
        }

        // =========================================================================
        // 8. MuhuratKaalEngine (Tables, Search, Parsers, DayRules, TodayzKaalShudhi)
        // =========================================================================

        [Fact]
        public void Muhurat_TablesSearchAndImportParsersWork()
        {
            Assert.Equal("04.30 pm to 06.00 pm", RahuKaalTable.Clock(1));
            Assert.Equal("Ravivaar Sunday", HinduVaar.Name(1));
            Assert.Equal(8, ChaturGhatika.DayNames(1).Count);
            Assert.Equal(10, MuhuratKind.All().Count);
            Assert.True(MuhuratDate.TryParse("15.05.2024", "dd.MM.yyyy", out var parsedDt));
            Assert.Equal(new DateTime(2024, 5, 15), parsedDt);

            Assert.True(ImportParsers.TryTime("09:30 am", out var t1));
            Assert.Equal(new TimeSpan(9, 30, 0), t1);
            Assert.True(ImportParsers.TryTime("04.45 pm", out var t2));
            Assert.Equal(new TimeSpan(16, 45, 0), t2);

            string csv = "type_code,muhurat_date,from_time,to_time,mode,remark\nGRIH_ARAMBH,15.05.2024,09:00,11:00,RANGE,Good\n";
            var prev = ImportParsers.Parse(ImportParsers.SpecialKind, csv, "dd.MM.yyyy", ",");
            Assert.False(prev.Blocked);
            Assert.Equal(1, prev.Importable());

            string detailSample = "May 15, 2024:\nSunrise at 05:30, Sunset at 19:15, Rahukala: 12:22 - 14:05,";
            var detPrev = PanchangFileParser.Read(detailSample);
            Assert.Equal(PanchangFileParser.DetailSource, detPrev.Kind);
            Assert.Single(detPrev.ParsedDays);

            var rahuHits = MuhuratSearch.Rahu(new DateTime(2024, 1, 1), d => (int)d.DayOfWeek + 1, _ => "");
            Assert.Equal(365, rahuHits.Count);
        }

        [Fact]
        public void Muhurat_DayRuleAndTodayzKaalShudhiProduceAuthenticOutput()
        {
            var ctx = new AstroContext(Providers);
            string abhijit = MuhuratKaalEngine.RunDayRule(ctx, "ABHIJIT", new DateTime(2024, 5, 14), "PATIALA         INDIA       30.20   76.24   5.3 N", true);
            Assert.Contains("ABHIJIT MUHURATA FOR 14.05.2024", abhijit);

            string kaal = MuhuratKaalEngine.TodayzKaalShudhiMain(ctx, new DateTime(2024, 5, 15), "PATIALA         INDIA       30.20   76.24   5.3 N", "Max_Report");
            Assert.Contains("HINDU DRIK PANCHANG FOR 15.05.2024", kaal);
            Assert.Contains("CHATUR-GHATIKA", kaal);
            Assert.Contains("MINUTE PANCHANGA", kaal);
            Assert.Contains("RAHU KALA", kaal);

            double rise = MuhuratKaalEngine.LgnRiseTime(ctx, new DateTime(2024, 5, 15), 76.4, 30.33, 60.0, 5.5);
            Assert.True(rise >= 0 && rise < 24.0);
        }

        // =========================================================================
        // 9. PhalitAndResearchEngine (Text_Phalit 16 modes + YogResearch)
        // =========================================================================

        [Fact]
        public void Phalit_GeneratesAll16ModesAndYutiNoOp()
        {
            var ctx = new AstroContext(Providers);
            ctx.ApplyBirthInput(SampleMale());
            AstronomyFunctions.Basic_Astronomy_Calc(ctx);

            string all = PhalitAndResearchEngine.GeneratePhalitReport(ctx, "ALL", "E");
            Assert.Contains("RASHI PHAL", all);
            Assert.Contains("BIRTH NUMBER", all);
            Assert.Contains("SADE SATI", all);
            Assert.Contains("REMEDIAL MEASURES", all);

            string punjabiDasha = PhalitAndResearchEngine.GeneratePhalitReport(ctx, "DASHA", "P");
            Assert.Contains("Not available in Punjabi", punjabiDasha);

            string yuti = PhalitAndResearchEngine.GeneratePhalitReport(ctx, "YUTI", "E");
            Assert.Equal(string.Empty, yuti);

            string pastBirth = PhalitAndResearchEngine.GeneratePhalitReport(ctx, "PAST_BIRTH", "E");
            Assert.False(string.IsNullOrWhiteSpace(pastBirth));

            string gochar = PhalitAndResearchEngine.GeneratePhalitReport(ctx, "GOCHAR", "E", new DateTime(2020, 1, 1), new DateTime(2022, 1, 1));
            Assert.Contains("GOCHAR PHAL", gochar);
        }

        [Fact]
        public void YogResearch_QueriesNativesAndEvaluatesCasesAndRemarks()
        {
            var natives = Providers.RecordNatives.GetAll();
            Assert.True(natives.Count > 0);

            var byCase1 = PhalitAndResearchEngine.RunResearchQuery(natives, new PhalitAndResearchEngine.ResearchQueryRequest
            {
                CaseNumber = 1,
                PlanetA = 2,
                HouseNo = 1
            });
            Assert.NotNull(byCase1);

            var byRemarks = PhalitAndResearchEngine.RunResearchQuery(natives, new PhalitAndResearchEngine.ResearchQueryRequest
            {
                CaseNumber = 9,
                RashiNo = 1,
                DirectRemarksSearch = true,
                SphereSearch = "FEVER"
            });
            Assert.NotNull(byRemarks);

            // Case 38 guard: invalid houseNo returns cleanly without IndexOutOfRangeException
            var guard38 = PhalitAndResearchEngine.RunResearchQuery(natives, new PhalitAndResearchEngine.ResearchQueryRequest
            {
                CaseNumber = 38,
                HouseNo = 0
            });
            Assert.Empty(guard38);
        }

        // =========================================================================
        // 10. ActionPlanOrchestrator standalone fallback routing for Batch B
        // =========================================================================

        [Fact]
        public void ActionPlan_RoutesExtraChoicesWithoutDelegate()
        {
            var bio = ActionPlanOrchestrator.RunReport(SampleMale(), "BIORHYTHMS", Providers, nowProvider: () => new DateTime(2024, 6, 15));
            Assert.Contains("BIORYTHMS", bio.ReportText);

            var lk = ActionPlanOrchestrator.RunReport(SampleMale(), "LALKITAB", Providers, todayProvider: () => new DateTime(2024, 6, 15));
            Assert.Contains("LAL-KITAB", lk.ReportText);

            var vp = ActionPlanOrchestrator.RunReport(SampleMale(), "VARSH", Providers, todayProvider: () => new DateTime(2024, 6, 15));
            Assert.Contains("VARSH PHAL", vp.ReportText);

            var nm = ActionPlanOrchestrator.RunReport(SampleMale(), "NUMEROLOGY", Providers);
            Assert.Contains("N U M E R O L O G Y", nm.ReportText);

            var ph = ActionPlanOrchestrator.RunReport(SampleMale(), "PHALIT", Providers);
            Assert.Contains("RASHI PHAL", ph.ReportText);
        }

        // =========================================================================
        // 11. 10+ Multi-Case Theory Matrices Across Batch B Engines
        // =========================================================================

        [Theory]
        [InlineData("INDU SHARMA", "19.07.1985", 1, 4)]
        [InlineData("AARAV SHARMA", "15.05.1990", 6, 3)]
        [InlineData("MEERA VERMA", "22.08.1992", 4, 6)]
        [InlineData("SURINDER PAL", "03.02.1987", 3, 3)]
        [InlineData("RAJESH KUMAR", "08.02.1981", 8, 2)]
        [InlineData("PRIYA NAIR", "29.11.1999", 2, 5)]
        [InlineData("VIKRAM SINGH", "10.10.2001", 1, 5)]
        [InlineData("ANITA DESAI", "01.01.2000", 1, 4)]
        [InlineData("HARPREET KAUR", "14.04.1978", 5, 7)]
        [InlineData("DEVENDRA JOSHI", "28.12.1965", 1, 7)]
        public void Numerology_10Cases_BirthAndLifePathMatchDesktop(string name, string dob, int expectedBirth, int expectedLifePath)
        {
            var res = NumerologyEngine.Calculate(name, dob);
            Assert.Equal(expectedBirth, res.BirthNumber);
            Assert.Equal(expectedLifePath, res.LifePathNumber);
            Assert.InRange(res.NameNumber, 1, 9);
            Assert.InRange(res.PyramidNumber, 1, 9);
            Assert.InRange(res.SoulUrgeNumber, 1, 9);
            Assert.InRange(res.CompoundNumber, 1, 999);
        }

        [Theory]
        [InlineData(1990, 5, 15, 2024, 6, 15)]
        [InlineData(1981, 2, 8, 2024, 1, 1)]
        [InlineData(1987, 2, 3, 2025, 3, 21)]
        [InlineData(2000, 2, 29, 2026, 2, 28)]
        [InlineData(1975, 12, 22, 2024, 12, 25)]
        [InlineData(1995, 7, 19, 2023, 8, 15)]
        [InlineData(2010, 1, 19, 2026, 11, 28)]
        [InlineData(1968, 8, 3, 2025, 11, 11)]
        [InlineData(1999, 9, 9, 2024, 9, 9)]
        [InlineData(1985, 4, 14, 2027, 5, 1)]
        public void BioRhythms_10Cases_ProduceValidThreeCycleRows(int by, int bm, int bd, int cy, int cm, int cd)
        {
            var ctx = new AstroContext(Providers) { NowProvider = () => new DateTime(cy, cm, cd) };
            ctx.ApplyBirthInput(new BirthInput { Name = "TEST", BirthDate = new DateTime(by, bm, bd), BirthTimePackedOrHours = 12.0 });
            var res = BioRhythmsEngine.Calculate(ctx);
            Assert.True(res.DaysElapsed >= 0);
            Assert.Equal(16, res.PhysicalRows.Count);
            Assert.Equal(12, res.EmotionalRows.Count);
            Assert.Equal(12, res.IntellectualRows.Count);
            Assert.Contains("BIORYTHMS", res.ReportText);
        }

        [Theory]
        [InlineData(1991, 1)]
        [InlineData(1995, 5)]
        [InlineData(2000, 10)]
        [InlineData(2007, 17)]
        [InlineData(2014, 24)]
        [InlineData(2020, 30)]
        [InlineData(2024, 34)]
        [InlineData(2035, 45)]
        [InlineData(2050, 60)]
        [InlineData(2099, 109)]
        public void LalKitab_10Cases_AgeSweepProducesBothCharts(int targetYear, int expectedAge)
        {
            var ctx = new AstroContext(Providers);
            ctx.ApplyBirthInput(SampleMale());
            AstronomyFunctions.Basic_Astronomy_Calc(ctx);
            var res = LalKitabEngine.Calculate(ctx, true, "E", targetYear);
            Assert.Equal(expectedAge, res.YearOfAge);
            Assert.NotNull(res.Sheet);
            Assert.True(res.Sheet.SplitOk);
            Assert.Contains("JANAM KUNDLI", res.ReportText);
            Assert.Contains("VARSH KUNDLI", res.ReportText);
        }

        [Theory]
        [InlineData(1991, 2)]
        [InlineData(1995, 6)]
        [InlineData(2000, 11)]
        [InlineData(2007, 18)]
        [InlineData(2015, 26)]
        [InlineData(2020, 31)]
        [InlineData(2024, 35)]
        [InlineData(2025, 36)]
        [InlineData(2030, 41)]
        [InlineData(2040, 51)]
        public void VarshPhal_10Cases_ComputeMuddaAnd19Sahams(int varshYear, int expectedAgeYear)
        {
            var ctx = new AstroContext(Providers);
            ctx.ApplyBirthInput(SampleMale());
            AstronomyFunctions.Basic_Astronomy_Calc(ctx);
            var res = VarshPhalEngine.Calculate(ctx, varshYear.ToString(CultureInfo.InvariantCulture), "E");
            Assert.Equal(expectedAgeYear, res.AgeYear);
            Assert.Equal(19, res.Sahams.Count);
            Assert.NotNull(res.Summary);
            Assert.Equal(expectedAgeYear.ToString(CultureInfo.InvariantCulture), res.Summary.YearOfAge);
            Assert.Contains("VARSH PHAL", res.ReportText);
        }

        [Theory]
        [InlineData(1990, 5, 15, 14.30, 1992, 8, 22, 9.15)]
        [InlineData(1981, 2, 8, 7.47, 1984, 4, 18, 16.10)]
        [InlineData(1987, 2, 3, 21.05, 1989, 11, 12, 6.45)]
        [InlineData(1994, 2, 3, 17.58, 1996, 3, 15, 11.20)]
        [InlineData(1995, 5, 12, 14.20, 1997, 7, 25, 18.05)]
        [InlineData(1982, 5, 15, 8.12, 1986, 1, 29, 10.10)]
        [InlineData(1975, 12, 22, 23.50, 1979, 6, 9, 5.30)]
        [InlineData(1998, 10, 10, 8.15, 2000, 2, 29, 12.00)]
        [InlineData(1988, 3, 1, 4.40, 1991, 9, 19, 19.25)]
        [InlineData(1993, 7, 7, 13.00, 1995, 12, 31, 22.15)]
        public void MatchMaking_10Pairs_ProduceValidGunScoresAndSheet(
            int my, int mm, int md, double mt, int fy, int fm, int fd, double ft)
        {
            var male = new BirthInput { Name = "MALE", Gender = "Male", BirthDate = new DateTime(my, mm, md), BirthTimePackedOrHours = mt };
            var female = new BirthInput { Name = "FEMALE", Gender = "Female", BirthDate = new DateTime(fy, fm, fd), BirthTimePackedOrHours = ft };
            var res = MatchMakingEngine.Calculate(male, female, Providers, includeMarriageMuhurat: false);
            Assert.InRange(res.TotalGunNormal, 0, 36);
            Assert.InRange(res.TotalGunAfterCancellation, res.TotalGunNormal, 36);
            Assert.Equal(8, res.Sheet.Koots.Count);
            Assert.True(res.Sheet.SplitOk);
        }

        [Theory]
        [InlineData("ABHIJIT", 2024, 5, 14, true)]
        [InlineData("ABHIJIT", 2024, 5, 15, true)]
        [InlineData("CHATUR", 2024, 5, 15, true)]
        [InlineData("CHATUR", 2024, 5, 19, true)]
        [InlineData("PUSYA", 2024, 5, 13, false)]
        [InlineData("ALL_PURPOSE", 2024, 5, 19, false)]
        [InlineData("GRIH_ARAMBH", 2024, 5, 15, false)]
        [InlineData("NEW_PARVESH", 2024, 5, 15, false)]
        [InlineData("OLD_PARVESH", 2024, 5, 15, false)]
        [InlineData("SHOP", 2024, 5, 15, false)]
        public void Muhurat_10DayRules_ExecuteCleanly(string rule, int y, int m, int d, bool alwaysHasOutput)
        {
            var ctx = new AstroContext(Providers);
            string txt = MuhuratKaalEngine.RunDayRule(ctx, rule, new DateTime(y, m, d), "PATIALA,INDIA,30.20,76.24,5.3,N", true);
            Assert.NotNull(txt);
            if (alwaysHasOutput) Assert.False(string.IsNullOrWhiteSpace(txt));
        }

        [Theory]
        [InlineData("RASHI_NAME", true)]
        [InlineData("BHRIGU", true)]
        [InlineData("BHAV", true)]
        [InlineData("DASHA", true)]
        [InlineData("NUMEROLOGY", true)]
        [InlineData("SADESATI", true)]
        [InlineData("YOG", true)]
        [InlineData("REMEDY", true)]
        [InlineData("PAST_BIRTH", true)]
        [InlineData("YUTI", false)]
        [InlineData("GRANTH_SOFT_WEB", true)]
        [InlineData("GOCHAR", true)]
        [InlineData("GOCHAR_MOON", true)]
        [InlineData("GEMS", true)]
        [InlineData("GOCHAR_KUNDLI", true)]
        [InlineData("ALL", true)]
        public void Phalit_All16Modes_MatchDesktopContract(string mode, bool expectNonEmpty)
        {
            var ctx = new AstroContext(Providers);
            ctx.ApplyBirthInput(SampleMale());
            AstronomyFunctions.Basic_Astronomy_Calc(ctx);
            string text = PhalitAndResearchEngine.GeneratePhalitReport(ctx, mode, "E", new DateTime(2020, 1, 1), new DateTime(2021, 1, 1));
            if (expectNonEmpty) Assert.False(string.IsNullOrWhiteSpace(text));
            else Assert.Equal(string.Empty, text);
        }

        [Theory]
        [InlineData(1, 2, 1)]
        [InlineData(2, 3, 1)]
        [InlineData(4, 2, 1)]
        [InlineData(9, 2, 1)]
        [InlineData(13, 2, 1)]
        [InlineData(14, 2, 1)]
        [InlineData(17, 4, 1)]
        [InlineData(20, 2, 1)]
        [InlineData(33, 6, 1)]
        [InlineData(39, 2, 1)]
        public void YogResearch_10Cases_EvaluateCleanlyAgainstSqlFixtures(int caseNo, int planetA, int houseNo)
        {
            var natives = Providers.RecordNatives.GetAll();
            var matches = PhalitAndResearchEngine.RunResearchQuery(natives, new PhalitAndResearchEngine.ResearchQueryRequest
            {
                CaseNumber = caseNo,
                PlanetA = planetA,
                HouseNo = houseNo
            });
            Assert.NotNull(matches);
            if (caseNo == 39) Assert.True(matches.Count > 0);
        }
    }
}
