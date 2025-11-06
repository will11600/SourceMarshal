namespace SourceMarshal.Application;

public static class AsyncStateProviderExtensions
{
    public static TState GetState<TState, TProvider>(this TProvider provider) where TProvider : IAsyncStateProvider<TState>
    {
        using var scope = provider.Lock.EnterScope();
        return provider.CurrentState;
    }

    public static void UpdateState<TState, TProvider>(this TProvider provider, ref TState? state) where TProvider : IAsyncStateProvider<TState>
    {
        using var scope = provider.Lock.EnterScope();
        if (provider.CompareTo(state) > 0)
        {
            state = provider.CurrentState;
        }
    }
}
