using System;
using UnityEngine;
using UnityEngine.Audio;

public class VolumeManager : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;

    public SettingsConfigHolder settingsConfigHolder;
    public void ChangeOverallVolumeWithSlider()
    {
        mixer.SetFloat("Master", settingsConfigHolder.settingsConfig.overallVolume);
    }
    public void ChangeMusicWithSlider()
    {
        mixer.SetFloat("Music", settingsConfigHolder.settingsConfig.musicVolume);
    }
    public void ChangeEffectWithSlider()
    {
        mixer.SetFloat("Effects", settingsConfigHolder.settingsConfig.effectsVolume);
    }
}
