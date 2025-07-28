using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public LayerMask groundLayer;
    public GravityFlipper[] crates;   
    public Transform groundCheck;
    public float groundCheckDistance = 0.1f;

    private Rigidbody2D rb;
    private bool isGravityFlipped = false;
    private bool isGrounded = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float move = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(move * moveSpeed, rb.velocity.y);

        // Ground check
        CheckGrounded();


        // Flip gravity
        if (Input.GetKeyDown(KeyCode.F))
        {
            FlipGravity();
        }
    }

    void CheckGrounded()
    {
        Vector2 direction = isGravityFlipped ? Vector2.up : Vector2.down;
        RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, direction, groundCheckDistance, groundLayer);
        isGrounded = hit.collider != null;

        Debug.DrawRay(groundCheck.position, direction * groundCheckDistance, Color.red);
    }
    void FlipGravity()
    {
        isGravityFlipped = !isGravityFlipped;
        rb.gravityScale *= -1;

        // Flip player sprite visually
        Vector3 scale = transform.localScale;
        scale.y *= -1;
        transform.localScale = scale;

        // Flip all crates
        foreach (GravityFlipper crate in crates)
        {
            if (crate != null)
            {
                crate.FlipGravity();
            }
        }
    }

    bool CheckIfGrounded()
    {
        float rayLength = 0.2f;
        Vector2 origin = transform.position;
        Vector2 direction = isGravityFlipped ? Vector2.up : Vector2.down;

        RaycastHit2D hit = Physics2D.Raycast(origin, direction, rayLength, groundLayer);
        return hit.collider != null;
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        Gizmos.color = Color.red;
        Vector2 direction = isGravityFlipped ? Vector2.up : Vector2.down;
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)(direction * 0.2f));
    }
}
