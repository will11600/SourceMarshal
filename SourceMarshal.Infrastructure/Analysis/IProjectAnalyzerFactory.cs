namespace SourceMarshal.Infrastructure.Analysis;

internal interface IProjectAnalyzerFactory<TSelf> where TSelf : IProjectAnalyzerFactory<TSelf>
{
    public static abstract IEnumerable<TSelf> Find(string path, CancellationToken cancellationToken);
}
