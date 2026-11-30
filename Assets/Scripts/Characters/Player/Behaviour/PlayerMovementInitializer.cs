using UnityEngine;

public class PlayerMovementInitializer : MonoBehaviour
{
    public PlayerMovementConfig playerMovementConfig;

    public float startMoveSpeed, startStopSpeed;

    void Awake()
    {
        playerMovementConfig.moveSpeed = startMoveSpeed;
        playerMovementConfig.stoppingSpeed = startStopSpeed;
    }
}
