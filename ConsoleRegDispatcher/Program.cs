// See https://aka.ms/new-console-template for more information

using Shaghi.EventDispatcher.Impelemntions;
using Shahgi.UserNotifService;

Console.WriteLine("Hello, World!");

//DispatcherWithRegisterListeners();
DispatcherWithAutoListeners();
await DispatcherWithAutoListenersAsynchronously();
Console.WriteLine("Press any key to exit...");
Console.ReadKey();
return;

void DispatcherWithRegisterListeners()
{
    var dispatcher = new ReflectionEventDispatcher();
    dispatcher.RegisterListener<UserRegisteredEvent,SendWelcomeEmailListener>();
    dispatcher.RegisterListener<UserPayedOrderEvent,PayedOrderListener>();

    dispatcher.Dispatch(new UserRegisteredEvent(){EventId = Guid.Empty, UserName = "John Doe" ,UserId = Guid.NewGuid(),OccurredOn = DateTime.Now});
    dispatcher.Dispatch(new UserPayedOrderEvent());
}

void DispatcherWithAutoListeners()
{
    var dispatcher = new ReflectionEventDispatcher(typeof(UserRegisteredEvent).Assembly);
    dispatcher.Dispatch(new UserRegisteredEvent(){EventId = Guid.Empty, UserName = "Mojtaba DispatcherAutoScan Listeners" ,UserId = Guid.NewGuid(),OccurredOn = DateTime.Now});
    dispatcher.Dispatch(new UserPayedOrderEvent());
}

async Task DispatcherWithAutoListenersAsynchronously()
{
    await Task.Delay(3000);
    Console.Clear();
    var dispatcher = new ReflectionEventDispatcher(typeof(UserRegisteredEvent).Assembly);
    await dispatcher.DispatchAsync(new UserRegisteredEvent(){EventId = Guid.Empty, UserName = "Mojtaba DispatcherAutoScan Listeners With Async" ,UserId = Guid.NewGuid(),OccurredOn = DateTime.Now});
    await Task.Delay(2000);
    await dispatcher.DispatchAsync(new UserPayedOrderEvent());
}