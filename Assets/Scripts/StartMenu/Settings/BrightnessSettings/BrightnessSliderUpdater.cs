using UnityEngine;
using UnityEngine.UI;

public class BrightnessSliderUpdater : MonoBehaviour
{
    [SerializeField] private Slider brightnessSldier;
    public SettingsConfigHolder settingsConfigHolder;

    public void UpdateBrightnessSlider() { brightnessSldier.value = settingsConfigHolder.settingsConfig.brightnessValue; }
    
}
