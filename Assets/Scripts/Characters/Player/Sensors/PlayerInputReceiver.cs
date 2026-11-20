using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReceiver : MonoBehaviour
{
    public void UpdatePlayerIntent(ref PlayerIntent intent)
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();

        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPosition.z = 0f;

        intent.mousePosition = mouseWorldPosition;
        intent.myPosition = transform.position;

        intent.leftMouseButtonHeld = Mouse.current.leftButton.isPressed;
        intent.rightMouseButtonHeld = Mouse.current.rightButton.isPressed;

        float scrollY = Mouse.current.scroll.y.ReadValue();
        intent.mouseScrollDirection = scrollY != 0 ? (int)Mathf.Sign(scrollY) : 0;
    }
}
