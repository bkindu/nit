using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace NirmalaHoroscope
{
    internal abstract class Block
    {
        public abstract float Measure(Graphics g, float width);
        public abstract void Draw(Graphics g, RectangleF r);
        public bool KeepWithNext;
        /// <summary>If true, start a new page before placing this block (when page already has content).</summary>
        public bool ForceNewPage;
    }

    // ---------------------------------------------------------------- letterhead
    internal class LetterheadBlock : Block
    {
        HoroscopeData d; Image logo;
        public LetterheadBlock(HoroscopeData d, Image logo) { this.d = d; this.logo = logo; }
        public override float Measure(Graphics g, float w) { return 98; }
        public override void Draw(Graphics g, RectangleF r)
        {
            T.DrawLogo(g, logo, new RectangleF(r.X, r.Y, 82, 88));
            using (Font f = new Font("Georgia", 15f, FontStyle.Bold, GraphicsUnit.Point))
                T.Text(g, d.CompanyName, f, T.Brand, new RectangleF(r.X + 96, r.Y + 4, 360, 26));
            T.Text(g, d.Tagline, T.F(7.5f, true), T.Eco ? T.Navy : ColorTranslator.FromHtml("#B07C1A"), new RectangleF(r.X + 98, r.Y + 32, 340, 14));
            T.Wrap(g, d.SubTagline, T.F(6.5f, false), T.Muted, new RectangleF(r.X + 98, r.Y + 48, 340, 36));
            float x = r.X + 420, y = r.Y + 2, wd = r.Width - 420;
            T.Text(g, d.AstrologerName + "  \u2022  " + d.AstrologerTitle, T.F(9, true), T.Navy, new RectangleF(x, y, wd, 15), StringAlignment.Far, StringAlignment.Center);
            T.Text(g, d.Phone + (string.IsNullOrEmpty(d.Note) ? "" : "   (" + d.Note + ")"), T.F(7.5f, true), T.Brand, new RectangleF(x, y + 16, wd, 14), StringAlignment.Far, StringAlignment.Center);
            for (int i = 0; i < d.AddressLines.Count; i++)
                T.Text(g, d.AddressLines[i], T.F(6.5f, false), T.Ink, new RectangleF(x - 90, y + 30 + i * 13, wd + 90, 13), StringAlignment.Far, StringAlignment.Center);
            T.Text(g, d.Email, T.F(7, false), T.Ink, new RectangleF(x, y + 30 + d.AddressLines.Count * 13, wd, 13), StringAlignment.Far, StringAlignment.Center);
            // brand rule: gold + red like the visiting card
            T.FillRR(g, T.Eco ? T.Gold : T.BrandGold, new RectangleF(r.X, r.Bottom - 12, r.Width, 3), 1);
            T.FillRR(g, T.Eco ? T.Solid(T.Brand) : T.Brand, new RectangleF(r.X, r.Bottom - 8, r.Width, 6), 2);
        }
    }

    // ---------------------------------------------------------------- banner
    internal class BannerBlock : Block
    {
        HoroscopeData d; public BannerBlock(HoroscopeData d) { this.d = d; }
        public override float Measure(Graphics g, float w) { return 118; }
        public override void Draw(Graphics g, RectangleF r)
        {
            Color fg = T.Eco ? T.Navy : Color.White, fg2 = T.Eco ? T.Muted : T.Alpha(Color.White, 215), chipBg = T.Eco ? T.Card : T.Alpha(Color.White, 28);
            if (T.Eco) { T.FillRR(g, Color.White, r, 14); T.StrokeRR(g, T.Navy, 1.4f, r, 14); }
            else using (LinearGradientBrush lg = new LinearGradientBrush(r, T.Navy, ColorTranslator.FromHtml("#B3141A"), 20f))
            using (GraphicsPath p = T.RR(r, 14)) g.FillPath(lg, p);
            T.FillRR(g, T.Gold, new RectangleF(r.X, r.Y + 20, 5, 78), 2);
            T.Text(g, "J A N A M   K U N D A L I   R E P O R T", T.F(7, true), T.Eco ? ColorTranslator.FromHtml("#B07C1A") : T.Gold, new RectangleF(r.X + 24, r.Y + 10, 400, 16));
            T.Text(g, d.Name, T.F(20, true), fg, new RectangleF(r.X + 24, r.Y + 26, 450, 36));
            string sub = d.Gender + "  \u2022  " + d.BirthDateTime.ToString("dd MMM yyyy, hh:mm:ss tt", System.Globalization.CultureInfo.InvariantCulture)
                       + "  \u2022  " + d.BirthPlace;
            T.Text(g, sub, T.F(8.5f, false), fg2, new RectangleF(r.X + 24, r.Y + 66, 460, 18));
            T.Text(g, d.Latitude + "   " + d.Longitude, T.F(7.5f, false), T.Eco ? T.Muted : T.Alpha(Color.White, 150), new RectangleF(r.X + 24, r.Y + 86, 460, 16));
            // chips
            string[,] chips = { { "LAGNA", d.LagnaName }, { "RASHI", d.Rashi }, { "NAKSHATRA", d.Nakshatra } };
            for (int i = 0; i < 3; i++)
            {
                RectangleF c = new RectangleF(r.Right - 190, r.Y + 12 + i * 34, 172, 29);
                T.FillRR(g, chipBg, c, 8);
                T.Text(g, chips[i, 0], T.F(6.5f, true), T.Eco ? ColorTranslator.FromHtml("#B07C1A") : T.Gold, new RectangleF(c.X + 12, c.Y, 70, c.Height));
                T.Text(g, chips[i, 1], T.F(9, true), fg, new RectangleF(c.X + 78, c.Y, 90, c.Height));
            }
        }
    }

    // ---------------------------------------------------------------- section title
    internal class TitleBlock : Block
    {
        string t, s; public TitleBlock(string t, string sub) { this.t = t; s = sub; KeepWithNext = true; }
        public override float Measure(Graphics g, float w) { return 32; }
        public override void Draw(Graphics g, RectangleF r)
        {
            T.FillRR(g, T.Gold, new RectangleF(r.X, r.Y + 5, 5, 22), 2);
            T.Text(g, t, T.F(11.5f, true), T.Navy, new RectangleF(r.X + 14, r.Y + 2, 400, 28));
            if (s != null) T.Text(g, s, T.F(7.5f, false), T.Muted, new RectangleF(r.X + 200, r.Y + 2, r.Width - 200, 28), StringAlignment.Far, StringAlignment.Center);
            using (Pen p = new Pen(T.Line, 1)) g.DrawLine(p, r.X, r.Bottom - 1, r.Right, r.Bottom - 1);
        }
    }

    // ---------------------------------------------------------------- key-value card
    internal class KeyValueBlock : Block
    {
        string title; List<KeyValue> kv; int cols;
        public KeyValueBlock(string title, List<KeyValue> kv, int cols) { this.title = title; this.kv = kv; this.cols = cols; }
        int Rows() { return (kv.Count + cols - 1) / cols; }
        public override float Measure(Graphics g, float w) { return 34 + Rows() * 20 + 6; }
        public override void Draw(Graphics g, RectangleF r)
        {
            T.FillRR(g, T.Card, r, 10);
            T.Text(g, title.ToUpperInvariant(), T.F(8, true), T.Gold, new RectangleF(r.X + 16, r.Y + 8, 300, 20));
            int rows = Rows(); float cw = (r.Width - 32) / cols;
            for (int i = 0; i < kv.Count; i++)
            {
                int col = i / rows, row = i % rows;
                float x = r.X + 16 + col * cw, y = r.Y + 30 + row * 20;
                T.Text(g, kv[i].Key, T.F(8.5f, false), T.Muted, new RectangleF(x, y, cw * 0.42f, 20));
                T.Text(g, kv[i].Value, T.F(9, true), T.Ink, new RectangleF(x + cw * 0.42f, y, cw * 0.58f - 8, 20));
                using (Pen p = new Pen(T.Line, 0.6f)) g.DrawLine(p, x, y + 20, x + cw - 14, y + 20);
            }
        }
    }

    // ---------------------------------------------------------------- Kundali + planet table
    internal class KundaliBlock : Block
    {
        HoroscopeData d; public KundaliBlock(HoroscopeData d) { this.d = d; }
        public override float Measure(Graphics g, float w) { return 294; }

        static PointF[] Poly(float x, float y, float s, params float[] f)
        {
            PointF[] p = new PointF[f.Length / 2];
            for (int i = 0; i < p.Length; i++) p[i] = new PointF(x + f[i * 2] * s, y + f[i * 2 + 1] * s);
            return p;
        }

        public override void Draw(Graphics g, RectangleF r)
        {
            float S = 280, x0 = r.X, y0 = r.Y + 4;
            // house centres (fractions of S) and shapes
            float[][] ctr = {
                new float[]{0.5f,0.25f}, new float[]{0.25f,0.083f}, new float[]{0.083f,0.25f}, new float[]{0.25f,0.5f},
                new float[]{0.083f,0.75f}, new float[]{0.25f,0.917f}, new float[]{0.5f,0.75f}, new float[]{0.75f,0.917f},
                new float[]{0.917f,0.75f}, new float[]{0.75f,0.5f}, new float[]{0.917f,0.25f}, new float[]{0.75f,0.083f} };
            T.FillRR(g, Color.White, new RectangleF(x0 - 2, y0 - 2, S + 4, S + 4), 6);
            // light tint on kendra houses (1,4,7,10)
            using (SolidBrush tint = new SolidBrush(T.Alpha(T.Gold, 40)))
            {
                g.FillPolygon(tint, Poly(x0, y0, S, 0.5f, 0, 0.25f, 0.25f, 0.5f, 0.5f, 0.75f, 0.25f));
                g.FillPolygon(tint, Poly(x0, y0, S, 0, 0.5f, 0.25f, 0.25f, 0.5f, 0.5f, 0.25f, 0.75f));
                g.FillPolygon(tint, Poly(x0, y0, S, 0.5f, 1, 0.25f, 0.75f, 0.5f, 0.5f, 0.75f, 0.75f));
                g.FillPolygon(tint, Poly(x0, y0, S, 1, 0.5f, 0.75f, 0.25f, 0.5f, 0.5f, 0.75f, 0.75f));
            }
            using (Pen pen = new Pen(T.Navy, 1.6f))
            {
                g.DrawRectangle(pen, x0, y0, S, S);
                g.DrawLine(pen, x0, y0, x0 + S, y0 + S); g.DrawLine(pen, x0 + S, y0, x0, y0 + S);
                g.DrawPolygon(pen, Poly(x0, y0, S, 0.5f, 0, 1, 0.5f, 0.5f, 1, 0, 0.5f));
            }
            int lagna = d.LagnaSign;
            using (Font fn = T.F(7.5f, false)) using (Font fp = T.F(9, true))
                for (int h = 1; h <= 12; h++)
                {
                    float cx = x0 + ctr[h - 1][0] * S, cy = y0 + ctr[h - 1][1] * S;
                    int sign = (lagna + h - 1) % 12 + 1;
                    List<PlanetRow> in_h = new List<PlanetRow>();
                    foreach (PlanetRow p in d.Planets) if (p.House == h) in_h.Add(p);
                    int lines = (in_h.Count + 1) / 2;
                    float total = 11 + lines * 13;
                    float top = cy - total / 2;
                    T.Text(g, sign.ToString(), fn, T.Muted, new RectangleF(cx - 20, top, 40, 11), StringAlignment.Center, StringAlignment.Center);
                    for (int i = 0; i < in_h.Count; i++)
                    {
                        int line = i / 2, inLine = Math.Min(2, in_h.Count - line * 2);
                        float off = (i % 2 - (inLine - 1) / 2f) * 27;
                        T.Text(g, in_h[i].Code, fp, T.PlanetColor(in_h[i].Code), new RectangleF(cx + off - 15, top + 12 + line * 13, 30, 13), StringAlignment.Center, StringAlignment.Center);
                    }
                }
            // table
            float tx = x0 + S + 22, tw = r.Width - S - 22;
            string[] hdr = { "Planet", "Sign", "Degree", "Nakshatra", "Dignity" };
            float[] cw = { 0.20f, 0.20f, 0.14f, 0.26f, 0.20f };
            T.FillRR(g, T.HeadBg, new RectangleF(tx, y0, tw, 26), 7);
            float cx0 = tx;
            for (int c = 0; c < 5; c++)
            {
                T.Text(g, hdr[c], T.F(8, true), T.HeadFg, new RectangleF(cx0 + (c == 0 ? 22 : 8), y0, tw * cw[c], 26));
                cx0 += tw * cw[c];
            }
            for (int i = 0; i < d.Planets.Count; i++)
            {
                PlanetRow p = d.Planets[i]; float y = y0 + 28 + i * 24.5f;
                if (i % 2 == 0) T.FillRR(g, T.Card, new RectangleF(tx, y, tw, 24), 5);
                using (SolidBrush b = new SolidBrush(T.PlanetColor(p.Code))) g.FillEllipse(b, tx + 8, y + 7.5f, 9, 9);
                string[] vals = { p.Name + (p.Retrograde ? " (R)" : ""), T.Signs[p.Sign], p.Degree,
                    p.NakshatraNo > 0 ? T.Naks[p.NakshatraNo - 1] + " " + p.Pada : "", p.Dignity };
                cx0 = tx;
                for (int c = 0; c < 5; c++)
                {
                    float xx = cx0 + (c == 0 ? 22 : 8);
                    Color col = T.Ink;
                    if (c == 4) col = p.Dignity == "Exalted" || p.Dignity == "Own sign" ? T.Green : p.Dignity == "Debilitated" || p.Dignity == "Enemy" ? T.Red : T.Muted;
                    T.Text(g, vals[c], T.F(8.5f, c == 0 || c == 4), col, new RectangleF(xx, y, tw * cw[c] - 4, 24));
                    cx0 += tw * cw[c];
                }
            }
            T.Text(g, "Chart numbers = sign no. (1 = Mesha). Shaded = Kendra. (R) = retrograde.", T.F(7.5f, false), T.Muted,
                new RectangleF(tx, y0 + 28 + 10 * 24.5f + 2, tw, 16));
        }
    }

    // ---------------------------------------------------------------- Life area table with bars
    internal class LifeAreaBlock : Block
    {
        HoroscopeData d; public LifeAreaBlock(HoroscopeData d) { this.d = d; }
        public override float Measure(Graphics g, float w) { return 34 + d.LifeAreas.Count * 31 + 6; }
        public override void Draw(Graphics g, RectangleF r)
        {
            T.FillRR(g, T.HeadBg, new RectangleF(r.X, r.Y, r.Width, 26), 7);
            T.Text(g, "#", T.F(8, true), T.HeadFg, new RectangleF(r.X + 10, r.Y, 20, 26));
            T.Text(g, "LIFE AREA", T.F(8, true), T.HeadFg, new RectangleF(r.X + 40, r.Y, 200, 26));
            T.Text(g, "STRENGTH", T.F(8, true), T.HeadFg, new RectangleF(r.X + 280, r.Y, 200, 26));
            T.Text(g, "RESULT", T.F(8, true), T.HeadFg, new RectangleF(r.X + r.Width - 96, r.Y, 90, 26), StringAlignment.Center, StringAlignment.Center);
            for (int i = 0; i < d.LifeAreas.Count; i++)
            {
                LifeArea a = d.LifeAreas[i]; float y = r.Y + 32 + i * 31; Color col = T.ForPercent(a.Percent);
                if (i % 2 == 0) T.FillRR(g, T.Card, new RectangleF(r.X, y - 2, r.Width, 31), 6);
                using (SolidBrush b = new SolidBrush(T.Solid(col))) g.FillEllipse(b, r.X + 8, y + 2, 22, 22);
                T.Text(g, a.No.ToString(), T.F(8.5f, true), T.OnSolid(col), new RectangleF(r.X + 8, y + 2, 22, 22), StringAlignment.Center, StringAlignment.Center);
                T.Text(g, a.Title, T.F(9, true), T.Ink, new RectangleF(r.X + 40, y - 1, 235, 15));
                T.Text(g, a.Subtitle, T.F(7.5f, false), T.Muted, new RectangleF(r.X + 40, y + 12, 235, 13));
                float bx = r.X + 280, bw = 235;
                T.FillRR(g, T.Line, new RectangleF(bx, y + 8, bw, 9), 4.5f);
                RectangleF fill = new RectangleF(bx, y + 8, Math.Max(9, bw * a.Percent / 100f), 9);
                using (LinearGradientBrush lg = new LinearGradientBrush(new RectangleF(fill.X, fill.Y, fill.Width + 1, fill.Height + 1), T.Alpha(col, 120), T.Solid(col), 0f))
                using (GraphicsPath gp = T.RR(fill, 4.5f)) g.FillPath(lg, gp);
                T.Text(g, a.Percent + "%", T.F(9, true), col, new RectangleF(bx + bw + 6, y, 40, 26));
                RectangleF chip = new RectangleF(r.X + r.Width - 92, y + 4, 80, 19);
                T.FillRR(g, T.Alpha(col, 40), chip, 9.5f);
                T.Text(g, a.Label, T.F(8, true), col, chip, StringAlignment.Center, StringAlignment.Center);
            }
        }
    }

    // ---------------------------------------------------------------- radar + planet strength
    internal class StrengthBlock : Block
    {
        HoroscopeData d; public StrengthBlock(HoroscopeData d) { this.d = d; }
        public override float Measure(Graphics g, float w) { return 290; }
        public override void Draw(Graphics g, RectangleF r)
        {
            float cx = r.X + 150, cy = r.Y + 145, R = 108; int n = d.LifeAreas.Count;
            T.FillRR(g, T.Card, new RectangleF(r.X, r.Y, 310, 285), 12);
            T.Text(g, "HOUSE STRENGTH RADAR", T.F(8, true), T.Gold, new RectangleF(r.X + 14, r.Y + 8, 250, 16));
            using (Pen ring = new Pen(T.Line, 1))
            {
                for (int k = 1; k <= 4; k++)
                {
                    PointF[] pts = new PointF[n];
                    for (int i = 0; i < n; i++) { double a = -Math.PI / 2 + 2 * Math.PI * i / n; pts[i] = new PointF(cx + (float)(Math.Cos(a) * R * k / 4), cy + 12 + (float)(Math.Sin(a) * R * k / 4)); }
                    g.DrawPolygon(ring, pts);
                }
                for (int i = 0; i < n; i++) { double a = -Math.PI / 2 + 2 * Math.PI * i / n; g.DrawLine(ring, cx, cy + 12, cx + (float)(Math.Cos(a) * R), cy + 12 + (float)(Math.Sin(a) * R)); }
            }
            PointF[] v = new PointF[n];
            for (int i = 0; i < n; i++) { double a = -Math.PI / 2 + 2 * Math.PI * i / n; float rr = R * d.LifeAreas[i].Percent / 100f; v[i] = new PointF(cx + (float)(Math.Cos(a) * rr), cy + 12 + (float)(Math.Sin(a) * rr)); }
            using (SolidBrush b = new SolidBrush(T.Alpha(T.Teal, 90))) g.FillPolygon(b, v);
            using (Pen p = new Pen(T.Teal, 2)) g.DrawPolygon(p, v);
            for (int i = 0; i < n; i++)
            {
                double a = -Math.PI / 2 + 2 * Math.PI * i / n;
                using (SolidBrush b = new SolidBrush(T.ForPercent(d.LifeAreas[i].Percent))) g.FillEllipse(b, v[i].X - 3.5f, v[i].Y - 3.5f, 7, 7);
                float lx = cx + (float)(Math.Cos(a) * (R + 17)), ly = cy + 12 + (float)(Math.Sin(a) * (R + 14));
                T.Text(g, "H" + (i + 1), T.F(8, true), T.Navy, new RectangleF(lx - 14, ly - 8, 28, 16), StringAlignment.Center, StringAlignment.Center);
            }
            // planets
            float px = r.X + 332, pw = r.Width - 332;
            T.Text(g, "PLANET STRENGTH", T.F(8, true), T.Gold, new RectangleF(px, r.Y + 6, 250, 16));
            for (int i = 0; i < d.PlanetStrengths.Count; i++)
            {
                PlanetStrength s = d.PlanetStrengths[i]; float y = r.Y + 30 + i * 36; Color col = T.ForPercent(s.Percent);
                T.Text(g, s.Name, T.F(9.5f, true), T.Ink, new RectangleF(px, y, 120, 16));
                T.Text(g, s.Meaning, T.F(7.5f, false), T.Muted, new RectangleF(px, y + 15, 200, 14));
                T.Text(g, s.Percent + "%", T.F(11, true), col, new RectangleF(px + pw - 60, y - 2, 60, 18), StringAlignment.Far, StringAlignment.Center);
                T.Text(g, s.Label, T.F(7.5f, true), col, new RectangleF(px + pw - 120, y + 17, 120, 12), StringAlignment.Far, StringAlignment.Center);
                T.FillRR(g, T.Line, new RectangleF(px + 205, y + 22, pw - 215 - 60, 6), 3);
                T.FillRR(g, col, new RectangleF(px + 205, y + 22, (pw - 275) * s.Percent / 100f, 6), 3);
            }
        }
    }

    // ---------------------------------------------------------------- Shadbala chart
    internal class ShadbalaBlock : Block
    {
        HoroscopeData d; public ShadbalaBlock(HoroscopeData d) { this.d = d; }
        public override float Measure(Graphics g, float w) { return 206; }
        public override void Draw(Graphics g, RectangleF r)
        {
            string[] names = { "Surya", "Chandra", "Mangala", "Budha", "Guru", "Shukra", "Shani" };
            string[] codes = { "Su", "Mo", "Ma", "Me", "Ju", "Ve", "Sa" };
            T.FillRR(g, T.Card, r, 12);
            T.Text(g, "SHADBALA (RUPA) - OBTAINED vs REQUIRED", T.F(8, true), T.Gold, new RectangleF(r.X + 16, r.Y + 8, 400, 16));
            // legend
            T.FillRR(g, T.Teal, new RectangleF(r.Right - 300, r.Y + 11, 10, 10), 2); T.Text(g, "Meets requirement", T.F(7.5f, false), T.Muted, new RectangleF(r.Right - 286, r.Y + 8, 100, 16));
            T.FillRR(g, T.Red, new RectangleF(r.Right - 180, r.Y + 11, 10, 10), 2); T.Text(g, "Below requirement", T.F(7.5f, false), T.Muted, new RectangleF(r.Right - 166, r.Y + 8, 100, 16));
            float gx = r.X + 40, gy = r.Y + 36, gw = r.Width - 60, gh = 122, max = 10;
            using (Pen gl = new Pen(T.Line, 0.8f))
                for (int k = 0; k <= 5; k++)
                {
                    float yy = gy + gh - gh * k / 5f;
                    g.DrawLine(gl, gx, yy, gx + gw, yy);
                    T.Text(g, (k * 2).ToString(), T.F(7.5f, false), T.Muted, new RectangleF(r.X + 8, yy - 8, 26, 16), StringAlignment.Far, StringAlignment.Center);
                }
            float slot = gw / 7f;
            for (int i = 0; i < 7; i++)
            {
                double v = d.ShadbalaRupa[i], req = d.ShadbalaRequired[i];
                Color col = v >= req ? T.Teal : T.Red;
                float bw = 30, bx = gx + slot * i + slot / 2 - bw / 2;
                float bh = (float)(gh * v / max);
                RectangleF bar = new RectangleF(bx, gy + gh - bh, bw, bh);
                using (LinearGradientBrush lg = new LinearGradientBrush(new RectangleF(bar.X, bar.Y, bar.Width, bar.Height + 1), T.Solid(col), T.Alpha(T.Solid(col), 140), 90f))
                using (GraphicsPath gp = T.RR(bar, 4)) g.FillPath(lg, gp);
                T.Text(g, v.ToString("0.00"), T.F(7.5f, true), T.OnSolid(col), new RectangleF(bx - 4, bar.Y + 3, bw + 8, 14), StringAlignment.Center, StringAlignment.Center);
                float ry = gy + gh - (float)(gh * req / max);
                using (Pen mp = new Pen(T.Navy, 2)) g.DrawLine(mp, bx - 7, ry, bx + bw + 7, ry);
                using (SolidBrush b = new SolidBrush(T.PlanetColor(codes[i]))) g.FillEllipse(b, bx + 4, gy + gh + 8, 8, 8);
                T.Text(g, names[i], T.F(8.5f, true), T.Ink, new RectangleF(bx + 13, gy + gh + 4, 60, 16));
            }
            using (Pen mp = new Pen(T.Navy, 2)) g.DrawLine(mp, r.Right - 70, r.Y + 28, r.Right - 56, r.Y + 28);
            T.Text(g, "Required", T.F(7.5f, false), T.Muted, new RectangleF(r.Right - 52, r.Y + 20, 50, 16));
        }
    }

    // ---------------------------------------------------------------- Ashtakvarga chart
    internal class AshtakBlock : Block
    {
        HoroscopeData d; public AshtakBlock(HoroscopeData d) { this.d = d; }
        public override float Measure(Graphics g, float w) { return 222; }
        public override void Draw(Graphics g, RectangleF r)
        {
            T.FillRR(g, T.Card, r, 12);
            T.Text(g, "SARVASHTAKVARGA - POINTS BY SIGN", T.F(8, true), T.Gold, new RectangleF(r.X + 16, r.Y + 8, 400, 16));
            float gx = r.X + 36, gy = r.Y + 36, gw = r.Width - 56, gh = 140, max = 50;
            using (Pen gl = new Pen(T.Line, 0.8f))
                for (int k = 0; k <= 5; k++)
                {
                    float yy = gy + gh - gh * k / 5f; g.DrawLine(gl, gx, yy, gx + gw, yy);
                    T.Text(g, (k * 10).ToString(), T.F(7.5f, false), T.Muted, new RectangleF(r.X + 6, yy - 8, 26, 16), StringAlignment.Far, StringAlignment.Center);
                }
            float slot = gw / 12f;
            for (int i = 0; i < 12; i++)
            {
                int v = d.SarvaAshtak[i]; Color col = v >= 28 ? T.Blue : T.Amber;
                float bw = 28, bx = gx + slot * i + (slot - bw) / 2, bh = gh * v / max;
                RectangleF bar = new RectangleF(bx, gy + gh - bh, bw, bh);
                using (GraphicsPath gp = T.RR(bar, 4)) using (SolidBrush b = new SolidBrush(T.Solid(col))) g.FillPath(b, gp);
                if (i == d.LagnaSign) T.StrokeRR(g, T.Gold, 2.2f, new RectangleF(bar.X - 2, bar.Y - 2, bar.Width + 4, bar.Height + 4), 5);
                T.Text(g, v.ToString(), T.F(8, true), col, new RectangleF(bx - 6, bar.Y - 16, bw + 12, 14), StringAlignment.Center, StringAlignment.Center);
                T.Text(g, T.SignShort[i], T.F(8, i == d.LagnaSign), T.Ink, new RectangleF(bx - 8, gy + gh + 4, bw + 16, 14), StringAlignment.Center, StringAlignment.Center);
            }
            float ay = gy + gh - gh * 28f / max;
            using (Pen p = new Pen(T.Red, 1.2f)) { p.DashStyle = DashStyle.Dash; g.DrawLine(p, gx, ay, gx + gw, ay); }
            T.Text(g, "- - Average 28", T.F(7.5f, true), T.Red, new RectangleF(gx + gw + 2 - 70, gy - 12, 70, 14), StringAlignment.Far, StringAlignment.Center);
            T.Text(g, "Gold outline = Lagna sign. Blue = at/above average, amber = below.", T.F(7.5f, false), T.Muted, new RectangleF(r.X + 16, r.Bottom - 20, 500, 16));
        }
    }

    // ---------------------------------------------------------------- Dasha card
    internal class DashaBlock : Block
    {
        DashaPeriod p; DateTime now;
        public DashaBlock(DashaPeriod p, DateTime now) { this.p = p; this.now = now; }
        int Rows() { return (p.Antar.Count + 2) / 3; }
        public override float Measure(Graphics g, float w) { return 42 + Rows() * 46 + 6; }
        public override void Draw(Graphics g, RectangleF r)
        {
            bool running = now >= p.Start && now < p.End;
            T.FillRR(g, running ? ColorTranslator.FromHtml(T.Eco ? "#FFFBF2" : "#FFF7E6") : T.Card, r, 12);
            if (running) T.StrokeRR(g, T.Gold, 1.5f, r, 12);
            T.Text(g, p.Planet + " Mahadasha", T.F(11, true), T.Navy, new RectangleF(r.X + 16, r.Y + 6, 250, 28));
            T.Text(g, T.Date(p.Start) + "  \u2192  " + T.Date(p.End), T.F(8.5f, false), T.Muted, new RectangleF(r.X + 170, r.Y + 6, 260, 28));
            if (running)
            {
                RectangleF c = new RectangleF(r.Right - 100, r.Y + 10, 84, 20);
                T.FillRR(g, T.Solid(T.Gold), c, 10); T.Text(g, "RUNNING", T.F(7.5f, true), T.OnSolid(T.Gold), c, StringAlignment.Center, StringAlignment.Center);
            }
            float cw = (r.Width - 32 - 16) / 3f;
            for (int i = 0; i < p.Antar.Count; i++)
            {
                AntarDasha a = p.Antar[i]; int row = i / 3, col = i % 3;
                RectangleF c = new RectangleF(r.X + 16 + col * (cw + 8), r.Y + 40 + row * 46, cw, 40);
                bool cur = now >= a.Start && now < a.End, past = a.End <= now;
                T.FillRR(g, cur ? T.Solid(T.Gold) : Color.White, c, 8);
                if (cur && T.Eco) T.StrokeRR(g, T.Gold, 1.4f, c, 8);
                if (!cur) T.StrokeRR(g, T.Line, 1, c, 8);
                Color tc = cur ? T.OnSolid(T.Gold) : (past ? T.Muted : T.Ink);
                T.Text(g, p.Planet + " - " + a.Planet, T.F(8.5f, true), tc, new RectangleF(c.X + 10, c.Y + 3, c.Width - 16, 18));
                T.Text(g, T.Date(a.Start) + " - " + T.Date(a.End), T.F(7.5f, false), cur ? T.OnSolid(T.Gold) : T.Muted, new RectangleF(c.X + 10, c.Y + 20, c.Width - 12, 16));
            }
        }
    }

    // ---------------------------------------------------------------- Yoga card
    internal class YogaBlock : Block
    {
        YogaItem y; float h = 52;
        public YogaBlock(YogaItem y) { this.y = y; }
        public override float Measure(Graphics g, float w)
        {
            SizeF sz; using (Font f = T.F(8.5f, false)) sz = g.MeasureString(y.Description, f, (int)(w - 300));
            h = Math.Max(40, 14 + sz.Height + 16); return h;
        }
        public override void Draw(Graphics g, RectangleF r)
        {
            Color c = !y.Formed ? T.Muted : (y.Major ? T.Gold : T.Teal);
            T.FillRR(g, T.Card, r, 10); T.FillRR(g, c, new RectangleF(r.X, r.Y, 6, r.Height), 3);
            T.Text(g, y.Title, T.F(9.5f, true), T.Navy, new RectangleF(r.X + 18, r.Y, 200, r.Height));
            T.Wrap(g, y.Description, T.F(8.5f, false), T.Ink, new RectangleF(r.X + 225, r.Y + 9, r.Width - 225 - 80, r.Height - 10));
            RectangleF chip = new RectangleF(r.Right - 66, r.Y + r.Height / 2 - 9, 56, 18);
            T.FillRR(g, T.Alpha(c, 40), chip, 9);
            T.Text(g, !y.Formed ? "ABSENT" : (y.Major ? "MAJOR" : "SPECIFIC"), T.F(7, true), c, chip, StringAlignment.Center, StringAlignment.Center);
        }
    }

    // ---------------------------------------------------------------- pair of mini kundlis (legacy Print2Kundlies)
    internal class MiniKundaliPairBlock : Block
    {
        ExtraChart left, right;
        public MiniKundaliPairBlock(ExtraChart a, ExtraChart b) { left = a; right = b; }
        // Compact 2-up so ~4 pairs fit per A4 (desktop Shodasha / special lagna layout).
        public override float Measure(Graphics g, float w) { return 248; }
        public override void Draw(Graphics g, RectangleF r)
        {
            float gap = 14, half = (r.Width - gap) / 2f;
            DrawOne(g, new RectangleF(r.X, r.Y, half, r.Height), left);
            if (right != null)
                DrawOne(g, new RectangleF(r.X + half + gap, r.Y, half, r.Height), right);
        }

        static void DrawOne(Graphics g, RectangleF r, ExtraChart c)
        {
            if (c == null) return;
            T.FillRR(g, T.Card, r, 10);
            T.Text(g, c.Title ?? "", T.F(9, true), T.Navy, new RectangleF(r.X + 10, r.Y + 6, r.Width - 20, 16));
            if (!string.IsNullOrEmpty(c.Subtitle))
                T.Text(g, c.Subtitle, T.F(6.5f, false), T.Muted, new RectangleF(r.X + 10, r.Y + 22, r.Width - 20, 12));
            float S = Math.Min(r.Width - 24, r.Height - 48);
            float x0 = r.X + (r.Width - S) / 2f, y0 = r.Y + 40;
            float[][] hpos = {
                new float[]{0.5f,0.25f}, new float[]{0.25f,0.083f}, new float[]{0.083f,0.25f}, new float[]{0.25f,0.5f},
                new float[]{0.083f,0.75f}, new float[]{0.25f,0.917f}, new float[]{0.5f,0.75f}, new float[]{0.75f,0.917f},
                new float[]{0.917f,0.75f}, new float[]{0.75f,0.5f}, new float[]{0.917f,0.25f}, new float[]{0.75f,0.083f} };
            using (Pen pen = new Pen(T.Navy, 1.2f))
            {
                g.DrawRectangle(pen, x0, y0, S, S);
                g.DrawLine(pen, x0, y0, x0 + S, y0 + S);
                g.DrawLine(pen, x0 + S, y0, x0, y0 + S);
                g.DrawLine(pen, x0 + S / 2f, y0, x0 + S, y0 + S / 2f);
                g.DrawLine(pen, x0 + S, y0 + S / 2f, x0 + S / 2f, y0 + S);
                g.DrawLine(pen, x0 + S / 2f, y0 + S, x0, y0 + S / 2f);
                g.DrawLine(pen, x0, y0 + S / 2f, x0 + S / 2f, y0);
            }
            int lagna = ((c.LagnaSign % 12) + 12) % 12;
            using (Font fn = T.F(6.5f, false))
            using (Font fp = T.F(7.5f, true))
            {
                for (int h = 1; h <= 12; h++)
                {
                    float cx = x0 + hpos[h - 1][0] * S, cy = y0 + hpos[h - 1][1] * S;
                    int sign = (lagna + h - 1) % 12 + 1;
                    T.Text(g, sign.ToString(), fn, T.Muted, new RectangleF(cx - 16, cy - 14, 32, 10), StringAlignment.Center, StringAlignment.Center);
                    string lab = (c.HouseLabels != null && h < c.HouseLabels.Length) ? (c.HouseLabels[h] ?? "") : "";
                    if (lab.Length > 0)
                        T.Text(g, lab, fp, T.Ink, new RectangleF(cx - 36, cy - 2, 72, 18), StringAlignment.Center, StringAlignment.Center);
                }
            }
        }
    }

    // ---------------------------------------------------------------- reading text (DETAILED)
    internal class ReadingTextBlock : Block
    {
        string title, body; float measured = 120;
        public ReadingTextBlock(string title, string body) { this.title = title; this.body = body ?? ""; }
        public override float Measure(Graphics g, float w)
        {
            using (Font f = T.F(8, false))
            {
                SizeF sz = g.MeasureString(body, f, (int)(w - 24));
                measured = Math.Min(920f, 28 + sz.Height + 16);
                if (measured < 80) measured = 80;
            }
            return measured;
        }
        public override void Draw(Graphics g, RectangleF r)
        {
            T.FillRR(g, T.Gold, new RectangleF(r.X, r.Y + 4, 5, 18), 2);
            T.Text(g, title ?? "", T.F(10, true), T.Navy, new RectangleF(r.X + 12, r.Y + 2, r.Width - 20, 22));
            T.Wrap(g, body, T.F(8, false), T.Ink, new RectangleF(r.X + 10, r.Y + 26, r.Width - 20, r.Height - 32));
        }
    }

    // ---------------------------------------------------------------- simple data table
    internal class TableDataBlock : Block
    {
        TableSection t; float h = 80;
        public TableDataBlock(TableSection t) { this.t = t; }
        public override float Measure(Graphics g, float w)
        {
            int rows = t != null && t.Rows != null ? t.Rows.Count : 0;
            h = 28 + 22 + rows * 18 + 8;
            if (h > 980) h = 980;
            return h;
        }
        public override void Draw(Graphics g, RectangleF r)
        {
            if (t == null) return;
            T.FillRR(g, T.Gold, new RectangleF(r.X, r.Y + 4, 5, 18), 2);
            T.Text(g, t.Title ?? "", T.F(10, true), T.Navy, new RectangleF(r.X + 12, r.Y + 2, r.Width - 20, 20));
            if (!string.IsNullOrEmpty(t.Subtitle))
                T.Text(g, t.Subtitle, T.F(7, false), T.Muted, new RectangleF(r.X + r.Width * 0.45f, r.Y + 2, r.Width * 0.55f - 8, 20), StringAlignment.Far, StringAlignment.Center);
            float y = r.Y + 26;
            string[] hdr = t.Headers ?? new string[0];
            int cols = hdr.Length > 0 ? hdr.Length : (t.Rows != null && t.Rows.Count > 0 ? t.Rows[0].Length : 1);
            if (cols < 1) cols = 1;
            float cw = r.Width / cols;
            T.FillRR(g, T.HeadBg, new RectangleF(r.X, y, r.Width, 20), 5);
            for (int c = 0; c < cols && c < hdr.Length; c++)
                T.Text(g, hdr[c], T.F(7.5f, true), T.HeadFg, new RectangleF(r.X + c * cw + 4, y, cw - 6, 20));
            y += 22;
            if (t.Rows == null) return;
            for (int i = 0; i < t.Rows.Count; i++)
            {
                if (y + 16 > r.Bottom) break;
                if (i % 2 == 0) T.FillRR(g, T.Card, new RectangleF(r.X, y, r.Width, 17), 3);
                string[] row = t.Rows[i];
                for (int c = 0; c < cols; c++)
                {
                    string cell = (row != null && c < row.Length) ? (row[c] ?? "") : "";
                    T.Text(g, cell, T.F(7.5f, c == 0), T.Ink, new RectangleF(r.X + c * cw + 4, y, cw - 6, 17));
                }
                y += 18;
            }
        }
    }
}
