using System;
using UnityEngine;

public class BrigthnessSetter : MonoBehaviour
{
    public SettingsConfigHolder settingsConfigHolder;

    public void ChangeBrightnessWithSlider(float value)
    {
        settingsConfigHolder.settingsConfig.brightnessValue = (float)Math.Round(value/-100f, 2);
    }
}
