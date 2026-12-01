using System;
using UnityEngine;
[Serializable]
public struct LocationData
{
    [Header("Info")]
    public string name;

    [Header("UI")]
    public Sprite exitButtonSprite;
    public Sprite[] healthbarSprites;
    public Sprite locationRevealAnimation;

    [Header("Environment")]
    public Sprite stageSprite;

    [Header("Attacks")]
    public Sprite[] bulletStraightSprite;
    public Sprite[] bulletSeekerSprite;
    public Sprite[] hazardSprite;

    [Header("BG Music")]
    public AudioClip backgroundMusic;
}

[CreateAssetMenu(fileName = "Location", menuName = "Game/Environment/Locations/New Location")]
public class Location : ScriptableObject
{
    public LocationData data;
}
