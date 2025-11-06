using SourceMarshal.Application;

namespace SourceMarshal.Infrastructure.Analysis;

internal readonly record struct ProjectAnalysisState : IProjectAnalysis
{
    public long FileCount { get; init; }

    public long ByteCount { get; init; }

    public DateTime LastModified { get; init; }

    public DirectoryInfo Source { get; init; }

    public DateTime Changed { get; init; }
}
