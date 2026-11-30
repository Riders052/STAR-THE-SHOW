using System;
using UnityEngine;

[Serializable]
public struct LocationData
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

[CreateAssetMenu(fileName = "Location", menuName = "Game/Environment/Locations/New Location")]
public class Location : ScriptableObject
{
    public LocationData data;
}
