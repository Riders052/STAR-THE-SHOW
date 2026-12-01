using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Vanisher : MonoBehaviour
{
    SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void VanishInSeconds(float seconds)
    {
        StartCoroutine(Vanish(seconds));
    }

    IEnumerator Vanish(float seconds)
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

        Destroy(gameObject);
    }
}
