using SourceMarshal.Application;
using Spectre.Console;
using Spectre.Console.Rendering;
using System.Runtime.InteropServices;
using System.Threading.Channels;

namespace SourceMarshal.Interface.Components;

internal abstract class LiveComponentUpdater<TProcess, TState> where TProcess : IAsyncStateProvider<TState>, TState
{
    internal readonly struct FixedRateLiveDisplay : IDisposable, IAsyncDisposable
    {
        private readonly CancellationToken _cancellationToken;
        private readonly PeriodicTimer _timer;
        private readonly Task _task;

        private FixedRateLiveDisplay(LiveComponentUpdater<TProcess, TState> updater, LiveDisplay display, PeriodicTimer timer, CancellationToken cancellationToken)
        {
            Updater = updater;
            _timer = timer;
            _cancellationToken = cancellationToken;
            _task = display.StartAsync(RenderAsync);
        }

        public LiveComponentUpdater<TProcess, TState> Updater { get; }

        private async Task RenderAsync(LiveDisplayContext context)
        {
            do
            {
                Updater.UpdateInternalState();
                Updater.PropagateStateToComponents();
                context.Refresh();
            }
            while (await _timer.WaitForNextTickAsync(_cancellationToken));
        }

        public void Dispose()
        {
            _timer.Dispose();
        }

        public async ValueTask DisposeAsync()
        {
            Dispose();
            await _task;
        }

        public static FixedRateLiveDisplay Start(LiveComponentUpdater<TProcess, TState> updater, IRenderable target, TimeSpan refreshRate, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(updater, nameof(updater));
            ArgumentNullException.ThrowIfNull(target, nameof(target));
            LiveDisplay display = AnsiConsole.Live(target);
            PeriodicTimer timer = new(refreshRate);
            return new FixedRateLiveDisplay(updater, display, timer, cancellationToken);
        }
    }

    public abstract IReadOnlyList<ILiveComponent<TState>> Components { get; }

    protected readonly Channel<TProcess> processChannel;

    protected readonly List<TProcess> processes;
    public IReadOnlyCollection<TProcess> Processes { get; }

    protected readonly Dictionary<TProcess, TState> states;

    protected Lock Lock { get; }

    public LiveComponentUpdater()
    {
        processes = [];
        Processes = processes.AsReadOnly();
        states = [];
        processChannel = Channel.CreateUnbounded<TProcess>();
        Lock = new();
    }

    public abstract Task StartAsync(CancellationToken cancellationToken);

    protected virtual async Task UpdateAsync(IRenderable target, TimeSpan refreshRate, CancellationToken cancellationToken)
    {
        var display = FixedRateLiveDisplay.Start(this, target, refreshRate, cancellationToken);
        try
        {
            await ReadEntriesAsync(cancellationToken);
            await Task.WhenAll(processes.Select(TaskOf));
        }
        finally
        {
            await display.DisposeAsync();
        }
    }

    protected virtual async Task ReadEntriesAsync(CancellationToken cancellationToken)
    {
        await foreach (TProcess process in processChannel.Reader.ReadAllAsync(cancellationToken))
        {
            using var scope = Lock.EnterScope();
            processes.Add(process);
        }
    }

    protected virtual void PropagateStateToComponents()
    {
        foreach (var component in Components)
        {
            component.Update(states.Values);
        }
    }

    protected virtual void UpdateInternalState()
    {
        using var scope = Lock.EnterScope();
        foreach (var process in processes)
        {
            using var objScope = process.Lock.EnterScope();

            ref TState? state = ref CollectionsMarshal.GetValueRefOrAddDefault(states, process, out bool exists);

            if (exists)
            {
                process.UpdateState(ref state);
                continue;
            }

            state = process.GetState<TState, TProcess>();
        }
    }

    public virtual ValueTask AddProcessAsync(TProcess process, CancellationToken cancellationToken = default)
    {
        return processChannel.Writer.WriteAsync(process, cancellationToken);
    }

    public virtual void FinalizeProcesses()
    {
        processChannel.Writer.Complete();
    }

    protected static Task TaskOf(TProcess process)
    {
        return process.Task;
    }
}
