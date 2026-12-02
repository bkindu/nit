using System;
using System.Collections.Generic;
using System.Globalization;
using NirmalaAstrology_Web.Models;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>Port of nMatchMaking.bas Milan_Calc narrative (tt lines after Display_1stPage).</summary>
    public static class MatchMakingNarrativeBuilder
    {
        private const int ILnl = 90;
        private const string GunPrefix = " Guna-Number in this compatibility result of this boy and this girl suggests";

        private static readonly string[] TaraNames =
        {
            "", "JANAM", "SAMPAT", "VIPAT", "KSHEM", "PRATYARI", "SADHAK", "VADH", "MAITAR", "ATIMAITAR"
        };

        private static readonly string[] PapaPltNames =
        {
            "", "", "Surya", "Chandrma", "Mangal", "Budh", "Guru", "Shukar", "Sani", "Rahu", "Ketu"
        };

        public static List<string> Build(MatchMakingResult result)
        {
            if (result == null) throw new ArgumentNullException("result");
            var lines = new List<string>();
            var male = result.Male;
            var female = result.Female;
            var horaM = male.Hora;
            var horaF = female.Hora;

            double Gun(int z) => result.Koots[z - 1].Normal;
            var totalN = result.TotalNormal;

            BuildGunaMatching(lines, result, horaM, horaF, Gun, totalN);
            BuildTotalGunas(lines, totalN);

            var manglikLines = new List<string>();
            ManglikGrammarAndCancellation(manglikLines, result, male, female, horaM, horaF, totalN);
            result.ManglikLines = manglikLines;
            // Keep full report narrative in order (legacy tt stream)
            lines.AddRange(manglikLines);
            if (manglikLines.Count > 0 && string.IsNullOrWhiteSpace(result.ManglikNote))
            {
                // Prefer prose lines (skip separators / centered title)
                var prose = manglikLines.FindAll(l =>
                    !string.IsNullOrWhiteSpace(l)
                    && l.IndexOf("MANGLIK MATCHING", StringComparison.OrdinalIgnoreCase) < 0
                    && !l.TrimStart().StartsWith("="));
                result.ManglikNote = string.Join(" ", prose.ToArray()).Trim();
            }

            lines.Add(Replicate("=", ILnl));
            lines.Add(Center("OTHER MATCHING TERMS"));

            VaragaVichar(lines, result, horaM, horaF);
            YunjaVichar(lines, result, horaM, horaF);
            HansakVichar(lines, result, horaM, horaF);
            RashiMatch(lines, result);
            DinVichar(lines, result);
            MahenderVichar(lines, result);
            IstriDeerghaVichar(lines, result);
            VedhaVichar(lines, horaM, horaF);
            VihagVichar(lines, result);
            IstriPurushVichar(lines, result);
            GotraVivahVichar(lines, result);
            RajjuVichar(lines, result);
            AayaVayayaVichar(lines, result);

            return lines;
        }

        private static void BuildGunaMatching(
            List<string> lines,
            MatchMakingResult result,
            HoraSangyaModel horaM,
            HoraSangyaModel horaF,
            Func<int, double> gun,
            double totalN)
        {
            lines.Add("GUNA MATCHING");

            var suffix = "Varna of boy & girl : " + horaM.Varna + "-" + horaF.Varna;
            lines.Add("(1)  VARNA shows ego (inferiority or superiority complex) development between  the  partners.");
            if (gun(1) == 1)
            {
                lines.Add(GunStr(gun(1)) + GunPrefix);
                lines.Add("excellent adjustment. The girl will treat the boy with respect and  the  boy  will treat");
                lines.Add("the girl with affection. " + suffix);
            }
            else if (gun(1) == 0)
            {
                lines.Add(GunStr(gun(1)) + GunPrefix);
                lines.Add("tendency of ego-clashes. " + suffix);
            }

            suffix = "Vashya of boy & girl : " + horaM.Vashya + "-" + horaF.Vashya;
            lines.Add("(2)  VASHYA shows  the  saturation of mutual attraction and affection between this couple.");
            lines.Add("(Prasna Marg, P416)");
            if (gun(2) == 2)
            {
                lines.Add(GunStr(gun(2)) + GunPrefix);
                lines.Add("excellent outcomes.  Boy is made for the girl and girl is made for this boy from heaven.");
                lines.Add(suffix);
            }
            else if (gun(2) == 1)
            {
                lines.Add(GunStr(gun(2)) + GunPrefix);
                lines.Add("very normal effects. Nothing exceeding in this sense. " + suffix);
            }
            else if (gun(2) == 0.5 || gun(2) == 0)
            {
                lines.Add(GunStr(gun(2)) + GunPrefix);
                lines.Add("less likely to have respect for the spouse's views, opinions, etc. This factor may cause");
                lines.Add("conflicts at many times. " + suffix);
            }

            suffix = "Tara of boy & girl : " + TaraNames[result.MaleTaraNumber] + "-" + TaraNames[result.FemaleTaraNumber];
            lines.Add("(3)  TARA shows the physical-mental health and well-being of the couple.");
            if (gun(3) == 3)
            {
                lines.Add(GunStr(gun(3)) + GunPrefix);
                lines.Add("both of you will live long enjoying good health." + suffix);
            }
            else if (gun(3) == 1.5)
            {
                lines.Add(GunStr(gun(3)) + GunPrefix);
                lines.Add("health of your partner may cause concern from time-to-time. " + suffix);
            }
            else if (gun(3) == 0)
            {
                lines.Add(GunStr(gun(3)) + GunPrefix);
                lines.Add("health of your partner may cause worry occasionally." + suffix);
            }

            suffix = "Yoni of boy & girl : " + horaM.Yoni + "-" + horaF.Yoni;
            lines.Add("(4)  YONI shows biological compatibility and gratification between the partners.");
            if (gun(4) == 4)
            {
                lines.Add(GunStr(gun(4)) + GunPrefix);
                lines.Add("outstanding compatibility and perfect satisfaction between this couple.");
                lines.Add(suffix);
            }
            else if (gun(4) == 3)
            {
                lines.Add(GunStr(gun(4)) + GunPrefix);
                lines.Add("comparatively good compatibility and satisfaction between this couple.");
                lines.Add(suffix);
            }
            else if (gun(4) == 2)
            {
                lines.Add(GunStr(gun(4)) + GunPrefix);
                lines.Add("fair degree of compatibility and satisfaction. " + suffix);
            }
            else if (gun(4) == 1)
            {
                lines.Add(GunStr(gun(4)) + GunPrefix);
                lines.Add("less amount of compatibility and possibility of occasional trifles." + suffix);
            }
            else if (gun(4) == 0)
            {
                lines.Add(GunStr(gun(4)) + GunPrefix);
                lines.Add("least amount of compatibility and there may be possibility of  frequent quarrels.");
                lines.Add(suffix);
            }

            suffix = "Rashi-Swami of boy & girl : " + horaM.RashiLord + "-" + horaF.RashiLord;
            lines.Add("(5)  RASHISH shows intellectual level and spiritual plane of existence of boy and girl.");
            if (gun(5) == 5)
            {
                lines.Add(GunStr(gun(5)) + GunPrefix);
                lines.Add("excellent rapport in respect of  outlook and objective, intellectual level and spiritual");
                lines.Add("plane. " + suffix);
            }
            else if (gun(5) == 4)
            {
                lines.Add(GunStr(gun(5)) + GunPrefix);
                lines.Add("good compatibility   in   respect   of   outlook  and  objective, intellectual level and spiritual plane. " + suffix);
            }
            else if (gun(5) == 3)
            {
                lines.Add(GunStr(gun(5)) + GunPrefix);
                lines.Add("normal rapport in respect of outlook & objective, intellectual level and spiritual plane " + suffix);
            }
            else if (gun(5) == 2)
            {
                lines.Add(GunStr(gun(5)) + GunPrefix);
                lines.Add("fair degree of compatibility in respect of outlook and objective, intellectual level and");
                lines.Add("spiritual plane (although with occasionally arising minor differences). " + suffix);
            }
            else if (gun(5) == 1)
            {
                lines.Add(GunStr(gun(5)) + GunPrefix);
                lines.Add("major differences in objective and outlook. Both of you are likely to lead conjugal life");
                lines.Add("in different intellectual & spiritual levels & will less likely be sensitive to the other");
                lines.Add("partner's feelings. " + suffix);
            }
            else if (gun(5) == 0)
            {
                lines.Add(GunStr(gun(5)) + GunPrefix);
                lines.Add("major differences in objective and outlook. Both of you are likely to lead conjugal life");
                lines.Add("in different intellectual and spiritual levels.  There are chances of frequent quarrels.");
                lines.Add(suffix);
            }

            suffix = "Gana of boy & girl : " + horaM.Gana + "-" + horaF.Gana;
            lines.Add("(6)  GAN shows the moody characteristics.");
            if (gun(6) == 6)
            {
                lines.Add(GunStr(gun(6)) + GunPrefix);
                lines.Add("excellent temperamental adaptation. " + suffix);
            }
            else if (gun(6) == 5)
            {
                lines.Add(GunStr(gun(6)) + GunPrefix);
                lines.Add("very good temperamental adaptation. " + suffix);
            }
            else if (gun(6) == 1)
            {
                lines.Add(GunStr(gun(6)) + GunPrefix);
                lines.Add("fair amount of temperamental adaptation. " + suffix);
            }
            else if (gun(6) == 0)
            {
                lines.Add(GunStr(gun(6)) + GunPrefix);
                lines.Add("possibility of frequent temperamental clashes. " + suffix);
            }

            suffix = "sBhakoot of boy & girl (for both) is : " + result.BhakootName;
            lines.Add("(7)  sBhakoot shows growth of the family (both of you and progeny), family-welfare, etc.");
            lines.Add("(If there is SAD-ASTAK dosha, death-enemity-separation is feared. In DVIRDVADAS DOSHA");
            lines.Add("poverty, in NAV-PANCHAM DOSHA childlessness is indicated. Granth:Prasna-Marg,P414)");
            if (gun(7) == 7)
            {
                lines.Add(GunStr(gun(7)) + GunPrefix);
                lines.Add("excellent in respect of prospect of offsprings and the general well-being of the family.");
                lines.Add("One of the offsprings may become a source of fame, pride and joy to the family.");
                lines.Add(suffix);
            }
            else if (gun(7) == 0)
            {
                lines.Add(GunStr(gun(7)) + GunPrefix);
                lines.Add("growth of family might be hampered or delayed which may be mutually-consented  or result-");
                lines.Add("ing from circumstantial inconveniences. " + suffix);
            }

            suffix = "Nadi of boy & girl is : " + horaM.Nadi + "-" + horaF.Nadi;
            lines.Add("(8)  NADI denotes the well-being of physical health and internal metabolic constitution.");
            if (gun(8) == 8)
            {
                lines.Add(GunStr(gun(8)) + GunPrefix);
                lines.Add("since Nadi Koota  accord  exists between the two KUNDLIes, both of  you will enjoy good");
                lines.Add("health and sound physique. " + suffix);
            }
            else if (gun(8) == 0)
            {
                lines.Add(GunStr(gun(8)) + GunPrefix);
                lines.Add("the lack of accord of this Koota is viewed with reservation, the couple's lives could be");
                lines.Add("effected by health problems. " + suffix);
            }
        }

        private static void BuildTotalGunas(List<string> lines, double totalN)
        {
            if (totalN > 15.5 && totalN < 18)
            {
                lines.Add("In this case, " + GunStr(totalN) + " gunas are  matching, hence this match is MARGINAL.");
            }
            else if (totalN <= 15.5)
            {
                lines.Add("In this case, only " + GunStr(totalN) + " gunas are matching,hence this match is not suitable");
            }
            else if (totalN >= 18)
            {
                lines.Add("In this case, " + GunStr(totalN) + " gunas are  matching, hence this match is suitable.");
            }
            else if (totalN > 30)
            {
                lines.Add("In this case, " + GunStr(totalN) + " gunas are  matching, hence this  match is  excellent and");
                lines.Add("has the power to cancel MANGLIK DOSH etc.");
            }
        }

        private static void ManglikGrammarAndCancellation(
            List<string> lines,
            MatchMakingResult result,
            MatchPersonProfile male,
            MatchPersonProfile female,
            HoraSangyaModel horaM,
            HoraSangyaModel horaF,
            double totalN)
        {
            // Prefer VB6 house arrays; fall back to IsManglik / MarsHouse if arrays missing (session safety).
            var lgnM = LagnManglikFlag(male) ? "Y" : "N";
            var lgnF = LagnManglikFlag(female) ? "Y" : "N";
            var manglikBhang = false;

            lines.Add(Replicate("=", ILnl));
            lines.Add(Center("MANGLIK MATCHING"));

            if (lgnM == "Y" && lgnF == "Y")
            {
                lines.Add("     Both the candidates (male as well as the female) are MANGLIK, hence  astrologically");
                lines.Add("matching is OK Manglikwise.");
                goto EndManglik;
            }
            if (lgnM == "N" && lgnF == "N")
            {
                lines.Add("     Both the candidates (the male as well as the female)  are  NON-MANGLIK.  Therefore,");
                lines.Add("this match is quite suitable MANGLIKwise.");
                goto EndManglik;
            }

            if (lgnM == "Y" && lgnF == "N")
            {
                var sNativeMf = "The boy";
                var sChn = ChandraManglikFlag(male) ? "Y" : "N";
                lines.Add("BOY's KUNDLI BEING DISCUSSED");
                manglikBhang = ManglikBhangVichar(lines, sNativeMf, sChn, male, horaM, horaF, result, totalN) || manglikBhang;
            }

            if (lgnM == "N" && lgnF == "Y")
            {
                var sNativeMf = "The girl";
                // LEGACY: uses boy moon-house array for girl's chandra manglik check
                var sChn = ChandraManglikFlag(male) ? "Y" : "N";
                lines.Add("GIRL's KUNDLI BEING DISCUSSED");
                manglikBhang = ManglikBhangVichar(lines, sNativeMf, sChn, female, horaM, horaF, result, totalN) || manglikBhang;
            }

        EndManglik:
            result.ManglikBhangYes = manglikBhang;
            if (lgnM == "Y" && lgnF == "Y")
            {
                result.ManglikMaitri = "Suitable";
            }
            else if (lgnM == "N" && lgnF == "N")
            {
                result.ManglikMaitri = "Suitable";
            }
            else if (manglikBhang)
            {
                result.ManglikMaitri = "Neutral (by cancellation of Dosha)";
            }
            else
            {
                result.ManglikMaitri = "Unsuitable";
            }
        }

        private static bool ManglikBhangVichar(
            List<string> lines,
            string sNativeMf,
            string sChnManglik,
            MatchPersonProfile subject,
            HoraSangyaModel horaM,
            HoraSangyaModel horaF,
            MatchMakingResult result,
            double totalN)
        {
            var spouse = sNativeMf == "The boy" ? " the girl " : " the boy ";
            var iChk = 0;
            var rashi = subject.PlanetRashi;
            var house = subject.PlanetHouse;
            var ua = subject.UA;
            var vm = subject.VM;

            if (sChnManglik == "Y")
            {
                lines.Add("     Though the " + sNativeMf + " is MANGLIK from lagan  KUNDLI  whereas  " + spouse + " is MANGLIK from");
                lines.Add("Chander KUNDLI, so this match is suitable as per SALOK :-");
                lines.Add("     UKATSTHANESU  CHANDRACH   GANYET   PAPKHECHRAN");
                lines.Add("     PAPADHIKAYE VARE SRESTHAM VIVAHAM PRAVDED BUDH (Brihad Jyotish Sar,P58)");
                iChk++;
            }

            if ((result.RashiMaitri == "YES" || result.NavamsaMaitri == "YES") && horaM.Gana == horaF.Gana)
            {
                lines.Add("     Though " + sNativeMf + "  is MANGLIK and " + spouse + " is not manglik from lagan  KUNDLI,yet because");
                lines.Add("there is RASHISH-MAITRI & GANA-MAITRI this match is suitable as per below  noted SALOK:-");
                lines.Add("     RASHI MAITARAM YADAYATI GANAIKAYAM VA YADA BHAVET");
                lines.Add("     ATHVA   GUN   BAHULAYE   BHAUM  DOSHO  NA VIDYATE - Muhurta Deepak");
                iChk++;
            }

            if (totalN >= 30)
            {
                lines.Add("     Though " + sNativeMf + "  is MANGLIK and " + spouse + " is not manglik from lagan KUNDLI, yet because");
                lines.Add("there is excellent matching of GUNAS this match is suitable as per below noted SALOK:-");
                lines.Add("     RASHI MAITAR YADAYATI GANAIKAYAM VA YADA BHAVET");
                lines.Add("     ATHVA   GUN   BAHULAYE  BHAUM DOSH NA VIDYATE");
                iChk++;
            }

            var txt = "";
            for (var z = 2; z <= 10; z++)
            {
                if (z == 2 || z == 8 || z == 9 || z == 10)
                {
                    if (IsManglikHouse(house[z]))
                    {
                        txt = txt + " " + PapaPltNames[z];
                    }
                }
            }

            if (txt != "")
            {
                lines.Add("     Though  " + sNativeMf + "  is  MANGLIK  and  " + spouse + " is not manglik yet because PAPA GRAHAS " + txt +
                    " is/are placed  either in 1st or 4th or 7th or 8th or 12th houses, this match is suitable as per SALOKAS:-");
                lines.Add("1.BHAUM TULYO YADA BHAUMO PAPO VA  TADRISHO  BHAVET");
                lines.Add("  VAR-VADHVORMITHASTATRA  BHAUM  DOSHO  NA  VIDYATE(Brihad Jyotish Sar,P58)");
                lines.Add("2.SANI BHAUMO ATHVA KASCHIT PAPO VA TADRISHO BHAVET");
                lines.Add("  TESHVEV   BHAVNESHVEV     BHAUMDOSH    VINASHKRIT - Phalit Sangrah, Anyeapi");
                lines.Add("3.BHAUMEN SADRISHO BHAUMAH PAPO VA TADRISHO BHAVET, VIVAHA SHUBHADAH PROKATSCHIRAYU PUTRAPAUTRADAH");
                lines.Add("4.YAMITRE CH SADA SAURI LAGNE VA HIBUKE TATHA, ASHTAME DVADSHO CHAIV BHAUMDOSHO NA VIDYATE");
                iChk++;
            }

            if (house[4] == 1 && rashi[1] == 1)
            {
                lines.Add("     Though, roughly, " + sNativeMf + "'s kundali is MANGLIK from lagan KUNDALI yet, due to");
                lines.Add("Mangal is occupying 1st house and is placed in Mesh Rasi, therefore,  Manglik  yoga  has");
                lines.Add("been cancelled as per Saloka :-");
                lines.Add("     AJE  LAGNE  VYAYE CHAPE PATALE VRISCHIKE SATHITE");
                lines.Add("     VRISHE JAYA GHATE RANDHRE, BHAUMDOSHO NA VIDYATE");
                iChk++;
            }

            if (house[4] == 4 && rashi[4] == 8)
            {
                lines.Add("     Though, roughly, " + sNativeMf + "'s KUNDLI is MANGLIK from lagan KUNDLI yet, due to");
                lines.Add("Mangal is occupying 4th house and is placed in VRISCHIKA Rasi,therefore,Manglik yoga has");
                lines.Add("been cancelled as per Saloka :-");
                lines.Add("     AJE  LAGNE  VYAYE CHAPE PATALE VRISCHIKE SATHITE");
                lines.Add("     VRISHE JAYA GHATE RANDHRE, BHAUMDOSHO NA VIDYATE");
                iChk++;
            }

            if (house[4] == 7 && rashi[4] == 2)
            {
                lines.Add("     Though, roughly, " + sNativeMf + "'s KUNDLI is MANGLIK from lagan KUNDLI yet, due  to");
                lines.Add("Mangal is occupying 7th house and is placed in  VRISH  Rasi, therefore, Manglik yoga has");
                lines.Add("been cancelled as per Saloka :-");
                lines.Add("     AJE  LAGNE  VYAYE CHAPE PATALE VRISCHIKE SATHITE");
                lines.Add("     VRISHE JAYA GHATE RANDHRE, BHAUMDOSHO NA VIDYATE");
                iChk++;
            }

            if (house[4] == 7 && rashi[4] == 10)
            {
                lines.Add("     Though, roughly," + sNativeMf + "'s KUNDLI is MANGLIK from lagan KUNDLI  yet, due  to");
                lines.Add("Mangal is occupying 7th house and is placed in MAKAR Rasi, therefore,  Manglik  yoga  has");
                lines.Add("been cancelled as per Saloka :-");
                lines.Add("     AJE  LAGNE  VYAYE   CHAPE   PATALE  VRISCHIKE KUJE");
                lines.Add("     DYOONE MRIGE KARKI CHA ASTAU BHAUM DOSH NA VIDYATE - Muhu.Parijat");
                iChk++;
            }

            if (house[4] == 8 && rashi[4] == 11)
            {
                lines.Add("     Though, roughly, " + sNativeMf + "'s KUNDLI is MANGLIK from lagan KUNDLI yet,  due  to");
                lines.Add("Mangal is occupying 8th house and is placed in KUMBH  Rasi, therefore, Manglik  yoga has");
                lines.Add("been cancelled as per Saloka :-");
                lines.Add("     AJE  LAGNE  VYAYE CHAPE PATALE VRISCHIKE SATHITE");
                lines.Add("     VRISHE JAYA GHATE RANDHRE, BHAUMDOSHO NA VIDYATE");
                iChk++;
            }

            if (house[4] == 8 && rashi[4] == 4)
            {
                lines.Add("     Though, roughly, " + sNativeMf + "'s KUNDLI is MANGLIK from  lagan  KUNDLI yet, due to");
                lines.Add("Mangal is occupying 8th house and is placed in NEECH Rasi, therefore, Manglik  yoga  has");
                lines.Add("been cancelled as per Saloka :-");
                lines.Add("     AJE  LAGNE  VYAYE  CHAPE  PATALE VRISCHIKE KUJE");
                lines.Add("     DYOONE MRIGE KARKICHASTAU BHAUM DOSH NA VIDYATE");
                iChk++;
            }

            if (house[4] == 12 && rashi[4] == 9)
            {
                lines.Add("     Though, roughly, " + sNativeMf + "'s KUNDLI is MANGLIK from lagan  KUNDLI yet, due  to");
                lines.Add("been Mangal is occupying 12th house and is placed in DHANU Rasi, therefore, Manglik yoga");
                lines.Add("has been cancelled as per Saloka :-");
                lines.Add("     AJE  LAGNE  VYAYE CHAPE PATALE VRISCHIKE SATHITE");
                lines.Add("     VRISHE JAYA GHATE RANDHRE, BHAUMDOSHO NA VIDYATE");
                iChk++;
            }

            if (house[4] == 8 && (rashi[4] == 3 || rashi[4] == 6))
            {
                lines.Add("     Though, roughly, " + sNativeMf + "'s KUNDLI is MANGLIK from lagan  KUNDLI yet, due to");
                lines.Add("Mangal is occupying 8th house and is placed in SATRU Rasi, therefore, Manglik  yoga  has");
                lines.Add("been cancelled as per Saloka :-");
                lines.Add("     SABLE  GURAO BHRIGAO VA LAGNE LDYOONE APIVA ATHVA");
                lines.Add("     VAKRINI NEECHARIGRIHE VAARKSTHEPI VA NA KUJ DOSHE");
                iChk++;
            }

            var iX = IFnr(house[4] - house[6], 12) + 1;
            if (iX == 5 || iX == 7 || iX == 9)
            {
                lines.Add("     Though, roughly, " + sNativeMf + "'s KUNDLI is Manglik from Lagan  KUNDLI yet as Mangal");
                lines.Add("is aspected by Guru (with full aspect), Manglik yoga has been cancelled as per Saloka :-");
                lines.Add("     NA MANGALI CHANDER BHRIGU DVITEEYE,NA MANGALI PASYATI YASYA JEEVAH");
                lines.Add("     NA  MANGALI KENDERGATE  CHA  RAHUH, NA MANGALI  MANGAL  RAHU  YOGE - Muhurta Deepak");
                iChk++;
            }

            if (house[4] == house[9])
            {
                lines.Add("     Though, roughly, " + sNativeMf + "'s KUNDLI  is  Manglik from Lagan  KUNDLI  yet");
                lines.Add("because  Mangal is conjoined with Rahu, Manglik Yoga has been cancelled as per Saloka :-");
                lines.Add("     NA MANGALI CHANDER BHRIGU DVITEEYE,NA MANGALI PASYATI YASYA JEEVAH");
                lines.Add("     NA  MANGALI KENDERGATE  CHA  RAHUH, NA MANGALI  MANGAL  RAHU  YOGE - Muhurta Deepak");
                iChk++;
            }

            if (house[3] == 2 && house[7] == 2)
            {
                lines.Add("     Though, roughly, " + sNativeMf + "'s KUNDLI is Manglik from Lagan KUNDLI yet because there is");
                lines.Add("conjunction of Chander and Shukar in 2nd house therefore, Manglik  Yoga  has  been cancelled as");
                lines.Add("per Saloka :-");
                lines.Add("     NA MANGALI CHANDER BHRIGU DVITEEYE,NA MANGALI PASYATI YASYA JEEVAH");
                lines.Add("     NA  MANGALI KENDERGATE  CHA  RAHUH, NA MANGALI  MANGAL  RAHU  YOGE - Muhurta Deepak");
                iChk++;
            }

            if (rashi[6] == 10 || rashi[6] == 2 || rashi[6] == 7 || rashi[6] == 3 || rashi[6] == 6)
            {
                // Do nothing if Jup in Enemy sign.
            }
            else if (house[6] == 1 || house[6] == 7)
            {
                lines.Add("     Though, roughly, " + sNativeMf + "'s KUNDLI is Manglik from Lagan KUNDLI yet because)");
                lines.Add("strong Guru (not placed in Neech/enemical Rasi) is occupying 1st/7th  house, Mangalik yoga");
                lines.Add("has been cancelled as per Saloka :-");
                lines.Add("     SABLE  GURAO BHRIGAO VA LAGNE DYOONE ATHVA BHAUME");
                lines.Add("     VAKRE NEECH ARI GRIHE VA  ASTE  API NA KUJ DOSHAH - Muhurta Deepak");
                iChk++;
            }

            if (house[7] == 6 || house[7] == 4 || house[7] == 5)
            {
                // Do nothing if Shukar in Shatru Rashi.
            }
            else if (house[7] == 1 || house[7] == 7)
            {
                lines.Add("     Though, roughly, " + sNativeMf + "'s KUNDLI is Manglik from Lagan KUNDLI yet");
                lines.Add("because  strong  Shukar (not placed in Neech/enemical Rasi) is occupying 1st/7th house,");
                lines.Add(" Mangalik yoga has been cancelled as per Saloka :-");
                lines.Add("     SABLE  GURAO BHRIGAO VA LAGNE LDYOONE APIVA ATHVA");
                lines.Add("     VAKRINI NEECHARIGRIHE VAARKSTHEPI VA NA KUJ DOSHE");
                iChk++;
            }

            if ((house[2] == 3 || house[2] == 6 || house[2] == 11) &&
                (house[8] == 3 || house[8] == 6 || house[8] == 11) &&
                (house[9] == 3 || house[9] == 6 || house[9] == 11))
            {
                if ((house[3] == 1 || house[3] == 4 || house[3] == 7 || house[3] == 10 || house[3] == 5 || house[3] == 9) &&
                    (house[5] == 1 || house[5] == 4 || house[5] == 7 || house[5] == 10 || house[5] == 5 || house[5] == 9) &&
                    (house[6] == 1 || house[6] == 4 || house[6] == 7 || house[6] == 10 || house[6] == 5 || house[6] == 9) &&
                    (house[7] == 1 || house[7] == 4 || house[7] == 7 || house[7] == 10 || house[7] == 5 || house[7] == 9))
                {
                    lines.Add("     Though, roughly, " + sNativeMf + "'s KUNDLI is Manglik from Lagan KUNDLI yet because");
                    lines.Add("Shubh Grahas are occupying KENDER/TRIKONAS where PAPIS  are  occupying 3rd/6th/11th house of");
                    lines.Add("the KUNDLI, so, Manglik Yoga yoga has been cancelled as per Saloka :- ");
                    lines.Add("     KENDER KONE SHUBHADAYE CHA TRISADAYE APYASADGRAHA");
                    lines.Add("     TATHA   BHAUMASYA  DOSHO  NA MADANE  MADAPASTATHA");
                    iChk++;
                }
            }

            if (vm[4] == 1)
            {
                lines.Add("     Though, roughly, " + sNativeMf + "'s KUNDLI is Manglik from Lagan KUNDLI yet because");
                lines.Add("Mangal is VAKRI, Manglik Yoga has been cancelled as per Saloka :-");
                lines.Add("     SABLE  GURAO BHRIGAO VA LAGNE LDYOONE APIVA ATHVA");
                lines.Add("     VAKRINI NEECHARIGRIHE VAARKSTHEPI VA NA KUJ DOSHE");
                iChk++;
            }

            if (ua[4] == 1)
            {
                lines.Add("     Though, roughly, " + sNativeMf + "'s KUNDLI is Manglik from Lagan KUNDLI yet because");
                lines.Add("Mangal is ASTHA, Manglik Yoga has been cancelled as per Saloka:-");
                lines.Add("     SABLE  GURAO BHRIGAO VA LAGNE LDYOONE APIVA ATHVA");
                lines.Add("     VAKRINI NEECHARIGRIHE VAARKSTHEPI VA NA KUJ DOSHE");
                iChk++;
            }

            if (iChk == 0)
            {
                lines.Add("     " + sNativeMf + "  is Manglik but " + spouse + " is not Manglik. However, remedies as suggested from Granthas can be followed.");
            }

            return iChk > 0;
        }

        private static void VaragaVichar(List<string> lines, MatchMakingResult result, HoraSangyaModel horaM, HoraSangyaModel horaF)
        {
            lines.Add("(1)  VARGA MATCH");
            const string txt = "1GARUDA 2MARJAR 3SIMHA 4SWAN 5SARPA 6MUSAK 7MRIG 8MENDHA";
            var iVrgMatri = result.MatrixIX - result.MatrixIY;
            if (iVrgMatri < 1) iVrgMatri = iVrgMatri + 8;

            if (iVrgMatri == 3)
            {
                lines.Add("     VARGA of both the candidates is friendly  towards  each  other  hence,  matching is");
                lines.Add("suitable VARGAwise. Varga of male is " + horaM.VargaName + " & of female is " + horaF.VargaName);
            }
            else if (iVrgMatri == 4 && result.RashiMaitri == "YES")
            {
                lines.Add("     VARGA of both of candidates is though enemical  towards  each  other yet due to the");
                lines.Add("fact that there is RASHIS MAITRI in this case,VARGA DOSH stand cancelled and is suitable");
                lines.Add("VARGAWISE. Varga of male is " + horaM.VargaName + " & of female is " + horaF.VargaName);
            }
            else if (iVrgMatri == 4 && result.RashiMaitri == "NO")
            {
                lines.Add("     VARGA of both the candidates is enemical towards each other hence,  VARGA matching");
                lines.Add("is lacking in this compatibility. Varga of male is " + horaM.VargaName + " & of female is " + horaF.VargaName);
            }
            else if (iVrgMatri != 3 || iVrgMatri != 4)
            {
                lines.Add("     VARGA of both the candidates is neutral towards each other hence,normal matching is");
                lines.Add("suitable VARGAWISE. Varga of male is " + horaM.VargaName + " & of female is " + horaF.VargaName);
            }

            lines.Add("(Muhurta Chintamani, Page-354)");
        }

        private static void YunjaVichar(List<string> lines, MatchMakingResult result, HoraSangyaModel horaM, HoraSangyaModel horaF)
        {
            lines.Add("(2)  YUNJA MATCH");
            if (horaM.Yunja == "POORVA" && horaF.Yunja == "POORVA")
            {
                lines.Add("     YUNJA of both the  candidates is 'PURVA'. Hence female's love towards male is noted");
                lines.Add("to be much. ");
            }
            else if (horaM.Yunja == "MADHYA" && horaF.Yunja == "MADHYA")
            {
                lines.Add("     YUNJA of both the candidates is 'MADHYA'.Hence much love between the two candidates");
                lines.Add("is indicated");
            }
            else if (horaM.Yunja == "ANTYA" && horaF.Yunja == "ANTYA")
            {
                lines.Add("     YUNJA of both the candidates is 'ANTYA'. Hence much love towards female by the male");
                lines.Add("is expressed.");
            }
            else if (horaM.Yunja == "ANTYA" && horaF.Yunja == "POORVA")
            {
                lines.Add("     YUNJA of male is 'ANTYA' and 'POORVA' of female. Hence male will be liked/loved by female");
                lines.Add("(Muhurta Ganpati,Vivah Parakaran, Salok 14-15, Page 138)");
                return;
            }
            else if (horaM.Yunja != horaF.Yunja && (result.NavamsaMaitri == "YES" || result.RashiMaitri == "YES"))
            {
                lines.Add("     YUNJA of boy and  girl is  though  not matching yet there is RASHISH MAITRI in this");
                lines.Add("compatibility.  So, YUNJA DOSH has been cancelled.");
            }
            else if (horaM.Yunja != horaF.Yunja)
            {
                lines.Add("     YUNJA of both the candidates is  not  matching.  Hence,  average love  between  them is");
                lines.Add("indicated.");
            }

            lines.Add("(Muhurta Chintamani, Page-353)");
        }

        private static void HansakVichar(List<string> lines, MatchMakingResult result, HoraSangyaModel horaM, HoraSangyaModel horaF)
        {
            lines.Add("(3)  HANSAK MATCH");
            if ((horaM.Hansak == "AGANI" && horaF.Hansak == "AGANI") ||
                (horaM.Hansak == "VAYU" && horaF.Hansak == "VAYU") ||
                (horaM.Hansak == "PRITHAVI" && horaF.Hansak == "PRITHAVI") ||
                (horaM.Hansak == "JALA" && horaF.Hansak == "JALA"))
            {
                lines.Add("     HANSAK  of  male  and  female  are  the  same,  friendly relation between them");
                lines.Add("is indicated. Element of male is " + horaM.Hansak + " & of female is " + horaF.Hansak);
            }
            else if ((horaM.Hansak == "VAYU" && horaF.Hansak == "JALA") ||
                     (horaM.Hansak == "AGANI" && horaF.Hansak == "PRITHAVI") ||
                     (horaM.Hansak == "JALA" && horaF.Hansak == "VAYU") ||
                     (horaM.Hansak == "PRITHAVI" && horaF.Hansak == "JALA"))
            {
                lines.Add("     HANSAK of male and female are mutually friends, friendly relation  between them");
                lines.Add("is indicated. Element of male is " + horaM.Hansak + " & of female is " + horaF.Hansak);
            }
            else if ((horaM.Hansak == "VAYU" && horaF.Hansak == "AGANI") ||
                     (horaM.Hansak == "AGANI" && horaF.Hansak == "VAYU") ||
                     (horaM.Hansak == "JALA" && horaF.Hansak == "PRITHAVI") ||
                     (horaM.Hansak == "PRITHAVI" && horaF.Hansak == "AGANI"))
            {
                lines.Add("     HANSAK of  male and female are mutually great griends, great friendship between");
                lines.Add("them is indicated. Element of male is " + horaM.Hansak + " & of female is " + horaF.Hansak);
            }
            else if (((horaM.Hansak == "PRITHAVI" && horaF.Hansak == "VAYU") ||
                      (horaM.Hansak == "AGANI" && horaF.Hansak == "JALA") ||
                      (horaM.Hansak == "JALA" && horaF.Hansak == "AGANI") ||
                      (horaM.Hansak == "VAYU" && horaF.Hansak == "PRITHAVI")) &&
                     (result.NavamsaMaitri == "YES" || result.RashiMaitri == "YES"))
            {
                lines.Add("     Though HANSAKs of male and female are mutually enemies,yet because there is RASHISH");
                lines.Add("MAITRI, matching is normal Elementwise. Boy is " + horaM.Hansak + " & of girl is " + horaF.Hansak);
            }
            else
            {
                lines.Add("     HANSAK of male and female are mutually enemies and there is  no  RASHISH MAITRI");
                lines.Add("(for its cancellation), match is not so suitable");
                lines.Add("Elementwise. Element of male is " + horaM.Hansak + " & of female is " + horaF.Hansak);
            }
        }

        private static void RashiMatch(List<string> lines, MatchMakingResult result)
        {
            var saloka = "     JANAMRIKSTO DVITRIVEDVAANANGRASHIJO VARJYA\r" +
                         "     GRAHYOVRAH BHINNA NAKSATARA CHA AIK RASHIJ (Prasna Marg, C21, S3)";
            var iDiff = IFnr(result.Male.MoonRashi - result.Female.MoonRashi, 12) + 1;
            if (iDiff == 2)
            {
                lines.Add("     As boy's Rashi falls 2nd from the girl, loss of money is indicated.");
                lines.Add(saloka);
            }
            else if (iDiff == 3)
            {
                lines.Add("     As boy's Rashi falls 3rd from the girl, grief is indicated.");
                lines.Add(saloka);
            }
            else if (iDiff == 4)
            {
                lines.Add("     As boy's Rashi falls 4th from the girl, mutual opposition is indicated.");
                lines.Add(saloka);
            }
            else if (iDiff == 5)
            {
                lines.Add("     As boy's Rashi falls 5th from the girl, loss of son is indicated.");
                lines.Add(saloka);
            }
            else if (iDiff == 6)
            {
                lines.Add("     As boy's Rashi falls 6th from the girl, addiction, diseases, misfortune (VIPATTI)");
                lines.Add("is indicated.");
                lines.Add(saloka);
            }
            else if (iDiff == 1)
            {
                lines.Add("     As Rashis are boy & girl are the same but Nakshatras are different from each other,");
                lines.Add("match is suitable, this way.");
                lines.Add(saloka);
            }
            else
            {
                lines.Add("     As boy's Rashi falls 7th to 12th from the girl, this match is suitable, this way.");
                lines.Add(saloka);
            }
        }

        private static void DinVichar(List<string> lines, MatchMakingResult result)
        {
            lines.Add("(5)  DIN KOOT : Luck and better health of bride and bridegroom for long Number of years.");
            lines.Add(" More important this Match is for Brahmins. (Prasna Marg, C21, KS Krishnamurti, Page-16)");
            var iKanyaSeVar = result.Female.Hora.NakshatraNumber - result.Male.Hora.NakshatraNumber + 1;
            if (iKanyaSeVar < 1) iKanyaSeVar = iKanyaSeVar + 27;
            if (iKanyaSeVar == 5 || iKanyaSeVar == 10 || iKanyaSeVar == 20)
            {
                lines.Add("     There is positive influence caused by the Nakshatra Number of the girl being " + iKanyaSeVar);
                lines.Add("from that of the boy.");
            }
            else
            {
                lines.Add("     There is negative influence caused by the Nakshatra Number of the girl being " + iKanyaSeVar);
                lines.Add("from that of the boy.");
            }
        }

        private static void MahenderVichar(List<string> lines, MatchMakingResult result)
        {
            var saloka = "     MAHENDEROABADHYADRIDIKTARAH    KANYA    JANAMRIKACH   BHAH\r" +
                         "     ISTRI JANAMTO ATI DOOR-RASTHAM PUNJANAMRIKSHAM SHUBHAVAHAM(Prasna Marg,C23,S3,P418)";
            lines.Add(saloka);
            lines.Add("(6)  'MAHENDRA-UPENDRA' KOOT : If this matching is suitable among the couple,it indicates");
            lines.Add("that they will have children/grand-children.  Attachment & general well-being is assured.");
            var iDiff = IFnr(result.Male.Hora.NakshatraNumber - result.Female.Hora.NakshatraNumber, 27) + 1;
            if (iDiff == 4)
            {
                lines.Add("     As boy's Nakshatra falls 4th from the girl's, this  yoga  called 'MAHENDER' is");
                lines.Add(" auspicious for wealth and grains.");
                lines.Add(saloka);
            }
            else if (iDiff == 7)
            {
                lines.Add("     As boy's Nakshatra falls 7th from girl's nakshatra, this  yoga  called 'UPENDER' is");
                lines.Add(" auspicious for children.");
                lines.Add(saloka);
            }
            else if (iDiff == 10)
            {
                lines.Add("     As boy's Nakshatra falls 10th from girl's  nakshatra,  this  match  is  auspicious.");
                lines.Add(saloka);
            }
            else if ((iDiff < 4 || iDiff > 24) && (iDiff != 4 || iDiff != 7 || iDiff != 10))
            {
                lines.Add("     As boy's Nakshatra falls very near to the girl nakshatra, mutual opposition is indicated.");
                lines.Add(saloka);
            }
            else
            {
                lines.Add("     As boy's Nakshatra does not fall very near to the girl nakshatra, mutual attraction");
                lines.Add("is indicated.");
                lines.Add(saloka);
            }
        }

        private static void IstriDeerghaVichar(List<string> lines, MatchMakingResult result)
        {
            lines.Add("(7)  ISTRI-DEERGHA KOOT : When this koot is suitable, couple can enjoy all the fruits of");
            lines.Add("life in this world.  Thus, general welfare is assured.");
            var iVarSeKanya = result.Female.Hora.NakshatraNumber - result.Male.Hora.NakshatraNumber + 1;
            if (iVarSeKanya < 1) iVarSeKanya = iVarSeKanya + 27;
            if (iVarSeKanya > 15)
            {
                lines.Add("     As boy's Nakshatra is beyond the 15th Nakshatra from that of the girl, welfare will");
                lines.Add("be in the marriage.");
            }
            else
            {
                lines.Add("     The Nakshatra of the boy is not beyond the 15th Nakshatra from that of the girl,");
                lines.Add("causing incompatibility in this regard.  Less welfare will be in the marriage.");
            }
        }

        private static void VedhaVichar(List<string> lines, HoraSangyaModel horaM, HoraSangyaModel horaF)
        {
            lines.Add("(8)  VEDH-KOOT : If there is no Vedha, there will be no evil effects in married life.They");
            lines.Add("will not feel sorry for having had such match. (KS Krishnamurti, P18)");
            var m = horaM.NakshatraName ?? "";
            var f = horaF.NakshatraName ?? "";
            if (VedhaPair(m, f) || VedhaPair(f, m))
            {
                lines.Add("     The Nakshatras of the couple are not repellent.  There is compatibility in this");
                lines.Add("regard conferring upon the couple with many children. ");
            }
            else
            {
                lines.Add("     The Nakshatras of the couple are repellent.  There is less compatibility in this");
                lines.Add("regard. It may affect the progeny.");
            }
        }

        private static bool VedhaPair(string a, string b)
        {
            return (a == "ASHWINI" && b == "JYESTHA") ||
                   (a == "BHARANI" && b == "PUSHYA") ||
                   (a == "KRITIKA" && b == "VISAKHA") ||
                   (a == "ROHINI" && b == "SWATI") ||
                   (a == "ANURADHA" && b == "SHARAWAN") ||
                   (a == "PUNARVASU" && b == "U.SHADA") ||
                   (a == "PUSHYA" && b == "P.SHADA") ||
                   (a == "ASHLESHA" && b == "MOOLA") ||
                   (a == "MAGHA" && b == "REVATI") ||
                   (a == "MRIGSHIRA" && b == "CHITRA");
        }

        private static void VihagVichar(List<string> lines, MatchMakingResult result)
        {
            var saloka = "     BHARANDAKAH   PANGALKAAKTAMARCHOOD   SHIKHANDITI   KHAGAH  KRAMEN\r" +
                         "     VAANANGTARKESVISHU SANKHYA BHANAM SHRESHATHAM TAYOREK VIHANGAMTVAM(Prasna Marg,C23,39,P422)";
            lines.Add("(9)  'VIHAGA' CONSIDERATION");
            var nakM = result.Male.Hora.NakshatraNumber;
            var nakF = result.Female.Hora.NakshatraNumber;
            if (nakM <= 5 && nakF <= 5)
            {
                lines.Add("     As Nakshatras of boy and girl are represented by bird 'BHARANDAK', so this match is");
                lines.Add("auspicious.");
            }
            else if (nakM >= 6 && nakM <= 11 && nakF >= 6 && nakF <= 11)
            {
                lines.Add("     As Nakshatras of boy and girl are represented by bird 'PINGAL', so this match is");
                lines.Add("auspicious.");
                lines.Add(saloka);
            }
            else if (nakM >= 12 && nakM <= 17 && nakF >= 12 && nakF <= 17)
            {
                lines.Add("     As Nakshatras of boy and girl are represented by bird 'KAAK', so this match is");
                lines.Add("auspicious.");
                lines.Add(saloka);
            }
            else if (nakM >= 18 && nakM <= 22 && nakF >= 18 && nakF <= 22)
            {
                lines.Add("     As Nakshatras of boy and girl are represented by bird 'TAMARCHOOD', so this match is");
                lines.Add("auspicious.");
                lines.Add(saloka);
            }
            else if (nakM >= 23 && nakM <= 27 && nakF >= 22 && nakF <= 27)
            {
                lines.Add("     As Nakshatras of boy and girl are represented by bird 'SHIKHANDI', so this match is");
                lines.Add("auspicious.");
                lines.Add(saloka);
            }
            else
            {
                lines.Add("     As VIHAGs of boy and girl are not the same, hence normal compatibility is indicated ");
                lines.Add(saloka);
            }
        }

        private static void IstriPurushVichar(List<string> lines, MatchMakingResult result)
        {
            lines.Add("(10) GENDER MATCH OF NAKSHATRA");
            var x = result.Male.Hora.NakshatraNumber;
            var y = result.Female.Hora.NakshatraNumber;
            var nakMGender = NakGender(x);
            var nakFGender = NakGender(y);

            if (nakMGender == "MALE" && nakFGender == "MALE")
            {
                lines.Add("     sGender of Nakshatras relating to both (boy and girl) are same 'MALE'. Hence, good");
                lines.Add("matching is indicated.");
            }
            else if (nakMGender == "MALE" && nakFGender == "FEMALE")
            {
                lines.Add("     sGender of boy's Nakshatra is 'MALE' and that of girl's is 'FEMALE'. Therefore, good");
                lines.Add("matching is indicated.");
            }
            else if (nakMGender == "MALE" && nakFGender == "ENUCH")
            {
                lines.Add("     sGender of boy's Nakshatra is 'MALE' and that of girl's is 'ENUCH'.  Hence, moderate");
                lines.Add("matching is indicated.");
            }
            else if (nakMGender == "FEMALE" && nakFGender == "FEMALE")
            {
                lines.Add("     sGender of Nakshatras relating to both (boy and girl) are same 'FEMALE'. Hence, good");
                lines.Add("matching is indicated.");
            }
            else if (nakMGender == "FEMALE" && nakFGender == "ENUCH")
            {
                lines.Add("     sGender of boy's Nakshatra is 'MALE' and that of girl's is 'ENUCH'.  Hence, moderate");
                lines.Add("matching is indicated.");
            }
            else if (nakMGender == "ENUCH" && nakFGender == "ENUCH")
            {
                lines.Add("     sGender of Nakshatras relating to both (boy and girl)  are  same  'ENUCH'. Therefore");
                lines.Add("neutral matching is indicated.");
            }
        }

        private static string NakGender(int x)
        {
            if (x == 1 || x == 3 || x == 4 || x == 7 || x == 8 || x == 13 || x == 17 || x == 25 || x == 26 || x == 27)
                return "MALE";
            if (x == 5 || x == 19 || x == 24) return "ENUCH";
            return "FEMALE";
        }

        private static void GotraVivahVichar(List<string> lines, MatchMakingResult result)
        {
            lines.Add("(11) GOTRA MATCH OF NAKSHATRA");
            var iX = result.MatrixIX;
            var iY = result.MatrixIY;
            var moonM = result.Male.MoonLongitude;
            var moonF = result.Female.MoonLongitude;

            if (moonM >= 276.6666)
            {
                if (moonM <= 280.8888) iX = 22;
                else iX = result.Male.Hora.NakshatraNumber + 1;
            }

            if (moonF >= 276.6666)
            {
                if (moonF <= 280.8888) iY = 22;
                else iY = result.Female.Hora.NakshatraNumber + 1;
            }

            var gotraM = GotraFromIndex(iX);
            var gotraF = GotraFromIndex(iY);
            if (gotraM == gotraF)
            {
                lines.Add("     As GOTRA of boy's and girl's Nakshatras are same, i.e. " + gotraF + " so this match is inauspicious.");
                lines.Add("It threatens danger to either and it brings misfortune to both.");
            }
            else
            {
                lines.Add("     As GOTRA of boy's and girl's Nakshatras are different, i.e. " + gotraM + " and " + gotraF + " respectively,");
                lines.Add("so this match is auspicious. It will bring better fortune to both.");
            }
        }

        private static string GotraFromIndex(int i)
        {
            if (i >= 1 && i <= 4) return "MARICHI";
            if (i >= 5 && i <= 8) return "VASHISTA";
            if (i >= 9 && i <= 12) return "ANGIRA";
            if (i >= 13 && i <= 16) return "ATTARI";
            if (i >= 17 && i <= 20) return "PULASTYA";
            if (i >= 21 && i <= 24) return "PULASHA";
            if (i >= 25 && i <= 28) return "KRITHU";
            return "";
        }

        private static void RajjuVichar(List<string> lines, MatchMakingResult result)
        {
            var saloka = "     DASRAT TRIKAM TRAIKAM KALPYAM TRAYANGULISU KRAMAT KRAMAT\r" +
                         "     EKANGULIGATE      VARJYE        DAMPTYORJANAM      TARKE (Prasna Marg,C23,57,P427)";
            lines.Add("(12) 'RAJJU' KOOT : This Koot gives courage to the girl that her husband  will  outlive");
            lines.Add("her after leading the wedded life for long Number of years.");
            var nakM = result.Male.Hora.NakshatraNumber;
            var nakF = result.Female.Hora.NakshatraNumber;
            if (nakM <= 3 && nakF <= 3)
            {
                lines.Add("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.");
            }
            else if (nakM >= 4 && nakM <= 6 && nakF >= 4 && nakF <= 6)
            {
                lines.Add("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.");
                lines.Add(saloka);
            }
            else if (nakM >= 7 && nakM <= 9 && nakF >= 7 && nakF <= 9)
            {
                lines.Add("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.");
                lines.Add(saloka);
            }
            else if (nakM >= 10 && nakM <= 12 && nakF >= 10 && nakF <= 12)
            {
                lines.Add("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.");
                lines.Add(saloka);
            }
            else if (nakM >= 13 && nakM <= 15 && nakF >= 13 && nakF <= 15)
            {
                lines.Add("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.");
                lines.Add(saloka);
            }
            else if (nakM >= 16 && nakM <= 18 && nakF >= 16 && nakF <= 18)
            {
                lines.Add("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.");
                lines.Add(saloka);
            }
            else if (nakM >= 19 && nakM <= 21 && nakF >= 19 && nakF <= 21)
            {
                lines.Add("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.");
                lines.Add(saloka);
            }
            else if (nakM >= 22 && nakM <= 24 && nakF >= 21 && nakF <= 24)
            {
                lines.Add("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.");
                lines.Add(saloka);
            }
            else if (nakM >= 25 && nakM <= 27 && nakF >= 25 && nakF <= 27)
            {
                lines.Add("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.");
                lines.Add(saloka);
            }
            else
            {
                lines.Add("     As RAJJUs of boy and girl are different, so  auspicious compatibility is indicated.");
                lines.Add(saloka);
            }
        }

        private static void AayaVayayaVichar(List<string> lines, MatchMakingResult result)
        {
            var iX = result.Male.Hora.NakshatraNumber - result.Female.Hora.NakshatraNumber + 1;
            if (iX < 1) iX = iX + 27;
            iX = (iX * 3) % 7;
            var iY = result.Female.Hora.NakshatraNumber - result.Male.Hora.NakshatraNumber + 1;
            if (iY < 1) iY = iY + 27;
            iY = (iY * 3) % 7;

            lines.Add("INCOME-EXPENDITURE CONSIDERATION : Prashna Marg, C21, S63, P428)");
            if (iX == 7 && iY == 7)
            {
                lines.Add("INCOME-EXPENDITURE CONSIDERATION : Prashna Marg, C21, S63, P428)");
                lines.Add("      Income and expenditure as calculated through Nakshatras of boy-girl is equal and");
                lines.Add("to the maximum of 7 points.  Financially, this bride will prove very lucky.");
            }
            else if (iX > iY)
            {
                lines.Add("      Income will be more than expenditure as calculated through Nakshatras of boy-girl");
                lines.Add("Marrying this bride will confer upon the boy with property of varied types.");
            }
            else if (iX < iY)
            {
                lines.Add("      Expenses will be more than income as calculated through Nakshatras of boy and girl");
            }
            else if (iX == iY)
            {
                lines.Add("      Expenses will be equal to income as calculated through Nakshatras of boy and girl");
            }
        }

        private static bool IsLagnManglik(int marsHouse)
        {
            return marsHouse == 1 || marsHouse == 4 || marsHouse == 7 || marsHouse == 8 || marsHouse == 12;
        }

        private static bool LagnManglikFlag(MatchPersonProfile person)
        {
            if (person == null) return false;
            if (person.PlanetHouse != null && person.PlanetHouse.Length > 4)
                return IsLagnManglik(person.PlanetHouse[4]);
            return person.IsManglik || IsLagnManglik(person.MarsHouse);
        }

        private static bool ChandraManglikFlag(MatchPersonProfile person)
        {
            if (person == null) return false;
            if (person.PlanetHouseFromMoon != null && person.PlanetHouseFromMoon.Length > 4)
                return IsLagnManglik(person.PlanetHouseFromMoon[4]);
            return person.IsChandraManglik || IsLagnManglik(person.MarsHouseFromMoon);
        }

        private static bool IsManglikHouse(int h)
        {
            return h == 1 || h == 4 || h == 7 || h == 8 || h == 12;
        }

        private static int IFnr(int a, int n)
        {
            var r = a % n;
            if (r < 0) r += n;
            return r;
        }

        private static string Replicate(string s, int count)
        {
            if (count <= 0) return "";
            var arr = new char[count];
            for (var i = 0; i < count; i++) arr[i] = s[0];
            return new string(arr);
        }

        private static string Center(string txt)
        {
            var len = 45 - txt.Length / 2;
            if (len < 0) len = 0;
            return new string(' ', len) + txt;
        }

        private static string GunStr(double d)
        {
            if (Math.Abs(d - Math.Round(d)) < 0.0001)
                return ((int)Math.Round(d)).ToString(CultureInfo.InvariantCulture);
            return d.ToString(CultureInfo.InvariantCulture);
        }
    }
}
