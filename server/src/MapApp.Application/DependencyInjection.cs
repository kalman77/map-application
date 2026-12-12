using FluentValidation;
using MapApp.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MapApp.Application;

/// <summary>Registers the Application layer's services.</summary>
public static class DependencyInjection
{
    /// <summary>Adds use-case services, validators and the system clock.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, ServiceLifetime.Singleton);
        services.AddScoped<IPolygonService, PolygonService>();
        services.AddScoped<IMapObjectService, MapObjectService>();
        return services;
    }
}
