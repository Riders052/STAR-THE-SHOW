using System.Collections;
using UnityEngine;

public class BulletSpawner : ScriptableObject
{
    public GameObject Bullet;
    public GameObject WarningImage;
    public virtual IEnumerator SpawnBullets() { yield return null; }

    public AnimationCurve warningRotationCurve;

    public IEnumerator SpawnBulletWithWarning(Vector2 position, Vector2 velocity, float warnTime)
    {
        GameObject warningObj = Instantiate(WarningImage);
        SpriteRenderer renderer = warningObj.GetComponent<SpriteRenderer>();

        float targetRotation = Vector2.SignedAngle(Vector2.up, velocity);

        warningObj.transform.position = position;
        warningObj.transform.rotation = Quaternion.Euler(0, 0, 180 - targetRotation);

        float t = 0;

        while(t <= warnTime)
        {
            renderer.color = new Color(renderer.color.a, renderer.color.g, renderer.color.b, t / warnTime);

            warningObj.transform.rotation = Quaternion.Slerp(warningObj.transform.rotation, Quaternion.Euler(0, 0, targetRotation), warningRotationCurve.Evaluate(t / warnTime));

            t += Time.deltaTime;

            yield return new WaitForEndOfFrame();            
        }

        Destroy(warningObj);
        
        GameObject bullet = Instantiate(Bullet);

        bullet.transform.position = position;
        bullet.GetComponent<CharacterPhysicsBody>().physics.SetMovement(velocity);
    }
}
