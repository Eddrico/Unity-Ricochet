using UnityEngine;

public class BrickSpawner : MonoBehaviour
{
    [Header("Brick Configuration")]
    public GameObject brickPrefab;
    public int rows = 5;
    public int columns = 8;
    public float brickWidth = 1.5f;
    public float brickHeight = 0.5f;
    public float spacingX = 0.1f;
    public float spacingY = 0.1f;

    // Auto-detect brick size from prefab
    private bool sizeDetected = false;

    [Header("Spawn Position")]
    public Vector2 startPosition = new Vector2(0f, 3f); // Centrado horizontalmente, arriba en la pantalla

    [Header("Brick Types")]
    public Color[] brickColors = {
        Color.red,
        new Color(1f, 0.5f, 0f), // Orange
        Color.yellow,
        Color.green,
        Color.blue,
        Color.magenta
    };

    void Start()
    {
        // If no brick prefab is assigned, try to find it
        if (brickPrefab == null)
        {
            brickPrefab = Resources.Load<GameObject>("Brick");
            if (brickPrefab == null)
            {
                // Try to find the brick prefab in the scene or create a simple one
                GameObject existingBrick = GameObject.FindGameObjectWithTag("brick");
                if (existingBrick != null)
                {
                    brickPrefab = existingBrick;
                }
                else
                {
                    CreateDefaultBrickPrefab();
                }
            }
        }

        // Detect brick size from prefab
        DetectBrickSize();

        SpawnBricks();
    }

    void DetectBrickSize()
    {
        if (brickPrefab != null && !sizeDetected)
        {
            // Try to get size from SpriteRenderer
            SpriteRenderer spriteRenderer = brickPrefab.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null && spriteRenderer.sprite != null)
            {
                Vector2 spriteSize = spriteRenderer.sprite.bounds.size;
                brickWidth = spriteSize.x;
                brickHeight = spriteSize.y;
                Debug.Log($"Detected brick size from sprite: {brickWidth}x{brickHeight}");
            }
            else
            {
                // Try to get size from BoxCollider2D
                BoxCollider2D boxCollider = brickPrefab.GetComponent<BoxCollider2D>();
                if (boxCollider != null)
                {
                    brickWidth = boxCollider.size.x;
                    brickHeight = boxCollider.size.y;
                    Debug.Log($"Detected brick size from collider: {brickWidth}x{brickHeight}");
                }
            }
            sizeDetected = true;
        }
    }

    void RecreateBrickPrefab()
    {
        Debug.Log("Recreating brick prefab...");
        CreateDefaultBrickPrefab();
        sizeDetected = false; // Reset size detection
        DetectBrickSize();
    }

    void CreateDefaultBrickPrefab()
    {
        brickPrefab = new GameObject("DefaultBrick");
        brickPrefab.tag = "brick";
        brickPrefab.SetActive(false);

        // Add SpriteRenderer
        SpriteRenderer spriteRenderer = brickPrefab.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = CreateDefaultSprite();
        spriteRenderer.color = Color.white;

        // Add BoxCollider2D
        BoxCollider2D boxCollider = brickPrefab.AddComponent<BoxCollider2D>();
        boxCollider.size = new Vector2(brickWidth, brickHeight);

        // Add Rigidbody2D
        Rigidbody2D rb = brickPrefab.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;

        // Add BrickController script
        brickPrefab.AddComponent<BrickController>();

        Debug.Log("Created default brick prefab");
    }

    Sprite CreateDefaultSprite()
    {
        // Create a texture that matches the brick size
        int textureWidth = Mathf.RoundToInt(brickWidth * 32); // Scale factor for better quality
        int textureHeight = Mathf.RoundToInt(brickHeight * 32);

        // Ensure minimum size
        textureWidth = Mathf.Max(textureWidth, 32);
        textureHeight = Mathf.Max(textureHeight, 32);

        Texture2D texture = new Texture2D(textureWidth, textureHeight);
        Color[] pixels = new Color[textureWidth * textureHeight];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }
        texture.SetPixels(pixels);
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, textureWidth, textureHeight), new Vector2(0.5f, 0.5f), 32f);
    }

    public void SpawnBricks()
    {
        // Verify brick prefab is still valid
        if (brickPrefab == null)
        {
            Debug.LogWarning("Brick prefab is null! Attempting to recreate...");
            RecreateBrickPrefab();
            if (brickPrefab == null)
            {
                Debug.LogError("Failed to recreate brick prefab! Cannot spawn bricks.");
                return;
            }
        }

        // Clear existing bricks
        ClearExistingBricks();

        // Camera bounds
        float camHeight = Camera.main.orthographicSize * 2f;
        float camWidth = camHeight * Camera.main.aspect;
        float camTop = Camera.main.transform.position.y + Camera.main.orthographicSize;
        float camLeft = Camera.main.transform.position.x - camWidth / 2f;
        float camRight = Camera.main.transform.position.x + camWidth / 2f;

        // Calcular brickWidth para que entren 10 bricks con spacingX real entre ellos
        int bricksPerRow = 10;
        brickWidth = (camWidth - spacingX * (bricksPerRow + 1)) / bricksPerRow;
        // Puedes ajustar brickHeight si quieres mantener proporción
        brickHeight = brickWidth / 3f; // Por ejemplo, para bricks 3:1

        float totalWidth = bricksPerRow * brickWidth + (bricksPerRow + 1) * spacingX;
        float totalHeight = rows * brickHeight + (rows - 1) * spacingY;
        float startY = camTop - 0.5f - brickHeight / 2f; // 0.5f margin from top

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < bricksPerRow; col++)
            {
                float x = camLeft + spacingX + brickWidth / 2f + col * (brickWidth + spacingX);
                Vector2 position = new Vector2(
                    x,
                    startY - row * (brickHeight + spacingY)
                );

                // Verificar si el brick está dentro de la pantalla
                if (position.x - brickWidth / 2f < camLeft || position.x + brickWidth / 2f > camRight)
                {
                    continue;
                }

                GameObject brick = Instantiate(brickPrefab, position, Quaternion.identity);
                brick.SetActive(true);

                // Forzar tamaño del sprite para que coincida con brickWidth y brickHeight
                brick.transform.localScale = Vector3.one; // Asegura escala 1:1
                SpriteRenderer sr = brick.GetComponent<SpriteRenderer>();
                if (sr != null && sr.sprite != null)
                {
                    Vector2 spriteSize = sr.sprite.bounds.size;
                    brick.transform.localScale = new Vector3(
                        brickWidth / spriteSize.x,
                        brickHeight / spriteSize.y,
                        1f
                    );
                }

                // Set brick color based on row
                SpriteRenderer spriteRenderer = brick.GetComponent<SpriteRenderer>();
                if (spriteRenderer != null && brickColors.Length > 0)
                {
                    int colorIndex = row % brickColors.Length;
                    spriteRenderer.color = brickColors[colorIndex];
                }

                // Sync collider size with sprite
                SyncBrickCollider(brick);

                // Ensure the brick has the correct tag
                brick.tag = "brick";
            }
        }

        Debug.Log($"Spawned {rows * bricksPerRow} bricks in a {rows}x{bricksPerRow} grid, brickWidth: {brickWidth}");
    }

    void SyncBrickCollider(GameObject brick)
    {
        // Sync BoxCollider2D size with sprite size
        SpriteRenderer spriteRenderer = brick.GetComponent<SpriteRenderer>();
        BoxCollider2D boxCollider = brick.GetComponent<BoxCollider2D>();

        if (spriteRenderer != null && spriteRenderer.sprite != null && boxCollider != null)
        {
            Vector2 spriteSize = spriteRenderer.sprite.bounds.size;
            boxCollider.size = spriteSize;
        }
    }

    void ClearExistingBricks()
    {
        // Find and destroy all existing bricks
        GameObject[] existingBricks = GameObject.FindGameObjectsWithTag("brick");
        Debug.Log($"Found {existingBricks.Length} bricks to clear");
        int destroyedCount = 0;
        foreach (GameObject brick in existingBricks)
        {
            // Don't destroy the prefab itself or the spawner
            if (brick != brickPrefab && brick != gameObject)
            {
                // Check if this is an instance of the prefab, not the prefab itself
                if (brick.scene.name != null)
                {
                    Debug.Log($"Destroying brick: {brick.name} at position {brick.transform.position}");
                    DestroyImmediate(brick);
                    destroyedCount++;
                }
            }
        }
        // Eliminar cualquier brick residual llamado 'DefaultBrick' aunque no tenga el tag correcto
        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            if (obj.name == "DefaultBrick" && obj != brickPrefab && obj != gameObject)
            {
                Debug.Log($"Destroying residual DefaultBrick: {obj.name} at position {obj.transform.position}");
                DestroyImmediate(obj);
            }
        }
        Debug.Log($"Destroyed {destroyedCount} bricks");
        GameObject[] remainingBricks = GameObject.FindGameObjectsWithTag("brick");
        Debug.Log($"Remaining bricks after clearing: {remainingBricks.Length}");
    }

    // Public method to respawn bricks (useful for restarting)
    public void RespawnBricks()
    {
        SpawnBricks();
    }

    // Method to change difficulty
    public void SetDifficulty(int newRows, int newColumns)
    {
        rows = newRows;
        columns = newColumns;
        SpawnBricks();
    }

    // Method to create a random pattern
    public void SpawnRandomPattern()
    {
        // Verify brick prefab is still valid
        if (brickPrefab == null)
        {
            Debug.LogWarning("Brick prefab is null! Attempting to recreate...");
            RecreateBrickPrefab();
            if (brickPrefab == null)
            {
                Debug.LogError("Failed to recreate brick prefab! Cannot spawn random pattern.");
                return;
            }
        }

        ClearExistingBricks();

        // Camera bounds
        float camHeight = Camera.main.orthographicSize * 2f;
        float camWidth = camHeight * Camera.main.aspect;
        float camTop = Camera.main.transform.position.y + Camera.main.orthographicSize;
        float camLeft = Camera.main.transform.position.x - camWidth / 2f;
        float camRight = Camera.main.transform.position.x + camWidth / 2f;

        // Calcular brickWidth para que entren 10 bricks con spacingX real entre ellos
        int bricksPerRow = 10;
        brickWidth = (camWidth - spacingX * (bricksPerRow + 1)) / bricksPerRow;
        // Puedes ajustar brickHeight si quieres mantener proporción
        // brickHeight = brickWidth / 3f;

        float totalWidth = bricksPerRow * brickWidth + (bricksPerRow + 1) * spacingX;
        float totalHeight = rows * brickHeight + (rows - 1) * spacingY;
        float startY = camTop - 0.5f - brickHeight / 2f; // 0.5f margin from top

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < bricksPerRow; col++)
            {
                // Random chance to spawn a brick (70% chance)
                if (Random.Range(0f, 1f) < 0.7f)
                {
                    float x = camLeft + spacingX + brickWidth / 2f + col * (brickWidth + spacingX);
                    Vector2 position = new Vector2(
                        x,
                        startY - row * (brickHeight + spacingY)
                    );

                    // Verificar si el brick está dentro de la pantalla
                    if (position.x - brickWidth / 2f < camLeft || position.x + brickWidth / 2f > camRight)
                    {
                        continue;
                    }

                    GameObject brick = Instantiate(brickPrefab, position, Quaternion.identity);
                    brick.SetActive(true);

                    // Forzar tamaño del sprite para que coincida con brickWidth y brickHeight
                    brick.transform.localScale = Vector3.one; // Asegura escala 1:1
                    SpriteRenderer sr = brick.GetComponent<SpriteRenderer>();
                    if (sr != null && sr.sprite != null)
                    {
                        Vector2 spriteSize = sr.sprite.bounds.size;
                        brick.transform.localScale = new Vector3(
                            brickWidth / spriteSize.x,
                            brickHeight / spriteSize.y,
                            1f
                        );
                    }

                    // Random color
                    SpriteRenderer spriteRenderer = brick.GetComponent<SpriteRenderer>();
                    if (spriteRenderer != null && brickColors.Length > 0)
                    {
                        int colorIndex = Random.Range(0, brickColors.Length);
                        spriteRenderer.color = brickColors[colorIndex];
                    }

                    // Sync collider size with sprite
                    SyncBrickCollider(brick);

                    brick.tag = "brick";
                }
            }
        }

        Debug.Log($"Spawned random pattern {rows * bricksPerRow} bricks, brickWidth: {brickWidth}");
    }
}