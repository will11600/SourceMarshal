namespace SourceMarshal.Application;

public interface IFileDisposalService
{
    public void MoveToTrash(string path);
}