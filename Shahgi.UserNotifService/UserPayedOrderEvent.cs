using Shaghi.EventDispatcher.Abstrcations;

namespace Shahgi.UserNotifService;

public record UserPayedOrderEvent : IEvent
{
    public DateTime OccurredOn { get; set; }=DateTime.Now;
    public Guid OrderId { get; set; }=Guid.NewGuid();
    public Guid UserId { get; set; }=Guid.NewGuid();
}