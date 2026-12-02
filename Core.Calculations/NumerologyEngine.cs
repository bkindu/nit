using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    public sealed class LetterValue
    {
        public string Letter { get; set; } = string.Empty;
        public int Number { get; set; }
        public bool IsVowel { get; set; }
    }

    public sealed class ReadingSection
    {
        public string Heading { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }

    public sealed class NumerologyResult
    {
        public string FullName { get; set; } = string.Empty;
        public string JoinedName { get; set; } = string.Empty;
        public List<LetterValue> LetterValues { get; } = new List<LetterValue>();
        public string NumberString { get; set; } = string.Empty;
        public string Vowels { get; set; } = string.Empty;
        public int VowelCount { get; set; }
        public int SoulUrgeNumber { get; set; }
        public string VowelText { get; set; } = string.Empty;
        public string Consonants { get; set; } = string.Empty;
        public int ConsonantCount { get; set; }
        public string ConsonantText { get; set; } = string.Empty;
        public int[] NumberCounts { get; } = new int[9];
        public List<int> MissingNumbers { get; } = new List<int>();
        public int HighestCountNumber { get; set; }
        public int HighestCountTimes { get; set; }
        public List<int> TiedNumbers { get; } = new List<int>();
        public string ControllingText { get; set; } = string.Empty;
        public int BirthDay { get; set; }
        public int BirthNumber { get; set; }
        public string BirthDayText { get; set; } = string.Empty;
        public string BirthAdvice { get; set; } = string.Empty;
        public int CompoundNumber { get; set; }
        public int NameNumber { get; set; }
        public List<int[]> PyramidRows { get; set; } = new List<int[]>();
        public int PyramidNumber { get; set; }
        public int LifePathNumber { get; set; }
        public string PlaneText { get; set; } = string.Empty;
        public string MasterText { get; set; } = string.Empty;
        public string FullText { get; set; } = string.Empty;
        public string Notice { get; set; } = string.Empty;
        public List<ReadingSection> Sections { get; } = new List<ReadingSection>();
    }

    public static class NumerologyCheck
    {
        public static string Reject(string name, string birthDate, bool specialNumber)
        {
            if (string.IsNullOrWhiteSpace(birthDate) || !DateFits(birthDate))
            {
                return "Run from Main-Menu. Inputs are Date of birth, Name(optional)";
            }
            if (string.IsNullOrWhiteSpace(name)) return "Name is required.";
            if (specialNumber) return string.Empty;

            foreach (char character in name)
            {
                char upper = char.ToUpper(character, CultureInfo.InvariantCulture);
                bool letter = upper >= 'A' && upper <= 'Z';
                if (!letter && character != ' ' && character != '.')
                {
                    return "Name can contain letters, spaces and dots only.";
                }
            }
            return string.Empty;
        }

        private static bool DateFits(string text)
        {
            if (text == null || text.Length < 10) return false;
            if (!int.TryParse(text.Substring(0, 2), NumberStyles.Integer, CultureInfo.InvariantCulture, out int day)) return false;
            if (!int.TryParse(text.Substring(3, 2), NumberStyles.Integer, CultureInfo.InvariantCulture, out int month)) return false;
            if (!int.TryParse(text.Substring(text.Length - 4, 4), NumberStyles.Integer, CultureInfo.InvariantCulture, out int year)) return false;
            try
            {
                var parsed = new DateTime(year, month, day);
                return parsed.Year == year;
            }
            catch
            {
                return false;
            }
        }
    }

    /// <summary>
    /// Port of pNumerology.vb + NumerologyMath.vb + NumerologyResult.vb.
    /// Implements Chaldean name/pyramid math, Pythagorean Essence, Cheiro paragraphs,
    /// vehicle/PAN lucky checks, and full Text_Ganit report emission.
    /// </summary>
    public static class NumerologyEngine
    {
        private const string Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string ChaldeanDigits = "12345835112345781234666517";
        private const string PythagoreanDigits = "12345678912345678912345678";
        private const string VowelsStr = "AEIOU";

        public static string RejectReason(string name, string birthDate, bool specialNumber)
            => NumerologyCheck.Reject(name, birthDate, specialNumber);

        public static int FnCalcRootNum(long lX)
        {
            while (lX > 9)
            {
                int iRootNum = 0;
                string s = lX.ToString(CultureInfo.InvariantCulture);
                for (int z = 0; z < s.Length; z++)
                {
                    iRootNum += (int)VbVal(s.Substring(z, 1));
                }
                lX = iRootNum;
            }
            return (int)lX;
        }

        public static string FnCalcNameNumber(string txt)
        {
            int iCompNumNam = 0;
            txt = (txt ?? string.Empty).ToUpperInvariant();
            for (int i = 0; i < txt.Length; i++)
            {
                char ch = txt[i];
                if (ch != ' ' && ch != '.')
                {
                    int idx = Letters.IndexOf(ch);
                    if (idx >= 0)
                    {
                        iCompNumNam += int.Parse(ChaldeanDigits.Substring(idx, 1), CultureInfo.InvariantCulture);
                    }
                }
            }
            string root = FnCalcRootNum(iCompNumNam).ToString(CultureInfo.InvariantCulture);
            return iCompNumNam.ToString(CultureInfo.InvariantCulture) + "," + root;
        }

        public static string FnCalcFriendship(int iX, int iY)
        {
            if ((iX == 4 && (iY == 4 || iY == 8)) || (iY == 4 && (iX == 4 || iX == 8)))
                return "Unfortunate";

            if ((iX == 1 && (iY == 1 || iY == 3 || iY == 5 || iY == 6 || iY == 7)) ||
                (iX == 2 && (iY == 2 || iY == 7 || iY == 1 || iY == 5 || iY == 6)) ||
                (iX == 3 && (iY == 3 || iY == 7 || iY == 1 || iY == 5 || iY == 6)) ||
                (iX == 4 && (iY == 1 || iY == 3 || iY == 5 || iY == 6 || iY == 7)) ||
                (iX == 5 && (iY == 5 || iY == 3 || iY == 6 || iY == 9)) ||
                (iX == 6 && (iY == 6 || iY == 3 || iY == 9 || iY == 5)) ||
                (iX == 7 && (iY == 7 || iY == 2 || iY == 1 || iY == 5 || iY == 6)) ||
                (iX == 8 && (iY == 1 || iY == 5 || iY == 6 || iY == 9)) ||
                (iX == 9 && (iY == 9 || iY == 3 || iY == 6)))
                return "Friendly";

            return "Notfriendly";
        }

        public static int CalcVehicleOrPanRootNumber(string sNumber)
        {
            int iRootNum = 0;
            sNumber = sNumber ?? string.Empty;
            for (int z = 0; z < sNumber.Length; z++)
            {
                char ch = sNumber[z];
                int code = ch;
                if ((code >= 97 && code <= 122) || (code >= 65 && code <= 90))
                {
                    char up = char.ToUpperInvariant(ch);
                    int idx = Letters.IndexOf(up);
                    if (idx >= 0) iRootNum += int.Parse(ChaldeanDigits.Substring(idx, 1), CultureInfo.InvariantCulture);
                }
                else if (code >= 48 && code <= 57)
                {
                    iRootNum += int.Parse(ch.ToString(), CultureInfo.InvariantCulture);
                }
            }
            return FnCalcRootNum(iRootNum);
        }

        public static NumerologyResult Calculate(string name, string birthDate)
        {
            var result = new NumerologyResult();
            TryDate(birthDate, out DateTime parsed);
            string full = (name ?? string.Empty).Trim().ToUpperInvariant();
            result.FullName = full;
            result.BirthDay = parsed.Day;
            result.BirthNumber = FnCalcRootNum(parsed.Day);
            result.BirthDayText = BirthDayParagraph(result.BirthNumber);
            result.BirthAdvice = BirthAdviceText(result.BirthNumber);
            result.LifePathNumber = FnCalcRootNum(parsed.Day + parsed.Month + parsed.Year);
            result.MasterText = MasterSentence(parsed);
            if (string.IsNullOrEmpty(full)) return result;

            var joined = new StringBuilder();
            var numbers = new StringBuilder();
            var vowelLetters = new StringBuilder();
            var consonantLetters = new StringBuilder();

            for (int i = 0; i < full.Length; i++)
            {
                char ch = full[i];
                if (ch == ' ' || ch == '.') continue;
                int idx = Letters.IndexOf(ch);
                if (idx < 0) continue;
                int number = int.Parse(ChaldeanDigits.Substring(idx, 1), CultureInfo.InvariantCulture);
                bool vowel = VowelsStr.IndexOf(ch) >= 0;
                result.LetterValues.Add(new LetterValue
                {
                    Letter = ch.ToString(),
                    Number = number,
                    IsVowel = vowel
                });
                joined.Append(ch);
                numbers.Append(number);
                if (vowel) vowelLetters.Append(ch);
                else consonantLetters.Append(ch);
            }

            result.JoinedName = joined.ToString();
            result.NumberString = numbers.ToString();
            result.Vowels = vowelLetters.ToString();
            result.VowelCount = vowelLetters.Length;
            result.Consonants = consonantLetters.ToString();
            result.ConsonantCount = consonantLetters.Length;
            result.SoulUrgeNumber = NameRoot(result.Vowels);
            result.VowelText = VowelParagraph(result.SoulUrgeNumber);
            result.ConsonantText = ConsonantParagraph(NameRoot(result.Consonants));

            string pair = FnCalcNameNumber(full);
            int comma = pair.IndexOf(',');
            result.CompoundNumber = int.Parse(pair.Substring(0, comma), CultureInfo.InvariantCulture);
            result.NameNumber = int.Parse(pair.Substring(comma + 1), CultureInfo.InvariantCulture);

            result.PyramidRows = BuildPyramid(result.NumberString);
            if (result.PyramidRows.Count > 0)
            {
                int[] last = result.PyramidRows[result.PyramidRows.Count - 1];
                if (last.Length > 0) result.PyramidNumber = last[0];
            }

            CountNumbers(result.NumberString, result);
            result.ControllingText = ControllingParagraph(result.HighestCountNumber);
            result.PlaneText = PlaneSentence(full);
            return result;
        }

        public static NumerologyResult RunReport(AstroContext ctx)
        {
            if (ctx == null) throw new ArgumentNullException(nameof(ctx));
            int iLM = 7;
            ctx.iLM = iLM;
            ctx.Tx = ctx.sCompanyName ?? string.Empty;
            ctx.tt(string.Empty);

            if (string.IsNullOrWhiteSpace(ctx.sBirthDt))
            {
                ctx.Tx = "Run from Main-Menu. Inputs are Date of birth, Name(optional)";
                var emptyRes = new NumerologyResult { Notice = ctx.Tx, FullText = ctx.Tx };
                return emptyRes;
            }

            int iBirthDyRootNum = FnCalcRootNum(ctx.dtBirth.Day);

            if (ctx.PrashanKundli)
            {
                int iRootNum = CalcVehicleOrPanRootNumber(ctx.sNativeName ?? string.Empty);
                ctx.tt(Space(iLM) + "Root Number of given number is = " + iRootNum.ToString(CultureInfo.InvariantCulture));
                ctx.tt(string.Empty);
                string rel = FnCalcFriendship(iBirthDyRootNum, iRootNum);
                if (rel == "Friendly")
                {
                    ctx.tt(Space(iLM) + "Root Number of given number numerologically makes " + iRootNum + " which is quite");
                    ctx.tt("harmonious with your birth number, hence is lucky for you.");
                }
                else
                {
                    // Preserves verbatim legacy else branch in pNumerology.vb lines 71-76
                    ctx.tt(Space(iLM) + "Root Number of given number numerologically makes " + iRootNum + " which is quite");
                    ctx.tt("harmonious with your birth number, hence is lucky for you.");
                }
                var prashanRes = Calculate(ctx.sNativeName, ctx.sBirthDt);
                ReadPrint(prashanRes, ctx.Tx);
                return prashanRes;
            }

            var result = Calculate(ctx.sNativeName, ctx.sBirthDt);

            if (string.IsNullOrWhiteSpace(ctx.sNativeName))
            {
                AppendBirthNumberReading(ctx, iBirthDyRootNum);
                ReadPrint(result, ctx.Tx);
                return result;
            }

            string title = "L I F E   R E A D I N G  -  N U M E R O L O G Y";
            int iLen = 45 - title.Length / 2;
            ctx.tt(Space(iLen) + title);
            ctx.tt(Space(iLen) + "===============================================");
            ctx.tt(string.Empty);
            ctx.tt(Space(iLM + 20) + "Name in full:         " + ctx.sNativeName);
            ctx.tt(Space(iLM + 20) + "Nick Name (if any):   " + ctx.sNickName);
            ctx.tt(Space(iLM + 20) + "Date of birth:        " + ctx.sBirthDt);
            ctx.tt(string.Empty);
            ctx.tt("YOUR BIRTH NUMBER IS " + iBirthDyRootNum.ToString(CultureInfo.InvariantCulture));

            string birthAdvice = BirthAdviceText(iBirthDyRootNum);
            ctx.tt(birthAdvice);
            ctx.tt(string.Empty);

            ctx.tt("COMPOUND NUMBER OF YOUR NAME IS " + result.CompoundNumber.ToString(CultureInfo.InvariantCulture));
            ctx.tt("YOUR NAME NUMBER IS " + result.NameNumber.ToString(CultureInfo.InvariantCulture));

            EmitPyramid(ctx, result, iLM);
            EmitVowelsAndConsonants(ctx, result, iLM);
            EmitControllingCounts(ctx, result, iLM);

            ctx.tt(string.Empty);
            ctx.tt("EFFECT OF DAY OF BIRTH MONTH:");
            ctx.tt(Space(iLM) + result.BirthDayText);

            ctx.tt(string.Empty);
            ctx.tt("EFFECT OF LIFE PATH NUMBER:");
            ctx.tt(Space(iLM) + LifePathParagraph(result.LifePathNumber));

            ctx.tt(string.Empty);
            ctx.tt("EFFECT OF PLANES OF EXPRESSION:");
            ctx.tt(Space(iLM) + result.PlaneText);

            ctx.tt(string.Empty);
            ctx.tt("EFFECT OF MASTER NUMBER:");
            ctx.tt(Space(iLM) + result.MasterText);

            EmitEssenceNumbers(ctx, (ctx.sNativeName ?? string.Empty).ToUpperInvariant(), iLM);
            EmitMiscNumbers(ctx, ctx.dtBirth, iLM);
            EmitBirthYearMonthNumber(ctx, ctx.dtBirth, iLM);

            // A) Nick Name
            if (!string.IsNullOrEmpty(ctx.sNickName))
            {
                string nickPair = FnCalcNameNumber(ctx.sNickName);
                int iSingleNum = int.Parse(nickPair.Substring(nickPair.IndexOf(',') + 1), CultureInfo.InvariantCulture);
                string nickFriend = FnCalcFriendship(iBirthDyRootNum, iSingleNum);
                ctx.tt(string.Empty);
                ctx.tt("YOUR NICK NAME:");
                if (nickFriend == "Friendly")
                    ctx.tt(Space(iLM) + "Your nick name " + ctx.sNickName + " is friendly with your birth number, so is auspicious.");
                else
                    ctx.tt(Space(iLM) + "Your nick name " + ctx.sNickName + " is not friendly with your birth number.");
            }

            // B) Matching Birth Number with Full-Name Number
            int iX = iBirthDyRootNum;
            int iY = result.NameNumber;
            string nameFriend = FnCalcFriendship(iX, iY);
            if ((iX == 4 && (iY == 4 || iY == 8)) || (iY == 4 && (iX == 4 || iX == 8)))
            {
                ctx.tt(Space(iLM) + "Your name number '" + iY + "' and birth number '" + iX + "' happened to come under unfortunate series. Therefore, you are cautioned not to use the numbers strengthening the same, any more.");
            }
            else if (nameFriend == "Notfriendly")
            {
                ctx.tt(Space(iLM) + "Your name number adds (numerologically) upto " + iY + " which is not a lucky  one  when in combination with your birth number" + iX + " So,this creates hurdles and disharmony in the run of your life & in day to day activities.  To mitigate the disharmonious vibrations, you are advised to strengthen the number as given overlea");
            }
            else if (nameFriend == "Friendly")
            {
                ctx.tt(Space(iLM) + "Your name number adds (numerologically) upto " + iY + " which is quite harmonious with your date number, hence is lucky combination.");
            }

            // C) Name Variations
            string[] sNam = MakeNameVariations(ctx, ctx.sNativeName, iLM);
            ctx.tt(string.Empty);
            ctx.tt("NAME VARIATIONS HARMONIOUS WITH YOUR BIRTH DATE:");
            bool bAny = false;
            for (int iLoop = 1; iLoop <= 5; iLoop++)
            {
                string vp = FnCalcNameNumber(sNam[iLoop]);
                int vr = int.Parse(vp.Substring(vp.IndexOf(',') + 1), CultureInfo.InvariantCulture);
                if (FnCalcFriendship(iBirthDyRootNum, vr) == "Friendly")
                {
                    ctx.tt(Space(iLM) + sNam[iLoop]);
                    bAny = true;
                }
            }
            if (!bAny)
            {
                ctx.tt(Space(iLM) + "Commonly forms of your name are either not in compatibility with your birth number or are unfavourable ones. You may, in person contact your guide to change spells of your name.");
            }

            ctx.tt(string.Empty);
            ctx.tt("EFFECT OF VARIOUS FORMS OF YOUR NAME:");
            ctx.tt(Space(iLM) + "Compound and single numbers of your name and syllables thereof are revealed heretofore. Their true meaning as per ancient Tarot Card is given below:-");
            ctx.tt(string.Empty);

            sNam[0] = ctx.sNickName ?? string.Empty;
            sNam[1] = ctx.sNativeName ?? string.Empty;
            for (int iLoop = 0; iLoop <= 5; iLoop++)
            {
                if (string.IsNullOrEmpty(sNam[iLoop])) continue;
                string np = FnCalcNameNumber(sNam[iLoop]);
                int cNo = int.Parse(np.Substring(0, np.IndexOf(',')), CultureInfo.InvariantCulture);
                int sNo = int.Parse(np.Substring(np.IndexOf(',') + 1), CultureInfo.InvariantCulture);
                ctx.tt(sNam[iLoop] + " gives  (compound no) " + cNo + " which means:-");
                ctx.tt(ctx.Providers?.Phalit?.GetNumerologyReadingByCol(cNo, "Meaning") ?? string.Empty);
                ctx.tt(sNam[iLoop] + " gives  (single number) " + sNo + " which means:-");
                ctx.tt(ctx.Providers?.Phalit?.GetNumerologyReadingByCol(sNo, "Meaning") ?? string.Empty);
            }

            AppendBirthNumberReading(ctx, iBirthDyRootNum);
            ReadPrint(result, ctx.Tx);
            return result;
        }

        private static void AppendBirthNumberReading(AstroContext ctx, int iBirthDyRootNum)
        {
            ctx.tt(string.Empty);
            ctx.tt("MAJOR EFFECT OF OCCULT CARD");
            ctx.tt(ctx.Providers?.Phalit?.GetNumerologyReadingByCol(iBirthDyRootNum, "Reading_E") ?? string.Empty);
        }

        public static void ReadPrint(NumerologyResult result, string printed)
        {
            if (result == null) return;
            result.FullText = printed ?? string.Empty;
            result.Sections.Clear();
            ReadingSection current = null;
            foreach (string line in result.FullText.Replace("\n", "").Split('\r'))
            {
                if (line.Length == 0) continue;
                if (line[0] != ' ')
                {
                    current = new ReadingSection { Heading = line.Trim() };
                    result.Sections.Add(current);
                }
                else if (current != null)
                {
                    string body = line.TrimStart(' ');
                    if (current.Body.Length == 0) current.Body = body;
                    else current.Body += "\r\n" + body;
                }
            }
        }

        private static void EmitPyramid(AstroContext ctx, NumerologyResult result, int iLM)
        {
            ctx.tt(string.Empty);
            var sb = new StringBuilder("PYRAMID OF YOUR NAME:");
            for (int r = 1; r < result.PyramidRows.Count; r++)
            {
                sb.Append('\r');
                sb.Append(Space(iLM - 3 + r)); // matches VB6 Z offset progression
                foreach (int d in result.PyramidRows[r]) sb.Append(d);
            }
            string sResult = sb.ToString();
            ctx.tt(Space(iLM) + sResult);
            ctx.tt("PYRAMID NUMBER OF YOUR NAME IS " + result.PyramidNumber.ToString(CultureInfo.InvariantCulture));
        }

        private static void EmitVowelsAndConsonants(AstroContext ctx, NumerologyResult result, int iLM)
        {
            ctx.tt(string.Empty);
            ctx.tt("EFFECT OF VOWELS & CONSONANTS IN NAME:");
            ctx.tt(Space(iLM) + "The count of vowels in your full name is " + result.VowelCount + " which are, " + result.Vowels + ". " + result.VowelText + "\r");
            ctx.tt(Space(iLM) + "The count of consonants in your full name is " + result.ConsonantCount + " which are, " + result.Consonants + ". " + result.ConsonantText + "\r");
        }

        private static void EmitControllingCounts(AstroContext ctx, NumerologyResult result, int iLM)
        {
            ctx.tt(Space(iLM) + "Name Letters (joined)                  = " + result.JoinedName);
            ctx.tt(Space(iLM) + "Corresponding Numbers for Name Letters = " + result.NumberString);
            if (result.MissingNumbers.Count == 0)
            {
                ctx.tt(Space(iLM) + "Numbers missing in name                = No count 1 thru 9 missing");
            }
            else
            {
                string missing = " " + string.Join(" ", result.MissingNumbers);
                ctx.tt(Space(iLM) + "Numbers missing in name                = " + missing);
                ctx.tt(Space(iLM) + "(Traits of these numbers may be lacking)");
            }
            ctx.tt(string.Empty);
            ctx.tt("EFFECT OF CONTROLLING NUMBERS CORRESPONDING TO EACH LETTER IN NAME:");
            ctx.tt(Space(iLM) + "Highest count of Number found in name  = " + result.HighestCountNumber);
            ctx.tt(Space(iLM) + "As a result of benefic influence of this high count number -  " + result.ControllingText);
        }

        private static void EmitEssenceNumbers(AstroContext ctx, string sName, int iLM)
        {
            ctx.tt(string.Empty);
            ctx.tt("ESSENCE NUMBER OF YOUR DATE:");
            int iX = 0, iY = 0;
            string txt = string.Empty;
            for (int z = 0; z < sName.Length; z++)
            {
                char ch = sName[z];
                if (ch != ' ' && ch != '.')
                {
                    int idx = Letters.IndexOf(ch);
                    if (idx >= 0)
                    {
                        iX = int.Parse(PythagoreanDigits.Substring(idx, 1), CultureInfo.InvariantCulture);
                        iY += iX;
                        txt = EssenceParagraph(iX);
                    }
                }
                string block = "From your year of age: " + (iY - iX) + ", upto year of age: " + iY + ", you are destined to be governed by the following effect of Essence Number:-\r\n" + txt + "\r\n";
                ctx.tt(Space(iLM) + block);
            }
        }

        private static void EmitMiscNumbers(AstroContext ctx, DateTime dtDate, int iLM)
        {
            int iX = dtDate.Day + dtDate.Month + dtDate.Year;
            int lpn = FnCalcRootNum(iX);
            int iY = dtDate.Year - (lpn - 1) + 27;
            int ind1 = (dtDate.Year + 27 == iY) ? (dtDate.Year + 27) : (iY + 9);
            int ind2 = ind1 + 27;
            int ind3 = ind1 + 54;
            int bmRoot = FnCalcRootNum(dtDate.Month);
            int bdRoot = FnCalcRootNum(dtDate.Day);
            int byRoot = FnCalcRootNum(dtDate.Year);

            // Pinnacles
            int pA = 36 - lpn - 1;
            int pB = pA + 8;
            int pC = pB + 8;
            _ = "From birth upto year " + pA + ", you are destined to have first pinnacle of your life.";
            _ = "From the year " + pA + ", upto year " + pB + " you are destined to have second pinnacle of your life.";
            _ = "From the year " + pB + ", upto year " + pC + " you are destined to have third pinnacle of your life.";

            // Challenges (pNumerology.vb lines 931-952)
            int cA = bdRoot - bmRoot; if (cA < 0) cA += 9;
            int cB = byRoot - bdRoot; if (cB < 0) cB += 9;
            int cC = cA - cB; if (cC < 0) cC += 9;
            cA = FnCalcRootNum(cA);
            cB = FnCalcRootNum(cB);
            cC = FnCalcRootNum(cC);

            var sb = new StringBuilder();
            int[] chall = { cA, cB, cC };
            for (int idx = 0; idx < chall.Length; idx++)
            {
                sb.Append("\r\n").Append(ChallengeParagraph(chall[idx]));
            }

            // Unused local strings above mirror VB6 overwritten Txt vars; Txt2 is printed:
            _ = ind2;
            _ = ind3;
            string txt2 = "You are destined to have first challenge in your life as under:-" + sb;
            ctx.tt(string.Empty);
            ctx.tt("EFFECT OF MISCELLANEOUS NUMBERS OF YOUR DATE:");
            ctx.tt(Space(iLM) + txt2);
        }

        private static void EmitBirthYearMonthNumber(AstroContext ctx, DateTime dtDate, int iLM)
        {
            string sumStr = (dtDate.Day + dtDate.Month + dtDate.Year).ToString(CultureInfo.InvariantCulture);
            int folded = 0;
            for (int k = 0; k < Math.Min(4, sumStr.Length); k++)
                folded += int.Parse(sumStr.Substring(k, 1), CultureInfo.InvariantCulture);

            int iSunSign = LegacySunSign();
            string txt = "The year number totalled and added to itself indicates an important year in the destiny." +
                         " In your case, Year Number reduces to " + (dtDate.Year + folded) + "." +
                         " You are destined to have some major change of environment in opening the skies for you." +
                         "Lucky number in General Matters harmonious for your birth number is " + iSunSign;
            ctx.tt(string.Empty);
            ctx.tt("EFFECT OF BIRTH MONTH AND BIRTH YEAR:");
            ctx.tt(Space(iLM) + txt);
        }

        private static int LegacySunSign()
        {
            // pNumerology.vb line 987 shadows Dim dtDate As Date (#1/1/0001#)
            double dJDFx = (new DateTime(1, 1, 1) - new DateTime(1899, 12, 31)).TotalDays;
            double dblM = FNFR(2.994397 + dJDFx / 365.25964) * 360.0;
            double dX = 1.9142998 * FNSN(dblM) + FNSN(2.0 * dblM) / 50.0290666 + FNSN(3.0 * dblM) / 3455.396;
            double dY = FNFR((279.205588 + dJDFx * 0.98564735 + dX) / 360.0 + 100.0) * 360.0;
            double dSunBriefSyn = FNR(dY, 360.0);
            return VbCInt(FNTGR(FNQ(dSunBriefSyn))) + 1;
        }

        private static string[] MakeNameVariations(AstroContext ctx, string nativeName, int iLM)
        {
            var sNam = new string[6];
            for (int i = 0; i < 6; i++) sNam[i] = string.Empty;
            string txt = nativeName ?? string.Empty;
            int iX = txt.IndexOf(' ') + 1; // 1-based InStr
            int iY = (iX > 0 && iX < txt.Length) ? txt.IndexOf(' ', iX) + 1 : 0;
            int iZ = (iY > 0 && iY < txt.Length) ? txt.IndexOf(' ', iY) + 1 : 0;
            if (iY < 1) return sNam;

            string first = txt.Substring(0, iX);
            string mid;
            string last;
            string abbr1 = txt.Substring(0, 1);
            string abbr2 = txt.Substring(iX, 1);
            if (iZ < 1)
            {
                mid = txt.Substring(iX, iY - iX - 1);
                last = txt.Substring(iY);
            }
            else
            {
                mid = txt.Substring(iX, iY - iX - 1);
                last = txt.Substring(iZ);
            }

            sNam[1] = abbr1 + "." + abbr2 + ". " + last;
            sNam[2] = abbr2 + ". " + last;
            sNam[3] = mid + " " + last;
            sNam[4] = first + " " + abbr2 + ". " + last;

            ctx.tt(string.Empty);
            ctx.tt("YOUR NAME - " + nativeName);
            for (int i = 1; i <= 4; i++)
            {
                string pair = FnCalcNameNumber(sNam[i]);
                string r = pair.Substring(pair.IndexOf(',') + 1);
                ctx.tt(Space(iLM) + "If changed to - " + sNam[i] + "  then your name number = " + r.Trim());
            }
            return sNam;
        }

        private static int NameRoot(string letters)
        {
            if (string.IsNullOrEmpty(letters)) return 0;
            string pair = FnCalcNameNumber(letters);
            return int.Parse(pair.Substring(pair.IndexOf(',') + 1), CultureInfo.InvariantCulture);
        }

        private static List<int[]> BuildPyramid(string numbers)
        {
            var rows = new List<int[]>();
            if (string.IsNullOrEmpty(numbers)) return rows;
            string current = numbers;
            rows.Add(ToDigits(current));
            while (current.Length > 1)
            {
                var next = new StringBuilder(current.Length - 1);
                for (int i = 1; i < current.Length; i++)
                {
                    int sum = int.Parse(current.Substring(i - 1, 1), CultureInfo.InvariantCulture) +
                              int.Parse(current.Substring(i, 1), CultureInfo.InvariantCulture);
                    if (sum >= 10) sum = FnCalcRootNum(sum);
                    next.Append(sum);
                }
                current = next.ToString();
                rows.Add(ToDigits(current));
            }
            return rows;
        }

        private static int[] ToDigits(string text)
        {
            var values = new int[text.Length];
            for (int i = 0; i < text.Length; i++)
                values[i] = int.Parse(text.Substring(i, 1), CultureInfo.InvariantCulture);
            return values;
        }

        private static void CountNumbers(string numbers, NumerologyResult result)
        {
            var counts = new int[10];
            for (int i = 0; i < numbers.Length; i++)
            {
                int n = int.Parse(numbers.Substring(i, 1), CultureInfo.InvariantCulture);
                if (n >= 1 && n <= 9) counts[n]++;
            }
            int highest = 0;
            int which = 0;
            for (int i = 1; i <= 9; i++)
            {
                result.NumberCounts[i - 1] = counts[i];
                if (counts[i] == 0) result.MissingNumbers.Add(i);
                if (counts[i] > highest)
                {
                    highest = counts[i];
                    which = i;
                }
            }
            result.HighestCountNumber = which;
            result.HighestCountTimes = highest;
            for (int i = 1; i <= 9; i++)
            {
                if (counts[i] == highest && highest > 0) result.TiedNumbers.Add(i);
            }
        }

        private static string MasterSentence(DateTime born)
        {
            string total = (born.Day + born.Month + born.Year).ToString(CultureInfo.InvariantCulture);
            if (total.Length < 4) return string.Empty;
            int folded = int.Parse(total.Substring(0, 1), CultureInfo.InvariantCulture) +
                         int.Parse(total.Substring(1, 1), CultureInfo.InvariantCulture) +
                         int.Parse(total.Substring(2, 1), CultureInfo.InvariantCulture) +
                         int.Parse(total.Substring(3, 1), CultureInfo.InvariantCulture);
            if (folded > 9 && folded < 100)
            {
                if (folded % 11 == 0)
                    return "Your Master Number is " + folded + " which is higher octave of root number " + FnCalcRootNum(folded);
                return "There is no Master Number for your date of birth.";
            }
            return string.Empty;
        }

        private static string PlaneSentence(string name)
        {
            var element = new int[5];
            for (int i = 0; i < name.Length; i++)
            {
                string letter = name.Substring(i, 1);
                if (letter == "A" || letter == "H" || letter == "J" || letter == "N" || letter == "P" || letter == "G" || letter == "L")
                    element[1]++;
                else if (letter == "E" || letter == "W" || letter == "D" || letter == "M")
                    element[2]++;
                else if (letter == "O" || letter == "R" || letter == "I" || letter == "Z" || letter == "B" || letter == "S" || letter == "sT" || letter == "X")
                    element[3]++;
                else if (letter == "K" || letter == "F" || letter == "Q" || letter == "U" || letter == "Y" || letter == "C" || letter == "V")
                    element[4]++;
            }
            int highest = 0;
            for (int i = 1; i <= 4; i++)
            {
                if (element[i] > highest) highest = element[i];
            }
            switch (highest)
            {
                case 1: return "You belong to mental plane of expression. You predominantly rely heavily on mind, on reasoning, and using facts to make decisions.";
                case 2: return "You belong to physical plane of expression. It suggests the systemic behaviour of the disciplined, the practical, the builder, using energies on the here and how.";
                case 3: return "You belong to emotional plane of expression. It develop qualities of imagination, orginality and inspiration guided by emotions and sentiment";
                case 4: return "You belong to intuitive plane of expression. This promote inspiration, idea development, spiritual inclinatiion, and what you might call that sixth sense";
                default: return string.Empty;
            }
        }

        private static bool TryDate(string text, out DateTime parsed)
        {
            parsed = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(text)) return false;
            string t = text.Trim();
            string[] fmts = { "dd.MM.yyyy", "d.M.yyyy", "dd/MM/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };
            if (DateTime.TryParseExact(t, fmts, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed)) return true;
            return DateTime.TryParse(t, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed);
        }

        private static string BirthAdviceText(int root)
        {
            if (root == 4)
                return "       Your birth number is '4'. It is written in ancient books not to extend its power as from a worldly standpoint, this number is not a lucky one. It indicates that the native will have to face up and downs, treacheries, mysterious problems in the run of their lives besides heavy responsibility. If wealthy then without happiness,if in love, called on to pay too high a price. You are  advised to use 1,10,19,28 dates of every month for your important works.Instead, use golden brown and yellow colours, Sunday and Monday, diamond or topaz.";
            if (root == 8)
                return "       Your birth number is '8'. It is advised in ancient books not to increase its power because from a worldly standpoint, this number is not a lucky one. It is indicates that the  native seldom get the reward that they are entitled to. It is related with sacrifices,grave responsibility, anxiety and care, if wealthy then without happiness, if successful  in love, called on to pay too high a price. So, you may use 5,14,23 dates, Wednesdays & fridays,light grey white &, glistening materials, or mixed shades (but light),diamond, platinum or silver for favourable results.";
            return string.Empty;
        }

        public static string VowelParagraph(int root)
        {
            switch (root)
            {
                case 1: return "With a 1 Soul Urge, you achieve a sense of contentment when you succeed in any type of competition. You need to have the sense that you are a winner at doing what you do. Winning makes you feel accepted and appreciated and these are keys to being fulfilled.";
                case 2: return "With a 2 Soul Urge, you have a deep inner need for love and harmony in your life. Resolving problems using mediation and diplomacy produces a warm sense of achievement. When you avoid the pain of stress and conflict, you are well on the road to feeling fulfilled.";
                case 3: return "With a 3 Soul Urge, you gain a sense of contentment when you engage in creative endeavors. Exercising your verbal or writing talents to gain status in your environment makes you feel good about yoursel Social interaction and just having a good time produces a sense of fulfillment.";
                case 4: return "With a 4 Soul Urge, there is an ever-present need to feel secure in a financial and in a professional sense. You gain happiness in the knowledge your debts are gone and your home environment is solid. When others show appreciation for your knowledge and expertise, you achieve a sense of fulfillment.";
                case 5: return "With a 5 Soul Urge, the desire to have complete freedom to be in control of your affairs is paramount in your makeup. Happiness is having the latitude to go where you want to go and do what you want to do. Tasting life in an unrestrained fashion produces a sense of fulfillment.";
                case 6: return "With a 6 Soul Urge, having a sense of being needed and appreciated is an always present pressure. You have a strong need for acknowledgment. Fulfillment comes when you are looked up to by your family, friends, or coworkers for the efforts you expend on their behal";
                case 7: return "With a 7 Soul Urge, you have a strong inner need to gain a spiritual sense about the world around you. You have an inborn appreciation for nature and the wonders of the world around you. Fulfillment comes with being able to spend time in solitude and in seeking wisdom.";
                case 8: return "With an 8 Soul Urge, you harbor a focused drive to achieve in a material sense and to gain a position of authority and power. Happiness is financial freedom, a well established business or, at least, a very secure job. Status in your environment produces fulfillment.";
                case 9: return "With a 9 Soul Urge, you are happiest when you can do something to benefit humanity. You have a strong desire to make a difference in the world. Living life fully and helping where you can produces a sense of fulfillment.";
                default: return string.Empty;
            }
        }

        public static string ConsonantParagraph(int root)
        {
            switch (root)
            {
                case 1: return "You dream of being a leader and one who is in charge. You want to be known for your courage, daring, and original ideas. You seek unconquered heights. People may get a first impression that you are very aggressive and sure of yoursel";
                case 2: return "You dream of close and meaningful relationships, cooperation with those around you; family and friends. You want to be a peacemaker and mediator. You present an image that you are a very pliable and easygoing person who would be very easy to get along with.";
                case 3: return "You dream of artistic expression; writing, painting, music. You would seek to more freely express your inner feeling and obtain more enjoyment from life. You also dream of being more popular, likable, and appreciated.";
                case 4: return "You dream of being a very solid citizen that people can depend upon. You strive for organization and predictable order. You want to be recognized as a person with a plan and the discipline to make that plan work like clockwork.";
                case 5: return "You dream of being totally free and unrestrained by responsibility. You see yourself conversing and mingling with the natives in many nations, living for adventure and life experiences. You imagine what you might accomplished.";
                case 6: return "You dream of guiding and fostering the perfect family in the perfect home. You crave the devotion from offspring and a loving spouse. You picture yourself in the center of a successful domestic unit.";
                case 7: return "You dream of having the opportunity to read, study, and shut yourself off from worldly distractions. You can see yourself as a teacher, mystic, or ecclesiastic, spending your life in the pursuit of knowledge and learning.";
                case 8: return "You dream of success in the business or political world, of power and control of large material endeavors. You crave authority and recognition of executive skills. Your secret self may have very strong desire to become an entrepreneur.";
                case 9: return "You dream of being creative, intellectual, and universal; the selfless humanitarian. You understand the needy and what to help them. You would love to be a person people count on for support and advice.";
                default: return string.Empty;
            }
        }

        public static string ControllingParagraph(int number)
        {
            switch (number)
            {
                case 1: return "With more than the expected number of ones in your name, you may be very headstrong and even overly assertive in your will to lead. Avoid being too quick to demand your own way.";
                case 2: return "You're very considerate of others and have a flair for compromise. Harmony and agreement making may be a major career advantage. You are faithful and adaptable, even to the extent of giving too much. You have a significant appreciate of the arts.";
                case 3: return "You have more than your fair share of creative talent. You have the kind of imagination that makes you special in music, painting, writing, design, or other artistic endeavors. Indeed, you may tend to scatter yourself a bit at times. You have a 'gift for gab' and express yourself well.";
                case 4: return "If you have more than the average of one 4 in your name, your ability to engage yourself in concrete plans will be a strong trait. You know the value of things and have the willingness to work toward long range goals. You understand details and respect law and order. You may tend to become too rigid and narrow in your thinking.";
                case 5: return "With 5 or more 5s, you may have a very restless nature needing much stimulation. It may be hard to apply yourself to any one project because you tend to get too many things going on at the same time. If this number become too heavy in a name, there is a lessening of attention to detail and less respect for law and order. Properly channeled, this excess of 5s aids salesmanship and promotion.";
                case 6: return "A more than average number of 6s in the name produces strongly possessed beliefs and emotions. Ideals are strongly held and seldom surrendered. Your humanitarian spirit and sense of generosity may be outstanding traits in your nature. But your leadership and parenting may be too strict and unyielding sometimes. Loyalty is often consider an absolute necessity. Traditions are strong.";
                case 7: return "If you are that rare individual who has many 7s in your name, it may be said that you 'dance to a different drummer.' Your mind is highly scientific and proof oriented. You take nothing on faith. Many of your ideas will be considered odd and out of step with most of the world around you. Emotions are very controlled.";
                case 8: return "With 2 or more 8s you may have an intensity in your nature that drives toward power and control of others. You have a strong drive to accomplish, work, guide and command. Life may hold many tests and be frustrating at times, but the rewards can be high. Be aware of the stress in your life.";
                case 9: return "With many 9s in your name you may be overly sensitive to the world and become an idealist in some aspect of society. You may be generous to a fault. You may take such issues as religion or philosophy to an extreme.";
                default: return string.Empty;
            }
        }

        public static string BirthDayParagraph(int dayOrRoot)
        {
            switch (dayOrRoot)
            {
                case 1: return "The number 1 energy suggests that there is perhaps more executive ability and leadership qualities in your makeup than your lifepath may have indicated. A birthday on day 1 of any month gives a measure of will power and self-confidence, and very often a rather original approach. This 1 energy may diminish your ability and desire to handle details, preferring instead to paint with a broad brush. You may be sensitive, but your feelings stay rather repressed.";
                case 2: return "Your birth on the 2nd day of the month adds a degree of emotion, sensitivity, and intuition to your reading. The 2 is a very social number allowing you to make friends easily and quickly. Yet you are apt to have a rather nervous air in the company of a large group. You have a warmhearted nature and emotional understanding that constantly seeks affection. You are more prone than most to become depressed and moody, as emotions can turn inward and cause anxiety and mental turmoil. It can be hard for you to bounce back to reality when depression sets in. ";
                case 3: return "Being born on the 3rd day of the month is likely to add a good bit of vitality to your life. The energy of 3 allows you bounce back rapidly from setbacks, physical or mental. There is a restlessness in your nature, but you seem to be able to portray an easygoing, sometimes 'couldn't care less' attitude. You have a natural ability to express yourself in public, and you always make a very good impression. Good with words, you excel in writing, speaking, and possibly singing. You are energetic and always a good conversationalist. You have a keen imagination, but you tend to scatter your energies and become involved with too may superficial matters. You are affectionate and loving, but sometimes too sensitive. You are subject to rapid ups and downs. ";
                case 4: return "Being born on the 4th day of the month should help make you a better manager and organizer. You may be more responsible and self-disciplined than your Life Path suggested because of this date. Sincere and honest, you are a serious and hard working individual. Limitations may be imposed by this 4 energy, especially if this number is active elsewhere in your reading. Your feelings are likely to seem somewhat repressed at times. The number 4 has something of an inhibiting effect on your ability to show and express affections, as feeling are very closely regulated and controlled. Even if it by itself, you are apt to be much more practical, rational, and conscious of details. There is a good deal of rigidity and stubbornness associated with the number 4.";
                case 5: return "With a birthday on the 5th of the month you are inclined to work well with people and enjoy them. You are talented and versatile, very good at presenting ideas. You may have a tendency to get itchy feet at times and need change and travel. You tend to be very progressive, imaginative and adaptable. Your mind is quick, clever and analytical. A restlessness in your nature may make you a bit impatient and easily bored with routine. You may have a tendency to shirk responsibility. ";
                case 6: return "A birthday on the 6th of the month adds a tone of responsibility, helpfulness, and understanding to your natural inclinations. Those born on the sixth are more apt to be open and honest with everyone, and more caring about family and friends, too. This is a number associated with responsibility and caring, and no matter what your lifepath may be, this birthday lends a degree of concern for others. ";
                case 7: return "Born on the 7th day of month gives you a tendency to be something of a perfectionist and makes you more individualistic in many ways. Your mind is good at deep mental analysis and complicated reasoning. You are very psychic and sensitive, and you should usually follow your hunches. You may not take orders too well, so you may want to work alone or in a situation where you can be the boss. This birthday gives a tendency to be somewhat self-centered and a little stubborn. ";
                case 8: return "Born on the 8th day of the month, you have a special gift for business, as you can conceive and plan on a grand scale. You have good executive skills and you're a good judge of values. You should try to own your own business, because you have such a strong desire to be in control. You are generally reliable when it comes to handling money; you can be trusted in this regard. Idealistic by nature, you are never too busy to spend some time on worthwhile causes, especially if managerial support are needed. There is much potential for material success associated with this number. ";
                case 9: return "Your birth on the 9th day of the month adds a tone of idealism and humanitarianism to your nature. You become one who can work easily with people because you are broadminded, tolerant and generous. You are ever sensitive to others' needs and feelings, and even if the other numbers in your core makeup don't show it, you are very sympathetic and compassionate. Your feeling run deep and you often find yourself in dramatically charged situations. This 9 energy always tends to give more that it gets. ";
                case 10: return "Your birth on the 10th day of the month adds a tone of independence and extra energy to your Life Path. The number 1 energy suggest more executive ability and leadership qualities than you path may have indicated. A birthday on the 10th of any month gives greater will power and self-confidence, and very often a rather original approach. This 1 energy may diminish your ability and desire to handle details, preferring instead to paint with a broad brush. You are sensitive, but your feeling stay somewhat repressed. You have a compelling manner that can be dominating in many situations. ";
                case 11: return "Your birth on the 11th day of the month makes you something of a dreamer and an idealist. You work well with people because you know how to use persuasion rather than force. There is a strong spiritual side to your nature, and you may have intuitive qualities inherent in your make up, too. You are very aware and sensitive, though often temperamental. Although you have a good mind and you are very analytical, you may not be comfortable in the business world. You are definitely creative and this influence tends to make you more of a dreamer than a doer. ";
                case 12: return "Being born on the 12th day of the month (3 energy) is likely to add a good bit of vitality to your life. The energy of 3 allows you bounce back rapidly from setbacks, physical or mental. There is a restlessness in your nature, but you seem to be able to portray an easygoing, sometimes 'couldn't care less' attitude. You have a natural ability to express yourself in public, and you always make a very good impression. Good with words, you excel in writing, speaking, and possibly singing. You are energetic and always a good conversationalist. You have a keen imagination, but you tend to scatter your energies and become involved with too may superficial matters. Your mind is practical and rational despite this tendency to jump about. You are affectionate and loving, but very sensitive. You are subject to rapid ups and downs. ";
                case 13: return "Being born on the 13th day of the month should help make you a better manager and organizer, but it may also give you a tendency to dominate people a bit. You may be more responsible and self-disciplined than your Life Path suggested because of this date. Sincere and honest, you are a serious, hard working individual. Limitations may be imposed by this 4 energy, especially if there is additional indications the number elsewhere in your number. Your feeling are likely to seem somewhat repressed at times. Even if it by itself, you are apt to be much more practical, rational, and conscious of details. Your intolerance and insistence on complete accuracy can be irritating to some. ";
                case 14: return "With a birthday on the 14th of the month (5 energy) you are inclined to work well with people and enjoy them. You are talented and versatile, very good at presenting ideas, and you are also very good at organization and systematizing. You may have a tendency to get itchy feet at times and need change and travel. You tend to be very progressive, imaginative and adaptable. Your mind is quick, clever and analytical. A restlessness in your nature may make you a bit impatient and easily bored with routine, and rebel against it. You have a tendency to shirk responsibility. ";
                case 15: return "With a birthday on the 15th of any month, you are apt to have really strong attachments to home, family and domestic scene. The 1 and 5 equaling 6, provide the sort of energy that makes you an excellent parent or teacher. You are very responsible and capable. This is an attractive and an attracting influence. You like harmony in your environment and strive to maintain it. You tend to learn by observation rather than study and research. You may like to cook, but you probably don't follow recipes. This number shows artistic leanings and would certainly support an talents that may be otherwise in your makeup. You're a very generous and giving person, but perhaps a bit stubborn in ways. ";
                case 16: return "Your birth on the 16th day of the month gives a sense of loneliness and generally the desire to work alone. You are relatively inflexible, and insist on your being independent. You need a good deal of time to rest and to meditate. You are introspective and a little stubborn. Because of this, it may not be easy for you to maintain permanent relationships, but you probably will as you are very much into home and family. This birth day inclines to interests in the technical, the scientific, and to the religious or the unknown realm of spiritual explorations. The date gives you a tendency to seek unusual approaches and makes your style seem a little different and unique to those around you. Your intuition is aided by the day of your birth, but most of your actions are bedded in logic, responsibility, and the rational approach. You may be emotional, but have a hard time expressing these emotions. Because of this, there may be some difficulty in giving or receiving affection. ";
                case 17: return "Your birth on the 17th day of the month suggests that you are very fortune financially, because this date is very good for business interest and a solid business sense. Although you are probably very honest and ethical, this birthday enables you to be shrewd and successful in the world of business and commercial enterprise. You have excellent organizational, managerial, and administrative capabilities enabling you to handle large projects and significant amounts of money with relative ease. You are ambitious and highly goal-oriented, although you may be better at starting projects than you are at finishing them. A sensitivity in your nature, often repressed below the surface of awareness, makes it hard to give or receive affection. ";
                case 18: return "Your birthday on the 18th day of the month suggests than you are one who can work well with a group, but still remain someone who needs to maintain individual identity. There is a humanistic or philanthropic approach to business circumstances in which you find yoursel You may have good executive abilities, as you are very much the organizer and administrator. You are broad-minded, tolerant and generous; a compassionate person that can inspire others with imaginative ideas. Some of your feelings may be expressed, but even more of them are apt to be repressed. There is a lot of drama in your personality and in the way you express yourself to others. Oddly enough, you don't expect as much in return as you give. ";
                case 19: return "Your birth on the 19th day of the month adds a tone of independence and extra energy to your life path. But at the same time, it poses a number of obstacles to overcome before you are able to be as independent as you would like. The number 1 energy suggests more executive ability and leadership qualities than your path may have indicated. A birthday on the 19th of any month gives greater will power and self-confidence, and very often a rather original approach; but with this, a somewhat self-centered approach to life that may be in conflict with some of the other influences in your life. This 1 energy may diminish your ability and desire to handle details, preferring instead to paint with a broad brush. You are sensitive, but your feeling stay somewhat repressed. You have a compelling manner that can be dominating in many situations. You do not tend to follow convention or take advice very well. Consequently, you tend to learn through experience; sometimes hard experiences. The 19/1 is a loner number and you may experience feelings of being alone even if you are married. You may take on a tendency to be nervous and anger more easily than your Life Path number suggests. ";
                case 20: return "Your birth on the 20th day of the month adds a degree of emotion, sensitivity, and intuition to your reading. The 2 energy provided here is very social, allowing you to make friends easily and quickly. Yet you are apt to have a rather nervous air in the company of a large group. You have a warmhearted nature and emotional understanding that constantly seeks affection. You are very prone to become depressed and moody, as emotions can turn inward and cause anxiety and mental turmoil. It can be hard for you to bounce back to reality when depression sets in. When things are going well, you can go just as far the other way and become extremely affectionate. ";
                case 21: return "Being born on the 21st day of the month (3 energy) is likely to add a good bit of vitality to your life. The energy of 3 allows you bounce back rapidly from setbacks, physical or mental. There is a restlessness in your nature, but you seem to be able to portray an easygoing, sometimes 'couldn't care less' attitude. You have a natural ability to express yourself in public, and you always make a very good impression. Good with words, you excel in writing, speaking, and possibly singing. You are energetic and always a good conversationalist. You have a keen imagination, but you tend to scatter your energies and become involved with too may superficial matters. Your mind is practical and rational despite this tendency to jump about. You are affectionate and loving, but very sensitive. You are subject to rapid ups and downs. ";
                case 22: return "While sometimes employing unorthodox approaches, you are capable of handling large scale undertakings, assuming great responsibility, and working long and hard towards their completion. Often, especially in the early part of life, there is rigidity or stubbornness, and a tendency to repress feelings. Idealistic, you work for the greater good with a good deal of inner strength and charisma. An extremely capable organizer, but likely to paint with broad strokes rather than detail. You are very aware and intuitive. You are subject to a good deal of nervous tension. ";
                case 23: return "With a birthday on the 23rd of the month (5 energy) you are inclined to work well with people and enjoy them. You are talented and versatile, very good at presenting ideas. You may have a tendency to get itchy feet at times and need change and travel. You tend to be very progressive, imaginative and adaptable. Your mind is quick, clever and analytical. A restlessness in your nature may make you a bit impatient and easily bored with routine. You may have a tendency to shirk responsibility. Very sociable, you make friends easily and you are an excellent traveling companion. ";
                case 24: return "Born on the 24th, you have a greater capacity for responsibility and helping others than may have shown in your life path. You may also become the mediator and peacemaker in inharmonious situations. Devoted to family, you tend to manage and protect. This birth date adds to the emotional nature and perhaps to the sensitivities. Affections are important to you; both the giving and the receiving. ";
                case 25: return "Your birth on the 25th day of the month (7 energy) modifies your life path by giving you some special interest in technical, scientific, or other complex and often hard to understand subjects. You may become something of a perfectionist and a stickler for details. Your thinking is logical and intuitive, rational and responsible. Your feelings may run deep, but you are not very likely to let them show. This birthday makes you a more private person, more introspective and perhaps more inflexible. In friendships you are very cautious and reserved. You are probably inventive, and given to unique approaches and solutions. ";
                case 26: return "Your birth on the 26th day of the month (8 energy) modifies your life path by increasing your capability to function and succeed in the business world. In this environment you have the skills to work very well with others thanks to the 2 and 6 energies combining in this date. There is a marked increase in organizational, managerial, and administrative abilities. You are efficient and handle money very well. Ambitious and energetic, while generally remaining cooperative and adaptable. You are conscientious and not afraid of responsibility. Generally sociable and diplomatic, you tend to use persuasion rather than force. You have a wonderful combination of being good at both the broad strokes and the fine detail; good at starting and continuing. This birthday is practical and realistic, often seeking material satisfaction. ";
                case 27: return "Your birth on the 27th day of the month (9 energy) adds a tone of selflessness and humanitarianism to your life path. Certainly, you are one who can work very well with people, but at the same time you need a good bit of time to be by your self to rest and meditate. Regardless of your life path number, there is a very humanistic and philanthropic approach in most of things that you do. This birthday helps you be broadminded, tolerant, generous and very cooperative. You are the type of person who uses persuasion rather than force to achieve your ends. You tend to be very sensitive to others' needs and feelings, and you able to give much in the way of friendship without expecting a lot in return. ";
                case 28: return "Your birth on the 28th day of the month (1 energy) adds a tone of independence and extra energy to your Life Path. The number 1 energy suggest more executive ability and leadership qualities than you path may have indicated. A birthday on the 28th of any month gives greater will power and self-confidence, and very often a rather original approach. Unlike much of the other 1 energy, this birthday is one that endow with the ability to start a job and continue on until it is finished. You may prefer to use the broad brush, but you can handle details as well. You are sensitive, but your feeling stay somewhat repressed. You have a compelling manner that can be dominating in many situations. ";
                case 29: return "Your birthday on the 29th adds a tone of idealism to your nature. You are imaginative and creative, but rather uncomfortable in the business world. You are very aware and sensitive, with outstanding intuitive skills and analytical abilities. The 29 reduces to 11, one of the master numbers which often produces much nervous tension. This is the birthday of the dreamer rather than the doer. You do, however, work very well with people. ";
                case 30: return "Your birthday on the 30th day of the month shows individual self-expression is necessary for your happiness. You tend to have a good way of expressing yourself with words, certainly in a manner that is clear and understandable. You have a good chance of success in fields requiring skill with words. You can be very dramatic in your presentation and you may be a good actor or a natural mimic. You have a vivid imagination that can assist you in becoming a good writer or story-teller. Strong in your opinions, you always tend to think you are on the right side of an issue. There may be a tendency to scatter your energies and have a lot of loose ends in your work. You may have significant artistic talent and be very creative. ";
                case 31: return "Your birthday suggests that you are a good organizer and manager, an energetic and dependable worker; attributes often showing success in the business world. Serious and sincere, you have the patience and determination necessary to accomplish a great deal. Your approach can be original, but often rigid and stubborn. Sensitivity may be present, but feeling are likely to be repressed. You are good with detail and insist on accuracy, but at times scatter energies. Practical thinker, but not without imagination. You love travel and don't like to live alone. You should probably marry early, for responsibility is necessary for your stability.   ";
                default: return string.Empty;
            }
        }

        public static string LifePathParagraph(int lifePath)
        {
            switch (lifePath)
            {
                case 1: return "The Life Path 1 suggests that you entered this plane with skills allowing you to become a leader type rather easily. Your nature is charged with individualistic desires, a demand for independence, and the need for personal attainment. Many of our military generals, corporate leaders, and political leaders are men and women having the Life Path 1. When you display positive 1 traits your mind is capable of significant creative inspiration, and it possesses the enthusiasm and drive to accomplish a great deal. You are very good at getting the ball rolling; initiating new projects is your forte. You are at your best when confronted with obstacles and challenges, as you combat these with strength and daring. This is both the physical and inner varieties of strength. With this strength comes utter determination and the capability to lead. As a natural leader you have a flair for taking charge of any situation. You have a tendency to do this, even if, at times, it is not appropriate for you to do so. Highly original, you may have talents as an inventor or innovator of some sort. In any work that you choose, your independent attitude can show through. You have very strong personal needs and desires, and you feel it is always necessary to follow your own convictions. You tire of routine and highly detailed tasks rather quickly. You are ambitious and assertive in promoting yoursel Although you may hide the fact for social reasons, you can be self-centered and demand to have your way in many circumstances. That said, for the most part, you are considered very good company, friendly, good-natured, and a wonderful conversationalist. People like you and are drawn to you. It is a good thing they are, because you are very sensitive to disapproval and you don't handle it very well. There are several ways that the negative side of the 1 can show up. The 1 always has the potential for greatness as a leader, but they may fail as a follower. Unfortunately, sometimes you have to follow for a while before you are allowed to lead and this can be a difficult time. When the 1 Life Path person is not fully developed and expressing the negative side of this number, the demeanor may appear very dependent rather than independent, particularly in the early years. If you are expressing this negative trait of the number 1, you are likely to be very dissatisfied with your circumstances, and long for self-sufficiency. This might be defined as the weak or dependent side of the negative 1 Life Path. On the strong side of this negative curve, the 1 energy can become too self-serving, selfish and egotistical. Avoid being too bossy and demanding.";
                case 2: return "The Life Path 2 suggests that you entered this plane with a spiritual quality in your makeup allowing you to be one of the peacemakers in society. Your strengths come from an ability to listen and absorb. You are a fixer, a mediator, and a very diplomatic type of person using persuasive skills rather than forcefulness to make your way in the world. When you embrace and exhibit the strenghth of your spiritual side, you are intuitive, avant-garde, idealistic, and visionary. These extremes make you interesting with much to offer society. You have the potential to be a deep-thinker, and no doubt interested in understanding many of life's mysteries and more intriguing facets. If you are living with the positive attributes of the number 2 Life Path, you are apt to have the most delicate ability to be balanced and fair. You clearly see the full spectrum of viewpoints in any argument or situation, and because of this, people may seek you out to be a mediator. In this role you are able to settle disputes with the most unbiased flair. There is sincere concern for others; you think the best of people, and want the best for them. You are honest and open in thought, word and deed. You excel in any form of group activity where your expertise in handling and blending people can be used effectively. Manners and tact mark your way with others, and you are not one to dominate a group or situation. You are the master of compromise and of maintaining harmony in your environment. As the ultimate team member, you never demand praise or recognition. In many ways, you are a creature of habit and routine, and you like your path and pattern well worn and familiar. Your ability to analyze and render accurate judgments is a wonderful natural trait you bring to the business world. You strive for complete accuracy and even perfection in your work. Perhaps you are not a leader, but you are a visionary and a very talented idea person. On the negative side of the 2, nervous energy is a trait often observed in the 2. Because of this, you may be seen as an extremist who is sometimes the zealot in expressing likes and dislikes. Nervous tension can bring the normally easygoing 2 into a state of emotional outrage, which to those around you, may seem so out of character. Indeed, the 2 can sometimes become oversensitive. In some instances, the strength of the 2 can also become its weakness. You may find it hard to decide what to do at times. Twos often struggle against indecisiveness. Making decisions and getting your life in gear, so to speak, may be a challenge. There is a tendency for the many 2s to harbor feelings of uneasiness, and dissatisfaction with accomplishments and personal progress in life. The biggest obstacle and difficulty you may face is that of passivity and a state of apathy and lethargy. The negative 2 can be very pessimistic. When this sets in to any degree, you are able to accomplishes very little. If living on the negative side of the 2, you may lack common sense, and you are quite often unable to distinguish between fantasy and reality. Even the more positive individuals with the 2 Life Path will prefer a more amiable and less competitive environment, often shunning the business world. You can best serve society in endeavors utilizing your skills of counseling and guidance. Much of your idealism is people oriented and quite humanitarian in nature. You expect a great deal of yoursel";
                case 3: return "The Life Path 3 indicates that you entered this plane with a strong sense of creativity and with wonderful communication skills. Achievement for you most likely comes through engaging your ingenious expression. A truly gifted 3 possesses the most exceptional innovative skills, normally in the verbal realm, writing, speaking, acting, or similar endeavors. Here we are apt to find the entertainers of the world, bright, effervescent, sparkling people with very optimistic attitudes. The bright side of this path stresses harmony, beauty and pleasures; of sharing your inventive talents with the world. Capturing your capability in creative self-expression is the highest level of attainment for this life path.  Life is generally lived to the fullest, often without much worry about tomorrow. You are not very good at handling money because of a general lack of concern about it. You spend it when you have it and don't when you don't. The 3 loves connecting with people. The characteristics of the 3 are warmth and friendliness, a good conversationalist, social and open. A good talker both from the standpoint of being a delight to listen to, but even more importantly, one who has the ability to listen to others. Accordingly, the life path 3 produces individuals who are always a welcome addition to any social situation and know how to make others feel at home. The approach to life tends to be exceedingly positive. Your disposition is almost surely sunny and openhearted. A happy and often inspired person, you are constantly seeking and needing the stimuli of similar people. There is a remote side to your 3 Life Path, as well. This comes as a surprise to the native and to those who think they are well acquainted. The 3 is actually a very sensitive soul. When hurt, you can easily retreat to a shell of morose silence for extended periods. Nonetheless, the 3 eventually copes with all of the many setbacks that occur in life and readily bounces back for more. It is usually easy for you to deal with problems because you can freely admit the existence of problems without letting them get you down for too long. Because of your own sensitivity to hurt, you have a caring disposition and seem to be very conscious of other people's feelings and emotions. In romance, the 3 is a very ardent and loyal lover. Affairs that don't go well can leave scares that seem to linger. Emotional experiences of all sorts tend to deeply touch the 3 and the drama may take some time to play out. Regrettably, the giving disposition of the 3 often attracts demanding partners. As with most of life's issues for the 3 Life Path, balance in relationships is illusive. Your big test with a 3 Life Path is controlling your highs and lows. You won't survive very well in any routine environment or when you are placed under dominating management. Slow thinking and overly contemplative people tend to frustrate you, and you don't function too well with this type whether you are working for, with, or under them. Your exuberant nature can take you far, especially if you are ever able to focus your energies and talents. For the few living on the negative side of this Life Path, a 3 may be so delighted with the joy of living that the life becomes frivolous and superficial. You may scatter your abilities and express little sense of purpose. The 3 can be an enigma, for no apparent reason you may become moody and tend to retreat. Escapist tendencies are not uncommon with the 3 life path, and you find it very hard to settle into one place or one position. Guard against being critical of others, impatient, intolerant, or overly optimistic.";
                case 4: return "The Life Path 4 suggests that you entered this plane with a natural genius for planning, fixing, building, and somehow, with practical application and cerebral excellence, making things work. You are one of the most trustworthy, practical, and down-to-earth of individuals; the cornerstone members of society. Indeed, as a Life Path 4, you are a builder of society. The cream of the crop in this Life Path can be a master builder in society. if you are among these highly talented people, you have an idealistic nature which is grounded in practical terms, allowing you to conceive grandiose, far-reaching schemes and carry them through to the end. If you desire and are willing to work for it, you can achieve enormous success, prestige, and fame. Obviously, everyone with a 4 Life Path does not become famous. All with this Life Path have the ability to take orders and to carry them out with dedication and perseverance and many 4s live and work happily in this context. But so often, the 4 Life Path is the entrepreneur and manager in the community. In either role, you always demand as much from yourself as you do from others, and sometimes a lot more. You have the kind of will power that is often mistaken for sheer stubbornness. You don't think of yourself as dogged, but your honest beliefs and that ever direct speech makes you come across as completely unremitting. Once a decision is made, it will be followed through to the conclusion, right, wrong, or indifferent. You are very set in your ways and determined to handle things the way you are so certain that they should be handled. Your tenacity of purpose and ability to get the job done borders on obsession. You are a wonderful manager with a great sense of how to get the job done. You are an excellent organizer and planner because of your innate ability to view things in a very common sense and practical way. This stems from a strong desire to be a perfectionist in your labor. Planning is necessary to avoid errors. It's very likely that a 4 Life Path person invented the to-do list, because it is the rare Life Path 4 who doesn't have one by her side at all times. Your life is programed in an orderly fashion permitting you to catalog and manage the flow of ideas and activities that fill your day. Indeed, you seem to function best when you are under the gun and facing a tough set of problems. Loyal and devoted, you make the best of your marriage, and you are always the good provider. Friends may be few in number, but you are very close to them and once friendships are made, they often last a lifetime. The number 4 is solidly associated with the element of earth from which it gains its strength and utter sense of reality. You are one of the most dependable people you know. If patience and determination can ever win, you are sure to achieve great success in life. Often, you are called on to take care of others; to finish what they have started. It may not seem fair and probably isn't, but it may be the key to your accomplishment and reputation. The negative side of the 4 can prove dogmatic to an excess, narrow-minded, and repressive. A lot of skin-deep people turn you off, and you lack the tact to keep your feelings from being totally clear to all around. Additionally, the negative 4 has a bad tendency to get caught up in the daily routine of affairs, missing the big picture and major opportunities that come along once in a while.";
                case 5: return "The Life Path 5 suggests that you entered this plane with a highly progressive mindset, with the attitude and skills to make the world a better place. The key word for your Life Path is freedom. In the pursuit of freedom, you are naturally versatile, adventurous, and advanced in your thinking. You are one of those people who is always striving to find answers to the many questions that life poses. The byword for the positive Life Path 5 is constant change and improvement. You want to be totally unrestrained, as this is the number most often associated with the productive use of freedom. You may be one of the most compassionate of people as the 5 is surely the most freedom-loving and compassionate Life Path. Your love of freedom extends to humanity at large, and concern for your fellow man, his freedom and his welfare, may be foremost in your mind. A great Life Path 5 American President, Abraham Lincoln, issued the Emancipation Proclamation, and ended slavery in America. As the ultimate progressive thinker type, your potential in government, the law, and other positions of authority is unlimited. You are a good communicator, and you know how to motivate people around you. This may be your strongest and most valuable trait. Because of this skill, and your amazing wit, you are a truly natural born salesman. This ability to sell and motivate extends to any sort of physical product all the way through to whatever ideas or concepts you may embrace. You abhor routine and boring work, and you are not very good at staying with everyday tasks that must be finished on time. On the average, the number 5 personality is rather happy-go-lucky; living for today, and not worrying too much about tomorrow. It is also important for you to find a job that provides thought-provoking tasks rather than routine and redundant responsibilities. You do best dealing with people, but the important thing is that you have the flexibility to express yourself at all times. You have an innate ability to think through complex matters and analyze them quickly, but then be off to something new. A love of adventure may dominate your life. This may take the form of mental or physical manifestation, but in either case, you thrill to the chance for exploration and blazing new trails. Surely you belong to a group considered the most worldly and traveled. Clearly you are not one to pass up a good venture. You have quite a lot of the risk-taker in your makeup. If you aren't putting your money at stake, you are surely open to a wide variety of risks in your everyday life. Taking the conservative approach is just not in your nature. In romance, you hate to be tied down and restricted. This doesn't necessarily mean that you are unfaithful or promiscuous, but it does mean that a good partner for you needs to understand your nature. A relationship based on jealousy and having tight reigns is not going to work at all for you. A partner who understands your need to be free and trusted will find you trustworthy, even if you aren't constantly available and totally dutiful. It is important for you to mix with people of a like mind, and to try to avoid those that are too serious and demanding. If you are living on the negative side of the Life Path 5, you are apt to be multitalented, but suffering from some lack of direction, and there is confusion surrounding your ambition. Restless, discontent, and impulsive, you may bounce from one job to the next without accomplishing much at all. A negative Life Path 5 can become very irresponsible in tasks and decisions concerning the home and business life. The total pursuit of sensation and adventure can result in your becoming self-indulgent and totally unaware of the feelings of those around you.";
                case 6: return "The Life Path 6 suggests that you entered this plane with tools to become the ultimate nurturer, and a beacon for truth, justice, righteousness, and domesticity. Your paternal, or maternal, as the case may be, instincts with a 6 Life Path exceed all others by a considerable margin. Whether in the home or in the work place, you are the predominant caretaker and family head. While the 6 may assume significant responsibilities in the community, the life revolves around the immediate home and family, for this is the most domestic of numbers. Conservative principles and convictions are deeply ingrained and define your character. You are idealistic and must feel useful to be happy. The main contribution you make is that of advice, service, and ever present support. You are a humanitarian of the first order. It is your role to serve others, and you start in the home environment. You are very human and realistic about life, and you feel that the most important thing in your life is the home, the family and the friends. This is the Life Path related to leadership by example and assumption of responsibility, thus, it is your obligation to pick up the burden and always be ready to help. If you are like the majority with Life Path 6, you are one who will willingly carry far more than your fair share of any load, and you are always there when needed. In doing so, you take ownership and often become an authority over the situation. In romance, the 6 is loyal and devoted. A a caretaker type, you are apt to attract partners who are somewhat weaker and more needy than yourself; someone you can care for and protect. The main ingredient that must prevail in the relationship is complete harmony. You don't function well in stressful relationships that become challenges for you to control. It is the same with friends, you are loyal and trustworthy. But there is a tendency for you to become dominating and controlling. It's likely you feel compelled to function with strength and compassion. You are a sympathetic and kind person, generous with personal and material resources. Wisdom, balance, and understanding are the cornerstones of your life, and these define your approach to life in general. Your extraordinary wisdom and the ability to understand the problems of others is apt to commence from an early age. This allows you to easily span the generation gap and assume an important role in life early on. The number 6 Life Path actually produces few negative examples, but there are some pitfalls peculiar to the path. You may have a tendency to become overwhelmed by responsibilities and a slave to others, especially members of you own family or close friends. It's easy for you to fall into a pattern of being too critical of others; you also have a tendency to become too hard on yoursel The misuse of this Life Path produce tendencies for you to engage in exaggeration, over-expansiveness, and self-righteousness. Modesty and humility may not flow easily. Imposing one's views in an interfering or meddling way must be an issue of concern. The natural burdens of this number are heavy, and on rare occasions, responsibility is abdicated by persons with this Life Path 6. This rejection of responsibility will make you feel very guilty and uneasy, and it will have very damaging effects upon your relationships with others.";
                case 7: return "The Life Path 7 suggests that you entered this plane with a gift for investigation, analysis, and keen observation. You are a thinker of the first order. You evaluate situations very quickly, and with amazing accuracy. As a result, you are thorough and complete in your work, the perfectionist who expects everyone else to meet a high standard of performance, too. A Life Path 7 person is a peaceful and affectionate soul. But you guard your connection to people carefully. It's easy for you to detect deception and recognize insincere people, and you avoid them. You aren't one to have a wide circle of friends, but once you accept someone as a friend, it's for life. It's as if you must get to know someone a lot better before you allow the wall surrounding you to be penetrated. Chances are you are a very charming and refined individual with great poise and a quick wit. Nonetheless, there is an exclusiveness about you. You probably aren't a very social person. Your reserve is often taken to be aloofness, but actually, it's not that at all. It is merely a cover up for your basic feeling of insecurity. There's no rush, It takes time for you to warm up to new friends. Clubs and organizations hold little interest for you; you are not a joiner. You actually like being alone and away from the hustle and bustle of modern life. In many ways, you would have fit in better in much earlier times when the pace of life was less hectic. You need a good deal of quiet time to be with your own inner thoughts and dreams. You dislike crowds, noise, distractions, and confusion. The overwhelming strength of the number 7 is reflected in the depth of thinking that is shown; you will garner knowledge from practically every source that you find. Intellectual, scientific, and studious, you don't accept a premise until you have dissected the subject and arrived at your own independent conclusion. This is a very spiritual number and it often denotes a sort of spiritual wisdom that becomes apparent at a fairly early age. A built in inner guide providing a strong sense of intuition may set you up as being a law unto yoursel Whatever spiritual position you take, whether traditional or bizarre, you will cling to it with fervor. Once you have decided an issue, it is almost impossible to get you to revisit the question. Adaptability is not your style, and change for you is a rarity. You rely heavily on your experiences and your intuition, rather than accepting advice from someone. Your hunches usually prove to be very accurate, and knowing this, you follow the directions they seem to guide. In the most negative use of the 7 energies, you can become very pessimistic, lackadaisical, quarrelsome, and secretive. A Life Path 7 individual who is not living life fully and gaining through experiences, is a hard person to live with because of a serious lack of consideration for others. There is such a negative attitude. Indeed, operating on the negative side of the 7 can produce a very selfish and spoiled individual and living with one can be a challenge. This may be why some 7s actually prefer living alone. If you have any of the negative traits they are very difficult to get rid of because you tend to feel that the world really does owe you a living or that in some way you are not being fairly treated. Fortunately, the negative 7 is not the typical 7, at least not without some mitigating positive traits. This number is one that seems to have some major shifts from highs to lows. Stability in feelings may be elusive for you.";
                case 8: return "The Life Path 8 suggests that you entered this plane armed to lead, direct, organize and govern. You are very ambitious and goal-oriented. You will want to use your ambitions, your organizational ability, and your efficient approach to carve a satisfying niche for yoursel If you are a positive 8 you are endowed with tremendous potential for conceiving far-reaching schemes and ideas, and also possessing the tenacity and independence to follow them through to completion. In short, you were born to be an executive. You know how to manage yourself and your environment. Your ability to judge the character and potential of the people around you is an asset used to your advantage. A large part of your success in life comes from how hard you work. This Life Path is the most prone to producing workaholics. But your ability to spot good people and engage them in your endeavors is a special trait not to be overlooked. There is an inspirational quality in your makeup which allows you to become a great leader. You are practical and steady in your pursuit of major objectives, and you have the courage of your convictions when it comes to taking the necessary chances to get ahead. With the Life Path of the number 8 you are focused on learning the satisfactions to be found in the material world. The Life Path 8 produces many powerful, confident and materially successful people. Most of your concerns involve money and learning of the power that comes with its proper manipulation. This Life Path is perhaps the one that is the most concerned with and desirous of status as an ultimate measure of success. You want to be recognized for your hard work and achievements. The attainment of honors and acceptance into the club of executive leadership is all important. For this, you may find yourself very well suited to compete in the business world or in the political arena. In relationships, you are frank, honest, and steadfast. You may be very much in love, but watch that you are not too busy and preoccupied to show it. Being the lavish provider is not always an adequate substitute for showing your devotion and affection in more personal ways. You have a great need for close personal relationships to mitigate and somehow soften your nature. You must find the time for love and keep it as an important project in your life. The negative 8 can be dictatorial and often suppresses the enthusiasm and efforts of fellow member of the environment. Often, the strength of their own personality excludes close feelings for other people with whom they come in contact. Material gains and rewards often become issues of utmost importance, even to the neglect of family, home and peace of mind. Dedication to success can become an obsession. Emotional feelings are often suppressed by the negative 8, resulting in isolation and loneliness. All Life Path 8 people must avoid discounting the opinions of others.";
                case 9: return "The Life Path 9 suggests that you entered this plane with an abundance of dramatic feelings coupled with a strong sense of compassion and generosity. The key to the nature of a Life Path number 9 person is found in their humanitarian attitude. Even the very average of those with life path 9 possess extremely compassionate tendencies. Usually this number produces an individual that is very trustworthy and honorable, and one unlikely to harbor any sort of prejudice. Obviously, this is a rather tall order, but you are, in fact, a person that feels very deeply for individuals less fortunate than yourself, and if you are in a position to help, you certainly will. The 9, being the highest of the single digit numbers, holds an elevated position in terms of responsibilities to mankind. Material gains are not overly important, although the quality of some life path 9 people is such that they are materially rewarded in very significant ways. In this, however, the 9 Life Path is not apt to get rich since they are very generous, sometimes to a fault, and usually have an easy come, easy go attitude about money. The rare 9 life path has a totally selfless attitude, giving up of material possessions for the common good. The 9 Life Path indicates you have a commanding presence. You have the ability to make friends very easily, as people are attracted to your magnetic, open personality. The term 'hail-fellow' may have been coined to describe a 9 Life Path, as you may indeed be one of those who is generally upbeat and heartily friendly and congenial. You meet people easily and are quickly befriended because of your openness and amiable demeanor. Your genial ways often put you in the lead in whatever field of endeavor you pursue. Relationships can be difficult for you because it is hard to strike a balance that will work effectively. If your partner is one sharing your giving attitudes, the relationship will be happy and lasting. On the other hand, if you choose a partner whose focus is on material issues, problems will arise quickly. You tend to be quite sensitive, as you see the world with much feeling. The number 9's very deep understanding of life is sometimes manifested in the artistic and literary fields. If drama and acting is not your forte, it will surely be an area of great interest and potential. Likewise, you may be able to express your deep emotional feelings through painting, writing, music, or other art forms. The purpose of life for those with a 9 life path is often of a philosophical nature. Judges, spiritual leaders, healers and educators frequently have much 9 energy. The number is less inclined to the competitive business environment and may find this a struggle. As do all the life path numbers, the 9 has its negative side. Because of the demanding nature of the truly positive 9, many tend to fail in this category. It is not uncommon for persons with the 9 life path to fight the realities and challenges of purpose imposed here because selflessness is not an easy trait. You may have difficulty believing that giving and a lack of personal ambition can be satisfying. It must be realized and accepted that little long-term satisfaction and happiness is to be gained by rejecting the natural humanitarian inclinations of this path.";
                default: return string.Empty;
            }
        }

        public static string EssenceParagraph(int n)
        {
            switch (n)
            {
                case 1: return "The effects of this Essence in a number 1 Personal Year are greatly amplified. It will be very hard for you to choose between the opportunities during this period. You are apt to run into some frustrating situations. You need to be prepared to make careful choices now with an eye on the future value of decisions as opposed to what feels good at the moment.";
                case 2: return "The Essence of the number 2 is a cycle when everything seems to be consolidating and this is decidedly a period of growth. But often the growth is not without reversals, and there is much emphasis on cooperation and patience. You may find yourself developing relationships, or trying very hard to develop a good relationship. You will likely find yourself working with and  hopefully helping others. Conversely, you can expect to get much help from others now. This is apt to be a period of slow development,  delays, roadblocks, and obstacles, and the period can be one of great frustration for you in certain ways.  There can be a lot of emotions associated with the 2 Essence, and you may become much more sensitive now.  Lowered energy and vitality may be experienced throughout the cycle. Confrontations are difficult now, but often necessary.  If this essence remains in effect for 3 years or more... The 2 Essence remaining in your lifepath for a lengthy period may  produce nervous tension due to prolonged high emotions and/or deep frustration due to the delays and problems encountered. With a 2 personal year...  When this Essence is in effect during a number 2 personal year, emotional conflicts may heighten the tension, upset the sensitivity, and even affect the health. Self-control and a disciplined approach can help maintain a harmonious balance. Plan to move forward slowly, despite periodic detours.";
                case 3: return "The Essence of the number 3 is a very special time when you feel and experience the joy of living to its utmost. This is a very enjoyable time in your life. You are apt to be making a lot of new friends and renewing old friendships. This is a time for love affairs and expanding the social circle; many activities and good times. You are likely to travel a good bit during this Essence. The other factor that is associated with the Essence of 3 is that of expression. This is a very good time for you to be interested in the development of creative work, particularly works that involve words...singing, acting, writing. This should be a busy time advancing your talents with classes or study, or for starting or expanding business ventures involving creative endeavors. Optimism is the operative word for this cycle. This is a very pleasant period, but you must beware of a tendency now to scatter your energies. when the period extends for 3 years or more... This long period may allow a significant creative development in a positive and happy time of your life. 3 Essence with 3 Personal year... Since you are enjoying this three Essence along with a 3 personal year, you may have a great deal of difficulty maintaining your sense of self-discipline. Having too much fun can be a long term mistake. Likewise, this is probably to be a very restless time for you as you may be on the go a great deal.";
                case 4: return "During this number 4 Essence the events and opportunities coming your way will emphasize a more serious tone. This is a time to buckle down and put the affairs of your life in order. Your attention is apt to be drawn to more practical interests such as dealing with financial matters and your work. The development of opportunities in your life now requires a practical and realistic view along with a lot of hard work, effort, determination and discipline. In many ways you are apt to feel a sense of restriction in your life for a while and you may face some setbacks as the pace of progress slows somewhat. This is a building time and the building is sometimes painfully slow... if this essence is in effect for 3 years or more... Since the 4 essence is with you for several years, this period is apt to feel like a never ending struggle. Yet significant gains or accomplishments may be the reward for your hard work and determination during this essence. with personal year 4... Since this Essence accompanies a personal year number 4, the feelings of being in a rut are not uncommon. The repressive conditions may be in your mind more than in the work at hand, but the feeling will be there just the same. Be objective about the obstacles you really face because it may be that they are not as formidable as you think.";
                case 5: return "With the Essence of the number 5 you will find that the events and opportunities coming your way will emphasize freedom and change. Your experiences during this cycle will be sudden, unusual, and unexpected, and you are apt to be dealing with constantly changing circumstances and activities. The ventures in your life now will stress progress, new ideas, and probably new friends. Travel is very likely. There should be a caution here to avoid tendencies to go off in every direction and scatter your forces. Choose your opportunities carefully and thoughtfully. Freedom is great, but be sure to use it in constructive ways that help others and yoursel period of 5 Essence for 3 or more years. A long period of 5 Essence suggests that it is apt to be a very free-wheeling period. Unless some self-discipline is exercised, most of the energy is likely to be scattered with little accomplishment. If this scattering occurs, there may be feelings of deep frustration. the 5 essence during a 5 personal year... This may be a period when you are too free-wheeling and unrestrained. Constant change is not always constant growth and development. Try to maintain a balanced and thoughtful approach to problems and opportunities. Control self-centered interests.";
                case 6: return "The 6 Essence focuses circumstances and opportunities on the home, the family, and largely on domestic matters. This time is associated with responsibility, but usually the job is close to home or involving those nearest to you, including your close friends. If you are single, this Essence is a very good time for marriage; if married, this is a good time for your marriage. It is a good time to surface any problems that may exist in the marriage and deal with them before they become more serious. This is also a time for children, and it may be a time to have a child. The 6 essence also may and often does involve you in service to your community in some way; assuming responsibility for those outside your immediate family. This is more common if you are older and the need for your services in the immediate family is not apparent. if 6 essence extends for three years or longer. The idea of intense responsibility is very much a part of your life during this period. Ideally, you will accept responsibilities and thrive in its execution. Resistance to duty now may impart a sense of suppression or isolation. On the other hand, if you meet challenges now, you are apt to become handsomely repaid with love and the devotion of those close to you. Responsibilities may never seem greater, but the rewards for accepting obligations and meeting the test may never be greater either. This is a year when feeling emotions and sharing them with someone close to you can help the family or community grow stronger and more cohesive. This may be a time when the size of your family grows larger.";
                case 7: return "During the essence of the number 7, many of the events in your life now will often involve study, a sense of isolation, and an inwardly focused attitude toward yoursel A time of looking for an understanding of fundamentals and pursuing new interests has arrived. You are likely to find yourself withdrawing for a time of reflection and perhaps even meditation, hopefully comfortable with a chance for repose. When the 7 essence is in effect for 3 years or more... Since the 7 essence is to be with you for a while, look forward to a time of internality and spiritual growth. You may grow away from others and become much more introspective. When the 7 essences is joined by a 7 personal year. This can be a period when you become very moody and withdrawn. You may have to force yourself to be social because this seems like an aspect of life that is not important now. While you may actually enjoy your solitude, guard against signs of depression.";
                case 8: return "The number 8 essence suggests that the trend of events will be pointed toward getting ahead in a material sense and basically taking care of business. This essence normally marks a period when the business and professional reputation is enhanced and ripens. You are apt to reap financial gain now, building or expanding current ventures. Common sense and good judgments will help you achieve goals and make some real progress. This is apt to be a period when you work very hard. for periods of 8 Essence exceeding 3 years... This long period 8 essence may be an indication that you are very focused on issues of the career, power, and status. You may have to be reminded to stop occasionally to smell the roses. 8 Essence with 8 Personal Year.  When the 8 essence is joined by an 8 personal year, the stress of you devotion to getting ahead can be great. While this is an important period for you relative to the career, your power and status, it is also a time that can take a toll on other aspects of your life.";
                case 9: return "With the Essence of the number 9 life will tend to have a very dramatic or emotional flair. Your feelings and reactions to events will be very acute. Often this Essence denotes the ending to a significant endeavor, and a marked change in interests of some kind. Usually, additional freedom is a byproduct of the concluding affair. If you are single, there is likely to be an intense or emotional romance. Frequently, this Essence shows involvement with humanitarian endeavors are a constant during the essence period. Endings now may lead to a more useful life.  For periods of 9 Essence exceeding 3 years... The fact that this is such a long period of 9 essence suggests that it is apt to be a very extended period of passionate feelings, a long drawn out love affair with a prolonged ending, or perhaps a sustained effort of some sort. when the 9 Essence is coupled with a 9 personal year.... This may be an emotionally draining year which completions coming only with great difficulty. Clear thinking will be difficult but it is a must.";
                default: return string.Empty;
            }
        }

        public static string ChallengeParagraph(int n)
        {
            switch (n)
            {
                case 0: return "The obstacles life during this period may not be many, or they may be coming from all directions. The challenge of the number 0 is called the challenge of choice. You are likely to have difficulty acting on your preferences. You are perfectly capable of analyzing a situation and realistically comparing possible solutions. The challenge of 0 may make bring this decision to requisite action very difficult for you. To overcome the challenge, it should be understood that you must have the faith in your own abilities to the extent that you can analyze, make a choice, then act with ease and comfort. This challenge is one that is normally found on in a highly evolved individual and an individual who can be expected to make your own decisions about life and know where the pitfalls lie. To meet the challenge of 0 you must have control of all of the numbers; the independence of 1, the diplomacy of 2, the optimism of 3, the application of 4, the understanding of 5, the adjustment of 6, the wisdom of the 7, the constructive power of 8, the universal service of 9. In other words, to meet the challenge of 0 in your life, you must be a very gifted person.";
                case 1: return "The challenge of the number 1 suggests you are likely to feel dominated by others with strong influence, probably parents or others with whom you compete. The challenge of the number 1 is avoidance of being dominated, but doing so in a fashion that does not impose upon or dominate others. With the challenge of the number 1 it's extremely important to control the ego, and avoid the negative aspect of individuality. False pride, pomposity, egotism are issues to be guarded against now. You are now in a period of learning about self-reliance and how to solve your own problems independently. Learn to rely on your wit and your intelligence, avoiding argumentation and resentfulness.";
                case 2: return "The challenge of the number 2 suggests you are likely to be extremely sensitive and more or less brimming with feeling. You find it hard to work with people because your are afraid of being criticized or, worse yet, ignored. You have a good deal of self-doubt and a definite lack of self confidence. There is a tendency to constantly worry about the opinion that others have of you. There is likewise a tendency to use this sensitivity in a negative way. Used more positively, your keen sensitivities can be a significant strength, allowing you to be acutely aware of so much of with others rarely perceive. But during this period it will be hard for you to assert yourself and make decisions. You will shy away from positions of authority and responsibility. This can be a time for accumulation of wisdom, as you show patience and pay close attention to detail. Try not to take things too personally. Friendships are a source of deep satisfaction to you during this time. Respect your ability to compromise and grow in a quiet way. Do not let details overwhelm you and keep you from seeing the big picture. Plan for slow growth rather than immediate gain.";
                case 3: return "The challenge of the number 3 suggests a tendency to scatter talents and try to do too many things at once during this period of your life. You may have a fine imagination and a gift for words, but you find it hard to express yourself effectively. Though you know you should cultivate friends and be sociable, you tend to be somewhat reclusive and defensive. You may have a talent for writing, acting, or speaking, but you are reluctant to involve yourself with these sorts of activities because you do not like to face the prospects of criticism. You are expressing yourself with a negative emphasis, hiding your creative talents behind a wall of shyness. You must strive to develop yourself in a social and in a creative sense. It's hard to just relax and have a good time.";
                case 4: return "The challenge of the number 4 suggests a difficulty with work. Either you simply don't like to work, don't like the work your are forced to do, or you have difficulty completing tasks and working efficiently. You may be careless and lack a sense of practicality. Often this challenge makes it hard to see the forest for the trees when it comes to work and obligations. It is important for you to learn patience, understanding and the practical, common sense way of dealing with mundane responsibilities. You may also need to learn the importance of working within the parameters of a time schedule.";
                case 5: return "The challenge of the number 5 suggests that your challenge is to overcome the desire and the demand for freedom at any price. This challenge number is very difficult to handle because, with it, you are apt to be extremely impulsive; you want to try everything at least once, and you are rather unstable in many ways. Change may be necessary for you, but it must be handled in an intelligent and controlled manner. Make certain that the desire for change is not associated with a desire to escape responsibility. In any event, this challenge requires that you learn as early as possible in life to control your impulses.";
                case 6: return "The challenge of the number 6 suggests that you may have difficulties because of your insistence on extremely high standards. You are apt to appear authoritarian, intolerant, and a little self-righteous. It is hard for others to live up to your standards of expectation. Many of your considerable talents for balancing situations are used with a negative emphasis. Avoid creating friction in relationships and strive for harmony. You must learn that your diplomatic approach will only be appreciated if others feel that their needs are met, their desires understood, their point of view respected. You must learn to allow others to set their own pace, make their own rules. This challenge requires learning unconditional love and acceptance.";
                case 7: return "The challenge of the number 7 suggests difficulties brought on by your discomfort with your own inner feelings; feelings of a reserved attitude and unexpressed emotions. You may feel unable to better your situation, or to change and improve circumstances. There is a tendency with this challenge to be a chronic critic and complainer, while offering little or nothing as a suggest to correct the faults that are found. The sense of discrimination is strong, but it is expressed in a very negative way. A sense of false pride tends to keep your real feelings buried beneath the surface. Avoid a tendency to approach people in a very reserved and aloof way, and develop faith in your own abilities rather than dwelling on your limitations. Marriage is apt to be delayed until this challenge is overcome, or if married, this can be a difficult time.";
                case 8: return "The challenge of the number 8 suggests an early life assumption that satisfaction can only be gained and safeguarded by adequate material accumulation. There's likely to be considerable effort exerted to attain money, status, and power, sometimes to the exclusion of almost all else. The number 8 challenge indicates that you are/were using your concern with material matters with negative emphasis. You must learn to use your ability to gain money, status and power with a sense of proportion and an awareness of the relation of material affairs to other matters, and deal with the material world in a comfortable manner.";
                default: return string.Empty;
            }
        }
    }
}
