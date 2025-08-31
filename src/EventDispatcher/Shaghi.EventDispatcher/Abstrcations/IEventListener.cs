namespace Shaghi.EventDispatcher.Abstrcations;

public interface IEventListener<in T> where T: IEvent
{
    void Handle(T @event);
    Task HandleAsync(T @event);
}