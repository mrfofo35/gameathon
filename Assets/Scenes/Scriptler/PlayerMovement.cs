using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 10f;

    [Header("Zıplama toleransı")]
    public float coyoteTime = 0.12f;   // platformdan düştükten sonra zıplayabilme süresi
    public float jumpBufferTime = 0.12f; // yere değmeden önce basılan zıplama tuşunun hatırlanma süresi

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

    void Update()
    {
        // A-D ve Sol-Sağ ok tuşlarını otomatik algılar
        float x = Input.GetAxisRaw("Horizontal");

        rb.linearVelocity = new Vector2(x * speed, rb.linearVelocity.y);

        // havadayken yürüme animasyonu olmasın
        anim.SetBool("IsWalking", x != 0 && isGrounded);
        anim.SetBool("IsGrounded", isGrounded);

        if (x != 0)
            sr.flipX = x < 0;

        // yerdeyken sayaç dolu, havadayken azalır
        if (isGrounded && rb.linearVelocity.y <= 0.1f)
            coyoteCounter = coyoteTime;
        else
            coyoteCounter -= Time.deltaTime;

        // Space, W veya Yukarı Ok tuşuna basılınca zıplama buffer'ı dolar
        if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        // iki sayaç da pozitifse zıpla
        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
            jumpBufferCounter = 0f;a
            coyoteCounter = 0f;
        }
    }

    // altta yer varsa değmek için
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