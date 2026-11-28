using System.Collections;
using UnityEngine;

public class PhaseSpawner : MonoBehaviour
{
    public BulletSpawner[] spawners;

    public Transform parent;
    public Transform player;

    public int displayPhaseGizmo;
    public int phasesPast;
    public Vector2 spawnArea;

    [Header("Coin spawn settings")]
    public GameObject Coin;
    public int coinsAmount;
    public int coinsPerPhase;
    public Vector2 coinSpawnArea;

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
                for (int i = 0; i < coinsPerPhase; i++)
                {
                    Instantiate(Coin).transform.position = transform.position + new Vector3(Random.Range(-coinSpawnArea.x / 2, coinSpawnArea.x / 2), Random.Range(-coinSpawnArea.y / 2, coinSpawnArea.y / 2));
                }
            }

            yield return spawners[phaseIndex].SpawnBullets(transform, spawnArea, this, parent, player);
            yield return new WaitForSeconds(1);

            phaseIndex = (phaseIndex + 1) % spawners.Length;
            phasesPast++;
        }
    }

    void OnDrawGizmos()
    {
        GizmosUtilities.DrawRectangle(transform.position, coinSpawnArea, Color.darkGreen, .125f);

        spawners[displayPhaseGizmo % spawners.Length].DrawGizmos(transform, this);
    }
}
