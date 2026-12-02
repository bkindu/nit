using System;
using System.Collections.Generic;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    /// <summary>
    /// Port of a1Action_Plan.vb + BoardSnapshot.vb + ChartBuilder.vb + DegreeText.vb + VerdictClassifier.vb.
    /// Orchestrates horoscope calculation and produces full Text_Ganit output + typed HoroscopeBoardData.
    /// </summary>
    public static class ActionPlanOrchestrator
    {
        private static readonly string[] GrahaBoardNames =
        {
            "", "Lagna (ASC)", "Surya (SUN)", "Chandra (MON)", "Mangla (MAR)", "Budha (MER)",
            "Guru (JUP)", "Sukra (VEN)", "Sani (SAT)", "Rahu (RAH)", "Ketu (KET)"
        };

        private static readonly string[] ChartCodes =
        {
            "", "LAG", "SUR", "CHA", "MGL", "BUD", "GUR", "SUK", "SAN", "RAH", "KET"
        };

        private static readonly string[] DevtaNames =
        {
            "", "Aswini", "Yam", "Agani", "Brahma", "Chandra", "Shiv", "Aditi", "Guru", "Sarpa", "Pitar", "Bhag",
            "Aryama", "Surya", "Tvasta", "Vayu", "Indragni", "Mitar", "Inder", "Rakshas", "Jal", "Visvedev", "Vishnu",
            "Dasu", "Varun", "Ajpad", "Ahirbudhany", "Poosha"
        };

        private static readonly string[] LordNames =
        {
            "", "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud", "Ket", "Suk", "Sur", "Cha", "Man", "Rah",
            "Gur", "San", "Bud", "Ket", "Suk", "Sur", "Cha", "Man", "Rah", "Gur", "San", "Bud"
        };

        private static readonly string[] LifeAreas =
        {
            "",
            "Self, Health, Body, Nature, Personality...",
            "Money, Family (KUTUMB), Speech (VANI), Food (KHAN-PAN)",
            "Brother-sister, Courage, Communication, Throat/Lungs/Ear...",
            "Home, Property, Mother, Comfort, Vehicle, Education, Heart/Chest",
            "Children, Intelligence, hobby/Creativity, Love, Stomach",
            "Enemy, Debt, Disease, NANAKE, NAUKAR, GULAMI, Court-case",
            "Married life, Partners, Kidney...",
            "Legacy, Pension, Insurance, KLANK/KHOON-KHARABA/MRITYU-TULYA KASHT",
            "Luck, Beliefs/Religion/GURU-KRIPA, VIDESH-YATRA...",
            "Career, Father, Social-Status, Fame...",
            "Gains (LABH), Friends, Desires/Ambitions...",
            "Expenditure, Losses, DADAKE, GUPT-SHATRU/CHINTA, Jail, Eye..."
        };

        private static readonly (string Name, string Desc)[] PlanetLines =
        {
            default,
            default,
            ("Suraj", "Father, king, power, vitality, heart"),
            ("Chandrma", "Mother, mind/inner-self, chest, travels, liquids"),
            ("Mangal", "Brother, energy, enemy, land, surgery (RAKT-PAAT)"),
            ("Budh", "Mama, VIDYA-VANI-PADHAI-LIKHAI-CHHAPAI, business, nerves"),
            ("Guru", "Children, finance, Guru, wisdom, luck, cough"),
            ("Shukar", "Wife/husband, luxury, art/music/beauty, kidney"),
            ("Shani", "Aged persons, GULAMI, sorrows, joints/bones/chronic")
        };

        public static event Action<AstroContext> OnExtraChoiceRequested;

        public sealed class ReportResult
        {
            public string Choice { get; set; } = "";
            public string ReportText { get; set; } = "";
            public HoroscopeBoardData Board { get; set; } = new HoroscopeBoardData();
            public AstroContext Context { get; set; } = new AstroContext();
        }

        public static ReportResult RunReport(BirthInput input, string choice = "DETAILED", AstroProviders providers = null, Func<DateTime> nowProvider = null, Func<DateTime> todayProvider = null)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            var ctx = new AstroContext(providers ?? new AstroProviders());
            if (nowProvider != null) ctx.NowProvider = nowProvider;
            if (todayProvider != null) ctx.TodayProvider = todayProvider;
            ctx.ApplyBirthInput(input);
            ctx.sChoice = string.IsNullOrWhiteSpace(choice) ? "DETAILED" : choice.Trim().ToUpperInvariant();

            Control_Panel(ctx);
            var board = CaptureBoard(ctx, ctx.sChoice);
            return new ReportResult
            {
                Choice = ctx.sChoice,
                ReportText = ctx.Tx,
                Board = board,
                Context = ctx
            };
        }

        public static void InitControlPanelDefaults(AstroContext ctx)
        {
            ctx.Tx = "";
            ctx.sDisplayMode = "SCREEN";
            ctx.iLM = 10;
            ctx.iDescM = 12;
            ctx.iSp = 10;
            ctx.iLnl = 80;
            ctx.ibkNewPage = 0;

            for (int Z = 1; Z <= 10; Z++)
            {
                ctx.sPltNam[Z] = Choose(Z, "ASC", "SUN", "MON", "MAR", "MER", "JUP", "VEN", "SAT", "RAH", "KET");
                ctx.sPltNamFulHin[Z] = Choose(Z, "Lagna", "Surya", "Chandra", "Mangla", "Budha", "Guru", "Sukra", "Sani", "Rahu", "Ketu");
            }
        }

        public static void Control_Panel(AstroContext ctx)
        {
            InitControlPanelDefaults(ctx);

            Basic_Astronomy_Calc(ctx);
            ctx.sSectionFault = "";

            if (ctx.sChoice == "MUHURAT")
            {
                if (OnExtraChoiceRequested != null) OnExtraChoiceRequested.Invoke(ctx);
                else MuhuratKaalEngine.TodayzKaalShudhiMain(ctx, ctx.Today, null, "Max_Report");
                return;
            }
            else if (ctx.sChoice == "LALKITAB")
            {
                PanchangaModule.Panchang_Calc_and_Print(ctx);
                ctx.sLastPanel = ctx.sChoice;
                if (OnExtraChoiceRequested != null) OnExtraChoiceRequested.Invoke(ctx);
                else LalKitabEngine.Calculate(ctx, true, "E", ctx.Today.Year);
                return;
            }
            else if (ctx.sChoice == "MATCH_MAKING")
            {
                ctx.sLastPanel = ctx.sChoice;
                OnExtraChoiceRequested?.Invoke(ctx);
                return;
            }
            else if (ctx.sChoice == "VARSH")
            {
                ctx.sLastPanel = ctx.sChoice;
                if (OnExtraChoiceRequested != null) OnExtraChoiceRequested.Invoke(ctx);
                else VarshPhalEngine.Calculate(ctx, ctx.Today.Year.ToString(System.Globalization.CultureInfo.InvariantCulture), "E");
                return;
            }
            else if (ctx.sChoice == "BIORHYTHMS")
            {
                ctx.sLastPanel = ctx.sChoice;
                if (OnExtraChoiceRequested != null) OnExtraChoiceRequested.Invoke(ctx);
                else BioRhythmsEngine.Calculate(ctx);
                return;
            }
            else if (ctx.sChoice == "NUMEROLOGY")
            {
                ctx.sLastPanel = ctx.sChoice;
                if (OnExtraChoiceRequested != null) OnExtraChoiceRequested.Invoke(ctx);
                else NumerologyEngine.RunReport(ctx);
                return;
            }
            else if (ctx.sChoice == "PHALIT")
            {
                ctx.sLastPanel = ctx.sChoice;
                if (OnExtraChoiceRequested != null) OnExtraChoiceRequested.Invoke(ctx);
                else PhalitAndResearchEngine.GeneratePhalitReport(ctx, "ALL", "E");
                return;
            }
            else if (ctx.sChoice == "KUNDALI" || ctx.sChoice == "PRASHAN")
            {
                PanchangaModule.Panchang_Calc_and_Print(ctx);
                HoroscopeChartsModule.PlanetsLongAndKundli_Printing_Janam_Patri(ctx);
            }
            else if (ctx.sChoice == "MEDIUM")
            {
                PanchangaModule.Panchang_Calc_and_Print(ctx);
                HoroscopeChartsModule.PlanetsLongAndKundli_Printing_Janam_Patri(ctx);
                HoroscopeChartsModule.BhavaSpastaAndChalitKundli(ctx);
                ctx.Pages_Reqd = 5;
                DashasModule.DashasCalcAndPrinting(ctx);
                HoroscopeChartsModule.Varg16KundaliesCalcAndPrinting(ctx);
                AshtakavargaModule.Astak_Varg(ctx);
                GrahBalaModule.Graha_Bala_Calc_Printing(ctx);
                YogasGrammarModule.Astrology_Related_Grammar(ctx);
            }
            else
            {
                RunSection("Panchang", () => PanchangaModule.Panchang_Calc_and_Print(ctx), ctx);
                RunSection("Graha spasta", () => HoroscopeChartsModule.PlanetsLongAndKundli_Printing_Janam_Patri(ctx), ctx);
                RunSection("Bhava spasta", () => HoroscopeChartsModule.BhavaSpastaAndChalitKundli(ctx), ctx);
                RunSection("Vimshottari", () => { ctx.Pages_Reqd = 5; DashasModule.DashasCalcAndPrinting(ctx); }, ctx);
                RunSection("Shodasha varga", () => HoroscopeChartsModule.Varg16KundaliesCalcAndPrinting(ctx), ctx);
                RunSection("Special lagnas", () => HoroscopeChartsModule.Special_Lagnas_Calc_Printing(ctx), ctx);
                RunSection("Varga table", () => VargaAndAvasthaModule.Varg16_Table_Printing(ctx), ctx);
                RunSection("Avasthas", () => VargaAndAvasthaModule.Graha_Avasthas_Calc_Printing(ctx), ctx);
                RunSection("Panchadha maitri", () => VargaAndAvasthaModule.Panchadha_Matri_Calc(ctx), ctx);
                RunSection("Kinshukadi", () => VargaAndAvasthaModule.KinshukAdi_Sangya(ctx), ctx);
                RunSection("Upagrahas", () => VargaAndAvasthaModule.UpGrahas_Lagnas_Objects(ctx), ctx);
                RunSection("Graha bala", () => GrahBalaModule.Graha_Bala_Calc_Printing(ctx), ctx);
                RunSection("Astakvarga", () => AshtakavargaModule.Astak_Varg(ctx), ctx);
                RunSection("Melapak", () => MelapakModule.Matching_for_27Nak(ctx), ctx);
                RunSection("Yogas", () => YogasGrammarModule.Astrology_Related_Grammar(ctx), ctx);
            }

            ctx.sLastPanel = ctx.sChoice;
        }

        private static void RunSection(string name, Action work, AstroContext ctx)
        {
            try
            {
                work();
            }
            catch (Exception ex)
            {
                ctx.sSectionFault = "Section " + name + " failed";
                throw new InvalidOperationException(ctx.sSectionFault, ex);
            }
        }

        /// <summary>Port of BoardSnapshot.Capture + ChartBuilder.FromEngine + VerdictClassifier.</summary>
        public static HoroscopeBoardData CaptureBoard(AstroContext ctx, string kind = "KUNDALI")
        {
            var board = new HoroscopeBoardData
            {
                Title = kind == "PRASHAN" ? "Prashan Kundli" : kind == "LALKITAB" ? "Lal Kitab" : "Kundli",
                Kind = kind,
                Subtitle = string.Join("  ·  ", new[]
                {
                    Nz(ctx.sNativeName), Nz(ctx.sBirthDt), Nz(ctx.sBirthTime), Nz(ctx.sBirthPlace)
                }),
                Footer = Nz(ctx.sCompanyName)
            };

            // Copy PanchangSnapshot / HoroscopeBoard pairs if already captured by PanchangaModule
            var ps = ctx.LastHoroscopeBoard;
            if (ps != null)
            {
                board.Birth.AddRange(ps.Birth);
                board.Calendar.AddRange(ps.Calendar);
                board.Sunrise.AddRange(ps.Sunrise);
                board.Current.AddRange(ps.Current);
                board.Hora.AddRange(ps.Hora);
                board.Ghat.AddRange(ps.Ghat);
                board.Mapping.AddRange(ps.Mapping);
                board.Misc.AddRange(ps.Misc);
                if (!string.IsNullOrWhiteSpace(ps.Footer))
                    board.Footer = ps.Footer;
            }

            // Build Graha + Houses (ChartBuilder.FromEngine)
            var housePlanets = new List<string>[13];
            for (int h = 1; h <= 12; h++) housePlanets[h] = new List<string>();

            int lagnaSign = ctx.iRasi[1] >= 1 && ctx.iRasi[1] <= 12 ? ctx.iRasi[1] : (int)(FNTGR(ctx.dPlt[1] / 30.0) + 1);
            for (int h = 1; h <= 12; h++)
                board.HouseSigns.Add((((lagnaSign - 1 + (h - 1)) % 12) + 1).ToString());

            for (int index = 1; index <= 10; index++)
            {
                string packed = Trim(Format_RAKV(ctx, FNQ(ctx.dPlt[index])));
                var parts = packed.Split(':');
                int signIndex = 0, deg = 0, min = 0, sec = 0;
                if (parts.Length >= 4)
                {
                    int.TryParse(parts[0], out signIndex);
                    int.TryParse(parts[1], out deg);
                    int.TryParse(parts[2], out min);
                    int.TryParse(parts[3], out sec);
                }
                else if (ctx.iRasi[index] >= 1 && ctx.iRasi[index] <= 12)
                {
                    signIndex = ctx.iRasi[index] - 1;
                }
                NormaliseDms(ref signIndex, ref deg, ref min, ref sec);

                double nakDec = 60.0 * ctx.dPlt[index] / 800.0;
                int nakNo = (int)(FNTGR(nakDec) + 1);
                int pada = (int)(FNTGR(FNFR(nakDec) * 4.0) + 1);

                string speedText = index == 1 ? "-" : (index == 9 || index == 10) ? "3:11" : Dash(Kla(ctx, ctx.dGati[index]));
                string position = $"{signIndex:00}:{deg:00}:{min:00}:{sec:00}";
                string nakText = $"{nakNo}/{pada}";
                string lord = nakNo >= 1 && nakNo <= 27 ? Dash(LordNames[nakNo]) : "-";
                string devta = nakNo >= 1 && nakNo <= 27 ? Dash(DevtaNames[nakNo]) : "-";

                board.Graha.Add(new[]
                {
                    GrahaBoardNames[index],
                    position,
                    speedText,
                    Dash(ctx.sVakMar[index]),
                    Dash(ctx.sUdayAsta[index]),
                    nakText,
                    lord,
                    devta,
                    Dash(ctx.sUchhadi_Avstha[index])
                });

                int planetSign = signIndex + 1;
                if (planetSign >= 1 && planetSign <= 12)
                {
                    int houseNo = (((planetSign - lagnaSign) % 12) + 12) % 12 + 1;
                    housePlanets[houseNo].Add(ChartCodes[index]);
                }
            }

            for (int h = 1; h <= 12; h++)
                board.HouseLabels.Add(string.Join(" ", housePlanets[h]));

            try { YogasGrammarModule.Astrology_Math(ctx); } catch { }

            bool scored = false;
            for (int h = 1; h <= 12; h++) if (ctx.iHsBalPerc[h] != 0) scored = true;
            for (int p = 2; p <= 8; p++) if (ctx.iGBPerc[p] != 0) scored = true;

            for (int h = 1; h <= 12; h++)
            {
                string pct = scored ? ctx.iHsBalPerc[h] + "%" : "";
                string word = scored ? VerdictWord(ctx.iHsBalPerc[h]) : "";
                board.Life.Add(new[] { h.ToString(), LifeAreas[h], pct, word });
            }
            for (int p = 2; p <= 8; p++)
            {
                string pct = scored ? ctx.iGBPerc[p] + "%" : "";
                string word = scored ? VerdictWord(ctx.iGBPerc[p]) : "";
                board.Strength.Add(new[] { PlanetLines[p].Name, PlanetLines[p].Desc, pct, word });
            }

            ctx.LastHoroscopeBoard = board;
            return board;
        }

        public static void NormaliseDms(ref int signIndex, ref int deg, ref int min, ref int sec)
        {
            if (sec < 0) sec = 0;
            if (min < 0) min = 0;
            if (deg < 0) deg = 0;
            min += sec / 60;
            sec %= 60;
            deg += min / 60;
            min %= 60;
            int signs = deg / 30;
            deg %= 30;
            signIndex = ((signIndex + signs) % 12 + 12) % 12;
        }

        public static string VerdictWord(int percent)
        {
            int v = Math.Max(0, Math.Min(100, percent));
            if (v < 33) return "Not Good";
            if (v < 50) return "Average";
            return "Good";
        }

        private static string Nz(string s) => s == null ? "" : s.Trim();

        private static string Dash(string s)
        {
            string t = Nz(s);
            return (t == "" || t == "-") ? "-" : t;
        }
    }
}
