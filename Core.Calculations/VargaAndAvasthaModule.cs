using System;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    /// <summary>
    /// Port of:
    /// - h16VrgTableGrahAvsthasCalcPrn.vb
    /// - iPanchadhaKinshukadi.vb
    /// - jUpGrahLgnCalcPrn.vb
    /// </summary>
    public static class VargaAndAvasthaModule
    {
        // =====================================================================
        // h16VrgTableGrahAvsthasCalcPrn.vb
        // =====================================================================

        public static void Varg16_Table_Printing(AstroContext ctx)
        {
            PrintTopMargin6Rows(ctx);
            Print_Title_and_Line_of_9plts(ctx, "SHODASHA VARGA TABLE");
            ctx.iSp = 4;
            ctx.iX = 0;

            for (int iVrg = 1; iVrg <= 16; iVrg++)
            {
                ctx.sX = Choose(iVrg, "RASHI", "HORA", "DRESHKANA", "CHATURTHAMSHA", "SAPTAMSHA", "NAVAMSHA", "DASMAMSHA", "DWADSHAMSHA", "TRISHAMSA(D-30)",
                    "SODSHAMSHA(D-16)", "VIMSHAMSHA", "SIDHAMSA", "BHAMSHAMSHA", "KHAVEDAMSHA(D-40)", "AKASVEDAMSHA(D-45)", "SHASTAYAMSHA");
                ctx.Txt = Space(ctx.iLM) + Ql(ctx.sX, 18);
                for (int iPlt = 2; iPlt <= 10; iPlt++)
                {
                    int signNo = ctx.iSodsVrg[iVrg, iPlt];
                    if (signNo < 1 || signNo > 12) signNo = 0;
                    if (iPlt == 2)
                        ctx.Txt += Qr(VbCStr(signNo), 3);
                    else
                        ctx.Txt += Space(ctx.iSp) + Qr(VbCStr(signNo), 3);
                }
                tt(ctx, ctx.Txt);
            }

            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            tt(ctx, "");
            tt(ctx, "");

            ctx.Txt = "";
            for (int iVrg = 2; iVrg <= 16; iVrg++)
            {
                for (int iPlt = 2; iPlt <= 8; iPlt++)
                {
                    ctx.dX = FNFR(ctx.dPlt[iPlt] / 30.0) * 30.0;
                    ctx.iY = ctx.iSodsVrg[iVrg, iPlt] % 2;
                    switch (iVrg)
                    {
                        case 2:
                            if (ctx.iY == 0) ctx.iX = ctx.dX <= 15.0 ? 1 : 2;
                            else ctx.iX = ctx.dX > 15.0 ? 1 : 2;
                            ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Pitar", "Deviyan");
                            break;
                        case 3:
                            ctx.iX = VbCInt(ctx.dX / 10.0 + 0.5);
                            ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Narad", "Agastya", "Durvasa");
                            break;
                        case 4:
                            ctx.iX = VbCInt(ctx.dX / 7.5 + 0.5);
                            ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Sanak", "Sanandan", "SanatKumar", "Sanatan");
                            break;
                        case 5:
                            ctx.iX = VbCInt(ctx.dX / 4.28563888888889 + 0.5);
                            ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Ksar", "Ksheer", "Dadhi", "Aajya", "Iksuras", "Madya", "ShudhJal");
                            break;
                        case 6:
                            ctx.iX = VbCInt(ctx.dX / 3.33333333333333 + 0.5);
                            ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Dev", "Nar", "Rakshas", "Dev", "Nar", "Rakshas", "Dev", "Nar", "Rakshas");
                            break;
                        case 7:
                            ctx.iX = VbCInt(ctx.dX / 3.0 + 0.5);
                            if (ctx.iY == 0) ctx.iX = 10 - ctx.iX + 1;
                            ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Inder", "Agani", "Yama", "Rakshas", "Varun", "Maruta", "Kuber", "Ishan", "Brahma", "Anant");
                            break;
                        case 8:
                            ctx.iX = VbCInt(ctx.dX / 2.5 + 0.5);
                            ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Ganesh", "Aswini", "Yam", "Ahi", "Ganesh", "Aswini", "Yam", "Ahi", "Ganesh", "Aswini", "Yam", "Ahi");
                            break;
                        case 9:
                            ctx.dY = FNR(ctx.dPlt[iPlt], 60.0);
                            if (ctx.dY <= 5) ctx.sX = "Vanhi";
                            else if (ctx.dY <= 10) ctx.sX = "Vayu";
                            else if (ctx.dY <= 18) ctx.sX = "Inder";
                            else if (ctx.dY <= 25) ctx.sX = "Dhanad";
                            else if (ctx.dY <= 30) ctx.sX = "Jalad";
                            else if (ctx.dY <= 35) ctx.sX = "Jalad";
                            else if (ctx.dY <= 42) ctx.sX = "Dhanad";
                            else if (ctx.dY <= 50) ctx.sX = "Inder";
                            else if (ctx.dY <= 55) ctx.sX = "Vayu";
                            else if (ctx.dY <= 60) ctx.sX = "Vanhi";
                            ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + ctx.sX;
                            break;
                        case 10:
                            ctx.iX = VbCInt(ctx.dX / 1.875 + 0.5);
                            if (ctx.iY == 0) ctx.iX = 10 - ctx.iX + 1;
                            ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Brahma", "Vishnu", "Shiv", "Surya", "Brahma", "Vishnu", "Shiv", "Surya", "Brahma", "Vishnu", "Shiv", "Surya", "Brahma", "Vishnu", "Shiv", "Surya");
                            break;
                        case 11:
                            ctx.iX = VbCInt(ctx.dX / 1.5 + 0.5);
                            if (ctx.iY == 1)
                                ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Kali", "Gauri", "Jaya", "Luxmi", "Vijya", "Vimla", "Sati", "Tara", "Jwalamukhi", "Shweta", "Lalita", "Bagla", "Prtyngira", "Shachi", "Raudri", "Bhawani", "Varda", "Jaya", "Tripura", "Sumukhi");
                            else
                                ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Daya", "Medha", "Chhinshis", "Pisachini", "Dhumavati", "Matangi", "Bala", "Bhadra", "Aruna", "Anala", "Pingla", "Chhuchhuka", "Ghora", "Varahi", "Vaisnvi", "Sita", "Bhuvnesri", "Bhairvi", "Mangla", "Aprajita");
                            break;
                        case 12:
                            ctx.iX = VbCInt(ctx.dX / 1.25 + 0.5);
                            if (ctx.iY == 0) ctx.iX = 10 - ctx.iX + 1;
                            ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Skand", "Pasudhar", "Anal", "Visvak", "Bhag", "Mitar", "Yam", "Antak", "VrisDhwaj", "Govind", "Madan", "Bhim", "Skand", "Pasudhar", "Anal", "Visvak", "Bhag", "Mitar", "Yam", "Antak", "VrisDhwaj", "Govind", "Madan", "Bhim");
                            break;
                        case 13:
                            ctx.iX = VbCInt(ctx.dX / 1.11111111111111 + 0.5);
                            ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Aswini", "Yam", "Agni", "Brahma", "Chandar", "Shankar", "Aditi", "Jeev", "Ahi", "Pitar", "Bhag", "Aryama", "Ark", "Tvasta", "Vayu", "Sakragni", "Mitar", "Vasav", "Nirrati", "Udak", "Visvedev", "Govind", "Vasu", "Varun", "Ajpat", "Ahirbudhany", "Poosa");
                            break;
                        case 14:
                            ctx.iX = VbCInt(ctx.dX / 0.75 + 0.5);
                            ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Vishnu", "Chandar", "Mrichi", "Tvasta", "Dhata", "Shiv", "Ravi", "Yam", "Yakshesh", "Gandarv", "Kaal", "Varun", "Vishnu", "Chandar", "Mrichi", "Tvasta", "Dhata", "Shiv", "Ravi", "Yam", "Yakshesh", "Gandarv", "Kaal", "Varun", "Vishnu", "Chandar", "Mrichi", "Tvasta", "Dhata", "Shiv", "Ravi", "Yam", "Yakshesh", "Gandarv", "Kaal", "Varun", "Vishnu", "Chandar", "Mrichi", "Tvasta");
                            break;
                        case 15:
                            ctx.iX = VbCInt(ctx.dX / 4.28563888888889 + 0.5);
                            ctx.iZ = ctx.iSodsVrg[iVrg, iPlt];
                            if (ctx.iZ == 1 || ctx.iZ == 4 || ctx.iZ == 7 || ctx.iZ == 10)
                                ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu");
                            else if (ctx.iZ == 2 || ctx.iZ == 5 || ctx.iZ == 8 || ctx.iZ == 11)
                                ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma");
                            else if (ctx.iZ == 3 || ctx.iZ == 6 || ctx.iZ == 9 || ctx.iZ == 12)
                                ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar", "Vishnu", "Brahma", "Shankar");
                            break;
                        case 16:
                            ctx.iX = VbCInt(ctx.dX / 0.5 + 0.5);
                            if (ctx.iY == 0) ctx.iX = 10 - ctx.iX + 1;
                            ctx.Txt += " " + ctx.sPltNam[iPlt] + "=" + Choose(ctx.iX, "Ghor", "Rakshas", "Dev", "Kuber", "Yaks", "Kinar", "Bhrast", "Kulghan", "Garal", "Agani", "Maya", "Purish", "Apanpati", "MrutvDans", "Kaal", "Ahibhag", "Amrit", "Chander", "Mridu", "Komal", "Heramb", "Brahm", "Vishnu", "Maheswar", "Dev", "Ardar", "Kalinash", "Ksitisvar", "Kamlakar", "Gulik", "Mrityu", "Kaal", "Davagni", "Ghor", "Yam", "Kantak", "Sudha", "Amrit", "PuranChandr", "VisPrdagdh", "Kulnash", "VansKsay", "Utpat", "Kaal", "Somya", "Komal", "Shital", "Dranstakra", "Indumukh", "Parvin", "Kalagni", "Dandayudh", "Nirmal", "Somya", "Karur", "Atishobh", "Sudha", "Pyodhish", "Bhraman", "Indurekha");
                            break;
                    }
                }
                tt(ctx, "Varg-" + VbCStr(iVrg) + " " + ctx.Txt);
                ctx.Txt = "";
            }
        }

        public static void Graha_Avasthas_Calc_Printing(AstroContext ctx)
        {
            var sNasrgik = new string[10];
            var sBalyadi = new string[10];
            var sJagrtadi = new string[10];
            var sArohi = new string[10];
            var sPravas = new string[10];
            var sShaynAvas = new string[13];
            var sDipatadi = new string[10];
            var sCharadiList = new string[10];
            var sCharadiResult = new string[10];
            var sPRV = new string[13];
            var iaNkt = new int[10];
            var iaGN = new int[10];
            var iaAvstha = new int[10];

            ctx.iSp = 10;
            for (int iAvsta = 2; iAvsta <= 9; iAvsta++)
            {
                sNasrgik[iAvsta] = Choose(iAvsta, "Praud", "Nasta", "Kishor", "Tarun", "Kumar",
                    "Vyask", "Yuva", "Varidh", "Vyovrid", "Vyovrid");
                sNasrgik[iAvsta] = Left(sNasrgik[iAvsta] + Space(ctx.iSp), ctx.iSp);

                ctx.iX = VbCInt(FNR(ctx.dPlt[iAvsta], 60.0));
                if (ctx.iX <= 4) sBalyadi[iAvsta] = "Balya";
                else if (ctx.iX <= 12) sBalyadi[iAvsta] = "Kumar";
                else if (ctx.iX <= 18) sBalyadi[iAvsta] = "Yuva";
                else if (ctx.iX <= 24) sBalyadi[iAvsta] = "Vridh";
                else if (ctx.iX <= 30) sBalyadi[iAvsta] = "Mrita";
                else if (ctx.iX <= 36) sBalyadi[iAvsta] = "Mrita";
                else if (ctx.iX <= 42) sBalyadi[iAvsta] = "Vridh";
                else if (ctx.iX <= 48) sBalyadi[iAvsta] = "Yuva";
                else if (ctx.iX <= 54) sBalyadi[iAvsta] = "Kumar";
                else if (ctx.iX <= 60) sBalyadi[iAvsta] = "Balya";
                sBalyadi[iAvsta] = Left(sBalyadi[iAvsta] + Space(ctx.iSp), ctx.iSp);

                ctx.iX = VbCInt(FNR(ctx.dPlt[iAvsta], 60.0));
                if (ctx.iX <= 10) sJagrtadi[iAvsta] = "Jagrat";
                else if (ctx.iX <= 20) sJagrtadi[iAvsta] = "Swapna";
                else if (ctx.iX <= 30) sJagrtadi[iAvsta] = "Suspat";
                else if (ctx.iX <= 40) sJagrtadi[iAvsta] = "Suspat";
                else if (ctx.iX <= 50) sJagrtadi[iAvsta] = "Swapna";
                else if (ctx.iX <= 60) sJagrtadi[iAvsta] = "Jagrat";
                sJagrtadi[iAvsta] = Left(sJagrtadi[iAvsta] + Space(ctx.iSp), ctx.iSp);

                switch (iAvsta)
                {
                    case 2: sArohi[2] = (ctx.dPlt[2] < 10 || ctx.dPlt[2] > 190) ? "Arohi" : "Avrohi"; break;
                    case 3: sArohi[3] = (ctx.dPlt[3] < 33 || ctx.dPlt[3] > 213) ? "Arohi" : "Avrohi"; break;
                    case 4: sArohi[4] = (ctx.dPlt[4] < 298 || ctx.dPlt[4] > 118) ? "Arohi" : "Avrohi"; break;
                    case 5: sArohi[5] = (ctx.dPlt[5] < 165 || ctx.dPlt[5] > 345) ? "Arohi" : "Avrohi"; break;
                    case 6: sArohi[6] = (ctx.dPlt[6] < 95 || ctx.dPlt[6] > 275) ? "Arohi" : "Avrohi"; break;
                    case 7: sArohi[7] = (ctx.dPlt[7] < 357 || ctx.dPlt[6] > 177) ? "Arohi" : "Avrohi"; break;
                    case 8: sArohi[8] = (ctx.dPlt[8] < 200 || ctx.dPlt[8] > 20) ? "Arohi" : "Avrohi"; break;
                    case 9: sArohi[9] = (ctx.dPlt[9] < 90 || ctx.dPlt[8] > 270) ? "Arohi" : "Avrohi"; break;
                }
                sArohi[iAvsta] = Left(sArohi[iAvsta] + Space(ctx.iSp), ctx.iSp);

                sCharadiList[iAvsta] = Left(Choose(iAvsta, "", "Atam", "Amatya", "Bhratr", "Matri",
                    "Putra", "Gyati", "Istri", "Pitri") + Space(ctx.iSp), ctx.iSp);

                for (int iJ = 2; iJ <= 9; iJ++)
                {
                    double dPchar = ctx.dPlt[iJ];
                    ctx.iX = 2;
                    for (int iI = 2; iI <= 9; iI++)
                    {
                        if (dPchar >= ctx.dPlt[iI]) continue;
                        ctx.iX += 1;
                    }
                    sCharadiResult[iJ] = sCharadiList[ctx.iX];
                }

                for (int z = 1; z <= 12; z++)
                {
                    sPRV[z] = Choose(z, "Pravas", "Nasta", "Mrit", "Jaya",
                        "Hasya", "Rati", "Mud", "Supat",
                        "Bhukat", "Javar", "Kamp", "Sthir");
                }
                ctx.iX = VbCInt(FNR(FNFR(ctx.dPlt[iAvsta] / 30.0) * 30.0 / 2.5 + 1.0, 12.0));
                if (ctx.iX == 0) ctx.iX = 12;
                sPravas[iAvsta] = Left(sPRV[ctx.iX] + Space(ctx.iSp), ctx.iSp);

                for (int z = 1; z <= 12; z++)
                {
                    sShaynAvas[z] = Left(Choose(z, "Shyan", "Upvesn", "Ntrpani", "Prkasn",
                        "Gaman", "Agman", "Sahavas", "Agam",
                        "Bhojan", "Nrtlips", "Kautik", "Nidra") + Space(ctx.iSp), ctx.iSp);
                }
                iaNkt[iAvsta] = VbCInt(FNTGR(3.0 / 40.0 * ctx.dPlt[iAvsta] + 1.0));
                iaGN[iAvsta] = VbCInt(FNR(FNTGR(FNFR(ctx.dPlt[iAvsta] / 30.0) * 30.0 / 3.333 + 1.0), 12.0));
                iaAvstha[iAvsta] = VbCInt(FNR(iaNkt[3] * iAvsta - 1 * iaGN[iAvsta] + iaNkt[3] + VbCInt(ctx.dBirthIstKalGp) + FNTGR(ctx.dPltS[1]) + 1, 12.0));
                if (iaAvstha[iAvsta] == 0) iaAvstha[iAvsta] = 12;
                sShaynAvas[iAvsta] = sShaynAvas[iaAvstha[iAvsta]];
            }

            for (int z = 1; z <= 10; z++)
                ctx.iRasi[z] = (int)(FNTGR(FNQ(ctx.dPlt[z])) + 1);
            Uchadi_Avasthas(ctx);

            for (int z = 2; z <= 9; z++)
            {
                if (ctx.iRasi[z] == 1 || ctx.iRasi[z] == 8 || ctx.iRasi[z] == 10 || ctx.iRasi[z] == 11)
                    sDipatadi[z] = "Khal   ";
                else if (ctx.iRasi[z] == 3 || ctx.iRasi[z] == 6 || ctx.iRasi[z] == 9 || ctx.iRasi[z] == 12 || ctx.iRasi[z] == 2 || ctx.iRasi[z] == 7)
                    sDipatadi[z] = "Shant  ";

                switch (ctx.sUchhadi_Avstha[z])
                {
                    case "Ucha": sDipatadi[z] = "Dipat"; break;
                    case "Neecha": sDipatadi[z] = "Deen"; break;
                    case "Swa": sDipatadi[z] = "Swast"; break;
                    case "Mitra": sDipatadi[z] = "Harshit"; break;
                    case "Satru": sDipatadi[z] = "AtiDuki"; break;
                }
                if (ctx.iUA[z] == 1) sDipatadi[z] = "Krodhi";
                if (z != 4 && z != 8)
                {
                    if (ctx.iRasi[z] == ctx.iRasi[4] || ctx.iRasi[z] == ctx.iRasi[8]) sDipatadi[z] = "Vikal";
                }
                sDipatadi[z] = Left(sDipatadi[z] + Space(ctx.iSp), ctx.iSp);
            }

            ctx.iLM = 5;
            ctx.Txt = ""; ctx.Txt1 = "";
            tt(ctx, "");
            tt(ctx, "");
            tt(ctx, "");
            PrintTxtCentered50(ctx, "VARIOUS AVASTHAS ETC.OF PLANETS");
            PrintTxtCentered50(ctx, "===============================");
            tt(ctx, "");
            ctx.iSp = 10;
            ctx.iLnl = 87;
            for (int z = 1; z <= 9; z++)
                ctx.Txt += Left(Choose(z, "AVSTH", "SUR", "CHN", "MGL", "BUD", "GUR", "SUK", "SAN", "RAH") + Space(ctx.iSp), ctx.iSp);
            tt(ctx, Space(ctx.iLM) + ctx.Txt);
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            ctx.Txt = ""; ctx.Txt1 = "";

            for (int iAvsta = 1; iAvsta <= 9; iAvsta++)
            {
                ctx.Txt1 = Left(Choose(iAvsta, "NATRL", "BALYA", "JAGRT", "AROHI", "CHAR", "STHIR", "PRAVAS", "SHAYAN", "DIPAT") + Space(ctx.iSp), ctx.iSp);
                switch (iAvsta)
                {
                    case 1: for (int iPlt = 2; iPlt <= 9; iPlt++) ctx.Txt += sNasrgik[iPlt]; break;
                    case 2: for (int iPlt = 2; iPlt <= 9; iPlt++) ctx.Txt += sBalyadi[iPlt]; break;
                    case 3: for (int iPlt = 2; iPlt <= 9; iPlt++) ctx.Txt += sJagrtadi[iPlt]; break;
                    case 4: for (int iPlt = 2; iPlt <= 9; iPlt++) ctx.Txt += sArohi[iPlt]; break;
                    case 5: for (int iPlt = 2; iPlt <= 9; iPlt++) ctx.Txt += sCharadiResult[iPlt]; break;
                    case 6: for (int iPlt = 2; iPlt <= 9; iPlt++) ctx.Txt += sCharadiList[iPlt]; break;
                    case 7: for (int iPlt = 2; iPlt <= 9; iPlt++) ctx.Txt += sPravas[iPlt]; break;
                    case 8: for (int iPlt = 2; iPlt <= 9; iPlt++) ctx.Txt += sShaynAvas[iPlt]; break;
                    case 9: for (int iPlt = 2; iPlt <= 9; iPlt++) ctx.Txt += sDipatadi[iPlt]; break;
                }
                tt(ctx, Space(ctx.iLM) + ctx.Txt1 + ctx.Txt);
                ctx.Txt = "";
            }
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            Print_NewPage(ctx);
        }

        // =====================================================================
        // iPanchadhaKinshukadi.vb
        // =====================================================================

        public static void Panchadha_Matri_Calc(AstroContext ctx)
        {
            var iPanchMatri = new int[9, 9];
            var iTemp = new int[9, 9];
            var SR1 = new int[9]; var CN1 = new int[9]; var MG1 = new int[9]; var BD1 = new int[9];
            var GR1 = new int[9]; var SK1 = new int[9]; var SN1 = new int[9];

            PrintTopMargin6Rows(ctx);
            PrintTxtCentered50(ctx, "PANCHADHA MAITRI & KINSHUKADI SANGYA");
            PrintTxtCentered50(ctx, "====================================");

            SR1[3] = 1; SR1[4] = 1; SR1[5] = 0; SR1[6] = 1; SR1[7] = -1; SR1[8] = -1;
            CN1[2] = 1; CN1[4] = 0; CN1[5] = 1; CN1[6] = 0; CN1[7] = 0; CN1[8] = 0;
            MG1[2] = 1; MG1[3] = 1; MG1[6] = 1; MG1[5] = -1; MG1[7] = 0; MG1[8] = 0;
            BD1[2] = 1; BD1[3] = -1; BD1[4] = 0; BD1[6] = 0; BD1[7] = 1; BD1[8] = 0;
            GR1[2] = 1; GR1[3] = 1; GR1[4] = 1; GR1[5] = -1; GR1[7] = -1; GR1[8] = 0;
            SK1[2] = -1; SK1[3] = -1; SK1[4] = 0; SK1[5] = 1; SK1[6] = 0; SK1[8] = 1;
            SN1[2] = -1; SN1[3] = -1; SN1[4] = -1; SN1[5] = 1; SN1[6] = 0; SN1[7] = 1;

            for (int z = 2; z <= 8; z++)
            {
                if (z != 2) iPanchMatri[2, z] = SR1[z];
                if (z != 3) iPanchMatri[3, z] = CN1[z];
                if (z != 4) iPanchMatri[4, z] = MG1[z];
                if (z != 5) iPanchMatri[5, z] = BD1[z];
                if (z != 6) iPanchMatri[6, z] = GR1[z];
                if (z != 7) iPanchMatri[7, z] = SK1[z];
                if (z != 8) iPanchMatri[8, z] = SN1[z];
            }

            for (int z = 2; z <= 8; z++)
                for (int y = 2; y <= 8; y++)
                    iTemp[z, y] = iPanchMatri[z, y];

            FillPanchMatriNames(ctx, iPanchMatri);
            Panchadha_Maitri_Printing(ctx, "NAISARGIC MAITRI CHAKRA");

            for (int z = 2; z <= 8; z++)
                ctx.iRasi[z] = (int)(FNTGR(ctx.dPlt[z] / 30.0) + 1);

            for (int z = 2; z <= 8; z++)
            {
                for (int y = 2; y <= 8; y++)
                {
                    ctx.iX = iFNR(ctx.iRasi[y] - ctx.iRasi[z], 12);
                    iPanchMatri[z, y] = ((ctx.iX >= 1 && ctx.iX <= 3) || (ctx.iX >= 10 && ctx.iX <= 12)) ? 1 : -1;
                }
            }
            FillPanchMatriNames(ctx, iPanchMatri);
            Panchadha_Maitri_Printing(ctx, "TATKALIK MAITRI CHAKRA");

            for (int z = 2; z <= 8; z++)
                for (int y = 2; y <= 8; y++)
                    iPanchMatri[z, y] = iTemp[z, y] + iPanchMatri[z, y];

            FillPanchMatriNames(ctx, iPanchMatri);
            Panchadha_Maitri_Printing(ctx, "PANCHADHA MAITRI CHAKRA");
        }

        private static void FillPanchMatriNames(AstroContext ctx, int[,] iPanchMatri)
        {
            for (int iK = 2; iK <= 8; iK++)
            {
                for (int z = 2; z <= 8; z++)
                {
                    int v = iPanchMatri[iK, z];
                    if (v == 0) ctx.sPanchMatri[iK, z] = "Neutral";
                    else if (v == -1) ctx.sPanchMatri[iK, z] = "Enemy";
                    else if (v == 1) ctx.sPanchMatri[iK, z] = "Friend";
                    else if (v == 2) ctx.sPanchMatri[iK, z] = "G.Friend";
                    else if (v == -2) ctx.sPanchMatri[iK, z] = "G.Enemy";
                }
            }
        }

        private static void Panchadha_Maitri_Printing(AstroContext ctx, string sMatriTableTitle)
        {
            int localSp = 10; // Shadows ctx.iSp intentionally as in VB6
            ctx.iLM = 10;
            ctx.iDescM = 12;
            ctx.iLnl = 80;
            tt(ctx, "");
            PrintTxtCentered50(ctx, sMatriTableTitle);
            PrintTxtCentered50(ctx, "-----------------------");
            tt(ctx, Space(ctx.iLM) + Ql("PLANET", ctx.iDescM) + Ql("SURYA", localSp) + Ql("CHANDRA", localSp) + Ql("MANGALA", localSp) + Ql("BUDHA", localSp) + Ql("GURU", localSp) + Ql("SHUKRA", localSp) + Ql("SHANI", localSp));
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            localSp = 8;
            for (int iPltAspecting = 2; iPltAspecting <= 8; iPltAspecting++)
            {
                ctx.Txt = Left(Choose(iPltAspecting, "", "SURYA's  ", "CHANDRA's ", "MANGALA's ", "BUDHA's", "GURU's", "SHUKRA's", "SHANI's ") + Space(ctx.iDescM), ctx.iDescM);
                ctx.Txt = Space(ctx.iLM) + ctx.Txt;
                for (int iPlt = 2; iPlt <= 8; iPlt++)
                    ctx.Txt += Ql(ctx.sPanchMatri[iPltAspecting, iPlt], localSp) + Space(2);
                tt(ctx, ctx.Txt);
            }
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "="));
        }

        public static void KinshukAdi_Sangya(AstroContext ctx)
        {
            var iOwnRsi1st = new int[11]; var iOwnRsi2nd = new int[11]; var iUchRsi = new int[11]; var iRsiLrd = new int[13];
            var iBhedakAdiNum = new int[17]; var iParijatAdiNum = new int[11]; var iKinshukAdiNum = new int[9];
            var sBhedak_Adi = new string[17]; var sParijat_Adi = new string[17]; var sKinshuk_Adi = new string[17];

            iOwnRsi1st[2] = 5;
            iOwnRsi1st[3] = 4; iOwnRsi1st[4] = 1; iOwnRsi2nd[4] = 8; iOwnRsi1st[5] = 3;
            iOwnRsi2nd[5] = 6; iOwnRsi1st[6] = 9; iOwnRsi2nd[6] = 12; iOwnRsi1st[7] = 2;
            iOwnRsi2nd[7] = 7; iOwnRsi1st[8] = 10; iOwnRsi2nd[8] = 11;
            iUchRsi[2] = 1; iUchRsi[3] = 2; iUchRsi[4] = 10; iUchRsi[5] = 6;
            iUchRsi[6] = 4; iUchRsi[7] = 12; iUchRsi[8] = 7;
            iRsiLrd[1] = 4; iRsiLrd[2] = 7; iRsiLrd[3] = 5;
            iRsiLrd[4] = 3; iRsiLrd[5] = 2; iRsiLrd[6] = 5;
            iRsiLrd[7] = 7; iRsiLrd[8] = 4; iRsiLrd[9] = 6;
            iRsiLrd[10] = 8; iRsiLrd[11] = 8; iRsiLrd[12] = 6;

            for (int iPt = 2; iPt <= 8; iPt++)
            {
                for (int vrg16 = 1; vrg16 <= 16; vrg16++)
                {
                    int s = ctx.iSodsVrg[vrg16, iPt];
                    bool hit = s == iUchRsi[iPt] || s == iOwnRsi1st[iPt] || s == iOwnRsi2nd[iPt] || ctx.sPanchMatri[iPt, iRsiLrd[s]] == "G.Friend";
                    if (hit) iBhedakAdiNum[iPt] += 1;

                    if (vrg16 != 4 && vrg16 != 11 && vrg16 != 12 && vrg16 != 13 && vrg16 != 14 && vrg16 != 15)
                    {
                        if (hit) iParijatAdiNum[iPt] += 1;
                    }
                    if (vrg16 != 4 && vrg16 != 7 && vrg16 != 10 && vrg16 != 11 && vrg16 != 12 && vrg16 != 13 && vrg16 != 14 && vrg16 != 15 && vrg16 != 16)
                    {
                        if (hit) iKinshukAdiNum[iPt] += 1;
                    }
                }
            }

            for (int z = 2; z <= 16; z++)
            {
                ctx.Txt = Choose(z, "", "BHEDAK", "KUSUM", "NAGPUSAY",
                    "KANDUK", "KERAL", "KALAP", "CHANDANVAN", "PURANCHANDER",
                    "UCHAISRAVA", "DHANVANTARI", "SURYAKANT", "VIDRUM",
                    "SHAKRASIMHASAN", "GOLOKAM", "SRIVALLABH");
                sBhedak_Adi[z] = Left(ctx.Txt + Space(11), 11);
            }
            for (int z = 2; z <= 10; z++)
            {
                ctx.Txt = Choose(z, "", "PARIJAT", "UTTAM", "GOPURAM",
                    "SIMHASAN", "PARAVAT", "DEVLOK", "BRAHAMLOK", "SAKARVAHAN",
                    "SRIDHAM");
                sParijat_Adi[z] = Left(ctx.Txt + Space(11), 11);
            }
            for (int z = 2; z <= 7; z++)
            {
                ctx.Txt = Choose(z, "", "KINSHUK", "VYANJAN", "CHAMAR",
                    "CHHATAR", "KUNDAL", "MUKUT");
                sKinshuk_Adi[z] = Left(ctx.Txt + Space(11), 11);
            }

            ctx.iDescM = 20;
            ctx.iSp = 20;
            tt(ctx, "");
            PrintTxtCentered50(ctx, "KINSHUKADI DEFINITIONS");
            PrintTxtCentered50(ctx, "======================");
            tt(ctx, Space(ctx.iLM) + Ql("PLANET", ctx.iDescM) + Ql("IN SODAMSHVARG", ctx.iSp) + Ql("IN DASHVARG", ctx.iSp) + "IN SAPTAMSVARG");
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            for (int z = 2; z <= 8; z++)
            {
                tt(ctx, Space(ctx.iLM) +
                    Ql(UCase(ctx.sPltNamFulHin[z]), ctx.iDescM) +
                    Ql(sBhedak_Adi[iBhedakAdiNum[z]], ctx.iSp) +
                    Ql(sParijat_Adi[iParijatAdiNum[z]], ctx.iSp) +
                    Ql(sKinshuk_Adi[iKinshukAdiNum[z]], ctx.iSp));
            }
            Print_NewPage(ctx);
        }

        // =====================================================================
        // jUpGrahLgnCalcPrn.vb
        // =====================================================================

        public static void UpGrahas_Lagnas_Objects(AstroContext ctx)
        {
            var dUpGrahSr = new double[7];
            var dUpGrahBP = new double[12];
            var dUpGrahMantresvr = new double[9];
            var dF1 = new double[9];
            var sUpgrhSr = new string[9];
            var sUpGrahBP = new string[12];
            var sUpGrahMantresvr = new string[9];

            ctx.iSp = 10;

            for (int z = 1; z <= 8; z++)
            {
                sUpgrhSr[z] = Choose(z, "DHOOM", "INDERCHAAP", "VYATIPAAT", "PRIVESH", "SHIKHI(UpKetu,Chap)", "-", "-", "-");
                sUpGrahMantresvr[z] = Choose(z, "KAAL", "PARIDHI", "MRITYU", "ARDH-PRAHAR", "YAMA-KANTAK", "KODAND", "MANDI", "-");
                sUpGrahBP[z] = Choose(z, "KAAL", "PARIDHI", "MRITYU", "ARDH-PRAHAR", "YAMA-KANTAK", "-", "GULIK", "-");
            }

            double dRatriMaan = 60.0 - ctx.dDinmaan;

            dUpGrahSr[1] = FNR(ctx.dPlt[2] + 133.333333, 360.0);
            dUpGrahSr[2] = FNR(dUpGrahSr[1] + 180.0, 360.0);
            dUpGrahSr[3] = FNR(360.0 - dUpGrahSr[1], 360.0);
            dUpGrahSr[4] = FNR(dUpGrahSr[3] + 180.0, 360.0);
            dUpGrahSr[5] = FNR(ctx.dPlt[2] - 30.0, 360.0);
            dUpGrahSr[6] = ctx.dPlt[2];

            for (int z = 1; z <= 8; z++)
            {
                if (ctx.dBirthIstKalGp < ctx.dDinmaan)
                    dF1[z] = FNR(-4 * ctx.iVaarAnkHindu + 4 * z - 28, 30.0) * ctx.dDinmaan / 30.0;
                else
                    dF1[z] = FNR(-4 * ctx.iVaarAnkHindu + 4 * z - 14, 30.0) * dRatriMaan / 30.0 + ctx.dDinmaan;

                double dSidTimU = ctx.dSiderealTime + (FNR(dF1[z] - ctx.dBirthIstKalGp, 60.0) * 6.0);
                ctx.dX = FNAT(0.9174 * FNTN(dSidTimU) + 0.398 * FNTN(ctx.dLatt) / FNCS(dSidTimU)) + 90.0 + dSidTimU - FNAT(FNTN(dSidTimU)) - ctx.dAyanamsa;
                dUpGrahMantresvr[z] = FNR(ctx.dX, 360.0);
            }

            for (int z = 1; z <= 8; z++)
            {
                if (ctx.dBirthIstKalGp < ctx.dDinmaan)
                    dF1[z] = FNR(z - ctx.iVaarAnkHindu - 2, 8.0) * ctx.dDinmaan / 8.0;
                else
                    dF1[z] = FNR(z - 4 - ctx.iVaarAnkHindu, 8.0) * dRatriMaan / 8.0 + ctx.dDinmaan;

                double dSidTimU = ctx.dSiderealTime + (FNR(dF1[z] - ctx.dBirthIstKalGp, 60.0) / 2.5) * 15.0;
                ctx.dX = FNAT(0.9174 * FNTN(dSidTimU) + 0.398 * FNTN(FNDG(ctx, ctx.dLatt)) / FNCS(dSidTimU)) + 90.0 + dSidTimU - FNAT(FNTN(dSidTimU)) - ctx.dAyanamsa;
                dUpGrahBP[z] = FNR(ctx.dX, 360.0);
            }

            Mean_Planets(ctx, ctx.dJDF);

            ctx.iDescM = 20;
            ctx.iLM = 10;
            ctx.iSp = 20;

            PrintTopMargin6Rows(ctx);
            PrintTxtCentered50(ctx, "DHOOMADI / GULIKADI UPGRAHAS (Aprakashita Graha, Chhaya Graha or Objects)");
            PrintTxtCentered50(ctx, "AND SPECIAL LAGANAS WITH PRANPADESHTA");
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "="));
            tt(ctx, "");

            PrintTxtCentered50(ctx, "DHOOMADI UPGRAHAS (SUN BASED SHADOWY PLANETS)");
            PrintUpGrahTitle(ctx);
            for (int z = 1; z <= 6; z += 2)
            {
                ctx.Txt = Space(ctx.iLM) + Ql(sUpgrhSr[z], ctx.iDescM) + Ql(Format_RAKV(ctx, FNQ(dUpGrahSr[z])), ctx.iSp);
                if (z != 5)
                    ctx.Txt += Ql(sUpgrhSr[z + 1], ctx.iDescM) + Ql(Format_RAKV(ctx, FNQ(dUpGrahSr[z + 1])), ctx.iSp);
                tt(ctx, ctx.Txt);
            }

            tt(ctx, ""); tt(ctx, "");
            PrintTxtCentered50(ctx, "GULIKADI UPGRAHAS (As per Mantreshwar)");
            PrintUpGrahTitle(ctx);
            for (int z = 1; z <= 8; z += 2)
            {
                ctx.Txt = Space(ctx.iLM) + Ql(sUpGrahMantresvr[z], ctx.iDescM) + Ql(Format_RAKV(ctx, FNQ(dUpGrahMantresvr[z])), ctx.iSp);
                if (z != 7)
                    ctx.Txt += Ql(sUpGrahMantresvr[z + 1], ctx.iDescM) + Ql(Format_RAKV(ctx, FNQ(dUpGrahMantresvr[z + 1])), ctx.iSp);
                tt(ctx, ctx.Txt);
            }

            tt(ctx, ""); tt(ctx, "");
            PrintTxtCentered50(ctx, "GULIKADI UPGRAHAS (As per Sage Parashar)");
            PrintUpGrahTitle(ctx);
            for (int z = 1; z <= 8; z += 2)
            {
                ctx.Txt = Space(ctx.iLM) + Ql(sUpGrahBP[z], ctx.iDescM) + Ql(Format_RAKV(ctx, FNQ(dUpGrahBP[z])), ctx.iSp);
                if (z != 5 && z != 7)
                    ctx.Txt += Ql(sUpGrahBP[z + 1], ctx.iDescM) + Ql(Format_RAKV(ctx, FNQ(dUpGrahBP[z + 1])), ctx.iSp);
                tt(ctx, ctx.Txt);
            }

            tt(ctx, ""); tt(ctx, "");
            PrintTxtCentered50(ctx, "VARIOUS SPECIAL LAGNAS OR OBJECTS(According to Sage Parashar)");
            PrintUpGrahTitle(ctx);
            for (int z = 1; z <= 6; z += 2)
            {
                ctx.Txt = Choose(z, "PRANPAD", "PRANPADEST(Ghati)", "BHAVA LAGNA", "GHATI LAGNA", "HORA LAGNA", "VARNAD LAGNA");
                ctx.dX = Choose(z, ctx.dPranPadLgn, ctx.dPranPadIshat, ctx.dBhavLgn, ctx.dGhatiLgn, ctx.dHoraLgn, ctx.dVrndLgn);
                ctx.Txt1 = Choose(z + 1, "PRANPAD", "PRANPADEST(Ghati)", "BHAVA LAGNA", "GHATI LAGNA", "HORA LAGNA", "VARNAD LAGNA");
                ctx.dY = Choose(z + 1, ctx.dPranPadLgn, ctx.dPranPadIshat, ctx.dBhavLgn, ctx.dGhatiLgn, ctx.dHoraLgn, ctx.dVrndLgn);
                tt(ctx, Space(ctx.iLM) + Ql(ctx.Txt, ctx.iDescM) + Ql(Format_RAKV(ctx, FNQ(ctx.dX)), ctx.iSp) + Ql(ctx.Txt1, ctx.iDescM) + Ql(Format_RAKV(ctx, FNQ(ctx.dY)), ctx.iSp));
            }

            tt(ctx, ""); tt(ctx, "");
            PrintTxtCentered50(ctx, "MADHYAM SPASTA GRAHAS (MEAN PLANETS)");
            PrintUpGrahTitle(ctx);
            for (int z = 2; z <= 8; z += 2)
            {
                tt(ctx, Space(ctx.iLM) + Ql(ctx.sPltNamFulHin[z], ctx.iDescM) + Ql(Format_RAKV(ctx, FNQ(ctx.dMeanPlanet[z])), ctx.iSp) +
                    Ql(ctx.sPltNamFulHin[z + 1], ctx.iDescM) + Ql(Format_RAKV(ctx, FNQ(ctx.dMeanPlanet[z + 1])), ctx.iSp));
            }

            tt(ctx, ""); tt(ctx, "");
            PrintTxtCentered50(ctx, "SHEEGHROCHA OF GRAHAS");
            tt(ctx, Space(ctx.iLM) + "(Somewhat aphelion, speed of planet is the slowest & the farthest point from Sun)");
            PrintUpGrahTitle(ctx);
            for (int z = 4; z <= 8; z += 2)
            {
                ctx.Txt = Space(ctx.iLM) + Ql(ctx.sPltNamFulHin[z], ctx.iDescM) + Ql(Format_RAKV(ctx, FNQ(ctx.dShighroch[z])), ctx.iSp);
                if (z != 8)
                    ctx.Txt += Ql(ctx.sPltNamFulHin[z + 1], ctx.iDescM) + Ql(Format_RAKV(ctx, FNQ(ctx.dShighroch[z + 1])), ctx.iSp);
                tt(ctx, ctx.Txt);
            }

            Print_NewPage(ctx);
        }

        private static void PrintUpGrahTitle(AstroContext ctx)
        {
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            tt(ctx, Space(ctx.iLM) + Ql("UPGRAHA", ctx.iDescM) + Ql("Rs An Ka Vikala", ctx.iSp) + Ql("UPGRAHA", ctx.iDescM) + Ql("Rs An Ka Vikala", ctx.iSp));
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
        }
    }
}
