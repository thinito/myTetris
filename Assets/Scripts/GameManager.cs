using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum GameState
{
    MainMenu,
    Playing,
    Paused,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Estado do Jogo")]
    public GameState currentState = GameState.MainMenu;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        Keyboard currentKeyboard = Keyboard.current;
        // Controle de pause com ESC
        if (currentKeyboard.escapeKey.isPressed)
        {
            if (currentState == GameState.Playing)
                PauseGame();
            else if (currentState == GameState.Paused)
                ResumeGame();
        }
    }

    // Métodos para controle de estado
    public void StartGame()
    {
        currentState = GameState.Playing;
        // Carrega a cena do jogo
        SceneController.Instance.LoadGame();
    }

    public void PauseGame()
    {
        if (currentState == GameState.Playing)
        {
            currentState = GameState.Paused;
            Time.timeScale = 0f; // Pausa a física e updates

            // Opcional: Mostrar UI de pause
            // UIManager.Instance.ShowPauseMenu();
        }
    }

    public void ResumeGame()
    {
        if (currentState == GameState.Paused)
        {
            currentState = GameState.Playing;
            Time.timeScale = 1f; // Retorna ao normal

            // Opcional: Esconder UI de pause
            // UIManager.Instance.HidePauseMenu();
        }
    }

    public void GameOver()
    {
        currentState = GameState.GameOver;

        // Mostra tela de game over
        // UIManager.Instance.ShowGameOverMenu();
    }

    public void ReturnToMainMenu()
    {
        currentState = GameState.MainMenu;
        Time.timeScale = 1f; // Garante que o tempo está normal
        SceneController.Instance.LoadMainMenu();
    }

}