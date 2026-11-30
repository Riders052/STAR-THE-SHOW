using UnityEngine;


public class MovementSpeedupListener : MonoBehaviour
{
    public PlayerMovementConfig playerMovementConfig;

    public FloatEventBus speedupEventBus;

    void Speedup(float amount)
    {
        playerMovementConfig.moveSpeed *= amount;
        playerMovementConfig.stoppingSpeed *= amount;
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
