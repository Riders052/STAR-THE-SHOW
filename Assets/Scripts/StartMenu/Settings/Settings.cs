using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField] private Button upOverallVolume, downOverallVolume;
    [SerializeField] private Button upMusic, downMusic;
    [SerializeField] private Button upEffect, downEffect;

    [SerializeField] private Button upBrightness, downBrightness;

    [SerializeField] private Button screen;


    [SerializeField] private Slider overallVolumeSlider, musicSlider, effectSlider, brightnessSlider;

    [SerializeField] private Button exit;

    [SerializeField] private TMP_Text overallVolumeNumber, musicNumber, effectNumber, brightnessNumber;
    [SerializeField] private TMP_Text screenMode;

    [SerializeField] private GameObject openCloseManager;
    [SerializeField] private Canvas mainScreen;

    [SerializeField] private Image brightness;
    [SerializeField] private AudioMixer mixer;

    private float SpeedChange = 0.01f;

    private bool isFullScreen = false;
    private Coroutine timer = null;
    private Color mainScreenColor;
    
    void Start()
    {
        upOverallVolume.onClick.AddListener(() => ChangeOverallVolume(true));
        downOverallVolume.onClick.AddListener(() => ChangeOverallVolume(false));

        upMusic.onClick.AddListener(() => ChangeMusic(true));
        downMusic.onClick.AddListener(() => ChangeMusic(false));

        upEffect.onClick.AddListener(() => ChangeEffect(true));
        downEffect.onClick.AddListener(() => ChangeEffect(false));

        upBrightness.onClick.AddListener(() => ChangeBrightness(true));
        downBrightness.onClick.AddListener(() => ChangeBrightness(false));

        overallVolumeSlider.onValueChanged.AddListener(ChangeOverallVolumeWithSlider);
        musicSlider.onValueChanged.AddListener(ChangeMusicWithSlider);
        effectSlider.onValueChanged.AddListener(ChangeEffectWithSlider);

        brightnessSlider.onValueChanged.AddListener(ChangeBrightnessWithSlider);

        screen.onClick.AddListener(ChangeScreen);

        exit.onClick.AddListener(Exit);

        if (ColorUtility.TryParseHtmlString("#ec4624", out Color сolor))
        {
            mainScreenColor = сolor;
        }

        this.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void ChangeOverallVolume(bool isPlus)
    {
        if (isPlus && AudioListener.volume < 1.00f)
        {
            AudioListener.volume += SpeedChange;
            AudioListener.volume = (float)Math.Round(AudioListener.volume, 2);
            overallVolumeNumber.text = $"{AudioListener.volume * 100}%";
        }
        else if (!isPlus && AudioListener.volume >= 0.01f)
        {
            AudioListener.volume -= SpeedChange;
            AudioListener.volume = (float)Math.Round(AudioListener.volume, 2);
            overallVolumeNumber.text = $"{AudioListener.volume * 100}%";
        }
    }

    private void ChangeMusic(bool isPlus)
    {
        float val;
        mixer.GetFloat("Music", out val);

        if (isPlus && val < 20f)
        {
            mixer.GetFloat("Music", out val);
            Debug.Log(val);
            mixer.SetFloat("Music", (float)Math.Round(val += 1f));
            musicNumber.text = $"{(float)Math.Round(val + 80f)}%";
        }
        else if (!isPlus && val > -80f)
        {
            mixer.GetFloat("Music", out val);
            mixer.SetFloat("Music", (float)Math.Round(val -= 1f));
            musicNumber.text = $"{(float)Math.Round(val + 80f)}%";
        }
    }

    private void ChangeEffect(bool isPlus)
    {
        float val;
        mixer.GetFloat("Effects", out val);
        Debug.Log(val);

        if (isPlus && val < 20f)
        {
            mixer.SetFloat("Effects", (float)Math.Round(val += 1f));
            effectNumber.text = $"{(float)Math.Round(val + 80f)}%";
        }
        else if (!isPlus && val > -80f)
        {
            mixer.SetFloat("Effects", (float)Math.Round(val -= 1f));
            effectNumber.text = $"{(float)Math.Round(val + 80f)}%";
        }
    }

    private void ChangeBrightness(bool isPlus)
    {
        Color color = brightness.color;
        Debug.Log(color.a);
        if (!isPlus && color.a < 0.9f)
        {
            color.a = (float)Math.Round(color.a += 0.01f, 2);
            brightness.color = color;
            brightnessNumber.text = $"{(float)Math.Round(90 - ((float)Math.Round(brightness.color.a, 2) * 100))}";
        }
        else if (isPlus && color.a > 0.0f)
        {
            color.a = (float)Math.Round(color.a -= 0.01f, 2);
            brightness.color = color;
            brightnessNumber.text = $"{(float)Math.Round(90 - ((float)Math.Round(brightness.color.a, 2) * 100))}";
        }
    }

    private void ChangeBrightnessWithSlider(float value)
    {
        Color color = brightness.color;

        float val = (float)Math.Round(value/-100, 2);
        color.a = val;
        brightness.color = color;
    }

    private void ChangeOverallVolumeWithSlider(float value)
    {
        AudioListener.volume = (float)Math.Round(value/100f, 2);
    }
    private void ChangeMusicWithSlider(float value)
    {
        mixer.SetFloat("Music", (float)Math.Round(value/100f, 2));
    }
    private void ChangeEffectWithSlider(float value)
    {
        mixer.SetFloat("Effects", (float)Math.Round(value/100f, 2));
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
        StartCoroutine(openCloseManager.GetComponent<OpenCloseManager>().Dark(this.gameObject, mainScreen.gameObject, mainScreenColor));
    }

    public void StartChangeValue(int index, bool isPlus, float time)
    { 
        if (timer == null)
        {
            switch (index)
            {
                case 0:
                    ChangeOverallVolume(isPlus); break;
                case 1:
                    ChangeMusic(isPlus); break;
                case 2:
                    ChangeEffect(isPlus); break;
                case 3:
                    ChangeBrightness(isPlus); break;
            }

            timer = StartCoroutine(Timer(time, index, isPlus));
        }
    }

    public void StopChangeValue()
    {
        if(timer != null) 
        {
            StopCoroutine(timer);
            timer = null;
        }
    }

    private IEnumerator Timer(float time, int index, bool isPlus)
    {
        yield return new WaitForSeconds(time);
        timer = null;     
    }
}
