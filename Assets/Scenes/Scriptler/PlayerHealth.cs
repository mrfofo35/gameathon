using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// hero objesine eklenir. Can, hasar, dokunulmazlık, geri tepme ve otomatik can yenileme.
/// Hasar alınca: geriye zıplar, kırmızı flaş, ekran kızarır, kamera sarsılır.
/// Can yenilenirken: küçük kalpler çıkar.
/// </summary>
[DisallowMultipleComponent]
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Can")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Hasar Sonrası")]
    public float invincibleTime = 0.6f;
    public bool showDamageNumbers = true;

    [Header("Geri Tepme / Sersemleme")]
    public float knockbackHorizontal = 7f;
    public float knockbackUp = 4f;
    public float hitStunTime = 0.25f;
    [Tooltip("Sersemlerken kapatılacak hareket script'i (örn. oyuncu hareket scriptin). Geri tepme düzgün görünsün diye.")]
    public Behaviour[] disableWhileStunned;

    [Header("Hasar Efektleri")]
    public bool shakeCamera = true;
    public bool redScreenFlash = true;
    public bool squashOnHit = true;

    [Header("İyileşme Efektleri")]
    public bool heartsOnHeal = true;
    public bool regenHearts = true;
    public float regenHeartInterval = 1.2f;

    [Header("Otomatik Can Yenileme")]
    public bool enableRegen = true;
    public float regenDelay = 5f;
    public float regenPerSecond = 5f;
    public float regenRampTime = 2f;

    [Header("Ölüm")]
    public bool reloadSceneOnDeath = false;
    public float reloadDelay = 2f;
    public UnityEvent onDeath;

    [Header("Test Tuşları (Play modunda)")]
    public bool enableTestKeys = true;
    public KeyCode damageKey = KeyCode.H;
    public KeyCode healKey = KeyCode.J;
    public float testAmount = 20f;

    public event Action<float, float> OnHealthChanged;
    public event Action<float> OnDamaged;
    public event Action<float> OnHealed;
    public event Action OnDeath;

    public bool IsDead { get; private set; }
    public float Normalized => maxHealth > 0f ? currentHealth / maxHealth : 0f;
    public bool IsInvincible => Time.time - lastHitTime < invincibleTime;
    /// <summary>Hasar sonrası kısa sersemleme. Hareket scriptinde "if (health.IsStunned) return;" diyebilirsin.</summary>
    public bool IsStunned => !IsDead && Time.time - lastHitTime < hitStunTime;

    private float lastHitTime = -999f;
    private float regenHeartTimer;
    private Rigidbody2D rb;
    private HitFlash flash;
    private SpriteRenderer sprite;
    private Coroutine stunRoutine;

    private void Awake()
    {
        currentHealth = maxHealth;
        IsDead = false;
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponentInChildren<SpriteRenderer>();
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
        if (!enableRegen || currentHealth >= maxHealth) { regenHeartTimer = 0f; return; }

        float sinceHit = Time.time - lastHitTime;
        if (sinceHit < regenDelay) return;

        float ramp = regenRampTime <= 0f
            ? 1f
            : Mathf.Clamp01(0.3f + 0.7f * (sinceHit - regenDelay) / regenRampTime);

        SetHealth(currentHealth + regenPerSecond * ramp * Time.deltaTime);

        if (regenHearts)
        {
            regenHeartTimer += Time.deltaTime;
            if (regenHeartTimer >= regenHeartInterval)
            {
                regenHeartTimer = 0f;
                HitEffects.Hearts(transform.position + Vector3.up * 0.9f, 0.25f, 1, sprite, 0.8f);
            }
        }
    }

    private void HandleTestKeys()
    {
        if (!enableTestKeys) return;
        if (InputCompat.GetKeyDown(damageKey)) TakeDamage(testAmount, transform.position + Vector3.right);
        if (InputCompat.GetKeyDown(healKey)) Heal(testAmount);
    }

    public void TakeDamage(float amount) => TakeDamage(amount, transform.position);

    public void TakeDamage(float amount, Vector2 hitSource)
    {
        if (IsDead || amount <= 0f) return;
        if (IsInvincible) return;
        lastHitTime = Time.time;
        regenHeartTimer = 0f;

        SetHealth(currentHealth - amount);
        OnDamaged?.Invoke(amount);

        bool dying = currentHealth <= 0f;

        if (flash != null)
        {
            flash.Flash();
            if (squashOnHit) flash.Punch(0.15f, 0.15f);
            if (invincibleTime > 0.15f && !dying) flash.Blink(invincibleTime);
        }

        if (showDamageNumbers)
            DamagePopup.Spawn(transform.position + Vector3.up * 1f,
                Mathf.CeilToInt(amount).ToString(), new Color(1f, 0.35f, 0.35f), 3.5f);

        if (shakeCamera) CameraShake.Shake(dying ? 0.25f : 0.12f, dying ? 0.3f : 0.2f);
        if (redScreenFlash) ScreenFlash.Flash(new Color(1f, 0f, 0f, dying ? 0.5f : 0.3f), dying ? 0.6f : 0.3f);

        ApplyKnockback(hitSource);

        if (dying) Die();
        else if (hitStunTime > 0f && disableWhileStunned != null && disableWhileStunned.Length > 0)
        {
            if (stunRoutine != null) StopCoroutine(stunRoutine);
            stunRoutine = StartCoroutine(StunRoutine());
        }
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
            DamagePopup.Spawn(transform.position + Vector3.up * 1f,
                "+" + Mathf.CeilToInt(gained), new Color(0.4f, 1f, 0.5f), 3.5f);
        if (heartsOnHeal)
            HitEffects.Hearts(transform.position + Vector3.up * 0.7f, 0.4f, 4, sprite, 1f);
    }

    public void Revive(float healthPercent = 1f)
    {
        IsDead = false;
        lastHitTime = Time.time;
        SetHealth(maxHealth * Mathf.Clamp01(healthPercent));
        if (disableWhileStunned != null)
            foreach (Behaviour b in disableWhileStunned) if (b != null) b.enabled = true;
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
        if (rb == null || (knockbackHorizontal <= 0f && knockbackUp <= 0f)) return;

        float dx = transform.position.x - source.x;
        if (Mathf.Abs(dx) < 0.01f) return;     // kaynaksız hasar (test, tuzak) geri itmez

        rb.linearVelocity = new Vector2(Mathf.Sign(dx) * knockbackHorizontal, knockbackUp);
    }

    private IEnumerator StunRoutine()
    {
        foreach (Behaviour b in disableWhileStunned) if (b != null) b.enabled = false;
        yield return new WaitForSeconds(hitStunTime);
        if (!IsDead)
            foreach (Behaviour b in disableWhileStunned) if (b != null) b.enabled = true;
        stunRoutine = null;
    }

    private void Die()
    {
        IsDead = true;
        Debug.Log("Karakter öldü!");

        if (disableWhileStunned != null)
            foreach (Behaviour b in disableWhileStunned) if (b != null) b.enabled = false;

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