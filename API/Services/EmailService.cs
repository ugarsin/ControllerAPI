using api.Controllers;
using api.Interfaces;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace api.Services
{
    public class EmailService : IEmailService
    {
        private readonly IOptions<SmtpSettings> _smtpSettings;

        public EmailService(IOptions<SmtpSettings> smtpSettings)
        {
            _smtpSettings = smtpSettings;
        }

        public async Task SendAsync(string sendBody, string sendFrom, string sendTo, string sendSubject)
        {
            string body = sendBody;
            
            MailMessage message = new MailMessage
            {
                From = new MailAddress(sendFrom),
                Subject = sendSubject,
                Body = sendBody,
                IsBodyHtml = true
            };
            message.To.Add(sendTo);

            using (var emailClient = new SmtpClient(_smtpSettings.Value.SmtpRelay, _smtpSettings.Value.SmtpPort))
            {
                emailClient.Credentials = new NetworkCredential(_smtpSettings.Value.SmtpUser, _smtpSettings.Value.SmtpPassword);
                await emailClient.SendMailAsync(message);
            }
        }
    }
}
