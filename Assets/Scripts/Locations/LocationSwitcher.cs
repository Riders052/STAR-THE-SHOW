using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class LocationSwitcher : MonoBehaviour
{
    public Location[] Locations;

    public LocationSwitchingConfig locationSwitchingConfig;

    public LocationSwitchEventBus locationSwitchEventBus;

    public UnityEvent OnLocationSwitchComplete;

    public void SwitchLocation(Location location)
    {
        locationSwitchEventBus.Raise(new LocationSwitchEvent
        {
            locationData = location.data,
            locationSwitchingData = locationSwitchingConfig.data
        });

        StartCoroutine(CompleteSwitchInSeconds(locationSwitchingConfig.data.locationSwitchDuration));
    }

    public void SwitchToRandomLocation()
    {
        locationSwitchEventBus.Raise(new LocationSwitchEvent
        {
            locationData = Locations[Random.Range(0, Locations.Length - 1)].data,
            locationSwitchingData = locationSwitchingConfig.data
        });

        StartCoroutine(CompleteSwitchInSeconds(locationSwitchingConfig.data.locationSwitchDuration));
    }

    IEnumerator CompleteSwitchInSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);

        OnLocationSwitchComplete?.Invoke();
    }
}
