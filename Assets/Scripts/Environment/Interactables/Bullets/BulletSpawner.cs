using System.Collections;
using UnityEngine;

public class BulletSpawner : ScriptableObject
{
    public virtual IEnumerator SpawnBullets(Transform transform, GameObject Bullet, GameObject WarningImage, MonoBehaviour runner, Transform parent) { yield return null; }

    public AnimationCurve warningRotationCurve;
    public bool seekerBullets;

    public IEnumerator SpawnBulletWithWarning(Vector2 position, Vector2 velocity, float warnTime, GameObject Bullet, GameObject WarningImage, Transform parent)
    {
        GameObject warningObj = Instantiate(WarningImage, parent);
        SpriteRenderer renderer = warningObj.GetComponent<SpriteRenderer>();

        float targetRotation = 90 + Vector2.SignedAngle(Vector2.up, velocity);

        warningObj.transform.position = position;
        warningObj.transform.rotation = Quaternion.Euler(0, 0, 180 - targetRotation);

        float t = 0;

        while(t <= 1)
        {
            renderer.color = new Color(renderer.color.a, renderer.color.g, renderer.color.b, t);

            warningObj.transform.rotation = Quaternion.Euler(0, 0, Mathf.Lerp(180 - targetRotation, targetRotation, warningRotationCurve.Evaluate(t)));

            t += Time.deltaTime / warnTime;

            yield return new WaitForEndOfFrame();            
        }

        Destroy(warningObj);
        
        GameObject bullet = Instantiate(Bullet, parent);

        bullet.transform.position = position;
        bullet.GetComponent<CharacterPhysicsBody>().physics.SetMovement(velocity);
    }

    public virtual void DrawGizmos(Transform transform) {   }
}
