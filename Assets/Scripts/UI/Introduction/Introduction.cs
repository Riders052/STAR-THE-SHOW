using System.Collections;
using UnityEngine;

public class Introduction : MonoBehaviour
{
    [SerializeField] private OpenCloseManager openCloseManager;
    [SerializeField] private CanvasGroup canvasGroup;

    private float introTime = 2f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        StartCoroutine(Intro());
    }

    private IEnumerator Intro() 
    {
        canvasGroup.interactable = false;

        yield return StartCoroutine(OpenIntro());
        yield return new WaitForSeconds(5f);
        yield return StartCoroutine(CloseIntro());
        yield return StartCoroutine(openCloseManager.StopDark());

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        canvasGroup.interactable = true;
    }

    private IEnumerator OpenIntro()
    {
        canvasGroup.gameObject.SetActive(true);

        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;

        float time = 0f;
        while(time < introTime)
        {
            time += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(time / introTime);
            canvasGroup.alpha = Mathf.SmoothStep(0f, 1f, t);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
    }

    private IEnumerator CloseIntro()
    {
        canvasGroup.gameObject.SetActive(true);

        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;

        float time = 1f;
        while(time < introTime)
        {
            time += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(time / introTime);
            canvasGroup.alpha = Mathf.SmoothStep(1f, 0f, t);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = true;
    }
}
