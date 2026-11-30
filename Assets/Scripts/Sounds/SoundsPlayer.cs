using System.Collections;
using UnityEngine;

public class SoundsPlayer : MonoBehaviour
{
    public void StartPlay(AudioSource audioSource)
    {
        audioSource.PlayOneShot(audioSource.clip);
    }

    public void StopPlay(AudioSource audioSource)
    {
        audioSource.Stop();
    }

    public void NewClip(AudioSource audioSource, AudioClip clip)
    {
        audioSource.clip = clip;
        audioSource.Play();
    }
}
