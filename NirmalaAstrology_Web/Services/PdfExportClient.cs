using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Optional client for the Node/Puppeteer PDF microservice.
    /// When PdfService:BaseUrl is empty, callers fall back to the print HTML page.
    /// </summary>
    public sealed class PdfExportClient
    {
        public bool IsConfigured
        {
            get
            {
                var baseUrl = ConfigurationManager.AppSettings["PdfService:BaseUrl"];
                return !string.IsNullOrWhiteSpace(baseUrl);
            }
        }

        public byte[] RenderPdf(string printAbsoluteUrl, string cookieHeader, out string error)
        {
            error = null;
            var baseUrl = (ConfigurationManager.AppSettings["PdfService:BaseUrl"] ?? "").Trim().TrimEnd('/');
            var apiKey = ConfigurationManager.AppSettings["PdfService:ApiKey"] ?? "";
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                error = "PDF service is not configured.";
                return null;
            }

            try
            {
                var endpoint = baseUrl + "/api/export-pdf";
                var payload = JsonConvert.SerializeObject(new
                {
                    printUrl = printAbsoluteUrl,
                    cookie = cookieHeader ?? ""
                });

                var req = (HttpWebRequest)WebRequest.Create(endpoint);
                req.Method = "POST";
                req.ContentType = "application/json";
                req.Timeout = 180000;
                if (!string.IsNullOrWhiteSpace(apiKey))
                    req.Headers["X-Api-Key"] = apiKey;

                var bytes = Encoding.UTF8.GetBytes(payload);
                req.ContentLength = bytes.Length;
                using (var stream = req.GetRequestStream())
                    stream.Write(bytes, 0, bytes.Length);

                using (var resp = (HttpWebResponse)req.GetResponse())
                using (var ms = new MemoryStream())
                {
                    resp.GetResponseStream().CopyTo(ms);
                    if (resp.StatusCode != HttpStatusCode.OK)
                    {
                        error = "PDF service returned " + (int)resp.StatusCode;
                        return null;
                    }
                    return ms.ToArray();
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                System.Diagnostics.Trace.WriteLine("[PdfExportClient] " + ex);
                return null;
            }
        }
    }
}
