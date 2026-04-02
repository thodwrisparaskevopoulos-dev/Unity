using UnityEngine;
using TMPro;

public class InventoryManager : MonoBehaviour
{
    public TextMeshProUGUI coinText;

    void Update()
    {
        if (GameManager.instance != null)
        {
            coinText.text = "Coins: " + GameManager.instance.coins;
        }
    }
}