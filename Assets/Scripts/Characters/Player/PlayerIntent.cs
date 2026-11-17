using System.Numerics;

public struct PlayerIntent
{
    public Vector2 myPosition;
    public Vector2 cursorPosition;

    public bool leftMouseButtonHeld;
    public bool rightMouseButtonHeld;

    public int mouseScrollDirection;

    public PlayerIntent(Vector2 myPosition, Vector2 cursorPosition, bool leftMouseButtonHeld, bool rightMouseButtonHeld, int mouseScrollDirection)
    {
        this.myPosition = myPosition;
        this.cursorPosition = cursorPosition;
        this.leftMouseButtonHeld = leftMouseButtonHeld;
        this.rightMouseButtonHeld = rightMouseButtonHeld;
        this.mouseScrollDirection = mouseScrollDirection;
    }
}