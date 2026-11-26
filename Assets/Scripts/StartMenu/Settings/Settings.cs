using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField] private GameObject openCloseManager;
    [SerializeField] private Canvas mainScreen;

    [SerializeField] private Image brightness;
    [SerializeField] private AudioMixer mixer;
    private Color mainScreenColor;
    
    void Start()
    {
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

    public void Exit()
    {
        StartCoroutine(openCloseManager.GetComponent<OpenCloseManager>().OpenCloseSettings(this.gameObject, mainScreen.gameObject, mainScreenColor));
    }

}
