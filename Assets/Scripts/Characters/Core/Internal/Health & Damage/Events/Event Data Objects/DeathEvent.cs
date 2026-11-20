using UnityEngine;
using System;
[Serializable]
public struct DeathEvent
{
    public Health Health;
    public GameObject DeadObject;

    public DeathEvent(HealthComponent healthComponent)
    {
        Health = healthComponent.Health;
        DeadObject = healthComponent.gameObject;
    }
}
