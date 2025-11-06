using System.Buffers;
using System.Threading.Channels;

namespace SourceMarshal.Infrastructure.Analysis;

internal sealed class DotNetProjectAnalyzer : ProjectAnalyzer, IProjectAnalyzerFactory<DotNetProjectAnalyzer>
{
    private static readonly SearchValues<string> _artifactDirectories = SearchValues.Create(["Bin", "Obj"], StringComparison.OrdinalIgnoreCase);

    public DotNetProjectAnalyzer(string path, CancellationToken cancellationToken) : base(path, cancellationToken)
    {
    }

    protected override async Task DiscoverSourceFilesAsync(ChannelWriter<FileInfo> writer, CancellationToken cancellationToken)
    {
        List<Task> tasks = [];
        foreach (var subdirectory in Source.EnumerateDirectories())
        {
            if (_artifactDirectories.Contains(subdirectory.Name))
            {
                continue;
            }

            Task task = WriteFilesAsync(subdirectory, writer, cancellationToken);
            tasks.Add(task);
        }
        await Task.WhenAll(tasks);
    }

    private static async Task WriteFilesAsync(DirectoryInfo subdirectory, ChannelWriter<FileInfo> writer, CancellationToken cancellationToken)
    {
        foreach (var file in subdirectory.EnumerateFiles("*.*", SearchOption.AllDirectories))
        {
            await writer.WriteAsync(file, cancellationToken);
        }
    }

    public static IEnumerable<DotNetProjectAnalyzer> Find(string path, CancellationToken cancellationToken = default)
    {
        var solutionFileEnumerator = Directory.EnumerateFiles(path, "*.sln", SearchOption.TopDirectoryOnly);
        if (!solutionFileEnumerator.Any())
        {
            yield break;
        }

        var enumerator = Directory.EnumerateDirectories(path).GetEnumerator();
        for (string subdirectory = path; enumerator.MoveNext(); subdirectory = enumerator.Current)
        {
            var projectFileEnumerator = Directory.EnumerateFiles(subdirectory, "*.csproj", SearchOption.TopDirectoryOnly);
            if (projectFileEnumerator.Any())
            {
                yield return new DotNetProjectAnalyzer(subdirectory, cancellationToken);
            }
        }
    }
}
