using UnityEngine;

public class Hazard : MonoBehaviour
{
    public int damageAmount = 25; // Lavaya değince verilecek hasar

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckDamage(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        CheckDamage(collision.gameObject);
    }

    void CheckDamage(GameObject hitObject)
    {
        if (hitObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = hitObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageAmount);
            }
        }
    }
}