using System.Collections;
using UnityEngine;

public class DirectedWarning : Warning
{
    public AnimationCurve warningRotationCurve;
    [Range(0f, 1f)] public float pointAtPlayer;

    public override IEnumerator Warn(AttackContext context)
    {
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();

        float targetRotation = 90 + Vector2.SignedAngle(Vector2.up, context.spawnVelocity);

        transform.position = context.spawnPosition;
        transform.rotation = Quaternion.Euler(0, 0, 180 - targetRotation);

        float t = 0;

        while (t <= 1)
        {
            renderer.color = new Color(renderer.color.r, renderer.color.g, renderer.color.b, t);

            float rotationToPlayer = 90 + Vector2.SignedAngle(Vector2.up, context.player.position - transform.position);

            float finalRotation = Mathf.Lerp(targetRotation, rotationToPlayer, pointAtPlayer);

            transform.rotation = Quaternion.Euler(0, 0, Mathf.Lerp(180 - targetRotation, finalRotation, warningRotationCurve.Evaluate(t)));

            t += Time.deltaTime / context.warningDuration;

            yield return new WaitForEndOfFrame();
        }
    }
}
