using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// YesilDusman / MaviDusman'a eklenir. Can, vurulma tepkisi, geri tepme, sersemleme,
/// ölüm (animasyon / sönme / ödül düşürme) ve kafa üstü can barını yönetir.
/// ChaserEnemy / PatrolEnemy scriptlerine dokunmana gerek yok: sersemlerken ve ölünce otomatik durdurulurlar.
/// </summary>
[DisallowMultipleComponent]
public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("Can")]
    public float maxHealth = 50f;
    public float currentHealth;
    public bool showHealthBar = true;       // Kafa üstü bar otomatik eklenir

    [Header("Vurulma Tepkisi")]
    public float knockbackForce = 4f;
    public bool stunOnHit = true;           // Vurulunca AI kısa süre durur (geri tepme düzgün görünür)
    public float stunTime = 0.15f;
    public bool showDamageNumbers = true;
    public string hitTrigger = "Hit";       // Animator'da yoksa yok sayılır

    [Header("Ölüm")]
    public string dieTrigger = "Die";       // Animator'da yoksa yok sayılır
    public float deathDelay = 0.4f;         // Yok olmadan önceki süre (animasyon + sönme)
    public bool fadeOnDeath = true;
    public GameObject dropPrefab;           // Örn. maden parçası
    [Range(0f, 1f)] public float dropChance = 1f;
    public int dropCount = 1;
    public UnityEvent onDeath;

    public event System.Action<float, float> OnHealthChanged;  // (şu anki, maksimum)
    public event System.Action OnDied;

    public bool IsDead { get; private set; }
    public float Normalized => maxHealth > 0f ? currentHealth / maxHealth : 0f;

    private Rigidbody2D rb;
    private Animator anim;
    private HitFlash flash;
    private SpriteRenderer[] sprites;
    private readonly List<Behaviour> aiScripts = new List<Behaviour>();
    private readonly List<Behaviour> stunned = new List<Behaviour>();
    private Coroutine stunRoutine;

    private void Awake()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        sprites = GetComponentsInChildren<SpriteRenderer>();

        flash = GetComponentInChildren<HitFlash>();
        if (flash == null) flash = gameObject.AddComponent<HitFlash>();

        // Durdurulabilecek tüm davranış scriptleri (kendi yardımcılarımız hariç)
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

        if (flash != null) flash.Flash();
        if (showDamageNumbers)
        {
            DamagePopup.Spawn(
                transform.position + Vector3.up * 0.9f,
                Mathf.CeilToInt(amount) + (critical ? "!" : ""),
                critical ? new Color(1f, 0.85f, 0.2f) : Color.white,
                critical ? 4.5f : 3f);
        }

        if (currentHealth <= 0f) { Die(); return; }

        SetTrigger(hitTrigger);
        ApplyKnockback(hitSource);
        if (stunOnHit && stunTime > 0f)
        {
            if (stunRoutine != null) StopCoroutine(stunRoutine);
            stunRoutine = StartCoroutine(StunRoutine());
        }
    }

    private void ApplyKnockback(Vector2 source)
    {
        if (rb == null || rb.bodyType != RigidbodyType2D.Dynamic || knockbackForce <= 0f) return;
        Vector2 diff = (Vector2)transform.position - source;
        if (diff.sqrMagnitude < 0.0001f) return;

        Vector2 dir = new Vector2(Mathf.Sign(diff.x), 0.3f).normalized;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(dir * knockbackForce, ForceMode2D.Impulse);
    }

    private IEnumerator StunRoutine()
    {
        foreach (Behaviour b in aiScripts)
        {
            if (b != null && b.enabled) { b.enabled = false; stunned.Add(b); }
        }

        yield return new WaitForSeconds(stunTime);

        foreach (Behaviour b in stunned) if (b != null) b.enabled = true;
        stunned.Clear();
        stunRoutine = null;
    }

    private void Die()
    {
        IsDead = true;
        if (stunRoutine != null) { StopCoroutine(stunRoutine); stunRoutine = null; }
        stunned.Clear();

        foreach (Behaviour b in aiScripts) if (b != null) b.enabled = false;
        foreach (Collider2D c in GetComponentsInChildren<Collider2D>()) c.enabled = false;
        if (rb != null) { rb.linearVelocity = Vector2.zero; rb.simulated = false; }

        SetTrigger(dieTrigger);
        SpawnDrops();

        OnDied?.Invoke();
        onDeath?.Invoke();

        StartCoroutine(DeathRoutine());
    }

    private void SpawnDrops()
    {
        if (dropPrefab == null || Random.value > dropChance) return;
        for (int i = 0; i < dropCount; i++)
        {
            Vector3 offset = new Vector3(Random.Range(-0.3f, 0.3f), 0.2f, 0f);
            Instantiate(dropPrefab, transform.position + offset, Quaternion.identity);
        }
    }

    private IEnumerator DeathRoutine()
    {
        if (deathDelay <= 0f) { Destroy(gameObject); yield break; }

        float t = 0f;
        while (t < deathDelay)
        {
            t += Time.deltaTime;
            if (fadeOnDeath) flash.SetAlpha(1f - Mathf.Clamp01(t / deathDelay));
            yield return null;
        }
        Destroy(gameObject);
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