using Microsoft.Extensions.DependencyInjection;

namespace WebApplication1.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register application-level services/configurations if needed (e.g., AutoMapper profiles).
        return services;
    }
}
