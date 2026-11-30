using System.Collections;
using UnityEngine;

public class SoundsPlayer : MonoBehaviour
{
    private Coroutine coroutine;

    public void StartPlay(AudioSource audioSource)
    {
        audioSource.PlayOneShot(audioSource.clip);
    }

    public void Walk(AudioSource audioSource)
    {
        if(coroutine == null)
        {
            coroutine = StartCoroutine(WalkSound(audioSource));
        }
    }

    public void StopWalk(AudioSource audioSource)
    {
        if(coroutine != null)
        {
            StopCoroutine(coroutine);
        }
    }

    private IEnumerator WalkSound(AudioSource audioSource)
    {
        while(true) 
        {
            audioSource.PlayOneShot(audioSource.clip);
            yield return new WaitForSeconds(1f);
        }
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
