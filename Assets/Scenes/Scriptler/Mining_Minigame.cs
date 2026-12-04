using System.Collections.Generic;
using UnityEngine;
using TMPro; // Ekrana yazı yazdırmak için (TextMeshPro)

public class MiningMinigame : MonoBehaviour
{
    [Header("UI Bağlantıları")]
    public GameObject minigamePanel;   // Tuşların görüneceği arka plan paneli
    public TextMeshProUGUI keyText;    // İstenen tuşları gösteren yazı
    public TextMeshProUGUI timerText;  // Kalan süreyi gösteren yazı
    public TextMeshProUGUI statusText; // "E'ye bas", "Maden Taşınıyor" gibi durum yazıları

    [Header("Zorluk Ayarları")]
    public int baslangicTusSayisi = 3;
    public float baslangicSuresi = 4f;

    private int suankiTusSayisi;
    private float suankiSure;
    private float kalanSure;

    private List<KeyCode> hedefTuslar = new List<KeyCode>();
    private int suankiIndex = 0;

    private bool minigameAktif = false;
    private bool madenTasiyor = false;
    private bool madenAlaninda = false;
    private bool teslimatAlaninda = false;

    private GameObject yakindakiMaden;
    private PlayerMovement playerMovement;

    // Kullanılacak tuş havuzu
    private KeyCode[] tusHavuzu = { KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D };

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        suankiTusSayisi = baslangicTusSayisi;
        suankiSure = baslangicSuresi;

        if (minigamePanel != null) minigamePanel.SetActive(false);
        if (statusText != null) statusText.text = "Maden ara...";
    }

    void Update()
    {
        // 1. Etkileşim Kontrolleri (E Tuşu)
        if (!minigameAktif && Input.GetKeyDown(KeyCode.E))
        {
            if (madenAlaninda && !madenTasiyor && yakindakiMaden != null)
            {
                MinigameBaslat();
            }
            else if (teslimatAlaninda && madenTasiyor)
            {
                MadeniTeslimEt();
            }
        }

        // 2. Minigame Aktifken Çalışan Kısım
        if (minigameAktif)
        {
            kalanSure -= Time.deltaTime;
            if (timerText != null) timerText.text = "Süre: " + kalanSure.ToString("F1");

            if (kalanSure <= 0f)
            {
                MinigameKaybet("Süre bitti! Kırılgan maden parçalandı.");
                return;
            }

            // Sadece W, A, S, D tuşlarından birine basıldıysa kontrol et
            foreach (KeyCode tus in tusHavuzu)
            {
                if (Input.GetKeyDown(tus))
                {
                    if (tus == hedefTuslar[suankiIndex])
                    {
                        // Doğru tuş!
                        suankiIndex++;
                        EkraniGuncelle();

                        if (suankiIndex >= hedefTuslar.Count)
                        {
                            MinigameKazan();
                        }
                    }
                    else
                    {
                        // Yanlış tuş!
                        MinigameKaybet("Yanlış tuşa bastın! Maden kırıldı.");
                    }
                    break;
                }
            }
        }
    }

    void MinigameBaslat()
    {
        minigameAktif = true;
        suankiIndex = 0;
        kalanSure = suankiSure;
        hedefTuslar.Clear();

        // Rastgele tuş dizisi oluştur
        for (int i = 0; i < suankiTusSayisi; i++)
        {
            KeyCode rastgeleTus = tusHavuzu[Random.Range(0, tusHavuzu.Length)];
            hedefTuslar.Add(rastgeleTus);
        }

        // Minigame sırasında karakter hareket etmesin
        if (playerMovement != null) playerMovement.enabled = false;

        if (minigamePanel != null) minigamePanel.SetActive(true);
        if (statusText != null) statusText.text = "Dikkatli ol, sırayla bas!";
        EkraniGuncelle();
    }

    void EkraniGuncelle()
    {
        if (keyText == null) return;

        string metin = "";
        for (int i = 0; i < hedefTuslar.Count; i++)
        {
            if (i < suankiIndex)
                metin += "<color=green>[OK]</color> "; // Basılan tuşlar yeşil olur
            else if (i == suankiIndex)
                metin += "<color=yellow>[" + hedefTuslar[i] + "]</color> "; // Sıradaki tuş sarı
            else
                metin += "[" + hedefTuslar[i] + "] ";
        }
        keyText.text = metin;
    }

    void MinigameKazan()
    {
        minigameAktif = false;
        madenTasiyor = true;

        if (minigamePanel != null) minigamePanel.SetActive(false);
        if (playerMovement != null) playerMovement.enabled = true;
        if (statusText != null) statusText.text = "Maden alındı! Gemiye (Konteynere) götür [E]";

        // Toplanan madeni sahneden gizle (veya yok et)
        if (yakindakiMaden != null) yakindakiMaden.SetActive(false);
    }

    void MinigameKaybet(string sebep)
    {
        minigameAktif = false;
        if (minigamePanel != null) minigamePanel.SetActive(false);
        if (playerMovement != null) playerMovement.enabled = true;
        if (statusText != null) statusText.text = sebep + " Tekrar dene [E]";
    }

    void MadeniTeslimEt()
    {
        madenTasiyor = false;
        
        // Zorluğu bir tık artır (Bir sonraki madende +1 tuş ve biraz daha az süre)
        suankiTusSayisi++;
        suankiSure = Mathf.Max(1.5f, suankiSure - 0.2f);

        if (statusText != null) statusText.text = "Teslim edildi! Yeni maden ara. (Zorluk arttı!)";
    }

    // --- ALAN TETİKLEYİCİLERİ (TRIGGER) ---
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Maden"))
        {
            madenAlaninda = true;
            yakindakiMaden = other.gameObject;
            if (!madenTasiyor && statusText != null)
                statusText.text = "Madeni çıkarmak için [E] bas";
        }
        else if (other.CompareTag("Teslimat"))
        {
            teslimatAlaninda = true;
            if (madenTasiyor && statusText != null)
                statusText.text = "Madeni bırakmak için [E] bas";
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Maden"))
        {
            madenAlaninda = false;
            yakindakiMaden = null;
            if (!madenTasiyor && !minigameAktif && statusText != null)
                statusText.text = "Maden ara...";
        }
        else if (other.CompareTag("Teslimat"))
        {
            teslimatAlaninda = false;
        }
    }
}