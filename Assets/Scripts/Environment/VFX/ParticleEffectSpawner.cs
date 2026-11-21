using UnityEngine;

public class ParticleEffectSpawner : MonoBehaviour
{
    public GameObject explosionParticleEffectPrefab;

    public void CreateExplosionParticleEffect()
    {
        GameObject explosion = Instantiate(explosionParticleEffectPrefab);

        explosion.transform.position = transform.position;
        explosion.GetComponent<ParticleSystem>().Play();
    }
}
