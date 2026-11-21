using System.Collections;
using UnityEngine;

public class PhaseSpawner : MonoBehaviour
{
    public BulletSpawner[] spawners;

    public GameObject Bullet, WarningImage;

    public int displayPhaseGizmo;

    void Start()
    {
        StartCoroutine(PhasesCoroutine());
    }

    IEnumerator PhasesCoroutine()
    {
        int phaseIndex = 0;

        while (true)
        {
            yield return spawners[phaseIndex].SpawnBullets(transform, Bullet, WarningImage, this);
            yield return new WaitForSeconds(1);

            phaseIndex = (phaseIndex + 1) % spawners.Length;
        }
    }

    void OnDrawGizmos()
    {
        spawners[displayPhaseGizmo % spawners.Length].DrawGizmos(transform);
    }
}
