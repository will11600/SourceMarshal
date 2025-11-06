using Microsoft.Extensions.DependencyInjection;

namespace SourceMarshal.Interface.Components;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddComponents(this IServiceCollection services)
    {
        services.AddScoped<ProjectTable>();
        services.AddScoped<ProjectSizeBreakdown>();
        services.AddScoped<ProjectAnalysisDashboard>();
        return services;
    }
}
