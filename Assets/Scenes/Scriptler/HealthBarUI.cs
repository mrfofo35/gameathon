using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [Header("Bağlantılar")]
    public PlayerHealth playerHealth;
    public Image fillImage;
    public Image damageImage;
    public TMP_Text healthText;

    [Header("Bar İçi Hizalama (yeni görsel için dokunma)")]
    [Range(0f, 1f)] public float barStart = 0.198f;  // oluğun başladığı yer
    [Range(0f, 1f)] public float barEnd = 0.969f;    // oluğun bittiği yer

    [Header("Animasyon")]
    public float fillSpeed = 8f;
    public float damageDelay = 0.4f;
    public float damageSpeed = 1.5f;

    [Header("Düşük Can Rengi")]
    public bool changeColorWhenLow = true;
    public float lowThreshold = 0.3f;
    public Color normalColor = Color.white;
    public Color lowColor = new Color(1f, 0.6f, 0.6f);

    private float targetFill = 1f;   // hedef yüzde (0-1)
    private float displayFill = 1f;  // kırmızı çubuğun şu anki yüzdesi
    private float damageFill = 1f;   // sarı çubuğun şu anki yüzdesi
    private float damageTimer;

    private float Map(float percent) => Mathf.Lerp(barStart, barEnd, percent);

    private void Start()
    {
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (playerHealth == null)
        {
            Debug.LogError("HealthBarUI: PlayerHealth bulunamadı! Karakter objesine PlayerHealth ekle.");
            enabled = false;
            return;
        }

        playerHealth.OnHealthChanged += HandleHealthChanged;
        HandleHealthChanged(playerHealth.currentHealth, playerHealth.maxHealth);

        // Başlangıçta animasyonsuz, direkt doğru değerde dur
        displayFill = targetFill;
        damageFill = targetFill;
        Apply();
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= HandleHealthChanged;
    }

    private void HandleHealthChanged(float current, float max)
    {
        float newFill = max > 0f ? current / max : 0f;

        if (newFill < targetFill) damageTimer = damageDelay;
        targetFill = newFill;
        if (newFill > damageFill) damageFill = newFill;

        if (healthText != null)
            healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
    }

    private void Update()
    {
        displayFill = Mathf.Lerp(displayFill, targetFill, Time.deltaTime * fillSpeed);

        if (damageTimer > 0f) damageTimer -= Time.deltaTime;
        else if (damageFill > targetFill)
            damageFill = Mathf.MoveTowards(damageFill, targetFill, Time.deltaTime * damageSpeed);

        Apply();
    }

    private void Apply()
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = Map(displayFill);
            if (changeColorWhenLow)
                fillImage.color = targetFill <= lowThreshold ? lowColor : normalColor;
        }

        if (damageImage != null)
            damageImage.fillAmount = Map(damageFill);
    }
}