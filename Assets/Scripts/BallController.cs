using UnityEngine;

public class BallController : MonoBehaviour
{
    public float initialSpeed = 8f;
    private Rigidbody2D rb;
    private bool inPlay = false;
    public Transform paddle;
    private Vector3 offset = new Vector3(0, 0.5f, 0); // Pegada a la parte superior del paddle
    private Vector2 lastValidVelocity;
    private Vector2 lastValidDirection = Vector2.up;
    public float maxBounceAngle = 75f; // Ángulo máximo de rebote en grados

    // Para swipe
    private Vector2 touchStartPos;
    private bool swipeDetected = false;
    public float minSwipeDistance = 50f; // píxeles

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Configuración del Rigidbody2D
        rb.gravityScale = 0f;
        rb.drag = 0f;
        rb.angularDrag = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;

        // Verificar que el paddle tenga el tag correcto
        if (paddle != null && !paddle.CompareTag("paddle"))
        {
        }

        ResetBall();
    }

    void Update()
    {
        // Check if game is paused (for win condition)
        if (Time.timeScale == 0f)
            return;

        if (!inPlay)
        {
            // Mantener la bola pegada al paddle
            transform.position = paddle.position + offset;

            // Lanzar con espacio o clic (PC)
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                LaunchBall();
            }

            // Lanzar con swipe hacia arriba (móvil)
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    touchStartPos = touch.position;
                    swipeDetected = true;
                }
                else if (touch.phase == TouchPhase.Ended && swipeDetected)
                {
                    Vector2 touchEndPos = touch.position;
                    Vector2 swipe = touchEndPos - touchStartPos;
                    if (swipe.y > minSwipeDistance && Mathf.Abs(swipe.y) > Mathf.Abs(swipe.x))
                    {
                        LaunchBall();
                    }
                    swipeDetected = false;
                }
            }
        }
    }

    void FixedUpdate()
    {
        if (inPlay)
        {
            // Guardar la última dirección válida
            if (rb.velocity.magnitude > 0.1f)
            {
                lastValidDirection = rb.velocity.normalized;
                lastValidVelocity = rb.velocity;
            }

            // Forzar velocidad constante
            if (rb.velocity.magnitude < 0.1f)
            {
                rb.velocity = lastValidDirection * initialSpeed;
            }
            else if (Mathf.Abs(rb.velocity.magnitude - initialSpeed) > 0.1f)
            {
                rb.velocity = rb.velocity.normalized * initialSpeed;
            }
        }
    }

    void LaunchBall()
    {
        inPlay = true;
        lastValidDirection = Vector2.up;
        rb.velocity = lastValidDirection * initialSpeed;
        lastValidVelocity = rb.velocity;
    }

    public void ResetBall()
    {
        inPlay = false;
        rb.velocity = Vector2.zero;
        lastValidVelocity = Vector2.zero;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Colisión detectada con: " + collision.gameObject.name +
                 ". Tag: " + collision.gameObject.tag +
                 ". Velocidad antes del rebote: " + rb.velocity.magnitude);

        if (collision.gameObject.CompareTag("bottom"))
        {
            ResetBall();
        }
        else if (collision.gameObject.CompareTag("paddle") && inPlay)
        {
            // Calcular el punto de impacto relativo al centro del paddle
            float relativeIntersectX = (transform.position.x - collision.transform.position.x) /
                                     (collision.collider.bounds.size.x / 2);

            // Calcular el ángulo de rebote (entre -maxBounceAngle y maxBounceAngle)
            float bounceAngle = -relativeIntersectX * maxBounceAngle;

            // Convertir el ángulo a dirección
            Vector2 bounceDirection = Quaternion.Euler(0, 0, bounceAngle) * Vector2.up;

            // Aplicar la nueva velocidad
            rb.velocity = bounceDirection * initialSpeed;
            lastValidDirection = rb.velocity.normalized;
            lastValidVelocity = rb.velocity;
        }
        else
        {
            Debug.Log("Colisión detectada con: " + collision.gameObject.name +
                     ". Tag: " + collision.gameObject.tag +
                     ". Velocidad antes del rebote: " + rb.velocity.magnitude);

            // Obtener la velocidad actual
            Vector2 newVelocity = lastValidVelocity;

            // Obtener la normal de la colisión
            Vector2 normal = collision.contacts[0].normal;

            // Determinar qué eje se invierte basado en la normal
            if (Mathf.Abs(normal.x) > Mathf.Abs(normal.y))
            {
                // Colisión horizontal (left/right)
                newVelocity.x = -lastValidVelocity.x;
            }
            else
            {
                // Colisión vertical (top/bottom)
                newVelocity.y = -lastValidVelocity.y;
            }
            // Asegurar que la velocidad mantenga la magnitud correcta
            rb.velocity = newVelocity.normalized * initialSpeed;
            lastValidDirection = rb.velocity.normalized;
            lastValidVelocity = rb.velocity;
        }
    }
}