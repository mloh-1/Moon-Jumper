using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Base Jump Settings (at reference speed)")]
    [SerializeField, Range(1f, 100f)] private float baseJumpForce = 15f;
    [SerializeField] private float referenceGameSpeed = 5f;

    [Header("Clamps")]
    [SerializeField] private float minSpeedFactor = 0.75f;
    [SerializeField] private float maxSpeedFactor = 3.0f;

    [Header("Animation")]
    [SerializeField] private float runAnimSpeedMultiplier = 1f;

    [Header("Jump Input")]
    [Tooltip("How long a jump press is remembered (seconds). Helps you jump right as you land.")]
    [SerializeField] private float jumpBufferTime = 0.08f;

    private bool grounded;

    private bool jumpHeld;

    private float jumpBufferTimer;

    private Rigidbody2D body;
    private Animator animator;

    private float baseGravityScale;
    private float baseAnimSpeed;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        baseGravityScale = body.gravityScale;
        baseAnimSpeed = animator.speed; 
    }

    void Update()
    {
        transform.position = new Vector3(-7.5f, transform.position.y, transform.position.z);
        transform.rotation = Quaternion.Euler(0, 0, 0);

        if (jumpHeld)
            jumpBufferTimer = jumpBufferTime;
        else
            jumpBufferTimer -= Time.deltaTime;

        animator.SetBool("Grounded", grounded);
    }

    void FixedUpdate()
    {
        float speed = GameSpeedController.Instance.currentSpeed;

        float k = speed / Mathf.Max(0.0001f, referenceGameSpeed);
        k = Mathf.Clamp(k, minSpeedFactor, maxSpeedFactor);

        body.gravityScale = baseGravityScale * k;

        if (grounded && jumpBufferTimer > 0f)
        {
            jumpBufferTimer = 0f;
            grounded = false;

            float jumpVelocity = baseJumpForce * Mathf.Sqrt(k);

            body.linearVelocity = new Vector2(0f, jumpVelocity);
        }

        animator.speed = baseAnimSpeed * k * runAnimSpeedMultiplier;
    }

    public void JumpButtonDown()
    {
        jumpHeld = true;
        jumpBufferTimer = jumpBufferTime; 
    }

  
    public void JumpButtonUp()
    {
        jumpHeld = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("ground"))
            grounded = true;
    }
}