using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "Walls attack", menuName = "Game/Environment/Attacks/Walls attack")]
public class WallsBulletSpawner : BulletSpawner
{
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

    public Vector2 BulletPos(int idx, int amount, int side, int offset, Axis axis, Transform transform, Vector2 spawnArea)
    {
        return
            (Vector2)transform.position + 
            (axis ==
                Axis.Vertical ?
                    new Vector2((bulletRadius - spawnArea.x / 2) * (1 - 2 * (idx + offset / 2f) / (amount - 1)),
                                 side * bulletRadius - spawnArea.y / (side * 2))
                :
                    new Vector2(side * bulletRadius - spawnArea.x / (side * 2),
                                (bulletRadius - spawnArea.y / 2) * (1 - 2 * (idx + offset / 2f) / (amount - 1))))
        ; 
    }

    public override IEnumerator SpawnBullets(Transform transform, Vector2 spawnArea, PhaseSpawner runner, Transform parent, Transform player)
    {
        if (bulletsPerSide < 2) yield break;

        Coroutine[] coroutines = new Coroutine[bulletsPerSide];

        for (int i = 0; i < bulletsPerSide; i++)
        {
            Vector2 bulletPos = BulletPos(i, bulletsPerSide, -1, 0, axis, transform, spawnArea);

            coroutines[i] = runner.StartCoroutine(SpawnBulletWithWarning(bulletPos, (axis == Axis.Horizontal ? Vector2.left : Vector2.down) * bulletSpeed, warnTime, parent, player));
        }

        foreach (var routine in coroutines)
        {
            yield return routine;
        }

        yield return new WaitForSeconds(timeBetweenSides);

        coroutines = new Coroutine[bulletsPerSide - 1];

        for (int i = 0; i < bulletsPerSide - 1; i++)
        {
            Vector2 bulletPos = BulletPos(i, bulletsPerSide, 1, 1, axis, transform, spawnArea);

            coroutines[i] = runner.StartCoroutine(SpawnBulletWithWarning(bulletPos, (axis == Axis.Horizontal ? Vector2.right : Vector2.up) * bulletSpeed, warnTime, parent, player));
        }

        foreach (var routine in coroutines)
        {
            yield return routine;
        }
    }

    public override void DrawGizmos(Transform transform, PhaseSpawner runner)
    {
        GizmosUtilities.DrawRectangle(transform.position, runner.spawnArea, Color.red);

        if(bulletsPerSide < 2) return;

        for (int i = 0; i < bulletsPerSide; i++)
        {
            Vector2 bulletPos = BulletPos(i, bulletsPerSide, -1, 0, axis, transform, runner.spawnArea);

            GizmosUtilities.DrawCircle(bulletPos, bulletRadius, Color.red);
        }

        for (int i = 0; i < bulletsPerSide - 1; i++)
        {
            Vector2 bulletPos = BulletPos(i, bulletsPerSide, 1, 1, axis, transform, runner.spawnArea);

            GizmosUtilities.DrawCircle(bulletPos, bulletRadius, Color.darkRed);
        }
    }
}
