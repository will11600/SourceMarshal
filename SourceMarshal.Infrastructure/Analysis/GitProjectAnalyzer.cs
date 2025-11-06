using LibGit2Sharp;
using System.Threading.Channels;

namespace SourceMarshal.Infrastructure.Analysis;

internal sealed class GitProjectAnalyzer : ProjectAnalyzer, IProjectAnalyzerFactory<GitProjectAnalyzer>, IDisposable
{
    private bool _disposed;
    private readonly Repository _repository;

    public GitProjectAnalyzer(string path, CancellationToken cancellationToken) : base(path, cancellationToken)
    {
        _repository = new Repository(path);
    }

    protected override async Task DiscoverSourceFilesAsync(ChannelWriter<FileInfo> writer, CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ValueTask write = ValueTask.CompletedTask;
        foreach (var entry in _repository.RetrieveStatus())
        {
            string absolutePath = Path.Combine(Source.FullName, entry.FilePath.NormalizeDirectorySeparators());
            FileInfo fileInfo = new(absolutePath);
            await write;
            write = writer.WriteAsync(fileInfo, cancellationToken);
        }
    }

    public static IEnumerable<GitProjectAnalyzer> Find(string path, CancellationToken cancellationToken)
    {
        string gitDirectory = Path.Combine(path, ".git");
        if (Directory.Exists(gitDirectory))
        {
            yield return new GitProjectAnalyzer(path, cancellationToken);
        }
    }

    private void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _repository.Dispose();
            }

            // TODO: free unmanaged resources (unmanaged objects) and override finalizer
            // TODO: set large fields to null
            _disposed = true;
        }
    }

    // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
    // ~GitProjectAnalyzer()
    // {
    //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
    //     Dispose(disposing: false);
    // }

    public void Dispose()
    {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}