using System.Collections;
using UnityEngine;

public class PlayerMovements : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public float originalSpeed;
    public float originalJumpSpeed;
    public bool isJumpingOff = false;
    public float respawnOffsetPos;
    private float moveSpeed;
    private float jumpForce;
    private float horizontalInput;
    private float verticalInput;

    [Header("Ground Check")]
    bool isGrounded;
    bool inWater;
    public bool inwater => inWater;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    public LayerMask waterLayer;
    public static Vector2 playerPos;
    public bool isPlayerDied;

    [Header("AudioClip")]
    public AudioClip playerDeathSound;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        isPlayerDied = false;

        ResetPlayerStats();
    }

    void Update()
    {
        playerPos = this.transform.position;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (!isPlayerDied)
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");
            verticalInput = Input.GetAxisRaw("Vertical");
        }

        if (horizontalInput != 0 && verticalInput == 0 && !Input.GetKeyDown(KeyCode.Keypad0) && !inWater)
        {
            rb.transform.position += new Vector3(horizontalInput * moveSpeed * Time.deltaTime, 0f, 0f);
            animator.SetTrigger("Run");
            spriteRenderer.flipX = horizontalInput < 0;
        }

        if (Input.GetButtonDown("Jump") && (isGrounded/* || !inWater*/))
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            animator.SetTrigger("Jump");
            StartCoroutine(JumpOff());
        }

        animator.SetFloat("UpFire", verticalInput);
        animator.SetFloat("DownFire", -verticalInput);

        if (horizontalInput == 0 && Mathf.Abs(rb.velocity.y) < 0.01f && isGrounded && Mathf.Abs(verticalInput) < 0.01f && !inWater && isGrounded)
        {
            animator.SetTrigger("Idle");
        }

        if (Input.GetKeyDown(KeyCode.Keypad3))
        {
            StartCoroutine(JumpOff());
        }

        var hit = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckRadius, waterLayer);
        if (hit && hit.collider != null)
        {
            inWater = true;
            animator.SetBool("Swim", true);
            rb.transform.position += new Vector3(horizontalInput * moveSpeed * Time.deltaTime, 0f, 0f);
            spriteRenderer.flipX = horizontalInput < 0;
        }
        else
        {
            inWater = false;
            animator.SetBool("Swim", false);
        }
    }

    IEnumerator JumpOff()
    {
        isJumpingOff = true;
        var hit = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckRadius, groundLayer);
        // if (hit.collider != null)
        // {
        //     hit.collider.enabled = false;
        // }
        Physics2D.IgnoreLayerCollision(6, 3, true);
        yield return new WaitForSeconds(0.2f);

        Physics2D.IgnoreLayerCollision(6, 3, false);
        //    if(hit.collider != null)
        //     {
        //         hit.collider.enabled = true;
        //     }
        isJumpingOff = false;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
            Die();
    }

    public void Die()
    {
        if (!isPlayerDied)
        {
            isPlayerDied = true;
            animator.SetTrigger("Die");
            moveSpeed = 0;
            jumpForce = 0;
            horizontalInput = 0;
            verticalInput = 0;
            rb.velocity = Vector3.zero;
            Invoke("Reset", respawnOffsetPos);

            AudioManager.Instance.Play(playerDeathSound,0.75f);
        }
    }

    public void Reset()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y + respawnOffsetPos, transform.position.z);
        isPlayerDied = false;
        animator.SetTrigger("Restart");
        ResetPlayerStats();
    }

    public void ResetPlayerStats()
    {
        moveSpeed = originalSpeed;
        jumpForce = originalJumpSpeed;
    }

}
