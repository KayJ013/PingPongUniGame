using UnityEngine;

public class PongBall : MonoBehaviour
{
    Rigidbody2D rb;
    Vector2 movementVector;

    public float speedMultiplier = 1.1f;
    public float maxSpeed = 25f;
    float speed = 5f;
    float force = 80f;

    // tambahan kecil
    public float maxBounceAngle = 60f; // biar ga terlalu vertikal

    void Start() {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable() {
        if (rb == null) {
            rb = GetComponent<Rigidbody2D>();
        }
        
        rb.linearVelocity = Vector2.zero;
        ThrowBall();
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Opponent")) {
            
            // 🔹 tambah variasi arah (dynamic feel)
            Vector2 dir = rb.linearVelocity.normalized;

            float randomOffset = Random.Range(-0.3f, 0.3f);
            dir.y += randomOffset;

            // 🔹 fix steepness (batasi sudut)
            dir.y = Mathf.Clamp(dir.y, -0.8f, 0.8f);
            dir = dir.normalized;

            // 🔹 apply speed
            float newSpeed = rb.linearVelocity.magnitude * speedMultiplier;

            // clamp max speed
            newSpeed = Mathf.Min(newSpeed, maxSpeed);

            rb.linearVelocity = dir * newSpeed;
        }
    }

    private Vector2 GenerateRandomDirection() {
        float x = Random.value < 0.5f ? -1f : 1f;
        float y = Random.Range(-0.6f, 0.6f); // 🔹 batasi biar ga terlalu curam

        return new Vector2(x, y).normalized;
    }

    void ThrowBall() {
        rb.AddForce(GenerateRandomDirection() * speed * force);
    }
}