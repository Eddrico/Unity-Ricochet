using UnityEngine;

[System.Serializable]
public class LevelData
{
    public string levelName;
    public int rows;
    public int columns;
    public float brickWidth = 3f;
    public float brickHeight = 1f;
    public float spacingX = 0.2f;
    public float spacingY = 0.2f;
    public bool randomPattern = false;
    public float randomChance = 0.7f;
    public Color[] customColors;
}

public class LevelManager : MonoBehaviour
{
    [Header("Level Configuration")]
    public LevelData[] levels;
    public int currentLevel = 0;

    [Header("References")]
    public BrickSpawner brickSpawner;

    void Start()
    {
        // Find brick spawner if not assigned
        if (brickSpawner == null)
        {
            brickSpawner = FindObjectOfType<BrickSpawner>();
        }

        // Load first level
        if (levels.Length > 0)
        {
            LoadLevel(currentLevel);
        }
    }

    public void LoadLevel(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= levels.Length)
        {
            Debug.LogWarning($"Level {levelIndex} does not exist!");
            return;
        }

        currentLevel = levelIndex;
        LevelData level = levels[levelIndex];

        if (brickSpawner != null)
        {
            // Apply level configuration
            brickSpawner.rows = level.rows;
            brickSpawner.columns = level.columns;
            brickSpawner.brickWidth = level.brickWidth;
            brickSpawner.brickHeight = level.brickHeight;
            brickSpawner.spacingX = level.spacingX;
            brickSpawner.spacingY = level.spacingY;

            // Apply custom colors if provided
            if (level.customColors != null && level.customColors.Length > 0)
            {
                brickSpawner.brickColors = level.customColors;
            }

            // Spawn bricks based on pattern type
            if (level.randomPattern)
            {
                brickSpawner.SpawnRandomPattern();
            }
            else
            {
                brickSpawner.SpawnBricks();
            }

            Debug.Log($"Loaded level: {level.levelName} ({level.rows}x{level.columns} bricks)");
        }
    }

    public void NextLevel()
    {
        int nextLevel = currentLevel + 1;
        if (nextLevel < levels.Length)
        {
            LoadLevel(nextLevel);
        }
        else
        {
            Debug.Log("All levels completed! Starting over...");
            LoadLevel(0);
        }
    }

    public void PreviousLevel()
    {
        int prevLevel = currentLevel - 1;
        if (prevLevel >= 0)
        {
            LoadLevel(prevLevel);
        }
        else
        {
            LoadLevel(levels.Length - 1);
        }
    }

    public void RestartCurrentLevel()
    {
        LoadLevel(currentLevel);
    }

    // Method to create preset levels
    public void CreatePresetLevels()
    {
        levels = new LevelData[]
        {
            new LevelData {
                levelName = "Nivel 1 - Fácil",
                rows = 3,
                columns = 6,
                customColors = new Color[] { Color.red, new Color(1f, 0.5f, 0f), Color.yellow }
            },
            new LevelData {
                levelName = "Nivel 2 - Medio",
                rows = 4,
                columns = 8,
                customColors = new Color[] { Color.red, new Color(1f, 0.5f, 0f), Color.yellow, Color.green }
            },
            new LevelData {
                levelName = "Nivel 3 - Difícil",
                rows = 5,
                columns = 10,
                customColors = new Color[] { Color.red, new Color(1f, 0.5f, 0f), Color.yellow, Color.green, Color.blue }
            },
            new LevelData {
                levelName = "Nivel 4 - Aleatorio",
                rows = 6,
                columns = 8,
                randomPattern = true,
                randomChance = 0.8f,
                customColors = new Color[] { Color.red, new Color(1f, 0.5f, 0f), Color.yellow, Color.green, Color.blue, Color.magenta }
            },
            new LevelData {
                levelName = "Nivel 5 - Experto",
                rows = 7,
                columns = 12,
                customColors = new Color[] { Color.red, new Color(1f, 0.5f, 0f), Color.yellow, Color.green, Color.blue, Color.magenta, Color.cyan }
            }
        };

        Debug.Log("Created 5 preset levels");
    }

    // Method to get current level info
    public string GetCurrentLevelInfo()
    {
        if (currentLevel < levels.Length)
        {
            LevelData level = levels[currentLevel];
            return $"{level.levelName} ({currentLevel + 1}/{levels.Length})";
        }
        return "No level loaded";
    }
}