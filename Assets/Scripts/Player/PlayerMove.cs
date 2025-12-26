using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public static PlayerMove Instance;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float acceleration = 15f;
    [SerializeField] private float deceleration = 20f;
    [SerializeField] private float veloctyPower = 0.9f;

    [Header("Refernces")]
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    
    public bool isGrounded;
    public bool isMoving;
    public bool isFacingRight = true;

    private Rigidbody2D rb;

    private float horizontalInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        Instance = this;
    }

    void Update()
    {
        Movement();
    }

    void Movement()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        FlipCharacter();

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded) rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
        float targetSpeed = horizontalInput * moveSpeed;
        float speedDiff = targetSpeed - rb.linearVelocity.x;
        float accelRate = Mathf.Abs(targetSpeed) > 0.01f ? acceleration : deceleration;
        float movement = Mathf.Pow(Mathf.Abs(speedDiff) * accelRate, veloctyPower) * Mathf.Sign(speedDiff);

        rb.AddForce(movement * Vector2.right);

        isMoving = (horizontalInput > 0 || horizontalInput < 0) && isGrounded;
    }

    void FlipCharacter()
    {
        if (horizontalInput > 0 && !isFacingRight) Flip();
        else if (horizontalInput < 0 && isFacingRight) Flip();
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        if (isFacingRight) gameObject.transform.localScale = new Vector3(1, 1, 1);
        else gameObject.transform.localScale = new Vector3(-1, 1, 1);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
