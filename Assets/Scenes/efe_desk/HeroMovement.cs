using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody2D))]
public class HeroMovement : MonoBehaviour
{
    public float speed = 6f;
    public float runSpeed = 10f;
    public float jumpForce = 11f;

    private static bool _oreTutuyor;
    public bool oreTutuyor
    {
        get => _oreTutuyor;
        set => _oreTutuyor = value;
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void OyunBaslarkenSifirla()
    {
        _oreTutuyor = false;
    }
    Rigidbody2D rb;
    SpriteRenderer sr;
    Animator anim;
    bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        rb.freezeRotation = true;
    }
    void Start()
    {
        Debug.Log("Sahne: " + gameObject.scene.name + " | oreTutuyor: " + oreTutuyor);
        if (anim != null)
            anim.SetBool("oreTutuyor", oreTutuyor);
    }
    void Update()
    {
        float x = 0f;
        bool jumpPressed = false;
        bool shiftHeld = false;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
            if (Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed)
                shiftHeld = true;
            if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
                jumpPressed = true;
        }
#else
        x = Input.GetAxisRaw("Horizontal");
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            shiftHeld = true;
        if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            jumpPressed = true;
#endif

        bool isRunning = shiftHeld && x != 0f && isGrounded;
        float currentSpeed = (shiftHeld && x != 0f) ? runSpeed : speed;

        rb.linearVelocity = new Vector2(x * currentSpeed, rb.linearVelocity.y);

        if (x != 0 && sr != null)
            sr.flipX = x < 0;

        if (jumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }

        if (anim != null)
        {
            anim.SetBool("yuruyor", x != 0 && !isRunning);
            anim.SetBool("kosuyor", isRunning);
            anim.SetBool("havada", !isGrounded);
            anim.SetBool("oreTutuyor", oreTutuyor); // EKLENDİ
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