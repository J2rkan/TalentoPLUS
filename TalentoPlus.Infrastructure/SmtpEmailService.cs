using System.Net;
using System.Net.Mail;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Infrastructure;

public class SmtpEmailService : IEmailService
{
    private readonly string _host;
    private readonly int _port;
    private readonly string _username;
    private readonly string _password;

    public SmtpEmailService(string host, int port, string username, string password)
    {
        _host = host;
        _port = port;
        _username = username;
        _password = password;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        if (string.IsNullOrEmpty(_host)) return; // Skip if not configured

        using (var client = new SmtpClient(_host, _port))
        {
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential(_username, _password);
            
            var mailMessage = new MailMessage
            {
                From = new MailAddress(_username),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(toEmail);

            await client.SendMailAsync(mailMessage);
        }
    }
}