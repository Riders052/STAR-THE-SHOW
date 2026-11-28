using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[DefaultExecutionOrder(100)]
public class CharacterPhysicsBody : MonoBehaviour
{
    Rigidbody2D rb;
    public CharacterPhysics physics { get; private set; }
    public EventBus<KnockbackEvent> KnockbackEventBus;

    public Vector2 startingLocomotionVelocity;
    public Vector2 startingKnockbackVelocity;

    public float knockbackDecaySpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        physics = new CharacterPhysics(rb, startingLocomotionVelocity, startingKnockbackVelocity);
    }

    void OnEnable()
    {
        KnockbackEventBus.Subscribe((_) => { if((_.affectedLayers.value & (1 << gameObject.layer)) != 0 && physics != null) physics.TakeKnockback(_); });
    }

    void OnDestroy()
    {
        KnockbackEventBus.Unsubscribe((_) => { if ((_.affectedLayers.value & (1 << gameObject.layer)) != 0 && physics != null) physics.TakeKnockback(_); });
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        physics.knockbackVelocity.DecayVelocity(knockbackDecaySpeed * Time.fixedDeltaTime);
    
        physics.ApplyVelocity();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.contactCount == 0) return;

        Vector2 collNormal = Vector2.zero;

        foreach(var contact in collision.contacts)
        {
            collNormal += contact.normal;
        }

        collNormal /= collision.contactCount;

        physics.CollideAgainstSurface(collNormal);
    }

    void OnDrawGizmosSelected()
    {
        GizmosUtilities.DrawArrow(transform.position, transform.position + (Vector3)startingLocomotionVelocity, .25f, 45, Color.green);
        GizmosUtilities.DrawArrow(transform.position, transform.position + (Vector3)startingKnockbackVelocity, .25f, 45, Color.red);
    }
}
