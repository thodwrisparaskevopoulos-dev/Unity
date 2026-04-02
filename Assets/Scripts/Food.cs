using UnityEngine;

public class Food : MonoBehaviour
{
    public float healAmount = 20f;  // Πόση ζωή δίνει το φαγητό
    private bool hasBeenConsumed = false;  // Prevent multiple collisions

    private void OnTriggerEnter(Collider other)
    {
        if (hasBeenConsumed) return;  // Already consumed, ignore further collisions
        
        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            hasBeenConsumed = true;
            playerHealth.Heal(healAmount);
            Destroy(gameObject); // Καταστρέφουμε το φαγητό μετά τη χρήση
        }
    }
}