using UnityEngine;
using UnityEngine.UI;

public class VolumeSliderUpdater : MonoBehaviour
{
    [SerializeField] Slider overallVolumeSlider, musicSlider, effectsSlider;

    public void UpdateOverralVolumeSliders(SettingsConfig settingsConfig) { overallVolumeSlider.value = settingsConfig.overallVolume; }
    public void UpdateMusicSliders(SettingsConfig settingsConfig) { musicSlider.value = settingsConfig.musicVolume; }
    public void UpdateEffectsSliders(SettingsConfig settingsConfig) { effectsSlider.value = settingsConfig.effectsVolume; }
}
