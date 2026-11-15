using UnityEngine;
using System.Collections.Generic;
using System;
using System.Linq;

public interface IEvent {    }

public abstract class EventBus<T> : ScriptableObject where T : IEvent
{
    private static readonly List<Action<T>> Listeners = new();

    public void Subscribe(Action<T> listener)
    {
        if(!Listeners.Contains(listener))
            Listeners.Add(listener);
    }
    public void Unsubscribe(Action<T> listener) => Listeners.Remove(listener);

    public void Raise(T eventData)
    {
        for (int i = Listeners.Count - 1; i >= 0 ; i--)
        {
            Listeners.ElementAt(i)?.Invoke(eventData);
        }
    }

    public static void OnDisable()
    {
        Listeners.Clear();
    }
}
