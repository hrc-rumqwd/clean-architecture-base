using BaseCleanArchitecture.Infrastructure.Services.Emails.Smtp.Models;

namespace BaseCleanArchitecture.Application.Email
{
    public interface IEmailService
    {
        public Task<SendMailResult> SendMailAsync(SendMailRequest request);
    }
}
