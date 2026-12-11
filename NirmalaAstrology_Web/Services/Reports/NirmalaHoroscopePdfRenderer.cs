using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using NirmalaHoroscope;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace NirmalaAstrology_Web.Services.Reports
{
    /// <summary>
    /// Renders <see cref="HoroscopeReport"/> pages to a multi-page A4 PDF (210×297 mm).
    /// Uses JPEG page bitmaps (faster / smaller than PNG) for multi-user throughput.
    /// </summary>
    public sealed class NirmalaHoroscopePdfRenderer
    {
        private readonly int _dpi;

        public NirmalaHoroscopePdfRenderer(int dpi = 110)
        {
            _dpi = dpi < 72 ? 72 : (dpi > 150 ? 150 : dpi);
        }

        public byte[] Render(HoroscopeReport report)
        {
            if (report == null) throw new ArgumentNullException("report");

            using (var pdf = new PdfDocument())
            {
                pdf.Info.Title = "Janam Kundali - " + (report.Data != null ? report.Data.Name : "");
                pdf.Info.Author = "Nirmala Astrology";
                pdf.Info.Creator = "NirmalaHoroscope A4 Engine";

                ImageCodecInfo jpegCodec = GetJpegCodec();
                var enc = new EncoderParameters(1);
                enc.Param[0] = new EncoderParameter(Encoder.Quality, 82L);

                for (int i = 0; i < report.PageCount; i++)
                {
                    PdfPage page = pdf.AddPage();
                    page.Size = PageSize.A4;
                    page.Orientation = PageOrientation.Portrait;

                    using (Bitmap bmp = report.RenderPage(i, _dpi))
                    using (var ms = new MemoryStream())
                    {
                        if (jpegCodec != null)
                            bmp.Save(ms, jpegCodec, enc);
                        else
                            bmp.Save(ms, ImageFormat.Jpeg);
                        ms.Position = 0;
                        using (XImage img = XImage.FromStream(ms))
                        using (XGraphics gfx = XGraphics.FromPdfPage(page))
                        {
                            gfx.DrawImage(img, 0, 0, page.Width, page.Height);
                        }
                    }
                }

                using (var outMs = new MemoryStream())
                {
                    pdf.Save(outMs, false);
                    return outMs.ToArray();
                }
            }
        }

        public static HoroscopeReport CreateReport(HoroscopeData data, bool inkSaver)
        {
            var rpt = new HoroscopeReport(data);
            rpt.InkSaver = inkSaver;
            return rpt;
        }

        private static ImageCodecInfo GetJpegCodec()
        {
            foreach (ImageCodecInfo c in ImageCodecInfo.GetImageEncoders())
            {
                if (c != null && string.Equals(c.MimeType, "image/jpeg", StringComparison.OrdinalIgnoreCase))
                    return c;
            }
            return null;
        }
    }
}
