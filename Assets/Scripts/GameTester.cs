using UnityEngine;

public class GameTester : MonoBehaviour
{
    [Header("Test Controls")]
    public KeyCode testWinKey = KeyCode.W;
    public KeyCode testRestartKey = KeyCode.R;
    public KeyCode testNextLevelKey = KeyCode.N;

    void Update()
    {
        // Test win condition
        if (Input.GetKeyDown(testWinKey))
        {
            Debug.Log("=== TEST: Simulating win condition ===");
            GameManager gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null)
            {
                // Destroy all bricks to trigger win
                GameObject[] bricks = GameObject.FindGameObjectsWithTag("brick");
                foreach (GameObject brick in bricks)
                {
                    Destroy(brick);
                }
                Debug.Log($"Destroyed {bricks.Length} bricks for test");
            }
        }

        // Test restart
        if (Input.GetKeyDown(testRestartKey))
        {
            Debug.Log("=== TEST: Manual restart ===");
            GameManager gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null)
            {
                gameManager.RestartGame();
            }
        }

        // Test next level
        if (Input.GetKeyDown(testNextLevelKey))
        {
            Debug.Log("=== TEST: Next level ===");
            LevelManager levelManager = FindObjectOfType<LevelManager>();
            if (levelManager != null)
            {
                levelManager.NextLevel();
            }
        }

        // Show current game state
        if (Input.GetKeyDown(KeyCode.I))
        {
            ShowGameInfo();
        }
    }

    void ShowGameInfo()
    {
        Debug.Log("=== GAME INFO ===");

        // Check GameManager
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            Debug.Log($"GameManager: Found");
            Debug.Log($"- gameWon: {gameManager.gameWon}");
            Debug.Log($"- gamePaused: {gameManager.gamePaused}");
            Debug.Log($"- winPanel: {(gameManager.winPanel != null ? "Found" : "NULL")}");
            Debug.Log($"- winText: {(gameManager.winText != null ? "Found" : "NULL")}");
        }
        else
        {
            Debug.Log("GameManager: NOT FOUND");
        }

        // Check LevelManager
        LevelManager levelManager = FindObjectOfType<LevelManager>();
        if (levelManager != null)
        {
            Debug.Log($"LevelManager: Found");
            Debug.Log($"- Current Level: {levelManager.currentLevel}");
            Debug.Log($"- Total Levels: {levelManager.levels.Length}");
            Debug.Log($"- Current Level Info: {levelManager.GetCurrentLevelInfo()}");
        }
        else
        {
            Debug.Log("LevelManager: NOT FOUND");
        }

        // Check BrickSpawner
        BrickSpawner brickSpawner = FindObjectOfType<BrickSpawner>();
        if (brickSpawner != null)
        {
            Debug.Log($"BrickSpawner: Found");
            Debug.Log($"- Rows: {brickSpawner.rows}");
            Debug.Log($"- Columns: {brickSpawner.columns}");
            Debug.Log($"- Brick Prefab: {(brickSpawner.brickPrefab != null ? "Found" : "NULL")}");
        }
        else
        {
            Debug.Log("BrickSpawner: NOT FOUND");
        }

        // Check bricks in scene
        GameObject[] bricks = GameObject.FindGameObjectsWithTag("brick");
        Debug.Log($"Bricks in scene: {bricks.Length}");

        // Check WinUI
        WinUI winUI = FindObjectOfType<WinUI>();
        if (winUI != null)
        {
            Debug.Log($"WinUI: Found");
            Debug.Log($"- winPanel: {(winUI.winPanel != null ? "Found" : "NULL")}");
            Debug.Log($"- winText: {(winUI.winText != null ? "Found" : "NULL")}");
        }
        else
        {
            Debug.Log("WinUI: NOT FOUND");
        }

        Debug.Log("=== END GAME INFO ===");
    }
}