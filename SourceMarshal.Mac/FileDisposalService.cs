namespace SourceMarshal.Mac;

using SourceMarshal.Application;

internal sealed class FileDisposalService : IFileDisposalService
{
    public void MoveToTrash(string path)
    {
        string escapedPath = path.Replace("\"", "\\\"");
        var process = new System.Diagnostics.Process
        {
            StartInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "osascript",
                Arguments = $"-e 'tell application \"Finder\" to delete POSIX file \"{escapedPath}\"'",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };

        process.Start();
        process.WaitForExit();

        if (process.ExitCode != 0)
        {
            string error = process.StandardError.ReadToEnd();
            throw new IOException($"Failed to move file to trash: {error}");
        }
    }
}
