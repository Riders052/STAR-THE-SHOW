using System.Collections;
using UnityEngine;

public class PhaseSpawner : MonoBehaviour
{
    public BulletSpawner[] spawners;

    public GameObject SeekerBullet;
    public GameObject Bullet, WarningImage;
    public GameObject Hazard, HazardWarningImage;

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
            yield return spawners[phaseIndex].SpawnBullets(transform, spawners[phaseIndex] is HazardsSpawner ? Hazard : (spawners[phaseIndex].seekerBullets ? SeekerBullet : Bullet), spawners[phaseIndex] is HazardsSpawner ? HazardWarningImage : WarningImage, this);
            yield return new WaitForSeconds(1);

            phaseIndex = (phaseIndex + 1) % spawners.Length;
        }
    }

    void OnDrawGizmos()
    {
        spawners[displayPhaseGizmo % spawners.Length].DrawGizmos(transform);
    }
}
