using System;
using System.Collections.Generic;
using static Core.Calculations.AstronomyFunctions;
using static Core.Calculations.GenAndPrintFunctions;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    public sealed class BioRhythmRow
    {
        public string CycleName { get; set; } = string.Empty; // PHYSICAL, EMOTIONAL, INTELLECTUAL
        public int CycleIndex { get; set; }
        public string[] AscendingDates { get; set; } = Array.Empty<string>();
        public string[] DescendingDates { get; set; } = Array.Empty<string>();
    }

    public sealed class BioRhythmResult
    {
        public double BirthJulianDay { get; set; }
        public double CurrentJulianDay { get; set; }
        public long DaysElapsed { get; set; }
        public string ReportText { get; set; } = string.Empty;
        public List<BioRhythmRow> PhysicalRows { get; } = new List<BioRhythmRow>();
        public List<BioRhythmRow> EmotionalRows { get; } = new List<BioRhythmRow>();
        public List<BioRhythmRow> IntellectualRows { get; } = new List<BioRhythmRow>();
    }

    /// <summary>
    /// Port of sBioRhythms.vb. Preserves exact 23 / 28 / 33-day calculations,
    /// column spacing (Qr/Ql), and column-2 sPhyCyDt reuse in Physical Cycle.
    /// </summary>
    public static class BioRhythmsEngine
    {
        public static BioRhythmResult Calculate(AstroContext ctx)
        {
            if (ctx == null) throw new ArgumentNullException(nameof(ctx));

            double dJDF = DT2JD(ctx.dtBirth);
            ctx.dJDF = dJDF;
            DateTime now = ctx.Now;
            double dJD_Current = DT2JD(now);
            long lDIF = (long)Math.Round(dJD_Current - dJDF, 0, MidpointRounding.AwayFromZero);

            double dPhysical_Cycle = dJD_Current + (23 - (lDIF % 23));
            double dEmotional_Cycle = dJD_Current + (28 - (lDIF % 28));
            double dIntellectual_Cycle = dJD_Current + (33 - (lDIF % 33));

            var res = new BioRhythmResult
            {
                BirthJulianDay = dJDF,
                CurrentJulianDay = dJD_Current,
                DaysElapsed = lDIF
            };

            ctx.iDescM = 16;
            ctx.iSp = 18;
            ctx.iLnl = 80;
            string sAsc = "Asc. ";
            string sDes = "Desc.";
            ctx.Tx = string.Empty;

            Print_Page_Title(ctx, "PHYSICAL CYCLE");
            string sPhyCyDt = string.Empty;
            for (int z = 1; z <= 16; z++)
            {
                dPhysical_Cycle += 1;
                sPhyCyDt = JD2DT(ctx, dPhysical_Cycle);
                string c1 = sPhyCyDt;
                string txAsc = Qr(sPhyCyDt, ctx.iSp);

                dPhysical_Cycle += 9;
                // Legacy sBioRhythms.vb line 47 intentionally omits sPhyCyDt = JD2DT(dPhysical_Cycle) on col 2
                string c2 = sPhyCyDt;
                txAsc += Qr(sPhyCyDt, ctx.iSp);

                dPhysical_Cycle += 1;
                sPhyCyDt = JD2DT(ctx, dPhysical_Cycle);
                string c3 = sPhyCyDt;
                txAsc += Qr(sPhyCyDt, ctx.iSp);

                dPhysical_Cycle += 1;
                sPhyCyDt = JD2DT(ctx, dPhysical_Cycle);
                string c4 = sPhyCyDt;
                txAsc += Qr(sPhyCyDt, ctx.iSp);

                dPhysical_Cycle += 1;
                sPhyCyDt = JD2DT(ctx, dPhysical_Cycle);
                string d1 = sPhyCyDt;
                string txDes = Qr(sPhyCyDt, ctx.iSp);

                dPhysical_Cycle += 9;
                sPhyCyDt = JD2DT(ctx, dPhysical_Cycle);
                string d2 = sPhyCyDt;
                txDes += Qr(sPhyCyDt, ctx.iSp);

                dPhysical_Cycle += 1;
                sPhyCyDt = JD2DT(ctx, dPhysical_Cycle);
                string d3 = sPhyCyDt;
                txDes += Qr(sPhyCyDt, ctx.iSp);

                ctx.Tx += "\r\n" + Ql(sAsc, ctx.iSp - 10) + txAsc + "\r\n";
                ctx.Tx += "\r\n" + Ql(sDes, ctx.iSp - 10) + txDes + "\r\n";

                res.PhysicalRows.Add(new BioRhythmRow
                {
                    CycleName = "PHYSICAL",
                    CycleIndex = z,
                    AscendingDates = new[] { c1, c2, c3, c4 },
                    DescendingDates = new[] { d1, d2, d3 }
                });
            }
            ctx.Tx += "\f";

            Print_Page_Title(ctx, "EMOTIONAL CYCLE");
            for (int z = 1; z <= 12; z++)
            {
                dEmotional_Cycle += 1;
                string c1 = JD2DT(ctx, dEmotional_Cycle);
                string txAsc = Qr(c1, ctx.iSp);

                dEmotional_Cycle += 9;
                string c2 = JD2DT(ctx, dEmotional_Cycle);
                txAsc += Qr(c2, ctx.iSp);

                dEmotional_Cycle += 1;
                string c3 = JD2DT(ctx, dEmotional_Cycle);
                txAsc += Qr(c3, ctx.iSp);

                dEmotional_Cycle += 1;
                string c4 = JD2DT(ctx, dEmotional_Cycle);
                txAsc += Qr(c4, ctx.iSp);

                dEmotional_Cycle += 1;
                string d1 = JD2DT(ctx, dEmotional_Cycle);
                string txDes = Qr(d1, ctx.iSp);

                dEmotional_Cycle += 9;
                string d2 = JD2DT(ctx, dEmotional_Cycle);
                txDes += Qr(d2, ctx.iSp);

                dEmotional_Cycle += 1;
                string d3 = JD2DT(ctx, dEmotional_Cycle);
                txDes += Qr(d3, ctx.iSp);

                ctx.Tx += "\r\n" + Ql(sAsc, ctx.iSp - 10) + txAsc + "\r\n";
                ctx.Tx += "\r\n" + Ql(sDes, ctx.iSp - 10) + txDes + "\r\n";

                res.EmotionalRows.Add(new BioRhythmRow
                {
                    CycleName = "EMOTIONAL",
                    CycleIndex = z,
                    AscendingDates = new[] { c1, c2, c3, c4 },
                    DescendingDates = new[] { d1, d2, d3 }
                });
            }
            for (int z = 1; z <= 15; z++) ctx.Tx += "\r";
            ctx.Tx += "\f";

            Print_Page_Title(ctx, "INTELLECTUAL CYCLE");
            for (int z = 1; z <= 12; z++)
            {
                dIntellectual_Cycle += 1;
                string c1 = JD2DT(ctx, dIntellectual_Cycle);
                string txAsc = Qr(c1, ctx.iSp);

                dIntellectual_Cycle += 9;
                string c2 = JD2DT(ctx, dIntellectual_Cycle);
                txAsc += Qr(c2, ctx.iSp);

                dIntellectual_Cycle += 1;
                string c3 = JD2DT(ctx, dIntellectual_Cycle);
                txAsc += Qr(c3, ctx.iSp);

                dIntellectual_Cycle += 1;
                string c4 = JD2DT(ctx, dIntellectual_Cycle);
                txAsc += Qr(c4, ctx.iSp);

                dIntellectual_Cycle += 1;
                string d1 = JD2DT(ctx, dIntellectual_Cycle);
                string txDes = Qr(d1, ctx.iSp);

                dIntellectual_Cycle += 9;
                string d2 = JD2DT(ctx, dIntellectual_Cycle);
                txDes += Qr(d2, ctx.iSp);

                dIntellectual_Cycle += 1;
                string d3 = JD2DT(ctx, dIntellectual_Cycle);
                txDes += Qr(d3, ctx.iSp);

                ctx.Tx += "\r\n" + Ql(sAsc, ctx.iSp - 10) + txAsc + "\r\n";
                ctx.Tx += "\r\n" + Ql(sDes, ctx.iSp - 10) + txDes + "\r\n";

                res.IntellectualRows.Add(new BioRhythmRow
                {
                    CycleName = "INTELLECTUAL",
                    CycleIndex = z,
                    AscendingDates = new[] { c1, c2, c3, c4 },
                    DescendingDates = new[] { d1, d2, d3 }
                });
            }

            res.ReportText = ctx.Tx;
            return res;
        }

        public static string Print_Page_Title(AstroContext ctx, string sPageTitle)
        {
            ctx.Tx += Space(5) + (ctx.sCompanyName ?? string.Empty);
            ctx.Tx += "\r\n\r\n";
            string txt = "CRITICAL DATES FOR " + (ctx.sNativeName ?? string.Empty).ToUpperInvariant() + " AS PER BIORYTHMS THEORY";
            ctx.Tx += "\r\n" + Space(Math.Max(0, 40 - txt.Length / 2)) + txt;
            ctx.Tx += "\r\n" + Space(Math.Max(0, 40 - (sPageTitle ?? string.Empty).Length / 2)) + (sPageTitle ?? string.Empty);
            ctx.Tx += "\r\n\r\n\r\n";
            ctx.Tx += "\r\n" + StrDup(ctx.iLnl, '-') + "\r";
            ctx.Tx += Ql("Ascending/", ctx.iDescM) + Ql("Half-critical", ctx.iSp) + Ql("Half-critical", ctx.iSp) + Ql("Critical", ctx.iSp) + Ql("Critical", ctx.iSp);
            ctx.Tx += "\r\n" + Ql("Des.Curve", ctx.iDescM) + Ql("dates", ctx.iSp) + Ql("dates", ctx.iSp) + Ql("dates", ctx.iSp) + Ql("dates", ctx.iSp);
            ctx.Tx += "\r\n" + StrDup(ctx.iLnl, '-');
            return ctx.Tx;
        }
    }
}
