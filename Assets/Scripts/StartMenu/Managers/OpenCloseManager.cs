using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class OpenCloseManager : MonoBehaviour
{
    [SerializeField] private Image dark, backgroundImage;

    [SerializeField] Camera menuCamera;

    [SerializeField] GameObject menuEventSystem, scenesLoaderManager, menuGlobalLight;

    private float darkTime = 1f;

    public IEnumerator OpenCloseSettings(GameObject link1, GameObject link2, Color newColor)
    {
        yield return StartCoroutine(Dark());

        link1.SetActive(false);
        link2.SetActive(true);

        backgroundImage.color = newColor;

        StartCoroutine(StopDark());
    }

    public IEnumerator OpenGame(GameObject link)
    {
        yield return StartCoroutine(Dark());

        menuEventSystem.SetActive(false);
        menuGlobalLight.SetActive(false);

        Time.timeScale = 0f;

        yield return StartCoroutine(scenesLoaderManager.GetComponent<ScenesLoaderManager>().LoadScene("Lobby", true));

        menuCamera.gameObject.SetActive(false);
        
        yield return null; 

        Debug.Log(Camera.main);
        Debug.Log(Camera.main.GetComponent<AudioListener>());

        Camera.main.GetComponent<AudioListener>().enabled = true;

        link.SetActive(false);
        Time.timeScale = 1f;
        yield return StartCoroutine(StopDark());
        
    }

    public IEnumerator Dark()
    {
        float time = 0f;
        Color color = dark.color;

        while (time < darkTime)
        {
            time += Time.unscaledDeltaTime;
            color.a = Mathf.Lerp(0f, 1f, time / darkTime);
            dark.color = color;
            yield return null;
        }

        color.a = 1f;
        dark.color = color;
    }

    private IEnumerator StopDark()
    {
        Debug.Log(2);
        float time = 0f;
        Color color = dark.color;

        while (time < darkTime)
        {
            time += Time.unscaledDeltaTime;
            color.a = Mathf.Lerp(1f, 0f, time / darkTime);
            dark.color = color;
            yield return null;
        }

        color.a = 0f;
        dark.color = color;
    }
}
