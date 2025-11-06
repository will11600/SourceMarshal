using Microsoft.Extensions.DependencyInjection;
using SourceMarshal.Interface;

namespace SourceMarshal.Linux;

public sealed class LinuxApp : SourceMarshallApp
{
    protected override void ConfigureServices(IServiceCollection services)
    {
        base.ConfigureServices(services);
        services.AddFileDisposalService();
    }
}
