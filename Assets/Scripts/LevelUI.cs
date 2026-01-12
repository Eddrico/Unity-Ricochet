using UnityEngine;
using UnityEngine.UI;

public class LevelUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Text levelText;
    public Text brickCountText;

    [Header("References")]
    public LevelManager levelManager;
    public BrickSpawner brickSpawner;

    void Start()
    {
        // Find references if not assigned
        if (levelManager == null)
            levelManager = FindObjectOfType<LevelManager>();

        if (brickSpawner == null)
            brickSpawner = FindObjectOfType<BrickSpawner>();

        // Create UI elements if they don't exist
        if (levelText == null || brickCountText == null)
        {
            CreateLevelUI();
        }
    }

    void Update()
    {
        UpdateLevelInfo();
        UpdateBrickCount();
    }

    void CreateLevelUI()
    {
        // Buscar o crear Canvas compartido
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGO = new GameObject("Canvas");
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();
        }

        // Crear panel de información de nivel
        GameObject levelPanel = new GameObject("LevelPanel");
        levelPanel.transform.SetParent(canvas.transform, false);

        // Añadir imagen de fondo
        Image panelImage = levelPanel.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.5f);

        // Posicionar panel en la parte superior
        RectTransform panelRect = levelPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0, 0.9f);
        panelRect.anchorMax = new Vector2(1, 1);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        // Crear texto de nivel
        GameObject levelTextGO = new GameObject("LevelText");
        levelTextGO.transform.SetParent(levelPanel.transform, false);
        levelText = levelTextGO.AddComponent<Text>();
        levelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        levelText.fontSize = 16;
        levelText.color = Color.white;
        levelText.alignment = TextAnchor.MiddleLeft;

        // Posicionar texto de nivel
        RectTransform levelTextRect = levelTextGO.GetComponent<RectTransform>();
        levelTextRect.anchorMin = new Vector2(0.05f, 0.1f);
        levelTextRect.anchorMax = new Vector2(0.6f, 0.9f);
        levelTextRect.offsetMin = Vector2.zero;
        levelTextRect.offsetMax = Vector2.zero;

        // Crear texto de contador de bricks
        GameObject brickCountTextGO = new GameObject("BrickCountText");
        brickCountTextGO.transform.SetParent(levelPanel.transform, false);
        brickCountText = brickCountTextGO.AddComponent<Text>();
        brickCountText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        brickCountText.fontSize = 16;
        brickCountText.color = Color.white;
        brickCountText.alignment = TextAnchor.MiddleRight;

        // Posicionar texto de contador de bricks
        RectTransform brickCountTextRect = brickCountTextGO.GetComponent<RectTransform>();
        brickCountTextRect.anchorMin = new Vector2(0.65f, 0.1f);
        brickCountTextRect.anchorMax = new Vector2(0.95f, 0.9f);
        brickCountTextRect.offsetMin = Vector2.zero;
        brickCountTextRect.offsetMax = Vector2.zero;
    }

    void UpdateLevelInfo()
    {
        if (levelText != null && levelManager != null)
        {
            levelText.text = levelManager.GetCurrentLevelInfo();
        }
    }

    void UpdateBrickCount()
    {
        if (brickCountText != null)
        {
            GameObject[] bricks = GameObject.FindGameObjectsWithTag("brick");
            brickCountText.text = $"Bloques: {bricks.Length}";
        }
    }

    // Public method to show level completion message
    public void ShowLevelComplete()
    {
        if (levelText != null)
        {
            levelText.text = "¡Nivel Completado!";
            levelText.color = Color.green;
        }
    }

    // Public method to reset level display
    public void ResetLevelDisplay()
    {
        if (levelText != null)
        {
            levelText.color = Color.white;
        }
    }
}