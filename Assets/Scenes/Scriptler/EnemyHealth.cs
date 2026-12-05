using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// YesilDusman / MaviDusman'a eklenir.
/// Vurulunca: geriye zıplar, kırmızı yanıp söner, sıkışır, kıvılcım ve yanlardan kalpler çıkar,
/// kamera sarsılır. Ölünce: havaya savrulup dönerek söner, kalp yağmuru ve ödül düşer.
/// </summary>
[DisallowMultipleComponent]
public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("Can")]
    public float maxHealth = 50f;
    public float currentHealth;
    public bool showHealthBar = true;

    [Header("Geri Tepme (arkaya zıplama)")]
    public float knockbackHorizontal = 7f;      // Geriye hız
    public float knockbackUp = 4.5f;            // Yukarı zıplama
    public float critKnockbackMultiplier = 1.5f;
    public bool stunOnHit = true;               // Vurulunca AI durur, geri tepme düzgün görünür
    public float stunTime = 0.3f;

    [Header("Vurulma Efektleri")]
    public bool squashOnHit = true;
    public float squashAmount = 0.25f;
    public bool heartsOnHit = true;
    public int heartsPerHit = 3;
    public bool sparksOnHit = true;
    public float cameraShakeOnHit = 0.08f;      // 0 = kapalı
    public bool showDamageNumbers = true;
    public string hitTrigger = "Hit";           // Animator'da yoksa yok sayılır
    public AudioClip hitSound;

    [Header("Ölüm")]
    public string dieTrigger = "Die";           // Animator'da yoksa yok sayılır
    public float deathDelay = 0.6f;
    public bool fadeOnDeath = true;
    public bool deathSpin = true;
    public int heartsOnDeath = 8;
    public float cameraShakeOnDeath = 0.2f;
    public AudioClip deathSound;
    [Range(0f, 1f)] public float soundVolume = 0.8f;
    public GameObject dropPrefab;
    [Range(0f, 1f)] public float dropChance = 1f;
    public int dropCount = 1;
    public UnityEvent onDeath;

    public event System.Action<float, float> OnHealthChanged;
    public event System.Action OnDied;

    public bool IsDead { get; private set; }
    public float Normalized => maxHealth > 0f ? currentHealth / maxHealth : 0f;

    private Rigidbody2D rb;
    private Animator anim;
    private HitFlash flash;
    private Collider2D mainCol;
    private SpriteRenderer mainSprite;
    private readonly List<Behaviour> aiScripts = new List<Behaviour>();
    private readonly List<Behaviour> stunned = new List<Behaviour>();
    private Coroutine stunRoutine;
    private Coroutine manualKbRoutine;
    private float lastHitDirX = 1f;

    private void Awake()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        mainCol = GetComponentInChildren<Collider2D>();
        mainSprite = GetComponentInChildren<SpriteRenderer>();

        flash = GetComponentInChildren<HitFlash>();
        if (flash == null) flash = gameObject.AddComponent<HitFlash>();

        foreach (MonoBehaviour mb in GetComponents<MonoBehaviour>())
        {
            if (mb == null) continue;
            if (mb is EnemyHealth || mb is EnemyHealthBar || mb is HitFlash || mb is EnemyContactDamage) continue;
            aiScripts.Add(mb);
        }

        if (showHealthBar && GetComponent<EnemyHealthBar>() == null)
            gameObject.AddComponent<EnemyHealthBar>();
    }

    public void TakeDamage(float amount) => TakeDamage(amount, transform.position, false);
    public void TakeDamage(float amount, Vector2 hitSource) => TakeDamage(amount, hitSource, false);

    public void TakeDamage(float amount, Vector2 hitSource, bool critical)
    {
        if (IsDead || amount <= 0f) return;

        currentHealth = Mathf.Max(0f, currentHealth - amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        Vector3 center = Center();
        float halfWidth = HalfWidth();
        float dirX = DirAwayFrom(hitSource);
        lastHitDirX = dirX;

        // --- Geri bildirim ---
        flash.Flash();
        if (squashOnHit) flash.Punch(critical ? squashAmount * 1.5f : squashAmount, 0.15f);

        if (showDamageNumbers)
        {
            DamagePopup.Spawn(center + Vector3.up * (halfWidth + 0.4f),
                Mathf.CeilToInt(amount) + (critical ? "!" : ""),
                critical ? new Color(1f, 0.85f, 0.2f) : Color.white,
                critical ? 4.5f : 3f);
        }

        if (sparksOnHit)
        {
            Vector3 hitPoint = center + new Vector3(-dirX * halfWidth * 0.8f, 0f, 0f);
            HitEffects.Sparks(hitPoint, new Vector2(-dirX, 0.5f), critical ? 10 : 6,
                critical ? new Color(1f, 0.85f, 0.2f) : Color.white, mainSprite);
        }

        if (heartsOnHit)
            HitEffects.Hearts(center, halfWidth, critical ? heartsPerHit * 2 : heartsPerHit, mainSprite);

        if (cameraShakeOnHit > 0f)
            CameraShake.Shake(critical ? cameraShakeOnHit * 2f : cameraShakeOnHit, 0.12f);

        PlaySound(hitSound);

        if (currentHealth <= 0f) { Die(center, halfWidth); return; }

        SetTrigger(hitTrigger);
        ApplyKnockback(dirX, critical);

        if (stunOnHit && stunTime > 0f)
        {
            if (stunRoutine != null) StopCoroutine(stunRoutine);
            stunRoutine = StartCoroutine(StunRoutine());
        }
    }

    // ---------------- Geri tepme ----------------

    private void ApplyKnockback(float dirX, bool critical)
    {
        if (knockbackHorizontal <= 0f && knockbackUp <= 0f) return;
        float mul = critical ? critKnockbackMultiplier : 1f;

        if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic)
        {
            // Hızı doğrudan ver: AddForce'tan farklı olarak kütleden/sürtünmeden etkilenmez
            rb.linearVelocity = new Vector2(dirX * knockbackHorizontal * mul, knockbackUp * mul);
        }
        else
        {
            // Kinematic / Rigidbody'siz düşman: kodla savur
            if (manualKbRoutine != null) StopCoroutine(manualKbRoutine);
            manualKbRoutine = StartCoroutine(ManualKnockback(dirX * knockbackHorizontal * mul, knockbackUp * mul));
        }
    }

    private IEnumerator ManualKnockback(float vx, float vy)
    {
        const float dur = 0.25f;
        float t = 0f;
        while (t < dur)
        {
            float dt = Time.deltaTime;
            t += dt;
            float k = 1f - t / dur;
            float arc = Mathf.Cos(t / dur * Mathf.PI);     // yukarı çık, aşağı in
            transform.position += new Vector3(vx * k * dt * 0.6f, arc * vy * dt * 0.6f, 0f);
            yield return null;
        }
        manualKbRoutine = null;
    }

    private IEnumerator StunRoutine()
    {
        foreach (Behaviour b in aiScripts)
            if (b != null && b.enabled) { b.enabled = false; stunned.Add(b); }

        yield return new WaitForSeconds(stunTime);

        foreach (Behaviour b in stunned) if (b != null) b.enabled = true;
        stunned.Clear();
        stunRoutine = null;
    }

    // ---------------- Ölüm ----------------

    private void Die(Vector3 center, float halfWidth)
    {
        IsDead = true;
        if (stunRoutine != null) { StopCoroutine(stunRoutine); stunRoutine = null; }
        if (manualKbRoutine != null) { StopCoroutine(manualKbRoutine); manualKbRoutine = null; }
        stunned.Clear();

        foreach (Behaviour b in aiScripts) if (b != null) b.enabled = false;
        foreach (Collider2D c in GetComponentsInChildren<Collider2D>()) c.enabled = false;
        if (rb != null) { rb.linearVelocity = Vector2.zero; rb.simulated = false; }

        if (heartsOnDeath > 0) HitEffects.Hearts(center, halfWidth, heartsOnDeath, mainSprite, 1.2f);
        if (cameraShakeOnDeath > 0f) CameraShake.Shake(cameraShakeOnDeath, 0.25f);
        PlaySound(deathSound);

        SetTrigger(dieTrigger);
        SpawnDrops(center);

        OnDied?.Invoke();
        onDeath?.Invoke();

        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        if (deathDelay <= 0f) { Destroy(gameObject); yield break; }

        float t = 0f;
        while (t < deathDelay)
        {
            float dt = Time.deltaTime;
            t += dt;

            // Havaya savrul ve düş
            transform.position += new Vector3(lastHitDirX * 3f * dt, (4f - 12f * t) * dt, 0f);
            if (deathSpin) transform.Rotate(0f, 0f, -lastHitDirX * 360f * dt);
            if (fadeOnDeath) flash.SetAlpha(1f - Mathf.Clamp01(t / deathDelay));
            yield return null;
        }
        Destroy(gameObject);
    }

    private void SpawnDrops(Vector3 center)
    {
        if (dropPrefab == null || Random.value > dropChance) return;
        for (int i = 0; i < dropCount; i++)
        {
            Vector3 offset = new Vector3(Random.Range(-0.3f, 0.3f), 0.2f, 0f);
            Instantiate(dropPrefab, center + offset, Quaternion.identity);
        }
    }

    // ---------------- Yardımcılar ----------------

    private Vector3 Center()
    {
        return mainCol != null ? (Vector3)mainCol.bounds.center : transform.position + Vector3.up * 0.5f;
    }

    private float HalfWidth()
    {
        return mainCol != null ? mainCol.bounds.extents.x : 0.4f;
    }

    private float DirAwayFrom(Vector2 source)
    {
        float dx = transform.position.x - source.x;
        if (Mathf.Abs(dx) < 0.01f) return Random.value < 0.5f ? -1f : 1f;
        return Mathf.Sign(dx);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null) AudioSource.PlayClipAtPoint(clip, transform.position, soundVolume);
    }

    private void SetTrigger(string trigger)
    {
        if (anim == null || string.IsNullOrEmpty(trigger)) return;
        foreach (AnimatorControllerParameter p in anim.parameters)
        {
            if (p.type == AnimatorControllerParameterType.Trigger && p.name == trigger)
            {
                anim.SetTrigger(trigger);
                return;
            }
        }
    }

    private void OnValidate() { maxHealth = Mathf.Max(1f, maxHealth); }
}