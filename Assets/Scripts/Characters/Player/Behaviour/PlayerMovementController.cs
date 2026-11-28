using UnityEngine;

[RequireComponent(typeof(CharacterPhysicsBody))]
[RequireComponent(typeof(PlayerInputReceiver))]
public class PlayerMovementController : MonoBehaviour
{
    CharacterPhysicsBody body;
    PlayerInputReceiver inputReceiver;

    public PlayerMovementConfig playerMovementConfig;

    public PlayerIntent intent = new PlayerIntent();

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

        Vector2 moveVel = toMouse.magnitude >= playerMovementConfig.stoppingDistance ? toMouse.normalized * playerMovementConfig.moveSpeed * playerMovementConfig.speedupCurve.Evaluate(Mathf.InverseLerp(playerMovementConfig.stoppingDistance, playerMovementConfig.maxSpeedDistance, toMouse.magnitude)) : Vector2.zero;

        if(moveVel != Vector2.zero)
        {
            body.physics.SetMovement(moveVel);
        }
        else
        {
            body.physics.locomotionVelocity.DecayVelocity(playerMovementConfig.stoppingSpeed * Time.fixedDeltaTime);
        }
    }
}
