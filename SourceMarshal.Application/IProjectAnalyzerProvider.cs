namespace SourceMarshal.Application;

public interface IProjectAnalyzerProvider
{
    IEnumerable<IProjectAnalyzer> FromProjectRoot(string directoryPath, CancellationToken cancellationToken);
}
