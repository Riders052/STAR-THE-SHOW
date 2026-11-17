using UnityEngine;
using System;

[Serializable]
public struct VelocityChannel
{
    public Vector2 velocity {
        get => velocity;
        private set => velocity = Vector2.ClampMagnitude(value, maxMagnitude);
    }
    public float maxMagnitude { get; }

    public void AddForce(Vector2 force, float dt = 0.01f, float mass = 1, ForceMode2D forceMode = ForceMode2D.Force)
    {
        switch (forceMode)
        {
            case ForceMode2D.Force:
                velocity += force / mass * dt;
                break;
            case ForceMode2D.Impulse:
                velocity += force;
                break;
        }
    }

    public void DecayVelocity(float decay)
    {
        velocity = velocity.normalized * Math.Max(0, velocity.magnitude - decay);
    }

    public void Reset() => velocity = Vector2.zero;

    public void SetVelocity(Vector2 newVel)
    {
        velocity = newVel;
    }

    public void SetVelocity(float x, float y)
    {
        velocity = new Vector2(x, y);
    }

    public void CollideAgainstSurface(Vector2 normal, float bounce = 0)
    {
        if (normal == Vector2.zero) return;
        if (velocity == Vector2.zero) return;
        if (Vector2.Dot(velocity.normalized, normal.normalized) > 0) return;

        if (bounce < 0) bounce = 0;

        Vector2 i = (Vector2)Vector3.ProjectOnPlane(velocity, normal);
        Vector2 j = (Vector2)Vector3.ProjectOnPlane(-velocity, i.normalized);

        velocity = i + bounce * j;
    }

    public void Redirect(Vector2 dir)
    {
        if(dir == Vector2.zero) return;
        if (velocity == Vector2.zero) return;
        
        SetVelocity(dir.normalized * velocity.magnitude);
    }

    public VelocityChannel(Vector2 velocity, float maxMagnitude=1)
    {
        this.maxMagnitude = maxMagnitude;
        this.velocity = velocity;
    }
}