using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "Random bullets attack", menuName = "Game/Environment/Attacks/Random bullets attack")]
public class RandomBulletSpawner : BulletSpawner
{
    public Vector2 spawnArea;

    public float bulletSpeed;
    public int bulletsAmount;
    public float warnTime;
    public AnimationCurve warnSpeedupCurve;

    public override IEnumerator SpawnBullets(Transform transform, GameObject Bullet, GameObject WarningImage, MonoBehaviour runner, Transform parent)
    {
        for (int i = 0; i < bulletsAmount; i++)
        {
            Vector2 position = transform.position + new Vector3(Random.Range(-spawnArea.x / 2, spawnArea.x / 2), Random.Range(-spawnArea.y / 2, spawnArea.y / 2));
            Vector2 velocity = Quaternion.Euler(0, 0, Random.Range(0, 360)) * Vector2.right * bulletSpeed;

            yield return SpawnBulletWithWarning(position, velocity, warnTime * warnSpeedupCurve.Evaluate(i / (float)bulletsAmount), Bullet, WarningImage, parent);
        }
    }

    public override void DrawGizmos(Transform transform)
    {
        GizmosUtilities.DrawRectangle(transform.position, spawnArea, Color.red);
    }
}
