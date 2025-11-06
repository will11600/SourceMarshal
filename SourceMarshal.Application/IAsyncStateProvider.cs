namespace SourceMarshal.Application;

public interface IAsyncStateProvider<T> : IComparable<T>
{
    public Lock Lock { get; }

    public T CurrentState { get; }

    public Task Task { get; }
}
