using UnityEngine;

public class Hazard : MonoBehaviour
{
    [Header("Yeniden Başlatma / Ceza Ayarları")]
    public Transform respawnPoint; // Karakterin ışınlanacağı nokta (Boş bırakırsan başladığı yere gider)
    public int scorePenalty = 2;   // Lavaya düşerse ceza olarak kesilecek skor (İsteğe bağlı)

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckHazard(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        CheckHazard(collision.gameObject);
    }

    void CheckHazard(GameObject hitObject)
    {
        if (hitObject.CompareTag("Player"))
        {
            // 1. Yol: Karakteri respawn noktasına ışınla
            if (respawnPoint != null)
            {
                hitObject.transform.position = respawnPoint.position;
            }
            else
            {
                // Respawn noktası atanmadıysa hafif yukarı veya başlangıca atabilirsin
                hitObject.transform.position = new Vector3(0f, 0f, 0f); 
            }

            // 2. Yol: Eğer varsa envanterindeki madenleri sıfırla veya düşür
            MiningMinigame minigame = hitObject.GetComponent<MiningMinigame>();
            if (minigame != null)
            {
                // İstersen burada madenleri sıfırlatabilirsin
                // minigame.ResetInventoryOnDeath(); 
            }

            Debug.Log("Oyuncu lavya düştü ve yandı!");
        }
    }
}