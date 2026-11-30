using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Reflection;

namespace BaseCleanArchitecture.Infrastructure.Shared.Options;

public static class ConfigureOptionsExtensions
{
    public static IServiceCollection ConfigureOptionsFromAssembly(this IServiceCollection services, Assembly assembly)
    {
        var configurationTypes = assembly.GetTypes()
            .Where(x =>
                x is { IsClass: true, IsAbstract: false } &&
                GetConfigureOptionsBase(x) != null
            );


        foreach (var implementType in configurationTypes)
        {
            var baseType = GetConfigureOptionsBase(implementType);
            var configurationType = baseType.GetGenericArguments()[0];

            var serviceType = typeof(IConfigureOptions<>)
                .MakeGenericType(configurationType);

            services.AddSingleton(serviceType, provider =>
            {
                return ActivatorUtilities.CreateInstance(
                    provider,
                    implementType);
            });

        }

        return services;
    }

    private static Type? GetConfigureOptionsBase(Type type)
    {
        while (type != null && type != typeof(object))
        {
            if (type.IsGenericType &&
                type.GetGenericTypeDefinition() ==
                typeof(ConfigureOptionBase<>))
            {
                return type;
            }

            type = type.BaseType!;
        }

        return null;
    }
}
