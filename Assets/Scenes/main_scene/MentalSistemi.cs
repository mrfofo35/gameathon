using System;
using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// HERO'ya eklenir. Karakterin mental sağlığını yönetir.
///
/// AKIŞ:
///  - Her başarılı maden kazısında QTEMining -> MentalSistemi.MadenKazildi() çağırır.
///  - Kazılan maden sayısı "cokusMadenSayisi"na (varsayılan 3) ulaşınca MENTAL ÇÖKÜŞÜ başlar:
///      mor ekran flaşı + kamera sarsıntısı, mental düşer, ekran kararır (etrafında küçük ışık dairesi kalır),
///      saldırı gücü azalır ve düşmanlara tek vuruşla ölmezler, istersen kalp atışı sesi başlar.
///  - Çöküşten sonra her yeni maden mentali biraz daha düşürür, zamanla yavaşça da erir.
///  - Değerler sahne değişince PlayerSession'da korunur.
///
/// Başka scriptlerden: MentalSistemi.Instance.MentalAzalt(15f);  /  MentalArttir(10f);
/// </summary>
[DisallowMultipleComponent]
public class MentalSistemi : MonoBehaviour
{
    public static MentalSistemi Instance { get; private set; }

    [Header("Mental")]
    public float maxMental = 100f;

    [Header("Çöküş Tetikleyici")]
    [Tooltip("Bu kadar maden KAZILINCA (QTE kazanılınca) çöküş başlar")]
    public int cokusMadenSayisi = 3;
    [Tooltip("Çöküş anında düşecek mental miktarı")]
    public float cokusHasari = 55f;
    [Tooltip("Çöküşten sonra kazılan her yeni maden ne kadar mental götürsün")]
    public float cokustanSonraMadenBasinaDusus = 10f;

    [Header("Çöküş Sonrası Yavaş Erime (0 = kapalı)")]
    public float saniyedeErime = 0.3f;
    [Tooltip("Erime mentali bu değerin altına indirmez")]
    public float erimeTaban = 10f;

    [Header("Çöküş Sonrası Saldırı")]
    [Tooltip("Mental 0 iken saldırı çarpanı. Mental yüksekse 1'e yaklaşır.")]
    [Range(0.05f, 1f)] public float minSaldiriCarpani = 0.35f;
    [Tooltip("Tek vuruş, düşmanın max canının en fazla bu kadarını alır (0.34 = en az 3 vuruş)")]
    [Range(0.1f, 1f)] public float tekVurusMaxOran = 0.34f;

    [Header("Karanlık")]
    public bool karanlikAktif = true;
    public float karanlikGecisSuresi = 2.5f;
    [Tooltip("Mental tam doluyken ışık dairesi yarıçapı (ekran yüksekliğinin oranı)")]
    [Range(0.1f, 0.8f)] public float isikYaricapiMax = 0.5f;
    [Tooltip("Mental sıfırken ışık dairesi yarıçapı")]
    [Range(0.05f, 0.8f)] public float isikYaricapiMin = 0.24f;
    public Color karanlikRengi = new Color(0.03f, 0f, 0.07f, 1f);
    [Range(0f, 1f)] public float karanlikSiddeti = 0.96f;

    [Header("Çöküş Yazısı (opsiyonel)")]
    public TextMeshProUGUI mesajYazisi;
    [TextArea(1, 3)] public string cokusMesaji = "Zihnin bulanıyor...";
    public Color mesajRengi = new Color(0.85f, 0.7f, 1f, 1f);

    [Header("Ses (opsiyonel)")]
    public AudioClip cokusSesi;
    [Tooltip("Çöküşten sonra döngüde çalar, mental düştükçe hızlanır ve yükselir")]
    public AudioClip kalpAtisi;
    [Range(0f, 1f)] public float sesSeviyesi = 0.8f;

    // ---- Dışarıya açık durum ----
    public float Mental { get; private set; }
    public float Normalized => maxMental > 0f ? Mental / maxMental : 0f;
    public bool CokusYasandi { get; private set; }

    /// <summary>PlayerAttack bununla hasarı çarpar. Çöküşten önce 1.</summary>
    public float SaldiriCarpani => CokusYasandi ? Mathf.Lerp(minSaldiriCarpani, 1f, Normalized) : 1f;

    /// <summary>(şimdiki mental, max mental)</summary>
    public event Action<float, float> OnMentalDegisti;
    public event Action OnCokus;

    private const string KeyMental = "mentalSistemi_deger";
    private const string KeyCokus = "mentalSistemi_cokus";
    private const string KeyMined = "mentalSistemi_kazilan";

    private MentalKaranlik karanlik;
    private AudioSource kalpKaynagi;
    private Coroutine mesajRoutine;

    // ---------------- Yaşam döngüsü ----------------

    private void Awake()
    {
        Instance = this;

        Mental = PlayerSession.TryGetValue(KeyMental, out float m) ? Mathf.Clamp(m, 0f, maxMental) : maxMental;
        CokusYasandi = PlayerSession.TryGetValue(KeyCokus, out float c) && c > 0.5f;

        if (mesajYazisi != null) mesajYazisi.alpha = 0f;
    }

    private void Start()
    {
        OnMentalDegisti?.Invoke(Mental, maxMental);

        // Önceki sahnede çöküş yaşandıysa karanlık ve kalp atışı hemen devam etsin
        if (CokusYasandi)
        {
            KaranlikAc(true);
            KalpAtisiBaslat();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (karanlik != null) Destroy(karanlik.gameObject);
    }

    private void Update()
    {
        if (!CokusYasandi) return;

        // Yavaş erime
        if (saniyedeErime > 0f && Mental > erimeTaban)
            SetMental(Mathf.Max(erimeTaban, Mental - saniyedeErime * Time.deltaTime), false);

        // Kalp atışı: mental düştükçe hızlı ve yüksek
        if (kalpKaynagi != null)
        {
            float k = 1f - Normalized;
            kalpKaynagi.volume = Mathf.Lerp(0.15f, 1f, k) * sesSeviyesi;
            kalpKaynagi.pitch = Mathf.Lerp(0.9f, 1.4f, k);
        }
    }

    // ---------------- Dışarıdan çağrılanlar ----------------

    /// <summary>QTEMining her başarılı kazıda çağırır.</summary>
    public static void MadenKazildi()
    {
        if (Instance != null) Instance.MadenKazildiIc();
    }

    public void MentalAzalt(float miktar) => SetMental(Mental - Mathf.Abs(miktar), true);
    public void MentalArttir(float miktar) => SetMental(Mental + Mathf.Abs(miktar), true);

    public void CokusuBaslat()
    {
        if (CokusYasandi) return;
        CokusYasandi = true;
        PlayerSession.SetValue(KeyCokus, 1f);
        StartCoroutine(CokusRoutine());
    }

    // ---------------- İç mantık ----------------

    private void MadenKazildiIc()
    {
        PlayerSession.TryGetValue(KeyMined, out float kazilan);
        kazilan += 1f;
        PlayerSession.SetValue(KeyMined, kazilan);

        if (!CokusYasandi)
        {
            if (kazilan >= cokusMadenSayisi) CokusuBaslat();
        }
        else if (cokustanSonraMadenBasinaDusus > 0f)
        {
            MentalAzalt(cokustanSonraMadenBasinaDusus);
        }
    }

    private void SetMental(float yeni, bool kaydet)
    {
        yeni = Mathf.Clamp(yeni, 0f, maxMental);
        if (Mathf.Approximately(yeni, Mental)) return;
        Mental = yeni;
        PlayerSession.SetValue(KeyMental, Mental);
        OnMentalDegisti?.Invoke(Mental, maxMental);
    }

    private IEnumerator CokusRoutine()
    {
        OnCokus?.Invoke();

        // 1) Şok: mor flaş + sarsıntı + ses
        ScreenFlash.Flash(new Color(0.4f, 0.05f, 0.55f, 0.85f), 1f);
        CameraShake.Shake(0.3f, 0.9f);
        if (cokusSesi != null) AudioSource.PlayClipAtPoint(cokusSesi, transform.position, sesSeviyesi);

        // 2) Karanlık kapanmaya başlar
        KaranlikAc(false);

        // 3) Yazı
        if (mesajYazisi != null && !string.IsNullOrEmpty(cokusMesaji))
        {
            if (mesajRoutine != null) StopCoroutine(mesajRoutine);
            mesajRoutine = StartCoroutine(MesajRoutine());
        }

        // 4) Mental ani düşmez, yumuşakça erir (hit-stop'tan etkilenmesin diye unscaled)
        float baslangic = Mental;
        float bitis = Mathf.Max(0f, baslangic - cokusHasari);
        const float sure = 1.4f;
        float t = 0f;
        while (t < sure)
        {
            t += Time.unscaledDeltaTime;
            float e = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / sure), 3f);   // ease-out
            SetMental(Mathf.Lerp(baslangic, bitis, e), false);
            yield return null;
        }
        SetMental(bitis, true);

        KalpAtisiBaslat();
    }

    private IEnumerator MesajRoutine()
    {
        mesajYazisi.text = cokusMesaji;
        Color c = mesajRengi;

        float t = 0f;
        while (t < 0.6f) { t += Time.unscaledDeltaTime; c.a = t / 0.6f; mesajYazisi.color = c; yield return null; }
        c.a = 1f; mesajYazisi.color = c;

        float bekle = 0f;
        while (bekle < 2.2f) { bekle += Time.unscaledDeltaTime; yield return null; }

        t = 0f;
        while (t < 1f) { t += Time.unscaledDeltaTime; c.a = 1f - t; mesajYazisi.color = c; yield return null; }
        c.a = 0f; mesajYazisi.color = c;
        mesajRoutine = null;
    }

    private void KaranlikAc(bool aninda)
    {
        if (!karanlikAktif) return;
        if (karanlik == null) karanlik = MentalKaranlik.Olustur(this);
        karanlik.Ac(aninda);
    }

    private void KalpAtisiBaslat()
    {
        if (kalpAtisi == null || kalpKaynagi != null) return;
        kalpKaynagi = gameObject.AddComponent<AudioSource>();
        kalpKaynagi.clip = kalpAtisi;
        kalpKaynagi.loop = true;
        kalpKaynagi.playOnAwake = false;
        kalpKaynagi.spatialBlend = 0f;
        kalpKaynagi.volume = 0.15f * sesSeviyesi;
        kalpKaynagi.Play();
    }

    private void OnValidate()
    {
        maxMental = Mathf.Max(1f, maxMental);
        cokusMadenSayisi = Mathf.Max(1, cokusMadenSayisi);
        if (isikYaricapiMin > isikYaricapiMax) isikYaricapiMin = isikYaricapiMax;
    }
}