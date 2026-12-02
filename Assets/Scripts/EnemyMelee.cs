using System.Runtime.CompilerServices;
using UnityEngine;

public class EnemyMelee : MonoBehaviour
{
    public Health playerHealth;
    
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;
    public int damage = 10;

    private float attackTimer;

    private void Start()
    {
        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
            {
                playerHealth = player.GetComponent<Health>();
            }
        }
    }




        private void Update()
    {
        if (playerHealth == null)
            return;

        if (playerHealth.currentHealth <= 0)
            return;

        attackTimer += Time.deltaTime;

        float distance = Vector3.Distance(
            transform.position,
            playerHealth.transform.position
            );

        if (distance <= attackRange)
        {
            if (attackTimer >= attackCooldown)
            {
                Attack();
                attackTimer = 0;
            }
        }

        Debug.Log("New ENEMY IS ATTACKING");
    }

    private void Attack()
    {
        if (playerHealth == null)
        {
            Debug.LogError("player health is null");
            return;
        }

        Debug.Log("player object: " + playerHealth.gameObject.name);
        Debug.Log("health before damage: " + playerHealth.currentHealth);

        playerHealth.TakeDamage(damage);
        Debug.Log("Enemy attack player for " + damage + " damage");
    }
}
