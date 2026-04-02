using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventoryPanel;
    public TextMeshProUGUI coinText;

    void Start()
    {
        // Initially hide the text if panel is inactive
        if (coinText != null)
        {
            coinText.gameObject.SetActive(inventoryPanel.activeSelf);
        }
        UpdateCoinDisplay();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            inventoryPanel.SetActive(!inventoryPanel.activeSelf);
            if (coinText != null)
            {
                coinText.gameObject.SetActive(inventoryPanel.activeSelf);
            }
            if (inventoryPanel.activeSelf)
            {
                UpdateCoinDisplay();
            }
        }

        // Update coin display in real-time when panel is open
        if (inventoryPanel.activeSelf)
        {
            UpdateCoinDisplay();
        }
    }

    void UpdateCoinDisplay()
    {
        if (coinText != null && GameManager.instance != null)
        {
            coinText.text = "Coins: " + GameManager.instance.coins;
        }
    }
}