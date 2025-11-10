using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public Button playButton;
    public Button settingsButton;
    public Button quitButton;
    public GameObject settingsPanel;
    public Button closeSettingsButton;

    private GameHUD gameHUD;

    void Start()
    {
        gameHUD = FindObjectOfType<GameHUD>();

        playButton.onClick.AddListener(PlayGame);
        settingsButton.onClick.AddListener(OpenSettings);
        quitButton.onClick.AddListener(QuitGame);
        closeSettingsButton.onClick.AddListener(CloseSettings);

        settingsPanel.SetActive(false);

        titleText.text = "ÏËÀÒÔÎÐÌÅÐ Ëîçèöêèé Â.Â";
    }

    void PlayGame()
    {
        if (gameHUD != null)
        {
            gameHUD.ContinueGame();
        }
    }

    void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}