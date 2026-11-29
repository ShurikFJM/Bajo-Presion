using UnityEngine;

public class GameStateManager
{ 

    private static GameStateManager _instance;
    public bool IsPlaying => CurrentGameState == GameState.Playing;
    public bool IsPaused => CurrentGameState == GameState.Paused;

    public static GameStateManager Instance
    {

        get
        {

            if (_instance == null)
            {
                _instance = new GameStateManager();
            }
            return _instance;

        }

    }

    public GameState CurrentGameState { get; private set; }

    public delegate void GameStateChangedHandler(GameState newState);
    public event GameStateChangedHandler OnGameStateChanged;

    private GameStateManager()
    {

    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticData()
    {

        _instance = null;
    }

    public void SetState(GameState newGameState)
    {

        if (newGameState == CurrentGameState)
        {
            return;
        }

        CurrentGameState = newGameState;
        OnGameStateChanged?.Invoke(newGameState);

    }

    public void TogglePause()
    {

        if (CurrentGameState == GameState.Playing)
        {
            SetState(GameState.Paused);
        }
        else if (CurrentGameState == GameState.Paused)
        {
            SetState(GameState.Playing);
        }

    }

}
