using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// hero'ya eklenir. Child obje gerekmez: saldırı noktası karakterin baktığı yöne otomatik döner.
/// Özellikler: cooldown, vuruş gecikmesi (animasyonla senkron), kritik, hit-stop, can çalma, animator tetikleme.
/// </summary>
[DisallowMultipleComponent]
public class PlayerAttack : MonoBehaviour
{
    [Header("Tuşlar")]
    public KeyCode attackKey = KeyCode.F;
    public bool alsoLeftClick = true;

    [Header("Saldırı")]
    public float damage = 20f;
    public float attackRange = 0.8f;
    public Vector2 attackOffset = new Vector2(0.9f, 0.2f);  // Karakterin önüne göre (sağa bakarken)
    public float cooldown = 0.4f;
    public float hitDelay = 0.1f;                           // Animasyonda vuruş anına denk getir
    public LayerMask enemyLayers;                           // Boş bırakırsan tüm IDamageable'lara vurur (oyuncu hariç)

    [Header("Kritik Vuruş")]
    [Range(0f, 1f)] public float critChance = 0.1f;
    public float critMultiplier = 2f;

    [Header("Yön")]
    public SpriteRenderer sprite;                           // Boşsa otomatik bulunur
    public bool spriteFacesRight = true;                    // Sprite'ın varsayılan yönü

    [Header("Efektler")]
    public Animator animator;
    public string attackTrigger = "Attack";                 // Animator'da yoksa yok sayılır
    public float hitStopTime = 0.06f;                       // 0 = kapalı
    public float critHitStopTime = 0.11f;                   // Kritik vuruşta daha uzun donma
    [Range(0f, 100f)] public float lifeStealPercent = 0f;   // Verilen hasarın % kaçı can olarak dönsün

    public bool IsAttacking { get; private set; }

    private PlayerHealth health;
    private MentalSistemi mental;
    private float nextAttackTime;
    private bool hitStopping;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
        mental = GetComponent<MentalSistemi>();
        if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (health != null && health.IsDead) return;
        if (Time.timeScale == 0f || Time.time < nextAttackTime) return;

        bool pressed = InputCompat.GetKeyDown(attackKey) ||
                       (alsoLeftClick && InputCompat.GetKeyDown(KeyCode.Mouse0));
        if (pressed) StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        IsAttacking = true;
        nextAttackTime = Time.time + cooldown;
        SetAnimatorTrigger();

        if (hitDelay > 0f) yield return new WaitForSeconds(hitDelay);
        if (health == null || !health.IsDead) DoHit();

        IsAttacking = false;
    }

    private void DoHit()
    {
        LayerMask mask = enemyLayers.value == 0 ? (LayerMask)Physics2D.AllLayers : enemyLayers;
        Collider2D[] hits = Physics2D.OverlapCircleAll(AttackCenter(), attackRange, mask);

        HashSet<IDamageable> done = new HashSet<IDamageable>();
        float totalDamage = 0f;
        bool anyCrit = false;

        foreach (Collider2D hit in hits)
        {
            if (hit.transform.IsChildOf(transform)) continue;
            if (hit.GetComponentInParent<PlayerHealth>() != null) continue;

            IDamageable target = hit.GetComponentInParent<IDamageable>();
            if (target == null || target.IsDead || !done.Add(target)) continue;

            bool crit = Random.value < critChance;
            float dmg = crit ? damage * critMultiplier : damage;

            // Mental çöküşünden sonra: güç düşer ve düşman tek vuruşta ölmez
            if (mental != null && mental.CokusYasandi)
            {
                dmg *= mental.SaldiriCarpani;
                if (target is EnemyHealth zayif)
                    dmg = Mathf.Min(dmg, zayif.maxHealth * mental.tekVurusMaxOran);
                dmg = Mathf.Max(1f, dmg);
            }

            if (target is EnemyHealth enemy) enemy.TakeDamage(dmg, transform.position, crit);
            else target.TakeDamage(dmg, transform.position);

            totalDamage += dmg;
            if (crit) anyCrit = true;
        }

        if (done.Count == 0) return;

        if (lifeStealPercent > 0f && health != null)
            health.Heal(totalDamage * lifeStealPercent / 100f);

        float stop = anyCrit ? critHitStopTime : hitStopTime;
        if (stop > 0f && !hitStopping) StartCoroutine(HitStop(stop));
    }

    private IEnumerator HitStop(float duration)
    {
        hitStopping = true;
        float previous = Time.timeScale;
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = previous;
        hitStopping = false;
    }

    private void OnDisable()
    {
        if (hitStopping) { Time.timeScale = 1f; hitStopping = false; }
    }

    private void SetAnimatorTrigger()
    {
        if (animator == null || string.IsNullOrEmpty(attackTrigger)) return;
        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.type == AnimatorControllerParameterType.Trigger && p.name == attackTrigger)
            {
                animator.SetTrigger(attackTrigger);
                return;
            }
        }
    }

    private float Facing()
    {
        float f = transform.lossyScale.x < 0f ? -1f : 1f;
        if (sprite != null && sprite.flipX) f = -f;
        if (!spriteFacesRight) f = -f;
        return f;
    }

    private Vector2 AttackCenter()
    {
        return (Vector2)transform.position + new Vector2(attackOffset.x * Facing(), attackOffset.y);
    }

    private void OnDrawGizmosSelected()
    {
        float f = 1f;
        if (Application.isPlaying) f = Facing();
        Gizmos.color = Color.yellow;
        Vector2 c = (Vector2)transform.position + new Vector2(attackOffset.x * f, attackOffset.y);
        Gizmos.DrawWireSphere(c, attackRange);
    }
}