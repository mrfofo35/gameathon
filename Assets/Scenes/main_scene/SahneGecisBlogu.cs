using UnityEngine;
using UnityEngine.SceneManagement;

public class SahneGecisBlogu : MonoBehaviour
{
    [Header("Geçiş")]
    [SerializeField] private string sonrakiSahne = "NextScene";
    [SerializeField] private int gerekenTeslimat = 2;   // 2 teslimat = göstergede 20

    private bool gecildi;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (gecildi || !other.CompareTag("Player")) return;

        if (MadenSayaci.teslimEdilen < gerekenTeslimat)
        {
            Debug.Log("Yeterli maden yok: " + MadenSayaci.teslimEdilen + " / " + gerekenTeslimat);
            return;
        }

        gecildi = true;
        SceneManager.LoadScene(sonrakiSahne);
    }
}