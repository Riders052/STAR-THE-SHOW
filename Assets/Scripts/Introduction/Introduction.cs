using System;
using System.Collections;
using UnityEngine;

public class Introduction : MonoBehaviour
{
    [SerializeField] OpenCloseManager openCloseManager;
    [SerializeField] CanvasGroup canvasGroup;

    private float introTime = 1f;
    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        StartCoroutine(Intro());
    }

    private IEnumerator Intro()
    {
        yield return StartCoroutine(IntroOpen());

        yield return new WaitForSeconds(5f);

        yield return StartCoroutine(IntroClose());

        yield return StartCoroutine(openCloseManager.StopDark());

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private IEnumerator IntroOpen()
    {
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;

        float time = 0f;
        while(time < introTime)
        {
            time += Time.unscaledDeltaTime;
            var t = Mathf.Clamp01(time / introTime);
            canvasGroup.alpha = Mathf.SmoothStep(0f, 1f, t);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
    }

    private IEnumerator IntroClose()
    {
        canvasGroup.gameObject.SetActive(true);

        canvasGroup.alpha = 1;
        canvasGroup.interactable = false;

        float time = 0f;
        while(time < introTime)
        {
            time += Time.unscaledDeltaTime;
            var t = Mathf.Clamp01(time / introTime);
            canvasGroup.alpha = Mathf.SmoothStep(1f, 0f, t);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = true;
    }
}
