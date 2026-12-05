using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Oyuncu can barı. Pürüzsüz dolum, gecikmeli "hasar izi", düşük can rengi ve hasarda sarsılma.
/// Inspector bağlantıları eskisiyle aynı: playerHealth, fillImage, damageImage, healthText.
/// </summary>
public class HealthBarUI : MonoBehaviour
{
    [Header("Bağlantılar")]
    public PlayerHealth playerHealth;
    public Image fillImage;
    public Image damageImage;
    public TMP_Text healthText;

    [Header("Animasyon")]
    public float fillSpeed = 8f;
    public float damageDelay = 0.4f;
    public float damageSpeed = 1.5f;

    [Header("Düşük Can Rengi")]
    public bool changeColorWhenLow = true;
    public float lowThreshold = 0.3f;
    public Color normalColor = Color.white;
    public Color lowColor = new Color(1f, 0.6f, 0.6f);
    public bool pulseWhenLow = true;

    [Header("Hasarda Sarsılma")]
    public bool shakeOnDamage = true;
    public RectTransform shakeTarget;   // boşsa bu objenin kendisi
    public float shakeAmount = 6f;
    public float shakeDuration = 0.2f;

    private float targetFill = 1f;
    private float damageFill = 1f;
    private float damageTimer;
    private float shakeTimer;
    private Vector2 basePos;

    private void Start()
    {
        if (playerHealth == null) playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (playerHealth == null)
        {
            Debug.LogError("HealthBarUI: PlayerHealth bulunamadı! hero'ya PlayerHealth ekle.");
            enabled = false;
            return;
        }

        if (shakeTarget == null) shakeTarget = transform as RectTransform;
        if (shakeTarget != null) basePos = shakeTarget.anchoredPosition;

        playerHealth.OnHealthChanged += HandleHealthChanged;
        playerHealth.OnDamaged += HandleDamaged;

        targetFill = playerHealth.Normalized;
        damageFill = targetFill;
        if (fillImage != null) fillImage.fillAmount = targetFill;
        if (damageImage != null) damageImage.fillAmount = damageFill;
        UpdateText(playerHealth.currentHealth, playerHealth.maxHealth);
    }

    private void OnDestroy()
    {
        if (playerHealth == null) return;
        playerHealth.OnHealthChanged -= HandleHealthChanged;
        playerHealth.OnDamaged -= HandleDamaged;
    }

    private void HandleHealthChanged(float current, float max)
    {
        float newFill = max > 0f ? current / max : 0f;
        if (newFill < targetFill) damageTimer = damageDelay;
        targetFill = newFill;
        if (newFill > damageFill) damageFill = newFill;
        UpdateText(current, max);
    }

    private void HandleDamaged(float amount)
    {
        if (shakeOnDamage) shakeTimer = shakeDuration;
    }

    private void UpdateText(float current, float max)
    {
        if (healthText != null)
            healthText.text = Mathf.CeilToInt(current) + " / " + Mathf.CeilToInt(max);
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;

        if (fillImage != null)
        {
            fillImage.fillAmount = Mathf.Lerp(fillImage.fillAmount, targetFill, dt * fillSpeed);

            if (changeColorWhenLow)
            {
                bool low = targetFill <= lowThreshold && targetFill > 0f;
                Color c = low ? lowColor : normalColor;
                if (low && pulseWhenLow)
                    c = Color.Lerp(normalColor, lowColor, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f));
                fillImage.color = c;
            }
        }

        if (damageImage != null)
        {
            if (damageTimer > 0f) damageTimer -= dt;
            else if (damageFill > targetFill) damageFill = Mathf.MoveTowards(damageFill, targetFill, dt * damageSpeed);
            damageImage.fillAmount = damageFill;
        }

        if (shakeTarget != null)
        {
            if (shakeTimer > 0f)
            {
                shakeTimer -= dt;
                float k = Mathf.Clamp01(shakeTimer / shakeDuration);
                shakeTarget.anchoredPosition = basePos + Random.insideUnitCircle * (shakeAmount * k);
            }
            else shakeTarget.anchoredPosition = basePos;
        }
    }
}