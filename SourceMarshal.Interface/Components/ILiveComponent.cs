using Spectre.Console.Rendering;

namespace SourceMarshal.Interface.Components;

public interface ILiveComponent<T> : IRenderable
{
    public void Update(IReadOnlyCollection<T> data);
}