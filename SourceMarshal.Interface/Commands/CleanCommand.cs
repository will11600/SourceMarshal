using SourceMarshal.Application;
using SourceMarshal.Interface.Components;
using Spectre.Console;
using Spectre.Console.Cli;

namespace SourceMarshal.Interface.Commands;

internal sealed class CleanCommand(IProjectAnalyzerProvider projectAnalyzerProvider, ProjectAnalysisDashboard dashboard) : AsyncCommand<CleanCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        private const int DefaultInactivityThresholdDays = 90;

        [CommandArgument(0, "<Path>")]
        public string Path { get; set; } = string.Empty;

        //[CommandOption("[Days]")]
        //[DefaultValue(DefaultInactivityThresholdDays)]
        //public int InactivityThresholdDays { get; set; } = DefaultInactivityThresholdDays;

        //[CommandOption("[Archive]")]
        //public bool CreateArchives { get; set; }
    }

    private readonly IProjectAnalyzerProvider _projectAnalyzerProvider = projectAnalyzerProvider ?? throw new ArgumentNullException(nameof(projectAnalyzerProvider));
    private readonly ProjectAnalysisDashboard _dashboard = dashboard ?? throw new ArgumentNullException(nameof(dashboard));

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        DateTime startTime = DateTime.UtcNow;
        Task loadProjects = LoadProjectsAsync(settings.Path, cancellationToken);
        Task printProjects = _dashboard.StartAsync(cancellationToken);
        try
        {
            await printProjects;
            await loadProjects;

            Text completionMessage = new($"Complete! Scanned {_dashboard.Processes.Count} project(s) in {(DateTime.UtcNow - startTime).TotalMilliseconds:F2} milliseconds.", 
                Theme.Styles.Emerald);
            Padder padder = new(completionMessage, new Padding(0, 1));
            AnsiConsole.Write(padder);

            // TODO: delete artifacts of projects that haven't been worked on for over 90 days.

            return 0;
        }
        finally
        {
            foreach (var analyzer in _dashboard.Processes.OfType<IDisposable>())
            {
                analyzer.Dispose();
            }
        }
    }

    private async Task LoadProjectsAsync(string path, CancellationToken cancellationToken)
    {
        var projectScan = Directory.EnumerateDirectories(path)
            .AsParallel()
            .SelectMany(p => _projectAnalyzerProvider.FromProjectRoot(p, cancellationToken));
        await Parallel.ForEachAsync(projectScan, cancellationToken, _dashboard.AddProcessAsync);
        _dashboard.FinalizeProcesses();
    }

    public override ValidationResult Validate(CommandContext context, Settings settings)
    {
        return Directory.Exists(settings.Path) ? ValidationResult.Success() : ValidationResult.Error("Directory not found at the specified path.");
    }
}
