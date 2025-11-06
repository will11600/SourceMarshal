namespace SourceMarshal.Windows;

using SourceMarshal.Application;
using System.Runtime.InteropServices;

internal sealed class FileDisposalService : IFileDisposalService
{
    private const uint FO_DELETE = 0x0003;
    private const ushort FOF_ALLOWUNDO = 0x0040;
    private const ushort FOF_NOCONFIRMATION = 0x0010;
    private const ushort FOF_SILENT = 0x0004;

    [DllImport("shell32.dll", CharSet = CharSet.Auto)]
    private static extern int SHFileOperation(ref SHFILEOPSTRUCT FileOp);

    public void MoveToTrash(string path)
    {
        var shf = new SHFILEOPSTRUCT
        {
            wFunc = FO_DELETE,
            pFrom = path + '\0' + '\0',
            fFlags = FOF_ALLOWUNDO | FOF_NOCONFIRMATION | FOF_SILENT
        };

        int result = SHFileOperation(ref shf);
        if (result != 0)
        {
            throw new IOException($"Failed to move file to recycle bin. Error code: {result}");
        }
    }
}
