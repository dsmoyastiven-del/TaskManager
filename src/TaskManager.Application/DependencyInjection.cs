using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Application.Dispatching;
using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Application;

/// <summary>
/// Registro de los servicios de la capa Application: el dispatcher y todos los
/// command/query handlers del assembly, descubiertos por reflexión.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IDispatcher, Dispatcher>();

        var applicationAssembly = typeof(DependencyInjection).Assembly;

        services.RegisterHandlers(applicationAssembly, typeof(ICommandHandler<,>));
        services.RegisterHandlers(applicationAssembly, typeof(IQueryHandler<,>));

        return services;
    }

    private static void RegisterHandlers(this IServiceCollection services, Assembly assembly, Type openHandlerInterface)
    {
        var handlerRegistrations = assembly.GetTypes()
            .Where(type => type.IsClass && !type.IsAbstract)
            .SelectMany(type => type.GetInterfaces()
                .Where(@interface => @interface.IsGenericType && @interface.GetGenericTypeDefinition() == openHandlerInterface)
                .Select(@interface => new { ServiceType = @interface, ImplementationType = type }));

        foreach (var registration in handlerRegistrations)
        {
            services.AddScoped(registration.ServiceType, registration.ImplementationType);
        }
    }
}
