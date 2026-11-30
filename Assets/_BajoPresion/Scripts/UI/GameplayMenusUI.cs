using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameplayMenusUI : MonoBehaviour
{
    [SerializeField] private string _mainMenuSceneName = "MainMenu";
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private GameObject _victoryPanel;
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _pauseMenuButton;
    [SerializeField] private Selectable _settingsFirstSelected;
    [SerializeField] private Button _settingsBackButton;
    [SerializeField] private Button _victoryRestartButton;
    [SerializeField] private Button _victoryMenuButton;
    [SerializeField] private Button _gameOverRestartButton;
    [SerializeField] private Button _gameOverMenuButton;

    private void Awake()
    {
        _resumeButton.onClick.AddListener(ResumeGame);
        _settingsButton.onClick.AddListener(OpenSettings);
        _pauseMenuButton.onClick.AddListener(GoToMainMenu);
        _settingsBackButton.onClick.AddListener(CloseSettings);

        _victoryRestartButton.onClick.AddListener(RestartMatch);
        _victoryMenuButton.onClick.AddListener(GoToMainMenu);

        _gameOverRestartButton.onClick.AddListener(RestartMatch);
        _gameOverMenuButton.onClick.AddListener(GoToMainMenu);
    }

    private void Start()
    {
        GameStateManager.Instance.OnGameStateChanged += HandleGameStateChanged;
        HideAllPanels();
    }

    private void OnDestroy()
    {
        GameStateManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
    }

    private void HandleGameStateChanged(GameState newState)
    {
        HideAllPanels();

        if (newState == GameState.Paused)
        {
            _pausePanel.SetActive(true);
            SelectUI(_resumeButton);
        }
        else if (newState == GameState.Victory)
        {
            _victoryPanel.SetActive(true);
            SelectUI(_victoryRestartButton);
        }
        else if (newState == GameState.GameOver)
        {
            _gameOverPanel.SetActive(true);
            SelectUI(_gameOverRestartButton);
        }
    }

    private void OpenSettings()
    {
        _pausePanel.SetActive(false);
        _settingsPanel.SetActive(true);
        SelectUI(_settingsFirstSelected);
    }

    private void CloseSettings()
    {
        _settingsPanel.SetActive(false);
        _pausePanel.SetActive(true);
        SelectUI(_settingsButton);
    }

    private void HideAllPanels()
    {
        _pausePanel.SetActive(false);
        _settingsPanel.SetActive(false);
        _victoryPanel.SetActive(false);
        _gameOverPanel.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
    }

    private void SelectUI(Selectable target)
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(target.gameObject);
    }

    private void ResumeGame() => GameStateManager.Instance.SetState(GameState.Playing);
    private void RestartMatch() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    private void GoToMainMenu() => SceneManager.LoadScene(_mainMenuSceneName);
}