using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class LocationSwitcher : MonoBehaviour
{
    public Location[] Locations;

    public LocationSwitchingConfig locationSwitchingConfig;

    public LocationSwitchEventBus locationSwitchEventBus;

    public UnityEvent<LocationSwitchEvent> OnLocationSwitchStarted;
    public UnityEvent<LocationSwitchEvent> OnLocationSwitchComplete;

    public void SwitchLocation(Location location)
    {
        LocationSwitchEvent switchEvent = new LocationSwitchEvent
        {
            locationData = location.data,
            locationSwitchingData = locationSwitchingConfig.data
        };

        OnLocationSwitchStarted?.Invoke(switchEvent);
        locationSwitchEventBus.Raise(switchEvent);

        StartCoroutine(CompleteSwitchInSeconds(locationSwitchingConfig.data.locationSwitchDuration, switchEvent));
    }

    public void SwitchToRandomLocation()
    {
        LocationSwitchEvent switchEvent = new LocationSwitchEvent
        {
            locationData = Locations[Random.Range(0, Locations.Length - 1)].data,
            locationSwitchingData = locationSwitchingConfig.data
        };

        locationSwitchEventBus.Raise(switchEvent);

        StartCoroutine(CompleteSwitchInSeconds(locationSwitchingConfig.data.locationSwitchDuration, switchEvent));
    }

    IEnumerator CompleteSwitchInSeconds(float seconds, LocationSwitchEvent locationSwitchEvent)
    {
        yield return new WaitForSeconds(seconds);

        OnLocationSwitchComplete?.Invoke(locationSwitchEvent);
    }
}
