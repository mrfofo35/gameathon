using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 6f;
    public float jumpForce = 11f;

    Rigidbody2D rb;
    SpriteRenderer sr;
    bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        rb.freezeRotation = true; // Devrilmeyi engeller
    }

    void Update()
    {
        float x = 0f;
        bool jumpPressed = false;

#if ENABLE_INPUT_SYSTEM
        // Unity 6 Yeni Input System kontrolü
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
            if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
                jumpPressed = true;
        }
#else
        // Eski Input Manager kontrolü
        x = Input.GetAxisRaw("Horizontal");
        if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            jumpPressed = true;
#endif

        // Sağa-sola hareket
        rb.linearVelocity = new Vector2(x * speed, rb.linearVelocity.y);

        // Yön çevirme
        if (x != 0 && sr != null)
            sr.flipX = x < 0;

        // Zıplama
        if (jumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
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