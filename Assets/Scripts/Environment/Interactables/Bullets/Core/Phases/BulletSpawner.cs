using System.Collections;
using UnityEngine;

public class BulletSpawner : ScriptableObject
{
    public GameObject Bullet, WarningImage;

    public virtual IEnumerator SpawnBullets(Transform transform, Vector2 spawnArea, PhaseSpawner runner, Transform parent, Transform player) { yield return null; }
    public IEnumerator SpawnBulletWithWarning(Vector2 position, Vector2 velocity, float warnTime, Transform parent, Transform player, float lifetime=10)
    {
        AttackContext context = new AttackContext(player, position, velocity, warnTime, lifetime);

        GameObject warningObj = Instantiate(WarningImage, parent);

        Warning warning = warningObj.GetComponent<Warning>();
        
        yield return warning.StartCoroutine(warning.Warn(context));

        Destroy(warningObj);
        
        GameObject bullet = Instantiate(Bullet, parent);

        bullet.transform.position = position;
        
        Bullet bulletAbility;

        bullet.TryGetComponent(out bulletAbility);

        if(bulletAbility != null) bulletAbility.Init(context);

        bullet.GetComponent<CharacterPhysicsBody>().physics.SetMovement(velocity);
        
        if(lifetime != 0) Destroy(bullet, lifetime);
    }

    public virtual void DrawGizmos(Transform transform, PhaseSpawner runner) {   }
}
