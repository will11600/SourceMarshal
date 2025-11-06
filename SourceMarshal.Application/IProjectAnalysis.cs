namespace SourceMarshal.Application;

public interface IProjectAnalysis
{
    long FileCount { get; }

    long ByteCount { get; }

    DateTime LastModified { get; }

    DirectoryInfo Source { get; }

    DateTime Changed { get; }
}
