using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BackgroundMusicPlayer : MonoBehaviour
{
    AudioSource audioSource;

    public LocationSwitchEventBus locationSwitchEventBus;
    public float baseVolume;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        locationSwitchEventBus.Subscribe(SwapTracks);
    }

    private void OnDisable() {
        locationSwitchEventBus.Unsubscribe(SwapTracks);
    }

    public void SwapTracks(LocationSwitchEvent locationSwitchEvent)
    {
        StartCoroutine(SwapTracksCoroutine(locationSwitchEvent));
    }

    IEnumerator SwapTracksCoroutine(LocationSwitchEvent locationSwitchEvent)
    {
        float t = 1;

        while (t > 0)
        {
            audioSource.volume = baseVolume * t;

            t -= Time.deltaTime / locationSwitchEvent.locationSwitchingData.locationSwitchDuration;

            yield return new WaitForEndOfFrame();
        }

        audioSource.Stop();
        audioSource.clip = locationSwitchEvent.locationData.backgroundMusic;
        audioSource.Play();

        audioSource.volume = baseVolume;
    }
}
