using UnityEngine;
using System;
[Serializable]
public struct DamageTakenEvent
{
    public Health Health;
    public GameObject DamagedObject;
    public float Amount;

    public DamageTakenEvent(HealthComponent healthComponent, float Amount)
    {
        Health = healthComponent.Health;
        DamagedObject = healthComponent.gameObject;
        this.Amount = Amount;
    }
}
