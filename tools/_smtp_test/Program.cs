using System;
using System.IO;
using System.Text;
using System.Xml;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
class T {
  static string Setting(string key) {
    foreach (var path in new[] {
      @"e:\NirmalaAstrology\NirmalaAstrology_Web\App_Data\smtp.local.config",
      @"e:\NirmalaAstrology\NirmalaAstrology_Web\Web.config" }) {
      if (!File.Exists(path)) continue;
      var doc = new XmlDocument(); doc.Load(path);
      var node = doc.SelectSingleNode("//add[@key='" + key + "']/@value");
      if (node != null && !string.IsNullOrWhiteSpace(node.Value)) return node.Value.Trim();
    }
    return null;
  }
  static void Main(string[] args) {
    string to = args[0];
    string temp = args[1];
    string from = Setting("Email:FromAddress") ?? "nirmalaastrology@nirmalaastrology.com";
    string pass = Setting("Email:SmtpPassword");
    string host = Setting("Email:SmtpHost") ?? "nirmalaastrology.com";
    string user = Setting("Email:SmtpUser") ?? from;
    var body = new StringBuilder();
    body.Append("<div style='font-family:Arial,Helvetica,sans-serif;max-width:640px;margin:0 auto;color:#222;line-height:1.45;'>");
    body.Append("<div style='border-bottom:3px solid #8B0000;padding:12px 0 16px;'><div style='font-size:20px;font-weight:bold;color:#8B0000;'>Nirmala Astrology</div></div>");
    body.Append("<h2 style='color:#8B0000;'>Password reset (admin)</h2>");
    body.Append("<p>Login username: <strong>admin</strong> (not your Gmail address)</p>");
    body.Append("<p>Temporary password: <strong>").Append(System.Security.SecurityElement.Escape(temp)).Append("</strong></p>");
    body.Append("<p>After your host runs the SQL update for user_id=1, sign in at <a href='https://www.nirmalaastrology.com/Auth/Login'>Auth/Login</a> and change the password.</p>");
    body.Append("<p style='font-size:12px;color:#666;'>Until SQL is applied, the emailed temporary password will not validate against password_hash / password_salt.</p>");
    body.Append("<p style='margin-top:24px;'>Regards,<br/><strong>Nirmala Astrology</strong></p></div>");
    var msg = new MimeMessage();
    msg.From.Add(new MailboxAddress("Nirmala Astrology", from));
    msg.To.Add(new MailboxAddress(to, to));
    msg.Subject = "Nirmala Astrology — admin temporary password";
    msg.Body = new TextPart("html") { Text = body.ToString() };
    using (var c = new SmtpClient()) {
      c.Timeout = 45000;
      c.Connect(host, 465, SecureSocketOptions.SslOnConnect);
      c.AuthenticationMechanisms.Remove("XOAUTH2");
      c.Authenticate(user, pass);
      c.Send(msg);
      c.Disconnect(true);
    }
    Console.WriteLine("SEND_OK");
  }
}
