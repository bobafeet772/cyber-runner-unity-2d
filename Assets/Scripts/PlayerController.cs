---

### 2. `Assets/Scripts/PlayerController.cs`
```csharp
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimentação")]
    public float walkSpeed = 6f;
    public float runSpeed = 9.5f;
    public float climbSpeed = 5f;

    [Header("Pulo e Física")]
    public float jumpForce = 13f;
    public int maxJumps = 2;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Áudio e Efeitos")]
    public AudioSource audioSource;
    public AudioClip jumpSFX;
    public ParticleSystem jetpackParticles;

    private Rigidbody2D rb;
    private Animator anim;
    private float moveInput;
    private float verticalInput;
    private bool isGrounded;
    private bool isClimbing;
    private bool canClimb;
    private int jumpsRemaining;
    private float defaultGravity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        defaultGravity = rb.gravityScale;
        jumpsRemaining = maxJumps;
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        // Verificação de solo
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded && rb.velocity.y <= 0.1f)
        {
            jumpsRemaining = maxJumps;
        }

        // Lógica de Escalada
        if (canClimb && Mathf.Abs(verticalInput) > 0.1f)
        {
            isClimbing = true;
        }

        if (isClimbing)
        {
            rb.gravityScale = 0f;
            rb.velocity = new Vector2(moveInput * walkSpeed, verticalInput * climbSpeed);
        }
        else
        {
            rb.gravityScale = defaultGravity;
            float currentSpeed = isRunning ? runSpeed : walkSpeed;
            rb.velocity = new Vector2(moveInput * currentSpeed, rb.velocity.y);
        }

        // Pulo e Pulo Duplo
        if ((Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && !isClimbing)
        {
            if (isGrounded || jumpsRemaining > 0)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                jumpsRemaining--;
                if (audioSource && jumpSFX) audioSource.PlayOneShot(jumpSFX);
                if (jetpackParticles) jetpackParticles.Play();
            }
        }

        // Orientação do Sprite e Parâmetros do Animator
        if (moveInput > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0) transform.localScale = new Vector3(-1, 1, 1);

        if (anim != null)
        {
            anim.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
            anim.SetBool("IsGrounded", isGrounded);
            anim.SetBool("IsClimbing", isClimbing);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ladder")) canClimb = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            canClimb = false;
            isClimbing = false;
        }
    }
}
