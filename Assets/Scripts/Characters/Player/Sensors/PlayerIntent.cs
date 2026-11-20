using UnityEngine;

public struct PlayerIntent
{
    public Vector2 myPosition;
    public Vector2 mousePosition;

    public bool leftMouseButtonHeld;
    public bool rightMouseButtonHeld;

    public int mouseScrollDirection;

    public PlayerIntent(Vector2 myPosition, Vector2 mousePosition, bool leftMouseButtonHeld, bool rightMouseButtonHeld, int mouseScrollDirection)
    {
        this.myPosition = myPosition;
        this.mousePosition = mousePosition;
        this.leftMouseButtonHeld = leftMouseButtonHeld;
        this.rightMouseButtonHeld = rightMouseButtonHeld;
        this.mouseScrollDirection = mouseScrollDirection;
    }
}