using UnityEngine;

public class JumperController : MonoBehaviour
{
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float jumpInterval = 2f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private Collider2D col;
    private float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;

        if (timer >= jumpInterval && IsGrounded())
        {
            rb.linearVelocity = new Vector2(0f, jumpForce);
            timer = 0f;
        }
    }

    private bool IsGrounded()
    {
        Vector2 position = new Vector2(
            col.bounds.center.x,
            col.bounds.min.y - 0.05f
        );

        return Physics2D.OverlapBox(
            position,
            new Vector2(col.bounds.size.x * 0.8f, 0.1f),
            0f,
            groundLayer
        ) != null;
    }
}