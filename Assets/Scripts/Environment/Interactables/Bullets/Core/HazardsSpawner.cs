using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "Hazards attack", menuName = "Game/Environment/Attacks/Hazards attack")]
public class HazardsSpawner : BulletSpawner
{
    public int spawnAmount;
    public float warnTime;
    public float lingerTime;
    public float spawnDelay;

    public override IEnumerator SpawnBullets(Transform transform, Vector2 spawnArea, PhaseSpawner runner, Transform parent)
    {
        Coroutine[] coroutines = new Coroutine[spawnAmount];

        for (int i = 0; i < spawnAmount; i++)
        {
            Vector2 position = transform.position + new Vector3(Random.Range(-spawnArea.x / 2, spawnArea.x / 2), Random.Range(-spawnArea.y / 2, spawnArea.y / 2));

            coroutines[i] = runner.StartCoroutine(SpawnHazardWithWarning(position, parent));
        
            yield return new WaitForSeconds(spawnDelay);
        }

        foreach (var coroutine in coroutines)
        {
            yield return coroutine;
        }
    }

    public IEnumerator SpawnHazardWithWarning(Vector2 position, Transform parent)
    {
        GameObject warningObj = Instantiate(WarningImage, parent);
        SpriteRenderer renderer = warningObj.GetComponent<SpriteRenderer>();

        warningObj.transform.position = position;

        float t = 0;

        while (t <= 1)
        {
            renderer.color = new Color(renderer.color.a, renderer.color.g, renderer.color.b, Mathf.Sin(t * 10) / 2 + .5f);

            t += Time.deltaTime / warnTime;

            yield return new WaitForEndOfFrame();
        }

        Destroy(warningObj);

        GameObject hazard = Instantiate(Bullet, parent);

        hazard.transform.position = position;
        hazard.GetComponent<DestroySelfInSeconds>().seconds = lingerTime;
    }

    public override void DrawGizmos(Transform transform, PhaseSpawner runner)
    {
        GizmosUtilities.DrawRectangle(transform.position, runner.spawnArea, Color.red);
    }
}
