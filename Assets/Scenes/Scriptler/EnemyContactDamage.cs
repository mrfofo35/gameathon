using UnityEngine;

/// <summary>
/// Düşmana temas eden oyuncuya hasar verir ve geri iter.
/// Tekrar hasar aralığını PlayerHealth'in dokunulmazlık süresi belirler.
/// </summary>
public class EnemyContactDamage : MonoBehaviour
{
    public float damage = 10f;

    private EnemyHealth selfHealth;

    private void Awake() { selfHealth = GetComponent<EnemyHealth>(); }

    private void OnCollisionStay2D(Collision2D collision) { TryDamage(collision.collider); }
    private void OnTriggerStay2D(Collider2D other) { TryDamage(other); }

    private void TryDamage(Collider2D other)
    {
        if (selfHealth != null && selfHealth.IsDead) return;

        PlayerHealth hp = other.GetComponentInParent<PlayerHealth>();
        if (hp != null) hp.TakeDamage(damage, transform.position);
    }
}