using System;
using UnityEngine;

[Serializable]
public struct KnockbackEvent
{
    public Vector2 point;
    public float strength;
    public float falloffDistanceStart;
    public float knockbackRadius;
    public LayerMask affectedLayers;
    public KnockbackEvent(Vector2 point, float strength, float falloffDistanceStart, float knockbackRadius, LayerMask affectedLayers)
    {
        this.point = point;
        this.strength = strength;
        this.falloffDistanceStart = falloffDistanceStart;
        this.knockbackRadius = knockbackRadius;
        this.affectedLayers = affectedLayers;
    }
}


[CreateAssetMenu(fileName = "DamageTakenEventBus", menuName = "Game/Characters/Event Buses/Knockback Event Bus")]
public class KnockbackEventBus : EventBus<KnockbackEvent> { }
