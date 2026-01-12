using UnityEngine;

public class PaddleController : MonoBehaviour
{
    public float speed = 10f;
    private float limit;

    void Start()
    {
        // Obtener el ancho del paddle desde el BoxCollider2D
        float paddleWidth = GetComponent<BoxCollider2D>().bounds.size.x;

        // Calcular el límite: mitad de la pantalla - mitad del paddle
        float screenHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;
        limit = screenHalfWidth - (paddleWidth / 2);
    }

    void Update()
    {
        // Check if game is paused (for win condition)
        if (Time.timeScale == 0f)
            return;

        float input = Input.GetAxis("Horizontal");

        // Controles táctiles
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Vector3 touchPosition = Camera.main.ScreenToWorldPoint(touch.position);
            // Solo movemos en X, mantenemos Y y Z
            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(touchPosition.x, -limit, limit);
            transform.position = pos;
            return;
        }

        // Controles de teclado (PC)
        Vector3 position = transform.position;
        position.x += input * speed * Time.deltaTime;
        position.x = Mathf.Clamp(position.x, -limit, limit);
        transform.position = position;
    }
}