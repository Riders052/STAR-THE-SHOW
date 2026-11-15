using UnityEngine;
using System.Collections.Generic;
using System;

public abstract class VoidEventBus : ScriptableObject
{
    private readonly List<Action> Listeners = new();

    public void Subscribe(Action listener)
    {
        if (!Listeners.Contains(listener) && listener != null)
            Listeners.Add(listener);
    }

    public void Unsubscribe(Action listener)
    {
        if (listener != null && Listeners.Contains(listener))
        {
            Listeners.Remove(listener);
        }
    }

    public void Raise()
    {
        for (int i = Listeners.Count - 1; i >= 0; i--)
        {
            Listeners[i]?.Invoke();
        }
    }

    public void OnDisable()
    {
        Listeners.Clear();
    }
}
