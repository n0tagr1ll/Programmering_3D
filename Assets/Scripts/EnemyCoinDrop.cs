using UnityEngine;

public class EnemyCoinDrop : MonoBehaviour
{
    public GameObject coinPrefab;

    public int minCoins = 1;
    public int MaxCoins = 5;

    private Health enemyHealth;

    private void Awake()
    {
        enemyHealth = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (enemyHealth != null)
        {
            enemyHealth.OnDeath += DropCoins;
        }
    }

    private void DropCoins()
    {
        int amount = Random.Range(minCoins, MaxCoins + 1);

        for(int i = 0; i < amount; i++)
        {
            Vector3 randomOffset = new Vector3(
                Random.Range(-0.5f, 0.5f),
                0.5f,
                Random.Range(-0.5f, 0.5f)
                );

            Instantiate(
                coinPrefab,
                transform.position + randomOffset,
                Quaternion.identity
                );
        }
    }
}
