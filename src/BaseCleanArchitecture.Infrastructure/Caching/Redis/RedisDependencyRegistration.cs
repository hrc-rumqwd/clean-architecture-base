using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BaseCleanArchitecture.Infrastructure.Caching.Redis
{
    public static class RedisDependencyRegistration
    {
        private const string ConnectionStringTemplate = "{host}:{port},username={username},password={password},abortConnect={abortConnect}";
        public static IServiceCollection AddRedisCache(this IServiceCollection services)
        {
            var provider = services.BuildServiceProvider();
            var configuration = provider.GetRequiredService<IOptions<RedisConfiguration>>()!.Value;
            
            // Validating if needed

            services.AddStackExchangeRedisCache(opt =>
                opt.Configuration = BuildConnectionString(configuration));

            return services;
        }

        private static string BuildConnectionString(string host, int port, string username, string pwd, bool? abortConnect = false)
            => string.Format(ConnectionStringTemplate, host, port, username, pwd, abortConnect ?? false);

        private static string BuildConnectionString(RedisConfiguration conf)
            => string.Format(ConnectionStringTemplate, conf.Host, conf.Port, conf.User, conf.Password, conf.AbortConnect);
    }
}
