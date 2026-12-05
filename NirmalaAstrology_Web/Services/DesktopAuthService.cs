using System;
using System.Data;
using MySql.Data.MySqlClient;
using NirmalaAstrology_Web.DAL;
using NirmalaAstrology_Web.Models;

namespace NirmalaAstrology_Web.Services
{
    public sealed class DesktopAuthService
    {
        private readonly AuthService _auth = new AuthService();

        public object Validate(DesktopValidateRequest req, string ipAddress)
        {
            req = req ?? new DesktopValidateRequest();
            string identity = !string.IsNullOrWhiteSpace(req.Username)
                ? req.Username.Trim()
                : (req.LicenceKey ?? "").Trim();

            try
            {
                AppUser user = null;
                string fail = null;

                if (!string.IsNullOrWhiteSpace(req.Username) && !string.IsNullOrWhiteSpace(req.Password))
                {
                    user = _auth.ValidateUser(req.Username.Trim(), req.Password);
                    if (user == null) fail = "Invalid username or password.";
                }
                else if (!string.IsNullOrWhiteSpace(req.LicenceKey))
                {
                    user = FindByLicenceKey(req.LicenceKey.Trim());
                    if (user == null) fail = "Invalid licence key.";
                }
                else
                {
                    fail = "Provide username/password or licenceKey.";
                }

                if (user == null)
                {
                    Log(identity, req.DeviceId, ipAddress, false, fail, null);
                    return new { success = true, valid = false, message = fail };
                }

                if (!user.IsActive)
                {
                    Log(identity, req.DeviceId, ipAddress, false, "User inactive", user.UserId);
                    return new { success = true, valid = false, message = "User is inactive." };
                }

                // Reload licence fields
                var full = new AdminMasterService().GetUserAdmin(user.UserId) ?? user;
                if (AdminUpsertKeys.IsLicenceExpired(full.LicenceExpiresAt, DateTime.Now))
                {
                    Log(identity, req.DeviceId, ipAddress, false, "Licence expired", user.UserId);
                    return new
                    {
                        success = true,
                        valid = false,
                        message = "Licence expired.",
                        licenceExpiresAt = full.LicenceExpiresAt
                    };
                }

                if (!string.IsNullOrWhiteSpace(req.DeviceId))
                    TouchDevice(user.UserId, req.DeviceId.Trim());

                var roles = full.Roles ?? user.Roles ?? new string[0];
                string role = roles.Length > 0 ? roles[0] : "Public";
                string token = JwtTokenService.IssueToken(user.Username, roles, 12);

                Log(identity, req.DeviceId, ipAddress, true, null, user.UserId);

                return new
                {
                    success = true,
                    valid = true,
                    role = role,
                    roles = roles,
                    username = user.Username,
                    displayName = user.DisplayName,
                    licenceExpiresAt = full.LicenceExpiresAt,
                    token = token
                };
            }
            catch (Exception ex)
            {
                Log(identity, req != null ? req.DeviceId : null, ipAddress, false, "Error: " + ex.Message, null);
                return new { success = false, valid = false, message = "Validation failed." };
            }
        }

        private AppUser FindByLicenceKey(string key)
        {
            using (var db = new DatabaseHelper())
            {
                var dt = db.ExecuteDataTable(@"
SELECT user_id, username, display_name, email, mobile, is_active, licence_key, licence_expires_at
FROM tbl_app_user WHERE licence_key=@k LIMIT 1",
                    new MySqlParameter("@k", key));
                if (dt.Rows.Count == 0) return null;
                var row = dt.Rows[0];
                var u = new AppUser
                {
                    UserId = Convert.ToInt32(row["user_id"]),
                    Username = Convert.ToString(row["username"]),
                    DisplayName = Convert.ToString(row["display_name"]),
                    Email = Convert.ToString(row["email"]),
                    Mobile = Convert.ToString(row["mobile"]),
                    IsActive = Convert.ToBoolean(row["is_active"]),
                    LicenceKey = Convert.ToString(row["licence_key"])
                };
                if (row["licence_expires_at"] != DBNull.Value)
                    u.LicenceExpiresAt = Convert.ToDateTime(row["licence_expires_at"]);
                u.Roles = _auth.LoadRolesForUsername(u.Username);
                return u;
            }
        }

        private void TouchDevice(int userId, string deviceId)
        {
            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery("UPDATE tbl_app_user SET device_id_last=@d, updated_at=NOW() WHERE user_id=@id",
                    new MySqlParameter("@d", deviceId),
                    new MySqlParameter("@id", userId));
            }
        }

        private void Log(string usernameOrKey, string deviceId, string ip, bool success, string failReason, int? userId)
        {
            try
            {
                using (var db = new DatabaseHelper())
                {
                    db.ExecuteNonQuery(@"
INSERT INTO tbl_desktop_auth_log
(username_or_key, device_id, ip_address, success, fail_reason, user_id)
VALUES (@u,@d,@ip,@s,@f,@uid)",
                        new MySqlParameter("@u", Trunc(usernameOrKey, 200)),
                        new MySqlParameter("@d", Trunc(deviceId, 200)),
                        new MySqlParameter("@ip", Trunc(ip, 64)),
                        new MySqlParameter("@s", success ? 1 : 0),
                        new MySqlParameter("@f", Trunc(failReason, 200)),
                        new MySqlParameter("@uid", userId.HasValue ? (object)userId.Value : DBNull.Value));
                }
            }
            catch { /* never break auth path on log failure */ }
        }

        private static string Trunc(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return s.Length <= max ? s : s.Substring(0, max);
        }
    }
}
