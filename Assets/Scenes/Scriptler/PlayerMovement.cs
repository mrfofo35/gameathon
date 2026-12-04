using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public float baseSpeed = 5f;
    public float baseJumpForce = 10f;

    [Header("Ağırlık Ayarları")]
    public float speedPenaltyPerOre = 1.0f;    // Her maden hızı ne kadar düşürsün?
    public float jumpPenaltyPerOre = 1.5f;     // Her maden zıplamayı ne kadar düşürsün?
    private int currentOreCount = 0;

    [Header("Zıplama toleransı")]
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.12f;

    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;
    bool isGrounded;

    float coyoteCounter;
    float jumpBufferCounter;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    // MiningMinigame scripti burayı çağırıp maden sayısını bildirecek
    public void SetOreCount(int count)
    {
        currentOreCount = count;
    }

    void Update()
    {
        // Mevcut maden sayısına göre anlık hız ve zıplama gücünü hesapla (en az 1.5 hız ve 4 zıplama kalsın)
        float currentSpeed = Mathf.Max(1.5f, baseSpeed - (currentOreCount * speedPenaltyPerOre));
        float currentJump = Mathf.Max(4f, baseJumpForce - (currentOreCount * jumpPenaltyPerOre));

        float x = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(x * currentSpeed, rb.linearVelocity.y);

        if (anim != null)
        {
            anim.SetBool("IsWalking", x != 0 && isGrounded);
            anim.SetBool("IsGrounded", isGrounded);
        }

        if (x != 0 && sr != null)
            sr.flipX = x < 0;

        if (isGrounded && rb.linearVelocity.y <= 0.1f)
            coyoteCounter = coyoteTime;
        else
            coyoteCounter -= Time.deltaTime;

        if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, currentJump);
            isGrounded = false;
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
        }
    }

    void OnCollisionEnter2D(Collision2D col) { CheckGround(col); }
    void OnCollisionStay2D(Collision2D col) { CheckGround(col); }
    void OnCollisionExit2D(Collision2D col) { isGrounded = false; }

    void CheckGround(Collision2D col)
    {
        foreach (ContactPoint2D temas in col.contacts)
        {
            if (temas.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }
}