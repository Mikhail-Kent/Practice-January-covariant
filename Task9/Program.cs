using System;
using System.Collections.Generic;

class EventArgs { }

class ButtonClickEventArgs : EventArgs 
{ 
    public int X { get; set; }
    public int Y { get; set; }
}

class KeyPressEventArgs : EventArgs 
{ 
    public char Key { get; set; }
}

delegate void EventHandler<in TEventArgs>(object sender, TEventArgs e)
    where TEventArgs : EventArgs;

class EventManager
{
    private Dictionary<Type, Delegate> handlers = new Dictionary<Type, Delegate>();

    public void RegisterHandler<TEventArgs>(EventHandler<TEventArgs> handler)
        where TEventArgs : EventArgs
    {
        Type key = typeof(TEventArgs);

        if (handlers.ContainsKey(key))
        {
            // Объединение с обработчиком
            var existing = (EventHandler<TEventArgs>)handlers[key];
            handlers[key] = (EventHandler<TEventArgs>)Delegate.Combine(existing, handler);
        }
        else
        {
            handlers[key] = handler;
        }
    }

    public void RaiseEvent<TEventArgs>(object sender, TEventArgs args)
        where TEventArgs : EventArgs
    {
        Type key = typeof(TEventArgs);

        if (handlers.ContainsKey(key))
        {
            var handler = (EventHandler<TEventArgs>)handlers[key];
            handler?.Invoke(sender, args);
        }

        if (key != typeof(EventArgs) && handlers.ContainsKey(typeof(EventArgs)))
        {
            var baseHandler = (EventHandler<EventArgs>)handlers[typeof(EventArgs)];
            baseHandler?.Invoke(sender, args);
        }
    }
}

class Program
{
    static void HandleAnyEvent(object sender, EventArgs e)
    {
        Console.WriteLine($"Generic handler: {e.GetType().Name}");
    }

    static void HandleButtonClick(object sender, ButtonClickEventArgs e)
    {
        Console.WriteLine($"Button clicked at ({e.X}, {e.Y})");
    }

    static void HandleKeyPress(object sender, KeyPressEventArgs e)
    {
        Console.WriteLine($"Key pressed: {e.Key}");
    }

    static void Main()
    {
        EventManager manager = new EventManager();

        manager.RegisterHandler<EventArgs>(HandleAnyEvent);
        manager.RegisterHandler<ButtonClickEventArgs>(HandleButtonClick);
        manager.RegisterHandler<KeyPressEventArgs>(HandleKeyPress);

        manager.RaiseEvent(this, new ButtonClickEventArgs { X = 100, Y = 200 });
        manager.RaiseEvent(this, new KeyPressEventArgs { Key = 'A' });
    }
}
