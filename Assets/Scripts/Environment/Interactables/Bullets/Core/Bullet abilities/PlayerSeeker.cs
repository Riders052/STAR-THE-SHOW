using UnityEngine;

[RequireComponent(typeof(CharacterPhysicsBody))]
public class PlayerSeeker : Bullet
{
    CharacterPhysicsBody body;
    public Transform Player;
    public float chaseSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        body = GetComponent<CharacterPhysicsBody>();
    }

    public override void Init(AttackContext context)
    {
        Player = context.player;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        body.physics.locomotionVelocity.AddForce((Player.position - transform.position).normalized * chaseSpeed, Time.fixedDeltaTime, forceMode: ForceMode2D.Force);
    }
}
