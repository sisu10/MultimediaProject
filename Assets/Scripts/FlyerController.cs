using UnityEngine;

public class FlyerController : MonoBehaviour
{
    [SerializeField] private float amplitude = 1.5f;
    [SerializeField] private float speed = 2f;

    private Rigidbody2D rb;
    private float startY;
    private float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startY = rb.position.y;
    }

    void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;

        float targetY = startY + Mathf.Sin(timer * speed) * amplitude;

        float velocityY = (targetY - rb.position.y)
                          / Time.fixedDeltaTime;

        rb.linearVelocity = new Vector2(0f, velocityY);
    }
}