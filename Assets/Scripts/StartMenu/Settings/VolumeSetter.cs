using System;
using UnityEngine;

public class VolumeSetter : MonoBehaviour
{
    public SettingsConfigHolder settingsConfigHolder;
    public void ChangeOverallVolumeWithSlider(float value)
    {
       settingsConfigHolder.settingsConfig.overallVolume = (float)Math.Round(value);
    }
    public void ChangeMusicWithSlider(float value)
    {
        settingsConfigHolder.settingsConfig.musicVolume = (float)Math.Round(value);
    }
    public void ChangeEffectWithSlider(float value)
    {
        settingsConfigHolder.settingsConfig.effectsVolume = (float)Math.Round(value);
    }
}
