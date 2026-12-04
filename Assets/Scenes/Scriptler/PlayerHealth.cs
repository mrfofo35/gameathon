using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Can Ayarları")]
    public int maxHealth = 100;
    private int currentHealth;

    [Header("UI Bağlantısı")]
    public Slider healthSlider; // Oluşturduğun Slider'ı buraya sürükleyeceksin

    [Header("Yeniden Başlatma (Respawn)")]
    public Transform respawnPoint; // Canı bittiğinde ışınlanacağı nokta

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    // Hasar alma fonksiyonu (Lav veya düşman burayı çağıracak)
    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        
        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    void Die()
    {
        Debug.Log("Karakter öldü!");
        
        // Eğer bir respawn noktası varsa oraya ışınla ve canını doldur
        if (respawnPoint != null)
        {
            transform.position = respawnPoint.position;
            currentHealth = maxHealth;
            UpdateHealthUI();
        }
        else
        {
            // Yoksa sahneyi baştan başlatabilirsin
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            );
        }
    }
}