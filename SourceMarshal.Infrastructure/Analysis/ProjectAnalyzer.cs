using SourceMarshal.Application;
using System.Threading.Channels;

namespace SourceMarshal.Infrastructure.Analysis;

internal abstract class ProjectAnalyzer : IProjectAnalyzer
{
    public long FileCount { get; private set; }

    public long ByteCount { get; private set; }

    public DateTime LastModified { get; private set; }

    public DirectoryInfo Source { get; }

    public Task Task { get; }

    public DateTime Changed { get; private set; }

    public Lock Lock { get; }

    public IProjectAnalysis CurrentState => new ProjectAnalysisState()
    {
        ByteCount = ByteCount,
        FileCount = FileCount,
        LastModified = LastModified,
        Source = Source,
        Changed = Changed
    };

    public ProjectAnalyzer(string path, CancellationToken cancellationToken = default)
    {
        Lock = new Lock();
        Source = new(path);
        Task = ProcessFilesAsync(cancellationToken);
    }

    private async Task ProcessFilesAsync(CancellationToken cancellationToken)
    {
        var discoveredFiles = Channel.CreateUnbounded<FileInfo>();

        Task discoverTask = DiscoverSourceFilesAsync(discoveredFiles.Writer, cancellationToken);
        Task aggregateTask = AggregateFilesAsync(discoveredFiles.Reader, cancellationToken);

        await discoverTask;
        discoveredFiles.Writer.Complete();
        await aggregateTask;
    }

    private async Task AggregateFilesAsync(ChannelReader<FileInfo> reader, CancellationToken cancellationToken)
    {
        await foreach (FileInfo file in reader.ReadAllAsync(cancellationToken))
        {
            using var scope = Lock.EnterScope();
            FileCount++;
            ByteCount += file.Length;
            DateTime lastWriteTimeUtc = file.LastWriteTimeUtc;
            if (lastWriteTimeUtc > LastModified)
            {
                LastModified = lastWriteTimeUtc;
            }
            Changed = DateTime.UtcNow;
        }
    }

    protected abstract Task DiscoverSourceFilesAsync(ChannelWriter<FileInfo> writer, CancellationToken cancellationToken);

    public int CompareTo(IProjectAnalysis? other)
    {
        return other is null ? 1 : Changed.CompareTo(other.Changed);
    }
}