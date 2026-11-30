using BaseCleanArchitecture.Application.Email;
using BaseCleanArchitecture.Infrastructure.Services.Emails.Smtp.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace BaseCleanArchitecture.Infrastructure.Services.Emails.Smtp
{
    public class SmtpEmailService : EmailService
    {
        private readonly SmtpEmailConfiguration _configuration;

        public SmtpEmailService(IOptions<SmtpEmailConfiguration> configuration, ILogger<SmtpEmailService> logger)
            : base(logger)
        {
            _configuration = configuration.Value;
        }

        public override async Task<SendMailResult> SendMailAsync(SendMailRequest request)
        {
            try
            {
                var email = new MimeMessage();
                email.From.Add(new MailboxAddress("No-Reply", _configuration.UserName));
                email.To.Add(MailboxAddress.Parse(request.ReceiverEmail));

                email.Subject = !string.IsNullOrEmpty(_configuration.SubjectPrefix)
                    ? $"{_configuration.SubjectPrefix} - {request.Title}"
                    : request.Title;

                // Kết hợp nội dung của cả hai báo cáo
                var bodyBuilder = new BodyBuilder();
                bodyBuilder.HtmlBody = request.Body;
                email.Body = bodyBuilder.ToMessageBody();

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_configuration.Server, _configuration.Port, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_configuration.UserName, _configuration.Password);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                return new SendMailResult
                {
                    IsSent = true,
                    ReceiverEmail = request.ReceiverEmail,
                    TriggerAt = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occured when sending email, message: {ex.Message}");
                return new SendMailResult
                {
                    IsSent = false,
                    ReceiverEmail = request.ReceiverEmail,
                    TriggerAt = DateTime.Now,
                    Message = ex.Message
                };
            }
        }
    }
}
