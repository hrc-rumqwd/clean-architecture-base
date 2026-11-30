using BaseCleanArchitecture.Application.Email;
using Microsoft.Extensions.DependencyInjection;

namespace BaseCleanArchitecture.Infrastructure.Services.Emails.Smtp
{
    public static class SmtpEmailDependencyRegistration
    {
        public static IServiceCollection RegisterSmtpMail(this IServiceCollection services)
        {
            //services.AddScoped<IEmailService, >
            return services;
        }
    }
}
