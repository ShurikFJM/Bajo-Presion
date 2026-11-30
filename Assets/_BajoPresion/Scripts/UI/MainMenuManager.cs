using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private string _gameplaySceneName = "Gameplay";

    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private GameObject _settingsPanel;

    [SerializeField] private Button _playButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _exitButton;

    [SerializeField] private Selectable _settingsFirstSelected;
    [SerializeField] private Button _settingsBackButton;

    private void Awake()
    {
        _playButton.onClick.AddListener(PlayGame);
        _settingsButton.onClick.AddListener(OpenSettings);
        _exitButton.onClick.AddListener(ExitGame);
        _settingsBackButton.onClick.AddListener(CloseSettings);
    }

    private void Start()
    {
        _settingsPanel.SetActive(false);
        _mainMenuPanel.SetActive(true);
        SelectUI(_playButton);
    }

    private void PlayGame()
    {
        SceneManager.LoadScene(_gameplaySceneName);
    }

    private void OpenSettings()
    {
        _mainMenuPanel.SetActive(false);
        _settingsPanel.SetActive(true);
        SelectUI(_settingsFirstSelected);
    }

    private void CloseSettings()
    {
        _settingsPanel.SetActive(false);
        _mainMenuPanel.SetActive(true);
        SelectUI(_settingsButton);
    }

    private void ExitGame()
    {
        Application.Quit();
    }

    private void SelectUI(Selectable target)
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(target.gameObject);
    }
}