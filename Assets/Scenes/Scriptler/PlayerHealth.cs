using System;
using UnityEngine;

/// <summary>
/// Karakter objesine (hero) eklenir.
/// Can değerini tutar, hasar/iyileşme işlemlerini yapar.
/// HealthBarUI bu scriptin OnHealthChanged event'ine abone olarak barı günceller.
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    [Header("Can")]
    public float maxHealth = 100f;      // Maksimum can
    public float currentHealth;         // Şu anki can (oyun başlayınca maxHealth'e eşitlenir)

    [Header("Hasar Sonrası")]
    public float invincibleTime = 0.5f; // Hasar yedikten sonra kaç saniye hasar almasın

    [Header("Test Tuşları (Play modunda)")]
    public bool enableTestKeys = true;  // Bitince kapatabilirsin
    public KeyCode damageKey = KeyCode.H;
    public KeyCode healKey = KeyCode.J;
    public float testAmount = 20f;

    // UI bu event'lere abone olur
    public event Action<float, float> OnHealthChanged; // (şu anki can, maksimum can)
    public event Action OnDeath;

    public bool IsDead { get; private set; }

    private float lastHitTime = -999f;

    private void Awake()
    {
        // Oyun başlarken can dolu olsun
        currentHealth = maxHealth;
        IsDead = false;
    }

    private void Start()
    {
        // Bar başlangıçta dolu görünsün diye ilk değeri bildir
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Update()
    {
        if (!enableTestKeys) return;

        if (Input.GetKeyDown(damageKey)) TakeDamage(testAmount);
        if (Input.GetKeyDown(healKey)) Heal(testAmount);
    }

    /// <summary>Hasar al. Başka scriptlerden: GetComponent<PlayerHealth>().TakeDamage(10f);</summary>
    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;

        // Dokunulmazlık süresi dolmadıysa hasar alma
        if (Time.time - lastHitTime < invincibleTime) return;
        lastHitTime = Time.time;

        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0f) Die();
    }

    /// <summary>Can yenile.</summary>
    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Die()
    {
        IsDead = true;
        Debug.Log("Karakter öldü!");
        OnDeath?.Invoke();
        // Buraya ölüm animasyonu, oyun sonu paneli veya sahneyi yeniden yükleme ekleyebilirsin.
    }

    // Inspector'da bileşen başlığına sağ tık → menüden de çalıştırılabilir
    [ContextMenu("Test: 20 Hasar Al")]
    private void TestDamage() => TakeDamage(20f);

    [ContextMenu("Test: 20 Can Yenile")]
    private void TestHeal() => Heal(20f);
}