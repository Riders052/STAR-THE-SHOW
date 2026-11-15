using UnityEngine;
using System.Collections.Generic;
using System;

public abstract class EventBus<T> : ScriptableObject
{
    private readonly List<Action<T>> Listeners = new();

    public void Subscribe(Action<T> listener)
    {
        if(!Listeners.Contains(listener) && listener != null)
            Listeners.Add(listener);
    }
    
    public void Unsubscribe(Action<T> listener)
    {
        if(listener != null && Listeners.Contains(listener))
        {
            Listeners.Remove(listener);
        }
    }

    public void Raise(T eventData)
    {
        for (int i = Listeners.Count - 1; i >= 0 ; i--)
        {
            Listeners[i]?.Invoke(eventData);
        }
    }

    public void OnDisable()
    {
        Listeners.Clear();
    }
}
