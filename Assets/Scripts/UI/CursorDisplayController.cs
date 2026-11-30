using UnityEngine;
using UnityEngine.InputSystem;

public class CursorDisplayController : MonoBehaviour
{
    public RectTransform cursorIcon;

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    void Update()
    {
        cursorIcon.position = Mouse.current.position.ReadValue();
    }
}
