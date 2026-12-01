using UnityEngine;
public struct AttackContext
{
    public Transform player;
    public Vector2 spawnPosition, spawnVelocity;
    public float warningDuration, bulletLifetime;

    public AttackContext(Transform player, Vector2 spawnPosition, Vector2 spawnVelocity, float warningDuration, float bulletLifetime)
    {
        this.player = player;
        this.spawnPosition = spawnPosition;
        this.spawnVelocity = spawnVelocity;
        this.warningDuration = warningDuration;
        this.bulletLifetime = bulletLifetime;
    }
}