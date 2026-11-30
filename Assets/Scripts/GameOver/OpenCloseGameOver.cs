using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class OpenCloseGameOver : MonoBehaviour
{
    [SerializeField] private Image dark;

    [SerializeField] private GameObject[] screenItems;

    [SerializeField] private CanvasGroup canvasGroup;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clip;
    public SoundsPlayer soundsPlayer;

    private OpenCloseManager openCloseManager;

    private float darkTime = 1f, itemTime = 1f;

    public void GameOver()
    {
        soundsPlayer.NewClip(audioSource, clip);

        Time.timeScale = 0f;
        StartCoroutine(OpenGameOver());
    }

    private IEnumerator OpenGameOver()
    {
        openCloseManager = GameObject.Find("OpenCloseManager").GetComponent<OpenCloseManager>();

        foreach(GameObject item in screenItems)
        {
            item.SetActive(false);
        }

        yield return StartCoroutine(Dark());
        yield return StartCoroutine(ShowGameOverItems());

        yield return new WaitUntil(() => Mouse.current.leftButton.wasPressedThisFrame);

        openCloseManager.StartCoroutine(openCloseManager.CloseGame(gameObject.scene.name));
    }

    private IEnumerator Dark()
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

    private IEnumerator ShowGameOverItems()
    {
        canvasGroup.gameObject.SetActive(true);

        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;

        float time = 0f;
        while(time < itemTime)
        {
            time += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Clamp01(time / itemTime);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
    }
}
