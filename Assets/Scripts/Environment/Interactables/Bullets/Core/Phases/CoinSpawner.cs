using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Coin spawn settings")]
    public GameObject Coin;
    public GameObject CoinParent;
    public int coinsAmount;
    public int coinsPerPhase;
    public int coinsStartPhase;
    public Vector2 coinSpawnArea;

    public void SpawnCoins(int currPhase)
    {
        if(currPhase < coinsStartPhase) return;

        for (int i = 0; i < coinsPerPhase; i++)
        {
            Instantiate(Coin, CoinParent.transform).transform.position = transform.position + new Vector3(Random.Range(-coinSpawnArea.x / 2, coinSpawnArea.x / 2), Random.Range(-coinSpawnArea.y / 2, coinSpawnArea.y / 2));
        }
    }

    void OnDrawGizmos()
    {
        GizmosUtilities.DrawRectangle(transform.position, coinSpawnArea, Color.darkGreen, .125f);
    }
}
