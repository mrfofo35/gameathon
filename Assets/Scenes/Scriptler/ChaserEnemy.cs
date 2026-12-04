using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ChaserEnemy : MonoBehaviour
{
    [Header("Takip")]
    public float moveSpeed = 3f;
    public float detectionRange = 8f;     // Bu mesafede oyuncuyu fark eder
    public float loseRange = 12f;         // Bu mesafeden uzaklaşırsa bırakır
    public float stopDistance = 0.8f;     // Oyuncuya bu kadar yaklaşınca durur (titremeyi önler)

    [Header("Görsel")]
    public bool spriteFacesRight = false;

    [Header("Uçurum Kontrolü (Opsiyonel)")]
    public bool avoidLedges = false;
    public LayerMask groundLayer;         // avoidLedges açıksa zemin katmanını seç!
    public float ledgeCheckForward = 0.6f;
    public float ledgeCheckDepth = 1.5f;

    private Rigidbody2D rb;
    private PlayerHealth playerHealth;
    private Transform target;
    private bool isChasing;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (playerHealth != null) target = playerHealth.transform;
        else Debug.LogWarning("ChaserEnemy: Sahnede PlayerHealth bulunamadı, takip edilecek oyuncu yok.");
    }

    private void FixedUpdate()
    {
        if (target == null || (playerHealth != null && playerHealth.IsDead))
        {
            Stop();
            return;
        }

        float distance = Vector2.Distance(rb.position, target.position);

        if (!isChasing && distance <= detectionRange) isChasing = true;
        else if (isChasing && distance >= loseRange) isChasing = false;

        if (!isChasing)
        {
            Stop();
            return;
        }

        float dx = target.position.x - rb.position.x;
        int dir = dx >= 0f ? 1 : -1;
        Face(dir);

        if (Mathf.Abs(dx) <= stopDistance)
        {
            Stop();
            return;
        }

        if (avoidLedges && !GroundAhead(dir))
        {
            Stop();
            return;
        }

        rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);
    }

    private bool GroundAhead(int dir)
    {
        Vector2 origin = rb.position + new Vector2(dir * ledgeCheckForward, 0f);
        return Physics2D.Raycast(origin, Vector2.down, ledgeCheckDepth, groundLayer).collider != null;
    }

    private void Stop()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    private void Face(int dir)
    {
        Vector3 s = transform.localScale;
        float sign = dir > 0 ? 1f : -1f;
        if (!spriteFacesRight) sign = -sign;
        s.x = Mathf.Abs(s.x) * sign;
        transform.localScale = s;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, loseRange);
    }
}