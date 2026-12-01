using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthUI : MonoBehaviour
{
    public Health enemyHealth;
    public Slider healthSlider;
    
    private void Start()
    {
        enemyHealth.OnHealthChanged += UpdateHealthBar;
        
        healthSlider.maxValue = 1;
        healthSlider.value = enemyHealth.currentHealth / enemyHealth.maxHealth;
    }

    private void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        healthSlider.value = currentHealth / maxHealth;
    }

    
    private void OnDestroy()
    {
        if (enemyHealth != null)
        {
            enemyHealth.OnHealthChanged -= UpdateHealthBar;
        }
    }
}
