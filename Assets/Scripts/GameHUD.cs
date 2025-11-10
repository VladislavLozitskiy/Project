using UnityEngine;
using TMPro;

public class GameHUD : MonoBehaviour
{
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI coinsText;

    public GameObject mainMenuPanel;

    private int health = 3;
    private int coins = 0;
    private int maxCoins = 3;
    private bool isPaused = false;

    void Start()
    {

        if (healthText == null) healthText = GameObject.Find("HealthText")?.GetComponent<TextMeshProUGUI>();
        if (coinsText == null) coinsText = GameObject.Find("CoinsText")?.GetComponent<TextMeshProUGUI>();
        if (mainMenuPanel == null) mainMenuPanel = GameObject.Find("MainMenuPanel");
  
        UpdateHealth();
        UpdateCoins();

        SetHUDVisible(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }
    }

    void SetHUDVisible(bool visible)
    {
        if (healthText != null) healthText.gameObject.SetActive(visible);
        if (coinsText != null) coinsText.gameObject.SetActive(visible);

    }

    void UpdateHealth()
    {
        if (healthText != null)
        {
            string hearts = "";
            for (int i = 0; i < health; i++)
            {
                hearts += "♥ ";
            }
            healthText.text = hearts.Trim();
        }
    }

    void UpdateCoins()
    {
        if (coinsText != null)
        {
            coinsText.text = $"Монеты: {coins} / {maxCoins}";
        }
    }

    void ToggleMenu()
    {
        isPaused = !isPaused;

        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(isPaused);

            SetHUDVisible(!isPaused);
        }
    }

    public void LoseHealth()
    {
        if (health > 0)
        {
            health--;
            UpdateHealth();

            if (health <= 0)
            {
                EndGame();
            }
        }
    }

    public void AddCoin()
    {
        coins++;
        UpdateCoins();

        if (coins >= maxCoins)
        {
            EndGame();
        }
    }

    void EndGame()
    {
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
            SetHUDVisible(false);
        }
    }

    public void ContinueGame()
    {
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
            SetHUDVisible(true);
        }
    }
}