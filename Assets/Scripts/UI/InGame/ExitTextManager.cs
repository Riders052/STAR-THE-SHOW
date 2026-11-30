using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class ExitTextManager : MonoBehaviour
{
    [SerializeField] TMP_Text text;
    [SerializeField] float coroutineTime = 3f;
    [SerializeField] float textFadeTime = 0.75f;
    OpenCloseManager openCloseManager;

    private Coroutine coroutine = null;
    
    public UnityEvent OnExitGame;

    public void StartShowText()
    {
        coroutine = StartCoroutine(ExitGame());
    }

    private IEnumerator ExitGame()
    {
        float time = 0f;
        Color color = text.color;

        while (time < coroutineTime)
        {
            time += Time.unscaledDeltaTime;
            color.a = Mathf.Lerp(0f, 1f, time / textFadeTime);
            text.color = color;
            yield return new WaitForEndOfFrame();
        }

        color.a = 1f;
        text.color = color;

        OnExitGame?.Invoke();
    }

    public void StopShowText()
    {
        if(coroutine != null) {
            StopCoroutine(coroutine);

            Color color = text.color;

            color.a = 0f;
            text.color = color;
        }
    }

    public void CloseGame()
    {
        if(GameObject.Find("OpenCloseManager"))
        {
            openCloseManager = GameObject.Find("OpenCloseManager").GetComponent<OpenCloseManager>();
            openCloseManager.StartCoroutine(openCloseManager.CloseGame(gameObject.scene.name));
        }
    }
}
