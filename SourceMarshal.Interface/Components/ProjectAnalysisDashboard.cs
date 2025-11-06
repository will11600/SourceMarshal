using SourceMarshal.Application;
using Spectre.Console;

namespace SourceMarshal.Interface.Components;

internal sealed class ProjectAnalysisDashboard : LiveComponentUpdater<IProjectAnalyzer, IProjectAnalysis>
{
    private static readonly TimeSpan _refreshRate = TimeSpan.FromMilliseconds(33L, 330L);

    public override IReadOnlyList<ILiveComponent<IProjectAnalysis>> Components { get; }

    private readonly Rows _rows;

    public ProjectAnalysisDashboard(ProjectTable table, ProjectSizeBreakdown projectSizeBreakdown) : base()
    {
        ArgumentNullException.ThrowIfNull(table, nameof(table));
        ArgumentNullException.ThrowIfNull(projectSizeBreakdown, nameof(projectSizeBreakdown));
        _rows = new Rows(table, projectSizeBreakdown);
        Components = [projectSizeBreakdown, table];
    }

    public override Task StartAsync(CancellationToken cancellationToken)
    {
        return UpdateAsync(_rows, _refreshRate, cancellationToken);
    }
}