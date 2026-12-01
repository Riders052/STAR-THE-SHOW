using UnityEngine;

public class LocationSwitcher : MonoBehaviour
{
    public Location[] Locations;

    public LocationSwitchingConfig locationSwitchingConfig;

    public LocationSwitchEventBus locationSwitchEventBus;

    public void SwitchLocation(Location location)
    {
        locationSwitchEventBus.Raise(new LocationSwitchEvent
        {
            locationData = location.data,
            locationSwitchingData = locationSwitchingConfig.data
        });
    }

    public void SwitchToRandomLocation()
    {
        locationSwitchEventBus.Raise(new LocationSwitchEvent
        {
            locationData = Locations[Random.Range(0, Locations.Length - 1)].data,
            locationSwitchingData = locationSwitchingConfig.data
        });
    }
}
