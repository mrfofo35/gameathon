using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 10f;

    [Header("Zıplama toleransı")]
    public float coyoteTime = 0.12f;   // platformdan düştükten sonra zıplayabilme süresi
    public float jumpBufferTime = 0.12f; // yere değmeden önce basılan Space'in hatırlanma süresi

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
        float x = Input.GetAxisRaw("Horizontal");

        rb.linearVelocity = new Vector2(x * speed, rb.linearVelocity.y);

        // havadayken yurume animasyonu olmasın cok cirkin bilmym
        anim.SetBool("IsWalking", x != 0 && isGrounded);
        anim.SetBool("IsGrounded", isGrounded);

        if (x != 0)
            sr.flipX = x < 0;

        // yerdeyken sayaç dolu, havadayken azalır
        if (isGrounded && rb.linearVelocity.y <= 0.1f)
            coyoteCounter = coyoteTime;
        else
            coyoteCounter -= Time.deltaTime;

        // Space'e basılınca sayaç dolar, sonra azalır
        if (Input.GetButtonDown("Jump"))
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        // iki sayaç da pozitifse zıpla
        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
        }
    }

    // altta yer varsa degmek icin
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