namespace SourceMarshal.Windows;

using Microsoft.Extensions.DependencyInjection;
using SourceMarshal.Application;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFileDisposalService(this IServiceCollection services)
    {
        return services.AddSingleton<IFileDisposalService, FileDisposalService>();
    }
}
