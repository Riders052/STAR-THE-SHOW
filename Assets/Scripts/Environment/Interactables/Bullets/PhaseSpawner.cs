using System.Collections;
using UnityEngine;

public class PhaseSpawner : MonoBehaviour
{
    public BulletSpawner[] spawners;

    public GameObject SeekerBullet;
    public GameObject Bullet, WarningImage;
    public GameObject Hazard, HazardWarningImage;
    public GameObject Coin;
    public GameObject parent;

    public int displayPhaseGizmo;
    public int phasesPast;
    public int coinsAmount;

    void Start()
    {
        StartCoroutine(PhasesCoroutine());
    }

    public IEnumerator PhasesCoroutine()
    {
        int phaseIndex = 0;


        while (true)
        {
            if(phasesPast >= 5)
            {
                for (int i = 0; i < 3; i++)
                {
                    Instantiate(Coin).transform.position = new Vector2(Random.Range(-2, 2), Random.Range(-2, 2));
                }
            }

            yield return spawners[phaseIndex].SpawnBullets(transform, spawners[phaseIndex] is HazardsSpawner ? Hazard : (spawners[phaseIndex].seekerBullets ? SeekerBullet : Bullet), spawners[phaseIndex] is HazardsSpawner ? HazardWarningImage : WarningImage, this, parent.transform);
            yield return new WaitForSeconds(1);

            phaseIndex = (phaseIndex + 1) % spawners.Length;
            phasesPast++;
        }
    }

    void OnDrawGizmos()
    {
        spawners[displayPhaseGizmo % spawners.Length].DrawGizmos(transform);
    }
}
