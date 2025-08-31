using Shaghi.EventDispatcher.Abstrcations;

namespace Shahgi.UserNotifService;

public class UserRegisteredEvent:IEvent
{
    public DateTime OccurredOn { get; set; }
    public Guid UserId { get; set; }
    public Guid EventId { get; set; }
    public string UserName { get; set; }
}