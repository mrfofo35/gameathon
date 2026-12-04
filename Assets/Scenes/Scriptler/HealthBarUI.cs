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

    [Header("Animasyon")]
    public float fillSpeed = 8f;
    public float damageDelay = 0.4f;
    public float damageSpeed = 1.5f;

    [Header("Düşük Can Rengi")]
    public bool changeColorWhenLow = true;
    public float lowThreshold = 0.3f;
    public Color normalColor = Color.white;
    public Color lowColor = new Color(1f, 0.6f, 0.6f);

    private float targetFill = 1f;
    private float damageFill = 1f;
    private float damageTimer;

    private void Start()
    {
        if (playerHealth == null)
            playerHealth = FindObjectOfType<PlayerHealth>();

        if (playerHealth == null)
        {
            Debug.LogError("HealthBarUI: PlayerHealth bulunamadı! Karakter objesine PlayerHealth ekle.");
            enabled = false;
            return;
        }

        playerHealth.OnHealthChanged += HandleHealthChanged;
        HandleHealthChanged(playerHealth.currentHealth, playerHealth.maxHealth);

        if (fillImage != null) fillImage.fillAmount = targetFill;
        damageFill = targetFill;
        if (damageImage != null) damageImage.fillAmount = damageFill;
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
        if (fillImage != null)
        {
            fillImage.fillAmount = Mathf.Lerp(fillImage.fillAmount, targetFill, Time.deltaTime * fillSpeed);
            if (changeColorWhenLow)
                fillImage.color = targetFill <= lowThreshold ? lowColor : normalColor;
        }

        if (damageImage != null)
        {
            if (damageTimer > 0f)
                damageTimer -= Time.deltaTime;
            else if (damageFill > targetFill)
                damageFill = Mathf.MoveTowards(damageFill, targetFill, Time.deltaTime * damageSpeed);

            damageImage.fillAmount = damageFill;
        }
    }
}