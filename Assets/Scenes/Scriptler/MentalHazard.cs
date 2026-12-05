using UnityEngine;

// Dokununca mentali düşüren sprite'a ekle (Collider2D -> Is Trigger işaretli olmalı).
public class MentalHazard : MonoBehaviour
{
    public float mentalDamage = 15f;
    public bool destroyOnTouch = false;   // bir kerelik olay ise aç
    public float cooldown = 1f;           // üst üste hızlı düşmesin

    float nextTime;

    void OnTriggerEnter2D(Collider2D other) => Try(other);
    void OnTriggerStay2D(Collider2D other) => Try(other);

    void Try(Collider2D other)
    {
        if (Time.time < nextTime) return;

        var mental = other.GetComponentInParent<PlayerMental>();
        if (mental == null) return;

        mental.LoseMental(mentalDamage);
        nextTime = Time.time + cooldown;

        if (destroyOnTouch) Destroy(gameObject);
    }
}