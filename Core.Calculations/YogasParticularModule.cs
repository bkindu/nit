using System;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.VbCompat;
using GrammarState = Core.Calculations.YogasGrammarModule.GrammarState;

namespace Core.Calculations
{
    /// <summary>
    /// Port of oYogasWithGrammar.vb (Part 2): Yogas_Particular, Manglik_Yoga,
    /// Salokas_for_Manglik_Bhang, Rashi_Gand_Astha_Vakri_Weak_etc.
    /// </summary>
    public static class YogasParticularModule
    {
        public static void Yogas_Particular(AstroContext ctx, GrammarState st)
        {
            int P, X, Y, Z, C, D, H;
            PrintTopMargin6Rows(ctx);
            PrintTxtCentered50(ctx, "MAJOR SPECIFIC YOGAS FOUND IN THE HOROSCOPE");
            tt(ctx, "");

            // RAJJU, MUSAL, NAL
            st.iA = 0; st.iB = 0; C = 0;
            for (Z = 2; Z <= 8; Z++)
            {
                if (st.R[Z] == 1 || st.R[Z] == 4 || st.R[Z] == 7 || st.R[Z] == 10) st.iA += 1;
                if (st.R[Z] == 2 || st.R[Z] == 5 || st.R[Z] == 8 || st.R[Z] == 11) st.iB += 1;
                if (st.R[Z] == 3 || st.R[Z] == 6 || st.R[Z] == 9 || st.R[Z] == 12) C += 1;
            }
            if (st.iA == 7)
            {
                tt(ctx, Space(ctx.iLM) + "RAJJU YOG (7 Grahas in Char Rashies)");
                tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in CHAR RASIS,hence RAJJU yog is");
                tt(ctx, Space(ctx.iLM) + "forming.");
                tt(ctx, "");
                ctx.sYog_Forms[201] = "Y";
            }
            else if (st.iB == 7)
            {
                tt(ctx, Space(ctx.iLM) + "MUSAL YOG (7 Grahas in Achar Rashies)");
                tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in SATHIR RASIS, so,MUSAL yog is");
                tt(ctx, Space(ctx.iLM) + "forming.");
                tt(ctx, "");
                ctx.sYog_Forms[202] = "Y";
            }
            else if (C == 7)
            {
                tt(ctx, Space(ctx.iLM) + "NAL YOG (7 Grahas in Dwiswabhav Rashies)");
                tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in DWISWABHAV RASIS, hence NAL YOG");
                tt(ctx, Space(ctx.iLM) + "is forming.");
                tt(ctx, "");
                ctx.sYog_Forms[203] = "Y";
            }

            // CHATUSCHAKRA
            st.iA = 0;
            for (Z = 2; Z <= 8; Z++) if (st.R[Z] == 5 || st.R[Z] == 6 || st.R[Z] == 8 || st.R[Z] == 11 || st.R[Z] == 12) st.iA += 1;
            if (st.iA == 7)
            {
                tt(ctx, Space(ctx.iLM) + "CHATUSCHAKRA YOG (7 Grahas in specific Rashies");
                tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in 5,6,8,11 & 12 rasis,hence");
                tt(ctx, Space(ctx.iLM) + "CHATUSCHAKRA yog is forming.");
                tt(ctx, "");
                ctx.sYog_Forms[204] = "Y";
            }

            // SINHANSAN
            st.iA = 0;
            for (Z = 2; Z <= 8; Z++) if (st.R[Z] == 2 || st.R[Z] == 5 || st.R[Z] == 6 || st.R[Z] == 8 || st.R[Z] == 9 || st.R[Z] == 11 || st.R[Z] == 12) st.iA += 1;
            if (st.iA == 7)
            {
                tt(ctx, Space(ctx.iLM) + "SINHANSAN YOG (7 Grahas in specific Rashies)");
                tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in 2,5,6,8,9,11 & 12 RASIS,hence");
                tt(ctx, Space(ctx.iLM) + "SINHANSAN yog is forming.");
                tt(ctx, "");
                ctx.sYog_Forms[205] = "Y";
            }

            // KANAK DAND
            st.iA = 0;
            for (Z = 2; Z <= 8; Z++) if (st.R[Z] == 1 || st.R[Z] == 2 || st.R[Z] == 7 || st.R[Z] == 12) st.iA += 1;
            if (st.iA == 7)
            {
                tt(ctx, Space(ctx.iLM) + "KANAK DAND YOG (7 Grahas in specific Rashies)");
                tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in 1, 2, 7 and 12 RASIS, hence");
                tt(ctx, Space(ctx.iLM) + "KANAK DAND yog is forming.");
                tt(ctx, "");
                ctx.sYog_Forms[206] = "Y";
            }

            st.iA = 0;
            for (Z = 2; Z <= 8; Z++) if (st.R[Z] == 2 || st.R[Z] == 3 || st.R[Z] == 8 || st.R[Z] == 9) st.iA += 1;
            if (st.iA == 7)
            {
                tt(ctx, Space(ctx.iLM) + "DAMRUK YOG (7 Grahas in specific Rashies)");
                tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in 2,3,8 & 9 RASIS ,hence");
                tt(ctx, Space(ctx.iLM) + "DAMRUK yog is forming.");
                tt(ctx, "");
                ctx.sYog_Forms[207] = "Y";
            }

            st.iA = 0;
            for (Z = 2; Z <= 8; Z++) if (st.R[Z] == 5 || st.R[Z] == 6 || st.R[Z] == 11 || st.R[Z] == 12) st.iA += 1;
            if (st.iA == 7)
            {
                tt(ctx, Space(ctx.iLM) + "DAMRUK YOG (7 Grahas in specific Rashies)");
                tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in 5, 6, 11 and 12 RASIS, hence");
                tt(ctx, Space(ctx.iLM) + "DAMRUK yog is forming.");
                tt(ctx, "");
                ctx.sYog_Forms[208] = "Y";
            }

            // DOLA
            st.iA = 0;
            for (Z = 2; Z <= 8; Z++) if (st.R[Z] == 1 || st.R[Z] == 2 || st.R[Z] == 12) st.iA += 1;
            if (st.iA == 7)
            {
                tt(ctx, Space(ctx.iLM) + "DOLA (CHHATAR-PRAD, DHAWAJOTTAM) YOG, 7 Grahas in specific Rashies)");
                tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in 1, 2 and 12 RASIS, hence");
                tt(ctx, Space(ctx.iLM) + "DOLA (OR CHHATAR-PRAD OR DHAWAJOTTAM yog is forming.");
                tt(ctx, "");
                ctx.sYog_Forms[209] = "Y";
            }

            // RAJ 2,9,12
            st.iA = 0;
            for (Z = 2; Z <= 8; Z++) if (st.R[Z] == 2 || st.R[Z] == 9 || st.R[Z] == 12) st.iA += 1;
            if (st.iA == 7)
            {
                tt(ctx, Space(ctx.iLM) + "RAJ YOG (7 Grah in 2,9,12 Rashies)");
                tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in 2,9 & 12 RASIS, hence");
                tt(ctx, Space(ctx.iLM) + "RAJYOG is forming.");
                tt(ctx, "");
                ctx.sYog_Forms[210] = "Y";
            }

            // RAJ 2,3,5,6,9,12
            st.iA = 0;
            for (Z = 2; Z <= 8; Z++) if (st.R[Z] == 2 || st.R[Z] == 3 || st.R[Z] == 5 || st.R[Z] == 6 || st.R[Z] == 9 || st.R[Z] == 12) st.iA += 1;
            if (st.iA == 7)
            {
                tt(ctx, Space(ctx.iLM) + "RAJ YOG  (7 Grahas in specific Rashies)");
                tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in 2,3,5,6,9 & 12 RASIS, hence");
                tt(ctx, Space(ctx.iLM) + "RAJYOG is forming.");
                tt(ctx, "");
                ctx.sYog_Forms[211] = "Y";
            }

            // HANS 1,7,8,9,10,11
            st.iA = 0;
            for (Z = 2; Z <= 8; Z++) if (st.R[Z] == 1 || st.R[Z] == 7 || st.R[Z] == 8 || st.R[Z] == 9 || st.R[Z] == 10 || st.R[Z] == 11) st.iA += 1;
            if (st.iA == 7)
            {
                tt(ctx, Space(ctx.iLM) + "HANS YOG (7 Grahas in 1,7,8,9,10 & 11 RASIS");
                tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in 1,7,8,9,10 & 11 RASIS, hence");
                tt(ctx, Space(ctx.iLM) + "HANS YOG is forming.");
                tt(ctx, "");
                ctx.sYog_Forms[212] = "Y";
            }

            // RAJHANS
            st.iA = 0;
            for (Z = 2; Z <= 10; Z++) if (st.R[Z] == 1 || st.R[Z] == 3 || st.R[Z] == 5 || st.R[Z] == 7 || st.R[Z] == 9 || st.R[Z] == 11) st.iA += 1;
            if (st.iA == 9)
            {
                tt(ctx, Space(ctx.iLM) + "RAJHANS YOG (Maan Sagar,  7 Grahas in specific Rashies)");
                tt(ctx, Space(ctx.iLM) + "     All the 9 planets are placed in 1,3,5,7,9 & 11 RASIS, hence");
                tt(ctx, Space(ctx.iLM) + "RAJHANS YOG is forming.");
                tt(ctx, "");
                ctx.sYog_Forms[213] = "Y";
            }

            // SANKHYA
            if (st.HO == 7) { tt(ctx, Space(ctx.iLM) + "VEENA YOG (or VALLAKI YOG, UNDER NABHAS-SANKHYA"); tt(ctx, Space(ctx.iLM) + "     All seven planets are placed in any seven rashis."); tt(ctx, ""); ctx.sYog_Forms[214] = "Y"; }
            if (st.HO == 6) { tt(ctx, Space(ctx.iLM) + "DAMINI YOG (or DAAM YOG, UNDER NABHAS-SANKHYA)"); tt(ctx, Space(ctx.iLM) + "     All the seven planets are posited in any six rashis."); tt(ctx, ""); ctx.sYog_Forms[215] = "Y"; }
            if (st.HO == 5) { tt(ctx, Space(ctx.iLM) + "PAASH YOG (UNDER NABHAS-SANKHYA)"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are posited in 5 rashis."); tt(ctx, ""); ctx.sYog_Forms[216] = "Y"; }
            if (st.HO == 4) { tt(ctx, Space(ctx.iLM) + "KEDAR YOG (UNDER NABHAS-SANKHYA)"); tt(ctx, Space(ctx.iLM) + "     All the seven planets are posited in the four rashis."); tt(ctx, ""); ctx.sYog_Forms[217] = "Y"; }
            if (st.HO == 3) { tt(ctx, Space(ctx.iLM) + "SHOOL YOG (UNDER NABHAS-SANKHYA)"); tt(ctx, Space(ctx.iLM) + "     All the seven planets are posited in three rashis."); tt(ctx, ""); ctx.sYog_Forms[218] = "Y"; }
            if (st.HO == 2) { tt(ctx, Space(ctx.iLM) + "YUG YOG (UNDER NABHAS-SANKHYA)"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are posited in two rashis."); tt(ctx, ""); ctx.sYog_Forms[219] = "Y"; }
            if (st.HO == 1) { tt(ctx, Space(ctx.iLM) + "GOL YOG (UNDER NABHAS-SANKHYA)"); tt(ctx, Space(ctx.iLM) + "     All the seven planets are posited in any one rashi."); tt(ctx, ""); ctx.sYog_Forms[220] = "Y"; }

            // KAILASH
            if ((st.R[3] == 9 || st.R[3] == 12) && st.GrTkGrSeGhr[2, 3] == 7 && (ctx.iHsOfPlt[4] == 1 || ctx.iHsOfPlt[4] == 5 || ctx.iHsOfPlt[4] == 10) && (ctx.iHsOfPlt[8] == 1 || ctx.iHsOfPlt[8] == 5 || ctx.iHsOfPlt[8] == 10))
            {
                tt(ctx, Space(ctx.iLM) + "KAILASH YOG");
                tt(ctx, Space(ctx.iLM) + "      KAILASH yog is formed as Som is in Dhan/Meen, Ravi is in 7th house");
                tt(ctx, Space(ctx.iLM) + "to Som whereas Mangal & Sani are placed either in 1st or 5th or 10th house");
                tt(ctx, "");
                ctx.sYog_Forms[221] = "Y";
            }

            // KAAL NIDHI
            if ((ctx.iHsOfPlt[6] == 2 || ctx.iHsOfPlt[6] == 5) && ((ctx.iHsOfPlt[6] == ctx.iHsOfPlt[5] && ctx.iHsOfPlt[6] == ctx.iHsOfPlt[7]) || (st.DG[6, 5] == 1 && st.DG[6, 7] == 1)) && (st.LG == 10 || st.LG == 11 || st.LG == 2) && st.GB[ctx.HL[1]] == 1)
            {
                tt(ctx, Space(ctx.iLM) + "KAAL-NIDHI YOG");
                tt(ctx, Space(ctx.iLM) + "    KAAL-NIDHI YOG is formed as Guru while placed in 2nd/5th house,is");
                tt(ctx, Space(ctx.iLM) + "aspected by/placed in the rasi of Budh/Shukar. Rashi of Budh or Shukar");
                tt(ctx, Space(ctx.iLM) + "be in 5th house. Lagnesh must be strong");
                tt(ctx, "");
                ctx.sYog_Forms[222] = "Y";
            }

            // PUNAR-HANS
            ctx.iX = 0;
            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) if (st.R[st.iPlt] == 1 || st.R[st.iPlt] == 7 || st.R[st.iPlt] == 8 || st.R[st.iPlt] == 9 || st.R[st.iPlt] == 11) ctx.iX += 1;
            if (ctx.iX == 7)
            {
                tt(ctx, Space(ctx.iLM) + "PUNAR-HANS YOG (Maan Sagari)");
                tt(ctx, Space(ctx.iLM) + "     All the seven planets occupying Mesh, Tula, Vrischik, Dhanu and Kumbha Rashies.");
                tt(ctx, "");
                ctx.sYog_Forms[223] = "Y";
            }

            // CHAAP
            if (st.R[4] == 1 && st.R[7] == 11 && (st.R[6] == 9 || st.R[6] == 12))
            {
                tt(ctx, Space(ctx.iLM) + "CHAAP YOG (Maan Sagari)");
                tt(ctx, Space(ctx.iLM) + "     Mangal is placed in Mesh, Guru is in own sign and Shukar is");
                tt(ctx, Space(ctx.iLM) + "occupying Kumbha Rashi.");
                tt(ctx, "");
                ctx.sYog_Forms[224] = "Y";
            }

            // DAND
            ctx.iX = 0;
            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) if (st.R[st.iPlt] == 3 || st.R[st.iPlt] == 4 || st.R[st.iPlt] == 6 || st.R[st.iPlt] == 9 || st.R[st.iPlt] == 12) ctx.iX += 1;
            if (ctx.iX == 7)
            {
                tt(ctx, Space(ctx.iLM) + "DAND YOG (Maan Sagari, 7 Grahas in specific Rashies)");
                tt(ctx, Space(ctx.iLM) + "     All the seven planets occupying Mithun, Karka, Kanya, Dhanu and Meen Rashies.");
                tt(ctx, "");
                ctx.sYog_Forms[225] = "Y";
            }

            // 226. MAHARAJA-ADHIRAJ
            if (st.LG == 1 && st.R[5] == 1 && st.R[6] == 4)
            {
                tt(ctx, Space(ctx.iLM) + "MAHARAJA-ADHIRAJ YOG");
                tt(ctx, Space(ctx.iLM) + "     If Lagan is Mesh, Budh is in Lagan and Guru is placed in Karka Rashi.");
                tt(ctx, "");
                ctx.sYog_Forms[226] = "Y";
            }

            // 227. DIVYA
            ctx.iX = 0; ctx.iY = 0; ctx.iZ = 0; st.iA = 0; st.iB = 0;
            ctx.Txt = "";
            if (st.LG == 7)
            {
                if (st.R[3] == 9 && st.R[5] == 7 && st.R[3] == st.R[6] && st.R[3] == st.R[7] && st.R[4] == 6 && st.R[8] == 10)
                {
                    ctx.iX = 1;
                    ctx.Txt = "In Tula lagan, Budh is in 1st house, there is conjunction of Chander, Guru and Shukar. Mangal is in Kanya and Shani in 4th house of Makar.";
                }
            }
            else if (st.LG == 10)
            {
                if (st.R[3] == 4 && st.R[4] == 10)
                {
                    ctx.iY = 1;
                    ctx.Txt = "In Makar lagan, Chander is in Karka Rashi and Mangal is in Makar.";
                }
            }
            else if (st.LG == 12)
            {
                if (st.GB_T[3] > 0 && st.R[4] == 10 && st.R[8] == 11)
                {
                    ctx.iZ = 1;
                    ctx.Txt = "In Meen lagan, Chander is Bali whereas Mangal is in Makar and Shani in Kumbha.";
                }
            }
            else if (st.R[5] == 6 && st.R[3] == 12 && st.R[4] == 4 && (st.R[8] == 9 || st.R[8] == 10))
            {
                st.iA = 1;
                ctx.Txt = "Budh is in Kanya Rashi, Chander in Meen, Mangal in Karka and Shani is either in Dhanu/Makar.";
            }
            else if (st.R[4] == 10 && st.R[2] == 1 && st.R[6] == 11)
            {
                st.iB = 1;
                ctx.Txt = "Mangal is in Makar Rashi, Surya in Mesh and Guru is in Kumbha Rashi.";
            }
            if (ctx.iX == 1 || ctx.iY == 1 || ctx.iZ == 1 || st.iA == 1 || st.iB == 1)
            {
                tt(ctx, Space(ctx.iLM) + "MAHARAJA-ADHIRAJ YOG");
                tt(ctx, Space(ctx.iLM) + ctx.Txt);
                tt(ctx, "");
                ctx.sYog_Forms[227] = "Y";
            }

            // KARTARI YOGAS
            st.BS[0] = st.BS[12]; st.BS[13] = st.BS[1]; st.BP_7[0] = st.BP_7[12]; st.BP_7[13] = st.BP_7[1];
            for (H = 1; H <= 12; H++)
            {
                if (st.BS[H - 1] > 0 && st.BS[H + 1] > 0 && st.BP_7[H - 1] == 0 && st.BP_7[H + 1] == 0)
                {
                    tt(ctx, Space(ctx.iLM) + "SHUBH KARTARI YOG TO BHAVA");
                    tt(ctx, Space(ctx.iLM) + "     House No. " + VbCStr(H) + " is hemmed  in  between  two  benefic  planets,");
                    tt(ctx, Space(ctx.iLM) + "therefore, the yog forms.");
                    tt(ctx, "");
                    ctx.sYog_Forms[251] = "Y";
                }
            }
            for (H = 1; H <= 12; H++)
            {
                if (st.BP_7[H - 1] > 0 && st.BP_7[H + 1] > 0 && st.BS[H - 1] == 0 && st.BS[H + 1] == 0)
                {
                    tt(ctx, Space(ctx.iLM) + "PAAP KARTARI YOG TO BHAVA");
                    tt(ctx, Space(ctx.iLM) + "     House  No. " + VbCStr(H) + " is  hemmed  in  between  two  malefic planets");
                    tt(ctx, Space(ctx.iLM) + "therefore, the yog forms.");
                    tt(ctx, "");
                    ctx.sYog_Forms[252] = "Y";
                }
            }
            for (Z = 2; Z <= 8; Z++)
            {
                int hp = ctx.iHsOfPlt[Z];
                if (st.BS[hp - 1] > 0 && st.BS[hp + 1] > 0 && st.BP_7[hp - 1] == 0 && st.BP_7[hp + 1] == 0)
                {
                    tt(ctx, Space(ctx.iLM) + "SHUBH KARTARI YOG TO GRAH");
                    tt(ctx, Space(ctx.iLM) + "     " + ctx.sPltNamFulHin[Z] + " is hemmed in between two benefic planets, therefore,");
                    tt(ctx, Space(ctx.iLM) + "the yog forms.");
                    tt(ctx, "");
                    ctx.sYog_Forms[253] = "Y";
                }
            }
            for (Z = 2; Z <= 8; Z++)
            {
                int hp = ctx.iHsOfPlt[Z];
                if (st.BP_7[hp - 1] > 0 && st.BP_7[hp + 1] > 0 && st.BS[hp - 1] == 0 && st.BS[hp + 1] == 0)
                {
                    tt(ctx, Space(ctx.iLM) + "PAAP KARTARI YOG TO GRAHA");
                    tt(ctx, Space(ctx.iLM) + "     " + ctx.sPltNamFulHin[Z] + " is hemmed in between two malefic planets, therefore,");
                    tt(ctx, Space(ctx.iLM) + "the yog forms.");
                    tt(ctx, "");
                    ctx.sYog_Forms[254] = "Y";
                }
            }

            // VASUMATI
            st.iA = 0;
            for (Z = 2; Z <= 8; Z++)
            {
                X = ctx.iHsOfPlt[Z];
                if (X == 3 || X == 6 || X == 10 || X == 11) st.iA += 1;
            }
            if (st.iA == 7)
            {
                tt(ctx, Space(ctx.iLM) + "VASUMATI YOG");
                tt(ctx, Space(ctx.iLM) + "     All the seven planets are occupying UPCHAY houses.  Hence, the");
                tt(ctx, Space(ctx.iLM) + "yog forms.");
                tt(ctx, "");
                ctx.sYog_Forms[255] = "Y";
            }

            // NANDA
            if (st.HOR > 5)
            {
                st.iA = 0; st.iB = 0;
                for (H = 1; H <= 12; H++)
                {
                    if (st.GrhRKYInBhav[H] == 2) st.iA += 1;
                    if (st.GrhRKYInBhav[H] == 1) st.iB += 1;
                }
                if (st.iA == 3 && st.iB == 3)
                {
                    tt(ctx, Space(ctx.iLM) + "NANDA YOG (Maan Sagari)");
                    tt(ctx, Space(ctx.iLM) + "     3 houses of the KUNDLI are occupying two planets in each case");
                    tt(ctx, Space(ctx.iLM) + "whereas  three  houses  of  the KUNDLI are occupying one planet in");
                    tt(ctx, Space(ctx.iLM) + "each case.");
                    tt(ctx, "");
                    ctx.sYog_Forms[256] = "Y";
                }
            }

            // MALIKA
            st.iA = 0;
            if (st.HO == 7)
            {
                for (Z = 2; Z <= 8; Z++)
                {
                    bool matched = false;
                    for (Y = 2; Y <= 8; Y++)
                    {
                        if (FNR(ctx.iHsOfPlt[Z] - ctx.iHsOfPlt[Y], 12.0) == 1)
                        {
                            matched = true;
                            break;
                        }
                    }
                    if (!matched) break;
                    st.iA += 1;
                }
            }
            if (st.iA == 6)
            {
                tt(ctx, Space(ctx.iLM) + "MALIKA YOG (or Pankati Yog");
                tt(ctx, Space(ctx.iLM) + "     All the seven planets are occupying seven  consecutive  houses");
                tt(ctx, Space(ctx.iLM) + "in the KUNDLI, hence Malika yog is forming.");
                tt(ctx, "");
                ctx.sYog_Forms[257] = "Y";
            }

            // NABHAS AAKRITI (258..290)
            var g = st.GrhInBhav;
            if (g[1] + g[7] == 7) { tt(ctx, Space(ctx.iLM) + "SHAKAT YOG (UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed either in the  first  house and/or in"); tt(ctx, Space(ctx.iLM) + "the seventh house."); tt(ctx, ""); ctx.sYog_Forms[258] = "Y"; }
            if (g[1] + g[4] + g[7] + g[10] == 7 && (g[1] + g[4] == 7 || g[4] + g[7] == 7 || g[7] + g[10] == 7 || g[10] + g[1] == 7)) { tt(ctx, Space(ctx.iLM) + "GADA YOG (UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in adjacent two kender houses."); tt(ctx, ""); ctx.sYog_Forms[259] = "Y"; }
            if (g[1] + g[5] + g[9] == 7) { tt(ctx, Space(ctx.iLM) + "SHRINGATAK YOG (UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All the seven planets are placed in 1st,5th & 9th houses only."); tt(ctx, ""); ctx.sYog_Forms[260] = "Y"; }
            if (g[4] + g[10] == 7) { tt(ctx, Space(ctx.iLM) + "PAKASHI YOG (or Vihag Yog UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All the seven planets are placed in 4th and 10th houses only."); tt(ctx, ""); ctx.sYog_Forms[261] = "Y"; }
            if (g[2] + g[6] + g[10] == 7 || g[3] + g[7] + g[11] == 7 || g[4] + g[8] + g[12] == 7) { tt(ctx, Space(ctx.iLM) + "HAL YOG  (UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed either in house numbers 2, 6, 10"); tt(ctx, Space(ctx.iLM) + "or in house numbers 3, 7, 11 or in house numbers 4, 8, 12."); tt(ctx, ""); ctx.sYog_Forms[262] = "Y"; }
            if (g[1] + g[4] + g[7] + g[10] == 7) { tt(ctx, Space(ctx.iLM) + "KAMAL YOG (CHATUS SAGAR or AMAR UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All the seven planets are placed only in the kender houses."); tt(ctx, ""); ctx.sYog_Forms[263] = "Y"; }
            if (g[1] + g[4] + g[7] + g[10] == 0) { tt(ctx, Space(ctx.iLM) + "VAAPI YOG (UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All  the  7 planets are placed in the houses other than kender"); tt(ctx, Space(ctx.iLM) + "bhavas."); tt(ctx, ""); ctx.sYog_Forms[264] = "Y"; }
            if (g[1] + g[2] + g[3] + g[4] == 7) { tt(ctx, Space(ctx.iLM) + "YOOP YOG (UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are occupying the 1st,2nd, 3rd & 4th houses."); tt(ctx, ""); ctx.sYog_Forms[265] = "Y"; }
            if (g[4] + g[5] + g[6] + g[7] == 7) { tt(ctx, Space(ctx.iLM) + "SHAR (or ISHU Yog UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are posited in the 4th,5th,6th & 7th houses."); tt(ctx, ""); ctx.sYog_Forms[266] = "Y"; }
            if (g[7] + g[8] + g[9] + g[10] == 7) { tt(ctx, Space(ctx.iLM) + "SHAKTI YOG (UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All  the  7  planets  are  posited in the 7th, 8th, 9th & 10th"); tt(ctx, Space(ctx.iLM) + "houses."); tt(ctx, ""); ctx.sYog_Forms[267] = "Y"; }
            if (g[10] + g[11] + g[12] + g[1] == 7) { tt(ctx, Space(ctx.iLM) + "DANDA YOG (UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are posited in the 10th, 11th, 12th  and 1st"); tt(ctx, Space(ctx.iLM) + "houses."); tt(ctx, ""); ctx.sYog_Forms[268] = "Y"; }
            if (g[1] + g[2] + g[3] + g[4] + g[5] + g[6] + g[7] == 7) { tt(ctx, Space(ctx.iLM) + "NAUKA YOG (UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are in the seven houses from the Lagan (upto"); tt(ctx, Space(ctx.iLM) + "7th house)"); tt(ctx, ""); ctx.sYog_Forms[269] = "Y"; }
            if (g[1] + g[2] + g[3] + g[4] + g[5] + g[6] == 7) { tt(ctx, Space(ctx.iLM) + "RAJ YOG (7 Grah from 1-6)"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are posited in the houses  from Lagan to 6th"); tt(ctx, Space(ctx.iLM) + "house."); tt(ctx, ""); ctx.sYog_Forms[270] = "Y"; }
            if (g[4] + g[5] + g[6] + g[7] + g[8] + g[9] + g[10] == 7) { tt(ctx, Space(ctx.iLM) + "KOOT YOG (UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All the seven  planets are in the  seven  houses  from the 4th"); tt(ctx, Space(ctx.iLM) + "house  (upto 10th house)."); tt(ctx, ""); ctx.sYog_Forms[271] = "Y"; }
            if (g[7] + g[8] + g[9] + g[10] + g[11] + g[12] + g[1] == 7) { tt(ctx, Space(ctx.iLM) + "CHHATAR YOG (UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are in the seven houses from  the  7th house"); tt(ctx, Space(ctx.iLM) + "(upto 1st house)."); tt(ctx, ""); ctx.sYog_Forms[272] = "Y"; }
            if (g[10] + g[11] + g[12] + g[1] + g[2] + g[3] + g[4] == 7) { tt(ctx, Space(ctx.iLM) + "DHANUSH YOG (UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are in the seven houses from the 10th  house"); tt(ctx, Space(ctx.iLM) + "(upto 4th house)."); tt(ctx, ""); ctx.sYog_Forms[273] = "Y"; }
            if (g[1] + g[3] + g[5] + g[7] + g[9] + g[11] == 7) { tt(ctx, Space(ctx.iLM) + "CHAKAR YOG (UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are in the 6 odd houses i.e.  the  1st, 3rd,"); tt(ctx, Space(ctx.iLM) + "5th, 7th, 9th and 11th houses."); tt(ctx, ""); ctx.sYog_Forms[274] = "Y"; }
            if (g[2] + g[4] + g[6] + g[8] + g[10] + g[12] == 7) { tt(ctx, Space(ctx.iLM) + "SAMUDAR YOG (UNDER NABHAS-AAKRITI"); tt(ctx, Space(ctx.iLM) + "     All  the 7 planets are in the 6 even houses i.e., the 2nd, 4th"); tt(ctx, Space(ctx.iLM) + "6th, 8th, 10th and 12th houses."); tt(ctx, ""); ctx.sYog_Forms[275] = "Y"; }

            // Hora Ratnam
            st.iA = 0; for (Z = 2; Z <= 8; Z++) if (ctx.iHsOfPlt[Z] == 2 || ctx.iHsOfPlt[Z] == 4 || ctx.iHsOfPlt[Z] == 11) st.iA += 1;
            if (st.iA == 7) { tt(ctx, Space(ctx.iLM) + "KINKAR YOG"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in house No.2,4 & 11, so KINKAR YOG"); tt(ctx, Space(ctx.iLM) + "is forming."); tt(ctx, ""); ctx.sYog_Forms[276] = "Y"; }

            st.iA = 0; for (Z = 2; Z <= 8; Z++) if (ctx.iHsOfPlt[Z] == 7 || ctx.iHsOfPlt[Z] == 8) st.iA += 1;
            if (st.iA == 7) { tt(ctx, Space(ctx.iLM) + "KRISHYA YOG"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in house No.7 and 8, so KRISHYA YOG"); tt(ctx, Space(ctx.iLM) + "is forming."); tt(ctx, ""); ctx.sYog_Forms[277] = "Y"; }

            st.iA = 0; for (Z = 2; Z <= 8; Z++) if (ctx.iHsOfPlt[Z] == 4 || ctx.iHsOfPlt[Z] == 5) st.iA += 1;
            if (st.iA == 7) { tt(ctx, Space(ctx.iLM) + "SHRUT YOG"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in house No.4 and 5, so SHARUT  YOG"); tt(ctx, Space(ctx.iLM) + "is forming."); tt(ctx, ""); ctx.sYog_Forms[278] = "Y"; }

            st.iA = 0; for (Z = 2; Z <= 8; Z++) if (ctx.iHsOfPlt[Z] == 2 || ctx.iHsOfPlt[Z] == 11) st.iA += 1;
            if (st.iA == 7) { tt(ctx, Space(ctx.iLM) + "VIVARIDHI YOG"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in house No.2 and 11, so VIVARIDHI YOG"); tt(ctx, Space(ctx.iLM) + "is forming."); tt(ctx, ""); ctx.sYog_Forms[279] = "Y"; }

            st.iA = 0; for (Z = 2; Z <= 8; Z++) if (ctx.iHsOfPlt[Z] == 3 || ctx.iHsOfPlt[Z] == 4) st.iA += 1;
            if (st.iA == 7) { tt(ctx, Space(ctx.iLM) + "SHRUTI YOG"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in house No.3 and 10, so SHARUTI YOG"); tt(ctx, Space(ctx.iLM) + "is forming."); tt(ctx, ""); ctx.sYog_Forms[280] = "Y"; }

            st.iA = 0; for (Z = 2; Z <= 8; Z++) if (ctx.iHsOfPlt[Z] == 9 || ctx.iHsOfPlt[Z] == 10) st.iA += 1;
            if (st.iA == 7) { tt(ctx, Space(ctx.iLM) + "KARAN YOG"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in house No.9 and 10, so KARAN   YOG"); tt(ctx, Space(ctx.iLM) + "is forming."); tt(ctx, ""); ctx.sYog_Forms[281] = "Y"; }

            st.iA = 0; for (Z = 2; Z <= 8; Z++) if (ctx.iHsOfPlt[Z] == 1 || ctx.iHsOfPlt[Z] == 12) st.iA += 1;
            if (st.iA == 7) { tt(ctx, Space(ctx.iLM) + "KOORAM YOG (Hora Ratnam)"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in house No.1 and 12, so KOORAM  YOG"); tt(ctx, Space(ctx.iLM) + "is forming."); tt(ctx, ""); ctx.sYog_Forms[282] = "Y"; }

            st.iA = 0; for (Z = 2; Z <= 8; Z++) if (ctx.iHsOfPlt[Z] == 6 || ctx.iHsOfPlt[Z] == 7) st.iA += 1;
            if (st.iA == 7) { tt(ctx, Space(ctx.iLM) + "MAHAKOORAM YOG (Hora Ratnam)"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in house No.6 and 7, so MAHAKOORAM YOG"); tt(ctx, Space(ctx.iLM) + "is forming."); tt(ctx, ""); ctx.sYog_Forms[283] = "Y"; }

            st.iA = 0; for (Z = 2; Z <= 8; Z++) if (ctx.iHsOfPlt[Z] == 1 || ctx.iHsOfPlt[Z] == 3) st.iA += 1;
            if (st.iA == 7) { tt(ctx, Space(ctx.iLM) + "MUSAL YOG (Hora Ratnam)"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in house No.1 and 3, so MUSHAL  YOG"); tt(ctx, Space(ctx.iLM) + "is forming."); tt(ctx, ""); ctx.sYog_Forms[284] = "Y"; }

            st.iA = 0; for (Z = 2; Z <= 8; Z++) if (ctx.iHsOfPlt[Z] == 4 || ctx.iHsOfPlt[Z] == 6) st.iA += 1;
            if (st.iA == 7) { tt(ctx, Space(ctx.iLM) + "MUDGAR YOG (Hora Ratnam)"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in house No.4 and 6, so MUDGAR  YOG"); tt(ctx, Space(ctx.iLM) + "is forming."); tt(ctx, ""); ctx.sYog_Forms[285] = "Y"; }

            st.iA = 0; for (Z = 2; Z <= 8; Z++) if (ctx.iHsOfPlt[Z] == 7 || ctx.iHsOfPlt[Z] == 9) st.iA += 1;
            if (st.iA == 7) { tt(ctx, Space(ctx.iLM) + "PAASH YOG (Hora Ratnam)"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in house No.7 and 9, so PAASH   YOG"); tt(ctx, Space(ctx.iLM) + "is forming."); tt(ctx, ""); ctx.sYog_Forms[286] = "Y"; }

            st.iA = 0; for (Z = 2; Z <= 8; Z++) if (ctx.iHsOfPlt[Z] == 10 || ctx.iHsOfPlt[Z] == 12) st.iA += 1;
            if (st.iA == 7) { tt(ctx, Space(ctx.iLM) + "ANKUSH YOG (Hora Ratnam)"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in house No.10 and 12, so ANKUSH  YOG"); tt(ctx, Space(ctx.iLM) + "is forming."); tt(ctx, ""); ctx.sYog_Forms[287] = "Y"; }

            if (st.HO != 5)
            {
                st.iA = 0; for (Z = 2; Z <= 8; Z++) if (ctx.iHsOfPlt[Z] > 3 && ctx.iHsOfPlt[Z] < 9) st.iA += 1;
                if (st.iA == 7) { tt(ctx, Space(ctx.iLM) + "JANGAL YOG (Hora Ratnam)"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed between 4th & 8th houses one by one"); tt(ctx, Space(ctx.iLM) + "so JANGAL yog is forming."); tt(ctx, ""); ctx.sYog_Forms[288] = "Y"; }
            }
            if (st.HO == 5)
            {
                st.iA = 0; for (Z = 2; Z <= 8; Z++) if (ctx.iHsOfPlt[Z] > 6 && ctx.iHsOfPlt[Z] < 12) st.iA += 1;
                if (st.iA == 7) { tt(ctx, Space(ctx.iLM) + "NIH SHRAYANI YOG (Hora Ratnam)"); tt(ctx, Space(ctx.iLM) + "    All the 7 planets are placed between 7th & 11th houses one by one"); tt(ctx, Space(ctx.iLM) + "so NIH-SHARAYANI yog is forming."); tt(ctx, ""); ctx.sYog_Forms[289] = "Y"; }
            }
            if (st.HO != 5)
            {
                st.iA = 0; for (Z = 2; Z <= 8; Z++) if (ctx.iHsOfPlt[Z] > 9 && ctx.iHsOfPlt[Z] < 3) st.iA += 1;
                if (st.iA == 7) { tt(ctx, Space(ctx.iLM) + "KUNT YOG (Hora Ratnam)"); tt(ctx, Space(ctx.iLM) + "    All the 7 planets are placed between 10th & 2nd houses one by one"); tt(ctx, Space(ctx.iLM) + "so KUNT yog is forming."); tt(ctx, ""); ctx.sYog_Forms[290] = "Y"; }
            }

            // PARVARAJYA
            st.iA = 0; st.iB = 0;
            for (H = 1; H <= 12; H++)
            {
                if (g[H] > 3) { st.iA = 1; if (H == 1 || H == 3 || H == 5 || H == 9) st.iB = 1; }
            }
            if (st.iA == 1)
            {
                if (st.iB != 1)
                {
                    tt(ctx, Space(ctx.iLM) + "PARVARJAYA YOG");
                    tt(ctx, Space(ctx.iLM) + "     There is a  conjunction of four (or more than four) planets in");
                    tt(ctx, Space(ctx.iLM) + "the house other than house No.1,3,5,9. Had this conjunction been in 1st, 3rd,");
                    tt(ctx, Space(ctx.iLM) + "5th or 9th house, it would have been a Raaj Yoga.");
                    tt(ctx, "");
                    ctx.sYog_Forms[291] = "Y";
                }
                else
                {
                    tt(ctx, Space(ctx.iLM) + "RAAJ YOGA BY CALCELLATION OF PARVARJAYA YOG");
                    tt(ctx, Space(ctx.iLM) + "     There is a  conjunction of four (or more than four) planets in");
                    tt(ctx, Space(ctx.iLM) + "the house No.1st, 3rd, 5th or 9th. This is Raaj Yoga as per Shalok: ");
                    tt(ctx, Space(ctx.iLM) + "Dhee, Dharama, Dushchikya, Tanu Sathito Va");
                    tt(ctx, Space(ctx.iLM) + "Jaata,     Sujaata     Kshitipaal    Tulya");
                    ctx.sYog_Forms[292] = "Y";
                }
            }

            if (g[3] + g[4] + g[5] == 7) { tt(ctx, Space(ctx.iLM) + "RAJYA YOG"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed between the houses - 3rd and 5th."); tt(ctx, ""); ctx.sYog_Forms[293] = "Y"; }
            if (g[4] + g[5] + g[7] == 7) { tt(ctx, Space(ctx.iLM) + "KAARIKA YOG (Maan Sagari)"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed in the house number 4,5 & 7 only."); tt(ctx, ""); ctx.sYog_Forms[294] = "Y"; }
            if ((g[2] + g[9]) == 2 && (g[3] + g[4] + g[5]) == 3 && (g[1] + g[7]) == 2) { tt(ctx, Space(ctx.iLM) + "RAJYA YOG"); tt(ctx, Space(ctx.iLM) + "     Two planets are placed in houses No.2 and/or 9.  Three planets"); tt(ctx, Space(ctx.iLM) + "are placed in houses No. 3/4/5 and 2 planets are in house No.1/7."); tt(ctx, ""); ctx.sYog_Forms[295] = "Y"; }
            if (ctx.iHsOfPlt[3] == ctx.iHsOfPlt[4]) { tt(ctx, Space(ctx.iLM) + "CHANDER-MANGAL YOG"); tt(ctx, Space(ctx.iLM) + "     Conjunction of Chander and Mangal in any house of Kundali."); tt(ctx, ""); ctx.sYog_Forms[296] = "Y"; }
            if ((ctx.iHsOfPlt[3] == 1 && ctx.iHsOfPlt[5] == 1 && ctx.iHsOfPlt[6] == 1 && ctx.iHsOfPlt[7] == 1) && (ctx.iHsOfPlt[2] == 8 && ctx.iHsOfPlt[4] == 8 && ctx.iHsOfPlt[8] == 8)) { tt(ctx, Space(ctx.iLM) + "DHAWAJ YOG (Maan Sagari)"); tt(ctx, Space(ctx.iLM) + "     All Karur Grahas in 8th house and all Saumyas in 1st house."); tt(ctx, ""); ctx.sYog_Forms[297] = "Y"; }
            if ((g[1] + g[5] + g[7] + g[9]) == 7) { tt(ctx, Space(ctx.iLM) + "DHAWAJ YOG (Maan Sagari)"); tt(ctx, Space(ctx.iLM) + "     All planets occupying 1st, 5th, 7th and 9th houses."); tt(ctx, ""); ctx.sYog_Forms[298] = "Y"; }

            ctx.bNow = false;
            ctx.iX = 0;
            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) if (ctx.iHsOfPlt[st.iPlt] == 1 || ctx.iHsOfPlt[st.iPlt] == 2 || ctx.iHsOfPlt[st.iPlt] == 12) ctx.iX += 1;
            if (ctx.iX == 0) { tt(ctx, Space(ctx.iLM) + "VAAPI YOG (7 Grahas not in 1,2,12 Maan Sagari)"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets occupying the houses other than 1st, 2nd and 12th house."); tt(ctx, ""); ctx.sYog_Forms[300] = "Y"; }

            ctx.iX = 0;
            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) if (ctx.iHsOfPlt[st.iPlt] == 1 || ctx.iHsOfPlt[st.iPlt] == 2 || ctx.iHsOfPlt[st.iPlt] == 3 || ctx.iHsOfPlt[st.iPlt] == 10 || ctx.iHsOfPlt[st.iPlt] == 11 || ctx.iHsOfPlt[st.iPlt] == 12) ctx.iX += 1;
            if (ctx.iX == 7) { tt(ctx, Space(ctx.iLM) + "PAARAVAT YOG (7 Grahas in 1,2,3,10,11,12 houses)"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets occupying house No. 1, 2, 3, 10, 11, 12."); tt(ctx, ""); ctx.sYog_Forms[301] = "Y"; }

            ctx.iX = 0; ctx.iY = 0;
            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
            {
                if (st.iPlt == 2 || st.iPlt == 4 || st.iPlt == 8) { if (ctx.iHsOfPlt[st.iPlt] == 1 || ctx.iHsOfPlt[st.iPlt] == 7 || ctx.iHsOfPlt[st.iPlt] == 10) ctx.iX += 1; }
                else { if (ctx.iHsOfPlt[st.iPlt] == 1 || ctx.iHsOfPlt[st.iPlt] == 7 || ctx.iHsOfPlt[st.iPlt] == 10) ctx.iY += 1; }
            }
            if (ctx.iX == 0 && ctx.iY == 4) { tt(ctx, Space(ctx.iLM) + "PARVAT YOG (Hora Ratnam/Chap-6/Sh-69/Page-16)"); tt(ctx, Space(ctx.iLM) + "     All the benefit planets placed in 1st, 7th and 10th houses and no malefic"); tt(ctx, Space(ctx.iLM) + "planets should be placled in these 1st, 7th and 10th houses."); tt(ctx, ""); ctx.sYog_Forms[302] = "Y"; }
            if (ctx.iX == 3 && ctx.iY == 0) { tt(ctx, Space(ctx.iLM) + "KALASH YOG (Hora Ratnam/Chap-6/Sh-70/Page-16)"); tt(ctx, Space(ctx.iLM) + "     All the malefic planets placed in 1st, 7th and 10th houses and no benefic"); tt(ctx, Space(ctx.iLM) + "planets should be placled in these 1st, 7th and 10th houses."); tt(ctx, ""); ctx.sYog_Forms[303] = "Y"; }

            ctx.iX = 0; ctx.iY = 0;
            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
            {
                if (st.iPlt == 2 || st.iPlt == 4 || st.iPlt == 8) { if (ctx.iHsOfPlt[st.iPlt] == 5 || ctx.iHsOfPlt[st.iPlt] == 9) ctx.iX += 1; }
                else { if (ctx.iHsOfPlt[st.iPlt] == 1 || ctx.iHsOfPlt[st.iPlt] == 4 || ctx.iHsOfPlt[st.iPlt] == 7 || ctx.iHsOfPlt[st.iPlt] == 10) ctx.iY += 1; }
            }
            if (ctx.iX == 3 && ctx.iY == 4) { tt(ctx, Space(ctx.iLM) + "SARPA YOG (Hora Ratnam/2nd Part/Chap-6/Sh-63/Page-15)"); tt(ctx, Space(ctx.iLM) + "     All the malefic planets are placed in 5th and 9th house whereas all"); tt(ctx, Space(ctx.iLM) + "benefic planets are occupying Kender Bhavas."); tt(ctx, ""); ctx.sYog_Forms[304] = "Y"; }

            ctx.iX = 0;
            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++) if (ctx.iHsOfPlt[st.iPlt] <= 5) ctx.iX += 1;
            if (ctx.iX == 7) { tt(ctx, Space(ctx.iLM) + "SHAYANI YOG (Hora Ratnam/2nd Part/Chap-6/Sh-63/Page-15)"); tt(ctx, Space(ctx.iLM) + "     All the 7 planets are placed from  1st house to 5th house."); tt(ctx, ""); ctx.sYog_Forms[305] = "Y"; }

            ctx.iX = 0; ctx.iY = 0;
            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
            {
                if (st.iPlt == 2 || st.iPlt == 4 || st.iPlt == 8) { if (ctx.iHsOfPlt[st.iPlt] == 6 || ctx.iHsOfPlt[st.iPlt] == 7 || ctx.iHsOfPlt[st.iPlt] == 8) ctx.iX += 1; }
                else { if (ctx.iHsOfPlt[st.iPlt] == 6 || ctx.iHsOfPlt[st.iPlt] == 7 || ctx.iHsOfPlt[st.iPlt] == 8) ctx.iY += 1; }
            }
            if (ctx.iX == 0 && ctx.iY == 4) { tt(ctx, Space(ctx.iLM) + "SHRESATHA YOG (Hora Ratnam/2nd Part/Chap-6/Sh-73/Page-17)"); tt(ctx, Space(ctx.iLM) + "     All the benefic planets are placed in 6th, 7th and 8th house whereas no"); tt(ctx, Space(ctx.iLM) + "malefic planet is occupying these houses."); tt(ctx, ""); ctx.sYog_Forms[306] = "Y"; }

            ctx.iX = 0; ctx.iY = 0; st.iA = 0; st.iB = 0;
            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
            {
                if (st.iPlt == 2 || st.iPlt == 4 || st.iPlt == 8)
                {
                    if (ctx.iHsOfPlt[st.iPlt] == 3 || ctx.iHsOfPlt[st.iPlt] == 9) ctx.iX += 1;
                    if (ctx.iHsOfPlt[st.iPlt] == 6 || ctx.iHsOfPlt[st.iPlt] == 12) st.iA += 1;
                }
                else
                {
                    if (ctx.iHsOfPlt[st.iPlt] == 6 || ctx.iHsOfPlt[st.iPlt] == 12) ctx.iY += 1;
                    if (ctx.iHsOfPlt[st.iPlt] == 3 || ctx.iHsOfPlt[st.iPlt] == 9) st.iB += 1;
                }
            }
            if (ctx.iX == 3 && ctx.iY == 4) { tt(ctx, Space(ctx.iLM) + "PIPEELIKA YOG (Hora Ratnam/2nd Part/Chap-6/Sh-76/Page-18)"); tt(ctx, Space(ctx.iLM) + "     All the benefic planets are placed in 6th, 12th house whereas"); tt(ctx, Space(ctx.iLM) + "malefic planet is occupying 3rd and 9th houses."); tt(ctx, ""); ctx.sYog_Forms[307] = "Y"; }
            if (st.iA == 3 && st.iB == 4) { tt(ctx, Space(ctx.iLM) + "GARTA YOG (Hora Ratnam/2nd Part/Chap-6/Sh-77/Page-18)"); tt(ctx, Space(ctx.iLM) + "     All the benefic planets are placed in 6th, 12th house whereas"); tt(ctx, Space(ctx.iLM) + "malefic planet is occupying 3rd and 9th houses."); tt(ctx, ""); ctx.sYog_Forms[308] = "Y"; }

            ctx.iX = 0; ctx.iY = 0; st.iA = 0; st.iB = 0;
            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
            {
                if (st.iPlt == 2 || st.iPlt == 4 || st.iPlt == 8)
                {
                    if (ctx.iHsOfPlt[st.iPlt] == 2 || ctx.iHsOfPlt[st.iPlt] == 8) ctx.iX += 1;
                    if (ctx.iHsOfPlt[st.iPlt] == 5 || ctx.iHsOfPlt[st.iPlt] == 11) st.iA += 1;
                }
                else
                {
                    if (ctx.iHsOfPlt[st.iPlt] == 5 || ctx.iHsOfPlt[st.iPlt] == 11) ctx.iY += 1;
                    if (ctx.iHsOfPlt[st.iPlt] == 6 || ctx.iHsOfPlt[st.iPlt] == 8) st.iB += 1;
                }
            }
            if (ctx.iX == 3 && ctx.iY == 4) { tt(ctx, Space(ctx.iLM) + "NADI YOG (Hora Ratnam/2nd Part/Chap-6/Sh-78/Page-18)"); tt(ctx, Space(ctx.iLM) + "     All the benefic planets are placed in 5th, 11th house whereas"); tt(ctx, Space(ctx.iLM) + "malefic planet is occupying 2nd and 8th houses."); tt(ctx, ""); ctx.sYog_Forms[309] = "Y"; }
            if (st.iA == 3 && st.iB == 4) { tt(ctx, Space(ctx.iLM) + "NAD YOG (Hora Ratnam/2nd Part/Chap-6/Sh-79/Page-18)"); tt(ctx, Space(ctx.iLM) + "     All the benefic planets are placed in 6th, 8th house whereas"); tt(ctx, Space(ctx.iLM) + "malefic planet is occupying 5th and 11th houses."); tt(ctx, ""); ctx.sYog_Forms[310] = "Y"; }

            // DAL YOGAS (351..356)
            if (st.SK[3] == 1 && st.SK[5] == 1 && st.SK[6] == 1 && st.SK[7] == 1) { tt(ctx, Space(ctx.iLM) + "MAALA YOG (Shubh & Ashubh Grah Vichar"); tt(ctx, Space(ctx.iLM) + "     All the Shubh Grahas are placed in Kenderas. Parasar"); tt(ctx, "writes 7 planets in any 3 Kendras, (Page 179New Edition)"); tt(ctx, ""); ctx.sYog_Forms[351] = "Y"; }
            if (st.SK[2] == 1 && st.SK[4] == 1 && st.SK[8] == 1) { tt(ctx, Space(ctx.iLM) + "SARPA YOG (Shubh & Ashubh Grah Vichar"); tt(ctx, Space(ctx.iLM) + "     All the Paap Grahas are placed in Kenderas. Parasar"); tt(ctx, "writes 7 planets in any 3 Kendras, (Page 179New Edition)"); tt(ctx, ""); ctx.sYog_Forms[352] = "Y"; }
            if ((st.SK[3] == 1 || st.SK[5] == 1 || st.SK[6] == 1 || st.SK[7] == 1) && (ctx.iHsOfPlt[2] != 6 && ctx.iHsOfPlt[4] != 6 && ctx.iHsOfPlt[8] != 6) && (ctx.iHsOfPlt[2] != 8 && ctx.iHsOfPlt[4] != 8 && ctx.iHsOfPlt[8] != 8)) { tt(ctx, Space(ctx.iLM) + "PARVAT YOG (6-8 Bhav empty"); tt(ctx, Space(ctx.iLM) + "     The benefic planet(s) is/are in Kendra  houses.  The  6th  and"); tt(ctx, Space(ctx.iLM) + "the 8th bhavas are either vacant or occupied by benefic planets. (Parasar/Page 187n)"); tt(ctx, ""); ctx.sYog_Forms[353] = "Y"; }
            if ((st.BS[9] + st.BS[11] == 4) && (st.BP[6] + st.BP[10] == 3)) { tt(ctx, Space(ctx.iLM) + "RAJYA YOG (Shubh in 9/11, Paapi in 6/10)"); tt(ctx, Space(ctx.iLM) + "     All the benefic planets are placed in house  No.9 or 11 only &"); tt(ctx, Space(ctx.iLM) + "all malefic planets are placed in house No. 6 or 10 only."); tt(ctx, ""); ctx.sYog_Forms[354] = "Y"; }
            if (ctx.iHsOfPlt[3] == 1 && ctx.iHsOfPlt[5] == 1 && ctx.iHsOfPlt[6] == 1 && ctx.iHsOfPlt[7] == 1) { tt(ctx, Space(ctx.iLM) + "RAJYA LAKSHAN YOG"); tt(ctx, Space(ctx.iLM) + "     All the benefic planets are placed in Lagan."); tt(ctx, ""); ctx.sYog_Forms[355] = "Y"; }
            if (st.BS[1] == 2 || st.BS[7] == 2 || st.BS[9] == 2 || st.BS[10] == 2) { tt(ctx, Space(ctx.iLM) + "CHAMAR YOG (2 Shubh in 1,7,9,10)"); tt(ctx, Space(ctx.iLM) + "     Two benefic planets are posited in the 1st, the 7th, the  9th"); tt(ctx, Space(ctx.iLM) + "or the 10th bhava, there becomes the Chamar yoga."); tt(ctx, ""); ctx.sYog_Forms[356] = "Y"; }

            // YOGAS THROUGH SURAJ (401..412)
            st.iA = 0; st.iB = 0;
            if (st.GrTkGrSeGhr[4, 2] == 2 || st.GrTkGrSeGhr[5, 2] == 2 || st.GrTkGrSeGhr[6, 2] == 2 || st.GrTkGrSeGhr[7, 2] == 2 || st.GrTkGrSeGhr[8, 2] == 2) st.iA = 1;
            if (st.iA == 1) { tt(ctx, Space(ctx.iLM) + "VESI YOG"); tt(ctx, Space(ctx.iLM) + "     Out of 6 planets, there is/are planet(s) in 2nd house from Suraj."); tt(ctx, ""); ctx.sYog_Forms[401] = "Y"; }
            if (st.GrTkGrSeGhr[4, 2] == 12 || st.GrTkGrSeGhr[5, 2] == 12 || st.GrTkGrSeGhr[6, 2] == 12 || st.GrTkGrSeGhr[7, 2] == 12 || st.GrTkGrSeGhr[8, 2] == 12) st.iB = 1;
            if (st.iA == 1) { tt(ctx, Space(ctx.iLM) + "VASI YOG"); tt(ctx, Space(ctx.iLM) + "     Out of 6 planets, there is planet in 12th house from Suraj, so"); tt(ctx, Space(ctx.iLM) + "VASI YOG is formed."); tt(ctx, ""); ctx.sYog_Forms[402] = "Y"; }
            if (st.iA == 1 && st.iB == 1) { tt(ctx, Space(ctx.iLM) + "UBHAYCHARIK YOG"); tt(ctx, Space(ctx.iLM) + "     Out of 6 planets, there is(are) planet(s) in 2nd & 12th house from"); tt(ctx, Space(ctx.iLM) + "Suraj, so UBHAYCHARIK YOG is formed"); tt(ctx, ""); ctx.sYog_Forms[403] = "Y"; }
            if (ctx.iHsOfPlt[2] == ctx.iHsOfPlt[5]) { tt(ctx, Space(ctx.iLM) + "BUDHADITYA YOG"); tt(ctx, Space(ctx.iLM) + "     Planet Suraj and Budh are conjoined together, so BUDHADITYA YOG is"); tt(ctx, Space(ctx.iLM) + "formed."); tt(ctx, ""); ctx.sYog_Forms[404] = "Y"; }

            ctx.iX = st.GrTkGrSeGhr[2, ctx.HL[1]]; ctx.iY = st.GrTkGrSeGhr[4, ctx.HL[1]]; ctx.iZ = st.GrTkGrSeGhr[7, ctx.HL[1]];
            if ((ctx.iX == 4 || ctx.iX == 10 || ctx.iX == 11) && (ctx.iY == 4 || ctx.iY == 10 || ctx.iY == 11) && (ctx.iZ == 4 || ctx.iZ == 10 || ctx.iZ == 11)) { tt(ctx, Space(ctx.iLM) + "BRAHAMA YOG"); tt(ctx, Space(ctx.iLM) + "     Planets Suraj,  Mangal and Shukar are placed in  4th/10th/11th"); tt(ctx, Space(ctx.iLM) + "houses from Lagnesh."); tt(ctx, ""); ctx.sYog_Forms[405] = "Y"; }
            if (ctx.iHsOfPlt[4] == 1 && ctx.iHsOfPlt[3] == 10 && ctx.iHsOfPlt[8] == 10 && st.RA[5] == 1 && ctx.iHsOfPlt[2] == ctx.iHsOfPlt[5]) { tt(ctx, Space(ctx.iLM) + "KAILASH YOG"); tt(ctx, Space(ctx.iLM) + "     Suraj & Budh are conjoined in rasi of Budh, conjunction of Chander"); tt(ctx, Space(ctx.iLM) + "& Sani is located in 10th, Mangal is in Lagan, so KAILASH YOG is formed"); tt(ctx, ""); ctx.sYog_Forms[406] = "Y"; }
            if (st.GrTkGrSeGhr[3, 2] == 12 && (st.GrTkGrSeGhr[6, 3] == 5 || st.GrTkGrSeGhr[6, 3] == 9) && st.GrTkGrSeGhr[5, 2] == 2) { tt(ctx, Space(ctx.iLM) + "BHASKAR YOG"); tt(ctx, Space(ctx.iLM) + "     Budh is in 2nd from Suraj, Moon is in 12th to Suraj and Guru is"); tt(ctx, Space(ctx.iLM) + "in Trikon to Moon, so BHASKAR YOG is formed."); tt(ctx, ""); ctx.sYog_Forms[407] = "Y"; }
            if ((st.GrTkGrSeGhr[3, 2] == 5 || st.GrTkGrSeGhr[3, 2] == 9) && (st.GrTkGrSeGhr[4, 3] == 5 || st.GrTkGrSeGhr[4, 3] == 9) && ctx.iHsOfPlt[2] != ctx.iHsOfPlt[4]) { tt(ctx, Space(ctx.iLM) + "TRILOCHAN YOG"); tt(ctx, Space(ctx.iLM) + "     Ravi, Som and Mangal are placed in trine to each other, so TRILOCHAN"); tt(ctx, Space(ctx.iLM) + "yog is formed."); tt(ctx, ""); ctx.sYog_Forms[408] = "Y"; }
            if (ctx.iHsOfPlt[2] == 2 && ctx.iHsOfPlt[3] == 7 && ctx.iHsOfPlt[6] == 1) { tt(ctx, Space(ctx.iLM) + "KUSUM YOG"); tt(ctx, Space(ctx.iLM) + "     Ravi is in 2nd, Som is in 7th and Guru is in Lagan, so KUSUM YOG"); tt(ctx, Space(ctx.iLM) + "is formed."); tt(ctx, ""); ctx.sYog_Forms[409] = "Y"; }
            if (ctx.iHsOfPlt[2] == 10 && ctx.iHsOfPlt[8] == 3 && ctx.iHsOfPlt[ctx.HL[10]] == 3) { tt(ctx, Space(ctx.iLM) + "RAVI YOG"); tt(ctx, Space(ctx.iLM) + "     Ravi is in 10th, 10th lord + Sani are placed in 3rd house, so"); tt(ctx, Space(ctx.iLM) + "RAVI YOG is formed."); tt(ctx, ""); ctx.sYog_Forms[410] = "Y"; }
            if (ctx.iHsOfPlt[2] == 12 && ctx.iHsOfPlt[4] == 8 && ctx.iHsOfPlt[9] == 6 && ctx.iHsOfPlt[8] == 4) { tt(ctx, Space(ctx.iLM) + "DURDHARSH YOG"); tt(ctx, Space(ctx.iLM) + "     Ravi in 12th, Mangal in 8th, Rahu in 6th and Papi in 4th house"); tt(ctx, Space(ctx.iLM) + "form DURDHARSH YOG"); tt(ctx, ""); ctx.sYog_Forms[411] = "Y"; }
            if ((st.GB[2] > 0 || st.GB[3] > 0 || st.GB[6] > 0) && (ctx.iHsOfPlt[2] == 3 || ctx.iHsOfPlt[2] == 5 || ctx.iHsOfPlt[2] == 9) && (ctx.iHsOfPlt[3] == 3 || ctx.iHsOfPlt[3] == 5 || ctx.iHsOfPlt[3] == 9) && (ctx.iHsOfPlt[6] == 3 || ctx.iHsOfPlt[6] == 5 || ctx.iHsOfPlt[6] == 9)) { tt(ctx, Space(ctx.iLM) + "DEV (or ARVIND) YOG"); tt(ctx, Space(ctx.iLM) + "     Strong Ravi, Som and Guru are placed in 3rd, 5th or 9th houses"); tt(ctx, Space(ctx.iLM) + "so, DEV (or ARVIND ) yog is formed."); tt(ctx, ""); ctx.sYog_Forms[412] = "Y"; }

            // YOGAS THROUGH CHANDER (451..478)
            if (ctx.iHsOfPlt[3] == ctx.iHsOfPlt[9]) { tt(ctx, Space(ctx.iLM) + "GRAHAN YOG"); tt(ctx, Space(ctx.iLM) + "     GRAHAN yog is formed as Chander is conjoining Rahu."); tt(ctx, ""); ctx.sYog_Forms[451] = "Y"; }
            if (ctx.iHsOfPlt[3] == ctx.iHsOfPlt[10]) { tt(ctx, Space(ctx.iLM) + "GRAHAN YOG"); tt(ctx, Space(ctx.iLM) + "     GRAHAN yog is formed as Chander is conjoining Ketu."); tt(ctx, ""); ctx.sYog_Forms[452] = "Y"; }

            st.iA = 0; st.iB = 0;
            if (st.GrTkGrSeGhr[4, 3] == 2 || st.GrTkGrSeGhr[5, 3] == 2 || st.GrTkGrSeGhr[6, 3] == 2 || st.GrTkGrSeGhr[7, 3] == 2 || st.GrTkGrSeGhr[8, 3] == 2)
            {
                st.iA = 1;
                tt(ctx, Space(ctx.iLM) + "ANAPHA YOG");
                tt(ctx, Space(ctx.iLM) + "     2nd house to Som, is not empty, so ANAPHA YOG is forming.");
                tt(ctx, "");
                ctx.sYog_Forms[453] = "Y";
            }
            if (st.GrTkGrSeGhr[4, 3] == 12 || st.GrTkGrSeGhr[5, 3] == 12 || st.GrTkGrSeGhr[6, 3] == 12 || st.GrTkGrSeGhr[7, 3] == 12 || st.GrTkGrSeGhr[8, 3] == 12)
            {
                st.iB = 1;
                tt(ctx, Space(ctx.iLM) + "ANAPHA YOG");
                tt(ctx, Space(ctx.iLM) + "     12th house to Som, is not empty, so ANAPHA YOG is forming.");
                tt(ctx, "");
                ctx.sYog_Forms[454] = "Y";
            }
            if (st.iA == 1 && st.iB == 1) { tt(ctx, Space(ctx.iLM) + "DURDHARA YOG"); tt(ctx, Space(ctx.iLM) + "     2nd & 12th houses to Som are not empty, so DURDHARA YOG is forming."); tt(ctx, ""); ctx.sYog_Forms[455] = "Y"; }
            if (st.iA == 0 && st.iB == 0) { tt(ctx, Space(ctx.iLM) + "KEMDRUM YOG"); tt(ctx, Space(ctx.iLM) + "     2nd & 12th houses to Som are empty, so KEMDRUM YOG is forming."); tt(ctx, ""); ctx.sYog_Forms[456] = "Y"; }
            if (st.GrTkGrSeGhr[5, 3] == 10 || st.GrTkGrSeGhr[6, 3] == 10 || st.GrTkGrSeGhr[7, 3] == 10) { tt(ctx, Space(ctx.iLM) + "AMALA YOG"); tt(ctx, Space(ctx.iLM) + "     A benefic planet is placed in 10th house to Som, AMALA YOG is formed."); tt(ctx, ""); ctx.sYog_Forms[457] = "Y"; }
            if (st.SK[6] == 0 && (st.GrTkGrSeGhr[6, 3] == 6 || st.GrTkGrSeGhr[6, 3] == 7 || st.GrTkGrSeGhr[6, 3] == 8)) { tt(ctx, Space(ctx.iLM) + "SHAKAT YOG (From Chander"); tt(ctx, Space(ctx.iLM) + "     Guru is not placed in Kender but is placed in 6th/7th/8th house"); tt(ctx, Space(ctx.iLM) + "from Som, SHAKAT yog is formed."); tt(ctx, ""); ctx.sYog_Forms[458] = "Y"; }
            if (st.GrTkGrSeGhr[6, 3] == 4 || st.GrTkGrSeGhr[6, 3] == 7 || st.GrTkGrSeGhr[6, 3] == 10) { tt(ctx, Space(ctx.iLM) + "GAJKESARI YOG"); tt(ctx, Space(ctx.iLM) + "     Guru is placed in Kender to Som, GAJKESARI yog is formed."); tt(ctx, ""); ctx.sYog_Forms[459] = "Y"; }

            st.iA = 0;
            if (st.GrTkGrSeGhr[5, 3] == 6 || st.GrTkGrSeGhr[5, 3] == 7 || st.GrTkGrSeGhr[5, 3] == 8) st.iA += 1;
            if (st.GrTkGrSeGhr[6, 3] == 6 || st.GrTkGrSeGhr[6, 3] == 7 || st.GrTkGrSeGhr[6, 3] == 8) st.iA += 1;
            if (st.GrTkGrSeGhr[7, 3] == 6 || st.GrTkGrSeGhr[7, 3] == 7 || st.GrTkGrSeGhr[7, 3] == 8) st.iA += 1;
            if (st.iA > 0) { tt(ctx, Space(ctx.iLM) + "CHANDRADHI YOG (or ADHI YOG)"); tt(ctx, Space(ctx.iLM) + "     Benefic planet is placed in 6th/7th/8th house to Som, CHANDRADHI"); tt(ctx, Space(ctx.iLM) + "yog is formed."); tt(ctx, ""); ctx.sYog_Forms[460] = "Y"; }

            if (st.GrTkGrSeGhr[4, 3] == 3 && ctx.iHsOfPlt[4] == ctx.iHsOfPlt[7] && st.GrTkGrSeGhr[6, 3] == 9 && ctx.iHsOfPlt[6] == ctx.iHsOfPlt[8]) { tt(ctx, Space(ctx.iLM) + "INDER YOG"); tt(ctx, Space(ctx.iLM) + "     There is conjunction of Mangal & Shukar in 3rd house to Som and"); tt(ctx, Space(ctx.iLM) + "conjunction of Guru & Sani is in 9th house to Som, INDER yog is formed."); tt(ctx, ""); ctx.sYog_Forms[461] = "Y"; }
            if (ctx.iHsOfPlt[3] == 1 && ctx.iHsOfPlt[6] == 4 && ctx.iHsOfPlt[7] == 10 && st.RA[8] == 1) { tt(ctx, Space(ctx.iLM) + "MAHENDER YOG"); tt(ctx, Space(ctx.iLM) + "     MAHENDER YOG is formed as Som is in Lagan, Guru in 4th, Shukar"); tt(ctx, Space(ctx.iLM) + "in 10th and Sani is in own sign."); tt(ctx, ""); ctx.sYog_Forms[462] = "Y"; }
            if (st.RU[ctx.HL[1]] == 1 && st.DG[ctx.HL[1], 3] == 1) { tt(ctx, Space(ctx.iLM) + "MANMAHENDER YOG"); tt(ctx, Space(ctx.iLM) + "     MANMAHENDER yog is formed as Som is aspecting exalted Lagnesh."); tt(ctx, ""); ctx.sYog_Forms[463] = "Y"; }
            if (st.GB[3] == 1 && ctx.iHsOfPlt[3] == 9 && ctx.iHsOfPlt[4] == 2 && ctx.iHsOfPlt[8] == 10) { tt(ctx, Space(ctx.iLM) + "SURPATI YOG"); tt(ctx, Space(ctx.iLM) + "     SURPATI yog is formed as strong Som is in 9th house, Mangal is in"); tt(ctx, Space(ctx.iLM) + "2nd and Sani is in 10th house."); tt(ctx, ""); ctx.sYog_Forms[464] = "Y"; }
            if ((ctx.iHsOfPlt[3] == 1 || ctx.iHsOfPlt[3] == 4 || ctx.iHsOfPlt[3] == 10) && st.GrTkGrSeGhr[2, 3] == 7 && ctx.iHsOfPlt[2] == ctx.iHsOfPlt[7] && st.DG[3, 6] == 1) { tt(ctx, Space(ctx.iLM) + "VIKRAM YOG"); tt(ctx, Space(ctx.iLM) + "     VIKRAM yog forms when Som is placed in 1st/4th/7th house and"); tt(ctx, Space(ctx.iLM) + "conjunction of Ravi & Shukar falls in 7th house to Som and Som is seen"); tt(ctx, ""); ctx.sYog_Forms[465] = "Y"; }
            if (st.GB[3] == 1 && st.SK[3] == 1 && ctx.iUA[3] == 2 && st.SDG[3] == 1) { tt(ctx, Space(ctx.iLM) + "TARIT YOG"); tt(ctx, Space(ctx.iLM) + "     TARIT yog is formed as strong and full Som is placed in Kender."); tt(ctx, ""); ctx.sYog_Forms[466] = "Y"; }
            if (st.GB[3] == 1 && (ctx.iHsOfPlt[3] == 4 || ctx.iHsOfPlt[3] == 7 || ctx.iHsOfPlt[3] == 10) && st.DG[3, 6] == 1 && st.DG[3, 7] == 1) { tt(ctx, Space(ctx.iLM) + "ARVIND YOG"); tt(ctx, Space(ctx.iLM) + "     ARVIND yog is formed as strong Som is placed in 4th/7th/10th house"); tt(ctx, Space(ctx.iLM) + "and Chander is aspected by Guru and Shukar."); tt(ctx, ""); ctx.sYog_Forms[467] = "Y"; }
            if ((st.GrTkGrSeGhr[6, 3] == 5 || st.GrTkGrSeGhr[6, 3] == 9) && st.GrTkGrSeGhr[5, 6] == 3 && (st.GrTkGrSeGhr[4, 5] == 5 || st.GrTkGrSeGhr[4, 5] == 9)) { tt(ctx, Space(ctx.iLM) + "SHARDA YOG"); tt(ctx, Space(ctx.iLM) + "     SHARDA yog is formed as Guru is placed in 5th/9th house, Budh is"); tt(ctx, Space(ctx.iLM) + "in 3rd to Guru & Mangal is in Trikon to Budh."); tt(ctx, ""); ctx.sYog_Forms[468] = "Y"; }
            if ((st.LG == 2 || st.LG == 5 || st.LG == 8 || st.LG == 11) && ctx.iHsOfPlt[3] == 5 && ctx.iHsOfPlt[8] == 10 && st.SK[7] == 1) { tt(ctx, Space(ctx.iLM) + "KUSUM YOG"); tt(ctx, Space(ctx.iLM) + "     KUSUM yog is formed as lagan rasi No.is 2/5/8/11, Som is in 5th"); tt(ctx, Space(ctx.iLM) + "Sani is in 10th and Shukar is in Kender."); tt(ctx, ""); ctx.sYog_Forms[469] = "Y"; }
            if (ctx.iHsOfPlt[3] == ctx.iHsOfPlt[9] && st.DG[3, 6] == 1 && st.BP[ctx.iHsOfPlt[6]] > 0) { tt(ctx, Space(ctx.iLM) + "MAHA PATAK YOG (Maan Sagari)"); tt(ctx, Space(ctx.iLM) + "     MAHA PATAK yog is formed as there is conjunction of Som & Rahu."); tt(ctx, Space(ctx.iLM) + "aspected by Guru which is joining a malefic planet."); tt(ctx, ""); ctx.sYog_Forms[470] = "Y"; }
            if (ctx.iHsOfPlt[3] == ctx.iHsOfPlt[9] && ctx.iHsOfPlt[3] == 1 && (ctx.iHsOfPlt[2] == 5 || ctx.iHsOfPlt[2] == 9) && (ctx.iHsOfPlt[4] == 5 || ctx.iHsOfPlt[4] == 9) && (ctx.iHsOfPlt[8] == 5 || ctx.iHsOfPlt[8] == 9)) { tt(ctx, Space(ctx.iLM) + "PISHACH-GRASTHA YOG"); tt(ctx, Space(ctx.iLM) + "     PISHACH-GRASTHA yog is formed as conjunction of  Chander and"); tt(ctx, Space(ctx.iLM) + "Rahu is falling in lagan and there are malefic planets in Trikona."); tt(ctx, ""); ctx.sYog_Forms[471] = "Y"; }
            if (st.GrTkGrSeGhr[3, 2] == 7) { tt(ctx, Space(ctx.iLM) + "CHANDER-KRITO-ARIST BHANG YOG"); tt(ctx, Space(ctx.iLM) + "     CHANDER-KRITO-ARIST BHANG yog is formed as Ravi is in 7th house to Som"); tt(ctx, ""); ctx.sYog_Forms[472] = "Y"; }
            if (st.GB[3] == 1 && st.SDG[3] == 1) { tt(ctx, Space(ctx.iLM) + "CHANDER KRITO ARIST BHANG YOG"); tt(ctx, Space(ctx.iLM) + "     Som is placed in own/exaltation/friendly rasi and is aspected by"); tt(ctx, Space(ctx.iLM) + "benefic planet, CHANDER KRITO ARIST yog is formed."); tt(ctx, ""); ctx.sYog_Forms[473] = "Y"; }
            if (ctx.iHsOfPlt[3] == 5 && st.PV[5, 11] == 1) { tt(ctx, Space(ctx.iLM) + "INDER YOG"); tt(ctx, Space(ctx.iLM) + "     INDER yog is formed as Som is in 5th house and there is exchange"); tt(ctx, Space(ctx.iLM) + "yog between the lords of 5th and 11th houses."); tt(ctx, ""); ctx.sYog_Forms[474] = "Y"; }

            P = ctx.iHsOfPlt[ctx.HL[7]];
            X = iFNR(P + 2, 12) + 1;
            Y = iFNR(P + 6, 12) + 1;
            Z = iFNR(P + 7, 12) + 1;
            st.iA = 0;
            for (int Q = 3; Q <= 6; Q++) if (Q != 4 && (ctx.iHsOfPlt[Q] == X || ctx.iHsOfPlt[Q] == Y || ctx.iHsOfPlt[Q] == Z)) st.iA += 1;
            if (st.iA == 3) { tt(ctx, Space(ctx.iLM) + "HARI-HAR-BRAHAM YOG"); tt(ctx, Space(ctx.iLM) + "     Chander, Budh  and Guru are placed either in 4th or 8th or 9th"); tt(ctx, Space(ctx.iLM) + "houses from lord of 7th house."); tt(ctx, ""); ctx.sYog_Forms[475] = "Y"; }

            st.iA = 0; st.iB = 0;
            for (st.iPlt = 2; st.iPlt <= 8; st.iPlt++)
            {
                if (st.iPlt == 2 || st.iPlt == 4 || st.iPlt == 8) { if (ctx.iHsOfPlt[st.iPlt] == 3) st.iA += 1; }
                else { if (ctx.iHsOfPlt[st.iPlt] == 3) st.iB += 1; }
            }
            if (st.iA == 2 && st.iB == 1 && st.DH[3, 3] == 1) { tt(ctx, Space(ctx.iLM) + "VEER YOG"); tt(ctx, Space(ctx.iLM) + "     If there are 3 planets in 3rd house (2 malefic and 1 benefic planet) and "); tt(ctx, Space(ctx.iLM) + "Chander is aspecting the 3rd house."); tt(ctx, ""); ctx.sYog_Forms[476] = "Y"; }

            if (ctx.sUdayAsta[3] == "Poornima" && ctx.iHsOfPlt[3] == 1 && (ctx.iHsOfPlt[ctx.HL[1]] == 9 || ctx.iHsOfPlt[ctx.HL[1]] == 10))
            {
                tt(ctx, Space(ctx.iLM) + "RASHMI YOG (Poornima)");
                tt(ctx, Space(ctx.iLM) + "     If birth happens on Poornima, Chander is in Lagan, Lagnesh is in 9th or 10th house");
                tt(ctx, "");
                ctx.sYog_Forms[477] = "Y";
            }
            else if (st.R[4] == 10 && st.GB_T[4] > 0 && st.DG[4, 2] == 1 && st.DG[4, 3] == 1 && st.DG[4, 6] == 1)
            {
                tt(ctx, Space(ctx.iLM) + "RASHMI YOG (Mangal Uchha)");
                tt(ctx, Space(ctx.iLM) + "     If Mangal is in its Uchha Rashi, is Bali and is aspected by Surya, Chander & Guru.");
                tt(ctx, "");
                ctx.sYog_Forms[478] = "Y";
            }

            // MANGAL (501..504)
            if (st.SK[4] == 1 && (st.RU[4] == 1 || st.RA[4] == 1)) { tt(ctx, Space(ctx.iLM) + "RUCHAK YOG"); tt(ctx, Space(ctx.iLM) + "     RUCHAK YOG is formed as Mangal is placed in kender in its own/exalted"); tt(ctx, ""); ctx.sYog_Forms[501] = "Y"; }
            if (ctx.iHsOfPlt[4] == 3 && ctx.iHsOfPlt[9] == 3 && (ctx.iHsOfPlt[8] == 1 || st.GrhInBhav[9] != 0)) { tt(ctx, Space(ctx.iLM) + "DRIDH YOG"); tt(ctx, Space(ctx.iLM) + "     DRIDH YOG is formed as there is conjunction of Mangal & Rahu in"); tt(ctx, Space(ctx.iLM) + "3rd house and a planet (while located in kender/trikon) is aspecting"); tt(ctx, Space(ctx.iLM) + "it."); tt(ctx, ""); ctx.sYog_Forms[502] = "Y"; }
            if ((ctx.iHsOfPlt[ctx.HL[9]] == 2 || ctx.iHsOfPlt[ctx.HL[9]] == 3) && st.RU[ctx.HL[1]] == 1 && ctx.iHsOfPlt[ctx.HL[1]] == 1 && st.DG[ctx.HL[1], 4] == 1) { tt(ctx, Space(ctx.iLM) + "     CHANDER YOG is formed as Mangal is aspecting an exalted planet"); tt(ctx, Space(ctx.iLM) + "which is placed in lagan and 9th house is located in 2nd/3rd house."); tt(ctx, ""); ctx.sYog_Forms[503] = "Y"; }
            if (ctx.iHsOfPlt[4] == 10 && ctx.iHsOfPlt[5] == 7 && ctx.iHsOfPlt[6] == 1 && ctx.iHsOfPlt[7] == 4) { tt(ctx, Space(ctx.iLM) + "DATA YOG (Maan Sagari"); tt(ctx, Space(ctx.iLM) + "     DATA yog is formed as Mangal is in 10th, Budh in 7th, Guru in"); tt(ctx, Space(ctx.iLM) + "1st and Shukar is placed in 4th house."); tt(ctx, ""); ctx.sYog_Forms[504] = "Y"; }

            // BUDH (551)
            if (st.SK[5] == 1 && (st.RU[5] == 1 || st.RA[5] == 1)) { tt(ctx, Space(ctx.iLM) + "BHADAR YOG"); tt(ctx, Space(ctx.iLM) + "    BHADAR yog is formed as Budh is placed in kender in its own/exalted"); tt(ctx, Space(ctx.iLM) + "rasi."); tt(ctx, ""); ctx.sYog_Forms[551] = "Y"; }

            // GURU (601..611)
            if (st.SK[6] == 1 && (st.RU[6] == 1 || st.RA[6] == 1)) { tt(ctx, Space(ctx.iLM) + "HANS YOG"); tt(ctx, Space(ctx.iLM) + "    HANS yog is formed as Guru is placed in kender in its own/exalted"); tt(ctx, Space(ctx.iLM) + "rasi."); tt(ctx, ""); ctx.sYog_Forms[601] = "Y"; }
            if (ctx.iHsOfPlt[6] == 1 && st.SK[5] == 1 && (st.DG[5, ctx.HL[9]] == 1 || st.DG[5, ctx.HL[11]] == 1 || ctx.iHsOfPlt[5] == ctx.iHsOfPlt[ctx.HL[9]] || ctx.iHsOfPlt[5] == ctx.iHsOfPlt[ctx.HL[11]])) { tt(ctx, Space(ctx.iLM) + "GAJPATI YOG"); tt(ctx, Space(ctx.iLM) + "    Guru is in lagan, Budh in kender is aspected by/conjoined with"); tt(ctx, Space(ctx.iLM) + "9th/11th lord, GAJ-PATI YOG is formed."); tt(ctx, ""); ctx.sYog_Forms[602] = "Y"; }
            if (ctx.iHsOfPlt[5] == ctx.iHsOfPlt[6] && (st.R[5] == 5 || st.R[5] == 9)) { tt(ctx, Space(ctx.iLM) + "RUDAR YOG"); tt(ctx, Space(ctx.iLM) + "    Strong Budh & Guru are conjoining in the KUNDLI, so RUDAR YOG is"); tt(ctx, Space(ctx.iLM) + "formed."); tt(ctx, ""); ctx.sYog_Forms[603] = "Y"; }
            if (ctx.iHsOfPlt[6] == 1 && st.SK[5] == 1 && st.DG[5, ctx.HL[9]] == 1) { tt(ctx, Space(ctx.iLM) + "PARVAT YOG (With Guru)"); tt(ctx, Space(ctx.iLM) + "    PARAVAT yog is formed as Guru is in lagan and Budh while placed in"); tt(ctx, Space(ctx.iLM) + "kender, is aspected by 9th lord."); tt(ctx, ""); ctx.sYog_Forms[604] = "Y"; }
            if (ctx.iHsOfPlt[6] == ctx.iHsOfPlt[7] && ctx.iHsOfPlt[6] == 2) { tt(ctx, Space(ctx.iLM) + "TARIT YOG"); tt(ctx, Space(ctx.iLM) + "    TARIT YOG is formed Guru & Shukar are conjoined in 2nd house."); tt(ctx, ""); ctx.sYog_Forms[605] = "Y"; }
            if (st.SK[6] == 1 && st.SK[7] == 1 && st.SK[ctx.HL[1]] == 1 && st.GB[ctx.HL[9]] == 1) { tt(ctx, Space(ctx.iLM) + "BHERI YOG"); tt(ctx, Space(ctx.iLM) + "    BHERI YOG is formed as Guru, Shukar, lagnesh are placed in kender"); tt(ctx, Space(ctx.iLM) + "and 9th lord is strong. (Parashari, Page 188n"); tt(ctx, ""); ctx.sYog_Forms[606] = "Y"; }

            X = st.GrTkGrSeGhr[5, ctx.HL[1]];
            Y = st.GrTkGrSeGhr[5, ctx.HL[10]];
            if (st.SK[6] == 1 && st.SK[7] == 1 && st.SK[ctx.HL[9]] == 1 && st.SK[ctx.HL[11]] == 1 && (X == 1 || X == 4 || X == 7 || X == 10 || Y == 1 || Y == 4 || Y == 7 || Y == 10)) { tt(ctx, Space(ctx.iLM) + "BRAHAM YOG"); tt(ctx, Space(ctx.iLM) + "    Guru & Shukar are in Kender, lords of 9th & 11th houses are in"); tt(ctx, Space(ctx.iLM) + "kender to both of them whereas lagnesh & 10th lord are placed in"); tt(ctx, Space(ctx.iLM) + "Kender to Budh.  So, BRAHAM YOG is formed."); tt(ctx, ""); ctx.sYog_Forms[607] = "Y"; }
            if (ctx.dPlt[6] > 240 && ctx.dPlt[6] < 254 && ctx.iHsOfPlt[ctx.HL[2]] == ctx.iHsOfPlt[6] && st.RU[ctx.HL[1]] == 1) { tt(ctx, Space(ctx.iLM) + "GAU YOG"); tt(ctx, Space(ctx.iLM) + "    Guru is in its Mooltrikon rasi and is conjunct with lord of 2nd"); tt(ctx, Space(ctx.iLM) + "house.  Lagnesh is posited in its Uchha rasi.  Therefore, GAU YOG"); tt(ctx, Space(ctx.iLM) + "forms."); tt(ctx, ""); ctx.sYog_Forms[608] = "Y"; }
            if (ctx.iHsOfPlt[6] == ctx.iHsOfPlt[7] && st.SK[6] == 1 && st.SK[8] == 1 && (st.LG == 1 || st.LG == 4 || st.LG == 7 || st.LG == 10)) { tt(ctx, Space(ctx.iLM) + "ANSHAVTAR YOG"); tt(ctx, Space(ctx.iLM) + "    ANSHAVTAR YOG is formed as conjunction of Guru & Shukar is falling"); tt(ctx, Space(ctx.iLM) + "in kender, lagan is occupied by Char rasi and Sani is in Kender."); tt(ctx, ""); ctx.sYog_Forms[609] = "Y"; }
            if (ctx.iHsOfPlt[ctx.HL[9]] == 3 && st.DG[ctx.HL[9], 6] == 1) { tt(ctx, Space(ctx.iLM) + "NAGENDER YOG"); tt(ctx, Space(ctx.iLM) + "    NAGENDER YOG is formed as Guru is aspecting the 9th lord which is"); tt(ctx, Space(ctx.iLM) + "located in 3rd house."); tt(ctx, ""); ctx.sYog_Forms[610] = "Y"; }
            if (ctx.iHsOfPlt[6] == 1 && st.SK[3] == 1 && st.GrTkGrSeGhr[9, 3] == 2 && st.GrTkGrSeGhr[2, 3] == 4 && ctx.iHsOfPlt[2] == ctx.iHsOfPlt[4]) { tt(ctx, Space(ctx.iLM) + "BUDH YOG"); tt(ctx, Space(ctx.iLM) + "    BUDH YOG is formed as Guru is in lagan, Som is in kender to Guru"); tt(ctx, Space(ctx.iLM) + "& Rahu is in 2nd to Som whereas conjunction of Ravi and Shukar fell"); tt(ctx, Space(ctx.iLM) + "in 4th house to Som."); tt(ctx, ""); ctx.sYog_Forms[611] = "Y"; }

            // SHUKAR (651..654)
            if (st.SK[7] == 1 && (st.RU[7] == 1 || st.RA[7] == 1)) { tt(ctx, Space(ctx.iLM) + "MALAVAYA YOG"); tt(ctx, Space(ctx.iLM) + "    MALAVAYA YOG is formed as Shukar is placed in kender while being"); tt(ctx, Space(ctx.iLM) + "located in its own/exalted sign."); tt(ctx, ""); ctx.sYog_Forms[651] = "Y"; }
            st.iA = st.GrTkGrSeGhr[2, 3];
            if ((st.GrTkGrSeGhr[7, 6] == 5 || st.GrTkGrSeGhr[7, 6] == 9) && st.GrTkGrSeGhr[3, 6] == 5 && (st.iA == 1 || st.iA == 4 || st.iA == 7 || st.iA == 10)) { tt(ctx, Space(ctx.iLM) + "MARUT YOG"); tt(ctx, Space(ctx.iLM) + "    MARUT YOG is formed as Guru is placed in trikon to Shukar,Som is"); tt(ctx, Space(ctx.iLM) + "in 5th to Guru whereas Ravi is in kender to Som."); tt(ctx, ""); ctx.sYog_Forms[652] = "Y"; }
            if (ctx.iHsOfPlt[7] == 2 && st.RS[7] != 0 && st.RN[7] != 0 && st.GB[ctx.HL[1]] == 1) { tt(ctx, Space(ctx.iLM) + "MANMAHENDER YOG"); tt(ctx, Space(ctx.iLM) + "    MANMAHENDER YOG is formed as Shukar is placed in 2nd house while it is not located in its Neech/shatru rasi and lagnesh is strong."); tt(ctx, ""); ctx.sYog_Forms[653] = "Y"; }
            X = ctx.HL[11]; Y = st.GrTkGrSeGhr[7, ctx.HL[1]];
            if (st.RU[X] == 1 && ctx.iHsOfPlt[7] == ctx.iHsOfPlt[X] && (Y == 1 || Y == 4 || Y == 7 || Y == 10)) { tt(ctx, Space(ctx.iLM) + "VIDYUT YOG"); tt(ctx, Space(ctx.iLM) + "     There is conjunction of Shukar and lord of  11th house ( which"); tt(ctx, Space(ctx.iLM) + "is in its Uchha rasi) in kender house from Lagnesh."); tt(ctx, ""); ctx.sYog_Forms[654] = "Y"; }

            // SHANI (701..704)
            if (st.SK[8] == 1 && (st.RU[8] == 1 || st.RA[8] == 1)) { tt(ctx, Space(ctx.iLM) + "SHASH YOG"); tt(ctx, Space(ctx.iLM) + "    SHASH YOG is formed as Sani is placed in kender while being"); tt(ctx, Space(ctx.iLM) + "located in its own/exalted sign."); tt(ctx, ""); ctx.sYog_Forms[701] = "Y"; }
            if ((st.SK[8] == 1 || st.sT[8] == 1) && (st.RU[8] == 1 || st.RA[8] == 1) && (st.DG[8, ctx.HL[10]] == 1 || ctx.iHsOfPlt[8] == ctx.iHsOfPlt[ctx.HL[10]])) { tt(ctx, Space(ctx.iLM) + "SURPATI YOG"); tt(ctx, Space(ctx.iLM) + "    SURPATI YOG is formed as lord of 10th house is aspecting/conjoining"); tt(ctx, Space(ctx.iLM) + "Sani which is placed in kender and is located in its own/exalted rasi."); tt(ctx, ""); ctx.sYog_Forms[702] = "Y"; }
            if (st.GB[8] == 1 && (st.SK[8] == 1 || st.sT[8] == 1) && (st.DG[8, ctx.HL[2]] == 1 || st.DG[8, ctx.HL[11]] == 1)) { tt(ctx, Space(ctx.iLM) + "PARVAT YOG"); tt(ctx, Space(ctx.iLM) + "    PARAVAT YOG is formed through Sani placed in exalted/own/mitar rasi"); tt(ctx, Space(ctx.iLM) + "which is located in kender and is aspected by 2nd/11th lord."); tt(ctx, ""); ctx.sYog_Forms[703] = "Y"; }
            if (ctx.iHsOfPlt[8] == 10 && st.GrTkGrSeGhr[6, ctx.HL[9]] == 9 && (st.GrTkGrSeGhr[3, ctx.HL[9]] == 5 || st.GrTkGrSeGhr[5, ctx.HL[9]] == 5 || st.GrTkGrSeGhr[7, ctx.HL[9]] == 5)) { tt(ctx, Space(ctx.iLM) + "KUMUT YOG"); tt(ctx, Space(ctx.iLM) + "    MUKUT YOG is formed as Sani is placed in 10th house, Guru is"); tt(ctx, Space(ctx.iLM) + "placed in 9th to 9th lord and a benefic planet occupies 9th house to"); tt(ctx, Space(ctx.iLM) + "Guru."); tt(ctx, ""); ctx.sYog_Forms[704] = "Y"; }

            // RAHU/KETU (751..756)
            st.iA = 0;
            for (Z = 2; Z <= 8; Z++) if (FNR(ctx.dPlt[9] - ctx.dPlt[Z], 360.0) < 180.0) st.iA += 1;
            if (st.iA == 0 || st.iA == 7)
            {
                tt(ctx, Space(ctx.iLM) + "KALSARAP YOG");
                tt(ctx, Space(ctx.iLM) + "     All the planets are placed on one side of Rahu and Ketu, hence");
                tt(ctx, Space(ctx.iLM) + "the yog forms.");
                tt(ctx, "");
                ctx.sYog_Forms[751] = "Y";
            }
            else
            {
                tt(ctx, Space(ctx.iLM) + "KALSARAP YOG DOES NOT FORM");
                tt(ctx, Space(ctx.iLM) + "     Whole of planets in Janam-Kundli are not placed on ");
                tt(ctx, Space(ctx.iLM) + "any one side of Rahu and Ketu, hence this yoga is not found in this Kundli.");
                tt(ctx, "");
                ctx.sYog_Forms[752] = "Y";
            }

            if (ctx.iHsOfPlt[9] == 5 && ctx.iHsOfPlt[3] == ctx.iHsOfPlt[4] && (ctx.iHsOfPlt[3] == 2 || ctx.iHsOfPlt[3] == 3))
            {
                tt(ctx, Space(ctx.iLM) + "SURPATI YOG");
                tt(ctx, Space(ctx.iLM) + "    SURPATI YOG is formed as Rahu is placed in 5th house and there is");
                tt(ctx, Space(ctx.iLM) + "a conjunction of Som & Mangal in 2nd/3rd house.");
                tt(ctx, "");
                ctx.sYog_Forms[753] = "Y";
            }

            st.iA = ctx.iHsOfPlt[3]; st.iB = ctx.iHsOfPlt[5]; C = ctx.iHsOfPlt[6]; D = ctx.iHsOfPlt[7]; X = ctx.iHsOfPlt[9];
            if ((X == 3 && (st.iA == 9 || st.iB == 9 || C == 7 || C == 9 || C == 11 || D == 9)) ||
                (X == 6 && (st.iA == 12 || st.iB == 12 || C == 10 || C == 12 || C == 2 || D == 12)) ||
                (X == 11 && (st.iA == 5 || st.iB == 5 || C == 3 || C == 5 || C == 7 || D == 5)))
            {
                tt(ctx, Space(ctx.iLM) + "RAHU KRITO ARISHAT BHANG  YOG");
                tt(ctx, Space(ctx.iLM) + "    RAHUKRITOARISTBHANG YOG is formed as it is placed in 3rd/6th/11th");
                tt(ctx, Space(ctx.iLM) + "house and is aspected by a benefic planet.");
                tt(ctx, "");
                ctx.sYog_Forms[754] = "Y";
            }

            if (ctx.iHsOfPlt[9] == 10 && ctx.iHsOfPlt[ctx.HL[10]] == 1 && ctx.iHsOfPlt[ctx.HL[1]] == 9)
            {
                tt(ctx, Space(ctx.iLM) + "CHAKAR YOG");
                tt(ctx, Space(ctx.iLM) + "     CHAKAR YOG is formed as Rahu is placed in 10th, 10th lord is in");
                tt(ctx, Space(ctx.iLM) + "1st and lagnesh is located in 9th house.");
                tt(ctx, "");
                ctx.sYog_Forms[755] = "Y";
            }

            st.iA = 0; X = st.R[ctx.HL[1]];
            if (ctx.iHsOfPlt[8] == 11 && ctx.iHsOfPlt[9] == 10 && st.DG[8, ctx.HL[9]] == 1) st.iA = 1;
            if ((st.R[2] == 7 && st.R[2] != st.R[ctx.HL[1]]) || (st.R[4] == 4 && st.R[4] != st.R[ctx.HL[1]]) || (st.R[8] == 1 && st.R[8] != st.R[ctx.HL[1]]))
            {
                tt(ctx, Space(ctx.iLM) + "DEVANS YOG");
                tt(ctx, Space(ctx.iLM) + "     Sani, in  11th  house, is aspected by lord of 9th  house, Rahu");
                tt(ctx, Space(ctx.iLM) + "being in 10th house, lagnesh is not conjoined with any planet loca-");
                tt(ctx, Space(ctx.iLM) + "ted in the sign of its debilitation.");
                tt(ctx, "");
                ctx.sYog_Forms[756] = "Y";
            }
        }

        public static void Manglik_Yoga(AstroContext ctx, GrammarState st)
        {
            string manglikCancellation = "";
            tt(ctx, "");
            tt(ctx, Space(ctx.iLM) + "MANGLIK VICHAR");
            tt(ctx, Space(ctx.iLM) + "==============");
            int h4 = ctx.iHsOfPlt[4];
            if (h4 != 1 && h4 != 4 && h4 != 7 && h4 != 8 && h4 != 12)
            {
                tt(ctx, Space(ctx.iLM) + "     Because Mangal is placed in house No. " + VbCStr(h4) + "from Lagan KUNDLI,");
                tt(ctx, Space(ctx.iLM) + "hence, there is NO MANGLIK YOG in this Janam KUNDLI.");
                return;
            }

            if (h4 == 1 && st.LG == 1) { tt(ctx, "     Though roughly,KUNDLI is MANGLIK from lagan KUNDLI yet due to the fact that"); tt(ctx, "Mangal is occupying 1st house and is placed in Mesh Rasi, therefore, Manglik yoga"); tt(ctx, "has been cancelled as per Saloka :-"); Salokas_for_Manglik_Bhang(ctx, 1650); manglikCancellation = "Y"; }
            if (h4 == 4 && st.LG == 5) { tt(ctx, "     Though,  roughly, KUNDLI is  MANGLIK from lagan KUNDLI yet, due to the fact"); tt(ctx, "that Mangal is occupying 4th house and is placed in VRISCHIKA  Rasi,  therefore,"); tt(ctx, "Manglik yoga has been cancelled as per Saloka :-"); Salokas_for_Manglik_Bhang(ctx, 1650); manglikCancellation = "Y"; }
            if (h4 == 7 && st.LG == 8) { tt(ctx, "     Though, roughly, KUNDLI is MANGLIK from lagan KUNDLI yet, due to the fact"); tt(ctx, "that Mangal is occupying 7th house and is placed in VRISH Rasi, therefore, "); tt(ctx, "Manglik yoga has been cancelled as per Saloka :-"); Salokas_for_Manglik_Bhang(ctx, 1650); manglikCancellation = "Y"; }
            if (h4 == 7 && st.LG == 4) { tt(ctx, "     Though, roughly, KUNDLI is MANGLIK from lagan KUNDLI yet, due to the fact"); tt(ctx, "that Mangal is occupying 7th house and is placed in MAKAR Rasi, therefore,"); tt(ctx, "Manglik yoga has been cancelled as per Saloka :-"); Salokas_for_Manglik_Bhang(ctx, 1830); manglikCancellation = "Y"; }
            if (h4 == 8 && st.LG == 4) { tt(ctx, "     Though, roughly, KUNDLI is MANGLIK from lagan KUNDLI yet, due to the fact"); tt(ctx, "that Mangal is occupying 8th house and is placed in KUMBH Rasi, therefore, Manglik"); tt(ctx, "yoga has been cancelled as per Saloka :-"); Salokas_for_Manglik_Bhang(ctx, 1650); manglikCancellation = "Y"; }
            if (h4 == 8 && st.LG == 9) { tt(ctx, "     Though, roughly, KUNDLI is MANGLIK from lagan KUNDLI yet, due to the fact"); tt(ctx, "that Mangal is occupying 8th  house  and is placed in NEECH Rasi, therefore,"); tt(ctx, "Manglik yoga has been cancelled as per Saloka :-"); Salokas_for_Manglik_Bhang(ctx, 1830); manglikCancellation = "Y"; }
            if (h4 == 12 && st.LG == 10) { tt(ctx, "     Though, roughly, KUNDLI is MANGLIK from lagan KUNDLI yet, due to the fact"); tt(ctx, "that Mangal is occupying 12th house and is placed in DHANU Rasi, therefore,"); tt(ctx, "Manglik yoga has been cancelled as per Saloka :-"); Salokas_for_Manglik_Bhang(ctx, 1650); manglikCancellation = "Y"; }
            if (h4 == 8 && (st.LG == 8 || st.LG == 11)) { tt(ctx, Space(ctx.iLM) + "     Though, roughly, KUNDLI is MANGLIK from lagan KUNDLI yet,due to"); tt(ctx, "the fact that Mangal is occupying 8th house and is placed in SATRU Rasi,therefore,"); tt(ctx, "Manglik yoga has been cancelled as per Saloka :-"); Salokas_for_Manglik_Bhang(ctx, 1710); Salokas_for_Manglik_Bhang(ctx, 1711); manglikCancellation = "Y"; }
            if (st.DG[4, 6] == 1) { tt(ctx, Space(ctx.iLM) + "     Though, roughly, KUNDLI is Manglik from Lagan KUNDLI yet  because"); tt(ctx, "Mangal is aspected by Guru(with full aspect),Manglik yoga has been cancelled as per"); tt(ctx, "Saloka :-"); Salokas_for_Manglik_Bhang(ctx, 1860); manglikCancellation = "Y"; }
            if (h4 == ctx.iHsOfPlt[9]) { tt(ctx, Space(ctx.iLM) + "     Though, roughly, KUNDLI is Manglik from Lagan KUNDLI yet because"); tt(ctx, "Mangal is  conjoined  with  Rahu , Manglik Yoga has been cancelled as per Saloka:-"); Salokas_for_Manglik_Bhang(ctx, 1860); manglikCancellation = "Y"; }
            if (ctx.iHsOfPlt[3] == 2 && ctx.iHsOfPlt[7] == 2) { tt(ctx, Space(ctx.iLM) + "      Though , roughly , KUNDLI  is Manglik  from  Lagan KUNDLI yet "); tt(ctx, "because there is  conjunction  of  Chander  and Shukar in  2nd house  therefore,"); tt(ctx, "Manglik Yoga has becausebeen cancelled as per Saloka :-"); Salokas_for_Manglik_Bhang(ctx, 1860); manglikCancellation = "Y"; }
            if (st.GB[6] == 1 && (ctx.iHsOfPlt[6] == 1 || ctx.iHsOfPlt[6] == 7)) { tt(ctx, Space(ctx.iLM) + "      Though,  roughly,  KUNDLI is  Manglik  from Lagan  KUNDLI yet"); tt(ctx, "because strong Guru (not placed in Neech / enemical Rasi) is occupying 1st / 7th"); tt(ctx, "house, Mangalik yoga has been cancelled as per Saloka :-"); Salokas_for_Manglik_Bhang(ctx, 1710); manglikCancellation = "Y"; }
            if (st.GB[7] == 1 && (ctx.iHsOfPlt[7] == 1 || ctx.iHsOfPlt[7] == 7)) { tt(ctx, Space(ctx.iLM) + "      Though, roughly, KUNDLI is  Manglik  from  Lagan  KUNDLI  yet"); tt(ctx, "because strong Shukar ( not placed in Neech/enemical Rasi ) is occupying 1st/7th"); tt(ctx, "house, Mangalik yoga has been cancelled as per Saloka :-"); Salokas_for_Manglik_Bhang(ctx, 1710); manglikCancellation = "Y"; }
            if ((ctx.iHsOfPlt[8] == 3 || ctx.iHsOfPlt[8] == 6 || ctx.iHsOfPlt[8] == 11) && (ctx.iHsOfPlt[9] == 3 || ctx.iHsOfPlt[9] == 6 || ctx.iHsOfPlt[9] == 11) && (ctx.iHsOfPlt[2] == 3 || ctx.iHsOfPlt[2] == 6 || ctx.iHsOfPlt[2] == 11) && (st.SK[3] == 1 || st.sT[3] == 1) && (st.SK[5] == 1 || st.sT[5] == 1) && (st.SK[6] == 1 || st.sT[6] == 1) && (st.SK[7] == 1 || st.sT[7] == 1)) { tt(ctx, Space(ctx.iLM) + "     Though, roughly, KUNDLI  is  Manglik  from  Lagan  KUNDLI  yet"); tt(ctx, "because  Shubh Grahas are occupying KENDER/TRIKONAS  where PAPIS  are  occupying"); tt(ctx, "3rd/6th/11th house of the KUNDLI, so,Manglik Yoga yoga has been cancelled as per"); tt(ctx, "Saloka :- "); Salokas_for_Manglik_Bhang(ctx, 1740); manglikCancellation = "Y"; }
            if (ctx.iVM[4] == 1) { tt(ctx, Space(ctx.iLM) + "     Though,  roughly,  KUNDLI is  Manglik  from  Lagan KUNDLI yet"); tt(ctx, "because Mangal is VAKRI, Manglik Yoga is cancelled as per Saloka:-"); Salokas_for_Manglik_Bhang(ctx, 1710); manglikCancellation = "Y"; }
            if (ctx.iUA[4] == 1) { tt(ctx, Space(ctx.iLM) + "     Though, roughly,  KUNDLI  is  Manglik  from  Lagan  KUNDLI yet"); tt(ctx, "because Mangal is ASTHA, Manglik Yoga has been cancelled as per Saloka :-"); Salokas_for_Manglik_Bhang(ctx, 1710); manglikCancellation = "Y"; }

            if (manglikCancellation == "Y")
            {
                tt(ctx, Space(ctx.iLM) + "     As a result,this native is slightly MANGLIK from Janam KUNDLI.");
            }
            else
            {
                tt(ctx, Space(ctx.iLM) + "     As a result,  since Mangal is  placed in  house No." + VbCStr(h4) + ",from  Lagan  KUNDLI,");
                tt(ctx, Space(ctx.iLM) + "hence, MANGLIK YOG is forming.  Almost  every  Salok has been studied but there");
                tt(ctx, Space(ctx.iLM) + "is no valid cancellation of MANGLIK YOGA.");
            }
        }

        private static string Salokas_for_Manglik_Bhang(AstroContext ctx, int iX)
        {
            switch (iX)
            {
                case 1650:
                    tt(ctx, "     SANI BHAUMO ATHVA KASCHIT PAPO VA TADRISHO BHAVET");
                    tt(ctx, "     TESHVEV   BHAVNESHVEV    BHAUMDOSH     VINASHKRIT");
                    break;
                case 1710:
                    tt(ctx, "     SABLE  GURAO BHRIGAO VA LAGNE LDYOONE APIVA ATHVA");
                    tt(ctx, "     VAKRINI NEECHARIGRIHE VAARKSTHEPI VA NA KUJ DOSHE");
                    break;
                case 1711:
                    tt(ctx, "     NEECH RASI GATE BHAUME SATRUKSHETRE GATE APIVA");
                    tt(ctx, "     KUJASTAMODBHAVO  DOSHO  KINCHIDAPI  NA VIDYATE");
                    break;
                case 1740:
                    tt(ctx, "     KENDER KANE SHUBHADAYE CHA TRISADAYE APYASADGRAHA");
                    tt(ctx, "     TATHA  BHAUMASYA   DOSHO  NA  MADAN  MADAPASTATHA");
                    tt(ctx, "     RASIMAITAR YADAYATI GANAIKAYAM VA YADA BHAVET");
                    tt(ctx, "     ATHVA   GUN   BAHULAYE  BHAUM DOSH NA VIDYATE");
                    break;
                case 1830:
                    tt(ctx, "     AJE  LAGNE  VYAYE  CHAPE  PATALE VRISCHIKE KUJE");
                    tt(ctx, "     DYOONE MRIGE KARKICHASTAU BHAUM DOSH NA VIDYATE");
                    break;
                case 1860:
                    tt(ctx, "     NA MANGALI CHANDER BHRIGU DVITEEYE,     NA MANGALI  PASYATI  YASYA  JEEVAH,     NA  MANGALI  KENDERGATE  CHA  RAHU,     NA  MANGALI   MANGAL   RAHU   YOGE");
                    break;
            }
            return "";
        }

        public static void Rashi_Gand_Astha_Vakri_Weak_etc(AstroContext ctx)
        {
            ctx.iLM = 10;
            PrintTopMargin6Rows(ctx);
            tt(ctx, Space(ctx.iLM) + "                       INTRODUCTORY OF " + ctx.sNativeName);
            tt(ctx, "");
            tt(ctx, Space(ctx.iLM) + "       Native took  birth on " + ctx.sBirthDt + " at " + ctx.sBirthTime + "  at " + ctx.sBirthPlace + ".");
            tt(ctx, "");
            tt(ctx, Space(ctx.iLM) + "Janam Kundali has been cast on above data and  results, as  envisaged by  our Rishis through");
            tt(ctx, "");
            tt(ctx, Space(ctx.iLM) + "texts are enumerated as follows:-");
            tt(ctx, "");
            tt(ctx, Space(ctx.iLM) + "       Rashi (as per Hindu Astrology) of the native is " + ctx.sNameLetter + ".  Rashi Name may");
            tt(ctx, "");
            tt(ctx, Space(ctx.iLM) + "begin from - " + ctx.sRashiNameFrom + ".");
            tt(ctx, "");
            tt(ctx, Space(ctx.iLM) + "       To be more precise, name should start from letters '" + ctx.sNameLetter + "'.");
            tt(ctx, "");
            tt(ctx, Space(ctx.iLM) + "       Nakshatar is " + ctx.sBirthNakNam + " (" + VbCStr(ctx.iBirthNakNum) + ") and Charan No. is " + VbCStr(ctx.iBirthNakCharan) + ". ");
            tt(ctx, "");

            if ((ctx.iBirthNakNum == 1 && ctx.iBirthNakCharan == 1) || (ctx.iBirthNakNum == 9 && (ctx.iBirthNakCharan == 2 || ctx.iBirthNakCharan == 3 || ctx.iBirthNakCharan == 4)) || (ctx.iBirthNakNum == 10 && (ctx.iBirthNakCharan == 1 || ctx.iBirthNakCharan == 2)) || (ctx.iBirthNakNum == 18) || (ctx.iBirthNakNum == 19) || (ctx.iBirthNakNum == 27 && ctx.iBirthNakCharan == 4))
            {
                tt(ctx, Space(ctx.iLM) + "      (As per Granth, 'Muhurat Chintamani' and others and as advocated by");
                tt(ctx, "");
                tt(ctx, Space(ctx.iLM) + "author of 'Martand Panchang' at Page No.80, birth is auspicious if it ");
                tt(ctx, "");
                tt(ctx, Space(ctx.iLM) + "happens to be either in 2nd/3rd/4th Charan of Ashwini, 4th Charan of");
                tt(ctx, "");
                tt(ctx, Space(ctx.iLM) + "Magha, 1st/2nd/3rd Charan of Revati.)");
                tt(ctx, "");
                tt(ctx, Space(ctx.iLM) + "       Native is Gandmool born. Merely whole Nakshatar has not been");
                tt(ctx, "");
                tt(ctx, Space(ctx.iLM) + "taken in to  account  rather  calculations  up  to Charan level are");
                tt(ctx, "");
                tt(ctx, Space(ctx.iLM) + "considered.");
                tt(ctx, "");
            }
            else
            {
                tt(ctx, Space(ctx.iLM) + "       Native is not Gandmool born.  Calculation has been performed");
                tt(ctx, "");
                tt(ctx, Space(ctx.iLM) + "upto Charan level.");
                tt(ctx, "");
                tt(ctx, "");
            }

            tt(ctx, Space(ctx.iLM) + "       Name of birth 'PAYA' is " + ctx.sPayaNam + ".");
            tt(ctx, "");
            tt(ctx, Space(ctx.iLM) + "       Sun sign (SAYAN SUN Rashi) of the native is " + ctx.sSunSignName + ".");

            ctx.Txt = "";
            if (ctx.iUA[4] == 1) ctx.Txt = "Mangal";
            if (ctx.iUA[5] == 1) ctx.Txt += " Budh";
            if (ctx.iUA[6] == 1) ctx.Txt += " Guru";
            if (ctx.iUA[7] == 1) ctx.Txt += " Shukar";
            if (ctx.iUA[8] == 1) ctx.Txt += " Shani";
            tt(ctx, "");
            tt(ctx, Space(ctx.iLM) + (ctx.Txt == "" ? "       Mangal, Budh, Guru, Shukar or Shani is not Astha in the Kundali." : "       ASTHA PLANET : " + ctx.Txt));

            ctx.Txt = "";
            if (ctx.iVM[4] == 1) ctx.Txt = "Mangal";
            if (ctx.iVM[5] == 1) ctx.Txt += " Budh";
            if (ctx.iVM[6] == 1) ctx.Txt += " Guru";
            if (ctx.iVM[7] == 1) ctx.Txt += " Shukar";
            if (ctx.iVM[8] == 1) ctx.Txt += " Shani";
            tt(ctx, "");
            tt(ctx, Space(ctx.iLM) + (ctx.Txt == "" ? "       Mangal, Budh, Guru, Shukar or Shani is not Vakri in the Kundali." : "       VAKRI PLANET : " + ctx.Txt));

            ctx.Txt = "";
            if (ctx.iGBPerc[2] < 33) ctx.Txt = "Suraj";
            if (ctx.iGBPerc[3] < 33) ctx.Txt += " Chander";
            if (ctx.iGBPerc[4] < 33) ctx.Txt += " Mangal";
            if (ctx.iGBPerc[5] < 33) ctx.Txt += " Budh";
            if (ctx.iGBPerc[6] < 33) ctx.Txt += " Guru";
            if (ctx.iGBPerc[7] < 33) ctx.Txt += " Shukar";
            if (ctx.iGBPerc[8] < 33) ctx.Txt += " Shani";
            tt(ctx, "");
            tt(ctx, Space(ctx.iLM) + (ctx.Txt == "" ? "       No planet is weak in the Kundali." : "       WEAK PLANET : " + ctx.Txt));
        }
    }
}
