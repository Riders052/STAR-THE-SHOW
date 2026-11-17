using UnityEngine;
using System;

[Serializable]
public class CharacterPhysics
{

    public Rigidbody2D rb { get; }

    public VelocityChannel locomotionVelocity { get; private set; }
    public VelocityChannel knockbackVelocity { get; private set; }

    public Vector2 finalVelocity => locomotionVelocity.velocity + knockbackVelocity.velocity;

    public void ApplyVelocity() => rb.linearVelocity = finalVelocity;

    public CharacterPhysics(Rigidbody2D rb)
    {
        this.rb = rb;
        locomotionVelocity = new VelocityChannel(Vector2.zero);
        knockbackVelocity = new VelocityChannel(Vector2.zero);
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
}