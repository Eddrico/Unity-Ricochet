using UnityEngine;
using UnityEngine.UI;

public class WinUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject winPanel;
    public Text winText;
    public Button restartButton;

    void Start()
    {
        // Create win panel if it doesn't exist
        if (winPanel == null)
        {
            CreateWinPanel();
        }

        // Set up the UI
        SetupUI();

        // Connect with GameManager after UI is ready
        ConnectWithGameManager();
    }

    void CreateWinPanel()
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

        // Crear win panel
        winPanel = new GameObject("WinPanel");
        winPanel.transform.SetParent(canvas.transform, false);

        // Añadir Image de fondo
        Image panelImage = winPanel.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.8f);

        // Ajustar panel para llenar pantalla
        RectTransform panelRect = winPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        // Crear win text
        GameObject textGO = new GameObject("WinText");
        textGO.transform.SetParent(winPanel.transform, false);
        winText = textGO.AddComponent<Text>();
        winText.text = "¡Felicidades!\nHas destruido todos los bloques!\n\nPresiona ESPACIO o toca la pantalla para reiniciar";
        winText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        winText.fontSize = 24;
        winText.color = Color.white;
        winText.alignment = TextAnchor.MiddleCenter;

        // Ajustar posición del texto
        RectTransform textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.1f, 0.3f);
        textRect.anchorMax = new Vector2(0.9f, 0.7f);
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        // Crear botón de reinicio
        GameObject buttonGO = new GameObject("RestartButton");
        buttonGO.transform.SetParent(winPanel.transform, false);
        restartButton = buttonGO.AddComponent<Button>();

        // Añadir imagen al botón
        Image buttonImage = buttonGO.AddComponent<Image>();
        buttonImage.color = new Color(0.2f, 0.6f, 1f, 1f);

        // Ajustar posición del botón
        RectTransform buttonRect = buttonGO.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.3f, 0.1f);
        buttonRect.anchorMax = new Vector2(0.7f, 0.2f);
        buttonRect.offsetMin = Vector2.zero;
        buttonRect.offsetMax = Vector2.zero;

        // Crear texto del botón
        GameObject buttonTextGO = new GameObject("ButtonText");
        buttonTextGO.transform.SetParent(buttonGO.transform, false);
        Text buttonText = buttonTextGO.AddComponent<Text>();
        buttonText.text = "REINICIAR";
        buttonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        buttonText.fontSize = 18;
        buttonText.color = Color.white;
        buttonText.alignment = TextAnchor.MiddleCenter;

        // Ajustar posición del texto del botón
        RectTransform buttonTextRect = buttonTextGO.GetComponent<RectTransform>();
        buttonTextRect.anchorMin = Vector2.zero;
        buttonTextRect.anchorMax = Vector2.one;
        buttonTextRect.offsetMin = Vector2.zero;
        buttonTextRect.offsetMax = Vector2.zero;

        // Asegurar que el panel esté oculto al inicio
        winPanel.SetActive(false);
    }

    void SetupUI()
    {
        // Set up restart button
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(() =>
            {
                GameManager gameManager = FindObjectOfType<GameManager>();
                if (gameManager != null)
                {
                    gameManager.RestartGame();
                }
            });
        }
    }

    void ConnectWithGameManager()
    {
        // Find GameManager and connect references
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            gameManager.winPanel = winPanel;
            gameManager.winText = winText;
            gameManager.restartButton = restartButton;
            Debug.Log("WinUI connected with GameManager successfully");
        }
        else
        {
            Debug.LogWarning("GameManager not found when trying to connect WinUI");
        }
    }
}