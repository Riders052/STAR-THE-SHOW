using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "Walls attack", menuName = "Game/Environment/Attacks/Walls attack")]
public class WallsBulletSpawner : BulletSpawner
{
    public Vector2 spawnArea;

    public enum Axis
    {
        Horizontal,
        Vertical
    }

    public Axis axis;
    public int bulletsPerSide;
    public float bulletRadius;
    public float timeBetweenSides;
    public float bulletSpeed;
    public float warnTime;

    public override IEnumerator SpawnBullets(Transform transform, GameObject Bullet, GameObject WarningImage, MonoBehaviour runner, Transform parent)
    {
        if (bulletsPerSide < 2) yield break;

        Coroutine[] coroutines = new Coroutine[bulletsPerSide];

        for (int i = 0; i < bulletsPerSide; i++)
        {
            Vector2 bulletPos = axis == Axis.Horizontal ? new Vector2(
                transform.position.x - (spawnArea.x / 2),
                transform.position.y - (spawnArea.y / 2) + spawnArea.y / (bulletsPerSide - 1) * i
            ) :
            new Vector2(
                transform.position.x - (spawnArea.x / 2) + spawnArea.x / (bulletsPerSide - 1) * i,
                transform.position.y - (spawnArea.y / 2)
            );

            coroutines[i] = runner.StartCoroutine(SpawnBulletWithWarning(bulletPos, (axis == Axis.Horizontal ? Vector2.right : Vector2.up) * bulletSpeed, warnTime, Bullet, WarningImage, parent));
        }

        foreach (var routine in coroutines)
        {
            yield return routine;
        }

        yield return new WaitForSeconds(warnTime);

        coroutines = new Coroutine[bulletsPerSide - 1];

        for (int i = 0; i < bulletsPerSide - 1; i++)
        {
            Vector2 bulletPos = axis == Axis.Horizontal ? new Vector2(
                transform.position.x + (spawnArea.x / 2),
                transform.position.y - (spawnArea.y / 2) + spawnArea.y / (bulletsPerSide - 1) * i + (spawnArea.y / (2 * bulletsPerSide))
            ) :
            new Vector2(
                transform.position.x - (spawnArea.x / 2) + spawnArea.x / (bulletsPerSide - 1) * i + (spawnArea.x / (2 * bulletsPerSide)),
                transform.position.y + (spawnArea.y / 2)
            );

            coroutines[i] = runner.StartCoroutine(SpawnBulletWithWarning(bulletPos, (axis == Axis.Horizontal ? Vector2.left : Vector2.down) * bulletSpeed, warnTime, Bullet, WarningImage, parent));
        }

        foreach (var routine in coroutines)
        {
            yield return routine;
        }
    }

    public override void DrawGizmos(Transform transform)
    {
        GizmosUtilities.DrawRectangle(transform.position, spawnArea, Color.red);

        if(bulletsPerSide < 2) return;

        for (int i = 0; i < bulletsPerSide; i++)
        {
            Vector2 bulletPos = axis == Axis.Horizontal ? new Vector2(
                transform.position.x - (spawnArea.x / 2),
                transform.position.y - (spawnArea.y / 2) + spawnArea.y / (bulletsPerSide - 1) * i
            ) :
            new Vector2(
                transform.position.x - (spawnArea.x / 2) + spawnArea.x / (bulletsPerSide - 1) * i,
                transform.position.y - (spawnArea.y / 2)
            );

            GizmosUtilities.DrawCircle(bulletPos, bulletRadius, Color.red);
        }

        for (int i = 0; i < bulletsPerSide - 1; i++)
        {
            Vector2 bulletPos = axis == Axis.Horizontal ? new Vector2(
                transform.position.x + (spawnArea.x / 2),
                transform.position.y - (spawnArea.y / 2) + spawnArea.y / (bulletsPerSide - 1) * i + (spawnArea.y / (2 * bulletsPerSide))
            ) :
            new Vector2(
                transform.position.x - (spawnArea.x / 2) + spawnArea.x / (bulletsPerSide - 1) * i + (spawnArea.x / (2 * bulletsPerSide)),
                transform.position.y + (spawnArea.y / 2)
            );

            GizmosUtilities.DrawCircle(bulletPos, bulletRadius, Color.red);
        }
    }
}
