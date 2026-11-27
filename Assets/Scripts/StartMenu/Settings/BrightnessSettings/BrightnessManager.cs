using System;
using UnityEngine;
using UnityEngine.UI;

public class BrightnessManager : MonoBehaviour
{
    [SerializeField] private Image brightness;

    public SettingsConfigHolder settingsConfigHolder;


    public void ChangeBrightnessWithSlider()
    {
        Color color = brightness.color;

        color.a = settingsConfigHolder.settingsConfig.brightnessValue;
        brightness.color = color;
    }
}
