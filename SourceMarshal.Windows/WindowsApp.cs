namespace SourceMarshal.Windows;

using Microsoft.Extensions.DependencyInjection;
using SourceMarshal.Interface;

public sealed class WindowsApp : SourceMarshallApp
{
    protected override void ConfigureServices(IServiceCollection services)
    {
        base.ConfigureServices(services);
        services.AddFileDisposalService();
    }
}
