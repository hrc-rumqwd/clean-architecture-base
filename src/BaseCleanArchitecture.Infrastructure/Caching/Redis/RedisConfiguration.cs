using BaseCleanArchitecture.Infrastructure.Shared.Options;
using Microsoft.Extensions.Configuration;

namespace BaseCleanArchitecture.Infrastructure.Caching.Redis
{
    public class RedisConfigurationOption : ConfigureOptionBase<RedisConfiguration>
    {
        public RedisConfigurationOption(IConfiguration configuration) : base("Caching:Redis", configuration)
        {
        }
    }

    public class RedisConfiguration : ConfigurationBase
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
        public bool AbortConnect { get; set; }
    }
}
