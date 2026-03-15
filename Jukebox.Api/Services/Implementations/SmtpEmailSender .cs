using System.Net;
using System.Net.Mail;
using Jukebox.Api.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Jukebox.Api.Services.Implementations
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;

        public SmtpEmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendAsync(string toEmail, string subject, string body)
        {
            var host = _configuration["Smtp:Host"] ?? throw new InvalidOperationException("Smtp:Host is missing");
            var port = int.Parse(_configuration["Smtp:Port"] ?? "587");
            var user = _configuration["Smtp:User"] ?? throw new InvalidOperationException("Smtp:User is missing");
            var pass = _configuration["Smtp:Password"] ?? throw new InvalidOperationException("Smtp:Password is missing");
            var from = _configuration["Smtp:From"] ?? "noreply@jukebox.com";

            var message = new MailMessage(from, toEmail, subject, body)
            {
                IsBodyHtml = true
            };

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(user, pass)
            };

            await client.SendMailAsync(message);
        }
    }
}
