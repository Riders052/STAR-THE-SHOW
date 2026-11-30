using System;
using UnityEngine;

[Serializable]
public struct LocationSwitchEvent
{
    public LocationSwitchingData locationSwitchingData;
    public LocationData locationData;
}

[CreateAssetMenu(fileName = "LocationSwitchEventBus", menuName = "Game/Environment/Locations/Location Switch Event Bus")]
public class LocationSwitchEventBus : EventBus<LocationSwitchEvent> {   }
