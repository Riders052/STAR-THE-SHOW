using UnityEngine;
using UnityEngine.Events;


public class MovementSpeedupListener : MonoBehaviour
{
    public PlayerMovementConfig playerMovementConfig;

    public FloatEventBus speedupEventBus;
    public UnityEvent<float> OnMovementSpeedupPurchased;

    public void SpeedupMovementBy(float amount)
    {
        playerMovementConfig.moveSpeed *= amount;
        playerMovementConfig.stoppingSpeed *= amount;
    }

    void Speedup(float amount)
    {
        OnMovementSpeedupPurchased?.Invoke(amount);
    }

    void OnEnable()
    {
        speedupEventBus.Subscribe(Speedup);
    }

    void OnDisable()
    {
        speedupEventBus.Unsubscribe(Speedup);
    }
}
