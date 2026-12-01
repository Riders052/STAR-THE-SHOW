using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(CharacterPhysicsBody))]
[RequireComponent(typeof(PlayerInputReceiver))]
public class PlayerMovementController : MonoBehaviour
{
    CharacterPhysicsBody body;
    PlayerInputReceiver inputReceiver;

    public PlayerMovementConfig playerMovementConfig;
    public float stopBias;

    public PlayerIntent intent = new PlayerIntent();

    public float currentSpeed { get; private set; }

    void Awake()
    {
        body = GetComponent<CharacterPhysicsBody>();
        inputReceiver = GetComponent<PlayerInputReceiver>();
    }

    void Update()
    {
        inputReceiver.UpdatePlayerIntent(ref intent);
    }

    void FixedUpdate()
    {
        Control(intent);
    }

    public void Control(PlayerIntent intent)
    {
        Vector2 toMouse = intent.mousePosition - intent.myPosition;

        Vector2 moveVel = toMouse.magnitude >= playerMovementConfig.stoppingDistance ? toMouse.normalized * playerMovementConfig.moveSpeed * playerMovementConfig.speedupCurve.Evaluate(Mathf.Clamp01(Mathf.InverseLerp(playerMovementConfig.stoppingDistance, playerMovementConfig.maxSpeedDistance, toMouse.magnitude) - stopBias)) : Vector2.zero;

        if(moveVel != Vector2.zero)
        {
            body.physics.SetMovement(moveVel);
        }
        else
        {
            body.physics.locomotionVelocity.DecayVelocity(playerMovementConfig.stoppingSpeed * Time.fixedDeltaTime);
        }

        currentSpeed = moveVel.magnitude;
    }
}
