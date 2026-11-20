using UnityEngine;
using UnityEngine.Events;

public class StaticInteractable : MonoBehaviour
{
    [Header("Events on interaction")]
    public UnityEvent<CharacterPhysicsBody> OnInteractionPhysics;
    public UnityEvent<HealthComponent> OnInteractionHealth;
    public UnityEvent OnInteraction;
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Characters"))
        {
            CharacterPhysicsBody characterPhysicsBody;
            collision.gameObject.TryGetComponent(out characterPhysicsBody);
        
            HealthComponent healthComponent;
            collision.gameObject.TryGetComponent(out healthComponent);

            if(characterPhysicsBody != null) OnInteractionPhysics?.Invoke(characterPhysicsBody);
            if(healthComponent != null) OnInteractionHealth?.Invoke(healthComponent);

            OnInteraction?.Invoke();
        }
    }
}
