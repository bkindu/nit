using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

namespace NirmalaHoroscope
{
    /// <summary>
    /// A4 Janam Kundali report (794 x 1123 @96dpi). Web-safe: DrawPage / RenderPage / ExportPng only
    /// (no WinForms dialogs).
    /// </summary>
    public sealed class HoroscopeReport
    {
        public const float PageW = 793.7f, PageH = 1122.5f;   // A4 in 1/96 inch
        const float MarginX = 40, FirstTop = 34, OtherTop = 62, Bottom = 1122.5f - 44, Gap = 10;

        class Placed { public Block B; public float Y; public float H; }

        readonly HoroscopeData data;
        Image logo;
        static Image builtIn;
        static readonly object LogoGate = new object();

        static Image BuiltInLogo()
        {
            if (builtIn != null) return builtIn;
            lock (LogoGate)
            {
                if (builtIn != null) return builtIn;
                try
                {
                    using (Stream st = typeof(HoroscopeReport).Assembly.GetManifestResourceStream("NirmalaHoroscope.logo.png"))
                    {
                        if (st != null)
                        {
                            builtIn = Image.FromStream(st);
                            return builtIn;
                        }
                    }
                }
                catch { }
                return builtIn;
            }
        }

        /// <summary>Optional absolute path used when data.Logo is null and no embedded resource exists.</summary>
        public static string FallbackLogoPath { get; set; }

        readonly List<List<Placed>> pages = new List<List<Placed>>();

        public HoroscopeReport(HoroscopeData data)
        {
            if (data == null) throw new ArgumentNullException("data");
            this.data = data;
            data.Prepare();
            logo = data.Logo != null ? data.Logo : BuiltInLogo();
            if (logo == null && !string.IsNullOrEmpty(FallbackLogoPath) && File.Exists(FallbackLogoPath))
            {
                try { logo = Image.FromFile(FallbackLogoPath); }
                catch { }
            }
            Build();
        }

        /// <summary>true = low-ink colours (white background, light tints, outlines) for printing.</summary>
        public bool InkSaver { get; set; }
        public HoroscopeData Data { get { return data; } }
        public int PageCount { get { return pages.Count; } }

        List<Block> Blocks()
        {
            List<Block> b = new List<Block>();
            b.Add(new LetterheadBlock(data, logo));
            b.Add(new BannerBlock(data));
            if (data.BirthDetails != null && data.BirthDetails.Count > 0)
                b.Add(new KeyValueBlock("Birth details", data.BirthDetails, 2));
            if (data.Panchang != null && data.Panchang.Count > 0)
                b.Add(new KeyValueBlock("Panchang at birth", data.Panchang, 2));
            if (data.RashiDetails != null && data.RashiDetails.Count > 0)
                b.Add(new KeyValueBlock("Rashi & matching attributes", data.RashiDetails, 2));

            b.Add(new TitleBlock("Lagna Kundali & Planetary Positions", "Nirayana (sidereal)"));
            b.Add(new KundaliBlock(data));
            if (data.LifeAreas != null && data.LifeAreas.Count > 0)
            {
                b.Add(new TitleBlock("Life Areas at a Glance", "12 houses - strength in %"));
                b.Add(new LifeAreaBlock(data));
            }
            if (data.PlanetStrengths != null && data.PlanetStrengths.Count > 0)
            {
                b.Add(new TitleBlock("Strength Analysis", "Houses & planets"));
                b.Add(new StrengthBlock(data));
            }
            if (data.ShadbalaRupa != null && data.ShadbalaRupa.Length == 7) b.Add(new ShadbalaBlock(data));
            if (data.SarvaAshtak != null && data.SarvaAshtak.Length == 12) b.Add(new AshtakBlock(data));

            if (data.Dashas != null && data.Dashas.Count > 0)
            {
                b.Add(new TitleBlock("Vimshottari Dasha", "Running period is highlighted"));
                foreach (DashaPeriod p in data.Dashas) b.Add(new DashaBlock(p, data.ReportDate));
            }
            if (data.Yogas != null && data.Yogas.Count > 0)
            {
                b.Add(new TitleBlock("Yogas Found in the Horoscope", "Major & specific combinations"));
                foreach (YogaItem y in data.Yogas) b.Add(new YogaBlock(y));
            }

            if (data.Tables != null)
            {
                foreach (TableSection tb in data.Tables)
                {
                    if (tb == null || tb.Rows == null || tb.Rows.Count == 0) continue;
                    b.Add(new TableDataBlock(tb));
                }
            }

            AddPairedCharts(b, data.SpecialCharts, "Various Special Lagna Kundlis", "Bhav / Ghati / Hora / …", 4);
            AddPairedCharts(b, data.VargaCharts, "SHODASHA VARAGA KUNDALIES (16-Division Charts)", "North Indian · 2 per row", 4);

            // Backward compat if only ExtraCharts filled
            if ((data.SpecialCharts == null || data.SpecialCharts.Count == 0)
                && (data.VargaCharts == null || data.VargaCharts.Count == 0)
                && data.ExtraCharts != null && data.ExtraCharts.Count > 0)
            {
                AddPairedCharts(b, data.ExtraCharts, "Divisional & Special Kundlis", "North Indian · 2 per row", 4);
            }

            if (data.Readings != null && data.Readings.Count > 0)
            {
                b.Add(new TitleBlock("Detailed Readings", "From classical notes"));
                foreach (ReadingSection rd in data.Readings)
                {
                    if (rd == null || string.IsNullOrWhiteSpace(rd.Body)) continue;
                    foreach (string chunk in ChunkText(rd.Body, 2200))
                        b.Add(new ReadingTextBlock(rd.Title, chunk));
                }
            }
            return b;
        }

        /// <summary>Legacy Print2Kundlies: 2 charts/row; ForceNewPage every <paramref name="pairsPerPage"/> pairs.</summary>
        static void AddPairedCharts(List<Block> b, List<ExtraChart> charts, string title, string sub, int pairsPerPage)
        {
            if (charts == null || charts.Count == 0) return;
            b.Add(new TitleBlock(title, sub));
            int pairIndex = 0;
            for (int i = 0; i < charts.Count; i += 2)
            {
                ExtraChart left = charts[i];
                ExtraChart right = (i + 1 < charts.Count) ? charts[i + 1] : null;
                var block = new MiniKundaliPairBlock(left, right);
                if (pairIndex > 0 && pairsPerPage > 0 && (pairIndex % pairsPerPage) == 0)
                    block.ForceNewPage = true;
                b.Add(block);
                pairIndex++;
            }
        }

        static IEnumerable<string> ChunkText(string text, int maxChars)
        {
            if (string.IsNullOrEmpty(text)) yield break;
            text = text.Replace("\r\n", "\n").Trim();
            if (text.Length <= maxChars) { yield return text; yield break; }
            int start = 0;
            while (start < text.Length)
            {
                int len = Math.Min(maxChars, text.Length - start);
                if (start + len < text.Length)
                {
                    int cut = text.LastIndexOf('\n', start + len - 1, len);
                    if (cut < start + maxChars / 2) cut = text.LastIndexOf(' ', start + len - 1, len);
                    if (cut > start) len = cut - start;
                }
                string part = text.Substring(start, len).Trim();
                if (part.Length > 0) yield return part;
                start += len;
                while (start < text.Length && (text[start] == '\n' || text[start] == ' ')) start++;
            }
        }

        void Build()
        {
            float w = PageW - 2 * MarginX;
            using (Bitmap bm = new Bitmap(4, 4))
            using (Graphics g = Graphics.FromImage(bm))
            {
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                List<Block> blocks = Blocks();
                List<Placed> cur = new List<Placed>(); pages.Add(cur);
                float y = FirstTop;
                for (int i = 0; i < blocks.Count; i++)
                {
                    Block bl = blocks[i];
                    float h = bl.Measure(g, w);
                    float need = h;
                    if (bl.KeepWithNext && i + 1 < blocks.Count) need += Gap + blocks[i + 1].Measure(g, w);
                    bool pageHasContent = cur.Count > 0;
                    if (bl.ForceNewPage && pageHasContent)
                    {
                        cur = new List<Placed>(); pages.Add(cur); y = OtherTop;
                        pageHasContent = false;
                    }
                    if (y + need > Bottom && pageHasContent)
                    {
                        cur = new List<Placed>(); pages.Add(cur); y = OtherTop;
                    }
                    Placed p = new Placed(); p.B = bl; p.Y = y; p.H = h; cur.Add(p);
                    y += h + Gap;
                }
            }
        }

        public void DrawPage(Graphics g, int pageIndex)
        {
            if (pageIndex < 0 || pageIndex >= pages.Count) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            T.Eco = InkSaver;
            g.Clear(Color.White);
            float w = PageW - 2 * MarginX;

            if (pageIndex > 0)
            {
                T.FillRR(g, T.HeadBg, new RectangleF(MarginX, 22, w, 26), 8);
                T.DrawLogo(g, logo, new RectangleF(MarginX + 6, 24, 20, 22));
                T.Text(g, data.Name + "  \u2022  Janam Kundali", T.F(8.5f, true), T.HeadFg, new RectangleF(MarginX + 34, 22, 400, 26));
                T.Text(g, T.Date(data.BirthDateTime) + "  \u2022  " + data.BirthPlace, T.F(8, false), T.Eco ? T.Muted : T.Alpha(Color.White, 200),
                    new RectangleF(MarginX + w - 314, 22, 300, 26), StringAlignment.Far, StringAlignment.Center);
            }
            foreach (Placed p in pages[pageIndex])
                p.B.Draw(g, new RectangleF(MarginX, p.Y, w, p.H));

            T.FillRR(g, T.Eco ? T.Gold : T.BrandGold, new RectangleF(MarginX, PageH - 42, w, 3), 1);
            RectangleF band = new RectangleF(MarginX, PageH - 37, w, 24);
            if (T.Eco) T.FillRR(g, T.Brand, new RectangleF(MarginX, PageH - 13, w, 1.5f), 1); else T.FillRR(g, T.Brand, band, 6);
            Color ft = T.Eco ? T.Ink : Color.White;
            string l1 = data.AddressLines != null && data.AddressLines.Count > 0
                ? string.Join("   |   ", data.AddressLines.ToArray())
                : (data.CompanyAddress ?? "");
            T.Text(g, l1, T.F(6.6f, false), ft, new RectangleF(MarginX + 10, PageH - 36, w - 100, 11));
            T.Text(g, data.Phone + "   |   " + data.Email + (string.IsNullOrEmpty(data.Note) ? "" : "   |   " + data.Note), T.F(6.6f, true), ft, new RectangleF(MarginX + 10, PageH - 25, w - 100, 11));
            T.Text(g, "Page " + (pageIndex + 1) + " of " + pages.Count, T.F(8, true), T.Eco ? T.Brand : T.BrandGold,
                new RectangleF(MarginX + w - 90, PageH - 37, 80, T.Eco ? 22 : 24), StringAlignment.Far, StringAlignment.Center);
        }

        public Bitmap RenderPage(int pageIndex, int dpi)
        {
            int wpx = (int)Math.Round(PageW * dpi / 96f), hpx = (int)Math.Round(PageH * dpi / 96f);
            // 24bpp RGB is faster than 32bpp for multi-page PDF / preview
            Bitmap bmp = new Bitmap(wpx, hpx, PixelFormat.Format24bppRgb);
            bmp.SetResolution(dpi, dpi);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                g.ScaleTransform(dpi / 96f, dpi / 96f);
                DrawPage(g, pageIndex);
            }
            return bmp;
        }

        public byte[] RenderPagePng(int pageIndex, int dpi)
        {
            using (Bitmap b = RenderPage(pageIndex, dpi))
            using (MemoryStream ms = new MemoryStream())
            {
                b.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
        }

        public byte[] RenderPageJpeg(int pageIndex, int dpi, long quality)
        {
            using (Bitmap b = RenderPage(pageIndex, dpi))
            using (MemoryStream ms = new MemoryStream())
            {
                ImageCodecInfo jpeg = null;
                foreach (ImageCodecInfo c in ImageCodecInfo.GetImageEncoders())
                {
                    if (c != null && string.Equals(c.MimeType, "image/jpeg", StringComparison.OrdinalIgnoreCase))
                    { jpeg = c; break; }
                }
                if (jpeg != null)
                {
                    using (var enc = new EncoderParameters(1))
                    {
                        enc.Param[0] = new EncoderParameter(Encoder.Quality, quality < 40 ? 40L : (quality > 95 ? 95L : quality));
                        b.Save(ms, jpeg, enc);
                    }
                }
                else b.Save(ms, ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }

        public string[] ExportPng(string folder, int dpi)
        {
            Directory.CreateDirectory(folder);
            string[] files = new string[pages.Count];
            for (int i = 0; i < pages.Count; i++)
            {
                files[i] = Path.Combine(folder, "page_" + (i + 1) + ".png");
                using (Bitmap b = RenderPage(i, dpi)) b.Save(files[i], ImageFormat.Png);
            }
            return files;
        }
    }
}
