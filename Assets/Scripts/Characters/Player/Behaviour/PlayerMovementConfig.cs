using UnityEngine;

[CreateAssetMenu(fileName = "PlayerMovementConfig", menuName = "Game/Characters/Player/Player Movement Config")]
public class PlayerMovementConfig : ScriptableObject
{
    public float moveSpeed;
    public float stoppingDistance;
    public float maxSpeedDistance;
    public float stoppingSpeed;
    public AnimationCurve speedupCurve;
}
