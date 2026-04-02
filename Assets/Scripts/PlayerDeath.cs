using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    private PlayerHealth playerHealth;

    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            Debug.LogError("PlayerHealth component not found on the player!");
        }
    }

    void Update()
    {
        if (playerHealth != null && playerHealth.currentHealth <= 0)
        {
            EndGame("Player health reached zero!");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EndGame("Player caught by enemy!");
        }
    }

    private void EndGame(string reason)
    {
        Debug.Log("Game Over: " + reason);
        // In a build, this will quit the application
        // In editor, it won't quit but the game stops
        Application.Quit();
        
        // For editor testing, you can uncomment the line below to pause the game
        // Time.timeScale = 0;
    }
}
