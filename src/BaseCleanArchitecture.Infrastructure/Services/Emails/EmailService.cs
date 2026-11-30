using BaseCleanArchitecture.Application.Email;
using BaseCleanArchitecture.Infrastructure.Services.Emails.Smtp.Models;
using Microsoft.Extensions.Logging;

namespace BaseCleanArchitecture.Infrastructure.Services.Emails
{
    public class EmailService : IEmailService
    {
        protected readonly ILogger _logger;

        public EmailService(ILogger logger)
        {
            _logger = logger;
        }

        public virtual Task<SendMailResult> SendMailAsync(SendMailRequest request)
        {
            return Task.FromResult<SendMailResult>(default);
        }
    }
}
