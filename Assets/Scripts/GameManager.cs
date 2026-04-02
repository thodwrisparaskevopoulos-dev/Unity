using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int coins = 0;
    public int coinsNeeded = 2;
    public string nextLevelName = "hUNTER3D 1";
    public bool endGameOnComplete = false;

    private UIDocument uiDoc;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        uiDoc = FindObjectOfType<UIDocument>();

        if (scene.name == "hUNTER3D")
        {
            coinsNeeded = 2;
            nextLevelName = "hUNTER3D 1";
            endGameOnComplete = false;
        }
        else if (scene.name == "hUNTER3D 1")
        {
            coinsNeeded = 6;
            nextLevelName = "hUNTER3D 2";
            endGameOnComplete = false;
        }
        else if (scene.name == "hUNTER3D 2")
        {
            endGameOnComplete = true;
        }

        if (uiDoc != null)
        {
            var loading = uiDoc.rootVisualElement.Q<VisualElement>("LoadingScreen");
            var congrats = uiDoc.rootVisualElement.Q<VisualElement>("Congratulations");

            if (scene.name == "hUNTER3D")
            {
                if (loading != null)
                {
                    loading.style.display = DisplayStyle.Flex;
                    Time.timeScale = 0;
                }
            }
            else
            {
                if (loading != null) loading.style.display = DisplayStyle.None;
                Time.timeScale = 1;
            }

            if (scene.name == "hUNTER3D 2")
            {
                if (congrats != null) congrats.style.display = DisplayStyle.Flex;
            }
            else
            {
                if (congrats != null) congrats.style.display = DisplayStyle.None;
            }
        }
    }

    private void Update()
    {
        if (uiDoc != null && Time.timeScale == 0 && Input.GetKeyDown(KeyCode.Return))
        {
            var loading = uiDoc.rootVisualElement.Q<VisualElement>("LoadingScreen");
            if (loading != null) loading.style.display = DisplayStyle.None;
            Time.timeScale = 1;
        }
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        Debug.Log("Coins added: " + amount + ", total coins: " + coins);

        if (coins >= coinsNeeded)
        {
            LoadNextLevel();
        }
    }

    public void Respawn()
    {
        coins = 0;
        SceneManager.LoadScene("hUNTER3D");
    }

    void LoadNextLevel()
    {
        if (endGameOnComplete)
        {
            Application.Quit();
        }
        else
        {
            SceneManager.LoadScene(nextLevelName);
        }
    }
}
