using System;
using System.Globalization;
using System.Text;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Canonical UPSERT key helpers for Admin bulk masters (self-contained; no Core.Calculations dependency).
    /// Keep in sync with Core.Calculations.AdminUpsertKeys unit tests.
    /// </summary>
    public static class AdminUpsertKeys
    {
        public static string Normalize(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            var sb = new StringBuilder(value.Length);
            bool prevSpace = false;
            foreach (var ch in value.Trim().ToLowerInvariant())
            {
                if (char.IsWhiteSpace(ch))
                {
                    if (!prevSpace) sb.Append(' ');
                    prevSpace = true;
                }
                else
                {
                    sb.Append(ch);
                    prevSpace = false;
                }
            }
            return sb.ToString();
        }

        public static string PlaceKey(string placeName, string stateName, string country)
        {
            return Normalize(placeName) + "|" + Normalize(stateName) + "|" + Normalize(country);
        }

        public static string ArticleKey(string slug)
        {
            return Normalize(slug).Replace(' ', '-');
        }

        public static string MantraKey(string name, string deity)
        {
            return Normalize(name) + "|" + Normalize(deity);
        }

        public static string RemedyKey(string title, string planetOrProblem)
        {
            return Normalize(title) + "|" + Normalize(planetOrProblem);
        }

        public static string UserKey(string email, string mobile)
        {
            var e = Normalize(email);
            if (!string.IsNullOrEmpty(e)) return "e:" + e;
            var m = Normalize(mobile);
            if (!string.IsNullOrEmpty(m)) return "m:" + m;
            return string.Empty;
        }

        public static bool IsLicenceExpired(DateTime? expiresAtUtcOrLocal, DateTime now)
        {
            if (!expiresAtUtcOrLocal.HasValue) return false;
            return expiresAtUtcOrLocal.Value.Date < now.Date;
        }

        public static string FormatLicenceExpiry(DateTime? expiresAt)
        {
            if (!expiresAt.HasValue) return null;
            return expiresAt.Value.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
        }
    }
}
