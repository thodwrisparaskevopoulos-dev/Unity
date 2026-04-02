using UnityEngine;
using UnityEngine.UIElements;

public class GameUIHandler : MonoBehaviour
{
    public PlayerHealth PlayerHealth;
    public UIDocument UIDoc;

    private Label m_HealthLabel;
    private VisualElement m_HealthBarBackground;
    private VisualElement m_HealthBarFill;

    private void Start()
    {
        m_HealthLabel = UIDoc.rootVisualElement.Q<Label>("HealthLabel");
        m_HealthBarBackground = UIDoc.rootVisualElement.Q<VisualElement>("HealthBarBackground");
        m_HealthBarFill = UIDoc.rootVisualElement.Q<VisualElement>("HealthBarFill");

        if (m_HealthLabel != null && m_HealthBarBackground != null)
        {
            m_HealthLabel.style.position = Position.Absolute;
            m_HealthLabel.style.left = m_HealthBarBackground.layout.x + 10;
            m_HealthLabel.style.top = m_HealthBarBackground.layout.y + 8;
            m_HealthLabel.style.width = Length.Percent(100f);
            m_HealthLabel.style.unityTextAlign = TextAnchor.MiddleLeft;
            m_HealthLabel.style.fontSize = 24;
            m_HealthLabel.style.color = Color.black;
        }

        UpdateUI();
    }

    private void Update()
    {
        if (PlayerHealth == null) return;

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (PlayerHealth == null)
            return;

        if (m_HealthLabel != null)
            m_HealthLabel.text = $"{(int)PlayerHealth.currentHealth}/{(int)PlayerHealth.maxHealth}";

        if (m_HealthBarFill != null)
        {
            float healthRatio = Mathf.Clamp01(PlayerHealth.currentHealth / PlayerHealth.maxHealth);
            m_HealthBarFill.style.width = Length.Percent(healthRatio * 100f);
        }
    }
}