namespace SourceMarshal.Infrastructure;

internal static class StringExtensions
{
    public static string NormalizeDirectorySeparators(this string relativePath)
    {
        return relativePath.Replace('/', Path.DirectorySeparatorChar);
    }
}
