using UnityEngine;

public class GravityFlipper : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector3 originalScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        originalScale = transform.localScale;
    }

    public void FlipGravity()
    {
        rb.gravityScale *= -1;

        // Flip visually (optional)
        Vector3 scale = transform.localScale;
        scale.y = -scale.y;
        transform.localScale = scale;
    }
}
