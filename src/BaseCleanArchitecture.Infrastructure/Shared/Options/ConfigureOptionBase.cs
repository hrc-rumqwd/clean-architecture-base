using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace BaseCleanArchitecture.Infrastructure.Shared.Options;

public class ConfigureOptionBase<TConfigurationBase> : IConfigureOptions<TConfigurationBase> where TConfigurationBase : ConfigurationBase
{
    protected readonly string _sectionName;
    private readonly IConfiguration _configuration;

    public ConfigureOptionBase(string sectionName, IConfiguration configuration)
    {
        _sectionName = sectionName;
        _configuration = configuration;
    }

    public void Configure(TConfigurationBase options)
    {
        _configuration.GetSection(_sectionName)
            .Bind(options);
    }
}
