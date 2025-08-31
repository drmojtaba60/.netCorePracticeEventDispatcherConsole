using Shaghi.EventDispatcher.Abstrcations;

namespace Shahgi.UserNotifService;

public class PayedOrderListener : IEventListener<UserPayedOrderEvent>
{
    public void Handle(UserPayedOrderEvent @event)
    {
        Console.WriteLine($"Payed Order {@event.OrderId} on {@event.OccurredOn} by user {@event.UserId}");
    }

    public async Task HandleAsync(UserPayedOrderEvent @event)
    {
        await Task.Delay(330);
        Console.WriteLine($"Payed Order {@event.OrderId} on {@event.OccurredOn} by user {@event.UserId}");
        await Task.CompletedTask;
    }
}