namespace SourceMarshal.Linux;

using SourceMarshal.Application;

internal sealed class FileDisposalService : IFileDisposalService
{
    public void MoveToTrash(string path)
    {
        var process = new System.Diagnostics.Process
        {
            StartInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "gio",
                Arguments = $"trash \"{path}\"",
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
            MoveToRecycleBinLinuxTrashCli(path);
        }
    }

    private static void MoveToRecycleBinLinuxTrashCli(string filePath)
    {
        var process = new System.Diagnostics.Process
        {
            StartInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "trash-put",
                Arguments = $"\"{filePath}\"",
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
