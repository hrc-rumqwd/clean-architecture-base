using BaseCleanArchitecture.Application.Caching;
using BaseCleanArchitecture.Application.Email;
using BaseCleanArchitecture.Domain.Customers;
using BaseCleanArchitecture.Infrastructure.Caching.Redis;
using BaseCleanArchitecture.Infrastructure.Data;
using BaseCleanArchitecture.Infrastructure.Data.Repositories;
using BaseCleanArchitecture.Infrastructure.Services.Emails.Smtp;
using BaseCleanArchitecture.Infrastructure.Shared.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BaseCleanArchitecture.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Database")));

        services.AddScoped<IUnitOfWork>(sp =>
            sp.GetRequiredService<AppDbContext>());

        services.AddScoped<ICustomerRepository, CustomerRepository>();

        services.ConfigureOptionsFromAssembly(typeof(DependencyInjection).Assembly);

        //services.AddHttpClient("EmailApi", client =>
        //    client.BaseAddress = new Uri(configuration["Email:BaseUrl"]!));

        services.AddScoped<IEmailService, SmtpEmailService>();
        services.AddScoped<ICacheService, RedisCacheService>();

        services.AddRedisCache();

        return services;
    }
}
