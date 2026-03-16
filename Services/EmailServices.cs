using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace CourierTrackingSystem.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            // Get config values safely
            var smtpServer = _config["EmailSettings:SmtpServer"]
                             ?? throw new InvalidOperationException("SMTP server is not configured.");
            var smtpPortStr = _config["EmailSettings:SmtpPort"]
                              ?? throw new InvalidOperationException("SMTP port is not configured.");
            var senderName = _config["EmailSettings:SenderName"] ?? string.Empty;
            var senderEmail = _config["EmailSettings:SenderEmail"]
                              ?? throw new InvalidOperationException("Sender email is not configured.");
            var senderPassword = _config["EmailSettings:SenderPassword"]
                                 ?? throw new InvalidOperationException("Sender password is not configured.");

            // Parse port safely
            if (!int.TryParse(smtpPortStr, out int smtpPort))
            {
                throw new InvalidOperationException("SMTP port is not a valid number.");
            }

            // Validate recipient email
            if (string.IsNullOrWhiteSpace(toEmail))
            {
                throw new ArgumentException("Recipient email is required.", nameof(toEmail));
            }

            var message = new MailMessage
            {
                From = new MailAddress(senderEmail, senderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            message.To.Add(new MailAddress(toEmail));

            using (var client = new SmtpClient(smtpServer, smtpPort))
            {
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(senderEmail, senderPassword);
                await client.SendMailAsync(message);
            }
        }
    }
}
