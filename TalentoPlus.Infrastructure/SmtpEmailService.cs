using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Infrastructure.Services
{
  
    public class SmtpEmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        
        public SmtpEmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
           
            var smtpServer = _configuration["SMTP_SERVER"];
            var smtpPort = int.Parse(_configuration["SMTP_PORT"]);
            var username = _configuration["SMTP_USERNAME"];
            var password = _configuration["SMTP_PASSWORD"];
            var fromAddress = _configuration["SMTP_FROM_ADDRESS"];

            if (string.IsNullOrWhiteSpace(smtpServer) || string.IsNullOrWhiteSpace(username))
            {
                
                Console.WriteLine("[ERROR] SMTP configuration is missing or incomplete. Cannot send email.");
                throw new InvalidOperationException("Email service configuration is missing.");
            }

            using (var message = new MailMessage(fromAddress, toEmail)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = false 
            })
            using (var client = new SmtpClient(smtpServer, smtpPort))
            {
                client.EnableSsl = true;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(username, password);
                
                try
                {
                    
                    await client.SendMailAsync(message);
                    Console.WriteLine($"[INFO] Welcome email sent successfully to {toEmail}");
                }
                catch (SmtpException ex)
                {
                    
                    Console.WriteLine($"[FATAL ERROR] SMTP Send Failed to {toEmail}. Status: {ex.StatusCode}. Message: {ex.Message}");
                    throw new InvalidOperationException($"Failed to send email via SMTP. Check configuration.", ex);
                }
                catch (Exception ex)
                {
                    
                    Console.WriteLine($"[FATAL ERROR] General error sending email to {toEmail}: {ex.Message}");
                    throw new InvalidOperationException($"General failure during email sending.", ex);
                }
            }
        }
    }
}