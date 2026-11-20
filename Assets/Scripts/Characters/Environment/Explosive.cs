using UnityEngine;

public class Explosive : StaticInteractable
{
    public float strength;
    public float falloffDistanceStart;
    public float knockbackRadius;
    public float damage;

    public EventBus<KnockbackEvent> KnockbackEventBus;

    public void Explode(CharacterPhysicsBody body)
    {
        KnockbackEventBus.Raise(new KnockbackEvent(transform.position, strength, falloffDistanceStart, knockbackRadius, LayerMask.GetMask("Characters")));
    }

    public void DealDamage(HealthComponent healthComponent)
    {
        healthComponent.DealDamage(damage);
    }

    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}
