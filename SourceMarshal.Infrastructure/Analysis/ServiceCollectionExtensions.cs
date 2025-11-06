using Microsoft.Extensions.DependencyInjection;
using SourceMarshal.Application;

namespace SourceMarshal.Infrastructure.Analysis;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddProjectAnalyzers(this IServiceCollection services)
    {
        return services.AddSingleton<IProjectAnalyzerProvider, ProjectAnalyzerProvider>();
    }
}