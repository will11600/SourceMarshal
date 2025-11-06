using Microsoft.Extensions.DependencyInjection;
using SourceMarshal.Infrastructure.Analysis;
using SourceMarshal.Interface.Commands;
using SourceMarshal.Interface.Components;
using Spectre.Console.Cli;

namespace SourceMarshal.Interface;

public class SourceMarshallApp
{
    private readonly CommandApp<CleanCommand> _commandApp;

    public SourceMarshallApp()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        TypeRegistrar registrar = new(services);
        _commandApp = new CommandApp<CleanCommand>(registrar);
        _commandApp.Configure(ConfigureApp);
    }

    protected virtual void ConfigureServices(IServiceCollection services)
    {
        services.AddProjectAnalyzers();
        services.AddComponents();
    }

    protected virtual void ConfigureApp(IConfigurator config)
    {
        #if DEBUG
        config.PropagateExceptions();
        config.ValidateExamples();
        #endif
    }

    public void Run(string[] args)
    {
        _commandApp.Run(args);
    }
}
