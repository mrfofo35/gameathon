using UnityEngine;
using UnityEngine.UI;

public class MentalBarUI : MonoBehaviour
{
    [Header("Bağlantılar")]
    public PlayerMental player;
    public Image fillBar;
    public Image damageBar;

    [Header("Sprite'lar")]
    public Sprite normalFill;
    public Sprite lowFill;
    [Range(0f, 1f)]
    public float lowThreshold = 0.3f;

    [Header("Animasyon")]
    public float fillSpeed = 10f;
    public float damageDelay = 0.4f;
    public float damageSpeed = 0.5f;

    private float damageTimer;

    void Start()
    {
        if (player != null && fillBar != null)
        {
            fillBar.fillAmount = player.MentalOrani;
            if (damageBar != null) damageBar.fillAmount = player.MentalOrani;
        }
    }

    void Update()
    {
        if (player == null || fillBar == null) return;

        float hedefOran = player.MentalOrani;

        // Barı doğrudan PlayerMental oranına senkronize et
        fillBar.fillAmount = Mathf.MoveTowards(fillBar.fillAmount, hedefOran, Time.deltaTime * fillSpeed);

        if (damageBar != null)
        {
            if (damageBar.fillAmount > fillBar.fillAmount)
            {
                damageTimer += Time.deltaTime;
                if (damageTimer >= damageDelay)
                {
                    damageBar.fillAmount = Mathf.MoveTowards(damageBar.fillAmount, fillBar.fillAmount, Time.deltaTime * damageSpeed);
                }
            }
            else
            {
                damageBar.fillAmount = fillBar.fillAmount;
                damageTimer = 0f;
            }
        }

        if (normalFill != null && lowFill != null)
        {
            fillBar.sprite = (hedefOran <= lowThreshold) ? lowFill : normalFill;
        }
    }
}