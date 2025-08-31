using System.Reflection;

namespace Shaghi.EventDispatcher.Abstrcations;

public interface IReflectionEventDispatcher
{
    void Dispatch<TEvent>(TEvent @event);
}