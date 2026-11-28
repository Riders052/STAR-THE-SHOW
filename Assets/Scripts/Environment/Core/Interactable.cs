using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class Interactable : MonoBehaviour
{
    Collider2D coll;

    [Header("Events on interaction")]
    public UnityEvent<CharacterPhysicsBody> OnInteractionPhysics;
    public UnityEvent<HealthComponent> OnInteractionHealth;
    public UnityEvent OnInteraction;

    void Awake()
    {
        coll = GetComponent<Collider2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(!coll.isTrigger) Interact(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (coll.isTrigger) Interact(collider.gameObject);
    }

    public void Interact(GameObject with)
    {
        CharacterPhysicsBody characterPhysicsBody;
        with.TryGetComponent(out characterPhysicsBody);

        HealthComponent healthComponent;
        with.TryGetComponent(out healthComponent);

        if (characterPhysicsBody != null)
        {
            OnInteractionPhysics?.Invoke(characterPhysicsBody);
        }

        if (healthComponent != null)
        {
            OnInteractionHealth?.Invoke(healthComponent);
        }

        OnInteraction?.Invoke();
    }

    public void DestroySelf() => Destroy(gameObject);
}
