using UnityEngine;

public class BrickController : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("ball"))
        {
            // Obtener el Rigidbody2D de la bola
            Rigidbody2D ballRb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (ballRb != null)
            {
                // Obtener la normal de la colisión
                Vector2 normal = collision.contacts[0].normal;

                // Calcular la nueva velocidad
                Vector2 newVelocity = Vector2.Reflect(ballRb.velocity, normal);

                // Asegurar que la velocidad se mantenga constante
                float currentSpeed = ballRb.velocity.magnitude;
                ballRb.velocity = newVelocity.normalized * currentSpeed;
            }

            // Destruir el brick
            Destroy(gameObject);
        }
    }
}