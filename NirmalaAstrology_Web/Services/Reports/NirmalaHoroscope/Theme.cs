using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace NirmalaHoroscope
{
    internal static class T
    {
        public static readonly Color Navy = ColorTranslator.FromHtml("#7D0A0F");
        public static readonly Color Gold = ColorTranslator.FromHtml("#E3A900");
        public static readonly Color Brand = ColorTranslator.FromHtml("#9E0005");
        public static readonly Color BrandGold = ColorTranslator.FromHtml("#FFCC00");
        public static readonly Color Teal = ColorTranslator.FromHtml("#1F9D8B");
        public static readonly Color Ink = ColorTranslator.FromHtml("#222B3A");
        public static readonly Color Muted = ColorTranslator.FromHtml("#6B7688");
        public static bool Eco;   // ink-saver mode
        static readonly Color CardN = ColorTranslator.FromHtml("#F3F5F9"), CardE = ColorTranslator.FromHtml("#F9FAFC");
        public static Color Card { get { return Eco ? CardE : CardN; } }
        public static Color HeadBg { get { return Eco ? ColorTranslator.FromHtml("#F7ECEC") : Navy; } }
        public static Color HeadFg { get { return Eco ? Navy : Color.White; } }
        public static Color Solid(Color c) { return Eco ? Blend(c, 0.78) : c; }
        public static Color OnSolid(Color c) { return Eco ? Blend2(c) : Color.White; }
        static Color Blend(Color c, double k) { return Color.FromArgb((int)(c.R + (255 - c.R) * k), (int)(c.G + (255 - c.G) * k), (int)(c.B + (255 - c.B) * k)); }
        static Color Blend2(Color c) { return Color.FromArgb((int)(c.R * 0.6), (int)(c.G * 0.6), (int)(c.B * 0.6)); }
        public static readonly Color Line = ColorTranslator.FromHtml("#DDE3EC");
        public static readonly Color Green = ColorTranslator.FromHtml("#34A56F");
        public static readonly Color Amber = ColorTranslator.FromHtml("#EBA937");
        public static readonly Color Red = ColorTranslator.FromHtml("#D9534F");
        public static readonly Color Blue = ColorTranslator.FromHtml("#3C7DD9");

        public const string Face = "Segoe UI";
        /// <summary>Global size factor so A4 matches the Vivek sample density (compact).</summary>
        public const float SizeScale = 0.88f;
        public static Font F(float size, bool bold)
        {
            float pt = size * SizeScale;
            if (pt < 5.5f) pt = 5.5f;
            return new Font(Face, pt, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point);
        }

        public static Color ForPercent(double p)
        {
            if (p >= 70) return Green;
            if (p >= 50) return Teal;
            if (p >= 35) return Amber;
            return Red;
        }

        public static Color PlanetColor(string code)
        {
            switch (code)
            {
                case "Su": return ColorTranslator.FromHtml("#D9822B");
                case "Mo": return ColorTranslator.FromHtml("#4F6D9A");
                case "Ma": return ColorTranslator.FromHtml("#C0392B");
                case "Me": return ColorTranslator.FromHtml("#2E9E5B");
                case "Ju": return ColorTranslator.FromHtml("#B8860B");
                case "Ve": return ColorTranslator.FromHtml("#B24E9C");
                case "Sa": return ColorTranslator.FromHtml("#3D4A5C");
                case "Ra": return ColorTranslator.FromHtml("#6C5B7B");
                case "Ke": return ColorTranslator.FromHtml("#8A6D3B");
                default: return Navy;
            }
        }

        public static readonly string[] Signs = { "Mesha", "Vrishabha", "Mithuna", "Karka", "Simha", "Kanya", "Tula", "Vrishchika", "Dhanu", "Makara", "Kumbha", "Meena" };
        public static readonly string[] SignShort = { "Mes", "Vri", "Mit", "Kar", "Sim", "Kan", "Tul", "Vrs", "Dha", "Mak", "Kum", "Min" };
        public static readonly string[] Naks = { "Ashwini","Bharani","Krittika","Rohini","Mrigashira","Ardra","Punarvasu","Pushya","Ashlesha","Magha","P.Phalguni","U.Phalguni","Hasta","Chitra","Swati","Vishakha","Anuradha","Jyeshtha","Moola","P.Ashadha","U.Ashadha","Shravana","Dhanishtha","Shatabhisha","P.Bhadrapada","U.Bhadrapada","Revati" };

        public static GraphicsPath RR(RectangleF r, float rad)
        {
            GraphicsPath p = new GraphicsPath();
            float d = Math.Min(rad * 2, Math.Min(r.Width, r.Height));
            if (d <= 0) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void FillRR(Graphics g, Color c, RectangleF r, float rad)
        {
            using (GraphicsPath p = RR(r, rad)) using (SolidBrush b = new SolidBrush(c)) g.FillPath(b, p);
        }
        public static void StrokeRR(Graphics g, Color c, float w, RectangleF r, float rad)
        {
            using (GraphicsPath p = RR(r, rad)) using (Pen pen = new Pen(c, w)) g.DrawPath(pen, p);
        }

        public static void Text(Graphics g, string s, Font f, Color c, RectangleF r, StringAlignment h, StringAlignment v)
        {
            using (StringFormat sf = new StringFormat(StringFormatFlags.NoWrap))
            using (SolidBrush b = new SolidBrush(c))
            {
                sf.Alignment = h; sf.LineAlignment = v; sf.Trimming = StringTrimming.EllipsisCharacter;
                g.DrawString(s, f, b, r, sf);
            }
        }
        public static void Text(Graphics g, string s, Font f, Color c, RectangleF r) { Text(g, s, f, c, r, StringAlignment.Near, StringAlignment.Center); }

        public static void Wrap(Graphics g, string s, Font f, Color c, RectangleF r)
        {
            using (SolidBrush b = new SolidBrush(c)) g.DrawString(s, f, b, r);
        }

        public static void DrawLogo(Graphics g, Image img, RectangleF r)
        {
            if (img == null) return;
            if (!Eco) { g.DrawImage(img, r); return; }
            // ink saver: soft grey logo
            float[][] m = { new float[]{.3f,.3f,.3f,0,0}, new float[]{.59f,.59f,.59f,0,0}, new float[]{.11f,.11f,.11f,0,0}, new float[]{0,0,0,1,0}, new float[]{.18f,.18f,.18f,0,1} };
            using (System.Drawing.Imaging.ImageAttributes ia = new System.Drawing.Imaging.ImageAttributes())
            {
                ia.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix(m));
                g.DrawImage(img, new Rectangle((int)r.X, (int)r.Y, (int)r.Width, (int)r.Height), 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, ia);
            }
        }
        public static Color Alpha(Color c, int a) { return Color.FromArgb(a, c); }
        public static string Date(DateTime d) { return d.ToString("dd MMM yyyy", System.Globalization.CultureInfo.InvariantCulture); }
    }
}
