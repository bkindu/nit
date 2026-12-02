using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web;
using Newtonsoft.Json;
using NirmalaAstrology_Web.Models;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Lightweight bilingual (EN / HI) dictionary & global location cookie resolver.
    /// </summary>
    public static class LocalizationService
    {
        public const string LangCookieName = "NirmalaLang";
        public const string LocIdCookie = "NirmalaLocId";
        public const string LocNameCookie = "NirmalaLocName";
        public const string LocLatCookie = "NirmalaLocLat";
        public const string LocLonCookie = "NirmalaLocLon";
        public const string LocTzCookie = "NirmalaLocTz";

        private static readonly object DictLock = new object();
        private static Dictionary<string, string> _en;
        private static Dictionary<string, string> _hi;

        public static string GetCurrentLanguage(HttpContextBase ctx = null)
        {
            var http = ctx ?? (HttpContext.Current != null ? new HttpContextWrapper(HttpContext.Current) : null);
            if (http == null) return "en";

            string q = http.Request.QueryString["lang"];
            if (!string.IsNullOrWhiteSpace(q))
            {
                string norm = NormalizeLang(q);
                SetLanguageCookie(http, norm);
                return norm;
            }

            var cookie = http.Request.Cookies[LangCookieName];
            if (cookie != null && !string.IsNullOrWhiteSpace(cookie.Value))
                return NormalizeLang(cookie.Value);

            return "en";
        }

        public static void SetLanguageCookie(HttpContextBase http, string lang)
        {
            if (http == null || http.Response == null) return;
            string norm = NormalizeLang(lang);
            http.Response.Cookies.Set(new HttpCookie(LangCookieName, norm)
            {
                Expires = DateTime.UtcNow.AddYears(1),
                Path = "/"
            });
        }

        public static string NormalizeLang(string lang)
        {
            return string.Equals((lang ?? "").Trim(), "hi", StringComparison.OrdinalIgnoreCase) ? "hi" : "en";
        }

        public static string T(string key, string fallback = null, string lang = null)
        {
            string l = string.IsNullOrWhiteSpace(lang) ? GetCurrentLanguage() : NormalizeLang(lang);
            EnsureLoaded();
            var dict = l == "hi" ? _hi : _en;
            string val;
            if (dict != null && dict.TryGetValue(key, out val) && !string.IsNullOrEmpty(val))
                return val;
            if (_en != null && _en.TryGetValue(key, out val) && !string.IsNullOrEmpty(val))
                return val;
            return fallback ?? key;
        }

        private static void EnsureLoaded()
        {
            if (_en != null && _hi != null) return;
            lock (DictLock)
            {
                if (_en != null && _hi != null) return;
                string appData = null;
                try
                {
                    if (HttpContext.Current != null && HttpContext.Current.Server != null)
                        appData = HttpContext.Current.Server.MapPath("~/App_Data");
                }
                catch { }
                if (string.IsNullOrEmpty(appData))
                    appData = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data");

                _en = LoadFile(Path.Combine(appData, "i18n.en.json"));
                _hi = LoadFile(Path.Combine(appData, "i18n.hi.json"));
            }
        }

        private static Dictionary<string, string> LoadFile(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    var d = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(path));
                    if (d != null) return new Dictionary<string, string>(d, StringComparer.OrdinalIgnoreCase);
                }
            }
            catch { }
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        public static PlaceModel GetSelectedLocation(HttpContextBase ctx = null)
        {
            var http = ctx ?? (HttpContext.Current != null ? new HttpContextWrapper(HttpContext.Current) : null);
            if (http != null)
            {
                int? pid = null;
                int parsedId;
                var cId = http.Request.Cookies[LocIdCookie];
                if (cId != null && int.TryParse(cId.Value, out parsedId) && parsedId > 0)
                    pid = parsedId;

                double? lat = null, lon = null, tz = null;
                double d;
                var cLat = http.Request.Cookies[LocLatCookie];
                if (cLat != null && double.TryParse(cLat.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out d)) lat = d;
                var cLon = http.Request.Cookies[LocLonCookie];
                if (cLon != null && double.TryParse(cLon.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out d)) lon = d;
                var cTz = http.Request.Cookies[LocTzCookie];
                if (cTz != null && double.TryParse(cTz.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out d)) tz = d;
                var cName = http.Request.Cookies[LocNameCookie];
                string name = cName != null ? HttpUtility.UrlDecode(cName.Value) : null;

                if (pid.HasValue || (lat.HasValue && lon.HasValue))
                    return CoreCalcAdapter.ResolvePlaceOrDefault(pid, lat, lon, name, tz);
            }
            return CoreCalcAdapter.ResolvePlaceOrDefault(null);
        }

        public static void SetSelectedLocation(HttpContextBase http, int? placeId, string placeName, double lat, double lon, double tz)
        {
            if (http == null || http.Response == null) return;
            var exp = DateTime.UtcNow.AddDays(90);
            http.Response.Cookies.Set(new HttpCookie(LocIdCookie, (placeId ?? 0).ToString(CultureInfo.InvariantCulture)) { Expires = exp, Path = "/" });
            http.Response.Cookies.Set(new HttpCookie(LocNameCookie, HttpUtility.UrlEncode(placeName ?? "New Delhi")) { Expires = exp, Path = "/" });
            http.Response.Cookies.Set(new HttpCookie(LocLatCookie, lat.ToString("F4", CultureInfo.InvariantCulture)) { Expires = exp, Path = "/" });
            http.Response.Cookies.Set(new HttpCookie(LocLonCookie, lon.ToString("F4", CultureInfo.InvariantCulture)) { Expires = exp, Path = "/" });
            http.Response.Cookies.Set(new HttpCookie(LocTzCookie, tz.ToString("F2", CultureInfo.InvariantCulture)) { Expires = exp, Path = "/" });
        }
    }
}
