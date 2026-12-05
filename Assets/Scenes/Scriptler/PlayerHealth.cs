using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// hero objesine eklenir. Can, hasar, dokunulmazlık, geri tepme ve otomatik can yenilemeyi yönetir.
/// Eski API korunuyor: TakeDamage(float), Heal(float), OnHealthChanged, OnDeath, IsDead.
/// </summary>
[DisallowMultipleComponent]
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Can")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Hasar Sonrası")]
    public float invincibleTime = 0.5f;
    public float knockbackForce = 6f;
    public bool showDamageNumbers = true;

    [Header("Otomatik Can Yenileme")]
    public bool enableRegen = true;
    public float regenDelay = 5f;          // Son hasardan kaç sn sonra başlasın
    public float regenPerSecond = 5f;      // Tam hızda saniyede kaç can
    public float regenRampTime = 2f;       // Yenileme %30 hızla başlayıp bu sürede tam hıza çıkar (0 = anında)

    [Header("Ölüm")]
    public bool reloadSceneOnDeath = false;
    public float reloadDelay = 2f;
    public UnityEvent onDeath;

    [Header("Test Tuşları (Play modunda)")]
    public bool enableTestKeys = true;
    public KeyCode damageKey = KeyCode.H;
    public KeyCode healKey = KeyCode.J;
    public float testAmount = 20f;

    public event Action<float, float> OnHealthChanged;  // (şu anki, maksimum)
    public event Action<float> OnDamaged;               // alınan hasar
    public event Action<float> OnHealed;                // iyileşme miktarı
    public event Action OnDeath;

    public bool IsDead { get; private set; }
    public float Normalized => maxHealth > 0f ? currentHealth / maxHealth : 0f;
    public bool IsInvincible => Time.time - lastHitTime < invincibleTime;

    private float lastHitTime = -999f;
    private Rigidbody2D rb;
    private HitFlash flash;

    private void Awake()
    {
        currentHealth = maxHealth;
        IsDead = false;
        rb = GetComponent<Rigidbody2D>();
        flash = GetComponentInChildren<HitFlash>();
        if (flash == null) flash = gameObject.AddComponent<HitFlash>();
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Update()
    {
        if (IsDead) return;
        HandleRegen();
        HandleTestKeys();
    }

    private void HandleRegen()
    {
        if (!enableRegen || currentHealth >= maxHealth) return;

        float sinceHit = Time.time - lastHitTime;
        if (sinceHit < regenDelay) return;

        float ramp = regenRampTime <= 0f
            ? 1f
            : Mathf.Clamp01(0.3f + 0.7f * (sinceHit - regenDelay) / regenRampTime);

        SetHealth(currentHealth + regenPerSecond * ramp * Time.deltaTime);
    }

    private void HandleTestKeys()
    {
        if (!enableTestKeys) return;
        if (InputCompat.GetKeyDown(damageKey)) TakeDamage(testAmount, transform.position + Vector3.right);
        if (InputCompat.GetKeyDown(healKey)) Heal(testAmount);
    }

    /// <summary>Eski çağrılar için (geri tepmesiz).</summary>
    public void TakeDamage(float amount) => TakeDamage(amount, transform.position);

    public void TakeDamage(float amount, Vector2 hitSource)
    {
        if (IsDead || amount <= 0f) return;
        if (IsInvincible) return;
        lastHitTime = Time.time;

        SetHealth(currentHealth - amount);
        OnDamaged?.Invoke(amount);

        if (flash != null)
        {
            flash.Flash();
            if (invincibleTime > 0.15f && currentHealth > 0f) flash.Blink(invincibleTime);
        }

        if (showDamageNumbers)
            DamagePopup.Spawn(transform.position + Vector3.up * 1f, Mathf.CeilToInt(amount).ToString(), new Color(1f, 0.35f, 0.35f));

        ApplyKnockback(hitSource);

        if (currentHealth <= 0f) Die();
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f || currentHealth >= maxHealth) return;
        float before = currentHealth;
        SetHealth(currentHealth + amount);
        float gained = currentHealth - before;
        if (gained <= 0f) return;

        OnHealed?.Invoke(gained);
        if (showDamageNumbers)
            DamagePopup.Spawn(transform.position + Vector3.up * 1f, "+" + Mathf.CeilToInt(gained), new Color(0.4f, 1f, 0.5f));
    }

    /// <summary>Ölen karakteri canlandırır (checkpoint sistemi için).</summary>
    public void Revive(float healthPercent = 1f)
    {
        IsDead = false;
        lastHitTime = Time.time;
        SetHealth(maxHealth * Mathf.Clamp01(healthPercent));
    }

    private void SetHealth(float value)
    {
        float clamped = Mathf.Clamp(value, 0f, maxHealth);
        if (Mathf.Approximately(clamped, currentHealth)) return;
        currentHealth = clamped;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void ApplyKnockback(Vector2 source)
    {
        if (rb == null || knockbackForce <= 0f || IsDead) return;
        Vector2 diff = (Vector2)transform.position - source;
        if (diff.sqrMagnitude < 0.0001f) return;

        Vector2 dir = new Vector2(Mathf.Sign(diff.x), 0.35f).normalized;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        rb.AddForce(dir * knockbackForce, ForceMode2D.Impulse);
    }

    private void Die()
    {
        IsDead = true;
        Debug.Log("Karakter öldü!");
        OnDeath?.Invoke();
        onDeath?.Invoke();
        if (reloadSceneOnDeath) StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        yield return new WaitForSeconds(reloadDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        invincibleTime = Mathf.Max(0f, invincibleTime);
        regenDelay = Mathf.Max(0f, regenDelay);
    }

    [ContextMenu("Test: 20 Hasar Al")] private void TestDamage() => TakeDamage(20f, transform.position + Vector3.right);
    [ContextMenu("Test: 20 Can Yenile")] private void TestHeal() => Heal(20f);
}