using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PatrolEnemy : MonoBehaviour
{
    [Header("Devriye Alanı")]
    public Transform pointA;              // (Opsiyonel) sol uç
    public Transform pointB;              // (Opsiyonel) sağ uç
    public float patrolDistance = 4f;     // Nokta atanmazsa, başlangıçtan sağa/sola bu kadar gider

    [Header("Hareket")]
    public float moveSpeed = 2f;
    public float waitTime = 1f;           // Uçlarda bekleme süresi

    [Header("Görsel")]
    public bool spriteFacesRight = false; // Sprite varsayılan olarak sağa mı bakıyor?

    private Rigidbody2D rb;
    private float leftX, rightX;
    private int direction = 1;
    private float waitTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        CalculateBounds();
        Face(direction);
    }

    private void CalculateBounds()
    {
        if (pointA != null && pointB != null)
        {
            leftX = Mathf.Min(pointA.position.x, pointB.position.x);
            rightX = Mathf.Max(pointA.position.x, pointB.position.x);
        }
        else
        {
            float startX = transform.position.x;
            leftX = startX - patrolDistance;
            rightX = startX + patrolDistance;
        }
    }

    private void FixedUpdate()
    {
        // Uçta bekle
        if (waitTimer > 0f)
        {
            waitTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        float x = rb.position.x;

        if (direction > 0 && x >= rightX) { Turn(-1); return; }
        if (direction < 0 && x <= leftX) { Turn(1); return; }

        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    private void Turn(int newDirection)
    {
        direction = newDirection;
        waitTimer = waitTime;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        Face(direction);
    }

    private void Face(int dir)
    {
        Vector3 s = transform.localScale;
        float sign = dir > 0 ? 1f : -1f;
        if (!spriteFacesRight) sign = -sign;
        s.x = Mathf.Abs(s.x) * sign;
        transform.localScale = s;
    }

    // Scene penceresinde devriye alanını çizgi olarak gösterir
    private void OnDrawGizmosSelected()
    {
        float l, r;
        if (pointA != null && pointB != null)
        {
            l = Mathf.Min(pointA.position.x, pointB.position.x);
            r = Mathf.Max(pointA.position.x, pointB.position.x);
        }
        else
        {
            float sx = Application.isPlaying ? (leftX + rightX) * 0.5f : transform.position.x;
            l = sx - patrolDistance;
            r = sx + patrolDistance;
        }
        Gizmos.color = Color.cyan;
        float y = transform.position.y;
        Gizmos.DrawLine(new Vector3(l, y, 0), new Vector3(r, y, 0));
        Gizmos.DrawWireSphere(new Vector3(l, y, 0), 0.2f);
        Gizmos.DrawWireSphere(new Vector3(r, y, 0), 0.2f);
    }
}