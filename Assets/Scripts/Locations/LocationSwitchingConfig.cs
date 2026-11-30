using System;
using UnityEngine;

[Serializable]
public struct LocationSwitchingData
{
    public float locationSwitchDuration;
    public float UIFadeOutDuration, UIFadeInDuration;
}

[CreateAssetMenu(fileName = "LocationSwitchingConfig", menuName = "Game/Environment/Locations/New Location Switching Config")]
public class LocationSwitchingConfig : ScriptableObject
{
    public LocationSwitchingData data;
}
