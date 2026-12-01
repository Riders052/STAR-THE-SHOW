using UnityEngine;
using System.Collections;
using UnityEngine.Events;

[RequireComponent(typeof(SpriteRenderer))]
public class Appearer : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    public UnityEvent OnFullAppearance;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void AppearInSeconds(float seconds)
    {
        StartCoroutine(Appear(seconds));
    }

    IEnumerator Appear(float seconds)
    {
        gameObject.SetActive(true);

        float t = 0;

        Color myColor;
        while (t < 1)
        {
            myColor = spriteRenderer.color;

            myColor.a = t;

            spriteRenderer.color = myColor;

            t += Time.deltaTime / seconds;

            yield return new WaitForEndOfFrame();
        }

        myColor = spriteRenderer.color;
        myColor.a = 1;
        spriteRenderer.color = myColor;

        OnFullAppearance?.Invoke();
    }
}
