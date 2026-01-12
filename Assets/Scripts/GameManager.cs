using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject winPanel;
    public Text winText;
    public Button restartButton;

    [Header("Game Objects")]
    public BallController ballController;
    public PaddleController paddleController;
    public BrickSpawner brickSpawner;
    public LevelManager levelManager;

    public bool gameWon = false;
    public bool gamePaused = false;

    void Start()
    {
        // Hide win panel at start
        if (winPanel != null)
            winPanel.SetActive(false);

        // Set up restart button
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);

        // Set win text
        if (winText != null)
            winText.text = "¡Felicidades!\nHas destruido todos los bloques!\n\nPresiona ESPACIO o toca la pantalla para reiniciar";
    }

    void Update()
    {
        // Check for restart input when game is won
        if (gameWon && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0) || Input.touchCount > 0))
        {
            RestartGame();
        }

        // Check if all bricks are destroyed
        if (!gameWon && !gamePaused)
        {
            CheckWinCondition();
        }
    }

    void CheckWinCondition()
    {
        // Find all bricks in the scene
        GameObject[] bricks = GameObject.FindGameObjectsWithTag("brick");

        // If no bricks remain, player wins
        if (bricks.Length == 0)
        {
            Debug.Log("No bricks remaining - triggering win condition!");
            WinGame();
        }
    }

    void WinGame()
    {
        gameWon = true;
        gamePaused = true;

        // Pause the game
        Time.timeScale = 0f;

        Debug.Log($"WinGame called - winPanel: {(winPanel != null ? "Found" : "NULL")}, winText: {(winText != null ? "Found" : "NULL")}");

        // Check if there are more levels
        if (levelManager != null && levelManager.currentLevel < levelManager.levels.Length - 1)
        {
            // Update win text for level completion
            if (winText != null)
            {
                winText.text = $"¡Nivel Completado!\n{levelManager.GetCurrentLevelInfo()}\n\nPresiona ESPACIO para el siguiente nivel\nO toca la pantalla para reiniciar";
                Debug.Log("Updated win text for level completion");
            }
            else
            {
                Debug.LogWarning("winText is null - cannot update level completion message");
            }
        }
        else
        {
            // Update win text for game completion
            if (winText != null)
            {
                winText.text = "¡Felicidades!\n¡Has completado todos los niveles!\n\nPresiona ESPACIO o toca la pantalla para reiniciar";
                Debug.Log("Updated win text for game completion");
            }
            else
            {
                Debug.LogWarning("winText is null - cannot update game completion message");
            }
        }

        // Show win panel
        if (winPanel != null)
        {
            winPanel.SetActive(true);
            Debug.Log("Win panel activated");
        }
        else
        {
            Debug.LogWarning("winPanel is null - cannot show win panel");
        }

        Debug.Log("¡Juego ganado! Todos los bloques han sido destruidos.");
    }

    public void RestartGame()
    {
        // Reset time scale before reloading
        Time.timeScale = 1f;

        // Check if we should advance to next level or restart current
        if (levelManager != null && gameWon && levelManager.currentLevel < levelManager.levels.Length - 1)
        {
            // Advance to next level
            levelManager.NextLevel();
        }
        else
        {
            // Restart current level or respawn bricks
            if (levelManager != null)
            {
                levelManager.RestartCurrentLevel();
            }
            else if (brickSpawner != null)
            {
                brickSpawner.RespawnBricks();
            }
        }

        // Reset game state
        gameWon = false;
        gamePaused = false;

        // Hide win panel
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        // Reset ball position
        if (ballController != null)
        {
            ballController.ResetBall();
        }

        Debug.Log("Game restarted - new bricks spawned!");
    }

    public void PauseGame()
    {
        gamePaused = true;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        gamePaused = false;
        Time.timeScale = 1f;
    }
}