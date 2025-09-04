using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float deathYThreshold;
    public Vector3 spawnPosition;
    public float moveSpeed = 10;
    public float jumpForce = 5f;
    public Animator playerAnimator;
    public SpriteRenderer PlayerSprite;

    private bool isGrounded = false;
    private float horizontalInput;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spawnPosition = transform.position;
    }

    void Update()
    {
        // Handle horizontal input
        horizontalInput = 0;
        if (MobileInput.leftPressed) horizontalInput = -1;
        if (MobileInput.rightPressed) horizontalInput = 1;

        // Handle jump input
        if (MobileInput.jumpPressed && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            isGrounded = false;
            MobileInput.jumpPressed = false;
        }

        // Death check
        if (transform.position.y < deathYThreshold)
        {
            GameManager.Instance.lifeCount--;
            if (GameManager.Instance.lifeCount <= 0)
            {
                GameManager.Instance.Reset();
            }
            Respawn();
        }
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(horizontalInput * moveSpeed, rb.velocity.y);

        playerAnimator.SetBool("RUN", Mathf.Abs(horizontalInput) > 0);
        playerAnimator.SetBool("JUMP", !isGrounded);

        if (horizontalInput < 0) PlayerSprite.flipX = true;
        else if (horizontalInput > 0) PlayerSprite.flipX = false;
    }

    void Respawn()
    {
        transform.position = spawnPosition;
        rb.velocity = new Vector2(0, 3);
        isGrounded = false;
        GameManager.Instance.UpdateUI();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
        }
    }
}