using UnityEngine;

[RequireComponent(typeof(CharacterPhysicsBody))]
public class PlayerMovementController : MonoBehaviour
{
    CharacterPhysicsBody body;

    public float moveSpeed;
    public float stoppingDistance;

    public PlayerIntent intent = new PlayerIntent();

    void Awake()
    {
        body = GetComponent<CharacterPhysicsBody>();
    }

    void FixedUpdate()
    {
        Control(intent);
    }

    public void Control(PlayerIntent intent)
    {
        Vector2 toMouse = intent.cursorPosition - intent.myPosition;
        
        Vector2 moveVel = toMouse.magnitude > stoppingDistance ? toMouse.normalized * moveSpeed : Vector2.zero;

        body.physics.SetMovement(moveVel);
    }
}
