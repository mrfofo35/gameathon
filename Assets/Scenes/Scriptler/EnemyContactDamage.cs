using UnityEngine;

/// <summary>
/// Düşmana temas eden oyuncuya hasar verir.
/// PlayerHealth'in dokunulmazlık süresi sayesinde her karede hasar vermez.
/// </summary>
public class EnemyContactDamage : MonoBehaviour
{
    public float damage = 10f;

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamage(collision.collider);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void TryDamage(Collider2D other)
    {
        PlayerHealth hp = other.GetComponentInParent<PlayerHealth>();
        if (hp != null) hp.TakeDamage(damage);
    }
}