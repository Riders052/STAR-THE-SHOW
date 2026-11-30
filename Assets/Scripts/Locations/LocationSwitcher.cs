using UnityEngine;

public class LocationSwitcher : MonoBehaviour
{
    public Location location;
    public LocationSwitchingConfig locationSwitchingConfig;

    public LocationSwitchEventBus locationSwitchEventBus;

    public void SwitchLocation()
    {
        locationSwitchEventBus.Raise(new LocationSwitchEvent
        {
            locationData = location.data,
            locationSwitchingData = locationSwitchingConfig.data
        });
    }
}
