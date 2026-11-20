using UnityEngine;
using System;
[Serializable]
public class CharacterPhysics
{

    public Rigidbody2D rb { get; }

    public VelocityChannel locomotionVelocity;
    public VelocityChannel knockbackVelocity;

    public Vector2 finalVelocity => locomotionVelocity.velocity + knockbackVelocity.velocity;

    public void ApplyVelocity() => rb.linearVelocity = finalVelocity;

    public CharacterPhysics(Rigidbody2D rb)
    {
        this.rb = rb;
        locomotionVelocity = new VelocityChannel(Vector2.zero);
        knockbackVelocity = new VelocityChannel(Vector2.zero);
    }

    public CharacterPhysics(Rigidbody2D rb, Vector2 locomotion, Vector2 knockback)
    {
        this.rb = rb;
        locomotionVelocity = new VelocityChannel(locomotion);
        knockbackVelocity = new VelocityChannel(knockback);
    }

    public void SetMovement(Vector2 movement)
    {
        locomotionVelocity.SetVelocity(movement);
    }

    public void CollideAgainstSurface(Vector2 normal, float bounce = 0)
    {
        locomotionVelocity.CollideAgainstSurface(normal, bounce);
        knockbackVelocity.CollideAgainstSurface(normal, bounce);
    }

    public void TakeKnockback(KnockbackEvent knockbackEvent)
    {
        
        float distance = Vector2.Distance(rb.position, knockbackEvent.point);

        if (distance > knockbackEvent.knockbackRadius) return;

        Vector2 knockbackDir = rb.position - knockbackEvent.point;

        if (distance < knockbackEvent.falloffDistanceStart)
        {
            knockbackVelocity.AddForce(knockbackDir.normalized * knockbackEvent.strength, forceMode: ForceMode2D.Impulse);
        }
        else
        {
            knockbackVelocity.AddForce(knockbackDir.normalized * knockbackEvent.strength * Mathf.InverseLerp(knockbackEvent.falloffDistanceStart, knockbackEvent.knockbackRadius, distance), forceMode: ForceMode2D.Impulse);
        }
    }
}