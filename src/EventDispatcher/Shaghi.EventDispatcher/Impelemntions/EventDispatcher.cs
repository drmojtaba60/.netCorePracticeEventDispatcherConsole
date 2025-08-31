using System.Collections.Concurrent;
using System.Reflection;
using Shaghi.EventDispatcher.Abstrcations;

namespace Shaghi.EventDispatcher.Impelemntions;

public class ReflectionEventDispatcher : IReflectionEventDispatcher
{
    private readonly ConcurrentDictionary<Type, List<Type>> _listeners = new();

    public ReflectionEventDispatcher()
    {
        _listeners.Clear();
    }
    public ReflectionEventDispatcher(Assembly assembly)
    {
        _listeners.Clear();
        DiscoverListeners(assembly);
    }
    public void RegisterListener<TEvent,TListener>()
    {
        var eventType = typeof(TEvent);
        var listenerType = typeof(TListener);
        if (!_listeners.ContainsKey(eventType))
            _listeners[eventType] =[];// new (); //new List<Type>()
        _listeners[eventType].Add(listenerType);
    }

    private void DiscoverListeners(Assembly assembly)
    {
        //if (assembly == null) assembly=Assembly.GetEntryAssembly();
        var allTypes = assembly?.GetTypes()??[];

        foreach (var type in allTypes)
        {
            var interfaces = type.GetInterfaces();

            foreach (var iface in interfaces)
            {
                if (iface.IsGenericType &&
                    iface.GetGenericTypeDefinition() == typeof(IEventListener<>))
                {
                    var eventType = iface.GetGenericArguments()[0];

                    if (!_listeners.ContainsKey(eventType))
                        _listeners[eventType] = new List<Type>();

                    _listeners[eventType].Add(type);
                }
            }
        }
    }

    public void Dispatch<TEvent>(TEvent @event)
    {
        var eventType = typeof(TEvent);
        if (!_listeners.TryGetValue(eventType, out var listenerTypes))
            return;
        foreach (var listenerType in listenerTypes)
        {
            var instance = Activator.CreateInstance(listenerType);
            var methodName=nameof(IEventListener<IEvent>.Handle);
            var methodInfo = listenerType.GetMethod(methodName);//listenerType.GetMethod("Handle");
            methodInfo?.Invoke(instance, [@event]);//methodInfo?.Invoke(instance, new object[] { @event });
        }
    }
    public async Task DispatchAsync<TEvent>(TEvent @event) where TEvent : IEvent
    {
        var eventType = typeof(TEvent);

        if (!_listeners.TryGetValue(eventType, out var listeners))
            return;

        foreach (var listenerType in listeners)
        {
            var instance = Activator.CreateInstance(listenerType);
            var methodInfo = typeof(IEventListener<TEvent>).GetMethod(nameof(IEventListener<TEvent>.HandleAsync));

            if (methodInfo != null)
            {
                //var task = (Task)methodInfo.Invoke(instance, new object[] { @event });
                var task = (Task)methodInfo.Invoke(instance, [ @event ]);
                if (task != null)
                    await task;
            }
        }
    }
}