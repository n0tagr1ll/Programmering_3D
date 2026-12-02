using UnityEngine;

public class AutoShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform shootpoint;
    public float shootInterval = 2f;

    public float detectionRange = 15f;

    private float shootTimer = 0f;

    private void Update()
    {
        shootTimer += Time.deltaTime;
        
        if (shootTimer >= shootInterval)
        {
            GameObject target = FindNearestEnemy();

            if (target != null)
            {
                Shoot(target);
                shootTimer = 0f;
            }
        }
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        GameObject nearestEnemy = null;
        float nearestDistance = detectionRange;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(
                transform.position,
                enemy.transform.position
                );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    void Shoot (GameObject target)
    {
        Vector3 direction = (target.transform.position - shootpoint.position).normalized;

        Instantiate(
            bulletPrefab,
            shootpoint.position,
            Quaternion.LookRotation(direction)
        );
    }
}
