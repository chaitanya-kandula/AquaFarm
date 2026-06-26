using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;

namespace AquaFarmApi.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendOtpAsync(string toEmail, string otp)
        {
            var subject = "AquaFarm - Your OTP Code";
            var body = $@"
                <div style='font-family:Arial,sans-serif;max-width:500px;margin:auto;background:#0d1f35;padding:30px;border-radius:12px;'>
                    <h2 style='color:#00c896;text-align:center;'>🐟 AquaFarm</h2>
                    <h3 style='color:#e0f0ff;text-align:center;'>Your OTP Code</h3>
                    <div style='background:#0a1628;border:2px solid #00c896;border-radius:10px;padding:20px;text-align:center;margin:20px 0;'>
                        <span style='font-size:36px;font-weight:bold;color:#00c896;letter-spacing:8px;'>{otp}</span>
                    </div>
                    <p style='color:#8899aa;text-align:center;'>This OTP is valid for 10 minutes.</p>
                    <p style='color:#8899aa;text-align:center;font-size:12px;'>If you did not request this, please ignore this email.</p>
                </div>";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendWaterQualityAlertAsync(string toEmail, string userName, string pondName, List<string> alerts)
        {
            var alertItems = string.Join("", alerts.Select(a =>
                $"<li style='color:#ff6b6b;padding:6px 0;'>⚠️ {a}</li>"));

            var subject = $"🚨 AquaFarm Alert - Critical Water Quality in {pondName}";
            var body = $@"
                <div style='font-family:Arial,sans-serif;max-width:600px;margin:auto;background:#0d1f35;padding:30px;border-radius:12px;'>
                    <h2 style='color:#00c896;text-align:center;'>🐟 AquaFarm</h2>
                    <div style='background:#ff6b6b22;border:2px solid #ff6b6b;border-radius:10px;padding:20px;margin:20px 0;'>
                        <h3 style='color:#ff6b6b;margin:0 0 10px;'>🚨 Critical Water Quality Alert</h3>
                        <p style='color:#e0f0ff;margin:0;'>Pond: <strong style='color:#00c896;'>{pondName}</strong></p>
                    </div>
                    <p style='color:#e0f0ff;'>Hello <strong>{userName}</strong>, the following critical values were detected:</p>
                    <ul style='background:#0a1628;border-radius:8px;padding:15px 15px 15px 35px;'>
                        {alertItems}
                    </ul>
                    <p style='color:#8899aa;'>Please take immediate action to prevent fish loss.</p>
                    <p style='color:#8899aa;font-size:12px;text-align:center;'>This is an automated alert from AquaFarm.</p>
                </div>";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendDiseaseAlertAsync(string toEmail, string userName, string pondName, string diseaseName, string severity)
        {
            var severityColor = severity == "Critical" ? "#ff4444" : severity == "High" ? "#ff7800" : "#ffb300";

            var subject = $"🚨 AquaFarm Alert - {severity} Disease Alert in {pondName}";
            var body = $@"
                <div style='font-family:Arial,sans-serif;max-width:600px;margin:auto;background:#0d1f35;padding:30px;border-radius:12px;'>
                    <h2 style='color:#00c896;text-align:center;'>🐟 AquaFarm</h2>
                    <div style='background:{severityColor}22;border:2px solid {severityColor};border-radius:10px;padding:20px;margin:20px 0;'>
                        <h3 style='color:{severityColor};margin:0 0 10px;'>🦠 Disease Alert - {severity} Severity</h3>
                        <p style='color:#e0f0ff;margin:0;'>Pond: <strong style='color:#00c896;'>{pondName}</strong></p>
                        <p style='color:#e0f0ff;margin:5px 0 0;'>Disease: <strong style='color:{severityColor};'>{diseaseName}</strong></p>
                    </div>
                    <p style='color:#e0f0ff;'>Hello <strong>{userName}</strong>, a disease has been reported in your pond.</p>
                    <p style='color:#8899aa;'>Please consult a fish health expert and take appropriate treatment measures immediately.</p>
                    <p style='color:#8899aa;font-size:12px;text-align:center;'>This is an automated alert from AquaFarm.</p>
                </div>";

            await SendEmailAsync(toEmail, subject, body);
        }

        private async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtpHost = _config["Email:SmtpHost"] ?? "";
            var smtpPort = int.Parse(_config["Email:SmtpPort"] ?? "587");
            var senderEmail = _config["Email:SenderEmail"] ?? "";
            var appPassword = _config["Email:AppPassword"] ?? "";

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("AquaFarm", senderEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = body };

            using var client = new SmtpClient();
            await client.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(senderEmail, appPassword);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}