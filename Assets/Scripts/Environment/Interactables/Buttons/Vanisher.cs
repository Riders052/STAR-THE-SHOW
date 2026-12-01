using System.Collections;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(SpriteRenderer))]
public class Vanisher : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    public UnityEvent OnFullVanished;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Vanish(float seconds)
    {
        StartCoroutine(VanishCoroutine(seconds));
    }
    IEnumerator VanishCoroutine(float seconds)
    {
        float t = 1;
        while (t > 0)
        {
            Color myColor = spriteRenderer.color;

            myColor.a = t;

            spriteRenderer.color = myColor;

            t -= Time.deltaTime / seconds;
        
            yield return new WaitForEndOfFrame();
        }

        OnFullVanished?.Invoke();
    }
}
