using Microsoft.Extensions.DependencyInjection;
using SourceMarshal.Interface;

namespace SourceMarshal.Mac;

public sealed class MacApp : SourceMarshallApp
{
    protected override void ConfigureServices(IServiceCollection services)
    {
        base.ConfigureServices(services);
        services.AddFileDisposalService();
    }
}
