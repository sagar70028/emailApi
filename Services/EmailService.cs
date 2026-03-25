using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Configuration;

namespace MyEmailApi.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            // Validate recipient email
            if (string.IsNullOrWhiteSpace(to))
                throw new ArgumentException("Recipient email cannot be empty.");

            // Read SMTP credentials safely
            var smtpHost ="smtp.gmail.com";// _config["SMTP:Host"];
            var smtpUser ="sggupta8742@gmail.com"; //_config["SMTP:User"];
            var smtpPass ="msoqbatufcwrtazl"; //_config["SMTP:Password"];
            var smtpPortString ="587";// _config["SMTP:Port"];

            if (string.IsNullOrWhiteSpace(smtpUser))
                throw new Exception("SMTP User (email) is missing. Check your .env or appsettings.json.");

            if (string.IsNullOrWhiteSpace(smtpPass))
                throw new Exception("SMTP Password is missing. Check your .env or appsettings.json.");

            if (string.IsNullOrWhiteSpace(smtpHost))
                throw new Exception("SMTP Host is missing. Check your .env or appsettings.json.");

            if (!int.TryParse(smtpPortString, out int smtpPort))
                smtpPort = 587; 

            
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress("CRAM System", smtpUser));
            email.To.Add(new MailboxAddress("", to));
            email.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = body };
            email.Body = builder.ToMessageBody();

            
            using var smtp = new SmtpClient();
           // await smtp.ConnectAsync(smtpHost, smtpPort, MailKit.Security.SecureSocketOptions.StartTls);
           // await smtp.ConnectAsync
            await smtp.AuthenticateAsync(smtpUser, smtpPass);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}
