using System;
using System.Globalization;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    /// <summary>Port of mMatching.vb (36-part rashi/nakshatra Melapak Sarani).</summary>
    public static class MelapakModule
    {
        private static readonly string[] sRsiNak36 =
        {
            "",
            "1.  Mesha        Aswini  ",
            "      ''         Bharani ",
            "      ''         Kritika ",
            "2.  Vrisha       Kritika ",
            "      ''         Rohini  ",
            "      ''         Mrigsira",
            "3.  Mithuna      Mrigsira",
            "      ''         Ardra   ",
            "      ''         Punarvasu",
            "4.  Karka        Punarvasu",
            "      ''         Pusya",
            "      ''         Aslesha",
            "5.  Simha        Magha  ",
            "      ''         P.Phalg.",
            "      ''         U.Phalg.",
            "6.  Kanya        U.Phalg.",
            "      ''         Hasta   ",
            "      ''         Chitra  ",
            "7.  Tula         Chitra  ",
            "      ''         Swati   ",
            "      ''         Vishakha",
            "8.  Vrischika    Vishakha",
            "      ''         Anuradha",
            "      ''         Jyestha ",
            "9.  Dhanu        Moola   ",
            "      ''         P.Sadha ",
            "      ''         U.Sadha ",
            "10. Makar        U.Sadha ",
            "      ''         Sravana ",
            "      ''         Dhanistha",
            "11. Kumbha       Dhanistha",
            "      ''         Satbhisaj",
            "      ''         P.Bhadra ",
            "12. Meena        P.Bhadra ",
            "     ''          U.Bhadra ",
            "     ''          Revati   "
        };

        public static void Matching_for_27Nak(AstroContext ctx)
        {
            ctx.iLM = 10;
            ctx.iDescM = 12;
            int localSp = 10;
            ctx.iLnl = 80;

            ctx.iRasi[3] = VbCInt(FNTGR(ctx.dPltS[3]) + 1);

            PrintTopMargin6Rows(ctx);
            PrintTxtCentered50(ctx, ctx.sCompanyName);
            PrintTxtCentered50(ctx, "MELAPAK SARANI");

            tt(ctx, "");
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            tt(ctx, Space(ctx.iLM) + Space(4) + Ql("Rasi of", 13) + Ql("Nakshatar", 13) + Ql("Matching", 10) + Ql("Dosha", 10) + Ql("Remarks", 16) + Ql("Percentage", 10));
            tt(ctx, Space(ctx.iLM) + Space(4) + Ql("partner", 13) + Ql("of partner", 13) + "guna");
            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));

            ctx.iX = 1;
            if (ctx.iRasi[3] > 4) ctx.iX = 2;
            if (ctx.iRasi[3] > 8) ctx.iX = 3;
            int sNatives36thPart = ctx.iRasi[3] + ctx.iBirthNakNum - ctx.iX;
            ctx.iX = 0;

            string sDosh = "";
            string sResult = "";

            for (int iPartnerz36thPart = 1; iPartnerz36thPart <= 36; iPartnerz36thPart++)
            {
                string sGunStr;
                if (ctx.sGender == "Female")
                    sGunStr = ctx.Providers.MatchDet?.GetCell(sNatives36thPart, iPartnerz36thPart) ?? "";
                else
                    sGunStr = ctx.Providers.MatchDet?.GetCell(iPartnerz36thPart, sNatives36thPart) ?? "";

                ctx.dX = 0;
                ctx.dY = 0;
                for (int iZ = 1; iZ <= 8; iZ++)
                {
                    ctx.Txt = Mid(sGunStr, iZ, 1);
                    if (ctx.Txt == "A")
                        ctx.dX = 0.5;
                    else if (ctx.Txt == "9")
                        ctx.dX = 1.5;
                    else
                        ctx.dX = string.IsNullOrEmpty(ctx.Txt) ? 0.0 : VbCDbl(ctx.Txt);

                    ctx.dY += ctx.dX;
                }

                if (ctx.dY < 15.0)
                    sResult = "UNSUITABLE";
                else if (ctx.dY > 15.0 && ctx.dY < 18.0)
                    sResult = "MARGINAL";
                else if (ctx.dY >= 18.0 && ctx.dY < 30.0)
                    sResult = "SUITABLE";
                else if (ctx.dY >= 30.0)
                    sResult = "VERY GOOD";

                ctx.dX = Math.Round(ctx.dY / 36.0 * 100.0, 2);
                string sPercent = ctx.dX.ToString("00.00", CultureInfo.InvariantCulture) + " %";

                int iDosNumber = 0;
                ctx.Txt = Mid(sGunStr, 10);
                for (int Z = 1; Z <= Len(ctx.Txt); Z++)
                {
                    iDosNumber += 1;
                    if (Z == 1) sDosh = Left(ctx.Txt, 1);
                    if (Z > 1) sDosh = sDosh + ", " + Mid(ctx.Txt, iDosNumber, 1);
                }

                tt(ctx, Space(ctx.iLM) +
                    Ql(sRsiNak36[iPartnerz36thPart], 30) +
                    Ql(ctx.dY.ToString("00.00", CultureInfo.InvariantCulture), 10) +
                    Ql(sDosh, 10) +
                    Ql(sResult, 15) +
                    sPercent);
                _ = localSp;
            }

            tt(ctx, Space(ctx.iLM) + StrDup(ctx.iLnl, "-"));
            tt(ctx, Space(ctx.iLM) + "Dosh number '0' means that no DOSH (fault) is present in matching.");
            tt(ctx, Space(ctx.iLM) + "  ''    ''  '1' means that GAN DOSH  ''    ''   ''     ''   ");
            tt(ctx, Space(ctx.iLM) + "  ''    ''  '2' means that YONI DOSH ''    ''   ''     ''   ");
            tt(ctx, Space(ctx.iLM) + "  ''    ''  '3' means that NADI DOSH ''    ''   ''     ''   ");
            tt(ctx, Space(ctx.iLM) + "  ''    ''  '4' means that BHAKUT (6-8)    ''   ''     ''   ");
            tt(ctx, Space(ctx.iLM) + "  ''    ''  '5' means that BHAKUT (9-5)    ''   ''     ''   ");
            tt(ctx, Space(ctx.iLM) + "  ''    ''  '6' means that BHAKUT (2-12)   ''   ''     ''   ");
            tt(ctx, Space(ctx.iLM) + "  ''    ''  '7' is meant for FEMALE KUNDALI only");
            tt(ctx, Space(ctx.iLM) + "             (means that nakshatar of KANYA comes before VAR's naksatar");
            tt(ctx, Space(ctx.iLM) + "IN CASE OF 'MARGINAL' MATCHING IN ABOVE TABLE OR  FOR MATCHING WITH");
            tt(ctx, Space(ctx.iLM) + "A SELECTED PARTNER, YOU MAY CONTACT US FOR DEEPER MATCHING.");

            Print_NewPage(ctx);
        }
    }
}
