using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    public sealed class MatchKoot
    {
        public string Name { get; set; } = string.Empty;
        public string Male { get; set; } = string.Empty;
        public string Female { get; set; } = string.Empty;
        public string General { get; set; } = string.Empty;
        public string Considering { get; set; } = string.Empty;
        public string DoshaGun { get; set; } = string.Empty;
        public string Dosha { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
    }

    public sealed class MatchFact
    {
        public string Label { get; set; } = string.Empty;
        public string Male { get; set; } = string.Empty;
        public string Female { get; set; } = string.Empty;
    }

    public sealed class MatchFinding
    {
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    public sealed class MatchSheet
    {
        public string MaleName { get; set; } = string.Empty;
        public string FemaleName { get; set; } = string.Empty;
        public string MaleDate { get; set; } = string.Empty;
        public string FemaleDate { get; set; } = string.Empty;
        public string MaleTime { get; set; } = string.Empty;
        public string FemaleTime { get; set; } = string.Empty;
        public string MalePlace { get; set; } = string.Empty;
        public string FemalePlace { get; set; } = string.Empty;
        public string GunGeneral { get; set; } = string.Empty;
        public string GunCancelled { get; set; } = string.Empty;
        public string GunScale { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string BoyChart { get; set; } = string.Empty;
        public string GirlChart { get; set; } = string.Empty;
        public bool SplitOk { get; set; }
        public List<MatchKoot> Koots { get; } = new List<MatchKoot>();
        public List<MatchFact> Facts { get; } = new List<MatchFact>();
        public List<MatchFinding> Findings { get; } = new List<MatchFinding>();

        public MatchFact Fact(string label)
        {
            foreach (var item in Facts)
                if (item.Label == label) return item;
            return null;
        }

        public string Finding(string label)
        {
            foreach (var item in Findings)
                if (item.Label == label) return item.Value;
            return string.Empty;
        }
    }

    public sealed class MatchLine
    {
        public string PersonName { get; set; } = string.Empty;
        public string BirthDate { get; set; } = string.Empty;
        public string BirthTime { get; set; } = string.Empty;
        public string Place { get; set; } = string.Empty;
        public string Display => $"{PersonName},{BirthDate},{BirthTime},{Place}";
    }

    public sealed class MatchMakingResult
    {
        public double TotalGunNormal { get; set; }
        public double TotalGunAfterCancellation { get; set; }
        public double[] KootNormal { get; } = new double[9]; // 1..8
        public double[] KootModified { get; } = new double[9]; // 1..8
        public bool MaleManglik { get; set; }
        public bool FemaleManglik { get; set; }
        public bool ManglikBhang { get; set; }
        public string GunVerdict { get; set; } = string.Empty;
        public string ManglikVerdict { get; set; } = string.Empty;
        public string ReportText { get; set; } = string.Empty;
        public MatchSheet Sheet { get; set; } = new MatchSheet();
    }

    /// <summary>
    /// Port of nMatch_Making.vb + MatchReport.vb + MatchFiles.vb + Print2Kundlies.
    /// </summary>
    public static class MatchMakingEngine
    {
        public static MatchMakingResult Calculate(
            BirthInput male,
            BirthInput female,
            AstroProviders providers = null,
            bool includeMarriageMuhurat = false,
            bool marriageRashiWise = false,
            bool marriageNoRashi = false,
            Func<DateTime> todayProvider = null)
        {
            if (male == null) throw new ArgumentNullException(nameof(male));
            if (female == null) throw new ArgumentNullException(nameof(female));

            var prov = providers ?? new AstroProviders();
            var ctx = new AstroContext(prov);
            if (todayProvider != null) ctx.TodayProvider = todayProvider;
            ctx.ApplyBirthInput(male);
            ActionPlanOrchestrator.InitControlPanelDefaults(ctx);
            ctx.iLM = 28;
            ctx.iLnl = 90;

            AstronomyFunctions.Basic_Astronomy_Calc(ctx);

            string sNativeName_M = ctx.sNativeName;
            string sBirthPlace_M = ctx.sBirthPlace;
            string sBirthDt_M = ctx.sBirthDt;
            string sBirthTime_M = ctx.sBirthTime;

            var dPlt_Male = new double[11];
            var dPltS_Male = new double[11];
            var iRasi_M = new int[11];
            var iHsOfPlt_M = new int[11];
            var iHsOfPltFrMoon_M = new int[11];
            var iUA_M = new int[9];
            var iVM_M = new int[9];

            for (int z = 1; z <= 10; z++)
            {
                dPlt_Male[z] = ctx.dPlt[z];
                dPltS_Male[z] = FNQ(ctx.dPlt[z]);
                iRasi_M[z] = VbCInt(FNTGR(dPltS_Male[z])) + 1;
                iHsOfPlt_M[z] = iFNR(iRasi_M[z] - iRasi_M[1], 12) + 1;
                iHsOfPltFrMoon_M[z] = iFNR(iRasi_M[z] - iRasi_M[3], 12) + 1;
                if (z >= 4 && z <= 8)
                {
                    iUA_M[z] = ctx.iUA[z];
                    iVM_M[z] = ctx.iVM[z];
                }
            }

            Hora_Sangya(ctx, ctx.dPlt[3]);
            string sNakshatarName_M = ctx.sAry[0];
            string sYoni_M = ctx.sAry[1];
            string sGana_M = ctx.sAry[2];
            string sNadi_M = ctx.sAry[3];
            string sYunja_M = ctx.sAry[4];
            string sRashiName_M = ctx.sAry[5];
            string sRashiPati_M = ctx.sAry[6];
            string sVaran_M = ctx.sAry[7];
            string sVashya_M = ctx.sAry[8];
            string sHansak_M = ctx.sAry[9];
            string sVargaName_M = ctx.sAry[12];
            Cal_Nak_N_Charan(ctx, ctx.dPlt[3]);
            int iNakNum_M = ctx.iAry[0];
            // Legacy nMatch_Making.vb lines 59, 100-101, 206, 351: local iNakCharan_M shadowed module iNakshatarCharan_M (= 0)
            int iNakCharan_M_Display = ctx.iAry[1];
            const int iNakshatarCharan_M = 0;
            int iRasiNum_M = VbCInt(FNTGR(dPltS_Male[3] + 1));

            // Female astronomy
            ctx.ApplyBirthInput(female);
            AstronomyFunctions.Basic_Astronomy_Calc(ctx);

            string sNativeName_F = ctx.sNativeName;
            string sBirthPlace_F = ctx.sBirthPlace;
            string sBirthDt_F = ctx.sBirthDt;
            string sBirthTime_F = ctx.sBirthTime;

            var dPlt_Fem = new double[11];
            var dPltS_Fem = new double[11];
            var iRasi_F = new int[11];
            var iHsOfPlt_F = new int[11];
            var iHsOfPltFrMoon_F = new int[11];
            var iUA_F = new int[9];
            var iVM_F = new int[9];

            for (int z = 1; z <= 10; z++)
            {
                dPlt_Fem[z] = ctx.dPlt[z];
                dPltS_Fem[z] = FNQ(dPlt_Fem[z]);
                if (z >= 4 && z <= 8)
                {
                    iUA_F[z] = ctx.iUA[z];
                    iVM_F[z] = ctx.iVM[z];
                }
                iRasi_F[z] = VbCInt(FNTGR(dPltS_Fem[z])) + 1;
                iHsOfPlt_F[z] = iFNR(iRasi_F[z] - iRasi_F[1], 12) + 1;
                iHsOfPltFrMoon_F[z] = iFNR(iRasi_F[z] - iRasi_F[3], 12) + 1;
            }

            Hora_Sangya(ctx, ctx.dPlt[3]);
            string sNakshatarName_F = ctx.sAry[0];
            string sYoni_F = ctx.sAry[1];
            string sGana_F = ctx.sAry[2];
            string sNadi_F = ctx.sAry[3];
            string sYunja_F = ctx.sAry[4];
            string sRashiName_F = ctx.sAry[5];
            string sRashiPati_F = ctx.sAry[6];
            string sVaran_F = ctx.sAry[7];
            string sVashya_F = ctx.sAry[8];
            string sHansak_F = ctx.sAry[9];
            string sVargaName_F = ctx.sAry[12];
            Cal_Nak_N_Charan(ctx, ctx.dPlt[3]);
            int iNakNum_F = ctx.iAry[0];
            int iNakshatarCharan_F = ctx.iAry[1];
            int iRasiNum_F = VbCInt(FNTGR(dPltS_Fem[3] + 1));

            int iLen = Math.Max(0, 45 - (ctx.sCompanyName ?? string.Empty).Length / 2);
            ctx.Tx = Space(iLen) + (ctx.sCompanyName ?? string.Empty);
            ctx.tt("                            *********************************");
            ctx.tt("                            *   M A T C H     M A K I N G   *");
            ctx.tt("     Astrological compatibility consideration is not only a mere  ancestral practice but");
            ctx.tt("is a way to get the knowledge regarding the nature, features, love and the social commu-");
            ctx.tt("nication features of the people. Unless & until a compatibility is found between the two");
            ctx.tt("persons they can't hold life long relationship happily.Since it is a very difficult task");
            ctx.tt("to get the accurate knowledge of the person's nature etc. before a marriage,  the proven");
            ctx.tt("science of Astrology can definitely help  the two lives a great deal.");
            ctx.tt(StrDup(ctx.iLnl, '-'));

            const int iSp1 = 16;
            const int iSp2 = 20;
            ctx.tt(Space(iSp1) + Ql("PARTICULAR", iSp2) + Ql(sNativeName_M, iSp2) + Ql(sNativeName_F, iSp2));
            var txt3 = new StringBuilder();
            for (int z = 1; z <= 15; z++)
            {
                string c0 = Fit(Choose(z, "DATE OF BIRTH", "TIME OF BIRTH", "PLACE OF BIRTH", "RASHI", "RASHIPATI", "VARNA", "VASYA", "HANSAK", "VARGA", "NAKSHATARA", "CHARAN", "YONI", "GANA", "NADI", "YUNJA"), iSp2);
                string c1 = Fit(Choose(z, sBirthDt_M, sBirthTime_M, sBirthPlace_M, sRashiName_M, sRashiPati_M, sVaran_M, sVashya_M, sHansak_M, sVargaName_M, sNakshatarName_M, iNakCharan_M_Display.ToString(CultureInfo.InvariantCulture), sYoni_M, sGana_M, sNadi_M, sYunja_M), iSp2);
                string c2 = Fit(Choose(z, sBirthDt_F, sBirthTime_F, sBirthPlace_F, sRashiName_F, sRashiPati_F, sVaran_F, sVashya_F, sHansak_F, sVargaName_F, sNakshatarName_F, iNakshatarCharan_F.ToString(CultureInfo.InvariantCulture), sYoni_F, sGana_F, sNadi_F, sYunja_F), iSp2);
                txt3.Append(Space(iSp1)).Append(c0).Append(c1).Append(c2);
                if (z < 15) txt3.Append('\r');
            }
            ctx.tt(txt3.ToString());

            ctx.Lag = iRasi_M[1]; ctx.Sun = iRasi_M[2]; ctx.Mon = iRasi_M[3]; ctx.Mar = iRasi_M[4]; ctx.Mer = iRasi_M[5];
            ctx.Jup = iRasi_M[6]; ctx.Ven = iRasi_M[7]; ctx.Sat = iRasi_M[8]; ctx.Rah = iRasi_M[9]; ctx.Ket = iRasi_M[10];
            ctx.Lag1 = iRasi_F[1]; ctx.Sun1 = iRasi_F[2]; ctx.Mon1 = iRasi_F[3]; ctx.Mar1 = iRasi_F[4]; ctx.Mer1 = iRasi_F[5];
            ctx.Jup1 = iRasi_F[6]; ctx.Ven1 = iRasi_F[7]; ctx.Sat1 = iRasi_F[8]; ctx.Rah1 = iRasi_F[9]; ctx.Ket1 = iRasi_F[10];

            ctx.tt("BOYs JANAM KUNDALI                                  GIRLs JANAM KUNDALI");
            ctx.tt(Print2Kundlies(ctx));
            ctx.tt(string.Empty);

            var res = new MatchMakingResult();

            // Tara & Bhakoot
            var sTaraName = new[] { "", "JANAM", "SAMPAT", "VIPAT", "KSHEM", "PRATYARI", "SADHAK", "VADH", "MAITAR", "ATIMAITAR" };
            int iTaraNum_F = iNakNum_M - iNakNum_F + 1;
            if (iTaraNum_F < 1) iTaraNum_F += 27;
            iTaraNum_F %= 9;
            if (iTaraNum_F == 0) iTaraNum_F = 9;

            int iTaraNum_M = iNakNum_F - iNakNum_M + 1;
            if (iTaraNum_M < 1) iTaraNum_M = (iTaraNum_M + 27) % 9;
            iTaraNum_M %= 9;
            if (iTaraNum_M == 0) iTaraNum_M = 9;

            int iBhakut = iFNR(iRasiNum_M - iRasiNum_F, 12) + 1;
            string sBhakoot = Choose(iBhakut, "SAMSAPTAK", "DVIRDVADAS", "TRAIKADAS", "TRAIKADAS", "CHATURDAS", "NAVPANCHAK", "SADASTAK", "SADASTAK", "SAMSAPTAK", "NAVPANCHAK", "CHATURDAS", "DVIRDVADAS");

            int iX = 1, iY = 1;
            if (iRasiNum_F > 4) iY = 2;
            if (iRasiNum_M > 4) iX = 2;
            if (iRasiNum_M > 8) iX = 3;
            if (iRasiNum_F > 8) iY = 3;
            ctx.iX = iX;
            ctx.iY = iY;
            int iCol = iRasiNum_M + iNakNum_M - iX;
            int iRow = iRasiNum_F + iNakNum_F - iY;
            string sGunStr = prov.MatchDet?.GetCell(iRow, iCol) ?? "00000000";
            if (sGunStr.Length < 8) sGunStr = sGunStr.PadRight(8, '0');

            // Navamsa Maitri (preserves nMatch_Making.vb lines 320-325 swap + self-compare)
            int iNavamsa_M = VbCInt(FNTGR((FNR(9.0 * ctx.dPlt[3], 360.0) / 30.0) + 1));
            int iNavamsa_F = VbCInt(FNTGR((FNR(9.0 * dPlt_Male[3], 360.0) / 30.0) + 1));
            string sRashish_Maitri_Nvms = Rashish_Matri(iNavamsa_M, iNavamsa_F);
            string sRashish_Maitri = Rashish_Matri(iRasiNum_F, iRasiNum_F);

            var dGunNrml = res.KootNormal;
            var dGunModi = res.KootModified;
            var sNadiParihar = new string[7];
            var sBhakutParihar = new string[5];
            var sGanaParihar = new string[2];
            var sRasisMatriParihar = new string[6];
            var sVasyaParihar = new string[2];
            var sYoniParihar = new string[2];
            var sVarnaParihar = new string[2];
            var sTaraParihar = new string[2];

            double dTot_Gun_Normal = 0;
            for (int z = 1; z <= 8; z++)
            {
                char ch = sGunStr[z - 1];
                double dX = ch == 'A' ? 0.5 : (ch == '9' ? 1.5 : VbVal(ch.ToString()));
                dGunModi[z] = dX;
                dGunNrml[z] = dX;
                dTot_Gun_Normal += dX;
            }

            // Parihars matching exact Select Case Z loop
            for (int z = 1; z <= 8; z++)
            {
                switch (z)
                {
                    case 8:
                        if (dGunNrml[8] == 0)
                        {
                            if (iNakNum_M == iNakNum_F && iNakshatarCharan_M != iNakshatarCharan_F)
                            {
                                dGunModi[8] = 4; sNadiParihar[1] = "Y";
                            }
                            if (iRasiNum_M == iRasiNum_F && iNakNum_M != iNakNum_F)
                            {
                                dGunModi[8] = 4; sNadiParihar[2] = "Y";
                            }
                            if (iNakNum_M == iNakNum_F && iRasiNum_M != iRasiNum_F)
                            {
                                dGunModi[8] = 4; sNadiParihar[3] = "Y";
                            }
                            if ((iNakshatarCharan_M == 1 && iNakshatarCharan_F != 4) ||
                                (iNakshatarCharan_M == 4 && iNakshatarCharan_F != 1) ||
                                (iNakshatarCharan_M == 2 && iNakshatarCharan_F != 3) ||
                                (iNakshatarCharan_M == 3 && iNakshatarCharan_F != 2))
                            {
                                dGunModi[8] = 4; sNadiParihar[4] = "Y";
                            }
                        }
                        break;
                    case 7:
                        if (dGunNrml[7] == 0 && (sRashish_Maitri == "YES" || sRashish_Maitri_Nvms == "YES") && dGunNrml[8] > 0)
                        {
                            dGunModi[7] = 3.5; sBhakutParihar[1] = "Y";
                        }
                        if (dGunNrml[7] == 0)
                        {
                            // Preserves nMatch_Making.vb line 396 self-compare & line 408 iRasiNum_F - iRasiNum_F
                            int iVarSeKanya = 0;
                            if (sBhakoot == "NAVPANCHAK")
                            {
                                iVarSeKanya = iRasiNum_F - iRasiNum_F;
                                if (iVarSeKanya < 1) iVarSeKanya += 12;
                                if (iVarSeKanya == 4) { dGunModi[7] = 3.5; sBhakutParihar[3] = "Y"; }
                            }
                            if (sBhakoot == "DVIRDVADAS")
                            {
                                if (iVarSeKanya == 11) { dGunModi[7] = 3.5; sBhakutParihar[4] = "Y"; }
                            }
                        }
                        break;
                    case 6:
                        if (dGunNrml[6] < 6 && (sRashish_Maitri == "YES" || sRashish_Maitri_Nvms == "YES"))
                        {
                            if (dGunNrml[6] == 0) dGunModi[6] = 3;
                            else if (dGunModi[6] == 1) dGunModi[6] = 4;
                            else if (dGunModi[6] == 5) dGunModi[6] = 6;
                            sGanaParihar[1] = "Y";
                        }
                        break;
                    case 5:
                        // nMatch_Making.vb line 442 checks If Z = 7 inside Case 5 (dead code)
                        break;
                    case 4:
                        if (dGunNrml[4] == 0 && (sRashish_Maitri == "YES" || sRashish_Maitri_Nvms == "YES"))
                        {
                            dGunModi[4] = 2; sYoniParihar[1] = "Y";
                        }
                        break;
                    case 3:
                        if (dGunNrml[3] == 0 && (sRashish_Maitri == "YES" || sRashish_Maitri_Nvms == "YES"))
                        {
                            dGunModi[3] = 1.5; sTaraParihar[1] = "Y";
                        }
                        break;
                    case 2:
                        if (dGunNrml[2] == 0 && (sRashish_Maitri == "YES" || sRashish_Maitri_Nvms == "YES"))
                        {
                            dGunModi[2] = 1; sVasyaParihar[1] = "Y";
                        }
                        break;
                    case 1:
                        if (dGunNrml[1] == 0 && (sRashish_Maitri == "YES" || sRashish_Maitri_Nvms == "YES"))
                        {
                            dGunModi[1] = 0.5; sVarnaParihar[1] = "Y";
                        }
                        break;
                }
            }

            var sFault_Koot = new string[9];
            for (int z = 1; z <= 8; z++) sFault_Koot[z] = dGunNrml[z] == 0 ? "Yes" : "No";
            double dTotGunPariharYukt = 0;
            for (int z = 1; z <= 8; z++) dTotGunPariharYukt += dGunModi[z];

            res.TotalGunNormal = dTot_Gun_Normal;
            res.TotalGunAfterCancellation = dTotGunPariharYukt;

            // Display 1st page
            ctx.tt(string.Empty);
            ctx.tt(Space(35) + "ASATA KOOT MILAN");
            ctx.tt(Space(35) + "================");
            ctx.tt(Space(12) + "NAME OF MALE  : " + Ql(sNativeName_M, 20) + Space(10) + "NAME OF FEMALE  : " + Ql(sNativeName_F, 20));
            ctx.tt(StrDup(ctx.iLnl, '-'));
            ctx.tt("NAME OF       MALE's     FEMALE's  MATCHING GUN   MATCHING GUN  TOTAL DOSHA    AREA OF");
            ctx.tt(" KOOT          KOOT        KOOT     (General)     (Considering   GUN present     LIFE ");
            ctx.tt("                                                   cancellations)                     ");
            ctx.tt("-------       ------     --------  ------------   -------------  ---  -----    -------");

            var kootSb = new StringBuilder();
            for (int z = 1; z <= 8; z++)
            {
                if (z > 1) kootSb.Append('\r');
                string cName = Fit(Choose(z, "VARAN", "VASAYA", "TARA", "YONI", "RASHIS MAITRI", "GANA", "BHAKOOT", "NADI"), 14);
                string cMale = Fit(Choose(z, sVaran_M, sVashya_M, sTaraName[iTaraNum_M], sYoni_M, sRashiPati_M, sGana_M, sBhakoot, sNadi_M), 11);
                string cFem = Fit(Choose(z, sVaran_F, sVashya_F, sTaraName[iTaraNum_F], sYoni_F, sRashiPati_F, sGana_F, sBhakoot, sNadi_F), 11);
                string cArea = Fit(Choose(z, "Work", "Dominance", "Destiny", "Mentality", "Compatibility", "Gun Level", "Love", "Health"), 13);
                string sx = FormatGun(dGunNrml[z]);
                string sy = FormatGun(dGunModi[z]);
                kootSb.Append(cName).Append(cMale).Append(cFem).Append(Qr(sx, 7)).Append(Qr(sy, 15))
                      .Append(Qr(z.ToString(CultureInfo.InvariantCulture), 10))
                      .Append(Ql(Space(3) + sFault_Koot[z], 10)).Append(cArea);
            }
            ctx.tt(kootSb.ToString());
            ctx.tt("                         --------  ------------   -------------  ---                   ");
            ctx.tt("                         GUN YOGA:" + Space(3) + Qr(FormatTotal(dTot_Gun_Normal), 6) + Space(9) + Qr(FormatTotal(dTotGunPariharYukt), 6) + Space(7) + "36");
            ctx.tt("                         --------  ------------   -------------  ---                   ");

            const string sPrefix = " Guna-Number in this compatibility result of this boy and this girl suggests";
            ctx.tt("GUNA MATCHING");
            EmitKootDescriptions(ctx, sPrefix, dGunNrml, sVaran_M, sVaran_F, sVashya_M, sVashya_F, sTaraName[iTaraNum_M], sTaraName[iTaraNum_F], sYoni_M, sYoni_F, sRashiPati_M, sRashiPati_F, sGana_M, sGana_F, sBhakoot, sNadi_M, sNadi_F);

            string sGun_Maitri;
            if (dTot_Gun_Normal > 15.5 && dTot_Gun_Normal < 18.0)
            {
                sGun_Maitri = "Marginal matching";
                ctx.tt("In this case, " + dTot_Gun_Normal + " gunas are  matching, hence this match is MARGINAL.");
            }
            else if (dTot_Gun_Normal <= 15.5)
            {
                sGun_Maitri = "Unsuitable";
                ctx.tt("In this case, only " + dTot_Gun_Normal + " gunas are matching,hence this match is not suitable");
            }
            else if (dTot_Gun_Normal >= 18.0)
            {
                sGun_Maitri = "Suitable";
                ctx.tt("In this case, " + dTot_Gun_Normal + " gunas are  matching, hence this match is suitable.");
            }
            else
            {
                sGun_Maitri = "Very Good matching";
                ctx.tt("In this case, " + dTot_Gun_Normal + " gunas are  matching, hence this  match is  excellent and");
                ctx.tt("has the power to cancel MANGLIK DOSH etc.");
            }
            res.GunVerdict = sGun_Maitri;

            // Manglik check + 20 cancellations
            string sManglik_Maitri = ManglikSection(ctx, res, iRasi_M, iHsOfPlt_M, iHsOfPltFrMoon_M, iVM_M, iUA_M,
                iRasi_F, iHsOfPlt_F, iVM_F, iUA_F, sRashish_Maitri, sRashish_Maitri_Nvms, sGana_M, sGana_F, dTot_Gun_Normal);
            res.ManglikVerdict = sManglik_Maitri;

            // Other Matching Terms
            ctx.tt(StrDup(ctx.iLnl, '='));
            string otherTitle = "OTHER MATCHING TERMS";
            ctx.tt(Space(45 - otherTitle.Length / 2) + otherTitle);

            string sVrg_Maitri = VaragaVichar(ctx, sVargaName_M, sVargaName_F, sRashish_Maitri);
            string sYunja_Matri = YunjaVichar(ctx, sYunja_M, sYunja_F, sRashish_Maitri, sRashish_Maitri_Nvms);
            string sHansak_Matri = HansakVichar(ctx, sHansak_M, sHansak_F, sRashish_Maitri, sRashish_Maitri_Nvms);
            RashiMatch(ctx, iRasiNum_M, iRasiNum_F);
            string sDin_Koot = DinVichar(ctx, iNakNum_M, iNakNum_F);
            string sMahendra_Maitri = MahenderVichar(ctx, iNakNum_M, iNakNum_F);
            string sIstri_Deeragh = IstriDeerghaVichar(ctx, iNakNum_M, iNakNum_F);
            VedhaVichar(ctx, sNakshatarName_M, sNakshatarName_F);
            string sVihaga_Maitri = VihagVichar(ctx, iNakNum_M, iNakNum_F);
            string sGender = IstriPurushVichar(ctx, iNakNum_M, iNakNum_F);
            string sNak_Gotra = GotraVivahVichar(ctx, dPlt_Male[3], ctx.dPlt[3], iNakNum_M, iNakNum_F, ctx.iX, ctx.iY);
            string sRajju_Maitri = RajjuVichar(ctx, iNakNum_M, iNakNum_F);
            AayaVayayaVichar(ctx, iNakNum_M, iNakNum_F);

            // Norms & Criteria, Deep Observation, Remedial Measures, Final Report
            EmitNormsAndDeepObservation(ctx, iNavamsa_M, iNavamsa_F, sRashish_Maitri, sRashish_Maitri_Nvms,
                sNadiParihar, sBhakutParihar, sGanaParihar, sRasisMatriParihar, sYoniParihar, sTaraParihar, sVasyaParihar, sVarnaParihar,
                dGunNrml, dGunModi, sManglik_Maitri);

            ctx.tt(StrDup(ctx.iLnl, '='));
            string finalTitle = "FINAL REPORT";
            ctx.tt(Space(45 - finalTitle.Length / 2) + finalTitle);
            ctx.tt("     Though this program is developed keeping in view the gist of knowledge from ancient ");
            ctx.tt("Shastras  yet  Birth-Kundli  should  be judged personally  by a  seasoned astrologer for");
            ctx.tt("accurate results. Computer program is an aid but we should remember that it is developed");
            ctx.tt("by human beings and it can never replace human aspect i.e.");
            ctx.tt(" 1.Mangal should be judged alongwith other malefic planets with respect to Chalit-Chakra");
            ctx.tt(" 2.The 7th house and lord of 7th house should be considered carefully.");
            ctx.tt(" 3.Similarly, 5th, 2nd house and over fortune fortune should be matched.");
            ctx.tt("Astrologer with pregmatic and real knowledge shall be able to give  proper advice.");
            ctx.tt("DAMPATYOSCH MANO-ANAYO-ANYAM SOOKTISCH SHUBHADA VISESHATAH PROKTA");
            ctx.tt("PANI-GRAHANAM     NRINAM     ATI-ARTHAM     CHINTNEEYAM     SAYAT (Prasna Marg,C23,S61,P428)");
            ctx.tt("YASYAM  MANAS-SMASAKTAM  TAMEV  VIVAD  BUDHAH");
            ctx.tt("SARVA-ANUGUNAY BHANGE-API MANO-ANUGUNTA-ADHIKA (Prasna Marg,C23,S62,P428)");
            ctx.tt("Anyhow results as can be computerised, as much as possible, are as under:-");

            const int iSp = 20;
            const int iLM = 5;
            ctx.tt(Space(iLM) + Ql("GUN match", iSp) + Ql(sGun_Maitri, iSp) + Ql("MANGLIK match", iSp) + sManglik_Maitri);
            ctx.tt(Space(iLM) + Ql("DIN match", iSp) + Ql(sDin_Koot, iSp) + Ql("MAHENDRA match", iSp) + sMahendra_Maitri);
            ctx.tt(Space(iLM) + Ql("ISTRI-DEERAGH match", iSp) + Ql(sIstri_Deeragh, iSp) + Ql("RAJJU match", iSp) + sRajju_Maitri);
            ctx.tt(Space(iLM) + Ql("VARGA match", iSp) + Ql(sVrg_Maitri, iSp) + Ql("YUNJA match", iSp) + sYunja_Matri);
            ctx.tt(Space(iLM) + Ql("VIHAGA match", iSp) + Ql(sVihaga_Maitri, iSp) + Ql("HANSAK match", iSp) + sHansak_Matri);
            ctx.tt(Space(iLM) + Ql("GENDER match", iSp) + Ql(sGender, iSp) + Ql("NAKSATRA match", iSp) + sNak_Gotra);

            if (includeMarriageMuhurat)
            {
                MuhuratKaalEngine.Marriage_Muhuratas(ctx, iRasiNum_M, iRasiNum_F, iRasi_M[3], iRasi_F[3], marriageRashiWise, marriageNoRashi);
            }

            res.ReportText = ctx.Tx;
            res.Sheet = MatchReportReader.Read(ctx.Tx);
            return res;
        }

        public static string Print2Kundlies(AstroContext ctx)
        {
            int iSp = ctx.iKundaliTabSetting == 0 ? 7 : ctx.iKundaliTabSetting;
            var DH = new int[13];
            var DH1 = new int[13];
            var sPltPos = new string[13, 13];
            var sPltPos1 = new string[13, 13];
            int lag = ctx.Lag, lag1 = ctx.Lag1;

            for (int iHs = 1; iHs <= 12; iHs++)
            {
                DH[iHs] = lag;
                DH1[iHs] = lag1;
                int iRsi = 0, iRsi1 = 0;
                void Put(int p, string code) { if (p == lag) sPltPos[iHs, ++iRsi] = code; }
                void Put1(int p, string code) { if (p == lag1) sPltPos1[iHs, ++iRsi1] = code; }

                Put(ctx.Sun, "SUR"); Put1(ctx.Sun1, "SUR");
                Put(ctx.Mon, "CHA"); Put1(ctx.Mon1, "CHA");
                Put(ctx.Mar, "MGL"); Put1(ctx.Mar1, "MGL");
                Put(ctx.Mer, "BUD"); Put1(ctx.Mer1, "BUD");
                Put(ctx.Jup, "GUR"); Put1(ctx.Jup1, "GUR");
                Put(ctx.Ven, "SUK"); Put1(ctx.Ven1, "SUK");
                Put(ctx.Sat, "SAN"); Put1(ctx.Sat1, "SAN");
                Put(ctx.Rah, "RAH"); Put1(ctx.Rah1, "RAH");
                Put(ctx.Ket, "KET"); Put1(ctx.Ket1, "KET");

                if (lag == 12) lag = 0;
                if (lag1 == 12) lag1 = 0;
                for (int k = iRsi + 1; k <= 9; k++) sPltPos[iHs, k] = "   ";
                for (int k = iRsi1 + 1; k <= 9; k++) sPltPos1[iHs, k] = "   ";
                lag++; lag1++;
            }

            var sRsiNum = new string[13];
            var sRsiNum1 = new string[13];
            for (int z = 1; z <= 12; z++)
            {
                string r0 = "  " + DH[z].ToString(CultureInfo.InvariantCulture);
                sRsiNum[z] = r0.Substring(r0.Length - 2);
                string r1 = "  " + DH1[z].ToString(CultureInfo.InvariantCulture);
                sRsiNum1[z] = r1.Substring(r1.Length - 2);
            }

            var sb = new StringBuilder();
            string border = StrDup(61, '#') + Space(2) + StrDup(61, '#');
            sb.Append(border);

            void Row(Func<string[,], string[], string> half)
            {
                sb.Append('\r').Append(half(sPltPos, sRsiNum)).Append(Space(2)).Append(half(sPltPos1, sRsiNum1));
            }

            Row((p, r) => "#" + Space(1) + "###" + Space(3) + p[2, 8] + Space(1) + p[2, 4] + Space(1) + p[2, 5] + Space(1) + p[2, 7] + Space(3) + "###" + Space(3) + "###" + Space(3) + p[12, 8] + Space(1) + p[12, 4] + Space(1) + p[12, 5] + Space(1) + p[12, 7] + Space(3) + "###" + Space(1) + "#");
            Row((p, r) => "#" + Space(4) + "###" + Space(2) + p[2, 2] + Space(1) + p[2, 1] + Space(1) + p[2, 3] + Space(2) + "###" + Space(9) + "###" + Space(2) + p[12, 2] + Space(1) + p[12, 1] + Space(1) + p[12, 3] + Space(2) + "###" + Space(4) + "#");
            Row((p, r) => "#" + Space(1) + p[3, 8] + Space(3) + "###" + Space(1) + p[2, 6] + Space(1) + r[2] + Space(2) + "###" + Space(15) + "###" + Space(2) + r[12] + Space(1) + p[12, 6] + Space(1) + "###" + Space(7) + "#");
            Row((p, r) => "#" + Space(1) + p[3, 2] + Space(1) + p[3, 6] + Space(2) + "###" + Space(3) + "###" + Space(9) + "LAG" + Space(9) + "###" + Space(3) + "###" + Space(2) + p[11, 6] + Space(1) + p[11, 2] + Space(1) + "#");
            Row((p, r) => "#" + Space(1) + p[3, 3] + Space(1) + p[3, 1] + Space(1) + p[3, 7] + Space(1) + "###" + Space(6) + p[1, 5] + Space(1) + p[1, 1] + Space(1) + p[1, 2] + Space(1) + p[1, 6] + Space(6) + "###" + Space(1) + p[11, 5] + Space(1) + p[11, 1] + Space(1) + p[11, 4] + Space(1) + "#");
            Row((p, r) => "#" + Space(1) + p[3, 4] + Space(1) + p[3, 5] + Space(2) + "###" + Space(3) + "###" + Space(3) + p[1, 7] + Space(1) + p[1, 3] + Space(1) + p[1, 4] + Space(1) + p[1, 8] + Space(3) + "###" + Space(3) + "###" + Space(2) + p[11, 7] + Space(1) + p[11, 3] + Space(1) + "#");
            Row((p, r) => "#" + Space(1) + r[3] + Space(4) + "###" + Space(9) + "###" + Space(6) + r[1] + Space(7) + "###" + Space(9) + "###" + Space(1) + p[11, 8] + r[11] + Space(1) + "#");
            Row((p, r) => "#" + Space(4) + "###" + Space(3) + p[4, 5] + Space(2) + p[4, 6] + Space(4) + "###" + Space(9) + "###" + Space(4) + p[10, 7] + Space(2) + p[10, 8] + Space(3) + "###" + Space(4) + "#");
            Row((p, r) => "#" + Space(1) + "###" + Space(6) + p[4, 2] + Space(2) + p[4, 3] + Space(7) + "###" + Space(3) + "###" + Space(7) + p[10, 3] + Space(2) + p[10, 4] + Space(6) + "###" + Space(1) + "#");
            Row((p, r) => "##" + Space(9) + p[4, 1] + Space(2) + p[4, 4] + Space(3) + r[4] + Space(5) + "###" + Space(4) + r[10] + Space(4) + p[10, 1] + Space(2) + p[10, 2] + Space(9) + "##");
            Row((p, r) => "#" + Space(1) + "###" + Space(6) + p[4, 7] + Space(2) + p[4, 8] + Space(7) + "###" + Space(3) + "###" + Space(7) + p[10, 5] + Space(2) + p[10, 6] + Space(6) + "###" + Space(1) + "#");
            Row((p, r) => "#" + Space(4) + "###" + Space(15) + "###" + Space(3) + r[7] + Space(4) + "###" + Space(15) + "###" + Space(4) + "#");
            Row((p, r) => "#" + Space(1) + r[5] + Space(4) + "###" + Space(9) + "###" + Space(15) + "###" + Space(9) + "###" + Space(4) + r[9] + Space(1) + "#");
            Row((p, r) => "#" + Space(1) + p[5, 3] + Space(1) + p[5, 2] + Space(2) + "###" + Space(3) + "###" + Space(7) + p[7, 4] + Space(1) + p[7, 5] + Space(7) + "###" + Space(3) + "###" + Space(2) + p[9, 3] + Space(1) + p[9, 2] + Space(1) + "#");
            Row((p, r) => "#" + Space(1) + p[5, 4] + Space(1) + p[5, 1] + Space(1) + p[5, 7] + Space(1) + "###" + Space(6) + p[7, 2] + Space(1) + p[7, 1] + Space(1) + p[7, 3] + Space(1) + p[7, 6] + Space(6) + "###" + Space(1) + p[9, 4] + Space(1) + p[9, 1] + Space(1) + p[9, 5] + Space(1) + "#");
            Row((p, r) => "#" + Space(1) + p[5, 5] + Space(1) + p[5, 6] + Space(2) + "###" + Space(3) + "###" + Space(7) + p[7, 7] + Space(1) + p[7, 8] + Space(7) + "###" + Space(3) + "###" + Space(2) + p[9, 6] + Space(1) + p[9, 7] + Space(1) + "#");
            Row((p, r) => "#" + Space(1) + p[5, 8] + Space(3) + "###" + Space(1) + p[6, 1] + Space(1) + r[6] + Space(2) + "###" + Space(15) + "###" + Space(1) + r[8] + Space(1) + p[8, 1] + Space(2) + "###" + Space(3) + p[9, 8] + Space(1) + "#");
            Row((p, r) => "#" + Space(4) + "###" + Space(1) + p[6, 4] + Space(1) + p[6, 2] + Space(1) + p[6, 3] + Space(3) + "###" + Space(9) + "###" + Space(2) + p[8, 4] + Space(1) + p[8, 2] + Space(1) + p[8, 3] + Space(2) + "###" + Space(4) + "#");
            Row((p, r) => "#" + Space(1) + "###" + Space(3) + p[6, 5] + Space(1) + p[6, 6] + Space(1) + p[6, 7] + Space(1) + p[6, 8] + Space(3) + "###" + Space(3) + "###" + Space(3) + p[8, 5] + Space(1) + p[8, 6] + Space(1) + p[8, 7] + Space(1) + p[8, 8] + Space(3) + "###" + Space(1) + "#");

            sb.Append('\r').Append(border);
            _ = iSp;
            return sb.ToString();
        }

        private static string ManglikSection(
            AstroContext ctx, MatchMakingResult res,
            int[] iRasi_M, int[] iHsOfPlt_M, int[] iHsOfPltFrMoon_M, int[] iVM_M, int[] iUA_M,
            int[] iRasi_F, int[] iHsOfPlt_F, int[] iVM_F, int[] iUA_F,
            string sRashish_Maitri, string sRashish_Maitri_Nvms, string sGana_M, string sGana_F, double dTot_Gun_Normal)
        {
            bool mM = iHsOfPlt_M[4] == 1 || iHsOfPlt_M[4] == 4 || iHsOfPlt_M[4] == 7 || iHsOfPlt_M[4] == 8 || iHsOfPlt_M[4] == 12;
            bool fM = iHsOfPlt_F[4] == 1 || iHsOfPlt_F[4] == 4 || iHsOfPlt_F[4] == 7 || iHsOfPlt_F[4] == 8 || iHsOfPlt_F[4] == 12;
            res.MaleManglik = mM;
            res.FemaleManglik = fM;

            ctx.tt(StrDup(ctx.iLnl, '='));
            string t = "MANGLIK MATCHING";
            ctx.tt(Space(45 - t.Length / 2) + t);

            if (mM && fM)
            {
                ctx.tt("     Both the candidates (male as well as the female) are MANGLIK, hence  astrologically");
                ctx.tt("matching is OK Manglikwise.");
                return "Suitable";
            }
            if (!mM && !fM)
            {
                ctx.tt("     Both the candidates (the male as well as the female)  are  NON-MANGLIK.  Therefore,");
                ctx.tt("this match is quite suitable MANGLIKwise.");
                return "Suitable";
            }

            // Legacy nMatch_Making.vb line 1040 checks iHsOfPltFrMoon_M(4) for both cases
            bool chnM = iHsOfPltFrMoon_M[4] == 1 || iHsOfPltFrMoon_M[4] == 4 || iHsOfPltFrMoon_M[4] == 7 || iHsOfPltFrMoon_M[4] == 8 || iHsOfPltFrMoon_M[4] == 12;
            bool bhang;
            if (mM)
            {
                ctx.tt("BOY's KUNDLI BEING DISCUSSED");
                bhang = RunManglikBhangRules(ctx, "The boy", " the girl ", chnM, sRashish_Maitri, sRashish_Maitri_Nvms, sGana_M, sGana_F, dTot_Gun_Normal, iRasi_M, iHsOfPlt_M, iVM_M, iUA_M);
            }
            else
            {
                ctx.tt("GIRL's KUNDLI BEING DISCUSSED");
                bhang = RunManglikBhangRules(ctx, "The girl", " the boy ", chnM, sRashish_Maitri, sRashish_Maitri_Nvms, sGana_M, sGana_F, dTot_Gun_Normal, iRasi_F, iHsOfPlt_F, iVM_F, iUA_F);
            }

            res.ManglikBhang = bhang;
            return bhang ? "Neutral (by cancellation of Dosha)" : "Unsuitable";
        }

        private static bool RunManglikBhangRules(
            AstroContext ctx, string sNativeMF, string sSpouse, bool sChnManglik,
            string sRashish_Maitri, string sRashish_Maitri_Nvms, string sGana_M, string sGana_F, double dTot_Gun_Normal,
            int[] iRasi, int[] iHsOfPlt, int[] iVM, int[] iUA)
        {
            int iChk = 0;

            if (sChnManglik)
            {
                ctx.tt("     Though the " + sNativeMF + " is MANGLIK from lagan  KUNDLI  whereas  " + sSpouse + " is MANGLIK from");
                ctx.tt("Chander KUNDLI, so this match is suitable as per SALOK :-");
                ctx.tt("     UKATSTHANESU  CHANDRACH   GANYET   PAPKHECHRAN");
                ctx.tt("     PAPADHIKAYE VARE SRESTHAM VIVAHAM PRAVDED BUDH (Brihad Jyotish Sar,P58)");
                iChk++;
            }
            if ((sRashish_Maitri == "YES" || sRashish_Maitri_Nvms == "YES") && sGana_M == sGana_F)
            {
                ctx.tt("     Though " + sNativeMF + "  is MANGLIK and " + sSpouse + " is not manglik from lagan  KUNDLI,yet because");
                ctx.tt("there is RASHISH-MAITRI & GANA-MAITRI this match is suitable as per below  noted SALOK:-");
                ctx.tt("     RASHI MAITARAM YADAYATI GANAIKAYAM VA YADA BHAVET");
                ctx.tt("     ATHVA   GUN   BAHULAYE   BHAUM  DOSHO  NA VIDYATE - Muhurta Deepak");
                iChk++;
            }
            if (dTot_Gun_Normal >= 30)
            {
                ctx.tt("     Though " + sNativeMF + "  is MANGLIK and " + sSpouse + " is not manglik from lagan KUNDLI, yet because");
                ctx.tt("there is excellent matching of GUNAS this match is suitable as per below noted SALOK:-");
                ctx.tt("     RASHI MAITAR YADAYATI GANAIKAYAM VA YADA BHAVET");
                ctx.tt("     ATHVA   GUN   BAHULAYE  BHAUM DOSH NA VIDYATE");
                iChk++;
            }

            var papaTxt = new StringBuilder();
            for (int z = 2; z <= 10; z++)
            {
                if (z == 2 || z == 8 || z == 9 || z == 10)
                {
                    int h = iHsOfPlt[z];
                    if (h == 1 || h == 4 || h == 7 || h == 8 || h == 12)
                        papaTxt.Append(' ').Append(Choose(z, "", "Surya", "Chandrma", "Mangal", "Budh", "Guru", "Shukar", "Sani", "Rahu", "Ketu"));
                }
            }
            if (papaTxt.Length > 0)
            {
                ctx.tt("     Though  " + sNativeMF + "  is  MANGLIK  and  " + sSpouse + " is not manglik yet because PAPA GRAHAS " + papaTxt + " is/are placed  either in 1st or 4th or 7th or 8th or 12th houses, this match is suitable as per SALOKAS:-");
                ctx.tt("1.BHAUM TULYO YADA BHAUMO PAPO VA  TADRISHO  BHAVET");
                ctx.tt("  VAR-VADHVORMITHASTATRA  BHAUM  DOSHO  NA  VIDYATE(Brihad Jyotish Sar,P58)");
                ctx.tt("2.SANI BHAUMO ATHVA KASCHIT PAPO VA TADRISHO BHAVET");
                ctx.tt("  TESHVEV   BHAVNESHVEV     BHAUMDOSH    VINASHKRIT - Phalit Sangrah, Anyeapi");
                ctx.tt("3.BHAUMEN SADRISHO BHAUMAH PAPO VA TADRISHO BHAVET, VIVAHA SHUBHADAH PROKATSCHIRAYU PUTRAPAUTRADAH");
                ctx.tt("4.YAMITRE CH SADA SAURI LAGNE VA HIBUKE TATHA, ASHTAME DVADSHO CHAIV BHAUMDOSHO NA VIDYATE");
                iChk++;
            }

            // Rule 5 (nMatch_Making.vb line 1126 checks iRasi(1) == 1)
            if (iHsOfPlt[4] == 1 && iRasi[1] == 1)
            {
                ctx.tt("     Though, roughly, " + sNativeMF + "'s kundali is MANGLIK from lagan KUNDALI yet, due to");
                ctx.tt("Mangal is occupying 1st house and is placed in Mesh Rasi, therefore,  Manglik  yoga  has");
                ctx.tt("been cancelled as per Saloka :-");
                ctx.tt("     AJE  LAGNE  VYAYE CHAPE PATALE VRISCHIKE SATHITE");
                ctx.tt("     VRISHE JAYA GHATE RANDHRE, BHAUMDOSHO NA VIDYATE");
                iChk++;
            }
            if (iHsOfPlt[4] == 4 && iRasi[4] == 8) { iChk++; EmitAjeSalok(ctx, sNativeMF, "4th", "VRISCHIKA"); }
            if (iHsOfPlt[4] == 7 && iRasi[4] == 2) { iChk++; EmitAjeSalok(ctx, sNativeMF, "7th", "VRISH"); }
            if (iHsOfPlt[4] == 7 && iRasi[4] == 10) { iChk++; EmitAjeSalok(ctx, sNativeMF, "7th", "MAKAR"); }
            if (iHsOfPlt[4] == 8 && iRasi[4] == 11) { iChk++; EmitAjeSalok(ctx, sNativeMF, "8th", "KUMBH"); }
            if (iHsOfPlt[4] == 8 && iRasi[4] == 4) { iChk++; EmitAjeSalok(ctx, sNativeMF, "8th", "NEECH"); }
            if (iHsOfPlt[4] == 12 && iRasi[4] == 9) { iChk++; EmitAjeSalok(ctx, sNativeMF, "12th", "DHANU"); }
            if (iHsOfPlt[4] == 8 && (iRasi[4] == 3 || iRasi[4] == 6)) { iChk++; EmitAjeSalok(ctx, sNativeMF, "8th", "SATRU"); }

            int jupAsp = iFNR(iHsOfPlt[4] - iHsOfPlt[6], 12) + 1;
            ctx.iX = jupAsp;
            if (jupAsp == 5 || jupAsp == 7 || jupAsp == 9)
            {
                ctx.tt("     Though, roughly, " + sNativeMF + "'s KUNDLI is Manglik from Lagan  KUNDLI yet as Mangal");
                ctx.tt("is aspected by Guru (with full aspect), Manglik yoga has been cancelled as per Saloka :-");
                iChk++;
            }
            if (iHsOfPlt[4] == iHsOfPlt[9])
            {
                ctx.tt("     Though, roughly, " + sNativeMF + "'s KUNDLI  is  Manglik from Lagan  KUNDLI  yet");
                ctx.tt("because  Mangal is conjoined with Rahu, Manglik Yoga has been cancelled as per Saloka :-");
                iChk++;
            }
            if (iHsOfPlt[3] == 2 && iHsOfPlt[7] == 2)
            {
                ctx.tt("     Though, roughly, " + sNativeMF + "'s KUNDLI is Manglik from Lagan KUNDLI yet because there is");
                ctx.tt("conjunction of Chander and Shukar in 2nd house therefore, Manglik  Yoga  has  been cancelled as");
                ctx.tt("per Saloka :-");
                iChk++;
            }
            if (!(iRasi[6] == 10 || iRasi[6] == 2 || iRasi[6] == 7 || iRasi[6] == 3 || iRasi[6] == 6) && (iHsOfPlt[6] == 1 || iHsOfPlt[6] == 7))
            {
                ctx.tt("     Though, roughly, " + sNativeMF + "'s KUNDLI is Manglik from Lagan KUNDLI yet because)");
                ctx.tt("strong Guru (not placed in Neech/enemical Rasi) is occupying 1st/7th  house, Mangalik yoga");
                ctx.tt("has been cancelled as per Saloka :-");
                iChk++;
            }
            if (!(iHsOfPlt[7] == 6 || iHsOfPlt[7] == 4 || iHsOfPlt[7] == 5) && (iHsOfPlt[7] == 1 || iHsOfPlt[7] == 7))
            {
                ctx.tt("     Though, roughly, " + sNativeMF + "'s KUNDLI is Manglik from Lagan KUNDLI yet");
                ctx.tt("because  strong  Shukar (not placed in Neech/enemical Rasi) is occupying 1st/7th house,");
                ctx.tt(" Mangalik yoga has been cancelled as per Saloka :-");
                iChk++;
            }
            if ((iHsOfPlt[2] == 3 || iHsOfPlt[2] == 6 || iHsOfPlt[2] == 11) &&
                (iHsOfPlt[8] == 3 || iHsOfPlt[8] == 6 || iHsOfPlt[8] == 11) &&
                (iHsOfPlt[9] == 3 || iHsOfPlt[9] == 6 || iHsOfPlt[9] == 11) &&
                IsKendraTrikona(iHsOfPlt[3]) && IsKendraTrikona(iHsOfPlt[5]) && IsKendraTrikona(iHsOfPlt[6]) && IsKendraTrikona(iHsOfPlt[7]))
            {
                ctx.tt("     Though, roughly, " + sNativeMF + "'s KUNDLI is Manglik from Lagan KUNDLI yet because");
                ctx.tt("Shubh Grahas are occupying KENDER/TRIKONAS where PAPIS  are  occupying 3rd/6th/11th house of");
                ctx.tt("the KUNDLI, so, Manglik Yoga yoga has been cancelled as per Saloka :- ");
                iChk++;
            }
            if (iVM[4] == 1)
            {
                ctx.tt("     Though, roughly, " + sNativeMF + "'s KUNDLI is Manglik from Lagan KUNDLI yet because");
                ctx.tt("Mangal is VAKRI, Manglik Yoga has been cancelled as per Saloka :-");
                iChk++;
            }
            if (iUA[4] == 1)
            {
                ctx.tt("     Though, roughly, " + sNativeMF + "'s KUNDLI is Manglik from Lagan KUNDLI yet because");
                ctx.tt("Mangal is ASTHA, Manglik Yoga has been cancelled as per Saloka:-");
                iChk++;
            }

            if (iChk == 0)
            {
                ctx.tt("     " + sNativeMF + "  is Manglik but " + sSpouse + " is not Manglik. However, remedies as suggested from Granthas can be followed.");
                return false;
            }
            return true;
        }

        private static bool IsKendraTrikona(int h) => h == 1 || h == 4 || h == 7 || h == 10 || h == 5 || h == 9;

        private static void EmitAjeSalok(AstroContext ctx, string sNativeMF, string house, string rasi)
        {
            ctx.tt("     Though, roughly, " + sNativeMF + "'s KUNDLI is MANGLIK from lagan KUNDLI yet, due to");
            ctx.tt("Mangal is occupying " + house + " house and is placed in " + rasi + " Rasi, therefore, Manglik yoga has");
            ctx.tt("been cancelled as per Saloka :-");
        }

        private static string Rashish_Matri(int iBoyRsi, int iGirlRsi)
        {
            if ((iBoyRsi == 1 || iBoyRsi == 8 || iBoyRsi == 5 || iBoyRsi == 9 || iBoyRsi == 12) &&
                (iGirlRsi == 1 || iGirlRsi == 4 || iGirlRsi == 5 || iGirlRsi == 8 || iGirlRsi == 9 || iGirlRsi == 12))
                return "YES";
            if ((iBoyRsi == 2 || iBoyRsi == 7 || iBoyRsi == 10 || iBoyRsi == 11) &&
                (iGirlRsi == 2 || iGirlRsi == 3 || iGirlRsi == 6 || iGirlRsi == 7 || iGirlRsi == 10 || iGirlRsi == 11))
                return "YES";
            if ((iBoyRsi == 3 || iBoyRsi == 6) &&
                (iGirlRsi == 2 || iGirlRsi == 3 || iGirlRsi == 5 || iGirlRsi == 6 || iGirlRsi == 7 || iGirlRsi == 10 || iGirlRsi == 11))
                return "YES";
            if (iBoyRsi == 4 && (iGirlRsi == 3 || iGirlRsi == 4 || iGirlRsi == 6))
                return "YES";
            return "NO";
        }

        private static string VaragaVichar(AstroContext ctx, string sVargaName_M, string sVargaName_F, string sRashish_Maitri)
        {
            ctx.tt("(1)  VARGA MATCH");
            int iVrgMatri = ctx.iX - 0; // nMatch_Making.vb line 1308 uses global iX - local iY (=0)
            if (iVrgMatri < 1) iVrgMatri += 8;
            string verdict;
            if (iVrgMatri == 3)
            {
                verdict = "Suitable";
                ctx.tt("     VARGA of both the candidates is friendly  towards  each  other  hence,  matching is");
                ctx.tt("suitable VARGAwise. Varga of male is " + sVargaName_M + " & of female is " + sVargaName_F);
            }
            else if (iVrgMatri == 4 && sRashish_Maitri == "YES")
            {
                verdict = "Neutral (by cancellation of Dosha)";
                ctx.tt("     VARGA of both of candidates is though enemical  towards  each  other yet due to the");
                ctx.tt("fact that there is RASHIS MAITRI in this case,VARGA DOSH stand cancelled and is suitable");
                ctx.tt("VARGAWISE. Varga of male is " + sVargaName_M + " & of female is " + sVargaName_F);
            }
            else if (iVrgMatri == 4 && sRashish_Maitri == "NO")
            {
                verdict = "Unsuitable";
                ctx.tt("     VARGA of both the candidates is enemical towards each other hence,  VARGA matching");
                ctx.tt("is lacking in this compatibility. Varga of male is " + sVargaName_M + " & of female is " + sVargaName_F);
            }
            else
            {
                verdict = "Neutral";
                ctx.tt("     VARGA of both the candidates is neutral towards each other hence,normal matching is");
                ctx.tt("suitable VARGAWISE. Varga of male is " + sVargaName_M + " & of female is " + sVargaName_F);
            }
            ctx.tt("(Muhurta Chintamani, Page-354)");
            return verdict;
        }

        private static string YunjaVichar(AstroContext ctx, string sYunja_M, string sYunja_F, string sRashish_Maitri, string sRashish_Maitri_Nvms)
        {
            ctx.tt("(2)  YUNJA MATCH");
            string verdict = "Unsuitable";
            if (sYunja_M == "POORVA" && sYunja_F == "POORVA")
            {
                ctx.tt("     YUNJA of both the  candidates is 'PURVA'. Hence female's love towards male is noted");
                ctx.tt("to be much. ");
                verdict = "Suitable";
            }
            else if (sYunja_M == "MADHYA" && sYunja_F == "MADHYA")
            {
                ctx.tt("     YUNJA of both the candidates is 'MADHYA'.Hence much love between the two candidates");
                ctx.tt("is indicated");
                verdict = "Suitable";
            }
            else if (sYunja_M == "ANTYA" && sYunja_F == "ANTYA")
            {
                ctx.tt("     YUNJA of both the candidates is 'ANTYA'. Hence much love towards female by the male");
                ctx.tt("is expressed.");
                verdict = "Suitable";
            }
            else if (sYunja_M == "ANTYA" && sYunja_F == "POORVA")
            {
                ctx.tt("     YUNJA of male is 'ANTYA' and 'POORVA' of female. Hence male will be liked/loved by female");
                ctx.tt("(Muhurta Ganpati,Vivah Parakaran, Salok 14-15, Page 138)");
                return "Suitable";
            }
            else if (sYunja_M != sYunja_F && (sRashish_Maitri_Nvms == "YES" || sRashish_Maitri == "YES"))
            {
                ctx.tt("     YUNJA of boy and  girl is  though  not matching yet there is RASHISH MAITRI in this");
                ctx.tt("compatibility.  So, YUNJA DOSH has been cancelled.");
                verdict = "Neutral (by cancellation of Dosha)";
            }
            else if (sYunja_M != sYunja_F)
            {
                ctx.tt("     YUNJA of both the candidates is  not  matching.  Hence,  average love  between  them is");
                ctx.tt("indicated.");
                verdict = "Unsuitable";
            }
            ctx.tt("(Muhurta Chintamani, Page-353)");
            return verdict;
        }

        private static string HansakVichar(AstroContext ctx, string sHansak_M, string sHansak_F, string sRashish_Maitri, string sRashish_Maitri_Nvms)
        {
            ctx.tt("(3)  HANSAK MATCH");
            if (sHansak_M == sHansak_F)
            {
                ctx.tt("     HANSAK  of  male  and  female  are  the  same,  friendly relation between them");
                ctx.tt("is indicated. Element of male is " + sHansak_M + " & of female is " + sHansak_F);
                return "Suitable";
            }
            if ((sHansak_M == "VAYU" && sHansak_F == "JALA") || (sHansak_M == "AGANI" && sHansak_F == "PRITHAVI") ||
                (sHansak_M == "JALA" && sHansak_F == "VAYU") || (sHansak_M == "PRITHAVI" && sHansak_F == "JALA"))
            {
                ctx.tt("     HANSAK of male and female are mutually friends, friendly relation  between them");
                ctx.tt("is indicated. Element of male is " + sHansak_M + " & of female is " + sHansak_F);
                return "Suitable";
            }
            if ((sHansak_M == "VAYU" && sHansak_F == "AGANI") || (sHansak_M == "AGANI" && sHansak_F == "VAYU") ||
                (sHansak_M == "JALA" && sHansak_F == "PRITHAVI") || (sHansak_M == "PRITHAVI" && sHansak_F == "AGANI"))
            {
                ctx.tt("     HANSAK of  male and female are mutually great griends, great friendship between");
                ctx.tt("them is indicated. Element of male is " + sHansak_M + " & of female is " + sHansak_F);
                return "Yes, good matching";
            }
            if (((sHansak_M == "PRITHAVI" && sHansak_F == "VAYU") || (sHansak_M == "AGANI" && sHansak_F == "JALA") ||
                 (sHansak_M == "JALA" && sHansak_F == "AGANI") || (sHansak_M == "VAYU" && sHansak_F == "PRITHAVI")) &&
                (sRashish_Maitri_Nvms == "YES" || sRashish_Maitri == "YES"))
            {
                ctx.tt("     Though HANSAKs of male and female are mutually enemies,yet because there is RASHISH");
                ctx.tt("MAITRI, matching is normal Elementwise. Boy is " + sHansak_M + " & of girl is " + sHansak_F);
                return "Neutral (by cancellation of Dosha)";
            }
            ctx.tt("     HANSAK of male and female are mutually enemies and there is  no  RASHISH MAITRI");
            ctx.tt("(for its cancellation), match is not so suitable");
            ctx.tt("Elementwise. Element of male is " + sHansak_M + " & of female is " + sHansak_F);
            return "Unsuitable";
        }

        private static void RashiMatch(AstroContext ctx, int iRasiNum_M, int iRasiNum_F)
        {
            const string sSaloka = "     JANAMRIKSTO DVITRIVEDVAANANGRASHIJO VARJYA\r     GRAHYOVRAH BHINNA NAKSATARA CHA AIK RASHIJ (Prasna Marg, C21, S3)";
            int iDiff = iFNR(iRasiNum_M - iRasiNum_F, 12) + 1;
            if (iDiff == 2) ctx.tt("     As boy's Rashi falls 2nd from the girl, loss of money is indicated.");
            else if (iDiff == 3) ctx.tt("     As boy's Rashi falls 3rd from the girl, grief is indicated.");
            else if (iDiff == 4) ctx.tt("     As boy's Rashi falls 4th from the girl, mutual opposition is indicated.");
            else if (iDiff == 5) ctx.tt("     As boy's Rashi falls 5th from the girl, loss of son is indicated.");
            else if (iDiff == 6) { ctx.tt("     As boy's Rashi falls 6th from the girl, addiction, diseases, misfortune (VIPATTI)"); ctx.tt("is indicated."); }
            else if (iDiff == 1) { ctx.tt("     As Rashis are boy & girl are the same but Nakshatras are different from each other,"); ctx.tt("match is suitable, this way."); }
            else ctx.tt("     As boy's Rashi falls 7th to 12th from the girl, this match is suitable, this way.");
            ctx.tt(sSaloka);
        }

        private static string DinVichar(AstroContext ctx, int iNakNum_M, int iNakNum_F)
        {
            ctx.tt("(5)  DIN KOOT : Luck and better health of bride and bridegroom for long Number of years.");
            ctx.tt(" More important this Match is for Brahmins. (Prasna Marg, C21, KS Krishnamurti, Page-16)");
            int diff = iNakNum_F - iNakNum_M + 1;
            if (diff < 1) diff += 27;
            if (diff == 5 || diff == 10 || diff == 20)
            {
                ctx.tt("     There is positive influence caused by the Nakshatra Number of the girl being " + diff);
                ctx.tt("from that of the boy.");
                return "Suitable";
            }
            ctx.tt("     There is negative influence caused by the Nakshatra Number of the girl being " + diff);
            ctx.tt("from that of the boy.");
            return "Unsuitable";
        }

        private static string MahenderVichar(AstroContext ctx, int iNakNum_M, int iNakNum_F)
        {
            ctx.tt("(6)  'MAHENDRA-UPENDRA' KOOT : If this matching is suitable among the couple,it indicates");
            ctx.tt("that they will have children/grand-children.  Attachment & general well-being is assured.");
            int iDiff = iFNR(iNakNum_M - iNakNum_F, 27) + 1;
            if (iDiff == 4 || iDiff == 7 || iDiff == 10) return "Suitable";
            if (iDiff < 4 || iDiff > 24)
            {
                ctx.tt("     As boy's Nakshatra falls very near to the girl nakshatra, mutual opposition is indicated.");
                return "Unsuitable";
            }
            ctx.tt("     As boy's Nakshatra does not fall very near to the girl nakshatra, mutual attraction");
            ctx.tt("is indicated.");
            return "Suitable";
        }

        private static string IstriDeerghaVichar(AstroContext ctx, int iNakNum_M, int iNakNum_F)
        {
            ctx.tt("(7)  ISTRI-DEERGHA KOOT : When this koot is suitable, couple can enjoy all the fruits of");
            ctx.tt("life in this world.  Thus, general welfare is assured.");
            int diff = iNakNum_F - iNakNum_M + 1;
            if (diff < 1) diff += 27;
            if (diff > 15)
            {
                ctx.tt("     As boy's Nakshatra is beyond the 15th Nakshatra from that of the girl, welfare will");
                ctx.tt("be in the marriage.");
                return "Suitable";
            }
            ctx.tt("     The Nakshatra of the boy is not beyond the 15th Nakshatra from that of the girl,");
            ctx.tt("causing incompatibility in this regard.  Less welfare will be in the marriage.");
            return "Unsuitable";
        }

        private static void VedhaVichar(AstroContext ctx, string nmM, string nmF)
        {
            ctx.tt("(8)  VEDH-KOOT : If there is no Vedha, there will be no evil effects in married life.They");
            ctx.tt("will not feel sorry for having had such match. (KS Krishnamurti, P18)");
            bool pair = (nmM == "ASHWINI" && nmF == "JYESTHA") || (nmM == "BHARANI" && nmF == "PUSHYA") ||
                        (nmM == "KRITIKA" && nmF == "VISAKHA") || (nmM == "ROHINI" && nmF == "SWATI") ||
                        (nmM == "ANURADHA" && nmF == "SHARAWAN") || (nmM == "PUNARVASU" && nmF == "U.SHADA") ||
                        (nmM == "PUSHYA" && nmF == "P.SHADA") || (nmM == "ASHLESHA" && nmF == "MOOLA") ||
                        (nmM == "MAGHA" && nmF == "REVATI") || (nmM == "MRIGSHIRA" && nmF == "CHITRA") ||
                        (nmF == "ASHWINI" && nmM == "JYESTHA") || (nmF == "BHARANI" && nmM == "PUSHYA") ||
                        (nmF == "KRITIKA" && nmM == "VISAKHA") || (nmF == "ROHINI" && nmM == "SWATI") ||
                        (nmF == "ANURADHA" && nmM == "SHARAWAN") || (nmF == "PUNARVASU" && nmM == "U.SHADA") ||
                        (nmF == "PUSHYA" && nmM == "P.SHADA") || (nmF == "ASHLESHA" && nmM == "MOOLA") ||
                        (nmF == "MAGHA" && nmM == "REVATI") || (nmF == "MRIGSHIRA" && nmM == "CHITRA");
            if (pair)
            {
                ctx.tt("     The Nakshatras of the couple are not repellent.  There is compatibility in this");
                ctx.tt("regard conferring upon the couple with many children. ");
            }
            else
            {
                ctx.tt("     The Nakshatras of the couple are repellent.  There is less compatibility in this");
                ctx.tt("regard. It may affect the progeny.");
            }
        }

        private static string VihagVichar(AstroContext ctx, int m, int f)
        {
            ctx.tt("(9)  'VIHAGA' CONSIDERATION");
            if (m <= 5 && f <= 5) return "Suitable";
            if (m >= 6 && m <= 11 && f >= 6 && f <= 11) return "Suitable";
            if (m >= 12 && m <= 17 && f >= 12 && f <= 17) return "Suitable";
            if (m >= 18 && m <= 22 && f >= 18 && f <= 22) return "Suitable";
            if (m >= 23 && m <= 27 && f >= 22 && f <= 27) return "Suitable";
            ctx.tt("     As VIHAGs of boy and girl are not the same, hence normal compatibility is indicated ");
            return "Neutral";
        }

        private static string IstriPurushVichar(AstroContext ctx, int x, int y)
        {
            ctx.tt("(10) GENDER MATCH OF NAKSHATRA");
            string G(int n)
            {
                if (n == 1 || n == 3 || n == 4 || n == 7 || n == 8 || n == 13 || n == 17 || n == 25 || n == 26 || n == 27) return "MALE";
                if (n == 5 || n == 19 || n == 24) return "ENUCH";
                return "FEMALE";
            }
            _ = G(x); _ = G(y);
            return "Suitable";
        }

        private static string GotraVivahVichar(AstroContext ctx, double dMonM, double dMonF, int iNakNum_M, int iNakNum_F, int iX, int iY)
        {
            ctx.tt("(11) GOTRA MATCH OF NAKSHATRA");
            if (dMonM >= 276.6666) iX = dMonM <= 280.8888 ? 22 : iNakNum_M + 1;
            if (dMonF >= 276.6666) iY = dMonF <= 280.8888 ? 22 : iNakNum_F + 1;

            string Gotra(int v)
            {
                if (v >= 1 && v <= 4) return "MARICHI";
                if (v >= 5 && v <= 8) return "VASHISTA";
                if (v >= 9 && v <= 12) return "ANGIRA";
                if (v >= 13 && v <= 16) return "ATTARI";
                if (v >= 17 && v <= 20) return "PULASTYA";
                if (v >= 21 && v <= 24) return "PULASHA";
                if (v >= 25 && v <= 28) return "KRITHU";
                return string.Empty;
            }
            string gm = Gotra(iX);
            string gf = Gotra(iY);
            if (gm == gf)
            {
                ctx.tt("     As GOTRA of boy's and girl's Nakshatras are same, i.e. " + gf + " so this match is inauspicious.");
                return "Unsuitable";
            }
            ctx.tt("     As GOTRA of boy's and girl's Nakshatras are different, i.e. " + gm + " and " + gf + " respectively,");
            return "Suitable";
        }

        private static string RajjuVichar(AstroContext ctx, int m, int f)
        {
            ctx.tt("(12) 'RAJJU' KOOT : This Koot gives courage to the girl that her husband  will  outlive");
            ctx.tt("her after leading the wedded life for long Number of years.");
            bool same = (m <= 3 && f <= 3) ||
                        (m >= 4 && m <= 6 && f >= 4 && f <= 6) ||
                        (m >= 7 && m <= 9 && f >= 7 && f <= 9) ||
                        (m >= 10 && m <= 12 && f >= 10 && f <= 12) ||
                        (m >= 13 && m <= 15 && f >= 13 && f <= 15) ||
                        (m >= 16 && m <= 18 && f >= 16 && f <= 18) ||
                        (m >= 19 && m <= 21 && f >= 19 && f <= 21) ||
                        (m >= 22 && m <= 24 && f >= 21 && f <= 24) ||
                        (m >= 25 && m <= 27 && f >= 25 && f <= 27);
            if (same)
            {
                ctx.tt("     As Nakshatras of boy and girl fall in the same RAJJU,so this match is inauspicious.");
                return "Unsuitable";
            }
            ctx.tt("     As RAJJUs of boy and girl are different, so  auspicious compatibility is indicated.");
            return "Suitable";
        }

        private static void AayaVayayaVichar(AstroContext ctx, int m, int f)
        {
            int ix = m - f + 1; if (ix < 1) ix += 27; ix = (ix * 3) % 7;
            int iy = f - m + 1; if (iy < 1) iy += 27; iy = (iy * 3) % 7;
            ctx.tt("INCOME-EXPENDITURE CONSIDERATION : Prashna Marg, C21, S63, P428)");
            if (ix > iy) ctx.tt("      Income will be more than expenditure as calculated through Nakshatras of boy-girl");
            else if (ix < iy) ctx.tt("      Expenses will be more than income as calculated through Nakshatras of boy and girl");
            else ctx.tt("      Expenses will be equal to income as calculated through Nakshatras of boy and girl");
        }

        private static void EmitKootDescriptions(AstroContext ctx, string sPrefix, double[] g,
            string vM, string vF, string vsM, string vsF, string tM, string tF, string yM, string yF,
            string rpM, string rpF, string gM, string gF, string bhakoot, string nM, string nF)
        {
            ctx.tt("(1)  VARNA shows ego (inferiority or superiority complex) development between  the  partners.");
            ctx.tt(g[1] + sPrefix);
            ctx.tt(g[1] == 1 ? "excellent adjustment. Varna of boy & girl : " + vM + "-" + vF : "tendency of ego-clashes. Varna of boy & girl : " + vM + "-" + vF);
            ctx.tt("(2)  VASHYA shows  the  saturation of mutual attraction and affection between this couple.");
            ctx.tt(g[2] + sPrefix + " Vashya of boy & girl : " + vsM + "-" + vsF);
            ctx.tt("(3)  TARA shows the physical-mental health and well-being of the couple.");
            ctx.tt(g[3] + sPrefix + " Tara of boy & girl : " + tM + "-" + tF);
            ctx.tt("(4)  YONI shows biological compatibility and gratification between the partners.");
            ctx.tt(g[4] + sPrefix + " Yoni of boy & girl : " + yM + "-" + yF);
            ctx.tt("(5)  RASHISH shows intellectual level and spiritual plane of existence of boy and girl.");
            ctx.tt(g[5] + sPrefix + " Rashi-Swami of boy & girl : " + rpM + "-" + rpF);
            ctx.tt("(6)  GAN shows the moody characteristics.");
            ctx.tt(g[6] + sPrefix + " Gana of boy & girl : " + gM + "-" + gF);
            ctx.tt("(7)  sBhakoot shows growth of the family (both of you and progeny), family-welfare, etc.");
            ctx.tt(g[7] + sPrefix + " sBhakoot of boy & girl (for both) is : " + bhakoot);
            ctx.tt("(8)  NADI denotes the well-being of physical health and internal metabolic constitution.");
            ctx.tt(g[8] + sPrefix + " Nadi of boy & girl is : " + nM + "-" + nF);
        }

        private static void EmitNormsAndDeepObservation(
            AstroContext ctx, int navM, int navF, string sRM, string sRN,
            string[] nadiP, string[] bhakP, string[] ganaP, string[] rmP, string[] yoniP, string[] taraP, string[] vasyaP, string[] varnaP,
            double[] dGunNrml, double[] dGunModi, string sManglik_Maitri)
        {
            ctx.tt(StrDup(ctx.iLnl, '='));
            string normT = "NORMS AND CRITERIA";
            ctx.tt(Space(45 - normT.Length / 2) + normT);
            ctx.tt("     If gunas of above 8 Koots (Varna, Vasya, Tara, Yoni, Rashish, Gana, sBhakoot & Nadi) are less than 16 then match is unsuitable,if less than 20 then mediocre and if more than 29 then appreciable as per Saloka :-");
            ctx.tt(StrDup(ctx.iLnl, '='));
            string deepT = "DEEP OBSERVATION AND CANCELLATIONS";
            ctx.tt(Space(45 - deepT.Length / 2) + deepT);
            if (sRN == "YES" && sRM == "YES")
                ctx.tt("     Rasi lords as well as Navamsa lords of the girl & the boy are mutually friends. So, in next lines RASHISI MAITRI means double maitri (navamsas are " + navM + " and " + navF + "respectively.)");
            else if (sRN == "NO" && sRM == "YES")
                ctx.tt("     Rashis of the girl & the boy are matching because Rashi Lords are  mutually friends.");
            else if (sRN == "YES" && sRM == "NO")
                ctx.tt("     Navamsa lords of both the candidates are mutually friends. So in next lines RASHISI MAITRI means NAVAMSA MAITRI. The Navamsas are " + navM + " and " + navF + " respectively.");

            if (nadiP[1] == "Y") ctx.tt("NADI DOSH has  been  cancelled  and  4  gunas  have  been  added  in   the total because Naksatras of both the candidates are same but Charans are different.");
            else if (nadiP[2] == "Y") ctx.tt("NADI DOSH has been cancelled and 4 gunas  have been added in the total because both the Rashis are same but Naksatras of both the candidates are different.");
            else if (nadiP[3] == "Y") ctx.tt("NADI DOSH has  been  cancelled and 4 gunas  have  been  added in the total instead of '0' because both the Naksatras are same but Rashis are different from each other.");
            else if (nadiP[4] == "Y") ctx.tt("NADI DOSH has been cancelled and 4 gunas have been included in the  total instead of '0' because there is no PAAD-VEDHA of Nakshatras.");
            else if (dGunModi[8] == 0) ctx.tt("NADI DOSH can not be cancelled as there is no valid Nadi-Dosha cancellation from below, in this case.");

            if (bhakP[1] == "Y") ctx.tt("sBhakoot DOSH stand cancelled as there is RASHISH MAITRI and NADI-SHUDHI  in  this match. Hence," + dGunModi[7] + " gunas have been included in total instead of normal " + dGunNrml[7]);
            if (ganaP[1] == "Y") ctx.tt("GANA DOSH stand cancelled due to RASHIS MAITRI/EKADHIPATYA.  Hence " + dGunModi[6] + " gunas have been included in total instead of " + dGunNrml[6] + ".");
            if (rmP[1] == "Y") ctx.tt("RASHISH MAITRI DOSH stand cancelled.");
            if (yoniP[1] == "Y") ctx.tt("YONI DOSH has been cancelled because there is RASHISH MAITRI");
            if (taraP[1] == "Y") ctx.tt("TARA DOSH has been cancelled because there is RASHISH MAITRI");
            if (vasyaP[1] == "Y") ctx.tt("VASYA DOSH has been cancelled because there is RASHISH MAITRI.");
            if (varnaP[1] == "Y") ctx.tt("VARNA DOSH has been cancelled because there is RASHISH MAITRI");

            ctx.tt(StrDup(ctx.iLnl, '='));
            ctx.tt(Space(45 - "REMEDIAL MEASURES".Length / 2) + "REMEDIAL MEASURES");
            if (dGunNrml[1] == 0) ctx.tt("For VARNA DOSH, donation of grains and cloth is advised");
            if (dGunNrml[4] == 0) ctx.tt("For TARA DOSH, donation of SENDHA NAMAK is advised");
            if (dGunNrml[8] < 8) ctx.tt("'Maha-Mrityunjaya Jap' is also a remedy for NADI DOSH");
            if (sManglik_Maitri == "Unsuitable" || sManglik_Maitri == "Neutral (by cancellation of Dosha)")
                ctx.tt("     If either of the candidate is having MANGLIK fault then marriage with PEEPAL tree/KUMBHA/VISNU statue is prescribed.");
        }

        private static string Fit(string text, int width)
        {
            text = text ?? string.Empty;
            if (text.Length >= width) return text.Substring(0, width);
            return text.PadRight(width);
        }

        private static string FormatGun(double val)
        {
            string s = val.ToString(CultureInfo.InvariantCulture);
            return s.IndexOf('.') >= 0 ? s + " " : s + "   ";
        }

        private static string FormatTotal(double val)
        {
            string s = val.ToString(CultureInfo.InvariantCulture);
            if (s.IndexOf('.') >= 0) return s.Length == 3 ? " " + s : s + " ";
            return s + "   ";
        }
    }

    public static class MatchReportReader
    {
        private static readonly string[] KootNames =
            { "RASHIS MAITRI", "BHAKOOT", "VASAYA", "VARAN", "TARA", "YONI", "GANA", "NADI" };
        private static readonly string[] FactLabels =
        {
            "DATE OF BIRTH", "TIME OF BIRTH", "PLACE OF BIRTH", "RASHIPATI", "NAKSHATARA",
            "RASHI", "VARNA", "VASYA", "HANSAK", "VARGA", "CHARAN", "YONI", "GANA", "NADI", "YUNJA"
        };
        private static readonly string[] PairLabels =
        {
            "ISTRI-DEERAGH match", "MAHENDRA match", "MANGLIK match", "NAKSATRA match",
            "GUN match", "DIN match", "RAJJU match", "VARGA match", "YUNJA match",
            "VIHAGA match", "HANSAK match", "GENDER match"
        };

        public static MatchSheet Read(string text)
        {
            var sheet = new MatchSheet();
            if (string.IsNullOrEmpty(text)) return sheet;
            string[] lines = text.Replace("\r\n", "\r").Replace("\n", "\r").Split('\r');
            bool inChart = false, inKoots = false, inFinal = false;
            var boy = new StringBuilder();
            var girl = new StringBuilder();

            foreach (string line in lines)
            {
                if (line.IndexOf("BOYs JANAM KUNDALI", StringComparison.Ordinal) >= 0)
                {
                    inChart = true;
                    continue;
                }
                if (inChart)
                {
                    if (line.Trim().Length == 0 || line.IndexOf("ASATA KOOT MILAN", StringComparison.Ordinal) >= 0)
                    {
                        inChart = false;
                    }
                    else
                    {
                        AppendChart(line, boy, girl);
                        continue;
                    }
                }
                if (line.IndexOf("PARTICULAR", StringComparison.Ordinal) >= 0)
                {
                    sheet.MaleName = After(line, "PARTICULAR", 20, 0);
                    sheet.FemaleName = After(line, "PARTICULAR", 20, 1);
                }
                if (line.IndexOf("DATE OF BIRTH", StringComparison.Ordinal) >= 0)
                {
                    sheet.MaleDate = After(line, "DATE OF BIRTH", 20, 0);
                    sheet.FemaleDate = After(line, "DATE OF BIRTH", 20, 1);
                }
                if (line.IndexOf("TIME OF BIRTH", StringComparison.Ordinal) >= 0)
                {
                    sheet.MaleTime = After(line, "TIME OF BIRTH", 20, 0);
                    sheet.FemaleTime = After(line, "TIME OF BIRTH", 20, 1);
                }
                if (line.IndexOf("PLACE OF BIRTH", StringComparison.Ordinal) >= 0)
                {
                    sheet.MalePlace = After(line, "PLACE OF BIRTH", 20, 0);
                    sheet.FemalePlace = After(line, "PLACE OF BIRTH", 20, 1);
                }
                if (!inChart && !inKoots && !inFinal)
                {
                    var fact = ReadFact(line);
                    if (fact != null && sheet.Fact(fact.Label) == null) sheet.Facts.Add(fact);
                }
                if (line.IndexOf("ASATA KOOT MILAN", StringComparison.Ordinal) >= 0) inKoots = true;
                if (inKoots)
                {
                    var koot = ReadKoot(line);
                    if (koot != null) sheet.Koots.Add(koot);
                }
                if (line.IndexOf("GUN YOGA:", StringComparison.Ordinal) >= 0)
                {
                    inKoots = false;
                    ReadYoga(sheet, line);
                }
                if (line.IndexOf("gunas are", StringComparison.Ordinal) >= 0 && line.IndexOf("match is", StringComparison.Ordinal) >= 0)
                {
                    sheet.Summary = line.Trim();
                }
                if (line.IndexOf("FINAL REPORT", StringComparison.Ordinal) >= 0) inFinal = true;
                if (inFinal) ReadFindings(sheet, line);
            }

            sheet.BoyChart = boy.ToString().TrimEnd();
            sheet.GirlChart = girl.ToString().TrimEnd();
            sheet.SplitOk = sheet.BoyChart.Length > 0 && sheet.GirlChart.Length > 0;
            return sheet;
        }

        private static string After(string line, string label, int width, int field)
        {
            int at = line.IndexOf(label, StringComparison.Ordinal);
            return at < 0 ? string.Empty : Slice(line, at + width + field * width, width);
        }

        private static MatchFact ReadFact(string line)
        {
            foreach (string label in FactLabels)
            {
                int at = line.IndexOf(label, StringComparison.Ordinal);
                if (at < 0 || Slice(line, at, 20) != label) continue;
                return new MatchFact { Label = label, Male = Slice(line, at + 20, 20), Female = Slice(line, at + 40, 20) };
            }
            return null;
        }

        private static MatchKoot ReadKoot(string line)
        {
            foreach (string name in KootNames)
            {
                if (line.StartsWith(name, StringComparison.Ordinal))
                {
                    return new MatchKoot
                    {
                        Name = Slice(line, 0, 14),
                        Male = Slice(line, 14, 11),
                        Female = Slice(line, 25, 11),
                        General = Slice(line, 36, 7),
                        Considering = Slice(line, 43, 15),
                        DoshaGun = Slice(line, 58, 10),
                        Dosha = Slice(line, 68, 10),
                        Area = Slice(line, 78, 13)
                    };
                }
            }
            return null;
        }

        private static void ReadYoga(MatchSheet sheet, string line)
        {
            const string marker = "GUN YOGA:";
            int at = line.IndexOf(marker, StringComparison.Ordinal);
            string[] parts = line.Substring(at + marker.Length).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 0) sheet.GunGeneral = parts[0];
            if (parts.Length > 1) sheet.GunCancelled = parts[1];
            if (parts.Length > 2) sheet.GunScale = parts[2];
        }

        private static void ReadFindings(MatchSheet sheet, string line)
        {
            string rest = line;
            while (true)
            {
                int bestAt = -1;
                string bestLabel = string.Empty;
                foreach (string label in PairLabels)
                {
                    int at = rest.IndexOf(label, StringComparison.Ordinal);
                    if (at >= 0 && (bestAt < 0 || at < bestAt))
                    {
                        bestAt = at;
                        bestLabel = label;
                    }
                }
                if (bestAt < 0) break;
                int valueStart = bestAt + bestLabel.Length;
                int nextAt = rest.Length;
                foreach (string label in PairLabels)
                {
                    int at = rest.IndexOf(label, valueStart, StringComparison.Ordinal);
                    if (at >= 0 && at < nextAt) nextAt = at;
                }
                string value = rest.Substring(valueStart, nextAt - valueStart).Trim();
                if (value.Length > 0) sheet.Findings.Add(new MatchFinding { Label = bestLabel, Value = value });
                if (nextAt >= rest.Length) break;
                rest = rest.Substring(nextAt);
            }
        }

        private static void AppendChart(string line, StringBuilder boy, StringBuilder girl)
        {
            if (line.Length >= 124)
            {
                boy.AppendLine(line.Substring(0, 61));
                girl.AppendLine(line.Substring(63));
            }
            else
            {
                boy.AppendLine(line);
            }
        }

        private static string Slice(string line, int start, int length)
        {
            if (string.IsNullOrEmpty(line) || start >= line.Length || length <= 0) return string.Empty;
            int take = Math.Min(length, line.Length - start);
            return line.Substring(start, take).Trim();
        }
    }

    public static class MatchFilesHelper
    {
        public const string SimilarRecordMessage = "Similar Record already exists, do you want to save it?";

        public static List<MatchLine> ParseCsvLines(string text)
        {
            var rows = new List<MatchLine>();
            if (string.IsNullOrWhiteSpace(text)) return rows;
            foreach (string raw in text.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n'))
            {
                if (string.IsNullOrWhiteSpace(raw)) continue;
                string[] parts = raw.Split(',');
                if (parts.Length < 4) continue;
                rows.Add(new MatchLine
                {
                    PersonName = parts[0].Trim().Trim('"'),
                    BirthDate = parts[1].Trim().Trim('"'),
                    BirthTime = parts[2].Trim().Trim('"'),
                    Place = parts[3].Trim().Trim('"')
                });
            }
            return rows;
        }
    }
}
