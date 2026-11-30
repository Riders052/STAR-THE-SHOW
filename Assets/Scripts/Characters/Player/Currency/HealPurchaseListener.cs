using UnityEngine;

[RequireComponent(typeof(HealthComponent))]
public class HealPurchaseListener : MonoBehaviour
{
    HealthComponent healthComponent;
    public IntEventBus healPurchasedEventBus;

    void Awake()
    {
        healthComponent = GetComponent<HealthComponent>();
    }

    void Heal(int amount)
    {
        healthComponent.Heal(amount);
    }

    void OnEnable()
    {
        healPurchasedEventBus.Subscribe(Heal);
    }

    void OnDisable()
    {
        healPurchasedEventBus.Unsubscribe(Heal);
    }
}
