using UnityEngine;

public class GameSetup : MonoBehaviour
{
    void Start()
    {
        // Check if LevelManager already exists
        LevelManager existingLevelManager = FindObjectOfType<LevelManager>();
        if (existingLevelManager == null)
        {
            // Create LevelManager
            GameObject levelManagerGO = new GameObject("LevelManager");
            LevelManager levelManager = levelManagerGO.AddComponent<LevelManager>();

            // Create preset levels
            levelManager.CreatePresetLevels();
        }

        // Check if BrickSpawner already exists
        BrickSpawner existingBrickSpawner = FindObjectOfType<BrickSpawner>();
        if (existingBrickSpawner == null)
        {
            // Create BrickSpawner
            GameObject brickSpawnerGO = new GameObject("BrickSpawner");
            BrickSpawner brickSpawner = brickSpawnerGO.AddComponent<BrickSpawner>();

            // Try to assign the brick prefab
            GameObject brickPrefab = Resources.Load<GameObject>("Prefabs/Brick");
            if (brickPrefab == null)
            {
                // Try to find it in the scene
                brickPrefab = GameObject.FindGameObjectWithTag("brick");
            }
            brickSpawner.brickPrefab = brickPrefab;
        }

        // Check if GameManager already exists
        GameManager existingGameManager = FindObjectOfType<GameManager>();
        if (existingGameManager == null)
        {
            // Create GameManager
            GameObject gameManagerGO = new GameObject("GameManager");
            GameManager gameManager = gameManagerGO.AddComponent<GameManager>();

            // Find ball and paddle controllers
            BallController ballController = FindObjectOfType<BallController>();
            PaddleController paddleController = FindObjectOfType<PaddleController>();
            BrickSpawner brickSpawner = FindObjectOfType<BrickSpawner>();
            LevelManager levelManager = FindObjectOfType<LevelManager>();

            // Assign references
            gameManager.ballController = ballController;
            gameManager.paddleController = paddleController;
            gameManager.brickSpawner = brickSpawner;
            gameManager.levelManager = levelManager;
        }

        // Check if WinUI already exists
        WinUI existingWinUI = FindObjectOfType<WinUI>();
        if (existingWinUI == null)
        {
            // Create WinUI
            GameObject winUIGO = new GameObject("WinUI");
            WinUI winUI = winUIGO.AddComponent<WinUI>();
        }

        // Check if LevelUI already exists
        LevelUI existingLevelUI = FindObjectOfType<LevelUI>();
        if (existingLevelUI == null)
        {
            // Create LevelUI
            GameObject levelUIGO = new GameObject("LevelUI");
            LevelUI levelUI = levelUIGO.AddComponent<LevelUI>();
        }

        // Check if GameTester already exists
        GameTester existingGameTester = FindObjectOfType<GameTester>();
        if (existingGameTester == null)
        {
            // Create GameTester for debugging
            GameObject gameTesterGO = new GameObject("GameTester");
            GameTester gameTester = gameTesterGO.AddComponent<GameTester>();
        }

        // The WinUI will connect itself with GameManager when ready
        Debug.Log("GameSetup completed - all systems initialized");

        // Destroy this setup script after setup is complete
        Destroy(this);
    }
}