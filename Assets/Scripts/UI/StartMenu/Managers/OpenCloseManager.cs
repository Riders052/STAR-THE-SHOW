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
    [SerializeField] GameObject startMenu;

    [SerializeField] Introduction intro;

    private float darkTime = 1f;

    public IEnumerator OpenCloseSettings(GameObject link1, GameObject link2, Color newColor)
    {
        yield return StartCoroutine(Dark());

        link1.SetActive(false);
        link2.SetActive(true);

        backgroundImage.color = newColor;

        StartCoroutine(StopDark());
    }

    public IEnumerator OpenGame()
    {
        yield return StartCoroutine(Dark());

        yield return StartCoroutine(intro.Intro());

        menuEventSystem.SetActive(false);
        menuGlobalLight.SetActive(false);

        Time.timeScale = 0f;

        yield return StartCoroutine(scenesLoaderManager.GetComponent<ScenesLoaderManager>().LoadScene("Lobby", true));

        menuCamera.gameObject.SetActive(false);
        
        yield return null; 

        startMenu.SetActive(false);

        Time.timeScale = 1f;
        yield return StartCoroutine(StopDark());
        
    }

    public IEnumerator CloseGame(string sceneName)
    {
        Time.timeScale = 1f;

        yield return StartCoroutine(Dark());

        menuCamera.gameObject.SetActive(true);

        yield return StartCoroutine(scenesLoaderManager.GetComponent<ScenesLoaderManager>().UploadScene(sceneName));

        Debug.Log(Cursor.visible);

        menuEventSystem.SetActive(true);
        menuGlobalLight.SetActive(true);

        startMenu.SetActive(true);
        
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Debug.Log(Cursor.visible);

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

    public IEnumerator StopDark()
    {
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
