using SourceMarshal.Application;

namespace SourceMarshal.Infrastructure.Analysis;

internal sealed class ProjectAnalyzerProvider : IProjectAnalyzerProvider
{
    public delegate IEnumerable<IProjectAnalyzer> Factory(string path, CancellationToken cancellationToken);

    public IEnumerable<IProjectAnalyzer> FromProjectRoot(string directoryPath, CancellationToken cancellationToken)
    {
        IEnumerator<Factory> enumerator = Factories();
        int count = 0;

        while (enumerator.MoveNext() && count < 1)
        {
            foreach (var analyzer in enumerator.Current(directoryPath, cancellationToken))
            {
                yield return analyzer;
                count++;
            }
        }
    }

    private IEnumerator<Factory> Factories()
    {
        //yield return GitProjectAnalyzer.Find; Disabled: not working.
        yield return UnityProjectAnalyzer.Find;
        yield return DotNetProjectAnalyzer.Find;
    }
}
