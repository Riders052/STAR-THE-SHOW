using UnityEngine;

public class PlayerSteps : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip[] steps;
    
    [Header("Pitch range")]
    public float basePitch;
    public float minPitch;
    public float maxPitch;

    [Header("Volume range")]
    public float baseVolume;
    public float minVolume;
    public float maxVolume;

    public void Step()
    {
        float pitch = Random.Range(minPitch, maxPitch);
        float volume = Random.Range(minVolume, maxVolume);

        audioSource.pitch = basePitch + pitch;
        audioSource.volume = baseVolume + volume;

        audioSource.PlayOneShot(steps[Random.Range(0, steps.Length - 1)]);
    }

}
