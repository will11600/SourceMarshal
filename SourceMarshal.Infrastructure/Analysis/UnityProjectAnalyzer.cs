using System.Buffers;
using System.Threading.Channels;

namespace SourceMarshal.Infrastructure.Analysis;

internal sealed class UnityProjectAnalyzer : ProjectAnalyzer, IProjectAnalyzerFactory<UnityProjectAnalyzer>
{
    private static readonly SearchValues<string> _artifactDirectories = SearchValues.Create(
        ["Library", "Temp", "Obj", "Build", "Builds", "Logs", "UserSettings", "MemoryCaptures", "Recordings"], 
        StringComparison.OrdinalIgnoreCase);

    public UnityProjectAnalyzer(string path, CancellationToken cancellationToken) : base(path, cancellationToken)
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

    public static IEnumerable<UnityProjectAnalyzer> Find(string path, CancellationToken cancellationToken)
    {
        string projectVersionPath = Path.Combine(path, "ProjectSettings/ProjectVersion.txt");
        if (File.Exists(projectVersionPath))
        {
            yield return new UnityProjectAnalyzer(path, cancellationToken);
        }
    }
}
