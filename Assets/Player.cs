using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    Rigidbody2D rb;
    float move;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        move = Input.GetAxisRaw("Vertical");
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(0, move * speed);
    }
}