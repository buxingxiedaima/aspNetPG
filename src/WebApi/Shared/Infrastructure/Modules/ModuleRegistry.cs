using WebApi.Modules.Users.Api;

namespace WebApi.Shared.Infrastructure.Modules;

public static class ModuleRegistry
{
    public static IReadOnlyCollection<IAppModule> Modules { get; } =
    [
        new UsersModule()
    ];

    public static IServiceCollection AddModules(this IServiceCollection services, IConfiguration configuration)
    {
        foreach (var module in Modules)
        {
            module.AddModule(services, configuration);
        }

        return services;
    }
}
