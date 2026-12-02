using UnityEngine;

public class FireBall : MonoBehaviour
{
    public float speed = 15f;
    public float damage = 20f;
    public float lifetime = 5f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
       Health enemyHealth = other.GetComponent<Health>();          

            if (enemyHealth != null)
            {
            if (enemyHealth.CompareTag("Player"))
                return;

                Debug.Log("Fireball hit " +  enemyHealth.gameObject.name);
                
                enemyHealth.TakeDamage(damage);

                Destroy(gameObject);
            }
        }
    }
