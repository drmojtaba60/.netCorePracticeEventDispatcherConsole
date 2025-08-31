namespace Shaghi.EventDispatcher.Abstrcations;

public interface IEvent
{
    DateTime OccurredOn { get; set; }
}