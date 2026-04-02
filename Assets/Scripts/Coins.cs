using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.instance == null)
            {
                Debug.LogError("GameManager instance is null");
                return;
            }
            GameManager.instance.AddCoins(value);
            Debug.Log("Coin collected, value: " + value);
            Destroy(gameObject);
        }
    }
}