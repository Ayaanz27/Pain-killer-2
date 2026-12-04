using UnityEngine;
using UnityEngine.UI;


public class PlatformHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Health Bar")]
    public Slider healthBar;

    private void Start()
    {
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        // Update health bar
        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }

        // Destroy platform component when health reaches zero
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}
