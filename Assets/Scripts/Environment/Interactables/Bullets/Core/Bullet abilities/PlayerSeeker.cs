using UnityEngine;

[RequireComponent(typeof(CharacterPhysicsBody))]
public class PlayerSeeker : MonoBehaviour
{
    CharacterPhysicsBody body;
    public Transform Player;
    public float chaseSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        body = GetComponent<CharacterPhysicsBody>();
        Player = GameObject.Find("Player").transform;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        body.physics.locomotionVelocity.AddForce((Player.position - transform.position).normalized * chaseSpeed, Time.fixedDeltaTime, forceMode: ForceMode2D.Force);
    }
}
