using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NirmalaAstrology_Web.Models;
using NirmalaAstrology_Web.Repositories;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Port of nMatchMaking.Milan_Calc using the Access MatchDet 36x36 matrix.
    /// </summary>
    public sealed class MatchMakingService
    {
        private static readonly string[] TaraNames =
        {
            "", "JANAM", "SAMPAT", "VIPAT", "KSHEM", "PRATYARI", "SADHAK", "VADH", "MAITAR", "ATIMAITAR"
        };

        private static readonly string[] BhakootNames =
        {
            "", "SAMSAPTAK", "DVIRDVADAS", "TRAIKADAS", "TRAIKADAS", "CHATURDAS", "NAVPANCHAK",
            "SADASTAK", "SADASTAK", "SAMSAPTAK", "NAVPANCHAK", "CHATURDAS", "DVIRDVADAS"
        };

        private static readonly string[] KootNames =
        {
            "", "Varna", "Vasya", "Tara", "Yoni", "Rashish", "Gana", "Bhakoot", "Nadi"
        };

        private readonly MatchDetRepository _matchDet;
        private readonly KundliCalculator _calculator;

        public MatchMakingService(string astronomyScriptPath = null)
        {
            _matchDet = new MatchDetRepository();
            _calculator = new KundliCalculator();
        }

        public MatchMakingResult Compare(MatchPersonInput male, MatchPersonInput female)
        {
            if (male == null) throw new ArgumentNullException("male");
            if (female == null) throw new ArgumentNullException("female");

            var maleChart = _calculator.CalculateKundli(male.Day, male.Month, male.Year, male.Hour, male.Minute, male.Longitude, male.Latitude, male.Timezone, male.Second);
            var femaleChart = _calculator.CalculateKundli(female.Day, female.Month, female.Year, female.Hour, female.Minute, female.Longitude, female.Latitude, female.Timezone, female.Second);
            var maleProfile = Profile(male, maleChart);
            var femaleProfile = Profile(female, femaleChart);
            return MilanCalc(maleProfile, femaleProfile);
        }

        private static MatchPersonProfile Profile(MatchPersonInput input, KundliResult chart)
        {
            var moon = chart.PlanetPositions.First(p => p.Name == "Moon");
            var lagna = chart.PlanetPositions.First(p => p.Name == "Lagna");
            var hora = HoraSangyaCalculator.FromMoon(moon.TotalDegrees);
            string[] rashiNames =
            {
                "", "Aries", "Taurus", "Gemini", "Cancer", "Leo", "Virgo",
                "Libra", "Scorpio", "Sagittarius", "Capricorn", "Aquarius", "Pisces"
            };

            var planetRashi = new int[11];
            var planetHouse = new int[11];
            var planetHouseFromMoon = new int[11];
            var ua = new int[9];
            var vm = new int[9];
            var jdf = chart.JulianDayFraction;

            PlanetPosition Planet(string name)
            {
                return chart.PlanetPositions.First(p =>
                    string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
            }

            void SetIndex(int z, string name)
            {
                var p = Planet(name);
                var rashi = p.Rashi;
                var lagnaRashi = lagna.Rashi;
                var moonRashi = moon.Rashi;
                planetRashi[z] = rashi;
                planetHouse[z] = Mod12(rashi - lagnaRashi) + 1;
                planetHouseFromMoon[z] = Mod12(rashi - moonRashi) + 1;
                if (z >= 4 && z <= 8)
                {
                    vm[z] = p.IsRetrograde ? 1 : 0;
                    var ast = UdayAsthaLookup.ForPlanet(name, jdf);
                    ua[z] = string.Equals(ast, "Astha", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                }
            }

            SetIndex(1, "Lagna");
            SetIndex(2, "Sun");
            SetIndex(3, "Moon");
            SetIndex(4, "Mars");
            SetIndex(5, "Mercury");
            SetIndex(6, "Jupiter");
            SetIndex(7, "Venus");
            SetIndex(8, "Saturn");
            SetIndex(9, "Rahu");
            SetIndex(10, "Ketu");

            var marsFromMoon = planetHouseFromMoon[4];
            var marsHouse = planetHouse[4];
            var isChandraManglik = marsFromMoon == 1 || marsFromMoon == 4 || marsFromMoon == 7 ||
                                   marsFromMoon == 8 || marsFromMoon == 12;

            return new MatchPersonProfile
            {
                Name = input.Name,
                BirthDateText = new DateTime(input.Year, input.Month, input.Day).ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                BirthTimeText = new TimeSpan(input.Hour, input.Minute, input.Second).ToString(@"hh\:mm\:ss"),
                Place = input.Place,
                MoonLongitude = moon.TotalDegrees,
                MoonRashi = hora.RashiNumber,
                LagnaRashi = lagna.Rashi,
                LagnaRashiName = (lagna.Rashi >= 1 && lagna.Rashi <= 12) ? rashiNames[lagna.Rashi] : (chart.AscendantRashiName ?? ""),
                LagnaRakv = AstroMath.FormatRakv(lagna.TotalDegrees),
                MoonRakv = AstroMath.FormatRakv(moon.TotalDegrees),
                AyanamsaRak = AstroMath.FormatAyanamsa(chart.Ayanamsa),
                MarsHouse = marsHouse,
                MarsHouseFromMoon = marsFromMoon,
                IsManglik = marsHouse == 1 || marsHouse == 4 || marsHouse == 7 || marsHouse == 8 || marsHouse == 12,
                IsChandraManglik = isChandraManglik,
                PlanetRashi = planetRashi,
                PlanetHouse = planetHouse,
                PlanetHouseFromMoon = planetHouseFromMoon,
                UA = ua,
                VM = vm,
                Hora = hora,
                Planets = chart.PlanetPositions != null ? chart.PlanetPositions.ToList() : new List<PlanetPosition>(),
                Houses = chart.Houses != null ? chart.Houses.ToList() : new List<HouseData>(),
                Chart = chart
            };
        }

        private MatchMakingResult MilanCalc(MatchPersonProfile male, MatchPersonProfile female)
        {
            // LEGACY TRACE: nMatchMaking.bas → Private Sub Milan_Calc()
            // Globals: iNakNum_M/F, iRasiNum_M/F, sGunStr, MatchDet, Rashish_Matri
            var nakM = male.Hora.NakshatraNumber;
            var nakF = female.Hora.NakshatraNumber;
            var rasiM = male.MoonRashi;
            var rasiF = female.MoonRashi;
            // LEGACY: Display uses iNakCharan_M, but Milan_Calc uses module Dim iNakshatarCharan_M
            // which is never assigned in Kundli_Milaan_Detailed → always 0 in VB6.
            // Female uses iNakshatarCharan_F (assigned). Do NOT "fix" male to Hora.Pada.
            var charanM = 0; // iNakshatarCharan_M (unassigned)
            var charanF = female.Hora.Pada; // iNakshatarCharan_F

            // LEGACY TRACE nMatchMaking.bas:373-389 (Tara) — keep separate F/M formulas
            var taraNumF = nakM - nakF + 1;
            if (taraNumF < 1) taraNumF = taraNumF + 27;
            taraNumF = taraNumF % 9;
            if (taraNumF == 0) taraNumF = 9;

            var taraNumM = nakF - nakM + 1;
            if (taraNumM < 1) taraNumM = (taraNumM + 27) % 9;
            taraNumM = taraNumM % 9;
            if (taraNumM == 0) taraNumM = 9;

            var bhakut = Mod12(rasiM - rasiF) + 1;
            var bhakootName = BhakootNames[bhakut];

            // LEGACY TRACE:398-412 — iX/iY correction then Col/Row
            var iX = 1;
            var iY = 1;
            if (rasiF > 4) iY = 2;
            if (rasiM > 4) iX = 2;
            if (rasiM > 8) iX = 3;
            if (rasiF > 8) iY = 3;

            var col = rasiM + nakM - iX;
            var row = rasiF + nakF - iY;
            var gunaStr = _matchDet.GetGunaString(row, col);

            var normal = new double[9];
            var modified = new double[9];
            for (var z = 1; z <= 8; z++)
            {
                var score = ParseGunChar(gunaStr, z);
                normal[z] = score;
                modified[z] = score;
            }

            var nadiParihar = new bool[5];
            var bhakutParihar = new bool[5];
            var ganaParihar = false;
            var yoniParihar = false;
            var taraParihar = false;
            var vasyaParihar = false;
            var varnaParihar = false;

            // Legacy VB6 nMatchMaking.bas Milan_Calc:
            //   iNavamsa_M = Girl moon navamsa; iNavamsa_F = Boy moon navamsa
            //   sRashish_Maitri_Nvms = Rashish_Matri(iNavamsa_M, iNavamsa_F)
            //   sRashish_Maitri = Rashish_Matri(iRasiNum_F, iRasiNum_F)  ' intentional VB6 call (female, female)
            var navamsaBoy = Navamsa(male.MoonLongitude);
            var navamsaGirl = Navamsa(female.MoonLongitude);
            var rashish = RashishMatri(rasiF, rasiF);
            var navamsaMaitri = RashishMatri(navamsaGirl, navamsaBoy);

            if (normal[8] == 0)
            {
                if (nakM == nakF && charanM != charanF)
                {
                    modified[8] = 4;
                    nadiParihar[1] = true;
                }
                if (rasiM == rasiF && nakM != nakF)
                {
                    modified[8] = 4;
                    nadiParihar[2] = true;
                }
                if (nakM == nakF && rasiM != rasiF)
                {
                    modified[8] = 4;
                    nadiParihar[3] = true;
                }
                if ((charanM == 1 && charanF != 4) || (charanM == 4 && charanF != 1) ||
                    (charanM == 2 && charanF != 3) || (charanM == 3 && charanF != 2))
                {
                    modified[8] = 4;
                    nadiParihar[4] = true;
                }
            }

            // LEGACY Case 7 Bhakoot parihars (nMatchMaking.bas ~506-566).
            // NOTE: SADASTAK / NAVPANCHAK / DVIRDVADAS conditions contain VB6 typos
            // (iRasiNum_F compared to itself; iVarSeKanya = F-F). Preserved intentionally.
            var iVarSeKanyaRasiSankhya = 0;
            if (normal[7] == 0)
            {
                if ((rashish == "YES" || navamsaMaitri == "YES") && normal[8] > 0)
                {
                    modified[7] = 3.5;
                    bhakutParihar[1] = true;
                }

                if (bhakootName == "SADASTAK")
                {
                    // VB6: (iRasiNum_F = 1 And iRasiNum_F = 8) Or … — always False
                    if ((rasiF == 1 && rasiF == 8) || (rasiF == 2 && rasiF == 7) ||
                        (rasiF == 3 && rasiF == 10) || (rasiF == 4 && rasiF == 9) ||
                        (rasiF == 5 && rasiF == 12) || (rasiF == 6 && rasiF == 11) ||
                        (rasiF == 1 && rasiF == 8) || (rasiF == 2 && rasiF == 7) ||
                        (rasiF == 3 && rasiF == 10) || (rasiF == 4 && rasiF == 9) ||
                        (rasiF == 5 && rasiF == 12) || (rasiF == 6 && rasiF == 11))
                    {
                        modified[7] = 3.5;
                        bhakutParihar[2] = true;
                    }
                }

                if (bhakootName == "NAVPANCHAK")
                {
                    // VB6: iVarSeKanyaRasiSankhya = iRasiNum_F - iRasiNum_F
                    iVarSeKanyaRasiSankhya = rasiF - rasiF;
                    if (iVarSeKanyaRasiSankhya < 1) iVarSeKanyaRasiSankhya = iVarSeKanyaRasiSankhya + 12;
                    if (iVarSeKanyaRasiSankhya == 4)
                    {
                        modified[7] = 3.5;
                        bhakutParihar[3] = true;
                    }
                }

                if (bhakootName == "DVIRDVADAS")
                {
                    // Uses module-level iVarSeKanyaRasiSankhya (only set inside NAVPANCHAK branch)
                    if (iVarSeKanyaRasiSankhya == 11)
                    {
                        modified[7] = 3.5;
                        bhakutParihar[4] = true;
                    }
                }
            }

            if (normal[6] < 6 && (rashish == "YES" || navamsaMaitri == "YES"))
            {
                if (normal[6] == 0)
                {
                    modified[6] = 3;
                }
                else if (modified[6] == 1)
                {
                    modified[6] = 4;
                }
                else if (modified[6] == 5)
                {
                    modified[6] = 6;
                }
                ganaParihar = true;
            }

            // LEGACY Case 5: `If Z = 7 Then` while Case Z=5 — dead code in VB6. Do not apply.
            const int zForCase5 = 5;
            if (zForCase5 == 7)
            {
                if (normal[5] < 5 && normal[7] == 7)
                {
                    if (normal[5] == 0) modified[5] = 2.5;
                    else if (normal[5] == 0.5) modified[5] = 3;
                    else if (normal[5] == 1) modified[5] = 3.5;
                    else if (normal[5] == 3) modified[5] = 4.5;
                    else if (normal[5] == 4) modified[5] = 5;
                }
            }

            if (normal[4] == 0 && (rashish == "YES" || navamsaMaitri == "YES"))
            {
                modified[4] = 2;
                yoniParihar = true;
            }
            if (normal[3] == 0 && (rashish == "YES" || navamsaMaitri == "YES"))
            {
                modified[3] = 1.5;
                taraParihar = true;
            }
            if (normal[2] == 0 && (rashish == "YES" || navamsaMaitri == "YES"))
            {
                modified[2] = 1;
                vasyaParihar = true;
            }
            if (normal[1] == 0 && (rashish == "YES" || navamsaMaitri == "YES"))
            {
                modified[1] = 0.5;
                varnaParihar = true;
            }

            var totalN = 0.0;
            var totalM = 0.0;
            // LEGACY Display_1stPage max gun column is koot number itself (1..8); total row shows 36
            double[] maxPts = { 0, 1, 2, 3, 4, 5, 6, 7, 8 };
            string[] lifeArea = { "", "Work", "Dominance", "Destiny", "Mentality", "Compatibility", "Gun Level", "Love", "Health" };
            string[] displayNames = { "", "VARAN", "VASAYA", "TARA", "YONI", "RASHIS MAITRI", "GANA", "BHAKOOT", "NADI" };
            var koots = new KootScore[8];
            for (var z = 1; z <= 8; z++)
            {
                totalN += normal[z];
                totalM += modified[z];
                string maleVal, femaleVal;
                switch (z)
                {
                    case 1: maleVal = male.Hora.Varna; femaleVal = female.Hora.Varna; break;
                    case 2: maleVal = male.Hora.Vashya; femaleVal = female.Hora.Vashya; break;
                    case 3: maleVal = TaraNames[taraNumM]; femaleVal = TaraNames[taraNumF]; break;
                    case 4: maleVal = male.Hora.Yoni; femaleVal = female.Hora.Yoni; break;
                    case 5: maleVal = male.Hora.RashiLord; femaleVal = female.Hora.RashiLord; break;
                    case 6: maleVal = male.Hora.Gana; femaleVal = female.Hora.Gana; break;
                    case 7: maleVal = bhakootName; femaleVal = bhakootName; break;
                    default: maleVal = male.Hora.Nadi; femaleVal = female.Hora.Nadi; break;
                }
                koots[z - 1] = new KootScore
                {
                    Number = z,
                    Name = displayNames[z],
                    MaleValue = maleVal ?? "",
                    FemaleValue = femaleVal ?? "",
                    MaxPoints = maxPts[z],
                    Normal = normal[z],
                    Modified = modified[z],
                    HasDosha = normal[z] == 0,
                    Note = z == 7 ? bhakootName : "",
                    LifeArea = lifeArea[z]
                };
            }

            // LEGACY verdict order (bas:833-847) — "> 30" branch is unreachable after ">= 18"
            string verdict;
            if (totalN > 15.5 && totalN < 18)
            {
                verdict = "Marginal matching";
            }
            else if (totalN <= 15.5)
            {
                verdict = "Unsuitable";
            }
            else if (totalN >= 18)
            {
                verdict = "Suitable";
            }
            else if (totalN > 30)
            {
                verdict = "Very Good matching";
            }
            else
            {
                verdict = "Suitable";
            }

            var cancellations = new List<string>();
            if (nadiParihar[1]) cancellations.Add("Nadi dosh cancelled: same nakshatra, different charan.");
            if (nadiParihar[2]) cancellations.Add("Nadi dosh cancelled: same rashi, different nakshatra.");
            if (nadiParihar[3]) cancellations.Add("Nadi dosh cancelled: same nakshatra, different rashi.");
            if (nadiParihar[4]) cancellations.Add("Nadi dosh cancelled: pada-vedh exception from Muhurta Chintamani.");
            if (bhakutParihar[1]) cancellations.Add("Bhakoot dosh cancelled by Rashish/Navamsa maitri with Nadi shuddhi.");
            if (ganaParihar) cancellations.Add("Gana dosh adjusted due to Rashish/Navamsa maitri.");
            if (yoniParihar) cancellations.Add("Yoni dosh cancelled by Rashish maitri.");
            if (taraParihar) cancellations.Add("Tara dosh cancelled by Rashish maitri.");
            if (vasyaParihar) cancellations.Add("Vasya dosh cancelled by Rashish maitri.");
            if (varnaParihar) cancellations.Add("Varna dosh reduced by Rashish maitri.");

            // LEGACY Manglik_Grammar_N_Cancellation summary strings
            string manglik;
            string manglikMaitri;
            if (male.IsManglik && female.IsManglik)
            {
                manglik = "Both the candidates (male as well as the female) are MANGLIK, hence astrologically matching is OK Manglikwise.";
                manglikMaitri = "Suitable";
            }
            else if (!male.IsManglik && !female.IsManglik)
            {
                manglik = "Both the candidates (the male as well as the female) are NON-MANGLIK. Therefore, this match is quite suitable MANGLIKwise.";
                manglikMaitri = "Suitable";
            }
            else if (male.IsManglik)
            {
                manglik = "The boy is MANGLIK from lagan KUNDLI whereas the girl is not. See DEEP OBSERVATION / Manglik Bhang for cancellations.";
                manglikMaitri = "Unsuitable";
            }
            else
            {
                manglik = "The girl is MANGLIK from lagan KUNDLI whereas the boy is not. See DEEP OBSERVATION / Manglik Bhang for cancellations.";
                manglikMaitri = "Unsuitable";
            }

            var result = new MatchMakingResult
            {
                Male = male,
                Female = female,
                GunaString = gunaStr,
                MatrixRow = row,
                MatrixColumn = col,
                MatrixIX = iX,
                MatrixIY = iY,
                BhakootName = bhakootName,
                MaleTara = TaraNames[taraNumM],
                FemaleTara = TaraNames[taraNumF],
                MaleTaraNumber = taraNumM,
                FemaleTaraNumber = taraNumF,
                RashiMaitri = rashish,
                NavamsaMaitri = navamsaMaitri,
                Koots = koots,
                TotalNormal = totalN,
                TotalModified = totalM,
                Verdict = verdict,
                ManglikNote = manglik,
                ManglikMaitri = manglikMaitri,
                Cancellations = cancellations.ToArray(),
                MaleCharanDisplay = male.Hora.Pada,
                FemaleCharanDisplay = female.Hora.Pada
            };
            result.NarrativeLines = MatchMakingNarrativeBuilder.Build(result);
            if (result.ManglikBhangYes)
            {
                result.ManglikMaitri = "Neutral (by cancellation of Dosha)";
            }
            return result;
        }

        private static double ParseGunChar(string gunaStr, int index)
        {
            if (string.IsNullOrEmpty(gunaStr) || gunaStr.Length < index)
            {
                return 0;
            }

            string ch = gunaStr.Substring(index - 1, 1);
            if (ch == "A")
            {
                return 0.5;
            }
            if (ch == "9")
            {
                return 1.5;
            }

            double value;
            if (Double.TryParse(ch, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
            {
                return value;
            }
            return 0;
        }

        private static int Mod9(int value)
        {
            var n = value % 9;
            if (n < 0) n += 9;
            return n == 0 ? 9 : n;
        }

        private static int Mod12(int value)
        {
            var n = value % 12;
            return n < 0 ? n + 12 : n;
        }

        private static int Navamsa(double moon)
        {
            var reduced = moon * 9.0;
            reduced = reduced % 360.0;
            if (reduced < 0) reduced += 360.0;
            return (int)Math.Floor(reduced / 30.0) + 1;
        }

        private static string RashishMatri(int boyRasi, int girlRasi)
        {
            // LEGACY TRACE: nMatchMaking.Rashish_Matri(iBoyRsi, iGirlRsi)
            if ((boyRasi == 1 || boyRasi == 8 || boyRasi == 5 || boyRasi == 9 || boyRasi == 12) &&
                (girlRasi == 1 || girlRasi == 4 || girlRasi == 5 || girlRasi == 8 || girlRasi == 9 || girlRasi == 12))
                return "YES";
            if ((boyRasi == 2 || boyRasi == 7 || boyRasi == 10 || boyRasi == 11) &&
                (girlRasi == 2 || girlRasi == 3 || girlRasi == 6 || girlRasi == 7 || girlRasi == 10 || girlRasi == 11))
                return "YES";
            if ((boyRasi == 3 || boyRasi == 6) &&
                (girlRasi == 2 || girlRasi == 3 || girlRasi == 5 || girlRasi == 6 || girlRasi == 7 || girlRasi == 10 || girlRasi == 11))
                return "YES";
            if (boyRasi == 4 && (girlRasi == 3 || girlRasi == 4 || girlRasi == 6))
                return "YES";
            return "NO";
        }

    }
}
