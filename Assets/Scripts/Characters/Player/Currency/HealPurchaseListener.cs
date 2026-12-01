using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(HealthComponent))]
public class HealPurchaseListener : MonoBehaviour
{
    public IntEventBus healPurchasedEventBus;
    public UnityEvent<float> OnHealPurchased;

    void Heal(int amount)
    {
        OnHealPurchased?.Invoke(amount);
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
