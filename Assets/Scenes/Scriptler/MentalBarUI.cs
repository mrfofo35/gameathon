using UnityEngine;
using UnityEngine.UI;

// Canvas altındaki MentalBar objesine ekle.
public class MentalBarUI : MonoBehaviour
{
    [Header("Bağlantılar")]
    public PlayerMental player;      // hero objesi
    public Image fillBar;            // MentalBar/FillBar
    public Image damageBar;          // MentalBar/DamageBar (fill'in arkasında olmalı)

    [Header("Sprite'lar")]
    public Sprite normalFill;        // MentalBar_Fill
    public Sprite lowFill;           // MentalBar_Fill_Low
    [Range(0f, 1f)] public float lowThreshold = 0.3f;

    [Header("Animasyon")]
    public float fillSpeed = 8f;         // ana bar hızı
    public float damageDelay = 0.5f;     // iz barı beklemesi
    public float damageSpeed = 0.6f;     // iz barı kayma hızı (saniyede fillAmount)

    float target = 1f;
    float delayTimer;

    void OnEnable()
    {
        if (player != null) player.OnMentalChanged += Handle;
    }

    void OnDisable()
    {
        if (player != null) player.OnMentalChanged -= Handle;
    }

    void Handle(float current, float max)
    {
        float newTarget = current / max;
        if (newTarget < target) delayTimer = damageDelay; // düşüş -> iz barı biraz beklesin
        target = newTarget;

        fillBar.sprite = target <= lowThreshold ? lowFill : normalFill;
    }

    void Update()
    {
        fillBar.fillAmount = Mathf.Lerp(fillBar.fillAmount, target, Time.deltaTime * fillSpeed);

        if (damageBar.fillAmount > target)
        {
            delayTimer -= Time.deltaTime;
            if (delayTimer <= 0f)
                damageBar.fillAmount = Mathf.MoveTowards(damageBar.fillAmount, target, damageSpeed * Time.deltaTime);
        }
        else
        {
            damageBar.fillAmount = target; // iyileşmede iz barı da yukarı çıksın
        }
    }
}