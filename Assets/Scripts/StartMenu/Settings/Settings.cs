using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField] private SettingsConfig defaultSettings;

    [SerializeField] private GameObject openCloseManager;
    [SerializeField] private Canvas mainScreen;

    [SerializeField] private Image brightness;

    public SettingsConfigHolder settingsConfigHolder;

    public UnityEvent<SettingsConfig> OnSettingsUpdated;
    
    private Color mainScreenColor;
    
    void Start()
    {
        if (ColorUtility.TryParseHtmlString("#ec4624", out Color сolor))
        {
            mainScreenColor = сolor;
        }

        settingsConfigHolder.settingsConfig = defaultSettings;
        OnSettingsUpdated?.Invoke(settingsConfigHolder.settingsConfig);

        this.gameObject.SetActive(false);
    }

    public void ChangeBrightnessWithSlider(float value)
    {
        Color color = brightness.color;

        float val = (float)Math.Round(value/-100, 2);
        color.a = val;
        brightness.color = color;
    }

    public void Exit()
    {
        StartCoroutine(openCloseManager.GetComponent<OpenCloseManager>().OpenCloseSettings(this.gameObject, mainScreen.gameObject, mainScreenColor));
    }

}
