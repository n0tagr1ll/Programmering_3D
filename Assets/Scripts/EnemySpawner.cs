using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public int maxEnemies = 10;
    public float spawnInterval = 3f;

    public float spawnRadius = 10f;

    private int enemiesSpawned = 0;

    void Start()
    {
        InvokeRepeating(
            nameof(SpawnEnemy),
            1f,
            spawnInterval
        );
    }
    
    void SpawnEnemy()
    {
        if (enemiesSpawned >= maxEnemies)
        {
            CancelInvoke(nameof(SpawnEnemy));
            return;
        }

        Vector3 randomPosition = transform.position + new Vector3(
            Random.Range(-spawnRadius, spawnRadius),
            0f,
            Random.Range(-spawnRadius, spawnRadius)
        );

        NavMeshHit hit;

        if (NavMesh.SamplePosition(randomPosition, out hit, 5f, NavMesh.AllAreas))
        {
            Instantiate(
                enemyPrefab,
                hit.position,
                Quaternion.identity
            );
        }

        enemiesSpawned++;
    }
}

