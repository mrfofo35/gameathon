using UnityEngine;
using UnityEngine.SceneManagement;

public class MagaraGiris : MonoBehaviour
{
    [Header("Geçiş Ayarları")]
    public string gidilecekSahneAdi = "MagaraSahnesi"; // Eğer yeni bir sahneye geçecekseniz
    public bool sahneDegistir = true; 
    public Transform iceridekiSpawnNoktasi; // Eğer aynı sahne içinde mağara içerisine ışınlanacaksanınz

    private bool oyuncuGirisAlninda = false;
    private GameObject kahraman;

    void Update()
    {
        // Oyuncu giriş alanındaysa ve E tuşuna basıldıysa
        if (oyuncuGirisAlninda && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.UpArrow)))
        {
            if (sahneDegistir)
            {
                SceneManager.LoadScene(gidilecekSahneAdi);
            }
            else if (kahraman != null && iceridekiSpawnNoktasi != null)
            {
                // Aynı sahne içindeyse kamerayı ve karakteri mağara içine taşı
                kahraman.transform.position = iceridekiSpawnNoktasi.position;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            oyuncuGirisAlninda = true;
            kahraman = col.gameObject;
            // İsteğe bağlı: UI'da "Mağaraya girmek için E'ye bas" yazısı çıkarılabilir.
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            oyuncuGirisAlninda = false;
            kahraman = null;
        }
    }
}