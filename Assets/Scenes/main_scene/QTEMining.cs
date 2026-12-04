using UnityEngine;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class QTEMining : MonoBehaviour
{
    [Header("QTE Ayarları")]
    [SerializeField] private float tusSuresi = 1.5f;
    [SerializeField] private int gerekenBasimSayisi = 5;

    [Header("UI Görselleri")]
    [SerializeField] private GameObject qteCanvas;
    [SerializeField] private TextMeshProUGUI tusYazisi;
    [SerializeField] private TextMeshProUGUI sureYazisi;
    [SerializeField] private TextMeshProUGUI ilerlemeYazisi;

    [Header("Görsel Efektler (İsteğe Bağlı)")]
    [SerializeField] private ParticleSystem kazmaEfekti;

    private readonly string[] harfler = { "Q", "W", "E", "R" };
    private string aktifHarf;
    private int basariliBasimlar = 0;
    private float kalanSure;
    private bool qteAktif = false;
    private bool baslangicKaresi = false;
    private HeroMovement oyuncuHareketi;

    private void Start()
    {
        if (qteCanvas != null) qteCanvas.SetActive(false);
    }

    public void QTEBaslat()
    {
        if (qteAktif) return;

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            oyuncuHareketi = player.GetComponent<HeroMovement>();
            if (oyuncuHareketi != null)
            {
                oyuncuHareketi.enabled = false;
                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                if (rb != null) rb.linearVelocity = Vector2.zero;
            }
        }

        qteAktif = true;
        baslangicKaresi = true;
        basariliBasimlar = 0;
        if (qteCanvas != null) qteCanvas.SetActive(true);

        YeniTusSec();
    }

    private void YeniTusSec()
    {
        if (basariliBasimlar >= gerekenBasimSayisi)
        {
            QTEKazanildi();
            return;
        }

        aktifHarf = harfler[Random.Range(0, harfler.Length)];
        if (tusYazisi != null) tusYazisi.text = aktifHarf;
        if (ilerlemeYazisi != null) ilerlemeYazisi.text = $"{basariliBasimlar} / {gerekenBasimSayisi}";
        kalanSure = tusSuresi;
    }

    private void Update()
    {
        if (!qteAktif) return;

        if (baslangicKaresi)
        {
            baslangicKaresi = false;
            return;
        }

        kalanSure -= Time.deltaTime;
        if (sureYazisi != null) sureYazisi.text = $"Süre: {kalanSure:F1}s";

        if (kalanSure <= 0f)
        {
            QTEKaybedildi();
            return;
        }

        string basilanHarf = BasilanQTEHarfiniGetir();
        if (!string.IsNullOrEmpty(basilanHarf))
        {
            if (basilanHarf == aktifHarf)
                BasariliHamle();
            else
                QTEKaybedildi();
        }
    }

    private string BasilanQTEHarfiniGetir()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return null;
        if (Keyboard.current.qKey.wasPressedThisFrame) return "Q";
        if (Keyboard.current.wKey.wasPressedThisFrame) return "W";
        if (Keyboard.current.eKey.wasPressedThisFrame) return "E";
        if (Keyboard.current.rKey.wasPressedThisFrame) return "R";
#else
        if (Input.GetKeyDown(KeyCode.Q)) return "Q";
        if (Input.GetKeyDown(KeyCode.W)) return "W";
        if (Input.GetKeyDown(KeyCode.E)) return "E";
        if (Input.GetKeyDown(KeyCode.R)) return "R";
#endif
        return null;
    }

    private void BasariliHamle()
    {
        basariliBasimlar++;
        if (kazmaEfekti != null) kazmaEfekti.Play();
        YeniTusSec();
    }

    private void QTEKazanildi()
    {
        Debug.Log("Maden başarıyla çıkarıldı!");
        OyunuKapatveSerbestBirak();
    }

    private void QTEKaybedildi()
    {
        Debug.Log("Başarısız! Maden çıkarılamadı.");
        OyunuKapatveSerbestBirak();
    }

    private void OyunuKapatveSerbestBirak()
    {
        qteAktif = false;
        if (qteCanvas != null) qteCanvas.SetActive(false);

        if (oyuncuHareketi != null)
            oyuncuHareketi.enabled = true;
    }
}