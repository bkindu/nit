using System;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace NirmalaAstrology_Web.Services
{
    public sealed class JwtPayloadModel
    {
        public string Username { get; set; }
        public string[] Roles { get; set; }
        public long Exp { get; set; }
    }

    /// <summary>
    /// Minimal RFC-7519 HS256 JWT issuer & verifier for /api/v1/* endpoints (zero external NuGet deps).
    /// </summary>
    public static class JwtTokenService
    {
        private static byte[] GetSecretKey()
        {
            string secret = ConfigurationManager.AppSettings["JwtSecretKey"];
            if (string.IsNullOrWhiteSpace(secret))
                secret = "NirmalaAstrology_HS256_Portal_Key_ChangeInProd_2026!";
            return Encoding.UTF8.GetBytes(secret);
        }

        public static string IssueToken(string username, string[] roles, int validHours = 24)
        {
            string headerJson = "{\"alg\":\"HS256\",\"typ\":\"JWT\"}";
            var payload = new JwtPayloadModel
            {
                Username = username,
                Roles = roles ?? new string[0],
                Exp = DateTimeOffset.UtcNow.AddHours(validHours).ToUnixTimeSeconds()
            };
            string payloadJson = JsonConvert.SerializeObject(payload);
            string h64 = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));
            string p64 = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));
            string sig = Sign(h64 + "." + p64);
            return h64 + "." + p64 + "." + sig;
        }

        public static JwtPayloadModel ValidateToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;
            var parts = token.Split('.');
            if (parts.Length != 3) return null;
            string expectedSig = Sign(parts[0] + "." + parts[1]);
            if (!ConstantTimeEquals(parts[2], expectedSig)) return null;
            try
            {
                var payloadBytes = Base64UrlDecode(parts[1]);
                var payload = JsonConvert.DeserializeObject<JwtPayloadModel>(Encoding.UTF8.GetString(payloadBytes));
                if (payload == null || string.IsNullOrWhiteSpace(payload.Username)) return null;
                if (payload.Exp < DateTimeOffset.UtcNow.ToUnixTimeSeconds()) return null;
                return payload;
            }
            catch
            {
                return null;
            }
        }

        private static string Sign(string input)
        {
            using (var hmac = new HMACSHA256(GetSecretKey()))
            {
                return Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(input)));
            }
        }

        private static string Base64UrlEncode(byte[] bytes)
        {
            return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }

        private static byte[] Base64UrlDecode(string input)
        {
            string s = input.Replace('-', '+').Replace('_', '/');
            switch (s.Length % 4)
            {
                case 2: s += "=="; break;
                case 3: s += "="; break;
            }
            return Convert.FromBase64String(s);
        }

        private static bool ConstantTimeEquals(string a, string b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
