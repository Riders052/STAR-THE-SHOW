using UnityEngine;

[CreateAssetMenu(fileName = "Location", menuName = "Game/Environment/New Location")]
public class Location : ScriptableObject
{
    [Header("UI")]
    public Sprite exitButtonSprite;
    public Sprite[] healthbarSprites;

    [Header("Environment")]
    public Sprite stageSprite;
    
    [Header("Attacks")]
    public Sprite bulletStraightSprite;
    public Sprite bulletSeekerSprite;
    public Sprite hazardSprite;
}
