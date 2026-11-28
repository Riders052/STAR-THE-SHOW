using System.Collections;
using UnityEngine;

public class FlashingWarning : Warning
{
    [Header("Flashing settings")]
    public float frequency;

    public override IEnumerator Warn(AttackContext context)
    {
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();

        transform.position = context.spawnPosition;

        float t = 0;

        while (t <= 1)
        {
            renderer.color = new Color(renderer.color.a, renderer.color.g, renderer.color.b, Mathf.Sin(t * frequency) / 2 + .5f);

            t += Time.deltaTime / context.warningDuration;

            yield return new WaitForEndOfFrame();
        }
    }
}
