using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    public Health playerHealth;
    public Slider healthSlider;

    private void Start()
    {
        playerHealth.OnHealthChanged += UpdateHealthBar;

        healthSlider.maxValue = 1;
        healthSlider.value = playerHealth.currentHealth / playerHealth.maxHealth;

    }

    private void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        healthSlider.value = currentHealth / maxHealth;
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHealthBar;
        }
    }
}
