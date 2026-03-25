using System.IO;
using System.Text;
using MyEmailApi.Notifications;
using MyEmailApi.Services; 

namespace MyEmailApi.Services
{
    public class NotificationService
    {
        private readonly IEmailService _emailService;
        private readonly string _templatePath;

        public NotificationService(IEmailService emailService)
        {
            _emailService = emailService;

            // Get Templates folder path dynamically
            _templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates");
        }

       
        public async Task SendNotificationAsync(
            NotificationEvent eventType,
            string recipientEmail,
            Dictionary<string, string> placeholders)
        {
            string templateFileName = $"{eventType}.html";
            string filePath = Path.Combine(_templatePath, templateFileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Email template not found: {filePath}");

            // Read file
            var content = await File.ReadAllTextAsync(filePath, Encoding.UTF8);

          
            var lines = content.Split('\n');
            var subjectLine = lines[0]
                .Replace("Subject:", "", StringComparison.OrdinalIgnoreCase)
                .Trim();

          
            var body = string.Join('\n', lines.Skip(1));

            
            subjectLine = ReplacePlaceholders(subjectLine, placeholders);
            body = ReplacePlaceholders(body, placeholders);

          
            await _emailService.SendEmailAsync(recipientEmail, subjectLine, body);
        }

        private string ReplacePlaceholders(string text, Dictionary<string, string> placeholders)
        {
            foreach (var kv in placeholders)
            {
                text = text.Replace($"[{kv.Key}]", kv.Value,StringComparison.OrdinalIgnoreCase);
            }

            return text;
        }
    }
}
