using Shaghi.EventDispatcher.Abstrcations;

namespace Shahgi.UserNotifService;

public class SendWelcomeEmailListener : IEventListener<UserRegisteredEvent>
{
    public void Handle(UserRegisteredEvent @event)
    {
        Console.WriteLine($"Sending Email Welcome to {@event.UserName} on {@event.OccurredOn}");
    }

    public async Task HandleAsync(UserRegisteredEvent @event)
    {
        await Task.Delay(450);
        Console.WriteLine($"Sending Async Email Welcome to {@event.UserName} on {@event.OccurredOn}");
        await Task.CompletedTask;
    }
}