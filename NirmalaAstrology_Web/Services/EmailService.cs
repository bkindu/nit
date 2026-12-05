using System;
using System.Configuration;
using System.IO;
using System.Text;
using System.Web.Hosting;
using System.Xml;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// SMTP via MailKit (implicit SSL on 465 + AUTH).
    /// Prefers App_Data/smtp.local.config so an old Web.config password (e.g. Ankari@2009) cannot win.
    /// </summary>
    public sealed class EmailService
    {
        public bool TrySend(string toEmail, string toName, string subject, string htmlBody, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(toEmail))
            {
                error = "Recipient email is required.";
                return false;
            }

            try
            {
                var enabled = string.Equals(Setting("Email:Enabled"), "true", StringComparison.OrdinalIgnoreCase);
                if (!enabled)
                {
                    error = "Email is disabled. Set Email:Enabled=true in App_Data/smtp.local.config.";
                    System.Diagnostics.Trace.WriteLine("[EmailService] Skipped (Email:Enabled=false). To=" + toEmail + " Subject=" + subject);
                    return false;
                }

                var host = Setting("Email:SmtpHost");
                var portText = Setting("Email:SmtpPort") ?? "465";
                var from = Setting("Email:FromAddress");
                var fromName = Setting("Email:FromName") ?? "Nirmala Astrology";
                var user = Setting("Email:SmtpUser");
                var pass = Setting("Email:SmtpPassword");
                var enableSsl = !string.Equals(Setting("Email:EnableSsl"), "false", StringComparison.OrdinalIgnoreCase);
                System.Diagnostics.Trace.WriteLine("[EmailService] Using host=" + host + " port=" + portText + " user=" + user + " (password length=" + (pass == null ? 0 : pass.Length) + ")");

                if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
                {
                    error = "SMTP is not configured. Fill App_Data/smtp.local.config (host, user, mailbox password).";
                    return false;
                }

                if (IsPlaceholderPassword(pass))
                {
                    error = "Set the real mailbox password in App_Data/smtp.local.config (Email:SmtpPassword).";
                    return false;
                }

                var authUser = user.Trim();
                // MailEnable often logs in as "domain\mailbox" while From must stay a real email.
                if (string.IsNullOrWhiteSpace(from)
                    || from.IndexOf("your@", StringComparison.OrdinalIgnoreCase) >= 0
                    || from.IndexOf("YOUR_", StringComparison.OrdinalIgnoreCase) >= 0
                    || from.IndexOf('@') < 0)
                {
                    if (authUser.IndexOf('@') >= 0)
                        from = authUser;
                    else
                        from = "indusharma@nirmalaastrology.com";
                }

                int port;
                if (!int.TryParse(portText, out port)) port = 465;

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(Encoding.UTF8, fromName, from.Trim()));
                message.To.Add(new MailboxAddress(Encoding.UTF8, string.IsNullOrWhiteSpace(toName) ? toEmail.Trim() : toName.Trim(), toEmail.Trim()));
                message.Subject = subject ?? string.Empty;
                message.Body = new TextPart("html") { Text = htmlBody ?? string.Empty };

                using (var client = new SmtpClient())
                {
                    client.Timeout = 45000;
                    // 465 = SSL from connect. 587 = STARTTLS.
                    SecureSocketOptions socketOptions;
                    if (port == 465)
                        socketOptions = SecureSocketOptions.SslOnConnect;
                    else if (enableSsl)
                        socketOptions = SecureSocketOptions.StartTls;
                    else
                        socketOptions = SecureSocketOptions.None;

                    client.Connect(host.Trim(), port, socketOptions);
                    client.AuthenticationMechanisms.Remove("XOAUTH2");

                    string authError;
                    if (!TryAuthenticate(client, authUser, from.Trim(), pass, out authError))
                    {
                        client.Disconnect(false);
                        error = authError;
                        return false;
                    }

                    client.Send(message);
                    client.Disconnect(true);
                }
                return true;
            }
            catch (AuthenticationException ex)
            {
                // 535 = password/user wrong on the mail server (config IS being read — debugger shows pass).
                error = "SMTP login rejected by mail server (" + FirstLine(ex.Message) + "). Reset mailbox password in Plesk and put the SAME password in Email:SmtpPassword.";
                System.Diagnostics.Trace.WriteLine("[EmailService] AuthenticationException: " + ex.Message);
                return false;
            }
            catch (SmtpCommandException ex)
            {
                error = "Email delivery failed (SMTP " + ex.StatusCode + "): " + FirstLine(ex.Message);
                System.Diagnostics.Trace.WriteLine("[EmailService] SmtpCommandException: " + ex.Message + " Status=" + ex.StatusCode);
                return false;
            }
            catch (SmtpProtocolException ex)
            {
                error = "Email delivery failed (SMTP protocol). Check host/port/SSL.";
                System.Diagnostics.Trace.WriteLine("[EmailService] SmtpProtocolException: " + ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                error = "Email delivery failed.";
                System.Diagnostics.Trace.WriteLine("[EmailService] " + ex.GetType().Name + ": " + ex.Message);
                return false;
            }
        }

        private static bool IsPlaceholderPassword(string pass)
        {
            if (string.IsNullOrWhiteSpace(pass)) return true;
            var p = pass.Trim();
            return p.IndexOf("PUT_", StringComparison.OrdinalIgnoreCase) >= 0
                || p.IndexOf("YOUR_", StringComparison.OrdinalIgnoreCase) >= 0
                || p.IndexOf("PASSWORD_HERE", StringComparison.OrdinalIgnoreCase) >= 0
                || string.Equals(p, "password", StringComparison.OrdinalIgnoreCase)
                || string.Equals(p, "changeme", StringComparison.OrdinalIgnoreCase);
        }

        private static string FirstLine(string message)
        {
            if (string.IsNullOrEmpty(message)) return "authentication failed";
            var line = message.Replace("\r", " ").Replace("\n", " ").Trim();
            return line.Length > 160 ? line.Substring(0, 160) : line;
        }

        /// <summary>
        /// Tries configured user, then full email From, then domain\local, then local part only.
        /// </summary>
        private static bool TryAuthenticate(SmtpClient client, string configuredUser, string fromEmail, string pass, out string error)
        {
            error = null;
            var tried = new System.Collections.Generic.List<string>();
            foreach (var candidate in AuthUserCandidates(configuredUser, fromEmail))
            {
                if (tried.Exists(x => string.Equals(x, candidate, StringComparison.OrdinalIgnoreCase)))
                    continue;
                tried.Add(candidate);
                try
                {
                    client.Authenticate(candidate, pass);
                    System.Diagnostics.Trace.WriteLine("[EmailService] Authenticated as " + candidate);
                    return true;
                }
                catch (AuthenticationException ex)
                {
                    System.Diagnostics.Trace.WriteLine("[EmailService] Auth failed for '" + candidate + "': " + ex.Message);
                    error = "SMTP login rejected (" + FirstLine(ex.Message) + ") for user '" + candidate
                        + "'. Password in appSettings is reaching the app, but the mail server does not accept it. In Plesk: Mail → Email Addresses → Change Password, then update Email:SmtpPassword to match.";
                }
                catch (SmtpCommandException ex)
                {
                    System.Diagnostics.Trace.WriteLine("[EmailService] Auth cmd failed for '" + candidate + "': " + ex.Message);
                    error = "SMTP login rejected (" + FirstLine(ex.Message) + ") for user '" + candidate
                        + "'. Reset the mailbox password in Plesk and update Email:SmtpPassword.";
                }
            }
            if (string.IsNullOrEmpty(error))
                error = "SMTP login failed for users: " + string.Join(", ", tried.ToArray());
            return false;
        }

        private static System.Collections.Generic.IEnumerable<string> AuthUserCandidates(string configuredUser, string fromEmail)
        {
            if (!string.IsNullOrWhiteSpace(configuredUser))
                yield return configuredUser.Trim();

            if (!string.IsNullOrWhiteSpace(fromEmail) && fromEmail.IndexOf('@') > 0)
            {
                yield return fromEmail.Trim();
                var at = fromEmail.IndexOf('@');
                var local = fromEmail.Substring(0, at).Trim();
                var domain = fromEmail.Substring(at + 1).Trim();
                if (local.Length > 0 && domain.Length > 0)
                {
                    // MailEnable Windows style — some servers want this; others return 501.
                    yield return domain + "\\" + local;
                    yield return local;
                }
            }
        }

        /// <summary>
        /// App_Data/smtp.local.config pehle (fresh password), phir Web.config / ConfigurationManager.
        /// Isse server pe purana Email:SmtpPassword Web.config se nahi chalta jab local file maujood ho.
        /// </summary>
        private static string Setting(string key)
        {
            var fromFile = ReadLocalSmtpSetting(key);
            if (!string.IsNullOrWhiteSpace(fromFile)) return fromFile.Trim();
            return ConfigurationManager.AppSettings[key];
        }

        private static string ReadLocalSmtpSetting(string key)
        {
            try
            {
                string path = null;
                if (HostingEnvironment.IsHosted)
                    path = HostingEnvironment.MapPath("~/App_Data/smtp.local.config");
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                {
                    var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    path = Path.Combine(baseDir, "App_Data", "smtp.local.config");
                }
                if (!File.Exists(path)) return null;

                var doc = new XmlDocument();
                doc.Load(path);
                var node = doc.SelectSingleNode("//add[@key='" + key + "']/@value");
                return node == null ? null : node.Value;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[EmailService] smtp.local.config read: " + ex.Message);
                return null;
            }
        }

        /// <summary>True when Email:Enabled is true (credentials may still be missing).</summary>
        public static bool IsEnabled()
        {
            return string.Equals(Setting("Email:Enabled"), "true", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Branded HTML wrapper with Nirmala Astrology signature (contact from app settings only).
        /// </summary>
        public static string WrapHtml(string title, string innerHtml)
        {
            var phone = ConfigurationManager.AppSettings["Email:PublicPhone"] ?? "98551-10123";
            var address = ConfigurationManager.AppSettings["Email:PublicAddress"]
                ?? "58-A/3, Sidhu Colony, Bhadson Road, Patiala";
            var website = ConfigurationManager.AppSettings["Email:PublicWebsite"] ?? "https://www.nirmalaastrology.com/";
            var fromName = ConfigurationManager.AppSettings["Email:FromName"] ?? "Nirmala Astrology";
            var logoUrl = ConfigurationManager.AppSettings["Email:LogoUrl"]
                ?? "https://www.nirmalaastrology.com/Images/logo.png";

            return "<div style='font-family:Arial,Helvetica,sans-serif;max-width:640px;margin:0 auto;color:#222;line-height:1.45;'>"
                + "<div style='border-bottom:3px solid #8B0000;padding:12px 0 16px;'>"
                + "<img src='" + HtmlEncode(logoUrl) + "' alt='Nirmala Astrology' width='72' height='72' style='display:block;border:0;' />"
                + "<div style='font-size:20px;font-weight:bold;color:#8B0000;margin-top:8px;'>" + HtmlEncode(fromName) + "</div>"
                + "</div>"
                + "<h2 style='color:#8B0000;margin:20px 0 12px;font-size:18px;'>" + HtmlEncode(title) + "</h2>"
                + (innerHtml ?? "")
                + "<div style='margin-top:28px;padding-top:16px;border-top:1px solid #ddd;font-size:13px;color:#444;'>"
                + "<p style='margin:0 0 6px;'><strong>Regards,</strong></p>"
                + "<p style='margin:0 0 4px;'><strong>" + HtmlEncode(fromName) + "</strong></p>"
                + "<p style='margin:0;color:#666;'>" + HtmlEncode(address) + "<br/>"
                + "Ph: " + HtmlEncode(phone) + "<br/>"
                + "<a href='" + HtmlEncode(website) + "' style='color:#8B0000;'>" + HtmlEncode(website) + "</a></p>"
                + "</div>"
                + "<p style='margin-top:16px;font-size:11px;color:#999;'>This is an automated message from Nirmala Astrology. Please do not reply with passwords or card details.</p>"
                + "</div>";
        }

        public static string HtmlEncode(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return System.Web.HttpUtility.HtmlEncode(value);
        }
    }
}
