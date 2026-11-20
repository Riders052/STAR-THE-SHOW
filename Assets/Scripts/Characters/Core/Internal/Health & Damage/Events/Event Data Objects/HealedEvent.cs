using UnityEngine;
using System;
[Serializable]
public struct HealedEvent
{
    public Health Health;
    public GameObject HealedObject;
    public float Amount;

    public HealedEvent(HealthComponent healthComponent, float Amount)
    {
        Health = healthComponent.Health;
        HealedObject = healthComponent.gameObject;
        this.Amount = Amount;
    }
}
