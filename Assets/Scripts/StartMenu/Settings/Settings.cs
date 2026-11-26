using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField] private Button screen;

    [SerializeField] private Slider overallVolumeSlider, musicSlider, effectSlider, brightnessSlider;

    [SerializeField] private Button exit;

    [SerializeField] private TMP_Text screenMode;

    [SerializeField] private GameObject openCloseManager;
    [SerializeField] private Canvas mainScreen;

    [SerializeField] private Image brightness;
    [SerializeField] private AudioMixer mixer;

    private bool isFullScreen = false;
    private Color mainScreenColor;
    
    void Start()
    {
        screen.onClick.AddListener(ChangeScreen);

        exit.onClick.AddListener(Exit);

        if (ColorUtility.TryParseHtmlString("#ec4624", out Color сolor))
        {
            mainScreenColor = сolor;
        }

        this.gameObject.SetActive(false);
    }

    public void ChangeBrightnessWithSlider(float value)
    {
        Color color = brightness.color;

        float val = (float)Math.Round(value/-100, 2);
        color.a = val;
        brightness.color = color;
    }

    public void ChangeOverallVolumeWithSlider(float value)
    {
        AudioListener.volume = (float)Math.Round(value/100f, 2);
    }
    public void ChangeMusicWithSlider(float value)
    {
        mixer.SetFloat("Music", (float)Math.Round(value));
    }
    public void ChangeEffectWithSlider(float value)
    {
        mixer.SetFloat("Effects", (float)Math.Round(value));
    }

    private void ChangeScreen()
    {
        if(!isFullScreen)
        {
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
            isFullScreen = true;
            
            screenMode.text = "П-Э";
        }
        else
        {
            Screen.fullScreenMode = FullScreenMode.Windowed;
            isFullScreen = false;
            screenMode.text = "В окне";
        }
    }

    private void Exit()
    {
        StartCoroutine(openCloseManager.GetComponent<OpenCloseManager>().OpenCloseSettings(this.gameObject, mainScreen.gameObject, mainScreenColor));
    }

}
