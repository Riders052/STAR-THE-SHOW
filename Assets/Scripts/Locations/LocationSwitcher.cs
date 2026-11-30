using UnityEngine;

public class LocationSwitcher : MonoBehaviour
{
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
}
