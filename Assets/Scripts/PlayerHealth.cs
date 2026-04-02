using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;           // Μέγιστη ζωή
    public float currentHealth;              // Τρέχουσα ζωή
    public float healthDecreaseRate = 2f;    // Μείωση ζωής ανά δευτερόλεπτο (slower decay)

    void Start()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        // Μείωση ζωής με το χρόνο
        if (currentHealth > 0)
        {
            currentHealth -= healthDecreaseRate * Time.deltaTime;
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        }

        // Check for death
        if (currentHealth <= 0 && !isDead)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    }

    // DAMAGE FUNCTION
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private bool isDead = false;

    void Die()
    {
        isDead = true;
        currentHealth = 0;
        Debug.Log("Player died");
        GameManager.instance.Respawn();
    }
}