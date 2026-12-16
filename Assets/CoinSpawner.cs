
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public float spawnInterval = 2f;
    public float minY = -1f;
    public float maxY = 2f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnCoin), 1f, spawnInterval);
    }

    void SpawnCoin()
    {
        float randomY = Random.Range(minY, maxY);

        Instantiate(
            coinPrefab,
            new Vector3(12f, randomY, 0f),
            Quaternion.identity
        );
    }
}
