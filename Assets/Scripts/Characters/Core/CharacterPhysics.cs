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
        locomotionVelocity = new VelocityChannel(Vector2.zero, 10);
        knockbackVelocity = new VelocityChannel(Vector2.zero, 10);
    }
}